using System;
using System.Xml;
using System.Xml.Linq;
using Skizzor.Core.Diagnostics;
using Skizzor.Core.Parsing;
using Skizzor.Core.Tree;
using Skizzor.Core.Tree.Values;

namespace Skizzor.Avalonia
{
    /// <summary>
    /// Parses Avalonia XAML (AXAML) into the Skizzor abstract UI tree. Handles
    /// elements, attribute properties, attached properties, x: directives, markup
    /// extensions, property-element syntax and inline text. Event vs. property
    /// classification is left to the mapper, which has the control metadata.
    /// </summary>
    public sealed class AvaloniaXamlParser : IXamlParser
    {
        public string DialectId => "avalonia";

        public ParseResult Parse(string xaml, ParseOptions? options = null)
        {
            var diagnostics = new DiagnosticBag();

            if (string.IsNullOrWhiteSpace(xaml))
            {
                diagnostics.Error("SKZ1001", "The XAML source is empty.");
                return new ParseResult(null, diagnostics.ToReadOnly());
            }

            XDocument document;
            try
            {
                document = XDocument.Parse(xaml, LoadOptions.SetLineInfo);
            }
            catch (XmlException ex)
            {
                diagnostics.Error("SKZ1002", $"Malformed XAML: {ex.Message}", new SourceSpan(ex.LineNumber, ex.LinePosition));
                return new ParseResult(null, diagnostics.ToReadOnly());
            }

            var root = document.Root;
            if (root == null)
            {
                diagnostics.Error("SKZ1003", "The XAML document has no root element.");
                return new ParseResult(null, diagnostics.ToReadOnly());
            }

            var rootElement = BuildElement(root, diagnostics);
            var uiDocument = new UiDocument(rootElement);
            CollectNamespaces(root, uiDocument);

            return new ParseResult(uiDocument, diagnostics.ToReadOnly());
        }

        private static void CollectNamespaces(XElement root, UiDocument document)
        {
            foreach (var attribute in root.Attributes())
            {
                if (!attribute.IsNamespaceDeclaration)
                {
                    continue;
                }

                var prefix = attribute.Name.Namespace == XNamespace.Xmlns ? attribute.Name.LocalName : string.Empty;
                document.Namespaces[prefix] = attribute.Value;
            }
        }

        private UiElement BuildElement(XElement xml, DiagnosticBag diagnostics)
        {
            var element = new UiElement(xml.Name.LocalName)
            {
                NamespaceUri = xml.Name.NamespaceName,
                NamespacePrefix = xml.GetPrefixOfNamespace(xml.Name.Namespace),
                Span = GetSpan(xml)
            };

            foreach (var attribute in xml.Attributes())
            {
                if (attribute.IsNamespaceDeclaration)
                {
                    continue;
                }

                element.Attributes.Add(BuildAttribute(attribute));
            }

            foreach (var node in xml.Nodes())
            {
                AppendChild(element, node, diagnostics);
            }

            return element;
        }

        private UiAttribute BuildAttribute(XAttribute attribute)
        {
            var isDirective = attribute.Name.Namespace.NamespaceName == AvaloniaNamespaces.Xaml;
            var localName = attribute.Name.LocalName;

            string name = localName;
            string? attachedOwner = null;
            if (!isDirective)
            {
                var dot = localName.IndexOf('.');
                if (dot > 0)
                {
                    attachedOwner = localName.Substring(0, dot);
                    name = localName.Substring(dot + 1);
                }
            }

            var result = new UiAttribute(name, ParseValue(attribute.Value))
            {
                AttachedOwner = attachedOwner,
                Kind = isDirective ? UiAttributeKind.Directive : UiAttributeKind.Property,
                Span = GetSpan(attribute)
            };
            return result;
        }

        private static UiValue ParseValue(string raw)
        {
            if (MarkupExtensionParser.IsMarkupExtension(raw))
            {
                return MarkupExtensionParser.Parse(raw);
            }

            // The {} prefix escapes a literal that would otherwise look like a markup extension.
            if (raw.Length >= 2 && raw[0] == '{' && raw[1] == '}')
            {
                return new LiteralValue(raw.Substring(2));
            }

            return new LiteralValue(raw);
        }

        private void AppendChild(UiElement parent, XNode node, DiagnosticBag diagnostics)
        {
            switch (node)
            {
                case XElement childElement when childElement.Name.LocalName.IndexOf('.') > 0:
                    parent.PropertyElements.Add(BuildPropertyElement(parent, childElement, diagnostics));
                    break;
                case XElement childElement:
                    parent.Children.Add(BuildElement(childElement, diagnostics));
                    break;
                case XText text when !string.IsNullOrWhiteSpace(text.Value):
                    parent.Children.Add(new UiText(text.Value.Trim()) { Span = GetSpan(text) });
                    break;
            }
        }

        private UiPropertyElement BuildPropertyElement(UiElement parent, XElement xml, DiagnosticBag diagnostics)
        {
            var localName = xml.Name.LocalName;
            var dot = localName.IndexOf('.');
            var owner = localName.Substring(0, dot);
            var member = localName.Substring(dot + 1);

            var propertyElement = new UiPropertyElement(member)
            {
                AttachedOwner = string.Equals(owner, parent.TypeName, StringComparison.Ordinal) ? null : owner,
                Span = GetSpan(xml)
            };

            foreach (var node in xml.Nodes())
            {
                switch (node)
                {
                    case XElement childElement:
                        propertyElement.Children.Add(BuildElement(childElement, diagnostics));
                        break;
                    case XText text when !string.IsNullOrWhiteSpace(text.Value):
                        propertyElement.Children.Add(new UiText(text.Value.Trim()) { Span = GetSpan(text) });
                        break;
                }
            }

            return propertyElement;
        }

        private static SourceSpan GetSpan(IXmlLineInfo lineInfo) =>
            lineInfo.HasLineInfo() ? new SourceSpan(lineInfo.LineNumber, lineInfo.LinePosition) : SourceSpan.Unknown;
    }
}
