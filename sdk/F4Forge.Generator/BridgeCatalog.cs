using System.Text;
using CppSharp.Parser.AST;
using static F4Forge.Generator.CppSharpDeclarations;

namespace F4Forge.Generator;

internal sealed class BridgeCatalog(HashSet<string> symbols)
{
    private readonly SortedDictionary<string, Entry> methods = new(StringComparer.Ordinal);
    private readonly SortedSet<string> gaps = new(StringComparer.Ordinal);
    private readonly DataCatalog data = new();
    private readonly EventCatalog events = new();
    private readonly PluginCatalog plugins = new();

    private sealed record Callback(BridgeType Result, BridgeType[] Parameters, string Native);
    private sealed record Entry(Function Function, BridgeType Result, List<BridgeType> Parameters,
        Dictionary<int, Callback> Callbacks, string Qualifiers);
    public int MethodCount => methods.Count;

    private readonly Dictionary<nint, string> unitFiles = [];

    public void Read(TranslationUnit unit)
    {
        plugins.Read(unit);
        unitFiles[unit.__Instance] = Path.GetFileName(unit.FileName);
        Read((DeclarationContext)unit);
    }

    private void Read(DeclarationContext scope)
    {
        foreach (var nested in Elements(scope.NamespacesCount, scope.GetNamespaces))
        {
            Read(nested);
        }
        foreach (var record in ConcreteClasses(scope).Concat(Elements(scope.ClassesCount, scope.GetClasses)))
        {
            if (record.IsIncomplete)
            {
                continue;
            }
            if (BridgeType.IsNameable(record))
            {
                data.Add(record);
                events.Read(record);
            }
            else
            {
                Gap(record, "enclosing class is dependent, unnamed or inaccessible");
                foreach (var field in Elements(record.FieldsCount, record.GetFields))
                {
                    Gap(field, "enclosing class is dependent, unnamed or inaccessible");
                }
            }
            foreach (var method in Elements(record.MethodsCount, record.GetMethods))
            {
                ReadMethod(method, record);
            }
            Read(record);
        }
        foreach (var enumeration in Elements(scope.EnumsCount, scope.GetEnums))
        {
            if (!enumeration.IsIncomplete && BridgeType.IsNameable(enumeration))
            {
                data.Add(enumeration);
            }
            else
            {
                Gap(enumeration, "incomplete, dependent, unnamed or inaccessible enum");
            }
        }
        foreach (var function in Elements(scope.FunctionsCount, scope.GetFunctions))
        {
            events.Read(function);
            ReadMethod(function);
        }
        foreach (var template in Elements(scope.TemplatesCount, scope.GetTemplates))
        {
            Gap(template, "template requires concrete arguments");
        }
        foreach (var variable in Elements(scope.VariablesCount, scope.GetVariables))
        {
            if (!data.ReadVariable(variable, symbols))
            {
                Gap(variable, "static storage requires a native data adapter");
            }
        }
    }

    private void Gap(Declaration declaration, string reason)
    {
        var scope = declaration;
        while (scope.Namespace is not null && scope.Kind != DeclarationKind.TranslationUnit)
        {
            scope = scope.Namespace;
        }
        var file = unitFiles.GetValueOrDefault(scope.__Instance, "unknown");
        gaps.Add($"{declaration.QualifiedName()} ({file}:{declaration.LineNumberStart}) — {reason}");
    }

    private static string? ManagedMethod(Function function)
    {
        if (function is Method { MethodKind: CXXMethodKind.Constructor })
        {
            return "Create";
        }
        if (function is Method { MethodKind: CXXMethodKind.Conversion })
        {
            return "Convert";
        }
        if (!function.Name.StartsWith("operator", StringComparison.Ordinal))
        {
            return BridgeType.IsIdentifier(function.Name) ? ManagedIdentifier(function.Name) : null;
        }
        return function.Name["operator".Length..].Trim() switch
        {
            "()" => "OperatorCall", "[]" => "OperatorIndex", "->" => "OperatorArrow",
            "==" => "OperatorEqual", "!=" => "OperatorNotEqual", "<" => "OperatorLess", ">" => "OperatorGreater",
            "<=" => "OperatorLessEqual", ">=" => "OperatorGreaterEqual", "=" => "OperatorAssign",
            "+" => "OperatorAdd", "-" => "OperatorSubtract", "*" => "OperatorMultiply", "/" => "OperatorDivide",
            "+=" => "OperatorAddAssign", "-=" => "OperatorSubtractAssign", "*=" => "OperatorMultiplyAssign", "/=" => "OperatorDivideAssign",
            "++" => "OperatorIncrement", "--" => "OperatorDecrement", "new" => "OperatorNew", "delete" => "OperatorDelete",
            "new[]" => "OperatorNewArray", "delete[]" => "OperatorDeleteArray", _ => null,
        };
    }

    private void ReadMethod(Function function, Class? owner = null)
    {
        if (function.IsImplicit && function is not Method { MethodKind: CXXMethodKind.Constructor })
        {
            return;
        }
        if (function.IsImplicit && owner is { IsDynamic: true } && function is Method { IsCopyConstructor: true } or Method { IsMoveConstructor: true })
        {
            Gap(function, "implicit copying or moving of a polymorphic game object has no ownership projection");
            return;
        }
        if (function.IsImplicit && owner is { HasNonTrivialDestructor: true } && !symbols.Contains(function.Mangled) &&
            !(function is Method { IsCopyConstructor: true } &&
                owner is ClassTemplateSpecialization { SpecializationKind: TemplateSpecializationKind.ExplicitInstantiationDeclaration, HasNonTrivialCopyConstructor: false }))
        {
            Gap(function, "implicit construction with nontrivial destruction has no implementation in the supplied archive");
            return;
        }
        if (function.IsDeleted || function.IsDependent)
        {
            Gap(function, function.IsDeleted ? "deleted function" : "open template requires concrete arguments");
            return;
        }
        if (owner is ClassTemplateSpecialization { SpecializationKind: TemplateSpecializationKind.ImplicitInstantiation }
            && !symbols.Contains(function.Mangled))
        {
            // Instantiating a class for layout does not instantiate its member bodies.
            Gap(function, "implicit specialization has no member implementation in the supplied archive");
            return;
        }
        if (ManagedMethod(function) is null)
        {
            Gap(function, "special member has no callable bridge projection");
            return;
        }
        if (function.Access != AccessSpecifier.Public || !BridgeType.IsNameable(function.Namespace))
        {
            Gap(function, $"inaccessible or unnamed C++ declaration ({function.Access})");
            return;
        }
        if (!function.IsInline && !function.IsConstExpr && !function.IsDefaulted && function is not Method { IsVirtual: true } && !symbols.Contains(function.Mangled))
        {
            Gap(function, "no inline implementation or symbol in the supplied native archive");
            return;
        }
        if (function.IsConstExpr && !function.IsDefaulted && !function.IsImplicit &&
            string.IsNullOrWhiteSpace(function.Body) && function.DebugText?.Contains('{') != true &&
            !symbols.Contains(function.Mangled))
        {
            Gap(function, "constexpr declaration has no visible definition or symbol in the native archive");
            return;
        }
        var constructor = function is Method { MethodKind: CXXMethodKind.Constructor };
        BridgeType? Infer(QualifiedType type, string selector, bool returnValue = false)
        {
            if (constructor || function is Method { IsVolatile: true } or Method { RefQualifier: not RefQualifierKind.None })
            {
                return null;
            }
            var siblings = owner is null
                ? Elements(function.Namespace.FunctionsCount, function.Namespace.GetFunctions)
                : Elements(owner.MethodsCount, owner.GetMethods).Cast<Function>();
            if (siblings.Count(sibling => sibling.Name == function.Name) != 1)
            {
                return null;
            }
            var view = BridgeType.Desugar(type.Type);
            var indirect = false;
            while (view is PointerType pointer)
            {
                indirect = true;
                view = BridgeType.Desugar(pointer.QualifiedPointee.Type);
            }
            if (view is not TemplateSpecializationType && view is not TagType { Declaration.Kind: DeclarationKind.ClassTemplateSpecialization })
            {
                return null;
            }
            var native = $"decltype(bindings::SignatureOf(&::{function.QualifiedName()}))::{selector}";
            return new BridgeType(native, returnValue && !indirect ? "NativeValue" : "nint");
        }
        if (constructor && (owner is null || owner.IsAbstract ||
            Elements(owner.MethodsCount, owner.GetMethods).Any(method => method.MethodKind == CXXMethodKind.Destructor &&
                (method.IsDeleted || method.Access != AccessSpecifier.Public || (!method.IsInline && !method.IsImplicit && !symbols.Contains(method.Mangled))))))
        {
            Gap(function, "the value is abstract or lacks an accessible linked destructor");
            return;
        }
        var resultType = function is Method { MethodKind: CXXMethodKind.Conversion } conversion ? conversion.ConversionType : function.ReturnType;
        var result = constructor ? new BridgeType(owner!.QualifiedName(), "NativeValue") :
            BridgeType.From(resultType, result: true) ?? Infer(resultType, "Return", returnValue: true);
        if (result is null)
        {
            Gap(function, "return type has no bridge representation");
            return;
        }
        if (!constructor && result.Managed == "NativeValue" && BridgeType.Desugar(function.ReturnType.Type) is TagType resultTag)
        {
            var declaration = resultTag.Declaration;
            var definition = Elements(declaration.Namespace.ClassesCount, declaration.Namespace.GetClasses)
                .FirstOrDefault(record => record.Name == declaration.Name && !record.IsIncomplete);
            if (definition is null || definition.IsAbstract)
            {
                Gap(function, "the declared by-value return is incomplete or abstract");
                return;
            }
        }
        var parameters = new List<BridgeType>();
        var callbacks = new Dictionary<int, Callback>();
        foreach (var argument in Elements(function.ParametersCount, function.GetParameters))
        {
            var type = BridgeType.ParameterType(argument.QualifiedType) ?? Infer(argument.QualifiedType, $"Argument<{parameters.Count}>");
            if (type is null && !constructor && ReadCallback(argument) is { } callback)
            {
                callbacks.Add(parameters.Count, callback);
                type = new BridgeType(callback.Native, "bool");
            }
            if (type is null)
            {
                Gap(function, $"parameter {argument.Name} has no bridge representation");
                return;
            }
            parameters.Add(type);
        }

        var qualifiers = "";
        if (function.IsVariadic && (constructor || callbacks.Count != 0 || result.Managed == "NativeValue" ||
            parameters.Any(type => type.Managed == "nint" && !type.Native.EndsWith('*') && !type.Native.EndsWith('&'))))
        {
            Gap(function, "variadic bridge supports fixed scalar, pointer and reference arguments and scalar or void results");
            return;
        }
        if (function is Method method)
        {
            if (method.IsConst)
            {
                qualifiers += " const";
            }
            if (method.IsVolatile)
            {
                qualifiers += " volatile";
            }
            qualifiers += method.RefQualifier switch
            {
                RefQualifierKind.LValue => " &",
                RefQualifierKind.RValue => " &&",
                _ => ""
            };
        }
        var signature = string.Join(", ", parameters.Select(parameter => parameter.Native));
        if (function.IsVariadic)
        {
            signature = signature.Length == 0 ? "..." : signature + ", ...";
        }
        var route = $"{function.QualifiedName()}({signature}){qualifiers}";
        methods.TryAdd(route, new Entry(function, result, parameters, callbacks, qualifiers));
    }

    private static Callback? ReadCallback(Parameter parameter)
    {
        if (BridgeType.Desugar(parameter.QualifiedType.Type) is not PointerType { Modifier: PointerType.TypeModifier.Pointer } pointer ||
            BridgeType.Desugar(pointer.QualifiedPointee.Type) is not FunctionType signature)
        {
            return null;
        }
        var result = BridgeType.From(signature.ReturnType, result: true);
        if (result is null || result.Managed == "NativeValue" || result.Native.EndsWith('&'))
        {
            return null;
        }
        var arguments = new List<BridgeType>();
        foreach (var argument in Elements(signature.ParametersCount, signature.GetParameters))
        {
            if (BridgeType.From(argument.QualifiedType) is not { } type)
            {
                return null;
            }
            arguments.Add(type);
        }
        var nativeArguments = string.Join(", ", arguments.Select(type => type.Native));
        var exception = signature.ExceptionSpecType is ExceptionSpecType.BasicNoexcept or ExceptionSpecType.NoexceptTrue ? " noexcept" : "";
        var native = $"std::type_identity_t<{result.Native} (*)({nativeArguments}){exception}>";
        return new Callback(result, arguments.ToArray(), native);
    }

    public void Write(string directory, IEnumerable<string> headers, int parts)
    {
        var native = new StringBuilder("// <auto-generated/>\n// The catalog includes deprecated public SDK declarations.\n#pragma warning(disable: 4996)\n#include \"variadic_method.h\"\n#include \"plugin_api.h\"\n#include \"AutoEventSinks.h\"\n");
        var headerText = new StringBuilder("// <auto-generated/>\n#pragma once\n");
        foreach (var header in headers.Distinct(StringComparer.Ordinal))
        {
            headerText.AppendLine($"#include <{header.Replace('\\', '/')}>");
        }
        foreach (var alias in NativeAliases)
        {
            headerText.AppendLine(alias);
        }
        native.AppendLine("\nnamespace f4forge {");
        if (parts > 1)
        {
            for (var part = 0; part < parts; part++)
            {
                native.AppendLine($"void RegisterBindingPart{part}(MethodRegistry&);");
            }
        }
        native.AppendLine("void RegisterCommonLibMethods(MethodRegistry& registry)\n{");
        var blocks = Enumerable.Range(0, parts).Select(_ => new StringBuilder()).ToArray();
        var index = 0;
        StringBuilder NextBlock()
        {
            var block = blocks[index];
            index = (index + 1) % parts;
            return block;
        }
        var managed = new StringBuilder("// <auto-generated/>\n#nullable enable\n#pragma warning disable CS1591 // The generated API.md documents this catalog.\nnamespace F4Forge.Bridge;\n\npublic static partial class Bindings\n{\n");
        var catalog = new StringBuilder("# Bridge API\n\n## Methods\n");
        var views = new StringBuilder("// <auto-generated/>\n#nullable enable\n#pragma warning disable CS1591\nusing global::F4Forge.Bridge;\n");
        var groups = methods.GroupBy(pair => pair.Value.Function.Namespace.QualifiedName());
        var owners = new HashSet<string>(StringComparer.Ordinal);
        foreach (var group in groups)
        {
            var registrations = NextBlock();
            var scope = group.Key.Split("::", StringSplitOptions.RemoveEmptyEntries);
            var parent = scope.FirstOrDefault() switch { "F4SE" => "F4SE", "Scaleform" => "Scaleform", _ => null };
            var owner = ManagedIdentifier(string.Join("::", scope.Skip(parent is not null || scope.FirstOrDefault() == "RE" ? 1 : 0)));
            if (parent is not null)
            {
                managed.AppendLine($"    public static partial class {parent}\n    {{");
            }
            if (owner.Length == 0)
            {
                owner = group.Key.Length == 0 ? "GlobalCFunctions" : "GlobalFunctions";
            }
            var managedOwner = parent is null ? owner : parent + "." + owner;
            if (!owners.Add(managedOwner))
            {
                owner += SignatureHash(group.Key);
                managedOwner = parent is null ? owner : parent + "." + owner;
                owners.Add(managedOwner);
            }
            managed.AppendLine($"    public static class @{owner}\n    {{");
            var hasInstance = group.Any(pair => pair.Value.Function is Method { IsStatic: false, MethodKind: not CXXMethodKind.Constructor });
            var viewNamespace = parent ?? "RE";
            views.AppendLine($"namespace F4Forge.CommonLib.Generated.{viewNamespace}\n{{");
            if (hasInstance)
            {
                views.AppendLine($"    public readonly struct Native{owner}(nint address)\n    {{\n        private readonly nint _instance = address;");
            }
            else
            {
                views.AppendLine($"    public static class Native{owner}\n    {{");
            }
            var names = group.ToLookup(pair => ManagedMethod(pair.Value.Function));
            foreach (var (route, entry) in group)
            {
                var name = ManagedMethod(entry.Function)!;
                if (names[name].Count() > 1 || name == owner)
                {
                    name += "Overload" + SignatureHash(route);
                }
                WriteMethod(registrations, managed, views, route, managedOwner, name, entry);
                foreach (var parameterIndex in entry.Callbacks.Keys)
                {
                    var eventName = $"{managedOwner}.{name}.Callback{parameterIndex}";
                    managed.AppendLine($"        public const string {name}Callback{parameterIndex} = \"{eventName}\";");
                    catalog.AppendLine($"\n- Callback parameter {parameterIndex} of `{route}` publishes `{eventName}`.");
                }
                registrations.AppendLine($"    registry.Register(\"{managedOwner}.{name}\", registry.Find(\"{route}\"));");
                catalog.AppendLine($"\n- `{route}` → `Bindings.{managedOwner}.{name}`");
            }
            managed.AppendLine("    }");
            views.AppendLine("    }\n}");
            if (parent is not null)
            {
                managed.AppendLine("    }");
            }
        }
        managed.AppendLine("}");
        catalog.AppendLine("\n## Native data\n");
        data.Write(managed, NextBlock, native, catalog, Gap);
        data.WriteVTables(managed, NextBlock(), catalog);
        Directory.CreateDirectory(directory);
        for (var part = 0; part < blocks.Length; part++)
        {
            if (parts == 1)
            {
                native.Append(blocks[part]);
                break;
            }
            var function = $"RegisterBindingPart{part}";
            native.AppendLine($"    {function}(registry);");
            var unit = new StringBuilder("// <auto-generated/>\n#pragma warning(disable: 4996)\n#include \"variadic_method.h\"\n#include \"plugin_api.h\"\n#include \"AutoEventSinks.h\"\n");
            unit.AppendLine($"namespace f4forge {{\nvoid {function}(MethodRegistry& registry)\n{{");
            unit.Append(blocks[part]);
            unit.AppendLine("}\n}");
            Save(directory, $"AutoRegistry{part}.cpp", unit);
        }
        catalog.AppendLine("\n## Events\n");
        var eventFunctions = new StringBuilder();
        events.Write(headerText, managed, views, native, eventFunctions, catalog, Gap);
        catalog.AppendLine("\n## Plugin interfaces\n");
        plugins.Write(native, managed, catalog, Gap);
        native.AppendLine("}");
        native.Append(eventFunctions);
        native.AppendLine("}");
        catalog.AppendLine("\n## Coverage gaps\n");
        foreach (var gap in gaps)
        {
            catalog.AppendLine($"- {gap}");
        }

        Save(directory, "AutoRegistry.cpp", native);
        Save(directory, "AutoEventSinks.h", headerText);
        Save(directory, "Bindings.g.cs", managed);
        Save(directory, "CommonLib.g.cs", views);
        Save(directory, "API.md", catalog);
    }

    private static void WriteMethod(StringBuilder native, StringBuilder managed, StringBuilder views, string route, string managedOwner, string name, Entry entry)
    {
        var function = entry.Function;
        var nativeArguments = entry.Parameters.Select(parameter => parameter.Native).ToList();
        var managedParameters = new List<string>();
        var viewArguments = new List<string>();
        var arguments = new List<string>();
        var pointer = "*";
        var nativeSignature = string.Join(", ", nativeArguments);
        if (function.IsVariadic)
        {
            nativeSignature = nativeSignature.Length == 0 ? "..." : nativeSignature + ", ...";
        }
        var constructor = function is Method { MethodKind: CXXMethodKind.Constructor };
        if (!constructor && function is Method { IsStatic: false } method)
        {
            var owner = function.Namespace.QualifiedName();
            pointer = owner + "::*";
            var reference = method.RefQualifier == RefQualifierKind.RValue ? "&&" : "&";
            var qualifier = (method.IsConst ? " const" : "") + (method.IsVolatile ? " volatile" : "");
            nativeArguments.Insert(0, owner + qualifier + reference);
            managedParameters.Add("nint self");
            viewArguments.Add("_instance");
            arguments.Add("(BridgeArgument)self");
        }
        for (var index = 0; index < entry.Parameters.Count; index++)
        {
            var declaredName = function.GetParameters((uint)index).Name;
            if (declaredName.StartsWith("a_", StringComparison.Ordinal))
            {
                declaredName = declaredName[2..];
            }
            var parameterName = BridgeType.IsIdentifier(declaredName) && declaredName != "self"
                ? "@" + declaredName
                : "argument" + index;
            managedParameters.Add(entry.Parameters[index].Managed + " " + parameterName);
            viewArguments.Add(parameterName);
            arguments.Add("(BridgeArgument)" + parameterName);
        }

        var signature = $"std::type_identity_t<{entry.Result.Native}> ({pointer})({nativeSignature}){entry.Qualifiers}";
        var constructorArguments = nativeSignature.Length == 0 ? "" : ", " + nativeSignature;
        var call = constructor
            ? $"bindings::Construct<{entry.Result.Native}{constructorArguments}>"
            : function is Method { MethodKind: CXXMethodKind.Conversion }
                ? $"static_cast<{signature}>(&::{function.Namespace.QualifiedName()}::operator {entry.Result.Native})"
                : $"static_cast<{signature}>(&::{function.QualifiedName()})";
        if (function is not Method && function.Name.StartsWith("operator", StringComparison.Ordinal))
        {
            // Hidden friends participate in argument-dependent lookup only.
            var inputs = string.Join(", ", nativeArguments.Select((type, i) => $"{type} a{i}"));
            var values = string.Join(", ", nativeArguments.Select((type, i) => $"std::forward<{type}>(a{i})"));
            call = $"+[]({inputs}) -> decltype(auto) {{ return {function.Name}({values}); }}";
        }
        if (entry.Callbacks.Count > 0)
        {
            var forwarded = nativeArguments.Select((type, i) => $"std::forward<{type}>(a{i})").ToList();
            var firstParameter = nativeArguments.Count - entry.Parameters.Count;
            foreach (var (index, callback) in entry.Callbacks)
            {
                var position = index + firstParameter;
                nativeArguments[position] = "bool";
                var declaration = string.Join(", ", callback.Parameters.Select((type, i) => $"{type.Native} p{i}"));
                var values = string.Concat(callback.Parameters.Select((_, i) => $", p{i}"));
                var channel = $"{managedOwner}.{name}.Callback{index}";
                var thunk = $"+[]({declaration}) noexcept -> {callback.Result.Native} {{ return plugins::Notify<{callback.Result.Native}>(\"{channel}\", 0{values}); }}";
                forwarded[position] = $"a{position} ? {thunk} : nullptr";
            }
            var inputs = string.Join(", ", nativeArguments.Select((type, i) => $"{type} a{i}"));
            call = $"+[]({inputs}) -> decltype(auto) {{ return std::invoke({call}, {string.Join(", ", forwarded)}); }}";
        }
        var handler = "Call";
        if (function.IsVariadic)
        {
            handler = "CallVariadic";
            nativeArguments.Insert(0, entry.Result.Native);
            managedParameters.Add("params global::System.ReadOnlySpan<BridgeArgument> variableArguments");
            viewArguments.Add("variableArguments");
            arguments.Add("..variableArguments");
        }
        nativeArguments.Insert(0, call);
        native.AppendLine($"    registry.Register(\"{route}\", bindings::{handler}<{string.Join(", ", nativeArguments)}>);");
        var invoke = entry.Result.Managed switch
        {
            "void" => "InvokeVoid",
            "NativeValue" => "InvokeValue",
            _ => $"Invoke<{entry.Result.Managed}>"
        };
        if (function.IsVariadic)
        {
            var packed = $"(global::System.ReadOnlySpan<BridgeArgument>)[{string.Join(", ", arguments)}]";
            arguments.Clear();
            arguments.Add(packed);
        }
        arguments.Insert(0, $"\"{route}\"");
        managed.AppendLine($"        public static {entry.Result.Managed} @{name}({string.Join(", ", managedParameters)}) =>");
        managed.AppendLine($"            Bridge.{invoke}({string.Join(", ", arguments)});");
        var instance = !constructor && function is Method { IsStatic: false };
        var modifier = instance ? "" : "static ";
        var viewParameters = instance ? managedParameters.Skip(1) : managedParameters;
        views.AppendLine($"        public {modifier}{entry.Result.Managed} @{name}({string.Join(", ", viewParameters)}) =>");
        views.AppendLine($"            global::F4Forge.Bridge.Bindings.{managedOwner}.@{name}({string.Join(", ", viewArguments)});");
    }

    private static string SignatureHash(string route)
    {
        ulong hash = 14695981039346656037;
        foreach (var value in Encoding.UTF8.GetBytes(route))
        {
            hash = unchecked((hash ^ value) * 1099511628211);
        }
        return hash.ToString("x");
    }

    private static void Save(string directory, string filename, StringBuilder text)
    {
        var path = Path.Combine(directory, filename);
        var content = text.ToString();
        if (File.Exists(path) && File.ReadAllText(path) == content)
        {
            return;
        }
        var temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllText(temporary, content);
            File.Move(temporary, path, overwrite: true);
        }
        finally
        {
            File.Delete(temporary);
        }
    }
}
