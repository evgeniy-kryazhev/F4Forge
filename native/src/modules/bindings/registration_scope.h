#pragma once

#include "channel.h"
#include <utility>

namespace f4forge::bindings {

// Owns registrations, not the channel. Destroy before the channel and callback state.
// Construct a local scope during component startup; publish it only on success.
class RegistrationScope final {
public:
    explicit RegistrationScope(Channel& channel) : channel_(channel) {}
    ~RegistrationScope()
    {
        for (auto it = registrations_.rbegin(); it != registrations_.rend(); ++it) {
            channel_.Remove(*it);
        }
    }

    RegistrationScope(const RegistrationScope&) = delete;
    RegistrationScope& operator=(const RegistrationScope&) = delete;

    void Add(std::string name, Channel::Handler handler)
    {
        // Allocate tracking storage before publishing the callback.
        registrations_.push_back(0);
        try {
            registrations_.back() = channel_.Add(std::move(name), std::move(handler));
        } catch (...) {
            registrations_.pop_back();
            throw;
        }
    }

private:
    Channel& channel_;
    std::vector<std::uint64_t> registrations_;
};

}
