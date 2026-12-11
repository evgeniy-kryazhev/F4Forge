#pragma once

#include "abi.h"
#include "serialization.h"
#include <string>
#include <string_view>
#include <variant>
#include <vector>

namespace f4forge::dear_modding_ui
{
template <class T>
struct Slider
{
    T value;
    T minimum;
    T maximum;
};

struct Option
{
    std::string id;
    std::string label;
};

struct Choice
{
    std::vector<Option> options;
    std::size_t selected = 0;
};

struct Control
{
    std::string id;
    std::string label;
    std::variant<bool, Slider<std::int32_t>, Slider<float>, Choice> value;
};

std::string ReadId(const DataValue& object, const char* key, bool optional = false);
std::string ReadText(const DataValue& object, const char* key, std::size_t maxBytes, bool optional = false);
std::int32_t ReadInt32(const DataValue& value);
std::vector<Control> ReadControls(const DataValue& values);
std::vector<DataValue> DrawControls(const abi::Api& api, abi::ClientHandle client, std::vector<Control>& controls);
void Check(abi::Result result, std::string_view operation);
}
