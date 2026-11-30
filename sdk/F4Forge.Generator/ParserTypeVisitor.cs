using CppSharp;
using CppSharp.Parser.AST;
using ParserType = CppSharp.Parser.AST.Type;

namespace F4Forge.Generator;

// CppSharp returns base wrappers for qualified types. Its visitor provides their typed views.
internal sealed class ParserTypeVisitor : TypeVisitor<ParserType?>
{
    public override ParserType? VisitTag(TagType type) => type;
    public override ParserType? VisitArray(ArrayType type) => type;
    public override ParserType? VisitFunction(FunctionType type) => type;
    public override ParserType? VisitPointer(PointerType type) => type;
    public override ParserType? VisitMemberPointer(MemberPointerType type) => null;
    public override ParserType? VisitTypedef(TypedefType type) => type;
    public override ParserType? VisitAttributed(AttributedType type) => Visit(type.Equivalent.Type);
    public override ParserType? VisitDecayed(DecayedType type) => Visit(type.Decayed.Type);
    public override ParserType? VisitTemplateSpecialization(TemplateSpecializationType type) => type;
    public override ParserType? VisitDependentTemplateSpecialization(DependentTemplateSpecializationType type) => null;
    public override ParserType? VisitTemplateParameter(TemplateParameterType type) => null;
    public override ParserType? VisitTemplateParameterSubstitution(TemplateParameterSubstitutionType type) => Visit(type.Replacement.Type);
    public override ParserType? VisitInjectedClassName(InjectedClassNameType type) => null;
    public override ParserType? VisitDependentName(DependentNameType type) => null;
    public override ParserType? VisitBuiltin(BuiltinType type) => type;
    public override ParserType? VisitPackExpansion(PackExpansionType type) => null;
    public override ParserType? VisitUnaryTransform(UnaryTransformType type) => null;
    public override ParserType? VisitUnresolvedUsing(UnresolvedUsingType type) => null;
    public override ParserType? VisitVector(VectorType type) => null;
}
