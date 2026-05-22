using System.Collections.Generic;
using System.Linq;
using Skizzor.Core.Diagnostics;

namespace Skizzor.Core.Emitting
{
    /// <summary>The outcome of emitting a target tree to Razor markup.</summary>
    public sealed class EmitResult
    {
        public EmitResult(string code, IReadOnlyList<Diagnostic> diagnostics)
        {
            Code = code;
            Diagnostics = diagnostics;
        }

        public string Code { get; }

        public IReadOnlyList<Diagnostic> Diagnostics { get; }

        public bool HasErrors => Diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error);
    }
}
