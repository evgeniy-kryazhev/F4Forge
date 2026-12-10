#include "../bindings/form_receiver.h"
#include "components.h"
#include <memory>

namespace f4forge::actors {
namespace {

std::unique_ptr<bindings::RegistrationScope> registrations;

const ComponentRegistration component({"actors.level",
    [](Channel& channel, const std::filesystem::path&) {
        auto scope = std::make_unique<bindings::RegistrationScope>(channel);
        bindings::Method<static_cast<std::int16_t (RE::Actor::*)()>(&RE::Actor::GetLevel)>(
            *scope, "actors.get_level", [&channel](const DataValue& value) {
                return bindings::ResolveForm<RE::Actor>(channel, value);
            }, {});
        registrations = std::move(scope);
    },
    [] { registrations.reset(); }});

}
}
