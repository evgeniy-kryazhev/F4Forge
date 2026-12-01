using CppSharp.AST;
using CppSharp.Generators;
using CppSharp.Generators.CSharp;

namespace F4Forge.Generator;

// CppSharp emits the public declarations. Only their bodies use the F4Forge wire ABI.
internal sealed class BridgeCSharpSources : CSharpSources
{
    private static readonly TagType OwnedValue = new(new Class { Name = "NativeValue" });
    private static readonly TagType VariableArguments = new(new Class { Name = "BridgeArgument" });

    internal BridgeCSharpSources(BindingContext context) : base(context)
    {
        TypePrinter = new WireTypePrinter(context);
    }

    private sealed class WireTypePrinter(BindingContext context) : CSharpTypePrinter(context)
    {
        public override TypePrinterResult VisitPrimitiveType(PrimitiveType primitive, TypeQualifiers qualifiers)
        {
            if (primitive == PrimitiveType.IntPtr)
            {
                return "nint";
            }
            return base.VisitPrimitiveType(primitive, qualifiers);
        }

        public override TypePrinterResult VisitTagType(TagType type, TypeQualifiers qualifiers)
        {
            if (ReferenceEquals(type, OwnedValue))
            {
                return "NativeValue";
            }
            return base.VisitTagType(type, qualifiers);
        }

        public override TypePrinterResult VisitParameter(Parameter parameter, bool hasName)
        {
            if (ReferenceEquals(parameter.Type, VariableArguments))
            {
                return $"params global::System.ReadOnlySpan<BridgeArgument> {parameter.Name}";
            }
            return base.VisitParameter(parameter, hasName);
        }
    }

    private static BuiltinType Scalar(string wireType)
    {
        var primitive = wireType switch
        {
            "void" => PrimitiveType.Void,
            "bool" => PrimitiveType.Bool,
            "sbyte" => PrimitiveType.SChar,
            "byte" => PrimitiveType.UChar,
            "short" => PrimitiveType.Short,
            "ushort" => PrimitiveType.UShort,
            "int" => PrimitiveType.Int,
            "uint" => PrimitiveType.UInt,
            "long" => PrimitiveType.LongLong,
            "ulong" => PrimitiveType.ULongLong,
            "float" => PrimitiveType.Float,
            "double" => PrimitiveType.Double,
            "nint" => PrimitiveType.IntPtr,
            _ => throw new ArgumentException($"Unknown bridge scalar {wireType}.")
        };
        return new BuiltinType(primitive);
    }

    private static QualifiedType ProjectType(string wireType)
    {
        CppSharp.AST.Type type = wireType switch
        {
            "NativeValue" => OwnedValue,
            _ => Scalar(wireType)
        };
        return new QualifiedType(type);
    }

    internal void EmitMethod(string name, string result, IEnumerable<(string Type, string Name)> parameters,
        string expression, bool isStatic = true, int indentation = 8, bool isVariadic = false)
    {
        var method = new Method
        {
            Name = name,
            IsStatic = isStatic,
            ReturnType = ProjectType(result)
        };
        foreach (var (type, parameterName) in parameters)
        {
            method.Parameters.Add(new Parameter { Name = parameterName, QualifiedType = ProjectType(type) });
        }
        if (isVariadic)
        {
            method.Parameters.Add(new Parameter
            {
                Name = "variableArguments",
                QualifiedType = new QualifiedType(VariableArguments)
            });
        }
        Write(new string(' ', indentation) + "public ");
        GenerateMethodSpecifier(method);
        WriteLine($" => {expression};");
    }

    internal void EmitEnum(string name, string underlying, IEnumerable<(string Name, ulong Value)> items)
    {
        var declaration = new Enumeration
        {
            Name = name,
            Access = AccessSpecifier.Public,
            BuiltinType = Scalar(underlying)
        };
        foreach (var (itemName, value) in items)
        {
            declaration.AddItem(new Enumeration.Item
            {
                Name = itemName,
                Namespace = declaration,
                Value = value,
                ExplicitValue = true
            });
        }
        Indent();
        declaration.Visit(this);
        Unindent();
    }

    internal void EmitInvoke(string name, string result, IReadOnlyList<(string Type, string Name)> parameters,
        string route, int indentation = 8, bool isVariadic = false)
    {
        var invoke = result switch
        {
            "void" => "InvokeVoid",
            "NativeValue" => "InvokeValue",
            _ => $"Invoke<{result}>"
        };
        var arguments = parameters.Select(parameter => "(BridgeArgument)" + parameter.Name).ToList();
        if (isVariadic)
        {
            arguments.Add("..variableArguments");
            var packed = $"(global::System.ReadOnlySpan<BridgeArgument>)[{string.Join(", ", arguments)}]";
            arguments.Clear();
            arguments.Add(packed);
        }
        arguments.Insert(0, $"\"{route}\"");
        var expression = $"Bridge.{invoke}({string.Join(", ", arguments)})";
        EmitMethod(name, result, parameters, expression, indentation: indentation, isVariadic: isVariadic);
    }
}
