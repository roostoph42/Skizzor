namespace Skizzor.Core.Tree
{
    /// <summary>
    /// A 1-based location in the original source document, used for diagnostics
    /// and to trace generated output back to the XAML it came from.
    /// </summary>
    public readonly struct SourceSpan
    {
        public SourceSpan(int line, int column)
        {
            Line = line;
            Column = column;
        }

        public int Line { get; }

        public int Column { get; }

        public static SourceSpan Unknown => new SourceSpan(0, 0);

        public bool IsKnown => Line > 0;

        public override string ToString() => IsKnown ? $"({Line},{Column})" : "(unknown)";
    }
}
