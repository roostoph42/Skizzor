using System;
using System.Collections.Generic;

namespace Skizzor.Radzen.Mapping
{
    /// <summary>
    /// A configurable registry of <see cref="ElementRule"/>s keyed by source type
    /// name. Start from <see cref="RadzenMapper.CreateDefaultMap"/> and add or
    /// override rules to customise the mapping.
    /// </summary>
    public sealed class ComponentMap
    {
        private readonly Dictionary<string, ElementRule> _rules = new Dictionary<string, ElementRule>(StringComparer.Ordinal);

        public int Count => _rules.Count;

        public ComponentMap Add(ElementRule rule)
        {
            _rules[rule.SourceType] = rule;
            return this;
        }

        /// <summary>Registers a type rename and returns the rule so attributes can be configured fluently.</summary>
        public ElementRule Map(string sourceType, string targetType)
        {
            var rule = new ElementRule(sourceType, targetType);
            _rules[sourceType] = rule;
            return rule;
        }

        public bool TryGetRule(string sourceType, out ElementRule? rule) => _rules.TryGetValue(sourceType, out rule);
    }
}
