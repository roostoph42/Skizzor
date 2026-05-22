namespace Skizzor.Core.Tree.Values
{
    /// <summary>
    /// A source data binding (XAML <c>{Binding ...}</c>). This is a source-only kind:
    /// a mapper must lower it into an <see cref="ExpressionValue"/> (or a target-specific
    /// bind attribute) before emission.
    /// </summary>
    public sealed class BindingValue : UiValue
    {
        public string? Path { get; set; }

        public BindingMode Mode { get; set; } = BindingMode.Default;

        public string? ElementName { get; set; }

        public string? Converter { get; set; }

        public string? FallbackValue { get; set; }

        public override bool IsEmitReady => false;

        public override string ToString() => $"{{Binding {Path}}}";
    }
}
