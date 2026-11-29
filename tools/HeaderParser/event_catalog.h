#pragma once

#include <clang-c/Index.h>
#include <filesystem>
#include <map>
#include <ostream>
#include <string>
#include <vector>

struct EventField {
    std::string name;
    std::string managedType;
    std::string pack;
    std::string unpack;
    bool additional = false;
};

struct InstanceEventSource {
    std::string owner;
    std::string field;
};

struct EventDeclaration {
    std::string nativeType;
    std::string managedName;
    std::string sourceMethod;
    bool isInputCallback;
    std::vector<EventField> fields;
    std::vector<std::string> omitted;
    std::map<std::string, InstanceEventSource> instanceSources;
    bool explicitSourceOnly = false;
};

class EventCatalog {
public:
    void ReadScope(CXCursor scope, const std::filesystem::path& includeRoot);
    void CompleteSinkPayloads();
    void Emit(std::ostream& header, std::ostream& native, std::ostream& managed, std::ostream& docs) const;
    std::size_t Size() const { return events_.size(); }

private:
    void ReadSource(CXCursor getter);
    void ReadInstanceSource(CXCursor owner, CXCursor member);
    void ReadInputCallback(CXCursor callback);
    EventDeclaration* AddEvent(CXType payload, std::string sourceMethod, bool isInputCallback);
    std::map<std::string, EventDeclaration> events_;
    std::map<std::string, std::string> sinkPayloads_;
    std::map<std::string, CXType> sinkTypes_;
    std::map<std::string, std::string> omittedSources_;
    std::map<std::string, std::string> skippedInputCallbacks_;
};
