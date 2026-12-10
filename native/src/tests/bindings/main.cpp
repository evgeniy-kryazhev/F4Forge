#include "../../modules/bindings/method.h"
#include "../../modules/bindings/form_identity.h"
#include <iostream>
#include <limits>
#include <memory>
#include <stdexcept>

namespace {

using namespace f4forge;
using namespace f4forge::bindings;

void Require(bool condition, const char* message)
{
    if (!condition) {
        throw std::runtime_error(message);
    }
}

DataValue Call(Channel& channel, const char* name, const DataValue& arguments)
{
    const auto& serializer = channel.Serializer();
    return serializer.Deserialize(channel.Call(serializer.Serialize(
        DataValue{{"method", name}, {"arguments", arguments}})));
}

void Fails(Channel& channel, const char* name, const DataValue& arguments)
{
    Require(!Call(channel, name, arguments).at("success").get<bool>(), "Expected a failed call.");
}

std::int32_t Add(std::int16_t left, std::int16_t right)
{
    return static_cast<std::int32_t>(left) + static_cast<std::int32_t>(right);
}

float Echo(float value) { return value; }
std::string EchoString(std::string value) { return value; }
void NoResult() {}

struct Object {
    int value = 0;
    void Set(int next) { value = next; }
    int Get() const { return value; }
};

class PrefixedSerializer final : public IDataSerializer {
public:
    std::string_view Format() const noexcept override { return "test-prefixed"; }
    std::string Serialize(const DataValue& value) const override { return "@" + value.dump(); }
    DataValue Deserialize(std::string_view bytes) const override
    {
        if (!bytes.starts_with("@")) {
            throw std::invalid_argument("Missing prefix.");
        }
        return DataValue::parse(bytes.substr(1));
    }
};

void BindingTests(Channel& channel)
{
    bool allowed = true;
    auto guard = [&allowed](const DataValue&) {
        if (!allowed) {
            throw std::runtime_error("Operation is not available.");
        }
    };
    auto object = std::make_shared<Object>();
    const auto resolve = [object](const DataValue& value) {
        if (Codec<unsigned>::Decode(value.at("id")) != 1) {
            throw std::invalid_argument("Unknown object.");
        }
        return object;
    };
    {
        RegistrationScope scope(channel);
        Function<&Add, std::int16_t, std::int16_t>(scope, "test.add", guard, {"left", "right"});
        Function<&Echo, float>(scope, "test.float", guard, {"value"});
        Function<&EchoString, std::string>(scope, "test.string", guard, {"value"});
        Function<&NoResult>(scope, "test.void", guard, {});
        Method<&Object::Set, int>(scope, "test.set", resolve, {"value"});
        Method<&Object::Get>(scope, "test.get", resolve, {});

        Require(Call(channel, "test.add", {{"left", 2}, {"right", -7}}).at("value") == -5,
            "Free function invocation failed.");
        Fails(channel, "test.add", {{"left", 32768}, {"right", 1}});
        Fails(channel, "test.add", {{"left", 1.5}, {"right", 1}});
        Fails(channel, "test.add", {{"left", true}, {"right", 1}});
        Fails(channel, "test.add", {{"left", 1}});
        Fails(channel, "test.float", {{"value", 1e100}});
        Require(Call(channel, "test.float", {{"value", 1.25}}).at("value") == 1.25,
            "Floating point result mismatch.");
        const std::string text = "Привет";
        Require(Call(channel, "test.string", {{"value", text}}).at("value") == text,
            "String did not round trip.");
        Require(Call(channel, "test.void", nullptr).at("value").is_null(), "Void must return null.");
        allowed = false;
        Fails(channel, "test.void", nullptr);
        allowed = true;

        Require(Call(channel, "test.set", {{"id", 1}, {"value", 42}}).at("success") == true,
            "Member command failed.");
        Require(Call(channel, "test.get", {{"id", 1}}).at("value") == 42, "Member query failed.");
        Fails(channel, "test.set", {{"id", 2}, {"value", 99}});
        Fails(channel, "test.set", {{"id", -1}, {"value", 99}});
        Require(object->value == 42, "Failed call changed the object.");

        bool duplicateRejected = false;
        try {
            RegistrationScope failed(channel);
            Function<&NoResult>(failed, "test.temporary", guard, {});
            Function<&NoResult>(failed, "test.void", guard, {});
        } catch (const std::invalid_argument&) {
            duplicateRejected = true;
        }
        Require(duplicateRejected, "Duplicate route accepted.");
        Fails(channel, "test.temporary", nullptr);
        Require(Call(channel, "test.void", nullptr).at("success") == true,
            "Rollback removed an unrelated registration.");
    }
    Require(channel.RegisteredMethods().empty(), "Registration scope leaked handlers.");
}

void FormIdentityTests(Channel& channel)
{
    RegistrationScope scope(channel);
    scope.Add("forms.describe", [](const DataValue& arguments) -> DataValue {
        const auto identity = FormIdentity::Decode(arguments);
        if (identity.session != 7) {
            throw std::runtime_error("Expired game session.");
        }
        if (identity.formId != 42) {
            return nullptr;
        }
        return {{"formId", identity.formId}, {"session", identity.session}};
    });
    scope.Add("test.resolve", [&channel](const DataValue& arguments) -> DataValue {
        const auto identity = FormIdentity::Decode(arguments);
        RequireForm(channel, identity);
        return true;
    });
    Require(Call(channel, "test.resolve", {{"formId", 42}, {"session", 7}}).at("value") == true,
        "Nested form validation failed.");
    Fails(channel, "test.resolve", {{"formId", 42}, {"session", 6}});
    Fails(channel, "test.resolve", {{"formId", 42}, {"session", 0}});
    Fails(channel, "test.resolve", {{"formId", 0}, {"session", 7}});
    Fails(channel, "test.resolve", {{"formId", 43}, {"session", 7}});
    Fails(channel, "test.resolve", {{"formId", 42}});
    Fails(channel, "test.resolve", {{"formId", 4294967296ULL}, {"session", 7}});
}

}

int main()
{
    try {
        f4forge::Channel json;
        BindingTests(json);
        FormIdentityTests(json);
        f4forge::Channel prefixed(std::make_shared<PrefixedSerializer>());
        BindingTests(prefixed);
        FormIdentityTests(prefixed);
        std::cout << "Binding tests passed.\n";
        return 0;
    } catch (const std::exception& exception) {
        std::cerr << exception.what() << '\n';
        return 1;
    }
}
