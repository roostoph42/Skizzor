using System.Collections.Generic;

namespace Skizzor.Core.Tree
{
    /// <summary>
    /// A property set via XAML property-element syntax, e.g.
    /// <c>&lt;Grid.RowDefinitions&gt;...&lt;/Grid.RowDefinitions&gt;</c>, whose value is
    /// element content rather than a scalar. Attached forms (owner differs from the
    /// hosting element) carry the declaring type in <see cref="AttachedOwner"/>.
    /// </summary>
    public sealed class UiPropertyElement : UiNode
    {
        public UiPropertyElement(string name)
        {
            Name = name;
        }

        public string Name { get; set; }

        public string? AttachedOwner { get; set; }

        public IList<UiNode> Children { get; } = new List<UiNode>();

        public bool IsAttached => AttachedOwner != null;

        public override string ToString() =>
            (IsAttached ? AttachedOwner + "." : string.Empty) + Name + $" ({Children.Count} children)";
    }
}
