#include "setting_values.h"
#include "../diagnostics/store.h"

#include <cmath>
#include <F4SE/Version.h>
#include <limits>

namespace f4forge::game_data
{
namespace
{
using SettingType = RE::Setting::SETTING_TYPE;

template <class Integer>
Integer ReadInteger(const DataValue& value)
{
    if (value.is_number_unsigned())
    {
        const auto number = value.get<std::uint64_t>();
        if (number <= static_cast<std::uint64_t>((std::numeric_limits<Integer>::max)()))
        {
            return static_cast<Integer>(number);
        }
    }
    else if (value.is_number_integer())
    {
        const auto number = value.get<std::int64_t>();
        if (number >= static_cast<std::int64_t>((std::numeric_limits<Integer>::min)()) &&
            number <= static_cast<std::int64_t>((std::numeric_limits<Integer>::max)()))
        {
            return static_cast<Integer>(number);
        }
    }
    throw std::invalid_argument("Setting value must be an integer within its native range.");
}

template <std::size_t Size>
DataValue CopyColor(std::span<const std::uint8_t, Size> color)
{
    DataValue result{{"red", color[0]}, {"green", color[1]}, {"blue", color[2]}};
    if constexpr (Size == 4)
    {
        result["alpha"] = color[3];
    }
    return result;
}

template <std::size_t Size>
std::array<std::uint8_t, Size> ReadColor(const DataValue& value)
{
    std::array<std::uint8_t, Size> color{
        ReadInteger<std::uint8_t>(value.at("red")),
        ReadInteger<std::uint8_t>(value.at("green")),
        ReadInteger<std::uint8_t>(value.at("blue"))
    };
    if constexpr (Size == 4)
    {
        color[3] = ReadInteger<std::uint8_t>(value.at("alpha"));
    }
    else if (value.contains("alpha") && !value.at("alpha").is_null())
    {
        throw std::invalid_argument("An RGB value cannot specify an alpha channel.");
    }
    return color;
}

void SetEngineString(RE::Setting& setting, const std::string& value)
{
    if (value.find('\0') != std::string::npos)
    {
        throw std::invalid_argument("A setting string cannot contain NUL.");
    }

    // The engine's allocating setter, used by INI reads, owns the key/value buffer
    // and handles its replacement. CommonLib's SetString(char*) only assigns a pointer.
    constexpr REL::ID setOwnedString{2274829};
    using Setter = RE::Setting* (*)(RE::Setting*, const char*);
    static const auto setString = [setOwnedString] {
        if (REX::FModule::GetExecutingModule().GetFileVersion() != F4SE::RUNTIME_1_11_240)
        {
            throw std::runtime_error("The allocating setting string setter has not been verified for this game version.");
        }
        const REL::Relocation<Setter> function{setOwnedString};
        diagnostics::CheckCode(function.address());
        return function;
    }();
    setString(&setting, value.c_str());
    if (setting.GetString() != value)
    {
        throw std::runtime_error("The engine did not store the requested setting string.");
    }
}
}

float ReadFiniteSettingFloat(const DataValue& value)
{
    if (value.is_number())
    {
        const auto number = value.get<double>();
        constexpr auto maximum = static_cast<double>((std::numeric_limits<float>::max)());
        if (std::isfinite(number) && number >= -maximum && number <= maximum)
        {
            return static_cast<float>(number);
        }
    }
    throw std::invalid_argument("Setting value must be a finite single-precision number.");
}

DataValue ReadSettingValue(const RE::Setting& setting)
{
    const auto kind = setting.GetType();
    DataValue result{{"kind", std::to_underlying(kind)}};
    switch (kind)
    {
    case SettingType::kBinary:
        result["binary"] = setting.GetBinary();
        break;
    case SettingType::kChar:
        result["integer"] = static_cast<std::int8_t>(setting.GetChar());
        break;
    case SettingType::kUChar:
        result["integer"] = setting.GetUChar();
        break;
    case SettingType::kInt:
        result["integer"] = setting.GetInt();
        break;
    case SettingType::kUInt:
        result["integer"] = setting.GetUInt();
        break;
    case SettingType::kFloat:
    {
        const auto number = setting.GetFloat();
        if (!std::isfinite(number))
        {
            throw std::runtime_error("The engine setting has a non-finite floating-point value.");
        }
        result["float"] = number;
        break;
    }
    case SettingType::kString:
        result["text"] = std::string(setting.GetString());
        break;
    case SettingType::kRGB:
        result["color"] = CopyColor(setting.GetRGB());
        break;
    case SettingType::kRGBA:
        result["color"] = CopyColor(setting.GetRGBA());
        break;
    case SettingType::kNone:
        break;
    }
    return result;
}

void WriteSettingValue(RE::Setting& setting, const DataValue& value)
{
    const auto kind = setting.GetType();
    if (ReadInteger<int>(value.at("kind")) != std::to_underlying(kind))
    {
        throw std::invalid_argument("Setting value kind does not match the engine setting.");
    }

    switch (kind)
    {
    case SettingType::kBinary:
        setting.SetBinary(value.at("binary").get<bool>());
        return;
    case SettingType::kChar:
        setting.SetChar(static_cast<char>(ReadInteger<std::int8_t>(value.at("integer"))));
        return;
    case SettingType::kUChar:
        setting.SetUChar(ReadInteger<std::uint8_t>(value.at("integer")));
        return;
    case SettingType::kInt:
        setting.SetInt(ReadInteger<std::int32_t>(value.at("integer")));
        return;
    case SettingType::kUInt:
        setting.SetUInt(ReadInteger<std::uint32_t>(value.at("integer")));
        return;
    case SettingType::kFloat:
        setting.SetFloat(ReadFiniteSettingFloat(value.at("float")));
        return;
    case SettingType::kString:
        SetEngineString(setting, value.at("text").get<std::string>());
        return;
    case SettingType::kRGB:
        setting.SetRGB(ReadColor<3>(value.at("color")));
        return;
    case SettingType::kRGBA:
        setting.SetRGBA(ReadColor<4>(value.at("color")));
        return;
    case SettingType::kNone:
        throw std::invalid_argument("Setting type is not writable.");
    }
}
}
