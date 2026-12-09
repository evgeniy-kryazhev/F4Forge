#include "components.h"
#include <utility>

namespace {

f4forge::Channel* activeChannel = nullptr;
std::uint64_t registration = 0;

const f4forge::ComponentRegistration component({
    "diagnostics.methods",
    [](f4forge::Channel& channel, const std::filesystem::path&) {
        registration = channel.Add("diagnostics.methods", [&channel](const f4forge::DataValue&) {
            auto methods = f4forge::DataValue::array();
            for (auto& method : channel.RegisteredMethods()) {
                methods.push_back(std::move(method));
            }
            return methods;
        });
        activeChannel = &channel;
    },
    [] {
        if (activeChannel != nullptr) {
            activeChannel->Remove(registration);
            activeChannel = nullptr;
            registration = 0;
        }
    }
});

}
