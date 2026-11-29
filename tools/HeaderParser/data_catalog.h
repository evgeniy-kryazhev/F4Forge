#pragma once

#include <clang-c/Index.h>
#include <map>
#include <ostream>
#include <set>
#include <string>
#include <vector>

class DataCatalog {
public:
    void ReadLayout(CXCursor record, const std::string& name);
    void Read(CXCursor cursor, const std::string& owner, const std::string& name,
        const std::set<std::string>& symbols, std::vector<std::string>& skipped);
    void Emit(std::ostream& native, std::ostream& managed, std::ostream& docs) const;

private:
    void EmitVTables(std::ostream& native, std::ostream& managed, std::ostream& docs) const;

    struct Member {
        std::string owner;
        std::string name;
        std::string type;
        std::string scalar;
        bool instance;
        bool writable;
        bool bitField;
        bool base;
    };

    struct Enumeration {
        std::string underlying;
        std::map<std::string, std::string> values;
    };

    std::map<std::string, Member> members_;
    std::set<std::string> vtableNames_;
    std::map<std::string, Enumeration> enums_;
    std::map<std::string, std::pair<long long, long long>> layouts_;
};
