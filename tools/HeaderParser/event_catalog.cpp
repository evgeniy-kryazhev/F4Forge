#include "event_catalog.h"
#include "clang_helpers.h"
#include "managed_name.h"

#include <algorithm>
#include <optional>
#include <sstream>
#include <stdexcept>

namespace {

std::string QualifiedName(CXCursor declaration)
{
    std::string name;
    while (!clang_Cursor_isNull(declaration) && clang_getCursorKind(declaration) != CXCursor_TranslationUnit) {
        const auto part = Text(clang_getCursorSpelling(declaration));
        if (part.empty()) {
            return {};
        }
        name = name.empty() ? part : part + "::" + name;
        declaration = clang_getCursorSemanticParent(declaration);
    }
    return name;
}

std::optional<EventField> ReadField(CXCursor field, std::size_t index, bool inputSnapshot)
{
    auto name = Text(clang_getCursorSpelling(field));
    if (name.empty() || clang_getCXXAccessSpecifier(field) != CX_CXXPublic) {
        return std::nullopt;
    }
    auto value = "event." + name;
    const auto slot = "fields[" + std::to_string(index) + "]";
    name = ManagedIdentifier(name);
    auto type = clang_getCanonicalType(clang_getCursorType(field));
    const auto record = QualifiedName(clang_getTypeDeclaration(type));
    bool additional = false;
    if (type.kind == CXType_Record && record == "REX::TEnumSet") {
        additional = !inputSnapshot;
        type = clang_getCanonicalType(clang_Type_getTemplateArgumentAsType(type, 0));
        value += ".get()";
    }
    if (type.kind == CXType_Enum) {
        type = clang_getCanonicalType(clang_getEnumDeclIntegerType(clang_getTypeDeclaration(type)));
    }
    std::string managed;
    switch (type.kind) {
    case CXType_Bool:
        return EventField{name, "bool", "static_cast<std::uint64_t>(" + value + ")", slot + " != 0"};
    case CXType_SChar: managed = "sbyte"; break;
    case CXType_UChar: managed = "byte"; break;
    case CXType_Short: managed = "short"; break;
    case CXType_UShort: managed = "ushort"; break;
    case CXType_Int:
    case CXType_Long: managed = "int"; break;
    case CXType_UInt:
    case CXType_ULong: managed = "uint"; break;
    case CXType_LongLong: managed = "long"; break;
    case CXType_ULongLong: managed = "ulong"; break;
    case CXType_Float:
        return EventField{name, "float", "std::bit_cast<std::uint32_t>(" + value + ")",
            "System.BitConverter.UInt32BitsToSingle((uint)" + slot + ")"};
    case CXType_Pointer:
        additional = inputSnapshot;
        managed = "nint";
        break;
    case CXType_LValueReference:
        managed = "nint";
        value = "std::addressof(" + value + ")";
        additional = true;
        break;
    case CXType_Record:
        if (record == "RE::detail::BSFixedString") {
            const auto character = clang_Type_getTemplateArgumentAsType(type, 0);
            const auto decoder = character.kind == CXType_WChar ? "PtrToStringUni" : "PtrToStringUTF8";
            return EventField{name, "string?", "reinterpret_cast<std::uint64_t>(" + value + ".c_str())",
                "System.Runtime.InteropServices.Marshal." + std::string(decoder) + "((nint)" + slot + ")", true};
        }
        if (record == "RE::BSPointerHandle") {
            // get_handle is non-const. Copy the handle bits through the public C++ value type.
            return EventField{name, "uint", "decltype(" + value + ")(" + value + ").get_handle()", "(uint)" + slot, true};
        }
        if (inputSnapshot) {
            return std::nullopt;
        }
        managed = "nint";
        if (record == "RE::NiPointer") {
            value += ".get()";
        } else {
            value = "std::addressof(" + value + ")";
            additional = true;
        }
        break;
    default:
        return std::nullopt;
    }
    const auto cast = managed == "nint" ? "reinterpret_cast" : "static_cast";
    return EventField{name, managed, std::string(cast) + "<std::uint64_t>(" + value + ")",
        "unchecked((" + managed + ")" + slot + ")", additional};
}

void ReadFields(CXCursor definition, EventDeclaration& event)
{
    for (const auto member : Children(definition)) {
        const auto kind = clang_getCursorKind(member);
        if (kind == CXCursor_CXXBaseSpecifier) {
            const auto baseType = clang_getCanonicalType(clang_getCursorType(member));
            if (clang_getCXXAccessSpecifier(member) == CX_CXXPublic &&
                QualifiedName(clang_getTypeDeclaration(baseType)) == "RE::BSTValueEvent") {
                auto type = clang_getCanonicalType(clang_Type_getTemplateArgumentAsType(baseType, 0));
                if (type.kind == CXType_Enum) {
                    type = clang_getCanonicalType(clang_getEnumDeclIntegerType(clang_getTypeDeclaration(type)));
                }
                const auto slot = "fields[" + std::to_string(event.fields.size()) + "]";
                std::string managed;
                std::string decode;
                if (type.kind == CXType_Bool) {
                    managed = "bool";
                    decode = "(uint)" + slot + " != 0";
                } else if (type.kind == CXType_UInt || type.kind == CXType_Int) {
                    managed = type.kind == CXType_UInt ? "uint" : "int";
                    decode = "unchecked((" + managed + ")" + slot + ")";
                } else {
                    event.omitted.push_back("base " + Text(clang_getTypeSpelling(baseType)));
                    continue;
                }
                // Bit 32 distinguishes an absent value from false or numerical zero.
                event.fields.push_back({"Value", managed + "?",
                    "event.optionalValue.has_value() ? (std::uint64_t{1} << 32) | static_cast<std::uint32_t>(*event.optionalValue) : 0",
                    slot + " == 0 ? null : " + decode, true});
            } else if (clang_getCXXAccessSpecifier(member) == CX_CXXPublic) {
                ReadFields(clang_getCursorDefinition(clang_getTypeDeclaration(baseType)), event);
            } else {
                event.omitted.push_back("base " + Text(clang_getTypeSpelling(baseType)));
            }
        } else if (kind == CXCursor_FieldDecl) {
            if (auto field = ReadField(member, event.fields.size(), event.isInputCallback)) {
                event.fields.push_back(std::move(*field));
            } else {
                event.omitted.push_back(Text(clang_getCursorSpelling(member)));
            }
        }
    }
}

void EmitInputHandler(std::ostream& header, std::ostream& native, const std::vector<const EventDeclaration*>& inputs)
{
    native << "\nvoid RegisterCommonLibInputHandler()\n{\n";
    if (inputs.empty()) {
        native << "}\n";
        return;
    }
    header << R"(
class CommonLibInputHandler final : public RE::BSInputEventUser {
public:
    bool ShouldHandleEvent(const RE::InputEvent* event) override
    {
        if (!event) {
            return false;
        }
        switch (event->eventType.get()) {
)";
    for (const auto* input : inputs) {
        header << "        case " << input->nativeType << "::TYPE:\n";
    }
    header << "            return true;\n        default:\n            return false;\n        }\n    }\n";
    for (const auto* input : inputs) {
        header << "\n    void " << input->sourceMethod << "(const " << input->nativeType << "* event) override\n    {\n"
               << "        if (event) {\n            PublishCommonLibEvent(*event, nullptr);\n        }\n    }\n";
    }
    header << "};\n";
    native << R"(    auto* controls = RE::MenuControls::GetSingleton();
    if (!controls) {
        return;
    }
    static CommonLibInputHandler handler;
    for (const auto* existing : controls->handlers) {
        if (existing == &handler) {
            return;
        }
    }
    controls->RegisterHandler(&handler);
}
)";
}

}

void EventCatalog::ReadScope(CXCursor scope, const std::filesystem::path& includeRoot)
{
    const bool inputUser = Text(clang_getCursorSpelling(scope)) == "BSInputEventUser"
        && QualifiedName(scope) == "RE::BSInputEventUser";
    for (const auto child : Children(scope)) {
        const auto kind = clang_getCursorKind(child);
        const auto access = clang_getCXXAccessSpecifier(child);
        if (access == CX_CXXPrivate || access == CX_CXXProtected) {
            continue;
        }
        if (kind == CXCursor_CXXBaseSpecifier || kind == CXCursor_FieldDecl) {
            const auto base = clang_getCanonicalType(clang_getCursorType(child));
            if (QualifiedName(clang_getTypeDeclaration(base)) == "RE::BSTEventSink") {
                const auto payload = clang_getCanonicalType(clang_Type_getTemplateArgumentAsType(base, 0));
                const auto declaration = clang_getTypeDeclaration(payload);
                const auto type = Text(clang_getTypeSpelling(payload));
                sinkTypes_[type] = payload;
                sinkPayloads_[type] = clang_Cursor_isNull(clang_getCursorDefinition(declaration))
                    ? "The payload is forward-declared. A sink does not supply a live event source."
                    : "A sink consumes this payload. No public source getter, source field or source base was discovered.";
            }
            ReadInstanceSource(scope, child);
        }
        if (inputUser && kind == CXCursor_CXXMethod && clang_CXXMethod_isVirtual(child)) {
            ReadInputCallback(child);
        }
        if (kind == CXCursor_Namespace || kind == CXCursor_StructDecl || kind == CXCursor_ClassDecl) {
            if (clang_isCursorDefinition(child) && !Text(clang_getCursorSpelling(child)).empty()
                && clang_Cursor_isNull(clang_getSpecializedCursorTemplate(child))) {
                ReadScope(child, includeRoot);
            }
            continue;
        }
        if (kind != CXCursor_FunctionDecl && (kind != CXCursor_CXXMethod || !clang_CXXMethod_isStatic(child))) {
            continue;
        }
        if (Text(clang_getCursorSpelling(child)) != "GetEventSource" || clang_Cursor_getNumArguments(child) != 0) {
            continue;
        }
        CXFile file{};
        clang_getSpellingLocation(clang_getCursorLocation(child), &file, nullptr, nullptr, nullptr);
        const auto path = std::filesystem::absolute(Text(clang_getFileName(file))).lexically_normal();
        const auto relative = path.lexically_relative(includeRoot);
        if (!relative.empty() && *relative.begin() != "..") {
            ReadSource(child);
        }
    }
}

void EventCatalog::CompleteSinkPayloads()
{
    for (const auto& [name, type] : sinkTypes_) {
        if (name.starts_with("RE::") && events_.contains(name.substr(4))) {
            continue;
        }
        auto* event = AddEvent(type, {}, false);
        if (event) {
            event->explicitSourceOnly = true;
            event->instanceSources.emplace("ObserveSource", InstanceEventSource{"RE::BSTEventSource<" + event->nativeType + ">", {}});
        }
    }
}

void EventCatalog::ReadSource(CXCursor getter)
{
    const auto result = clang_getCanonicalType(clang_getCursorResultType(getter));
    if (result.kind != CXType_Pointer) {
        return;
    }
    const auto sourceType = clang_getCanonicalType(clang_getPointeeType(result));
    const auto source = QualifiedName(clang_getTypeDeclaration(sourceType));
    if (source != "RE::BSTEventSource" && source != "RE::BSTGlobalEvent::EventSource") {
        return;
    }
    AddEvent(clang_Type_getTemplateArgumentAsType(sourceType, 0), QualifiedName(getter), false);
}

void EventCatalog::ReadInstanceSource(CXCursor owner, CXCursor member)
{
    const auto type = clang_getCanonicalType(clang_getCursorType(member));
    if (QualifiedName(clang_getTypeDeclaration(type)) != "RE::BSTEventSource") {
        return;
    }
    const auto ownerName = QualifiedName(owner);
    const auto payload = clang_Type_getTemplateArgumentAsType(type, 0);
    auto* event = AddEvent(payload, {}, false);
    if (!event) {
        return;
    }
    std::string field;
    auto method = "Observe" + ManagedIdentifier(ownerName.substr(4));
    if (clang_getCursorKind(member) == CXCursor_FieldDecl) {
        field = Text(clang_getCursorSpelling(member));
        method += ManagedIdentifier(field);
    }
    event->instanceSources.emplace(method, InstanceEventSource{ownerName, field});
}

void EventCatalog::ReadInputCallback(CXCursor callback)
{
    const auto name = Text(clang_getCursorSpelling(callback));
    if (!name.starts_with("On") || !name.ends_with("Event") || clang_Cursor_getNumArguments(callback) != 1
        || clang_getCursorResultType(callback).kind != CXType_Void) {
        return;
    }
    const auto argument = clang_getCanonicalType(clang_getCursorType(clang_Cursor_getArgument(callback, 0)));
    if (argument.kind != CXType_Pointer) {
        return;
    }
    const auto payload = clang_getPointeeType(argument);
    if (!clang_isConstQualifiedType(payload)) {
        return;
    }
    const auto definition = clang_getCursorDefinition(clang_getTypeDeclaration(payload));
    if (clang_Cursor_isNull(definition)) {
        skippedInputCallbacks_[name] = "Forward-declared input payload";
        return;
    }
    const auto members = Children(definition);
    const bool hasTypeTag = std::ranges::any_of(members, [](CXCursor member) {
        return clang_getCursorKind(member) == CXCursor_VarDecl && clang_getCXXAccessSpecifier(member) == CX_CXXPublic
            && Text(clang_getCursorSpelling(member)) == "TYPE";
    });
    if (!hasTypeTag) {
        skippedInputCallbacks_[name] = "Missing public input event TYPE";
        return;
    }
    AddEvent(payload, name, true);
}

EventDeclaration* EventCatalog::AddEvent(CXType payloadType, std::string sourceMethod, bool isInputCallback)
{
    const auto payload = clang_getCanonicalType(payloadType);
    const auto definition = clang_getCursorDefinition(clang_getTypeDeclaration(payload));
    const auto declaration = clang_getTypeDeclaration(payload);
    const auto nativeType = QualifiedName(declaration);
    if (!nativeType.starts_with("RE::") || !clang_Cursor_isNull(clang_getSpecializedCursorTemplate(declaration))) {
        omittedSources_[Text(clang_getTypeSpelling(payload))] = "The event route requires a named RE record; the declaration is outside RE or requires template arguments.";
        return nullptr;
    }
    const auto route = nativeType.substr(4);
    const auto managedName = ManagedIdentifier(route);
    auto [found, inserted] = events_.try_emplace(route, EventDeclaration{nativeType, managedName, {}, false, {}, {}, {}});
    auto& event = found->second;
    if (inserted) {
        event.isInputCallback = isInputCallback;
        ReadFields(definition, event);
    }
    if (!sourceMethod.empty()) {
        if (!event.sourceMethod.empty() && event.sourceMethod != sourceMethod) {
            throw std::runtime_error("Multiple global event sources for " + nativeType);
        }
        event.sourceMethod = std::move(sourceMethod);
    }
    return &event;
}

void EventCatalog::Emit(std::ostream& header, std::ostream& native, std::ostream& managed, std::ostream& docs) const
{
    header << "\nnamespace f4forge {\n";
    managed << "\n/// <summary>Generated CommonLibF4 event payloads. Native addresses are borrowed.</summary>\n"
               "public static partial class Events\n{\n";
    docs << "\n## CommonLibF4 events\n\n" << events_.size()
         << " event payloads. Subscribe with `Bridge.On<T>(T.Name, handler)`. "
            "Handlers run on the notifying thread. Sender and nint fields are borrowed engine addresses.\n\n"
            "| Event name | Payload type | Copied fields | Omitted members |\n|---|---|---|---|\n";
    std::ostringstream explicitBodies;
    for (const auto& [route, event] : events_) {
        std::ostream& body = event.explicitSourceOnly ? explicitBodies : managed;
        const auto group = event.explicitSourceOnly ? "SourceEvents." : "Events.";
        header << "\ntemplate <>\nstruct EventBinding<" << event.nativeType << "> {\n"
               << "    static constexpr auto Name = \"" << route << "\";\n"
               << "    static std::array<std::uint64_t, " << event.fields.size() << "> Snapshot("
               << "[[maybe_unused]] const " << event.nativeType << "& event)\n    {\n        return {\n";
        body << "    /// <summary>Snapshot of " << event.nativeType << ".</summary>\n"
                << "    public readonly record struct " << event.managedName << '(';
        docs << "| `" << route << "` | `" << group << event.managedName << "` | ";
        bool firstParameter = true;
        for (std::size_t index = 0; index < event.fields.size(); ++index) {
            const auto& field = event.fields[index];
            if (index > 0) {
                docs << ", ";
            }
            if (!field.additional) {
                if (!firstParameter) {
                    body << ", ";
                }
                body << field.managedType << ' ' << field.name;
                firstParameter = false;
            }
            docs << '`' << field.managedType << ' ' << field.name << '`';
            header << "            " << field.pack << ",\n";
        }
        docs << " | ";
        for (const auto& omitted : event.omitted) {
            docs << '`' << omitted << "` ";
        }
        docs << " |\n";
        body << ")\n    {\n        /// <summary>Event name for Bridge.On.</summary>\n"
                << "        public const string Name = \"" << route << "\";\n";
        for (const auto& field : event.fields) {
            if (field.additional) {
                body << "        /// <summary>Projected native event member.</summary>\n"
                        << "        public " << field.managedType << ' ' << field.name << " { get; init; }\n";
            }
        }
        for (const auto& [method, source] : event.instanceSources) {
            body << "        /// <summary>Forward events from this live source for its lifetime. Repeated registration is idempotent.</summary>\n"
                    << "        public static void " << method << "(nint owner) =>\n"
                    << "            global::F4Forge.Bridge.Bridge.InvokeVoid(\"" << event.managedName << "." << method << "\", owner);\n";
        }
        body << "    }\n\n";
        header << "        };\n    }\n};\n";
    }
    managed << "}\n\n/// <summary>Events requiring a caller-supplied, live native event source.</summary>\npublic static class SourceEvents\n{\n"
            << explicitBodies.str() << "}\n\npublic static partial class Bridge\n{\n"
               "    private static void PublishCommonLibEvent(string name, object? sender, System.ReadOnlySpan<ulong> fields)\n"
               "    {\n        switch (name)\n        {\n";
    std::vector<const EventDeclaration*> inputs;
    native << "\nnamespace f4forge {\nvoid RegisterCommonLibEventSinks()\n{\n";
    for (const auto& [route, event] : events_) {
        const auto payload = (event.explicitSourceOnly ? "SourceEvents." : "Events.") + event.managedName;
        managed << "            case " << payload << ".Name when fields.Length == " << event.fields.size() << ":\n"
                << "                Publish(name, sender, new " << payload << '(';
        bool firstParameter = true;
        for (const auto& field : event.fields) {
            if (!field.additional) {
                if (!firstParameter) {
                    managed << ", ";
                }
                managed << field.unpack;
                firstParameter = false;
            }
        }
        managed << ")";
        if (std::ranges::any_of(event.fields, &EventField::additional)) {
            managed << " { ";
            for (const auto& field : event.fields) {
                if (field.additional) {
                    managed << field.name << " = " << field.unpack << ", ";
                }
            }
            managed << "}";
        }
        managed << ");\n                break;\n";
        if (event.isInputCallback) {
            inputs.push_back(&event);
            continue;
        }
        if (event.sourceMethod.empty()) {
            continue;
        }
        native << "    if (auto* source = " << event.sourceMethod << "()) {\n"
               << "        source->RegisterSink(&CommonLibEventSink<" << event.nativeType << ">::Instance());\n    }\n";
    }
    native << "}\n";
    native << "void RegisterCommonLibSourceBindings(MethodRegistry& registry)\n{\n";
    docs << "\n### Instance event sources\n\nCall the observer on the notifying thread with a live owner address. "
            "Subscribe with Bridge.On. The sender is the event-source subobject. The engine owns the source and its sink list.\n\n";
    for (const auto& [route, event] : events_) {
        for (const auto& [method, source] : event.instanceSources) {
            native << "    registry.Register(\"" << event.managedName << "." << method << "\", bindings::Call<+[]("
                   << source.owner << "& owner) {\n";
            if (source.field.empty()) {
                native << "        auto& source = static_cast<RE::BSTEventSource<" << event.nativeType << ">&>(owner);\n";
            } else {
                native << "        auto& source = owner." << source.field << ";\n";
            }
            native << "        source.RegisterSink(&CommonLibEventSink<" << event.nativeType << ">::Instance());\n"
                   << "    }, " << source.owner << "&>);\n";
            docs << "- `" << (event.explicitSourceOnly ? "SourceEvents." : "Events.") << event.managedName << "." << method << "(owner)` accepts `" << source.owner << "*`.\n";
        }
    }
    native << "}\n";
    docs << "\n### Payloads requiring a caller-supplied source\n\n";
    for (const auto& [payload, reason] : sinkPayloads_) {
        if (!payload.starts_with("RE::") || !events_.contains(payload.substr(4)) || events_.at(payload.substr(4)).explicitSourceOnly) {
            docs << "- `" << payload << "` — " << reason << "\n";
        }
    }
    for (const auto& [payload, reason] : omittedSources_) {
        docs << "- `" << payload << "` — " << reason << "\n";
    }
    EmitInputHandler(header, native, inputs);
    header << "}\n";
    native << "}\n";
    if (!skippedInputCallbacks_.empty()) {
        docs << "\n### Skipped input callbacks\n\n";
        for (const auto& [name, reason] : skippedInputCallbacks_) {
            docs << "- `" << name << "` — " << reason << "\n";
        }
    }
    managed << "            default:\n                throw new System.ArgumentException($\"Unknown CommonLib event or invalid field count: '{name}'.\");\n"
               "        }\n    }\n}\n";
}
