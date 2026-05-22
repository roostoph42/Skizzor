using System;
using Skizzor.Core.Diagnostics;
using Skizzor.Core.Emitting;
using Skizzor.Core.Mapping;
using Skizzor.Core.Parsing;

namespace Skizzor.Core.Pipeline
{
    /// <summary>
    /// Orchestrates the three swappable stages — parse, map, emit — into a single
    /// XAML to Razor transformation, threading diagnostics through and stopping
    /// early when a stage fails.
    /// </summary>
    public sealed class TranspilerPipeline
    {
        private readonly IXamlParser _parser;
        private readonly IComponentMapper _mapper;
        private readonly IRazorEmitter _emitter;

        public TranspilerPipeline(IXamlParser parser, IComponentMapper mapper, IRazorEmitter? emitter = null)
        {
            _parser = parser ?? throw new ArgumentNullException(nameof(parser));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _emitter = emitter ?? new RazorEmitter();
        }

        public TranspileResult Transpile(string xaml, TranspileOptions? options = null)
        {
            options = options ?? TranspileOptions.Default;
            var diagnostics = new DiagnosticBag();

            var parse = _parser.Parse(xaml, options.Parse);
            diagnostics.AddRange(parse.Diagnostics);
            if (!parse.Succeeded || parse.Document == null)
            {
                return new TranspileResult(null, diagnostics.ToReadOnly());
            }

            var mapping = _mapper.Map(parse.Document, options.Mapping);
            diagnostics.AddRange(mapping.Diagnostics);
            if (!mapping.Succeeded || mapping.Document == null)
            {
                return new TranspileResult(null, diagnostics.ToReadOnly());
            }

            var emit = _emitter.Emit(mapping.Document, options.Emit);
            diagnostics.AddRange(emit.Diagnostics);
            if (emit.HasErrors)
            {
                return new TranspileResult(null, diagnostics.ToReadOnly());
            }

            return new TranspileResult(emit.Code, diagnostics.ToReadOnly());
        }
    }
}
