namespace Skizzor.Core.Mapping
{
    /// <summary>Optional inputs that influence how a source tree is mapped to a target.</summary>
    public sealed class MappingOptions
    {
        /// <summary>
        /// When true, an element with no known mapping is passed through with its
        /// source type name instead of producing an error. Useful for incremental
        /// adoption and debugging.
        /// </summary>
        public bool PassThroughUnknownElements { get; set; }

        public static MappingOptions Default { get; } = new MappingOptions();
    }
}
