#include "channel.h"

namespace f4forge {

std::vector<std::string> Channel::RegisteredMethods() const
{
    std::lock_guard lock(mutex_);
    std::vector<std::string> methods;
    methods.reserve(handlers_.size());
    for (const auto& entry : handlers_) {
        methods.push_back(entry.first);
    }
    return methods;
}

}
