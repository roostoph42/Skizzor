using System.Collections.Generic;
using System.Linq;
using Skizzor.Core.Diagnostics;
using Skizzor.Core.Tree;

namespace Skizzor.Core.Mapping
{
    /// <summary>The outcome of mapping a source tree into an emit-ready target tree.</summary>
    public sealed class MappingResult
    {
        public MappingResult(UiDocument? document, IReadOnlyList<Diagnostic> diagnostics)
        {
            Document = document;
            Diagnostics = diagnostics;
        }

        /// <summary>The mapped tree, in target vocabulary and (ideally) emit-ready.</summary>
        public UiDocument? Document { get; }

        public IReadOnlyList<Diagnostic> Diagnostics { get; }

        public bool HasErrors => Diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error);

        public bool Succeeded => Document != null && !HasErrors;
    }
}
