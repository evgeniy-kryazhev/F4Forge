#include "settings.h"
#include <algorithm>
#include <cmath>
#include <limits>
#include <set>
#include <stdexcept>
#include <type_traits>
#include <utility>

namespace f4forge::dear_modding_ui
{
namespace
{
constexpr std::size_t MaxControls = 128;
constexpr std::size_t MaxOptions = 128;

struct WidgetScope
{
    abi::ClientHandle client;
    decltype(abi::Api::popId) close;
    ~WidgetScope() { close(client); }
};

float ReadFloat(const DataValue& value)
{
    if (!value.is_number())
    {
        throw std::invalid_argument("Expected a number for a float setting.");
    }
    const auto number = value.get<double>();
    constexpr auto limit = (std::numeric_limits<float>::max)();
    if (!std::isfinite(number) || number < -limit || number > limit)
    {
        throw std::invalid_argument("Float setting must be a finite 32-bit number.");
    }
    return static_cast<float>(number);
}

template <class T>
Slider<T> ReadSlider(const DataValue& object, T (*read)(const DataValue&))
{
    const Slider<T> slider{read(object.at("value")), read(object.at("min")), read(object.at("max"))};
    constexpr auto lowest = (std::numeric_limits<T>::lowest)() / 2;
    constexpr auto highest = (std::numeric_limits<T>::max)() / 2;
    if (slider.minimum < lowest || slider.maximum > highest || slider.minimum >= slider.maximum ||
        slider.value < slider.minimum || slider.value > slider.maximum)
    {
        throw std::invalid_argument("Slider bounds must be ordered, stay within half the type's range and contain the current value.");
    }
    return slider;
}

Choice ReadChoice(const DataValue& object)
{
    const auto selected = ReadId(object, "value");
    const auto& options = object.at("options");
    if (!options.is_array() || options.empty() || options.size() > MaxOptions)
    {
        throw std::invalid_argument("A choice requires between 1 and 128 options.");
    }
    Choice choice;
    std::set<std::string> ids;
    for (const auto& option : options)
    {
        auto id = ReadId(option, "id");
        if (!ids.insert(id).second)
        {
            throw std::invalid_argument("Choice option IDs must be unique.");
        }
        if (id == selected)
        {
            choice.selected = choice.options.size();
        }
        choice.options.push_back({std::move(id), ReadText(option, "label", 255)});
    }
    if (!ids.contains(selected))
    {
        throw std::invalid_argument("Choice value must name one of its options.");
    }
    return choice;
}

DataValue Draw(const abi::Api& api, abi::ClientHandle client, const char* label, bool& value)
{
    std::uint32_t checked = value;
    std::uint32_t changed = 0;
    Check(api.checkbox(client, label, &checked, &changed), "draw checkbox");
    if (changed == 0 || value == (checked != 0))
    {
        return nullptr;
    }
    value = checked != 0;
    return value;
}

template <class T>
DataValue Draw(const abi::Api& api, abi::ClientHandle client, const char* label, Slider<T>& slider)
{
    constexpr auto type = std::is_same_v<T, std::int32_t> ? abi::Int32 : abi::Single;
    constexpr auto size = static_cast<std::uint32_t>(sizeof(T));
    auto value = slider.value;
    std::uint32_t changed = 0;
    Check(api.slider(client, label, type, &value, size, &slider.minimum, size, &slider.maximum, size,
                     nullptr, abi::ClampSliderInput, &changed), "draw slider");
    if (changed == 0 || value == slider.value)
    {
        return nullptr;
    }
    slider.value = value;
    return value;
}

DataValue Draw(const abi::Api& api, abi::ClientHandle client, const char* label, Choice& choice)
{
    std::uint32_t visible = 0;
    const auto selected = choice.selected;
    Check(api.beginCombo(client, label, choice.options[selected].label.c_str(), 0, &visible), "open choice");
    if (!visible)
    {
        return nullptr;
    }
    const WidgetScope combo{client, api.endCombo};
    for (std::size_t index = 0; index < choice.options.size(); ++index)
    {
        const auto& option = choice.options[index];
        Check(api.pushId(client, option.id.c_str()), "scope choice option");
        const WidgetScope id{client, api.popId};
        std::uint32_t pressed = 0;
        Check(api.selectable(client, option.label.c_str(), index == selected, 0, {}, &pressed), "draw choice option");
        if (pressed)
        {
            choice.selected = index;
        }
    }
    if (choice.selected == selected)
    {
        return nullptr;
    }
    return choice.options[choice.selected].id;
}
}

std::string ReadId(const DataValue& object, const char* key, bool optional)
{
    auto id = ReadText(object, key, 127, optional);
    const auto valid = [](char character) {
        return (character >= 'a' && character <= 'z') || (character >= 'A' && character <= 'Z') ||
            (character >= '0' && character <= '9') || character == '.' || character == '_' || character == '-';
    };
    if (!std::ranges::all_of(id, valid))
    {
        throw std::invalid_argument(std::string(key) + " must be an ID containing only ASCII letters, digits, '.', '_' or '-'.");
    }
    return id;
}

std::string ReadText(const DataValue& object, const char* key, std::size_t maxBytes, bool optional)
{
    const auto found = object.find(key);
    if (optional && found == object.end())
    {
        return {};
    }
    auto value = object.at(key).get<std::string>();
    if ((!optional && value.empty()) || value.size() > maxBytes || value.find('\0') != std::string::npos)
    {
        throw std::invalid_argument(std::string("Invalid text in ") + key + ".");
    }
    return value;
}

std::int32_t ReadInt32(const DataValue& value)
{
    if (value.is_number_integer() &&
        (!value.is_number_unsigned() || value.get<std::uint64_t>() <= INT32_MAX))
    {
        const auto integer = value.get<std::int64_t>();
        if (integer >= INT32_MIN && integer <= INT32_MAX)
        {
            return static_cast<std::int32_t>(integer);
        }
    }
    throw std::invalid_argument("Expected a signed 32-bit integer.");
}

std::vector<Control> ReadControls(const DataValue& values)
{
    if (!values.is_array() || values.size() > MaxControls)
    {
        throw std::invalid_argument("Page fields must be an array of at most 128 controls.");
    }
    std::vector<Control> controls;
    controls.reserve(values.size());
    std::set<std::string> ids;
    for (const auto& field : values)
    {
        Control control{ReadId(field, "id"), ReadText(field, "label", 255), false};
        if (!ids.insert(control.id).second)
        {
            throw std::invalid_argument("Page control IDs must be unique.");
        }
        const auto type = field.at("type").get<std::string>();
        if (type == "bool")
        {
            control.value = field.at("value").get<bool>();
        }
        else if (type == "int")
        {
            control.value = ReadSlider(field, ReadInt32);
        }
        else if (type == "float")
        {
            control.value = ReadSlider(field, ReadFloat);
        }
        else if (type == "choice")
        {
            control.value = ReadChoice(field);
        }
        else
        {
            throw std::invalid_argument("Unknown page control type: " + type);
        }
        controls.push_back(std::move(control));
    }
    return controls;
}

std::vector<DataValue> DrawControls(const abi::Api& api, abi::ClientHandle client, std::vector<Control>& controls)
{
    std::vector<DataValue> edits;
    for (auto& control : controls)
    {
        Check(api.pushId(client, control.id.c_str()), "scope control");
        const WidgetScope id{client, api.popId};
        auto value = std::visit([&](auto& current) {
            return Draw(api, client, control.label.c_str(), current);
        }, control.value);
        if (!value.is_null())
        {
            edits.push_back({{"setting", control.id}, {"value", std::move(value)}});
        }
    }
    return edits;
}

void Check(abi::Result result, std::string_view operation)
{
    if (result == abi::RegistrationClosed)
    {
        throw std::runtime_error("Dear Modding UI registration is closed. Register new pages and categories at startup.");
    }
    if (result != abi::Success)
    {
        throw std::runtime_error("Dear Modding UI could not " + std::string(operation) + " (result " +
                                 std::to_string(result) + ").");
    }
}
}
