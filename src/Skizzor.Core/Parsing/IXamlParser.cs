namespace Skizzor.Core.Parsing
{
    /// <summary>
    /// A swappable front-end that reads one XAML dialect (WPF, Avalonia, ...) and
    /// produces the source-vocabulary abstract UI tree. Implementations live in
    /// their own packages, e.g. Skizzor.Wpf or Skizzor.Avalonia.
    /// </summary>
    public interface IXamlParser
    {
        /// <summary>Stable dialect identifier, e.g. "wpf" or "avalonia".</summary>
        string DialectId { get; }

        ParseResult Parse(string xaml, ParseOptions? options = null);
    }
}
