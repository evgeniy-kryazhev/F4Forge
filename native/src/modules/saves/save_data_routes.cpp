#include "save_data_routes.h"
#include "base64.h"
#include <stdexcept>

namespace f4forge::saves {
namespace {

std::string ReadText(const DataValue& arguments, const char* name)
{
    if (!arguments.is_object() || !arguments.contains(name) || !arguments.at(name).is_string()) {
        throw std::invalid_argument(std::string(name) + " must be a string.");
    }
    return arguments.at(name).get<std::string>();
}

std::string ReadPluginId(const DataValue& arguments)
{
    auto pluginId = ReadText(arguments, "pluginId");
    CheckPluginId(pluginId);
    return pluginId;
}

std::string ReadKey(const DataValue& arguments)
{
    auto key = ReadText(arguments, "key");
    CheckKey(key);
    return key;
}

DataValue TextList(const std::vector<std::string>& values)
{
    auto list = DataValue::array();
    for (const auto& value : values) {
        list.push_back(value);
    }
    return list;
}

}

SaveDataRoutes::SaveDataRoutes(Channel& channel, SaveDataStore& store, ResolveFormId resolve)
    : store_(store), resolve_(std::move(resolve)), routes_(channel)
{
    if (!resolve_) {
        throw std::invalid_argument("A form ID resolver is required.");
    }
    routes_.Add("saves.set_data", [this](const DataValue& arguments) {
        const auto pluginId = ReadPluginId(arguments);
        const auto key = ReadKey(arguments);
        auto data = DecodeBase64(ReadText(arguments, "data"));
        store_.Set(pluginId, key, std::move(data));
        return DataValue(true);
    });
    routes_.Add("saves.get_data", [this](const DataValue& arguments) {
        const auto pluginId = ReadPluginId(arguments);
        const auto data = store_.Get(pluginId, ReadKey(arguments));
        return data ? DataValue(EncodeBase64(*data)) : DataValue(nullptr);
    });
    routes_.Add("saves.remove_data", [this](const DataValue& arguments) {
        const auto pluginId = ReadPluginId(arguments);
        return DataValue(store_.Remove(pluginId, ReadKey(arguments)));
    });
    routes_.Add("saves.list_keys", [this](const DataValue& arguments) {
        return TextList(store_.Keys(ReadPluginId(arguments)));
    });
    routes_.Add("saves.list_plugins", [this](const DataValue&) {
        return TextList(store_.PluginIds());
    });
    routes_.Add("saves.resolve_form_id", [this](const DataValue& arguments) {
        const auto resolved = resolve_(forms::RequiredFormId(arguments, "formId"));
        return resolved ? DataValue(*resolved) : DataValue(nullptr);
    });
}

}
