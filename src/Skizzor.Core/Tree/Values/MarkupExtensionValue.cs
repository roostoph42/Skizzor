using System;
using System.Collections.Generic;
using System.Linq;

namespace Skizzor.Core.Tree.Values
{
    /// <summary>
    /// A generic markup extension that has no dedicated value type, e.g.
    /// <c>{x:Static ...}</c>, <c>{TemplateBinding ...}</c> or a custom extension.
    /// Source-only: a mapper must lower it before emission. Dedicated extensions
    /// such as bindings and resources use <see cref="BindingValue"/> / <see cref="ResourceValue"/> instead.
    /// </summary>
    public sealed class MarkupExtensionValue : UiValue
    {
        public MarkupExtensionValue(string name)
        {
            Name = name;
        }

        /// <summary>The extension name, including any prefix, e.g. "x:Static".</summary>
        public string Name { get; set; }

        /// <summary>Positional arguments, in source order.</summary>
        public IList<string> Arguments { get; } = new List<string>();

        /// <summary>Named arguments (<c>Prop=Value</c>).</summary>
        public IDictionary<string, string> Properties { get; } = new Dictionary<string, string>(StringComparer.Ordinal);

        public override bool IsEmitReady => false;

        public override string ToString()
        {
            var parts = Arguments.Concat(Properties.Select(kv => $"{kv.Key}={kv.Value}"));
            return $"{{{Name} {string.Join(", ", parts)}}}";
        }
    }
}
