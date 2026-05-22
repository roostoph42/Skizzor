namespace Skizzor.Core.Tree
{
    /// <summary>
    /// Base type for every node in the abstract UI tree. The tree is shared by
    /// both sides of the pipeline: parsers produce it in source vocabulary and
    /// mappers rewrite it into emit-ready, target vocabulary.
    /// </summary>
    public abstract class UiNode
    {
        public SourceSpan Span { get; set; } = SourceSpan.Unknown;
    }
}
