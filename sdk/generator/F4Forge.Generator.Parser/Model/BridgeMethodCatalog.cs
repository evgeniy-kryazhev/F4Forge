using System.Text.RegularExpressions;

namespace F4Forge.Generator.Parser.Model;

/// <summary>Determines which native declarations can be exposed through the F4Forge bridge.</summary>
public static partial class BridgeMethodCatalog
{
    private static readonly HashSet<string> Scalars = new(StringComparer.Ordinal)
    {
        "bool", "char", "signed char", "unsigned char", "wchar_t", "char8_t", "char16_t", "char32_t",
        "short", "unsigned short", "int", "unsigned int", "long", "unsigned long",
        "long long", "unsigned long long", "float", "double",
    };

    private static readonly Dictionary<string, string> OperatorNames = new(StringComparer.Ordinal)
    {
        ["()"] = "OperatorCall", ["[]"] = "OperatorIndex", ["->"] = "OperatorArrow", ["->*"] = "OperatorArrowMember",
        ["=="] = "OperatorEqual", ["!="] = "OperatorNotEqual", ["<"] = "OperatorLess", [">"] = "OperatorGreater",
        ["<="] = "OperatorLessEqual", [">="] = "OperatorGreaterEqual", ["<=>"] = "OperatorCompare",
        ["="] = "OperatorAssign", ["++"] = "OperatorIncrement", ["--"] = "OperatorDecrement",
        ["+"] = "OperatorAdd", ["-"] = "OperatorSubtract", ["*"] = "OperatorMultiply", ["/"] = "OperatorDivide",
        ["%"] = "OperatorRemainder", ["+="] = "OperatorAddAssign", ["-="] = "OperatorSubtractAssign",
        ["*="] = "OperatorMultiplyAssign", ["/="] = "OperatorDivideAssign", ["%="] = "OperatorRemainderAssign",
        ["&"] = "OperatorBitwiseAnd", ["|"] = "OperatorBitwiseOr", ["^"] = "OperatorBitwiseXor",
        ["~"] = "OperatorComplement", ["&="] = "OperatorBitwiseAndAssign", ["|="] = "OperatorBitwiseOrAssign",
        ["^="] = "OperatorBitwiseXorAssign", ["&&"] = "OperatorLogicalAnd", ["||"] = "OperatorLogicalOr",
        ["!"] = "OperatorLogicalNot", ["<<"] = "OperatorShiftLeft", [">>"] = "OperatorShiftRight",
        ["<<="] = "OperatorShiftLeftAssign", [">>="] = "OperatorShiftRightAssign", [","] = "OperatorComma",
        ["new"] = "OperatorNew", ["new[]"] = "OperatorNewArray",
        ["delete"] = "OperatorDelete", ["delete[]"] = "OperatorDeleteArray",
    };

    /// <summary>Selects supported routes and reports declarations that could not be projected.</summary>
    /// <param name="model">The declarations and types reported by the native parser.</param>
    /// <returns>The ordered method registrations, type lookup, and coverage gaps.</returns>
    public static Projection Build(NativeLibraryModel model)
    {
        var types = model.Types.GroupBy(type => type.QualifiedName, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.First(), StringComparer.Ordinal);
        var linkedDestructors = model.Methods.Where(method => method.Kind == NativeMethodKind.Destructor &&
            method.Access is NativeAccess.Public && !method.IsDeleted && !method.IsPureVirtual &&
            method.ArchiveSymbol is not null && method.DeclaringType is not null)
            .Select(method => method.DeclaringType!)
            .ToHashSet(StringComparer.Ordinal);
        var registrations = new List<MethodRegistration>();
        var rejected = new List<(NativeMethod Method, string Reason)>();
        foreach (var method in model.Methods.Concat(FunctionPointerFields(model.Types)))
        {
            if (TryProject(method, types, model.ExternalValueTypes, linkedDestructors, out var registration) is { } reason)
            {
                rejected.Add((method, reason));
            }
            else
            {
                registrations.Add(registration!);
            }
        }

        var unique = new List<MethodRegistration>();
        foreach (var group in registrations.GroupBy(entry => entry.Route, StringComparer.Ordinal).OrderBy(group => group.Key, StringComparer.Ordinal))
        {
            var declarations = group.GroupBy(entry => entry.Method.DeclarationId ?? entry.Method.ArchiveSymbol ??
                entry.Method.Location.ToString(), StringComparer.Ordinal).Select(entries => entries.First()).ToArray();
            // Header redeclarations may share an exact linker symbol. Collapsed overloads cannot.
            var archiveSymbol = declarations[0].Method.ArchiveSymbol;
            if (declarations.Length == 1 || (archiveSymbol is not null &&
                declarations.All(entry => entry.Method.ArchiveSymbol == archiveSymbol)))
            {
                unique.Add(declarations[0]);
                continue;
            }

            foreach (var declaration in declarations)
            {
                rejected.Add((declaration.Method, "the AST cannot distinguish declarations with the same signature"));
            }
        }

        NativeCompatibilityCatalog.AddMethods(model, unique);
        var coveredDeclarations = unique.Select(entry => entry.Method.DeclarationId).OfType<string>()
            .ToHashSet(StringComparer.Ordinal);
        var gaps = new List<string>();
        foreach (var (method, reason) in rejected)
        {
            if (method.DeclarationId is null || !coveredDeclarations.Contains(method.DeclarationId))
            {
                AddGap(gaps, method, reason);
            }
        }
        return new Projection(unique, types, gaps.Order(StringComparer.Ordinal).ToArray());
    }

    private static IEnumerable<NativeMethod> FunctionPointerFields(IReadOnlyList<NativeType> types)
    {
        foreach (var owner in types)
        {
            foreach (var field in owner.Fields)
            {
                if (field.CallableSignature is not { } signature)
                {
                    continue;
                }

                var parameters = new List<NativeParameter>();
                foreach (var parameterType in signature.ParameterTypes)
                {
                    var pointer = BridgeValueTypes.Unwrap(parameterType);
                    var callback = pointer.Kind == NativeTypeKind.Pointer ? pointer.ElementType?.Function : null;
                    parameters.Add(new NativeParameter($"argument{parameters.Count}", parameterType, null)
                    {
                        CallbackSignature = callback,
                    });
                }

                yield return new NativeMethod(field.Name, field.QualifiedName, owner.QualifiedName,
                    NativeMethodKind.FunctionPointerField, field.Access, field.Location, signature.ReturnType,
                    parameters, signature.CallingConvention, "None")
                {
                    IsVariadic = signature.IsVariadic,
                };
            }
        }
    }

    private static string? TryProject(
        NativeMethod method,
        IReadOnlyDictionary<string, NativeType> types,
        IReadOnlyDictionary<string, NativeValueTraits> externalValueTypes,
        IReadOnlySet<string> linkedDestructors,
        out MethodRegistration? registration)
    {
        registration = null;
        if (method.Kind == NativeMethodKind.FunctionPointerField && method.IsVariadic)
        {
            return "calling a variadic function-pointer field requires a variadic table adapter";
        }
        if (method.Access is NativeAccess.Private or NativeAccess.Protected)
        {
            return "the declaration is inaccessible";
        }
        if (method.IsDeleted)
        {
            return "the declaration is deleted";
        }
        if (method.IsImmediate)
        {
            return "a consteval function can only be called during compilation";
        }
        if (method.TemplateInstantiationError is { } templateError)
        {
            return $"the native template instantiation failed: {templateError}";
        }
        if (method.Kind == NativeMethodKind.Constructor)
        {
            return ProjectConstructor(method, types, linkedDestructors, out registration);
        }
        if (method.Kind == NativeMethodKind.Destructor)
        {
            return "owned values use the bridge release operation to run their native destructor";
        }
        if (method.IsImplicit && method.ArchiveSymbol is null)
        {
            return "the implicit special member has no verified native implementation";
        }
        if (method.TemplateParameters.Count != 0)
        {
            return "the declaration requires concrete template arguments";
        }
        var knownFunctionInstance = method.TemplateArguments.Count != 0 &&
            method.HasBody && method.DeclarationId is not null;
        var defaultedDefinition = method.IsDefaulted && !method.IsImplicit;
        var knownClassInstance = method.DeclaringType?.Contains('<') == true &&
            (method.HasConcreteTemplateDefinition || method.IsVirtual || defaultedDefinition);
        if (method.ArchiveSymbol is null &&
            ((method.DeclaringType?.Contains('<') == true && !knownClassInstance) ||
                (method.TemplateArguments.Count != 0 && !knownFunctionInstance)))
        {
            return "the concrete template member has no verified implementation in the supplied archive";
        }
        var sourceName = method.TemplateArguments.Count == 0 ? method.Name
            : $"{method.Name}<{string.Join(", ", method.TemplateArguments.Select(argument => argument.Spelling))}>";
        var managedName = MethodName(method, sourceName);
        if (managedName is null)
        {
            return "the declaration requires a native name or operator adapter";
        }
        var owner = method.DeclaringType is { } declaringType
            ? FormatOwner(declaringType, types, method.ArchiveSymbol is not null || knownClassInstance)
            : null;
        if (method.DeclaringType is not null && owner is null)
        {
            return types.GetValueOrDefault(method.DeclaringType)?.TemplateName is not null
                ? "the declaring class template specialization has no verified bridge projection"
                : "the declaring type is inaccessible or cannot be named by the bridge";
        }
        // Keep the template argument's opening bracket separate from operator tokens such as '<'.
        var templateName = managedName == method.Name ? method.Name : $"{method.Name} ";
        var nativeName = method.TemplateArguments.Count == 0 ? sourceName
            : FormatTemplate(templateName, method.TemplateArguments, types);
        if (nativeName is null)
        {
            return "the concrete function template arguments cannot be spelled at namespace scope";
        }
        if (!(method.IsInline && method.HasBody) && !knownFunctionInstance && !knownClassInstance && !defaultedDefinition &&
            !method.IsVirtual && method.ArchiveSymbol is null && method.Kind != NativeMethodKind.FunctionPointerField)
        {
            return "an out-of-line implementation has not been verified against a native archive";
        }
        if (method.CallingConvention != "C")
        {
            return "the calling convention requires a dedicated adapter";
        }
        if (method.Location.File is not { } header || !Path.IsPathFullyQualified(header) ||
            header.IndexOfAny(['"', '\r', '\n']) >= 0)
        {
            return "the AST does not provide an includable declaration path";
        }

        var archiveTypes = method.ArchiveSymbol is not null;
        if (method.ReturnType is { } declaredResult &&
            BridgeValueTypes.Unwrap(declaredResult).DeclarationName is { } abstractResult &&
            types.GetValueOrDefault(abstractResult)?.IsAbstract == true)
        {
            return $"return type '{declaredResult.Spelling}' is abstract and cannot be returned by value";
        }
        var ownedResult = method.ReturnType is { } returnType &&
            BridgeValueTypes.Unwrap(returnType).DeclarationName is { } resultName &&
            (types.GetValueOrDefault(resultName) is { } resultRecord &&
                (resultRecord.HasTrivialDestruction || resultRecord.HasNothrowCopyAndDestruction || resultRecord.HasNothrowDestruction) ||
                externalValueTypes.GetValueOrDefault(resultName)?.HasNothrowDestruction == true ||
                linkedDestructors.Contains(resultName));
        var result = FormatType(method.ReturnType, types, allowVoid: true, archiveTypes: archiveTypes || ownedResult,
            allowRecordValue: archiveTypes || ownedResult);
        if (result is null || BridgeValueTypes.ManagedMethodValue(method.ReturnType, types, isResult: true) is null)
        {
            return $"return type '{method.ReturnType?.Spelling}' has no supported bridge projection";
        }
        if (method.IsConversion)
        {
            nativeName = $"operator {result}";
        }
        if (method.IsVariadic && (method.ReturnType is not { } variadicResult ||
            !IsVariadicBridgeValue(variadicResult, isResult: true)))
        {
            return "the variadic return type has no scalar or pointer ABI projection";
        }

        var arguments = new List<string>();
        var callbacks = new Dictionary<int, CallbackRegistration>();
        for (var index = 0; index < method.Parameters.Count; index++)
        {
            var parameter = method.Parameters[index];
            var valueType = RemoveParameterQualification(parameter.Type);
            var copyable = valueType.DeclarationName is { } name &&
                (types.GetValueOrDefault(name) is { } record &&
                    (record.HasTrivialCopyConstruction || record.HasNothrowCopyAndDestruction ||
                        (record.HasCopyConstruction && record.HasNothrowDestruction)) ||
                    externalValueTypes.GetValueOrDefault(name) is { HasCopyConstruction: true, HasNothrowDestruction: true });
            if (valueType.TemplateName == "std::function" && valueType.TemplateArguments.Count == 1 &&
                valueType.TemplateArguments[0].Type?.Kind == NativeTypeKind.Function)
            {
                // The bridge copies the borrowed C++ callable under its native exception handler.
                copyable = true;
            }
            if (method.IsVariadic && !IsVariadicBridgeValue(valueType, isResult: false))
            {
                return $"variadic parameter type '{parameter.Type.Spelling}' has no scalar, reference or pointer ABI projection";
            }
            var type = FormatType(valueType, types, archiveTypes: archiveTypes || copyable, allowRecordValue: archiveTypes || copyable);
            if (type is not null && BridgeValueTypes.ManagedMethodValue(parameter.Type, types) is not (null or "void"))
            {
                arguments.Add(type);
                continue;
            }

            if (!method.IsVariadic && parameter.CallbackSignature is { } signature &&
                FormatCallback(signature, types, archiveTypes) is { } callback)
            {
                arguments.Add(callback.PointerType);
                callbacks.Add(index, callback);
                continue;
            }

            var parameterName = string.IsNullOrEmpty(parameter.Name) ? (index + 1).ToString() : parameter.Name;
            return $"parameter '{parameterName}' of type '{parameter.Type.Spelling}' has no supported bridge projection";
        }

        if (method.IsVariadic && arguments.Count == 0)
        {
            return "the variadic declaration has no fixed parameter";
        }
        var parameterList = string.Join(", ", method.IsVariadic ? arguments.Append("...") : arguments);
        var instanceMethod = method.DeclaringType is not null && !method.IsStatic;
        var cvQualifier = instanceMethod && method.IsConst ? " const" : "";
        var qualifier = instanceMethod && method.RefQualifier is { } refQualifier
            ? $"{cvQualifier} {refQualifier}" : cvQualifier;
        if (instanceMethod)
        {
            var receiverReference = method.RefQualifier == "&&" ? "&&" : "&";
            arguments.Insert(0, $"::{owner}{cvQualifier}{receiverReference}");
        }

        var qualifiedName = owner is not null ? $"{owner}::{nativeName}"
            : method.QualifiedName[..^sourceName.Length] + nativeName;
        var route = $"{qualifiedName}({parameterList}){qualifier}";
        registration = new MethodRegistration(method, header, route, result, arguments)
        {
            ManagedName = managedName,
            NativeName = nativeName,
            NativeOwner = owner,
            NativeQualifiedName = qualifiedName,
            Qualifiers = qualifier,
            Callbacks = callbacks,
        };
        return null;
    }

    private static bool IsVariadicBridgeValue(NativeTypeReference value, bool isResult)
    {
        var kind = BridgeValueTypes.Unwrap(value).Kind;
        return kind is NativeTypeKind.Primitive or NativeTypeKind.Enum or NativeTypeKind.Pointer ||
            (!isResult && kind == NativeTypeKind.Reference);
    }

    public static IEnumerable<(int Index, MethodRegistration Registration)> FindTemplateMethodProbes(NativeLibraryModel model)
    {
        var types = model.Types.GroupBy(type => type.QualifiedName, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.First(), StringComparer.Ordinal);
        var noLinkedDestructors = new HashSet<string>(StringComparer.Ordinal);
        var definedDestructors = model.Methods.Where(method => method.Kind == NativeMethodKind.Destructor &&
                method.Access == NativeAccess.Public && !method.IsDeleted &&
                (method.ArchiveSymbol is not null || method.HasBody || method.HasTemplateDefinitionPattern || method.IsDefaulted))
            .Select(method => method.DeclaringType).OfType<string>().ToHashSet(StringComparer.Ordinal);
        for (var index = 0; index < model.Methods.Count; index++)
        {
            var method = model.Methods[index];
            var constrainedDefinition = method.HasConstraints && method.HasBody;
            // A materialized operator can require a complete operand type when its body is used.
            var operatorDefinition = method.TemplateArguments.Count != 0 && method.DeclaringType is not null &&
                method.HasBody && method.Name.StartsWith("operator", StringComparison.Ordinal) &&
                !QualifiedIdentifier().IsMatch(method.Name);
            var valueDefinition = method.HasBody &&
                (method.DeclaringType?.Contains('<') == true || method.TemplateArguments.Count != 0) &&
                (IsRecordValue(method.ReturnType) || method.Parameters.Any(parameter => IsRecordValue(parameter.Type)));
            var verifyBody = constrainedDefinition || operatorDefinition || valueDefinition;
            if ((!method.HasTemplateDefinitionPattern && !verifyBody) ||
                method.ArchiveSymbol is not null || method.IsVirtual || method.IsImplicit ||
                method.Kind == NativeMethodKind.Destructor)
            {
                continue;
            }

            var constructor = method.Kind == NativeMethodKind.Constructor;
            if (constructor)
            {
                if (method.DeclaringType is not { } owner ||
                    (!definedDestructors.Contains(owner) && types.GetValueOrDefault(owner)?.HasTrivialDestruction != true))
                {
                    continue;
                }
            }
            else if (!verifyBody && !method.HasConstraints && (method.HasConcreteTemplateDefinition || method.HasBody))
            {
                continue;
            }

            var candidate = method with
            {
                HasBody = true,
                HasConcreteTemplateDefinition = true,
                HasVerifiedOwnedLifetime = constructor,
            };
            if (TryProject(candidate, types, model.ExternalValueTypes, noLinkedDestructors, out var registration) is null &&
                registration is not null)
            {
                yield return (index, registration);
            }
        }
    }

    private static bool IsRecordValue(NativeTypeReference? type) =>
        type is not null && BridgeValueTypes.Unwrap(type).Kind is NativeTypeKind.Class or NativeTypeKind.Struct or NativeTypeKind.Union;

    private static string? MethodName(NativeMethod method, string nativeName)
    {
        if (nativeName.Length == 0 || !method.QualifiedName.EndsWith(nativeName, StringComparison.Ordinal))
        {
            return null;
        }

        if (QualifiedIdentifier().IsMatch(nativeName) ||
            (method.TemplateArguments.Count != 0 && QualifiedIdentifier().IsMatch(method.Name) &&
                IsConcreteCppName(nativeName)))
        {
            var declaringScope = method.QualifiedName[..^nativeName.Length].TrimEnd(':');
            if (declaringScope.Length == 0 || IsConcreteCppName(declaringScope))
            {
                return method.Name;
            }
        }

        const string prefix = "operator";
        if (!method.Name.StartsWith(prefix, StringComparison.Ordinal))
        {
            return null;
        }

        var scope = method.QualifiedName[..^nativeName.Length].TrimEnd(':');
        if (scope.Length != 0 && !IsConcreteCppName(scope))
        {
            return null;
        }

        if (method.IsConversion)
        {
            return "Convert";
        }
        return OperatorNames.GetValueOrDefault(method.Name[prefix.Length..].Trim());
    }

    private static string? ProjectConstructor(
        NativeMethod method,
        IReadOnlyDictionary<string, NativeType> types,
        IReadOnlySet<string> linkedDestructors,
        out MethodRegistration? registration)
    {
        registration = null;
        if (method.DeclaringType is not { } owner || !types.TryGetValue(owner, out var type) ||
            FormatOwner(owner, types, method.ArchiveSymbol is not null || method.HasVerifiedOwnedLifetime) is not { } nativeOwner || type.IsAbstract)
        {
            return "the constructed type is abstract, inaccessible, or requires concrete template arguments";
        }
        if (!(type.HasTrivialDestruction || linkedDestructors.Contains(owner) || method.HasVerifiedOwnedLifetime))
        {
            return "construction and destruction have not both been verified for an owned value";
        }
        if (method.IsImplicit && method.ArchiveSymbol is null && !HasVerifiedImplicitConstruction(method, type))
        {
            return "the implicit constructor lacks a verified definition for this owned-value signature";
        }
        if (method.TemplateParameters.Count != 0 || method.IsVariadic || method.CallingConvention != "C")
        {
            return "the constructor needs concrete template arguments or a fixed-arity native adapter";
        }

        if (!method.IsImplicit && !method.IsDefaulted && !(method.IsInline && method.HasBody) && method.ArchiveSymbol is null)
        {
            return "the constructor has no visible definition or verified archive symbol";
        }

        if (method.Location.File is not { } header || !Path.IsPathFullyQualified(header) ||
            header.IndexOfAny(['"', '\r', '\n']) >= 0)
        {
            return "the AST does not provide an includable declaration path";
        }

        var arguments = new List<string>();
        foreach (var parameter in method.Parameters)
        {
            var argument = FormatType(RemoveParameterQualification(parameter.Type), types, archiveTypes: method.ArchiveSymbol is not null);
            if (argument is null || BridgeValueTypes.ManagedMethodValue(parameter.Type, types) is null or "void")
            {
                return $"constructor parameter type '{parameter.Type.Spelling}' has no supported bridge projection";
            }
            arguments.Add(argument);
        }

        var route = $"{nativeOwner}::{type.Name}({string.Join(", ", arguments)})";
        registration = new MethodRegistration(method, header, route, nativeOwner, arguments)
        {
            ManagedName = "Create",
        };
        return null;
    }

    private static bool HasVerifiedImplicitConstruction(NativeMethod method, NativeType type)
    {
        if (method.Parameters.Count == 0)
        {
            return type.HasVerifiedDefaultConstruction;
        }
        if (method.Parameters.Count != 1)
        {
            return false;
        }

        var parameter = BridgeValueTypes.Unwrap(method.Parameters[0].Type);
        if (parameter is not { Kind: NativeTypeKind.Reference, ElementType: { } referent } ||
            BridgeValueTypes.Unwrap(referent).DeclarationName != type.QualifiedName)
        {
            return false;
        }

        return parameter.Spelling.EndsWith("&&", StringComparison.Ordinal)
            ? type.HasTrivialMoveConstruction : type.HasTrivialCopyConstruction;
    }

    private static CallbackRegistration? FormatCallback(
        NativeFunctionType signature,
        IReadOnlyDictionary<string, NativeType> types,
        bool archiveTypes)
    {
        if (signature.IsVariadic || signature.CallingConvention != "C" ||
            RemoveParameterQualification(signature.ReturnType).Kind == NativeTypeKind.Reference)
        {
            return null;
        }

        var result = FormatType(signature.ReturnType, types, allowVoid: true, archiveTypes: archiveTypes);
        if (result is null)
        {
            return null;
        }

        var parameters = new List<string>();
        var referenceParameters = new HashSet<int>();
        foreach (var parameter in signature.ParameterTypes)
        {
            var type = RemoveParameterQualification(parameter);
            var native = FormatType(type, types, archiveTypes: archiveTypes);
            if (native is null)
            {
                return null;
            }

            if (type.Kind == NativeTypeKind.Reference)
            {
                referenceParameters.Add(parameters.Count);
            }

            parameters.Add(native);
        }

        var exception = signature.IsNoexcept ? " noexcept" : "";
        var pointer = $"{result} (*)({string.Join(", ", parameters)}){exception}";
        return new CallbackRegistration(pointer, result, parameters) { ReferenceParameters = referenceParameters };
    }

    private static NativeTypeReference RemoveParameterQualification(NativeTypeReference type)
    {
        NativeTypeReference? qualification = null;
        while (type.Kind is NativeTypeKind.Alias or NativeTypeKind.Qualified && type.ElementType is { } element)
        {
            if (type.Kind == NativeTypeKind.Qualified)
            {
                qualification ??= type;
            }
            type = element;
        }

        if (type is { Kind: NativeTypeKind.Array, ElementType: { } arrayElement })
        {
            // C++ adjusts an array parameter to a pointer to its first element.
            return new NativeTypeReference(type.Spelling, NativeTypeKind.Pointer)
            {
                ElementType = qualification is null ? arrayElement : qualification with { ElementType = arrayElement },
            };
        }

        return type;
    }

    private static string? FormatType(
        NativeTypeReference? type,
        IReadOnlyDictionary<string, NativeType> types,
        bool indirect = false,
        bool allowVoid = false,
        bool archiveTypes = false,
        bool allowRecordValue = false)
    {
        if (type is null)
        {
            return null;
        }

        archiveTypes |= type.HasCompilerResolvedName;
        switch (type.Kind)
        {
            case NativeTypeKind.Primitive:
                if (type.PrimitiveKind == NativePrimitiveKind.NullPtr)
                {
                    return "std::nullptr_t";
                }
                return Scalars.Contains(type.Spelling) || (allowVoid && type.Spelling == "void") ? type.Spelling : null;
            case NativeTypeKind.Alias:
                var canonical = FormatType(type.ElementType, types, indirect, allowVoid, archiveTypes, allowRecordValue);
                if (canonical is not null || indirect || !allowRecordValue ||
                    type.DeclarationName is not { } alias || type.Access is NativeAccess.Private or NativeAccess.Protected ||
                    BridgeValueTypes.Unwrap(type).Kind is not (NativeTypeKind.Class or NativeTypeKind.Struct or NativeTypeKind.Union))
                {
                    return canonical;
                }

                // A public typedef can name a private implementation record, such as a container's iterator.
                return FormatOwner(alias, types, allowSpecialization: true) ??
                    (type.HasCompilerResolvedName && !types.ContainsKey(alias) && QualifiedIdentifier().IsMatch(alias) ? alias : null);
            case NativeTypeKind.Qualified:
                var qualified = FormatType(type.ElementType, types, indirect, allowVoid, archiveTypes, allowRecordValue);
                var qualifier = type.Qualifier switch
                {
                    "Const" => "const",
                    "Volatile" => "volatile",
                    "Const, Volatile" => "const volatile",
                    _ => null,
                };
                if (qualified is null || qualifier is null)
                {
                    return null;
                }
                // Match the native route spelling used by existing C# bindings.
                return qualified.EndsWith('*') ? $"{qualified} {qualifier}" : $"{qualifier} {qualified}";
            case NativeTypeKind.Pointer:
                var pointee = FormatType(type.ElementType, types, indirect: true, allowVoid: true, archiveTypes: archiveTypes);
                return pointee is null ? null : pointee + "*";
            case NativeTypeKind.Reference:
                var referent = FormatType(type.ElementType, types, indirect: true, archiveTypes: archiveTypes);
                return referent is null ? null : referent + (type.Spelling.EndsWith("&&", StringComparison.Ordinal) ? "&&" : "&");
            case NativeTypeKind.Array:
                // A pointer or reference follows the type name in the generated C++ signature.
                var element = FormatType(type.ElementType, types, indirect: true, archiveTypes: archiveTypes);
                return indirect && element is not null ? $"std::type_identity_t<{element}[{type.ArrayLength}]>" : null;
            case NativeTypeKind.Class:
            case NativeTypeKind.Struct:
            case NativeTypeKind.Union:
                if (!indirect && !allowRecordValue)
                {
                    return null;
                }

                // A borrowed pointer or reference needs a name, even if the record was never instantiated.
                return FormatRecord(type, types, archiveTypes) ??
                    (indirect && !archiveTypes ? FormatRecord(type, types, archiveTypes: true) : null);
            case NativeTypeKind.Enum:
                return type.DeclarationName is { } declaration && IsAccessible(declaration, types) ? declaration : null;
            default:
                return null;
        }
    }

    private static string? FormatRecord(NativeTypeReference type, IReadOnlyDictionary<string, NativeType> types, bool archiveTypes)
    {
        if (type.Access is NativeAccess.Private or NativeAccess.Protected || type.DeclarationName is not { } name)
        {
            return null;
        }

        if (FormatOwner(name, types, archiveTypes) is { } namedType)
        {
            return KeepDefaultArgumentSpelling(type, name, namedType);
        }

        // Archive signatures can reference system headers outside the projected declaration catalog.
        if (types.TryGetValue(name, out var declaration) &&
            declaration.Access is NativeAccess.Private or NativeAccess.Protected)
        {
            return null;
        }

        if (type.TemplateName is not { } template)
        {
            return archiveTypes && !types.ContainsKey(name) && QualifiedIdentifier().IsMatch(name) ? name : null;
        }
        if ((!archiveTypes && declaration is null) || !QualifiedIdentifier().IsMatch(template) ||
            type.TemplateArguments.Count == 0)
        {
            return null;
        }

        var formatted = FormatTemplate(template, type.TemplateArguments, types);
        return formatted is null ? null : KeepDefaultArgumentSpelling(type, name, formatted);
    }

    private static string KeepDefaultArgumentSpelling(NativeTypeReference type, string name, string formatted)
    {
        if (type.HasCompilerResolvedName && name.EndsWith('>') && IsConcreteCppName(name))
        {
            // Clang's canonical name can omit trailing default arguments. Keep that
            // spelling when it matches the structured arguments before those defaults.
            var spelledPrefix = string.Concat(name[..^1].Where(character => !char.IsWhiteSpace(character)));
            var fullName = string.Concat(formatted.Where(character => !char.IsWhiteSpace(character)));
            if (fullName.StartsWith(spelledPrefix + ",", StringComparison.Ordinal))
            {
                return name;
            }
        }

        return formatted;
    }

    private static string? FormatOwner(string name, IReadOnlyDictionary<string, NativeType> types, bool allowSpecialization)
    {
        if (!IsAccessible(name, types, allowSpecialization))
        {
            return null;
        }
        var type = types[name];
        if (type.TemplateName is { } template && type.TemplateArguments.Count != 0 &&
            QualifiedIdentifier().IsMatch(template))
        {
            return FormatTemplate(template, type.TemplateArguments, types);
        }
        if (type.TemplateArguments.Count == 0 && type.DeclaringType is { } parent &&
            FormatOwner(parent, types, allowSpecialization) is { } formattedParent)
        {
            return $"{formattedParent}::{type.Name}";
        }
        return QualifiedIdentifier().IsMatch(name) ? name : null;
    }

    private static string? FormatTemplate(string template, IReadOnlyList<NativeTemplateArgument> arguments,
        IReadOnlyDictionary<string, NativeType> types)
    {
        var formatted = new List<string>();
        foreach (var argument in arguments)
        {
            string? spelling;
            if (argument.Type is { } type)
            {
                spelling = type.Kind == NativeTypeKind.Function
                    ? FormatFunctionTemplateArgument(type.Function, types)
                    : FormatType(type, types, indirect: true, allowVoid: true, archiveTypes: true);
            }
            else if (argument.TemplateDeclaration is { } templateDeclaration && QualifiedIdentifier().IsMatch(templateDeclaration))
            {
                spelling = templateDeclaration;
            }
            else if (long.TryParse(argument.Spelling, out var integral))
            {
                var typeOfValue = argument.ValueType is { } value ? BridgeValueTypes.Unwrap(value) : null;
                spelling = typeOfValue switch
                {
                    { Kind: NativeTypeKind.Primitive, Spelling: "bool" } => integral == 0 ? "false" : "true",
                    { Kind: NativeTypeKind.Primitive } when integral < 0 &&
                        typeOfValue.Spelling.StartsWith("unsigned ", StringComparison.Ordinal) =>
                            $"static_cast<{typeOfValue.Spelling}>({argument.Spelling})",
                    { Kind: NativeTypeKind.Enum } => FormatType(typeOfValue, types, archiveTypes: true) is { } name
                        ? $"static_cast<{name}>({argument.Spelling})"
                        : null,
                    _ => argument.Spelling,
                };
            }
            else
            {
                spelling = argument.Spelling is "true" or "false" or "nullptr" ? argument.Spelling : null;
            }
            if (spelling is null)
            {
                return null;
            }

            formatted.Add(spelling);
        }

        return $"{template}<{string.Join(", ", formatted)}>";
    }

    private static string? FormatFunctionTemplateArgument(
        NativeFunctionType? function, IReadOnlyDictionary<string, NativeType> types)
    {
        if (function is not { CallingConvention: "C", IsVariadic: false } ||
            FormatType(function.ReturnType, types, allowVoid: true, archiveTypes: true, allowRecordValue: true) is not { } result)
        {
            return null;
        }

        var parameters = new List<string>();
        foreach (var parameter in function.ParameterTypes)
        {
            var type = FormatType(parameter, types, archiveTypes: true, allowRecordValue: true);
            if (type is null)
            {
                return null;
            }
            parameters.Add(type);
        }
        return $"{result}({string.Join(", ", parameters)})";
    }

    public static bool IsAccessible(string name, IReadOnlyDictionary<string, NativeType> types, bool allowSpecialization = false)
    {
        while (types.TryGetValue(name, out var type))
        {
            if (type.IsAnonymous || type.Access is NativeAccess.Private or NativeAccess.Protected ||
                (!QualifiedIdentifier().IsMatch(name) && !(allowSpecialization && IsConcreteCppName(name))) ||
                (type.TemplateName is not null && !(allowSpecialization && type.TemplateParameters.Count == 0)))
            {
                return false;
            }
            if (type.DeclaringType is not { } owner)
            {
                return true;
            }

            name = owner;
        }

        return false;
    }

    private static void AddGap(List<string> gaps, NativeMethod method, string reason)
    {
        var location = method.Location;
        var file = Path.GetFileName(location.File);
        var parameters = method.Parameters.Select(parameter => parameter.Type.Spelling);
        if (method.IsVariadic)
        {
            parameters = parameters.Append("...");
        }

        var cvQualifier = method.IsConst ? " const" : "";
        var refQualifier = method.RefQualifier is { } reference ? $" {reference}" : "";
        var signature = $"{method.QualifiedName}({string.Join(", ", parameters)}){cvQualifier}{refQualifier}";
        gaps.Add($"{signature} ({file}:{location.Line}:{location.Column}): {reason}.");
    }

    [GeneratedRegex(@"\A[A-Za-z_][A-Za-z0-9_]*(?:::[A-Za-z_][A-Za-z0-9_]*)*\z", RegexOptions.CultureInvariant)]
    private static partial Regex QualifiedIdentifier();

    public static bool IsQualifiedIdentifier(string name) => QualifiedIdentifier().IsMatch(name);

    public static bool HasNamedSignatureType(NativeTypeReference type, IReadOnlyDictionary<string, NativeType> types) =>
        FormatType(type, types, allowVoid: true, archiveTypes: true, allowRecordValue: true) is not null;

    public static string? FormatRecordProbe(NativeTypeReference type, IReadOnlyDictionary<string, NativeType> types)
    {
        var record = BridgeValueTypes.Unwrap(type);
        if (FormatRecord(record, types, archiveTypes: true) is { } name)
        {
            return name;
        }

        while (type.Kind == NativeTypeKind.Qualified && type.ElementType is { } element)
        {
            type = element;
        }

        return FormatType(type, types, archiveTypes: true, allowRecordValue: true);
    }

    [GeneratedRegex(@"\A[A-Za-z_][A-Za-z0-9_:<>, &*\-]*\z", RegexOptions.CultureInvariant)]
    private static partial Regex ConcreteCppName();

    private static bool IsConcreteCppName(string name) =>
        ConcreteCppName().IsMatch(name) && !name.Contains("<anonymous", StringComparison.Ordinal);

    /// <summary>The shared projection used by the C++ and C# formatters.</summary>
    public sealed record Projection(
        IReadOnlyList<MethodRegistration> Methods,
        IReadOnlyDictionary<string, NativeType> Types,
        IReadOnlyList<string> CoverageGaps);

    /// <summary>A native method and its canonical registration signature.</summary>
    public sealed record MethodRegistration(
        NativeMethod Method,
        string Header,
        string Route,
        string ResultType,
        IReadOnlyList<string> Arguments)
    {
        /// <summary>The method name used by the managed projection.</summary>
        public string ManagedName { get; init; } = Method.Name;

        public string NativeName { get; init; } = Method.Name;

        public string? NativeOwner { get; init; } = Method.DeclaringType;

        public string NativeQualifiedName { get; init; } = Method.QualifiedName;

        public NativeCompatibilityMethod? CompatibilityMethod { get; init; }

        /// <summary>Whether the bridge takes a borrowed receiver before the declared parameters.</summary>
        public bool IsInstanceMethod => Method.DeclaringType is not null && !Method.IsStatic &&
            Method.Kind != NativeMethodKind.Constructor;

        /// <summary>The qualifiers required to select the exact member overload.</summary>
        public string Qualifiers { get; init; } = "";

        /// <summary>The function pointer arguments forwarded through the bridge event channel.</summary>
        public IReadOnlyDictionary<int, CallbackRegistration> Callbacks { get; init; } =
            new Dictionary<int, CallbackRegistration>();

        /// <summary>Returns the canonical event channel for a declared callback parameter.</summary>
        public string CallbackChannel(int parameterIndex) =>
            CompatibilityMethod?.Callbacks.Single(callback => callback.Index == parameterIndex).Channel
            ?? $"{Route}.Callback{parameterIndex}";

        /// <summary>Whether C++ overload resolution must select an operator.</summary>
        public bool IsOperator => Method.Kind is NativeMethodKind.FreeFunction or NativeMethodKind.MemberFunction &&
            Method.Name != ManagedName;
    }

    /// <summary>The native signature used to publish a synchronous callback.</summary>
    public sealed record CallbackRegistration(string PointerType, string ResultType, IReadOnlyList<string> Parameters)
    {
        public IReadOnlySet<int> ReferenceParameters { get; init; } = new HashSet<int>();
    }
}
