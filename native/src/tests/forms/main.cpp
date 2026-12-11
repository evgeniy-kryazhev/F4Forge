#include "../../modules/forms/enumeration_routes.h"
#include "../../modules/forms/keyword_routes.h"
#include "../../modules/forms/object_mod_routes.h"
#include <iostream>
#include <stdexcept>
#include <string>

namespace {

using f4forge::Channel;
using f4forge::DataValue;
using f4forge::forms::FormIds;
using f4forge::forms::Session;

void Require(bool condition, const char* message)
{
    if (!condition) {
        throw std::runtime_error(message);
    }
}

DataValue Call(Channel& channel, const char* method, const DataValue& arguments)
{
    const auto& serializer = channel.Serializer();
    const auto request = serializer.Serialize({{"method", method}, {"arguments", arguments}});
    return serializer.Deserialize(channel.Call(request));
}

DataValue Value(Channel& channel, const char* method, const DataValue& arguments)
{
    const auto response = Call(channel, method, arguments);
    if (!response.at("success").get<bool>()) {
        throw std::runtime_error(method + std::string(" failed: ") + response.at("error").at("message").get<std::string>());
    }
    return response.at("value");
}

std::string Failure(Channel& channel, const char* method, const DataValue& arguments)
{
    const auto response = Call(channel, method, arguments);
    Require(!response.at("success").get<bool>(), "Expected the call to fail");
    return response.at("error").at("message").get<std::string>();
}

bool Contains(const std::string& text, const char* fragment)
{
    return text.find(fragment) != std::string::npos;
}

DataValue Description(std::uint32_t id)
{
    return {{"formId", id}, {"type", "WEAP"}, {"name", "Item " + std::to_string(id)}, {"editorId", ""},
        {"isReference", false}, {"isActor", false}, {"isActorValue", false}};
}

struct World {
    bool gameThread = true;
    Session session{[this] { return gameThread; }};

    World()
    {
        session.Ready(true);
    }

    std::uint64_t Generation() const
    {
        return session.Require();
    }
};

void KeywordsAndArguments()
{
    Channel channel;
    World world;
    int reads = 0;
    f4forge::forms::KeywordRoutes routes(channel, world.session, {
        [&](std::uint32_t id) {
            ++reads;
            return id == 10 ? FormIds{0x100, 0x200} : FormIds{};
        },
        [&](std::uint32_t id, std::uint32_t keyword) {
            ++reads;
            return id == 10 && keyword == 0x200;
        }});
    const auto generation = world.Generation();

    Require(Value(channel, "forms.keywords", {{"formId", 10}, {"session", generation}}) == DataValue({0x100, 0x200}),
        "Keyword IDs must be returned in order");
    Require(Value(channel, "forms.keywords", {{"formId", 11}, {"session", generation}}).empty(),
        "A form without keywords returns an empty list");
    Require(Value(channel, "forms.has_keyword",
                {{"formId", 10}, {"session", generation}, {"keywordFormId", 0x200}, {"keywordSession", generation}})
            == true,
        "An attached keyword must be reported");
    Require(Value(channel, "forms.has_keyword",
                {{"formId", 10}, {"session", generation}, {"keywordFormId", 0x300}, {"keywordSession", generation}})
            == false,
        "A missing keyword must be reported");
    Require(reads == 4, "Valid calls must reach the backend");

    Require(Contains(Failure(channel, "forms.keywords", {{"formId", 10}}), "session is required"),
        "The session is required");
    Require(Contains(Failure(channel, "forms.keywords", {{"formId", 10}, {"session", 0}}), "session must be nonzero"),
        "A zero session is rejected");
    Require(Contains(Failure(channel, "forms.keywords", {{"formId", -1}, {"session", generation}}), "unsigned"),
        "A negative form ID is rejected");
    Require(Contains(Failure(channel, "forms.keywords", {{"formId", 0}, {"session", generation}}), "nonzero"),
        "Form ID zero is rejected");
    Require(Contains(Failure(channel, "forms.keywords", {{"formId", "10"}, {"session", generation}}), "unsigned"),
        "A string form ID is rejected");
    Require(Contains(Failure(channel, "forms.has_keyword", {{"formId", 10}, {"session", generation}, {"keywordFormId", 1}}),
                "keywordSession is required"),
        "The keyword session is required");
    Require(Contains(Failure(channel, "forms.has_keyword",
                         {{"formId", 10}, {"session", generation}, {"keywordFormId", 1}, {"keywordSession", generation + 1}}),
                "expired game session"),
        "A keyword from another session is rejected");
    Require(reads == 4, "Rejected calls must not reach the backend");
}

void SessionAndThreadRejection()
{
    Channel channel;
    World world;
    int reads = 0;
    f4forge::forms::ObjectModRoutes routes(channel, world.session, {
        [&](std::uint32_t id) {
            ++reads;
            return DataValue{{"formId", id}, {"name", "Модуль ✓"}};
        },
        [&](std::uint32_t) {
            ++reads;
            return FormIds{0x30, 0x31};
        }});
    const auto generation = world.Generation();

    const auto mod = Value(channel, "forms.object_mod", {{"formId", 0x30}, {"session", generation}});
    Require(mod.at("name") == "Модуль ✓", "Unicode text must survive the channel");
    Require(Value(channel, "forms.object_mods_for_loose_mod", {{"formId", 0x20}, {"session", generation}})
            == DataValue({0x30, 0x31}),
        "Object mods for a loose mod must be returned");

    world.gameThread = false;
    Require(Contains(Failure(channel, "forms.object_mod", {{"formId", 0x30}, {"session", generation}}), "game thread"),
        "Off-thread calls are rejected");
    world.gameThread = true;

    world.session.Reset();
    Require(Contains(Failure(channel, "forms.object_mod", {{"formId", 0x30}, {"session", generation}}), "expired"),
        "A form from an earlier session is rejected");

    world.session.Ready(false);
    Require(Contains(Failure(channel, "forms.object_mods_for_loose_mod", {{"formId", 0x20}, {"session", generation}}),
                "unavailable"),
        "Calls are rejected while game data is not ready");
    Require(reads == 2, "Rejected calls must not reach the backend");
}

void Paging()
{
    Channel channel;
    World world;
    FormIds weapons;
    for (std::uint32_t id = 1; id <= 300; ++id) {
        weapons.push_back(id);
    }
    int typeReads = 0;
    f4forge::forms::EnumerationRoutes routes(channel, world.session, {
        [&](const std::string& type) {
            ++typeReads;
            if (type != "WEAP") {
                throw std::invalid_argument("Unknown form type: " + type);
            }
            return weapons;
        },
        [](std::uint32_t id) { return id == 0x50 ? FormIds{1, 999, 2} : FormIds{}; },
        [](std::uint32_t id, std::uint32_t item) { return id == 0x50 && item == 2; },
        [](std::uint32_t id) { return id == 999 ? DataValue(nullptr) : Description(id); }});
    const auto generation = world.Generation();

    const auto first = Value(channel, "forms.by_type", {{"type", "WEAP"}});
    Require(first.at("items").size() == f4forge::forms::DefaultPageSize, "The default page size is used");
    Require(first.at("items").front().at("formId") == 1, "The first page starts at the first form");
    Require(first.at("items").front().at("session") == generation, "Every description carries the session");
    Require(first.at("nextOffset") == f4forge::forms::DefaultPageSize, "The next offset follows the page");

    const auto last = Value(channel, "forms.by_type", {{"type", "WEAP"}, {"offset", 256}, {"limit", 256}});
    Require(last.at("items").size() == 44, "The last page holds the remaining forms");
    Require(last.at("nextOffset").is_null(), "The last page has no next offset");

    const auto beyond = Value(channel, "forms.by_type", {{"type", "WEAP"}, {"offset", 1000}});
    Require(beyond.at("items").empty() && beyond.at("nextOffset").is_null(), "An offset past the end is empty");

    const auto largest = Value(channel, "forms.by_type", {{"type", "WEAP"}, {"limit", f4forge::forms::MaxPageSize}});
    const auto bytes = channel.Serializer().Serialize(largest).size();
    Require(bytes < Channel::MaxMessageBytes / 4, "The largest page must stay well under the message limit");

    Require(Contains(Failure(channel, "forms.by_type", {{"type", "WEAP"}, {"limit", 0}}), "limit"), "Limit zero is rejected");
    Require(Contains(Failure(channel, "forms.by_type", {{"type", "WEAP"}, {"limit", 257}}), "limit"), "Oversized limits are rejected");
    Require(Contains(Failure(channel, "forms.by_type", {{"type", "WEAP"}, {"offset", -1}}), "offset"), "Negative offsets are rejected");
    Require(Contains(Failure(channel, "forms.by_type", {{"type", "weap"}}), "four-character"), "Lowercase types are rejected");
    Require(Contains(Failure(channel, "forms.by_type", {{"type", "WEAPON"}}), "four-character"), "Long types are rejected");
    Require(Contains(Failure(channel, "forms.by_type", {{"type", 5}}), "four-character"), "Non-string types are rejected");
    Require(typeReads == 4, "Rejected types must not reach the backend");
    Require(Contains(Failure(channel, "forms.by_type", {{"type", "ZZZZ"}}), "Unknown form type"),
        "Backend errors must reach the caller");

    const auto list = Value(channel, "forms.list", {{"formId", 0x50}, {"session", generation}, {"limit", 2}});
    Require(list.at("items").size() == 1 && list.at("items").front().at("formId") == 1,
        "Missing list entries are skipped");
    Require(list.at("nextOffset") == 2, "Paging counts list entries, not returned descriptions");
    const auto rest = Value(channel, "forms.list", {{"formId", 0x50}, {"session", generation}, {"offset", 2}});
    Require(rest.at("items").size() == 1 && rest.at("nextOffset").is_null(), "The rest of the list is returned");
    Require(Value(channel, "forms.list_contains",
                {{"formId", 0x50}, {"session", generation}, {"itemFormId", 2}, {"itemSession", generation}})
            == true,
        "List membership must be reported");
    Require(Contains(Failure(channel, "forms.list", {{"formId", 0x50}}), "session is required"),
        "Lists need a session");

    world.gameThread = false;
    Require(Contains(Failure(channel, "forms.by_type", {{"type", "WEAP"}}), "game thread"),
        "Enumeration requires the game thread");
}

void Lifetime()
{
    Channel channel;
    World world;
    bool rejected = false;
    try {
        f4forge::forms::KeywordRoutes incomplete(channel, world.session, {});
    } catch (const std::invalid_argument&) {
        rejected = true;
    }
    Require(rejected, "An incomplete backend is rejected");
    Require(channel.RegisteredMethods().empty(), "A rejected backend registers nothing");

    // The second route collides with an existing one; the first must be rolled back.
    const auto occupied = channel.Add("forms.has_keyword", [](const DataValue&) { return DataValue(false); });
    rejected = false;
    try {
        f4forge::forms::KeywordRoutes collision(channel, world.session,
            {[](std::uint32_t) { return FormIds{}; }, [](std::uint32_t, std::uint32_t) { return false; }});
    } catch (const std::invalid_argument&) {
        rejected = true;
    }
    Require(rejected, "A route name collision is rejected");
    Require(channel.RegisteredMethods().size() == 1, "A failed registration rolls back the routes it added");
    channel.Remove(occupied);

    {
        f4forge::forms::KeywordRoutes routes(channel, world.session,
            {[](std::uint32_t) { return FormIds{}; }, [](std::uint32_t, std::uint32_t) { return false; }});
        Require(channel.RegisteredMethods().size() == 2, "Keyword routes are registered");
    }
    Require(channel.RegisteredMethods().empty(), "Routes are removed on destruction");
    const auto response = Call(channel, "forms.keywords", {{"formId", 1}, {"session", 1}});
    Require(response.at("error").at("code") == "method_not_found", "Removed routes are unavailable");
}

}

int main()
{
    try {
        KeywordsAndArguments();
        SessionAndThreadRejection();
        Paging();
        Lifetime();
        std::cout << "Forms tests passed.\n";
        return 0;
    } catch (const std::exception& exception) {
        std::cerr << exception.what() << '\n';
        return 1;
    }
}
