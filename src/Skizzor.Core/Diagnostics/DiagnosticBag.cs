using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Skizzor.Core.Tree;

namespace Skizzor.Core.Diagnostics
{
    /// <summary>
    /// A mutable collector of <see cref="Diagnostic"/>s for pipeline stages to write into.
    /// </summary>
    public sealed class DiagnosticBag : IEnumerable<Diagnostic>
    {
        private readonly List<Diagnostic> _items = new List<Diagnostic>();

        public int Count => _items.Count;

        public bool HasErrors => _items.Any(i => i.Severity == DiagnosticSeverity.Error);

        public void Add(Diagnostic diagnostic) => _items.Add(diagnostic);

        public void Error(string code, string message, SourceSpan span = default) =>
            _items.Add(Diagnostic.Error(code, message, span));

        public void Warning(string code, string message, SourceSpan span = default) =>
            _items.Add(Diagnostic.Warning(code, message, span));

        public void Info(string code, string message, SourceSpan span = default) =>
            _items.Add(Diagnostic.Info(code, message, span));

        public void AddRange(IEnumerable<Diagnostic> diagnostics) => _items.AddRange(diagnostics);

        public IReadOnlyList<Diagnostic> ToReadOnly() => _items.ToArray();

        public IEnumerator<Diagnostic> GetEnumerator() => _items.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
