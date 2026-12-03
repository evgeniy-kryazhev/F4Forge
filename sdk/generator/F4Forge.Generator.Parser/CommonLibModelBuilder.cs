using CppAst;
using F4Forge.Generator.Parser.Model;

namespace F4Forge.Generator.Parser;

public static class CommonLibModelBuilder
{
    /// <summary>
    /// Projects non-system declarations from a successful parse into a model shared by code generators.
    /// </summary>
    public static NativeLibraryModel Build(CppCompilation compilation)
    {
        ArgumentNullException.ThrowIfNull(compilation);
        if (compilation.HasErrors)
        {
            throw new InvalidDataException(compilation.Diagnostics.ToString());
        }

        var projection = new DeclarationProjection();
        projection.Read(compilation);
        var types = projection.Types.ToArray();
        var methods = projection.Methods.ToArray();
        var events = CommonLibEventDiscovery.Find(types, methods);
        return new NativeLibraryModel(types, methods, projection.Variables.ToArray(), events,
            compilation.Diagnostics.Messages.Select(message => message.ToString()).ToArray());
    }

    private sealed class DeclarationProjection
    {
        private readonly Dictionary<CppType, NativeTypeReference> typeReferences = new(ReferenceEqualityComparer.Instance);
        private readonly HashSet<CppType> activeTypes = new(ReferenceEqualityComparer.Instance);

        public List<NativeType> Types { get; } = [];
        public List<NativeMethod> Methods { get; } = [];
        public List<NativeVariable> Variables { get; } = [];

        public void Read(ICppDeclarationContainer container)
        {
            foreach (var record in container.Classes)
            {
                ReadRecord(record);
            }

            foreach (var enumeration in container.Enums)
            {
                Types.Add(new NativeType(enumeration.Name, DeclarationName(enumeration, enumeration.Name),
                    DeclaringType(enumeration), NativeTypeKind.Enum, Access(enumeration.Visibility), Location(enumeration))
                {
                    IsDefinition = enumeration.Items.Count > 0 ? true : null,
                    IsScopedEnum = enumeration.IsScoped,
                    SizeInBytes = PositiveSize(enumeration.SizeOf),
                    UnderlyingType = OptionalType(enumeration.IntegerType),
                    EnumValues = enumeration.Items.Select(item =>
                        new NativeEnumValue(item.Name, item.Value, item.ValueExpression?.ToString())).ToArray(),
                });
            }

            foreach (var alias in container.Typedefs)
            {
                Types.Add(new NativeType(alias.Name, DeclarationName(alias, alias.Name), DeclaringType(alias),
                    NativeTypeKind.Alias, Access(alias.Visibility), Location(alias))
                {
                    IsDefinition = true,
                    UnderlyingType = ReadType(alias.ElementType),
                });
            }

            Methods.AddRange(container.Functions.Select(ReadMethod));

            if (container is ICppGlobalDeclarationContainer global)
            {
                Variables.AddRange(container.Fields.Select(ReadVariable));
                foreach (var childNamespace in global.Namespaces)
                {
                    Read(childNamespace);
                }
            }
        }

        private void ReadRecord(CppClass record)
        {
            Types.Add(new NativeType(record.Name, RecordName(record), DeclaringType(record), RecordKind(record),
                Access(record.Visibility), Location(record))
            {
                IsDefinition = record.IsDefinition,
                IsAnonymous = record.IsAnonymous,
                IsAbstract = record.IsAbstract,
                IsFinal = record.IsFinal,
                SizeInBytes = PositiveSize(record.SizeOf),
                AlignmentInBytes = PositiveSize(record.AlignOf),
                Bases = record.BaseTypes.Select(parent =>
                    new NativeBaseType(ReadType(parent.Type), Access(parent.Visibility), parent.IsVirtual)).ToArray(),
                Fields = record.Fields.Select(ReadVariable).ToArray(),
                TemplateName = TemplateName(record),
                TemplateParameters = ReadTemplateParameters(record.TemplateParameters),
                TemplateArguments = record.TemplateSpecializedArguments.Select(ReadTemplateArgument).ToArray(),
            });

            Methods.AddRange(record.Constructors.Select(ReadMethod));
            Methods.AddRange(record.Destructors.Select(ReadMethod));
            Read(record);
        }

        private NativeMethod ReadMethod(CppFunction method)
        {
            var declaringType = DeclaringType(method);
            var kind = NativeMethodKind.FreeFunction;
            if (method.IsConstructor)
            {
                kind = NativeMethodKind.Constructor;
            }
            else if (method.IsDestructor)
            {
                kind = NativeMethodKind.Destructor;
            }
            else if (declaringType is not null)
            {
                kind = NativeMethodKind.MemberFunction;
            }

            var returnType = kind is NativeMethodKind.Constructor or NativeMethodKind.Destructor
                ? null
                : OptionalType(method.ReturnType);
            var parameters = method.Parameters.Select(parameter => new NativeParameter(parameter.Name,
                ReadType(parameter.Type), parameter.InitExpression?.ToString() ?? parameter.InitValue?.ToString())).ToArray();

            // Keep each declaration and its location. CppAst can report identical spellings for distinct overloads.
            return new NativeMethod(method.Name, DeclarationName(method, method.Name), declaringType, kind,
                Access(method.Visibility), Location(method), returnType, parameters, method.CallingConvention.ToString(),
                method.LinkageKind.ToString())
            {
                // C++ allocation operators are static even without the static specifier.
                IsStatic = method.IsStatic || method.Name is "operator new" or "operator new[]" or "operator delete" or "operator delete[]",
                IsConst = method.IsConst,
                IsVirtual = method.IsVirtual,
                IsPureVirtual = method.IsPureVirtual,
                IsFinal = method.IsFinal,
                IsInline = method.Flags.HasFlag(CppFunctionFlags.Inline),
                HasBody = method.BodySpan.HasValue,
                IsDeleted = method.Flags.HasFlag(CppFunctionFlags.Deleted),
                IsDefaulted = method.Flags.HasFlag(CppFunctionFlags.Defaulted),
                IsVariadic = method.Flags.HasFlag(CppFunctionFlags.Variadic),
                TemplateParameters = ReadTemplateParameters(method.TemplateParameters),
            };
        }

        private NativeVariable ReadVariable(CppField field)
        {
            var hasOffset = field.Parent is CppClass { IsDefinition: true }
                && field.StorageQualifier != CppStorageQualifier.Static && field.Offset >= 0;
            return new NativeVariable(field.Name, DeclarationName(field, field.Name), ReadType(field.Type),
                Access(field.Visibility), Location(field), field.StorageQualifier.ToString(),
                field.InitExpression?.ToString() ?? field.InitValue?.ToString(),
                hasOffset ? field.Offset : null, field.IsBitField ? field.BitFieldWidth : null);
        }

        private NativeTypeReference? OptionalType(CppType? type)
        {
            return type is null ? null : ReadType(type);
        }

        private NativeTypeReference ReadType(CppType type)
        {
            if (typeReferences.TryGetValue(type, out var reference))
            {
                return reference;
            }

            // Recursive template arguments can refer back to the type being projected.
            if (!activeTypes.Add(type))
            {
                return new NativeTypeReference(type.FullName, NativeTypeKind.Unresolved);
            }

            reference = ReadTypeShape(type);
            activeTypes.Remove(type);
            typeReferences.Add(type, reference);
            return reference;
        }

        private NativeTypeReference ReadTypeShape(CppType type)
        {
            var spelling = type.FullName;
            return type switch
            {
                CppClass record => new NativeTypeReference(RecordName(record), RecordKind(record))
                {
                    DeclarationName = RecordName(record),
                    Access = Access(record.Visibility),
                    TemplateName = TemplateName(record),
                    TemplateArguments = record.TemplateSpecializedArguments.Select(ReadTemplateArgument).ToArray(),
                },
                CppEnum enumeration => new NativeTypeReference(spelling, NativeTypeKind.Enum)
                {
                    DeclarationName = DeclarationName(enumeration, enumeration.Name),
                },
                CppTypedef alias => new NativeTypeReference(spelling, NativeTypeKind.Alias)
                {
                    DeclarationName = DeclarationName(alias, alias.Name),
                    ElementType = ReadType(alias.ElementType),
                },
                CppPrimitiveType primitive => new NativeTypeReference(spelling, NativeTypeKind.Primitive)
                {
                    PrimitiveKind = primitive.Kind switch
                    {
                        CppPrimitiveKind.Void => NativePrimitiveKind.Void,
                        CppPrimitiveKind.Bool => NativePrimitiveKind.Bool,
                        CppPrimitiveKind.Char => NativePrimitiveKind.Char,
                        CppPrimitiveKind.UnsignedChar => NativePrimitiveKind.UnsignedChar,
                        CppPrimitiveKind.WChar => NativePrimitiveKind.WideChar,
                        CppPrimitiveKind.Short => NativePrimitiveKind.Short,
                        CppPrimitiveKind.UnsignedShort => NativePrimitiveKind.UnsignedShort,
                        CppPrimitiveKind.Int => NativePrimitiveKind.Int,
                        CppPrimitiveKind.UnsignedInt => NativePrimitiveKind.UnsignedInt,
                        CppPrimitiveKind.Long => NativePrimitiveKind.Long,
                        CppPrimitiveKind.UnsignedLong => NativePrimitiveKind.UnsignedLong,
                        CppPrimitiveKind.LongLong => NativePrimitiveKind.LongLong,
                        CppPrimitiveKind.UnsignedLongLong => NativePrimitiveKind.UnsignedLongLong,
                        CppPrimitiveKind.Float => NativePrimitiveKind.Float,
                        CppPrimitiveKind.Double => NativePrimitiveKind.Double,
                        _ => null,
                    },
                },
                CppPointerType pointer => new NativeTypeReference(spelling, NativeTypeKind.Pointer)
                {
                    ElementType = ReadType(pointer.ElementType),
                },
                CppReferenceType reference => new NativeTypeReference(spelling, NativeTypeKind.Reference)
                {
                    ElementType = ReadType(reference.ElementType),
                },
                CppArrayType array => new NativeTypeReference(spelling, NativeTypeKind.Array)
                {
                    ElementType = ReadType(array.ElementType),
                    ArrayLength = array.Size < 0 ? null : array.Size,
                },
                CppQualifiedType qualified => new NativeTypeReference(spelling, NativeTypeKind.Qualified)
                {
                    ElementType = ReadType(qualified.ElementType),
                    Qualifier = qualified.Qualifier.ToString(),
                },
                CppFunctionType function => new NativeTypeReference(spelling, NativeTypeKind.Function)
                {
                    Function = new NativeFunctionType(ReadType(function.ReturnType),
                        function.Parameters.Select(parameter => ReadType(parameter.Type)).ToArray(),
                        function.CallingConvention.ToString()),
                },
                CppTemplateParameterType or CppTemplateParameterNonType =>
                    new NativeTypeReference(spelling, NativeTypeKind.TemplateParameter),
                CppUnexposedType unresolved => new NativeTypeReference(spelling, NativeTypeKind.Unresolved)
                {
                    TemplateArguments = unresolved.TemplateParameters.Select(parameter =>
                        parameter is CppTemplateArgument argument
                            ? ReadTemplateArgument(argument)
                            : new NativeTemplateArgument(parameter.FullName, ReadType(parameter))).ToArray(),
                },
                _ => new NativeTypeReference(spelling, NativeTypeKind.Unresolved),
            };
        }

        private NativeTemplateArgument ReadTemplateArgument(CppTemplateArgument argument)
        {
            return new NativeTemplateArgument(argument.ArgString, OptionalType(argument.ArgAsType))
            {
                ValueType = argument.SourceParam is CppTemplateParameterNonType parameter
                    ? ReadType(parameter.NoneTemplateType)
                    : null,
            };
        }

        private static string[] ReadTemplateParameters(IEnumerable<CppType> parameters)
        {
            return parameters.Select(parameter => parameter.ToString() ?? parameter.FullName).ToArray();
        }

        private static string? TemplateName(CppClass record)
        {
            if (record.TemplateKind == CppTemplateKind.NormalClass)
            {
                return null;
            }

            var template = record.SpecializedTemplate ?? record;
            return DeclarationName(template, template.Name);
        }

        private static NativeTypeKind RecordKind(CppClass record)
        {
            return record.ClassKind switch
            {
                CppClassKind.Class => NativeTypeKind.Class,
                CppClassKind.Struct => NativeTypeKind.Struct,
                CppClassKind.Union => NativeTypeKind.Union,
                _ => NativeTypeKind.Unresolved,
            };
        }

        private static string RecordName(CppClass record)
        {
            if (record.IsAnonymous)
            {
                return DeclarationName(record, "");
            }

            return record.FullName;
        }

        private static string? DeclaringType(CppElement declaration)
        {
            return declaration.Parent is CppClass record ? RecordName(record) : null;
        }

        private static string DeclarationName(CppElement declaration, string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                var location = Location(declaration);
                name = $"<anonymous@{location.File}:{location.Line}:{location.Column}>";
            }

            var parentName = declaration.Parent switch
            {
                CppClass record => RecordName(record),
                CppNamespace parentNamespace => DeclarationName(parentNamespace, parentNamespace.Name),
                _ => null,
            };
            return parentName is null ? name : $"{parentName}::{name}";
        }

        private static NativeSourceLocation Location(CppElement element)
        {
            var start = element.Span.Start;
            return new NativeSourceLocation(start.File, start.Line, start.Column);
        }

        private static int? PositiveSize(int value)
        {
            return value > 0 ? value : null;
        }

        private static NativeAccess Access(CppVisibility visibility)
        {
            return visibility switch
            {
                CppVisibility.Public => NativeAccess.Public,
                CppVisibility.Protected => NativeAccess.Protected,
                CppVisibility.Private => NativeAccess.Private,
                _ => NativeAccess.Unspecified,
            };
        }
    }
}
