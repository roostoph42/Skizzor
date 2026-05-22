namespace Skizzor.Core.Tree.Values
{
    /// <summary>A constant value, rendered verbatim (HTML-encoded) as an attribute value.</summary>
    public sealed class LiteralValue : UiValue
    {
        public LiteralValue(string text)
        {
            Text = text;
        }

        public string Text { get; set; }

        public override bool IsEmitReady => true;

        public override string ToString() => $"\"{Text}\"";
    }
}
