using Skizzor.Core.Tree;

namespace Skizzor.Radzen.Mapping
{
    /// <summary>
    /// How a single source attribute maps onto a target component attribute:
    /// the renamed target member and whether it should be treated as an event.
    /// </summary>
    public sealed class AttributeRule
    {
        public AttributeRule(string targetName, UiAttributeKind kind = UiAttributeKind.Property)
        {
            TargetName = targetName;
            Kind = kind;
        }

        public string TargetName { get; }

        public UiAttributeKind Kind { get; }
    }
}
