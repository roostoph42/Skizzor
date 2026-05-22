using Skizzor.Core.Tree;

namespace Skizzor.Core.Diagnostics
{
    /// <summary>
    /// A single message produced anywhere in the pipeline (parse, map or emit),
    /// optionally tied to a location in the source document.
    /// </summary>
    public sealed class Diagnostic
    {
        public Diagnostic(DiagnosticSeverity severity, string code, string message, SourceSpan span = default)
        {
            Severity = severity;
            Code = code;
            Message = message;
            Span = span;
        }

        public DiagnosticSeverity Severity { get; }

        /// <summary>A stable identifier, e.g. "SKZ1001", for filtering and documentation.</summary>
        public string Code { get; }

        public string Message { get; }

        public SourceSpan Span { get; }

        public static Diagnostic Error(string code, string message, SourceSpan span = default) =>
            new Diagnostic(DiagnosticSeverity.Error, code, message, span);

        public static Diagnostic Warning(string code, string message, SourceSpan span = default) =>
            new Diagnostic(DiagnosticSeverity.Warning, code, message, span);

        public static Diagnostic Info(string code, string message, SourceSpan span = default) =>
            new Diagnostic(DiagnosticSeverity.Info, code, message, span);

        public override string ToString() => $"{Severity} {Code} {Span}: {Message}";
    }
}
