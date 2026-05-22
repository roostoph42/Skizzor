using System.Collections.Generic;
using System.Linq;
using Skizzor.Core.Diagnostics;
using Skizzor.Core.Tree;

namespace Skizzor.Core.Parsing
{
    /// <summary>The outcome of parsing source XAML into the abstract UI tree.</summary>
    public sealed class ParseResult
    {
        public ParseResult(UiDocument? document, IReadOnlyList<Diagnostic> diagnostics)
        {
            Document = document;
            Diagnostics = diagnostics;
        }

        public UiDocument? Document { get; }

        public IReadOnlyList<Diagnostic> Diagnostics { get; }

        public bool HasErrors => Diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error);

        public bool Succeeded => Document != null && !HasErrors;
    }
}
