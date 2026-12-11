#pragma once

#include "save_data_store.h"
#include "../forms/routes.h"
#include <functional>
#include <optional>

namespace f4forge::saves {

// Maps a form ID saved under the previous load order to the current one; nullopt
// when the form's plugin is no longer loaded. Throws when no saved game is loaded.
using ResolveFormId = std::function<std::optional<std::uint32_t>(std::uint32_t formId)>;

// Routes. pluginId is supplied by the SDK facade from the calling plugin; data is base64.
//   saves.set_data        {pluginId, key, data} -> true
//   saves.get_data        {pluginId, key} -> data or null
//   saves.remove_data     {pluginId, key} -> true when an entry was removed
//   saves.list_keys       {pluginId} -> [key], sorted
//   saves.list_plugins    {} -> [pluginId] of every plugin with saved data, sorted
//   saves.resolve_form_id {formId} -> current form ID, or null when its plugin is gone
class SaveDataRoutes final {
public:
    SaveDataRoutes(Channel& channel, SaveDataStore& store, ResolveFormId resolve);

private:
    SaveDataStore& store_;
    ResolveFormId resolve_;
    forms::RouteSet routes_;
};

}
