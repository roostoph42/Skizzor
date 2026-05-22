namespace Skizzor.Core.Tree.Values
{
    /// <summary>
    /// A target-language (C#/Razor) expression. The emitter renders it as a Razor
    /// expression, e.g. <c>Attr="@(Code)"</c>. This is the lowered form a mapper
    /// produces from a source <see cref="BindingValue"/> or other markup extension.
    /// </summary>
    public sealed class ExpressionValue : UiValue
    {
        public ExpressionValue(string code)
        {
            Code = code;
        }

        public string Code { get; set; }

        public override bool IsEmitReady => true;

        public override string ToString() => $"@({Code})";
    }
}
