namespace Skizzor.Core.Tree.Values
{
    /// <summary>
    /// Base type for an attribute value. Parsers emit source-flavoured values
    /// (<see cref="BindingValue"/>, <see cref="ResourceValue"/>); mappers are
    /// responsible for lowering those into emit-ready values (<see cref="LiteralValue"/>,
    /// <see cref="ExpressionValue"/>) that the Razor emitter understands.
    /// </summary>
    public abstract class UiValue
    {
        /// <summary>
        /// True when the value can be rendered directly by the emitter. Source-only
        /// kinds return false and must be lowered by a mapper first.
        /// </summary>
        public abstract bool IsEmitReady { get; }
    }
}
