#include "save_data_store.h"
#include <stdexcept>

namespace f4forge::saves {
namespace {

bool IsIdCharacter(char character)
{
    return (character >= 'a' && character <= 'z') || (character >= 'A' && character <= 'Z')
        || (character >= '0' && character <= '9') || character == '.' || character == '_' || character == '-';
}

// Validates UTF-8 structure: no overlong forms, surrogates or values past U+10FFFF.
bool IsUtf8(std::string_view text)
{
    for (std::size_t index = 0; index < text.size();) {
        const auto lead = static_cast<unsigned char>(text[index]);
        std::size_t length = 0;
        char32_t value = 0;
        if (lead < 0x80) {
            ++index;
            continue;
        } else if ((lead & 0xE0) == 0xC0) {
            length = 2;
            value = lead & 0x1F;
        } else if ((lead & 0xF0) == 0xE0) {
            length = 3;
            value = lead & 0x0F;
        } else if ((lead & 0xF8) == 0xF0) {
            length = 4;
            value = lead & 0x07;
        } else {
            return false;
        }
        if (index + length > text.size()) {
            return false;
        }
        for (std::size_t offset = 1; offset < length; ++offset) {
            const auto next = static_cast<unsigned char>(text[index + offset]);
            if ((next & 0xC0) != 0x80) {
                return false;
            }
            value = (value << 6) | (next & 0x3F);
        }
        const char32_t minimum = length == 2 ? 0x80 : length == 3 ? 0x800 : 0x10000;
        if (value < minimum || value > 0x10FFFF || (value >= 0xD800 && value <= 0xDFFF)) {
            return false;
        }
        index += length;
    }
    return true;
}

void WriteLength(Bytes& output, std::uint64_t value, std::size_t bytes)
{
    for (std::size_t index = 0; index < bytes; ++index) {
        output.push_back(static_cast<std::uint8_t>(value >> (8 * index)));
    }
}

// Reads little-endian lengths and slices from a record payload, never past its end.
class Reader final {
public:
    explicit Reader(std::span<const std::uint8_t> data) : data_(data) {}

    std::optional<std::uint64_t> Length(std::size_t bytes)
    {
        if (data_.size() - offset_ < bytes) {
            return std::nullopt;
        }
        std::uint64_t value = 0;
        for (std::size_t index = 0; index < bytes; ++index) {
            value |= static_cast<std::uint64_t>(data_[offset_ + index]) << (8 * index);
        }
        offset_ += bytes;
        return value;
    }

    std::optional<std::span<const std::uint8_t>> Slice(std::uint64_t length)
    {
        if (data_.size() - offset_ < length) {
            return std::nullopt;
        }
        const auto slice = data_.subspan(offset_, static_cast<std::size_t>(length));
        offset_ += static_cast<std::size_t>(length);
        return slice;
    }

    bool AtEnd() const { return offset_ == data_.size(); }

private:
    std::span<const std::uint8_t> data_;
    std::size_t offset_ = 0;
};

std::string Text(std::span<const std::uint8_t> bytes)
{
    return std::string(reinterpret_cast<const char*>(bytes.data()), bytes.size());
}

}

void CheckPluginId(std::string_view pluginId)
{
    if (pluginId.empty() || pluginId.size() > MaxPluginIdBytes) {
        throw std::invalid_argument("pluginId must be 1 to 128 bytes.");
    }
    for (const auto character : pluginId) {
        if (!IsIdCharacter(character)) {
            throw std::invalid_argument("pluginId may only contain letters, digits, '.', '_' and '-'.");
        }
    }
}

void CheckKey(std::string_view key)
{
    if (key.empty() || key.size() > MaxKeyBytes) {
        throw std::invalid_argument("key must be 1 to 256 bytes.");
    }
    if (key.find('\0') != std::string_view::npos || !IsUtf8(key)) {
        throw std::invalid_argument("key must be UTF-8 text without NUL characters.");
    }
}

std::size_t SaveDataStore::EntrySize(const EntryKey& key, const Bytes& value)
{
    return key.first.size() + key.second.size() + value.size();
}

void SaveDataStore::Set(std::string_view pluginId, std::string_view key, Bytes value)
{
    CheckPluginId(pluginId);
    CheckKey(key);
    if (value.size() > MaxValueBytes) {
        throw std::invalid_argument("data exceeds the 256 KiB limit for one key.");
    }
    EntryKey entry{std::string(pluginId), std::string(key)};
    std::lock_guard lock(mutex_);
    const auto existing = entries_.find(entry);
    const auto previous = existing != entries_.end() ? EntrySize(entry, existing->second) : 0;
    const auto next = EntrySize(entry, value);
    if (totalBytes_ - previous + next > MaxTotalBytes) {
        throw std::invalid_argument("Saved plugin data would exceed the 16 MiB total limit.");
    }
    entries_[std::move(entry)] = std::move(value);
    totalBytes_ = totalBytes_ - previous + next;
}

std::optional<Bytes> SaveDataStore::Get(std::string_view pluginId, std::string_view key) const
{
    CheckPluginId(pluginId);
    CheckKey(key);
    std::lock_guard lock(mutex_);
    const auto found = entries_.find({std::string(pluginId), std::string(key)});
    if (found == entries_.end()) {
        return std::nullopt;
    }
    return found->second;
}

bool SaveDataStore::Remove(std::string_view pluginId, std::string_view key)
{
    CheckPluginId(pluginId);
    CheckKey(key);
    std::lock_guard lock(mutex_);
    const auto found = entries_.find({std::string(pluginId), std::string(key)});
    if (found == entries_.end()) {
        return false;
    }
    totalBytes_ -= EntrySize(found->first, found->second);
    entries_.erase(found);
    return true;
}

std::vector<std::string> SaveDataStore::Keys(std::string_view pluginId) const
{
    CheckPluginId(pluginId);
    std::lock_guard lock(mutex_);
    std::vector<std::string> keys;
    for (const auto& [entry, value] : entries_) {
        if (entry.first == pluginId) {
            keys.push_back(entry.second);
        }
    }
    return keys;
}

std::vector<std::string> SaveDataStore::PluginIds() const
{
    std::lock_guard lock(mutex_);
    std::vector<std::string> ids;
    for (const auto& [entry, value] : entries_) {
        if (ids.empty() || ids.back() != entry.first) {
            ids.push_back(entry.first);
        }
    }
    return ids;
}

std::size_t SaveDataStore::TotalBytes() const
{
    std::lock_guard lock(mutex_);
    return totalBytes_;
}

void SaveDataStore::Clear()
{
    std::lock_guard lock(mutex_);
    entries_.clear();
    totalBytes_ = 0;
}

std::vector<Record> SaveDataStore::Records() const
{
    std::lock_guard lock(mutex_);
    std::vector<Record> records;
    records.reserve(entries_.size());
    for (const auto& [entry, value] : entries_) {
        Record record;
        auto& payload = record.payload;
        payload.reserve(8 + EntrySize(entry, value));
        WriteLength(payload, entry.first.size(), 2);
        payload.insert(payload.end(), entry.first.begin(), entry.first.end());
        WriteLength(payload, entry.second.size(), 2);
        payload.insert(payload.end(), entry.second.begin(), entry.second.end());
        WriteLength(payload, value.size(), 4);
        payload.insert(payload.end(), value.begin(), value.end());
        records.push_back(std::move(record));
    }
    return records;
}

std::optional<std::string> SaveDataStore::Load(std::uint32_t type, std::uint32_t version, std::span<const std::uint8_t> payload)
{
    if (type != EntryRecordType) {
        return "unknown record type " + std::to_string(type);
    }
    if (version != EntryRecordVersion) {
        return "unknown record version " + std::to_string(version);
    }
    Reader reader(payload);
    std::optional<std::span<const std::uint8_t>> pluginId;
    std::optional<std::span<const std::uint8_t>> key;
    std::optional<std::span<const std::uint8_t>> value;
    if (const auto length = reader.Length(2)) {
        pluginId = reader.Slice(*length);
    }
    if (const auto length = pluginId ? reader.Length(2) : std::nullopt) {
        key = reader.Slice(*length);
    }
    if (const auto length = key ? reader.Length(4) : std::nullopt) {
        value = reader.Slice(*length);
    }
    if (!value || !reader.AtEnd()) {
        return std::string("record length does not match its contents");
    }
    try {
        // Loading never enforces the total limit: data already in a save is kept.
        const auto id = Text(*pluginId);
        const auto name = Text(*key);
        CheckPluginId(id);
        CheckKey(name);
        if (value->size() > MaxValueBytes) {
            return std::string("value exceeds the per-key limit");
        }
        EntryKey entry{id, name};
        Bytes bytes(value->begin(), value->end());
        std::lock_guard lock(mutex_);
        if (const auto existing = entries_.find(entry); existing != entries_.end()) {
            totalBytes_ -= EntrySize(existing->first, existing->second);
        }
        totalBytes_ += EntrySize(entry, bytes);
        entries_[std::move(entry)] = std::move(bytes);
        return std::nullopt;
    } catch (const std::invalid_argument& exception) {
        return std::string(exception.what());
    }
}

}
