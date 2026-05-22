using Skizzor.Core.Emitting;
using Skizzor.Core.Mapping;
using Skizzor.Core.Parsing;

namespace Skizzor.Core.Pipeline
{
    /// <summary>Aggregates the per-stage options for a full transpile run.</summary>
    public sealed class TranspileOptions
    {
        public ParseOptions? Parse { get; set; }

        public MappingOptions? Mapping { get; set; }

        public EmitOptions? Emit { get; set; }

        public static TranspileOptions Default { get; } = new TranspileOptions();
    }
}
