using System;
using System.Collections.Generic;

namespace Skizzor.Core.Tree
{
    /// <summary>
    /// The root container of a parsed document: a single root element plus the
    /// namespace declarations (prefix to URI) seen on it.
    /// </summary>
    public sealed class UiDocument
    {
        public UiDocument(UiElement root)
        {
            Root = root ?? throw new ArgumentNullException(nameof(root));
        }

        public UiElement Root { get; set; }

        public IDictionary<string, string> Namespaces { get; } = new Dictionary<string, string>(StringComparer.Ordinal);

        public override string ToString() => $"UiDocument({Root.TypeName})";
    }
}
