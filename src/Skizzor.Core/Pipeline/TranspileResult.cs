using System.Collections.Generic;
using System.Linq;
using Skizzor.Core.Diagnostics;

namespace Skizzor.Core.Pipeline
{
    /// <summary>The end-to-end outcome of transpiling XAML to Razor.</summary>
    public sealed class TranspileResult
    {
        public TranspileResult(string? code, IReadOnlyList<Diagnostic> diagnostics)
        {
            Code = code;
            Diagnostics = diagnostics;
        }

        /// <summary>The generated Razor markup, or <c>null</c> if a stage failed.</summary>
        public string? Code { get; }

        public IReadOnlyList<Diagnostic> Diagnostics { get; }

        public bool HasErrors => Diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error);

        public bool Succeeded => Code != null && !HasErrors;
    }
}
