using CppSharp.AST;
using CppSharp.Generators;
using CppSharp.Generators.CSharp;

namespace F4Forge.Generator;

// CppSharp emits the public declarations. Only their bodies use the F4Forge wire ABI.
internal sealed class BridgeCSharpSources : CSharpSources
{
    private static readonly TagType OwnedValue = new(new Class { Name = "NativeValue" });
    private static readonly TagType VariableArguments = new(new Class { Name = "BridgeArgument" });

    private readonly Dictionary<(DeclarationContext Parent, string Name), BridgeClass> classes = [];
    private readonly string defaultNamespace;

    internal BridgeCSharpSources(BindingContext context, string filename, string defaultNamespace)
        : base(context, [new TranslationUnit(filename) { Module = new Module("F4Forge") { OutputNamespace = "" } }])
    {
        this.defaultNamespace = defaultNamespace;
        TypePrinter = new WireTypePrinter(context);
    }

    internal BridgeClass Type(string name, DeclarationContext? parent = null, string? namespaceName = null,
        string? constructorParameters = null, bool eventPayload = false)
    {
        parent ??= TranslationUnit.FindCreateNamespace(namespaceName ?? defaultNamespace);
        if (classes.TryGetValue((parent, name), out var existing))
        {
            return existing;
        }
        var declaration = new BridgeClass
        {
            Name = name,
            Namespace = parent,
            Access = AccessSpecifier.Public,
            IsStatic = constructorParameters is null,
            ConstructorParameters = constructorParameters,
            EventPayload = eventPayload
        };
        parent.Declarations.Add(declaration);
        classes.Add((parent, name), declaration);
        return declaration;
    }

    public override void GenerateUsings()
    {
        WriteLine("#nullable enable");
        WriteLine("#pragma warning disable CS1591");
        WriteLine("using global::F4Forge.Bridge;");
    }

    public override void GenerateClassSpecifier(Class declaration)
    {
        var bridgeType = (BridgeClass)declaration;
        if (bridgeType.ConstructorParameters is null)
        {
            base.GenerateClassSpecifier(declaration);
            return;
        }
        var kind = bridgeType.EventPayload ? "record struct" : "struct";
        Write($"public readonly {kind} {bridgeType.Name}({bridgeType.ConstructorParameters})");
    }

    public override bool VisitClassDecl(Class declaration)
    {
        // The projected classes contain bridge calls, so they need no CppSharp interop layout.
        GenerateClassSpecifier(declaration);
        NewLine();
        WriteOpenBraceAndIndent();
        VisitDeclContext(declaration);
        foreach (var member in ((BridgeClass)declaration).Members)
        {
            WriteLine(member);
        }
        foreach (var method in declaration.Methods)
        {
            Write("public ");
            GenerateMethodSpecifier(method);
            WriteLine($" => {method.Body};");
        }
        UnindentAndWriteCloseBrace();
        return true;
    }

    internal string Render()
    {
        Process();
        return Generate();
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

    internal sealed class BridgeClass : Class
    {
        internal string? ConstructorParameters { get; init; }
        internal bool EventPayload { get; init; }
        internal List<string> Members { get; } = [];

        internal void EmitMethod(string name, string result, IEnumerable<(string Type, string Name)> parameters,
            string expression, bool isStatic = true, bool isVariadic = false)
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
            method.Namespace = this;
            method.Body = expression;
            Methods.Add(method);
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
            declaration.Namespace = this;
            Declarations.Add(declaration);
        }

        internal void EmitInvoke(string name, string result, IReadOnlyList<(string Type, string Name)> parameters,
            string route, bool isVariadic = false)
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
            EmitMethod(name, result, parameters, expression, isVariadic: isVariadic);
        }
    }
}
