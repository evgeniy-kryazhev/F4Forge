#pragma once

#include <cstddef>
#include <cstdint>
#include <map>
#include <mutex>
#include <optional>
#include <span>
#include <string>
#include <string_view>
#include <utility>
#include <vector>

// Engine-free storage of plugin data kept in the F4SE co-save. Each entry belongs to
// one plugin ID and key. Entries are opaque bytes: the store never interprets them,
// so data of plugins that are not installed is kept and written back unchanged.
namespace f4forge::saves {

using Bytes = std::vector<std::uint8_t>;

inline constexpr std::size_t MaxPluginIdBytes = 128;
inline constexpr std::size_t MaxKeyBytes = 256;
inline constexpr std::size_t MaxValueBytes = 256 * 1024;
inline constexpr std::size_t MaxTotalBytes = 16 * 1024 * 1024;

// One co-save record per entry: type 'DATA', version 1, payload
//   u16 pluginIdLength, pluginId, u16 keyLength, key, u32 valueLength, value
// (little-endian lengths, UTF-8 text without terminators).
inline constexpr std::uint32_t EntryRecordType = 0x41544144; // "DATA" in file byte order
inline constexpr std::uint32_t EntryRecordVersion = 1;

struct Record {
    std::uint32_t type = EntryRecordType;
    std::uint32_t version = EntryRecordVersion;
    Bytes payload;
};

// Throws std::invalid_argument unless the ID is 1..MaxPluginIdBytes of [A-Za-z0-9._-].
void CheckPluginId(std::string_view pluginId);

// Throws std::invalid_argument unless the key is 1..MaxKeyBytes of UTF-8 without NUL.
void CheckKey(std::string_view key);

// Thread-safe. Routes, and the save, load and revert callbacks, share one instance.
class SaveDataStore final {
public:
    // Rejects invalid IDs or keys, values over MaxValueBytes, and a total over MaxTotalBytes.
    void Set(std::string_view pluginId, std::string_view key, Bytes value);
    std::optional<Bytes> Get(std::string_view pluginId, std::string_view key) const;
    bool Remove(std::string_view pluginId, std::string_view key);
    std::vector<std::string> Keys(std::string_view pluginId) const;
    std::vector<std::string> PluginIds() const;
    std::size_t TotalBytes() const;
    void Clear();

    // Encodes every entry for the co-save.
    std::vector<Record> Records() const;

    // Adds one co-save record. Returns an error and changes nothing when the record
    // has an unknown type or version, a bad length or invalid content.
    std::optional<std::string> Load(std::uint32_t type, std::uint32_t version, std::span<const std::uint8_t> payload);

private:
    using EntryKey = std::pair<std::string, std::string>;

    static std::size_t EntrySize(const EntryKey& key, const Bytes& value);

    mutable std::mutex mutex_;
    std::map<EntryKey, Bytes> entries_;
    std::size_t totalBytes_ = 0;
};

}
