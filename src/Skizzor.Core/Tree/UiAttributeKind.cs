namespace Skizzor.Core.Tree
{
    /// <summary>
    /// Classifies what an <see cref="UiAttribute"/> represents in the source,
    /// so mappers can treat properties, events and directives differently.
    /// </summary>
    public enum UiAttributeKind
    {
        /// <summary>A normal settable property, e.g. <c>Content</c> or <c>Background</c>.</summary>
        Property,

        /// <summary>An event handler hook-up, e.g. <c>Click="OnClick"</c>.</summary>
        Event,

        /// <summary>A language directive, e.g. <c>x:Name</c> or <c>x:Key</c>.</summary>
        Directive
    }
}
