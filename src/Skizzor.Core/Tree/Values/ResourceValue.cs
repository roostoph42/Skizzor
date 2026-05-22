namespace Skizzor.Core.Tree.Values
{
    public enum ResourceKind
    {
        Static,
        Dynamic
    }

    /// <summary>
    /// A resource reference (XAML <c>{StaticResource}</c> / <c>{DynamicResource}</c>).
    /// Source-only: a mapper must lower it before emission.
    /// </summary>
    public sealed class ResourceValue : UiValue
    {
        public ResourceValue(string key, ResourceKind kind = ResourceKind.Static)
        {
            Key = key;
            Kind = kind;
        }

        public string Key { get; set; }

        public ResourceKind Kind { get; set; }

        public override bool IsEmitReady => false;

        public override string ToString() =>
            $"{{{(Kind == ResourceKind.Static ? "StaticResource" : "DynamicResource")} {Key}}}";
    }
}
