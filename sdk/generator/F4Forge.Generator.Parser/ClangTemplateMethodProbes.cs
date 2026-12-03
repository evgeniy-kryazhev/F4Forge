using System.Text;
using ClangSharp.Interop;
using CppAst;
using F4Forge.Generator.Parser.Model;

namespace F4Forge.Generator.Parser;

/// <summary>Verifies visible template bodies that Clang has not yet instantiated.</summary>
public static class ClangTemplateMethodProbes
{
    public static NativeLibraryModel Verify(NativeLibraryModel model, string input, string[] arguments)
    {
        var pending = BridgeMethodCatalog.FindTemplateMethodProbes(model).ToArray();
        if (pending.Length == 0)
        {
            return model;
        }

        var methods = model.Methods.ToArray();
        var compilerArguments = arguments.Concat(["-ferror-limit=0", "-ftemplate-backtrace-limit=0", "-Werror=return-type"]).ToArray();
        // Each translation unit needs its own preamble and AST. Bound concurrency by the
        // memory needed to keep them resident, even on machines with many CPU cores.
        const long memoryPerWorker = 4L * 1024 * 1024 * 1024;
        var memoryWorkers = GC.GetGCMemoryInfo().TotalAvailableMemoryBytes / memoryPerWorker;
        var processorWorkers = Environment.ProcessorCount / 2;
        var workerBudget = (int)Math.Min(processorWorkers, memoryWorkers);
        var workers = Math.Clamp(Math.Min(workerBudget, pending.Length / 2048), 1, 4);
        if (workers == 1)
        {
            VerifyBatch(methods, input, compilerArguments, pending);
        }
        else
        {
            var batchSize = (pending.Length + workers - 1) / workers;
            var batches = pending.Chunk(batchSize)
                .Select(batch => Task.Run(() => VerifyBatch(methods, input, compilerArguments, batch))).ToArray();
            Task.WhenAll(batches).GetAwaiter().GetResult();
        }

        return model with { Methods = methods };
    }

    private static void VerifyBatch(NativeMethod[] methods, string input, string[] compilerArguments,
        (int Index, BridgeMethodCatalog.MethodRegistration Registration)[] pending)
    {
        var deferred = new Stack<(int Index, BridgeMethodCatalog.MethodRegistration Registration)[]>();
        using var index = CXIndex.Create();
        var (source, firstProbeLine) = BuildSource(input, pending);
        using var initialFile = CXUnsavedFile.Create(CppParser.CppAstRootFileName, source);
        using var unit = CXTranslationUnit.Parse(index, CppParser.CppAstRootFileName, compilerArguments, [initialFile],
            CXTranslationUnit_Flags.CXTranslationUnit_IncludeAttributedTypes |
            CXTranslationUnit_Flags.CXTranslationUnit_PrecompiledPreamble |
            CXTranslationUnit_Flags.CXTranslationUnit_CreatePreambleOnFirstParse);
        while (pending.Length != 0)
        {
            var rejected = new Dictionary<int, string>();
            var unassignedErrors = new HashSet<string>(StringComparer.Ordinal);
            var unassignedNames = new HashSet<string>(StringComparer.Ordinal);
            for (uint diagnosticIndex = 0; diagnosticIndex < unit.NumDiagnostics; diagnosticIndex++)
            {
                using var diagnostic = unit.GetDiagnostic(diagnosticIndex);
                using var spelling = diagnostic.Spelling;
                var reason = spelling.ToString();
                var probe = FindProbe(diagnostic, firstProbeLine, (uint)pending.Length);
                var undefinedInline = diagnostic.Severity == CXDiagnosticSeverity.CXDiagnostic_Warning &&
                    reason.StartsWith("inline function '", StringComparison.Ordinal) &&
                    reason.EndsWith(" is not defined", StringComparison.Ordinal) && probe.HasValue;
                if (diagnostic.Severity < CXDiagnosticSeverity.CXDiagnostic_Error && !undefinedInline)
                {
                    continue;
                }

                if (probe is { } rejectedIndex)
                {
                    var failed = pending[rejectedIndex];
                    rejected.TryAdd(failed.Index, reason);
                    if (failed.Registration.NativeOwner is { } owner && HasRecordInstantiationNote(diagnostic, owner))
                    {
                        // When the class itself fails to instantiate, no member address can be formed.
                        foreach (var member in pending.Where(candidate => candidate.Registration.NativeOwner == owner))
                        {
                            rejected.TryAdd(member.Index, reason);
                        }
                    }
                }
                else
                {
                    unassignedErrors.Add(reason);
                    AddDiagnosticNames(diagnostic, unassignedNames);
                }
            }

            if (rejected.Count != 0)
            {
                foreach (var (methodIndex, reason) in rejected)
                {
                    methods[methodIndex] = methods[methodIndex] with { TemplateInstantiationError = reason };
                }
                pending = pending.Where(probe => !rejected.ContainsKey(probe.Index)).ToArray();
            }

            if (unassignedErrors.Count != 0 && pending.Length > 1)
            {
                // A diagnostic may lack a probe location but still name a declaration in its notes.
                // Use those names to narrow the next compile, then verify the other group too.
                var suspects = pending.Where(probe => MentionsDiagnosticName(probe.Registration, unassignedNames)).ToArray();
                if (suspects.Length > 0 && suspects.Length < pending.Length)
                {
                    var suspectIndices = suspects.Select(probe => probe.Index).ToHashSet();
                    deferred.Push(pending.Where(probe => !suspectIndices.Contains(probe.Index)).ToArray());
                    pending = suspects;
                }
                else
                {
                    var middle = pending.Length / 2;
                    deferred.Push(pending[middle..]);
                    pending = pending[..middle];
                }
            }
            else if (rejected.Count == 0 && unassignedErrors.Count != 0)
            {
                var methodIndex = pending[0].Index;
                methods[methodIndex] = methods[methodIndex] with { TemplateInstantiationError = unassignedErrors.First() };
                pending = [];
            }
            else if (rejected.Count == 0)
            {
                foreach (var (methodIndex, _) in pending)
                {
                    methods[methodIndex] = methods[methodIndex] with
                    {
                        HasBody = true,
                        HasConcreteTemplateDefinition = true,
                        HasVerifiedOwnedLifetime = methods[methodIndex].Kind == NativeMethodKind.Constructor,
                    };
                }
                pending = [];
            }

            if (pending.Length == 0 && deferred.TryPop(out var next))
            {
                pending = next;
            }
            if (pending.Length != 0)
            {
                (source, firstProbeLine) = BuildSource(input, pending);
                using var file = CXUnsavedFile.Create(CppParser.CppAstRootFileName, source);
                var error = unit.Reparse([file], unit.DefaultReparseOptions);
                if (error != CXErrorCode.CXError_Success)
                {
                    throw new InvalidDataException($"Could not reparse native template method probes: {error}");
                }
            }
        }
    }

    private static void AddDiagnosticNames(CXDiagnostic diagnostic, HashSet<string> names)
    {
        using var spelling = diagnostic.Spelling;
        var fragments = spelling.ToString().Split('\'');
        for (var index = 1; index < fragments.Length; index += 2)
        {
            var fragment = fragments[index];
            if (fragment.Contains("::", StringComparison.Ordinal))
            {
                names.Add(WithoutWhitespace(fragment));
            }
        }

        var children = diagnostic.ChildDiagnostics;
        for (uint index = 0; index < children.NumDiagnostics; index++)
        {
            using var child = children.GetDiagnostic(index);
            AddDiagnosticNames(child, names);
        }
    }

    private static bool MentionsDiagnosticName(BridgeMethodCatalog.MethodRegistration method, HashSet<string> names)
    {
        var methodName = WithoutWhitespace(method.NativeQualifiedName);
        var types = method.Arguments.Prepend(method.ResultType).Select(WithoutWhitespace).ToArray();
        return names.Any(name => methodName.Contains(name, StringComparison.Ordinal) ||
            name.StartsWith($"{methodName}(", StringComparison.Ordinal) ||
            types.Any(type => type.Contains(name, StringComparison.Ordinal)));
    }

    private static string WithoutWhitespace(string name) => string.Concat(name.Where(character => !char.IsWhiteSpace(character)));

    private static bool HasRecordInstantiationNote(CXDiagnostic diagnostic, string owner)
    {
        const string prefix = "in instantiation of template class '";
        var normalizedOwner = WithoutWhitespace(owner);
        var children = diagnostic.ChildDiagnostics;
        for (uint index = 0; index < children.NumDiagnostics; index++)
        {
            using var child = children.GetDiagnostic(index);
            using var spelling = child.Spelling;
            var note = spelling.ToString();
            if (!note.StartsWith(prefix, StringComparison.Ordinal))
            {
                continue;
            }

            var end = note.IndexOf('\'', prefix.Length);
            if (end >= 0 && WithoutWhitespace(note[prefix.Length..end]) == normalizedOwner)
            {
                return true;
            }
        }

        return false;
    }

    private static (string Source, uint FirstLine) BuildSource(string input,
        IReadOnlyList<(int Index, BridgeMethodCatalog.MethodRegistration Registration)> pending)
    {
        const string preamble = """

            namespace F4ForgeTemplateMethodProbes {
            template<class T> using Result = T;
            template<class T, class... A> void Construct(A... arguments)
            {
                T value(static_cast<A&&>(arguments)...);
            }
            """;
        var source = new StringBuilder(input).AppendLine(preamble);
        var firstProbeLine = (uint)(input.Count(character => character == '\n') +
            preamble.Count(character => character == '\n')) + 2;
        foreach (var (methodIndex, method) in pending)
        {
            if (method.Method.Kind == NativeMethodKind.Constructor)
            {
                var arguments = method.Arguments.Prepend($"::{method.ResultType}");
                source.AppendLine($"auto Method{methodIndex} = &Construct<{string.Join(", ", arguments)}>;");
                continue;
            }

            var pointer = method.IsInstanceMethod ? $"::{method.NativeOwner}::*" : "*";
            var parameters = method.IsInstanceMethod ? method.Arguments.Skip(1) : method.Arguments;
            if (method.Method.IsVariadic)
            {
                parameters = parameters.Append("...");
            }

            // ODR-use forces instantiation. An unevaluated expression would only check the declaration.
            var signature = $"Result<{method.ResultType}> ({pointer})({string.Join(", ", parameters)}){method.Qualifiers}";
            source.AppendLine($"auto Method{methodIndex} = static_cast<{signature}>(&::{method.NativeQualifiedName});");
        }

        return (source.AppendLine("}").ToString(), firstProbeLine);
    }

    private static int? FindProbe(CXDiagnostic diagnostic, uint firstLine, uint count)
    {
        var location = diagnostic.Location;
        if (location.IsFromMainFile)
        {
            location.GetFileLocation(out _, out var line, out _, out _);
            if (line >= firstLine && line - firstLine < count)
            {
                return (int)(line - firstLine);
            }
        }

        var children = diagnostic.ChildDiagnostics;
        for (uint index = 0; index < children.NumDiagnostics; index++)
        {
            using var child = children.GetDiagnostic(index);
            if (FindProbe(child, firstLine, count) is { } found)
            {
                return found;
            }
        }

        return null;
    }
}
