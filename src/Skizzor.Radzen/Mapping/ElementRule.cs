using System;
using System.Collections.Generic;
using Skizzor.Core.Tree;

namespace Skizzor.Radzen.Mapping
{
    /// <summary>
    /// How one source element maps onto a target component: the renamed type and
    /// any per-attribute rules. Attributes without an explicit rule are passed
    /// through under their original name.
    /// </summary>
    public sealed class ElementRule
    {
        public ElementRule(string sourceType, string targetType)
        {
            SourceType = sourceType;
            TargetType = targetType;
        }

        public string SourceType { get; }

        public string TargetType { get; }

        public IDictionary<string, AttributeRule> Attributes { get; } =
            new Dictionary<string, AttributeRule>(StringComparer.Ordinal);

        /// <summary>Adds an attribute rename (and optional event reclassification); returns this for chaining.</summary>
        public ElementRule MapAttribute(string sourceName, string targetName, UiAttributeKind kind = UiAttributeKind.Property)
        {
            Attributes[sourceName] = new AttributeRule(targetName, kind);
            return this;
        }
    }
}
