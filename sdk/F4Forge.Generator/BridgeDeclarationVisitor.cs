using CppSharp;
using System.Runtime.CompilerServices;
using Native = CppSharp.Parser.AST;
using Managed = CppSharp.AST;

namespace F4Forge.Generator;

// Keep the native declarations as the ABI authority. CppSharp's context converter
// enumerates scopes and members; its managed visitor traverses only lexical children.
internal sealed class BridgeDeclarationVisitor : DeclConverter
{
    private readonly Dictionary<nint, Managed.Declaration> declarations = [];
    private readonly Dictionary<Managed.Declaration, Native.Declaration> originals = [];

    // CppSharp also converts layout types while enumerating members. The bridge has
    // its own layout routes and never emits a managed mirror of a native class.
    private sealed class HandleTypes : TypeConverter
    {
        private static readonly Managed.Type Handle = new Managed.BuiltinType(Managed.PrimitiveType.IntPtr);
        public override Managed.Type VisitTag(Native.TagType type) => Handle;
        public override Managed.Type VisitTemplateSpecialization(Native.TemplateSpecializationType type) => Handle;
        public override Managed.Type VisitTypedef(Native.TypedefType type) => Handle;
        public override Managed.Type VisitInjectedClassName(Native.InjectedClassNameType type) => Handle;
        public override Managed.Type VisitFunction(Native.FunctionType type) => Handle;
        public override Managed.Type VisitTemplateParameter(Native.TemplateParameterType type) => Handle;
        public override Managed.Type VisitTemplateParameterSubstitution(Native.TemplateParameterSubstitutionType type) => Handle;
        public override Managed.Type VisitDependentTemplateSpecialization(Native.DependentTemplateSpecializationType type) => Handle;
        public override Managed.Type VisitDependentName(Native.DependentNameType type) => Handle;
    }

    internal BridgeDeclarationVisitor() : base(new HandleTypes(), new CommentConverter(), new StmtConverter()) { }

    public override Managed.Declaration Visit(Native.Declaration declaration)
    {
        if (declaration is null)
        {
            return null!;
        }
        if (declarations.TryGetValue(declaration.__Instance, out var existing))
        {
            // Layout references can arrive as base wrappers before the lexical declaration.
            if (originals[existing].GetType().IsAssignableFrom(declaration.GetType()))
            {
                originals[existing] = declaration;
            }
            return existing;
        }
        // No function-type conversion here: it would discard ABI details and rejects
        // the C++ comparison operator <=>. ReadMethod uses the exact native declaration instead.
        Managed.Declaration node = declaration.Kind switch
        {
            Native.DeclarationKind.TranslationUnit => new Managed.TranslationUnit(),
            Native.DeclarationKind.Namespace => new Managed.Namespace(),
            Native.DeclarationKind.Class or Native.DeclarationKind.ClassTemplateSpecialization or
                Native.DeclarationKind.ClassTemplatePartialSpecialization => new Managed.Class(),
            Native.DeclarationKind.Method => new Managed.Method(),
            Native.DeclarationKind.Function => new Managed.Function(),
            Native.DeclarationKind.Enumeration => new Managed.Enumeration(),
            Native.DeclarationKind.Variable => new Managed.Variable(),
            Native.DeclarationKind.Field => new Managed.Field(),
            Native.DeclarationKind.Friend => new Managed.Friend(),
            Native.DeclarationKind.TypeAlias => new Managed.TypeAlias(),
            Native.DeclarationKind.Typedef => new Managed.TypedefDecl(),
            Native.DeclarationKind.AccessSpecifier => new Managed.AccessSpecifierDecl(),
            Native.DeclarationKind.ClassTemplate => new Managed.ClassTemplate(),
            Native.DeclarationKind.FunctionTemplate => new Managed.FunctionTemplate(),
            Native.DeclarationKind.TypeAliasTemplate => new Managed.TypeAliasTemplate(),
            Native.DeclarationKind.VarTemplate => new Managed.VarTemplate(),
            _ => throw new NotSupportedException($"Unsupported declaration node: {declaration.Kind}.")
        };
        declarations.Add(declaration.__Instance, node);
        originals.Add(node, declaration);
        node.Name = declaration.Name;
        node.IsIncomplete = declaration.IsIncomplete;
        node.Namespace = (Managed.DeclarationContext)Visit(declaration.Namespace);
        return node;
    }

    // CppSharp calls this same class walker for ordinary definitions. Explicit
    // template instantiations are separate roots selected by the bridge's ABI rules.
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "VisitClass")]
    private static extern void VisitClassMembers(DeclConverter converter, Native.Class record, Managed.Class node);

    internal void Read(Native.TranslationUnit unit, BridgeCatalog catalog)
    {
        var node = (Managed.TranslationUnit)Visit(unit);
        VisitDeclContext(unit, node);
        new CatalogVisitor(this, catalog).VisitTranslationUnit(node);
    }

    private sealed class CatalogVisitor : Managed.AstVisitor
    {
        private readonly BridgeDeclarationVisitor converter;
        private readonly BridgeCatalog catalog;

        internal CatalogVisitor(BridgeDeclarationVisitor converter, BridgeCatalog catalog)
        {
            this.converter = converter;
            this.catalog = catalog;
            VisitOptions.ResetFlags(Managed.VisitFlags.ClassMethods | Managed.VisitFlags.ClassFields | Managed.VisitFlags.NamespaceEnums |
                Managed.VisitFlags.NamespaceVariables | Managed.VisitFlags.NamespaceTemplates);
        }

        private bool ReadTemplate(Managed.Template template)
        {
            var native = (Native.Template)converter.originals[template];
            catalog.ReadTemplate(native);
            foreach (var record in CppSharpDeclarations.ConcreteClasses(native))
            {
                var node = (Managed.Class)converter.Visit(record);
                if (!Visited.Contains(node))
                {
                    VisitClassMembers(converter, record, node);
                    node.Visit(this);
                }
            }
            return true;
        }

        public override bool VisitClassTemplateDecl(Managed.ClassTemplate template) => ReadTemplate(template);
        public override bool VisitFunctionTemplateDecl(Managed.FunctionTemplate template) => ReadTemplate(template);
        public override bool VisitTypeAliasTemplateDecl(Managed.TypeAliasTemplate template) => ReadTemplate(template);
        public override bool VisitVarTemplateDecl(Managed.VarTemplate template) => ReadTemplate(template);

        public override bool VisitClassDecl(Managed.Class node)
        {
            if (node.IsIncomplete || Visited.Contains(node))
            {
                return false;
            }
            catalog.ReadRecord((Native.Class)converter.originals[node]);
            return base.VisitClassDecl(node);
        }

        public override bool VisitMethodDecl(Managed.Method node)
        {
            if (!VisitDeclaration(node))
            {
                return false;
            }
            var method = (Native.Method)converter.originals[node];
            var owner = (Native.Class)converter.originals[node.Namespace];
            catalog.ReadMethod(method, owner);
            return true;
        }

        public override bool VisitFieldDecl(Managed.Field node)
        {
            if (!VisitDeclaration(node))
            {
                return false;
            }
            var field = (Native.Field)converter.originals[node];
            var owner = (Native.Class)converter.originals[node.Namespace];
            catalog.ReadField(owner, field);
            return true;
        }

        public override bool VisitFunctionDecl(Managed.Function node)
        {
            catalog.ReadFunction((Native.Function)converter.originals[node]);
            return true;
        }

        public override bool VisitEnumDecl(Managed.Enumeration node)
        {
            catalog.ReadEnum((Native.Enumeration)converter.originals[node]);
            return true;
        }

        public override bool VisitVariableDecl(Managed.Variable node)
        {
            catalog.ReadVariable((Native.Variable)converter.originals[node]);
            return true;
        }
    }
}
