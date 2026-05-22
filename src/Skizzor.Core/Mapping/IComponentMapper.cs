using Skizzor.Core.Tree;

namespace Skizzor.Core.Mapping
{
    /// <summary>
    /// A swappable back-end that rewrites the source abstract UI tree into a target
    /// component tree (e.g. MudBlazor, Radzen): translating type names, remapping
    /// attributes and lowering source values into emit-ready ones. Implementations
    /// live in their own packages, e.g. Skizzor.MudBlazor or Skizzor.Radzen.
    /// </summary>
    public interface IComponentMapper
    {
        /// <summary>Stable target identifier, e.g. "mudblazor" or "radzen".</summary>
        string TargetId { get; }

        MappingResult Map(UiDocument source, MappingOptions? options = null);
    }
}
