using System;
using System.Collections.Generic;
using System.Linq;

namespace Skizzor.Core.Tree
{
    /// <summary>
    /// An element in the abstract UI tree. On the source side <see cref="TypeName"/>
    /// is the XAML type (e.g. "Button"); after mapping it is the target component
    /// (e.g. "MudButton").
    /// </summary>
    public sealed class UiElement : UiNode
    {
        public UiElement(string typeName)
        {
            TypeName = typeName;
        }

        public string TypeName { get; set; }

        /// <summary>Source namespace prefix the element was declared with, if any (e.g. "x", "av").</summary>
        public string? NamespacePrefix { get; set; }

        /// <summary>Resolved namespace URI for the element, if known.</summary>
        public string? NamespaceUri { get; set; }

        public IList<UiAttribute> Attributes { get; } = new List<UiAttribute>();

        public IList<UiPropertyElement> PropertyElements { get; } = new List<UiPropertyElement>();

        public IList<UiNode> Children { get; } = new List<UiNode>();

        public UiElement Add(UiNode child)
        {
            Children.Add(child ?? throw new ArgumentNullException(nameof(child)));
            return this;
        }

        public UiElement Set(UiAttribute attribute)
        {
            Attributes.Add(attribute ?? throw new ArgumentNullException(nameof(attribute)));
            return this;
        }

        public UiAttribute? GetAttribute(string name, string? attachedOwner = null) =>
            Attributes.FirstOrDefault(a =>
                string.Equals(a.Name, name, StringComparison.Ordinal) &&
                string.Equals(a.AttachedOwner, attachedOwner, StringComparison.Ordinal));

        /// <summary>Direct child elements, skipping text and other node kinds.</summary>
        public IEnumerable<UiElement> ChildElements => Children.OfType<UiElement>();

        public override string ToString() => $"<{TypeName}> ({Attributes.Count} attrs, {Children.Count} children)";
    }
}
