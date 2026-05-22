namespace Skizzor.Core.Parsing
{
    /// <summary>Optional inputs that influence how a XAML dialect is parsed.</summary>
    public sealed class ParseOptions
    {
        /// <summary>Path of the source file, used only to enrich diagnostics.</summary>
        public string? SourcePath { get; set; }

        public static ParseOptions Default { get; } = new ParseOptions();
    }
}
