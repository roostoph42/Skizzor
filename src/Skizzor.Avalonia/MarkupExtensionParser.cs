using System;
using System.Collections.Generic;
using System.Text;
using Skizzor.Core.Tree.Values;

namespace Skizzor.Avalonia
{
    /// <summary>
    /// Parses an Avalonia markup-extension attribute value such as
    /// <c>{Binding Path=Name, Mode=TwoWay}</c> into the matching <see cref="UiValue"/>.
    /// Bindings and resources get dedicated value types; everything else becomes a
    /// generic <see cref="MarkupExtensionValue"/> for a mapper to lower.
    /// </summary>
    internal static class MarkupExtensionParser
    {
        /// <summary>True when <paramref name="value"/> is a markup extension (and not the <c>{}</c> escape).</summary>
        public static bool IsMarkupExtension(string value) =>
            value.Length >= 2 && value[0] == '{' && value[1] != '}';

        public static UiValue Parse(string raw)
        {
            var inner = raw.Substring(1, raw.Length - 2).Trim();
            if (inner.Length == 0)
            {
                return new MarkupExtensionValue(string.Empty);
            }

            var nameEnd = IndexOfTopLevel(inner, char.IsWhiteSpace);
            string name;
            string argsPart;
            if (nameEnd < 0)
            {
                name = inner;
                argsPart = string.Empty;
            }
            else
            {
                name = inner.Substring(0, nameEnd);
                argsPart = inner.Substring(nameEnd + 1).Trim();
            }

            var positional = new List<string>();
            var named = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var arg in SplitArguments(argsPart))
            {
                var trimmed = arg.Trim();
                if (trimmed.Length == 0)
                {
                    continue;
                }

                var eq = IndexOfTopLevel(trimmed, c => c == '=');
                if (eq >= 0)
                {
                    var key = trimmed.Substring(0, eq).Trim();
                    var val = StripQuotes(trimmed.Substring(eq + 1).Trim());
                    named[key] = val;
                }
                else
                {
                    positional.Add(StripQuotes(trimmed));
                }
            }

            switch (name)
            {
                case "Binding":
                case "CompiledBinding":
                case "ReflectionBinding":
                    return BuildBinding(positional, named);
                case "StaticResource":
                    return BuildResource(positional, named, ResourceKind.Static);
                case "DynamicResource":
                    return BuildResource(positional, named, ResourceKind.Dynamic);
                default:
                    var extension = new MarkupExtensionValue(name);
                    foreach (var p in positional)
                    {
                        extension.Arguments.Add(p);
                    }

                    foreach (var kv in named)
                    {
                        extension.Properties[kv.Key] = kv.Value;
                    }

                    return extension;
            }
        }

        private static BindingValue BuildBinding(IReadOnlyList<string> positional, IReadOnlyDictionary<string, string> named)
        {
            var binding = new BindingValue();
            if (positional.Count > 0)
            {
                binding.Path = positional[0];
            }

            if (named.TryGetValue("Path", out var path))
            {
                binding.Path = path;
            }

            if (named.TryGetValue("ElementName", out var elementName))
            {
                binding.ElementName = elementName;
            }

            if (named.TryGetValue("Converter", out var converter))
            {
                binding.Converter = converter;
            }

            if (named.TryGetValue("FallbackValue", out var fallback))
            {
                binding.FallbackValue = fallback;
            }

            if (named.TryGetValue("Mode", out var mode) && Enum.TryParse(mode, out BindingMode parsedMode))
            {
                binding.Mode = parsedMode;
            }

            return binding;
        }

        private static ResourceValue BuildResource(IReadOnlyList<string> positional, IReadOnlyDictionary<string, string> named, ResourceKind kind)
        {
            string key = positional.Count > 0
                ? positional[0]
                : named.TryGetValue("ResourceKey", out var resourceKey) ? resourceKey : string.Empty;
            return new ResourceValue(key, kind);
        }

        private static List<string> SplitArguments(string text)
        {
            var result = new List<string>();
            if (string.IsNullOrEmpty(text))
            {
                return result;
            }

            var depth = 0;
            var quote = '\0';
            var builder = new StringBuilder();
            foreach (var ch in text)
            {
                if (quote != '\0')
                {
                    if (ch == quote)
                    {
                        quote = '\0';
                    }

                    builder.Append(ch);
                    continue;
                }

                switch (ch)
                {
                    case '\'':
                    case '"':
                        quote = ch;
                        builder.Append(ch);
                        break;
                    case '{':
                        depth++;
                        builder.Append(ch);
                        break;
                    case '}':
                        depth--;
                        builder.Append(ch);
                        break;
                    case ',' when depth == 0:
                        result.Add(builder.ToString());
                        builder.Clear();
                        break;
                    default:
                        builder.Append(ch);
                        break;
                }
            }

            if (builder.Length > 0)
            {
                result.Add(builder.ToString());
            }

            return result;
        }

        private static int IndexOfTopLevel(string text, Func<char, bool> predicate)
        {
            var depth = 0;
            var quote = '\0';
            for (var i = 0; i < text.Length; i++)
            {
                var ch = text[i];
                if (quote != '\0')
                {
                    if (ch == quote)
                    {
                        quote = '\0';
                    }

                    continue;
                }

                if (ch == '\'' || ch == '"')
                {
                    quote = ch;
                }
                else if (ch == '{')
                {
                    depth++;
                }
                else if (ch == '}')
                {
                    depth--;
                }
                else if (depth == 0 && predicate(ch))
                {
                    return i;
                }
            }

            return -1;
        }

        private static string StripQuotes(string value)
        {
            if (value.Length >= 2 &&
                ((value[0] == '\'' && value[value.Length - 1] == '\'') ||
                 (value[0] == '"' && value[value.Length - 1] == '"')))
            {
                return value.Substring(1, value.Length - 2);
            }

            return value;
        }
    }
}
