using System.Net;
using System.Text;
using Skizzor.Core.Diagnostics;
using Skizzor.Core.Tree;
using Skizzor.Core.Tree.Values;

namespace Skizzor.Core.Emitting
{
    /// <summary>
    /// Default <see cref="IRazorEmitter"/>: walks the target tree and writes
    /// indented Razor markup. Elements with no children are self-closed. Any value
    /// that has not been lowered to an emit-ready form is reported as a diagnostic.
    /// </summary>
    public sealed class RazorEmitter : IRazorEmitter
    {
        public EmitResult Emit(UiDocument document, EmitOptions? options = null)
        {
            options = options ?? EmitOptions.Default;
            var diagnostics = new DiagnosticBag();
            var builder = new StringBuilder();
            WriteElement(document.Root, builder, 0, options, diagnostics);
            return new EmitResult(builder.ToString(), diagnostics.ToReadOnly());
        }

        private void WriteElement(UiElement element, StringBuilder builder, int depth, EmitOptions options, DiagnosticBag diagnostics)
        {
            var indent = Repeat(options.IndentString, depth);
            builder.Append(indent).Append('<').Append(element.TypeName);

            foreach (var attribute in element.Attributes)
            {
                WriteAttribute(element, attribute, builder, diagnostics);
            }

            foreach (var propertyElement in element.PropertyElements)
            {
                diagnostics.Warning(
                    "SKZ2003",
                    $"Property element '{propertyElement}' on '{element.TypeName}' was not lowered by a mapper and has no Razor representation.",
                    propertyElement.Span);
            }

            if (element.Children.Count == 0)
            {
                builder.Append(" />").Append(options.NewLine);
                return;
            }

            builder.Append('>').Append(options.NewLine);

            foreach (var child in element.Children)
            {
                switch (child)
                {
                    case UiElement childElement:
                        WriteElement(childElement, builder, depth + 1, options, diagnostics);
                        break;
                    case UiText text:
                        builder.Append(Repeat(options.IndentString, depth + 1))
                            .Append(WebUtility.HtmlEncode(text.Text))
                            .Append(options.NewLine);
                        break;
                }
            }

            builder.Append(indent).Append("</").Append(element.TypeName).Append('>').Append(options.NewLine);
        }

        private void WriteAttribute(UiElement element, UiAttribute attribute, StringBuilder builder, DiagnosticBag diagnostics)
        {
            if (attribute.IsAttached)
            {
                diagnostics.Warning(
                    "SKZ2001",
                    $"Attached property '{attribute.AttachedOwner}.{attribute.Name}' on '{element.TypeName}' was not lowered by a mapper and has no Razor representation.",
                    attribute.Span);
                return;
            }

            switch (attribute.Value)
            {
                case LiteralValue literal:
                    builder.Append(' ').Append(attribute.Name)
                        .Append("=\"").Append(WebUtility.HtmlEncode(literal.Text)).Append('"');
                    break;
                case ExpressionValue expression:
                    builder.Append(' ').Append(attribute.Name)
                        .Append("=\"@(").Append(expression.Code).Append(")\"");
                    break;
                default:
                    diagnostics.Error(
                        "SKZ2002",
                        $"Value '{attribute.Value}' on '{element.TypeName}.{attribute.Name}' is not emit-ready; a mapper must lower it before emission.",
                        attribute.Span);
                    break;
            }
        }

        private static string Repeat(string value, int count)
        {
            if (count <= 0)
            {
                return string.Empty;
            }

            var builder = new StringBuilder(value.Length * count);
            for (var i = 0; i < count; i++)
            {
                builder.Append(value);
            }

            return builder.ToString();
        }
    }
}
