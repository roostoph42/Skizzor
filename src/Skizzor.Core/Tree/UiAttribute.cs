using Skizzor.Core.Tree.Values;

namespace Skizzor.Core.Tree
{
    /// <summary>
    /// A single property, event or directive set on a <see cref="UiElement"/>.
    /// Attached properties such as <c>Grid.Row</c> carry their declaring type in
    /// <see cref="AttachedOwner"/> ("Grid") with <see cref="Name"/> as the member ("Row").
    /// </summary>
    public sealed class UiAttribute : UiNode
    {
        public UiAttribute(string name, UiValue value)
        {
            Name = name;
            Value = value;
        }

        public string Name { get; set; }

        /// <summary>Declaring type for an attached property, or <c>null</c> for a direct member.</summary>
        public string? AttachedOwner { get; set; }

        public UiAttributeKind Kind { get; set; } = UiAttributeKind.Property;

        public UiValue Value { get; set; }

        public bool IsAttached => AttachedOwner != null;

        public override string ToString() =>
            (IsAttached ? AttachedOwner + "." : string.Empty) + Name + "=" + Value;
    }
}
