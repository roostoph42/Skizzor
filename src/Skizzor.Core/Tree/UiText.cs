namespace Skizzor.Core.Tree
{
    /// <summary>
    /// Literal text content sitting between elements, e.g. the inline text of a
    /// <c>TextBlock</c>.
    /// </summary>
    public sealed class UiText : UiNode
    {
        public UiText(string text)
        {
            Text = text;
        }

        public string Text { get; set; }

        public override string ToString() => Text;
    }
}
