using System;
using Skizzor.Core.Diagnostics;
using Skizzor.Core.Mapping;
using Skizzor.Core.Tree;
using Skizzor.Core.Tree.Values;
using Skizzor.Radzen.Mapping;

namespace Skizzor.Radzen
{
    /// <summary>
    /// Maps the source abstract UI tree onto Radzen Blazor components and lowers
    /// source-only values (bindings, resources, markup extensions) into emit-ready
    /// literals and expressions. Two-way bindings become <c>@bind-*</c> attributes.
    /// The mapping is driven by a configurable <see cref="ComponentMap"/>.
    /// </summary>
    public sealed class RadzenMapper : IComponentMapper
    {
        private readonly ComponentMap _map;

        public RadzenMapper(ComponentMap? map = null)
        {
            _map = map ?? CreateDefaultMap();
        }

        public string TargetId => "radzen";

        public MappingResult Map(UiDocument source, MappingOptions? options = null)
        {
            options = options ?? MappingOptions.Default;
            var diagnostics = new DiagnosticBag();
            var root = MapElement(source.Root, options, diagnostics);
            return new MappingResult(new UiDocument(root), diagnostics.ToReadOnly());
        }

        private UiElement MapElement(UiElement source, MappingOptions options, DiagnosticBag diagnostics)
        {
            string targetType;
            ElementRule? rule = null;
            if (_map.TryGetRule(source.TypeName, out var found))
            {
                rule = found;
                targetType = found!.TargetType;
            }
            else if (options.PassThroughUnknownElements)
            {
                targetType = source.TypeName;
            }
            else
            {
                diagnostics.Error("SKZ3001", $"No Radzen mapping for element '{source.TypeName}'.", source.Span);
                targetType = source.TypeName;
            }

            var target = new UiElement(targetType) { Span = source.Span };

            foreach (var attribute in source.Attributes)
            {
                MapAttribute(rule, target, attribute, diagnostics);
            }

            foreach (var propertyElement in source.PropertyElements)
            {
                diagnostics.Warning("SKZ3008", $"Property element '{propertyElement.Name}' on '{source.TypeName}' has no Radzen mapping and was dropped.", propertyElement.Span);
            }

            foreach (var child in source.Children)
            {
                switch (child)
                {
                    case UiElement childElement:
                        target.Children.Add(MapElement(childElement, options, diagnostics));
                        break;
                    case UiText text:
                        target.Children.Add(new UiText(text.Text) { Span = text.Span });
                        break;
                }
            }

            return target;
        }

        private static void MapAttribute(ElementRule? rule, UiElement target, UiAttribute source, DiagnosticBag diagnostics)
        {
            if (source.IsAttached)
            {
                diagnostics.Warning("SKZ3002", $"Attached property '{source.AttachedOwner}.{source.Name}' has no Radzen mapping and was dropped.", source.Span);
                return;
            }

            if (source.Kind == UiAttributeKind.Directive)
            {
                diagnostics.Info("SKZ3003", $"Directive '{source.Name}' has no Radzen mapping and was dropped.", source.Span);
                return;
            }

            var targetName = source.Name;
            var kind = source.Kind;
            if (rule != null && rule.Attributes.TryGetValue(source.Name, out var attributeRule))
            {
                targetName = attributeRule.TargetName;
                kind = attributeRule.Kind;
            }

            switch (source.Value)
            {
                case LiteralValue literal:
                    // Event handlers written as a plain string become a method reference expression.
                    var value = kind == UiAttributeKind.Event
                        ? (UiValue)new ExpressionValue(literal.Text)
                        : new LiteralValue(literal.Text);
                    target.Attributes.Add(new UiAttribute(targetName, value) { Kind = kind, Span = source.Span });
                    break;
                case ExpressionValue expression:
                    target.Attributes.Add(new UiAttribute(targetName, new ExpressionValue(expression.Code)) { Kind = kind, Span = source.Span });
                    break;
                case BindingValue binding:
                    LowerBinding(target, targetName, kind, binding, source.Span, diagnostics);
                    break;
                case ResourceValue resource:
                    diagnostics.Warning("SKZ3004", $"Resource reference '{resource.Key}' has no Radzen mapping and was dropped.", source.Span);
                    break;
                case MarkupExtensionValue extension:
                    LowerMarkupExtension(target, targetName, kind, extension, source.Span, diagnostics);
                    break;
            }
        }

        private static void LowerBinding(UiElement target, string targetName, UiAttributeKind kind, BindingValue binding, SourceSpan span, DiagnosticBag diagnostics)
        {
            if (string.IsNullOrEmpty(binding.Path))
            {
                diagnostics.Warning("SKZ3005", $"Binding on '{target.TypeName}.{targetName}' has no path and was dropped.", span);
                return;
            }

            if (binding.Converter != null)
            {
                diagnostics.Warning("SKZ3006", $"Binding converter '{binding.Converter}' on '{target.TypeName}.{targetName}' is not supported and was ignored.", span);
            }

            var isTwoWay = binding.Mode == BindingMode.TwoWay || binding.Mode == BindingMode.OneWayToSource;
            if (isTwoWay && kind != UiAttributeKind.Event)
            {
                // Radzen two-way binding: @bind-Value="model.X" (no @() wrapper).
                target.Attributes.Add(new UiAttribute("@bind-" + targetName, new LiteralValue(binding.Path!)) { Kind = UiAttributeKind.Property, Span = span });
            }
            else
            {
                target.Attributes.Add(new UiAttribute(targetName, new ExpressionValue(binding.Path!)) { Kind = kind, Span = span });
            }
        }

        private static void LowerMarkupExtension(UiElement target, string targetName, UiAttributeKind kind, MarkupExtensionValue extension, SourceSpan span, DiagnosticBag diagnostics)
        {
            if (extension.Name == "x:Static" && extension.Arguments.Count > 0)
            {
                target.Attributes.Add(new UiAttribute(targetName, new ExpressionValue(StripPrefix(extension.Arguments[0]))) { Kind = kind, Span = span });
                return;
            }

            diagnostics.Warning("SKZ3007", $"Markup extension '{extension.Name}' on '{target.TypeName}.{targetName}' has no Radzen mapping and was dropped.", span);
        }

        private static string StripPrefix(string value)
        {
            var colon = value.IndexOf(':');
            return colon >= 0 ? value.Substring(colon + 1) : value;
        }

        /// <summary>
        /// A starter set of mappings from common WPF/Avalonia controls to Radzen
        /// Blazor components. Callers can extend or replace it before construction.
        /// </summary>
        public static ComponentMap CreateDefaultMap()
        {
            var map = new ComponentMap();

            map.Map("Button", "RadzenButton")
                .MapAttribute("Content", "Text")
                .MapAttribute("Click", "Click", UiAttributeKind.Event);

            map.Map("TextBlock", "RadzenText")
                .MapAttribute("Text", "Text");

            map.Map("TextBox", "RadzenTextBox")
                .MapAttribute("Text", "Value");

            map.Map("CheckBox", "RadzenCheckBox")
                .MapAttribute("IsChecked", "Value")
                .MapAttribute("Content", "Text");

            map.Map("StackPanel", "RadzenStack")
                .MapAttribute("Orientation", "Orientation");

            map.Map("Border", "RadzenCard");

            map.Map("Image", "RadzenImage")
                .MapAttribute("Source", "Path");

            return map;
        }
    }
}
