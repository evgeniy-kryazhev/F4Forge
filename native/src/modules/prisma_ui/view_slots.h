#pragma once

#include <array>
#include <cstddef>
#include <cstdint>
#include <memory>
#include <mutex>
#include <stdexcept>
#include <string_view>

namespace f4forge::prisma_ui
{
template <class View, std::size_t Capacity>
class ViewSlots
{
public:
    template <class CreateView>
    void Create(const std::shared_ptr<View>& view, CreateView createView)
    {
        static_assert(noexcept(createView(view->slot)));
        view->slot = Reserve(view);
        view->handle = createView(view->slot);
        if (view->handle == 0)
        {
            // No listener was installed and no renderer view exists for a
            // DOM-ready callback. Only this reservation can be reused.
            std::scoped_lock lock(gate_);
            slots_[view->slot] = {};
            throw std::runtime_error("Prisma UI could not create the view.");
        }
        if (!Commit(*view))
        {
            throw std::runtime_error("Prisma UI returned an ambiguous view handle.");
        }
    }

    std::weak_ptr<View> Capture(std::size_t slot)
    {
        std::scoped_lock lock(gate_);
        return slots_[slot].view;
    }

    bool IsLive(std::size_t slot, const std::shared_ptr<View>& view)
    {
        std::scoped_lock lock(gate_);
        const auto& entry = slots_[slot];
        return entry.state == State::Live && entry.view == view;
    }

    std::shared_ptr<View> Find(std::string_view scope)
    {
        std::scoped_lock lock(gate_);
        for (const auto& entry : slots_)
        {
            if (entry.state == State::Live && entry.view->scope == scope)
            {
                return entry.view;
            }
        }
        return {};
    }

    void Retire(std::size_t slot)
    {
        std::scoped_lock lock(gate_);
        Retire(slots_[slot]);
    }

    void RetireAll()
    {
        std::scoped_lock lock(gate_);
        for (auto& entry : slots_)
        {
            Retire(entry);
        }
    }

    // Queue submission can fail. Keep the handle pending for another attempt,
    // independently of the owner and of the event runtime.
    std::uint64_t TakePending(std::size_t slot)
    {
        std::scoped_lock lock(gate_);
        auto& entry = slots_[slot];
        if (entry.state != State::Pending)
        {
            return 0;
        }
        entry.state = State::Queued;
        return entry.handle;
    }

    void Retry(std::size_t slot)
    {
        std::scoped_lock lock(gate_);
        auto& entry = slots_[slot];
        if (entry.state == State::Queued)
        {
            entry.state = State::Pending;
        }
    }

    template <class Destroy>
    void DestroyQueued(std::size_t slot, Destroy destroy)
    {
        {
            std::scoped_lock lock(gate_);
            if (slots_[slot].state != State::Queued)
            {
                return;
            }
            slots_[slot].state = State::Destroying;
        }
        // Create and destruction run on the game thread. Block reentrant
        // creation from inside renderer cleanup as well.
        destroy();
        std::scoped_lock lock(gate_);
        slots_[slot].handle = 0;
        slots_[slot].state = State::Spent;
    }

private:
    enum class State { Free, Creating, Live, Pending, Queued, Destroying, Spent, Ambiguous };

    struct Entry
    {
        std::shared_ptr<View> view;
        std::uint64_t handle = 0;
        State state = State::Free;
    };

    std::size_t Reserve(const std::shared_ptr<View>& view)
    {
        std::scoped_lock lock(gate_);
        std::size_t freeSlot = Capacity;
        for (std::size_t slot = 0; slot < Capacity; ++slot)
        {
            const auto& entry = slots_[slot];
            if (entry.state == State::Destroying)
            {
                throw std::runtime_error("Cannot create a Prisma view during renderer destruction.");
            }
            if (entry.view && entry.view->scope == view->scope)
            {
                throw std::invalid_argument("View scope already exists.");
            }
            if (freeSlot == Capacity && entry.state == State::Free)
            {
                freeSlot = slot;
            }
        }
        if (freeSlot == Capacity)
        {
            throw std::runtime_error("Prisma callback capacity exhausted; restart the game.");
        }
        slots_[freeSlot].view = view;
        slots_[freeSlot].state = State::Creating;
        return freeSlot;
    }

    bool Commit(const View& view)
    {
        std::scoped_lock lock(gate_);
        auto& entry = slots_[view.slot];
        for (auto& previous : slots_)
        {
            if (previous.handle == view.handle)
            {
                // The renderer returned an aliased handle. Neither view can be
                // updated or destroyed by that handle without risking the other.
                previous.state = State::Ambiguous;
                previous.view.reset();
                entry.state = State::Ambiguous;
                entry.view.reset();
                return false;
            }
        }
        entry.handle = view.handle;
        entry.state = State::Live;
        return true;
    }

    static void Retire(Entry& entry)
    {
        if (entry.state == State::Live)
        {
            entry.view.reset();
            entry.state = State::Pending;
        }
    }

    std::mutex gate_;
    std::array<Entry, Capacity> slots_;
};
}
