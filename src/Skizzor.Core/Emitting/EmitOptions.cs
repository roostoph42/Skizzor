namespace Skizzor.Core.Emitting
{
    /// <summary>Formatting options for the Razor emitter.</summary>
    public sealed class EmitOptions
    {
        public string IndentString { get; set; } = "    ";

        public string NewLine { get; set; } = "\n";

        public static EmitOptions Default { get; } = new EmitOptions();
    }
}
