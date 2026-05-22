using Skizzor.Core.Tree;

namespace Skizzor.Core.Emitting
{
    /// <summary>
    /// Renders an emit-ready target tree into Razor markup. Lives in Core because
    /// the rendering is target-agnostic: it walks any <see cref="UiDocument"/> whose
    /// values have been lowered to literals and expressions.
    /// </summary>
    public interface IRazorEmitter
    {
        EmitResult Emit(UiDocument document, EmitOptions? options = null);
    }
}
