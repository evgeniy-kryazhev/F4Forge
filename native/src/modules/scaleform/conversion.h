#pragma once

#include "serialization.h"
#include <algorithm>
#include <cstddef>
#include <cstdint>
#include <limits>
#include <stdexcept>
#include <string>
#include <vector>

namespace f4forge::scaleform
{
class ConversionBudget
{
public:
    struct Limits
    {
        std::size_t nodes = 65'537;
        std::size_t stringBytes = 512 * 1024;
        std::size_t outputBytes = 1024 * 1024;
    };

    ConversionBudget() : ConversionBudget(Limits{}) {}
    explicit ConversionBudget(Limits limits) : remaining_(limits) {}

    void Visit(unsigned depth)
    {
        if (depth > 32)
        {
            throw std::invalid_argument("Scaleform value exceeds the nesting limit.");
        }
        RequireNodes(1);
        --remaining_.nodes;
        remaining_.outputBytes -= NodeCost;
    }

    void CheckArray(std::size_t size) const
    {
        if (size > 65'536)
        {
            throw std::invalid_argument("Scaleform array is too large.");
        }
        // Every direct child costs at least one node, even if its own
        // contents have not yet been visited.
        RequireNodes(size);
    }

    void CopyString(std::size_t bytes)
    {
        if (bytes > remaining_.stringBytes)
        {
            throw std::invalid_argument("Scaleform conversion exceeds the cumulative string byte limit.");
        }
        if (bytes > remaining_.outputBytes)
        {
            throw std::invalid_argument("Scaleform conversion exceeds the estimated output size limit.");
        }
        remaining_.stringBytes -= bytes;
        remaining_.outputBytes -= bytes;
    }

    std::size_t MeasureString(const char* text)
    {
        if (text == nullptr)
        {
            throw std::runtime_error("Cannot read a null Scaleform string pointer.");
        }
        const auto limit = std::min(remaining_.stringBytes, remaining_.outputBytes);
        std::size_t length = 0;
        while (text[length] != '\0')
        {
            if (length == limit)
            {
                if (remaining_.stringBytes == limit)
                {
                    throw std::invalid_argument("Scaleform conversion exceeds the cumulative string byte limit.");
                }
                throw std::invalid_argument("Scaleform conversion exceeds the estimated output size limit.");
            }
            ++length;
        }
        CopyString(length);
        return length;
    }

private:
    // A fixed overhead per copied value plus raw string bytes. This is a work
    // estimate, independent of the serializer and its envelope or escaping.
    static constexpr std::size_t NodeCost = 12;

    void RequireNodes(std::size_t count) const
    {
        if (count > remaining_.nodes)
        {
            throw std::invalid_argument("Scaleform conversion exceeds the total node limit.");
        }
        if (count > remaining_.outputBytes / NodeCost)
        {
            throw std::invalid_argument("Scaleform conversion exceeds the estimated output size limit.");
        }
    }

    Limits remaining_;
};

template <class Value>
DataValue Read(const Value& value, ConversionBudget& budget, unsigned depth = 0)
{
    budget.Visit(depth);
    if (value.IsUndefined() || value.GetType() == Value::ValueType::kNull)
    {
        return nullptr;
    }
    if (value.IsBoolean())
    {
        return value.GetBoolean();
    }
    if (value.IsInt())
    {
        return value.GetInt();
    }
    if (value.IsUInt())
    {
        return value.GetUInt();
    }
    if (value.IsNumber())
    {
        return value.GetNumber();
    }
    if (value.IsString())
    {
        const auto* text = value.GetString();
        return std::string(text, budget.MeasureString(text));
    }
    if (value.IsArray())
    {
        const auto size = value.GetArraySize();
        budget.CheckArray(size);
        auto result = DataValue::array();
        for (std::uint32_t index = 0; index < size; ++index)
        {
            Value item;
            if (!value.GetElement(index, &item))
            {
                throw std::runtime_error("Cannot read Scaleform array element.");
            }
            result.push_back(Read(item, budget, depth + 1));
        }
        return result;
    }
    throw std::invalid_argument("Only copied primitive values and arrays can leave a Scaleform movie.");
}

template <class Value, class Movie>
Value Write(Movie& movie, const DataValue& value, ConversionBudget& budget, unsigned depth = 0)
{
    budget.Visit(depth);
    if (value.is_null())
    {
        return Value(nullptr);
    }
    if (value.is_boolean())
    {
        return Value(value.get<bool>());
    }
    if (value.is_number())
    {
        constexpr auto maximum = (std::numeric_limits<std::int32_t>::max)();
        constexpr auto minimum = (std::numeric_limits<std::int32_t>::min)();
        if (value.is_number_unsigned())
        {
            const auto number = value.get<std::uint64_t>();
            if (number <= static_cast<std::uint64_t>(maximum))
            {
                return Value(static_cast<std::int32_t>(number));
            }
        }
        else if (value.is_number_integer())
        {
            const auto number = value.get<std::int64_t>();
            if (number >= minimum && number <= maximum)
            {
                return Value(static_cast<std::int32_t>(number));
            }
        }
        return Value(value.get<double>());
    }
    if (value.is_string())
    {
        const auto& text = value.get_ref<const std::string&>();
        budget.CopyString(text.size());
        Value result;
        // Ask the movie to own the string rather than borrowing the input.
        movie.asMovieRoot->CreateString(&result, text.c_str());
        return result;
    }
    if (value.is_array())
    {
        budget.CheckArray(value.size());
        Value result;
        movie.CreateArray(&result);
        if (!result.IsArray())
        {
            throw std::runtime_error("Cannot create a Scaleform array.");
        }
        for (const auto& item : value)
        {
            if (!result.PushBack(Write<Value>(movie, item, budget, depth + 1)))
            {
                throw std::runtime_error("Cannot write Scaleform array element.");
            }
        }
        return result;
    }
    throw std::invalid_argument("Expected a primitive Scaleform value or array.");
}

template <class Value, class Movie>
std::vector<Value> WriteArguments(Movie& movie, const DataValue& arguments, ConversionBudget& budget)
{
    if (!arguments.is_array())
    {
        throw std::invalid_argument("Expected an array of Scaleform arguments.");
    }
    budget.CheckArray(arguments.size());
    std::vector<Value> result;
    for (const auto& argument : arguments)
    {
        result.push_back(Write<Value>(movie, argument, budget));
    }
    return result;
}
}
