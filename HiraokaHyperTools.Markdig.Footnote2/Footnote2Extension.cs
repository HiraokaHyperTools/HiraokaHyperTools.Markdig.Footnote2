using Markdig;
using Markdig.Renderers;

namespace HiraokaHyperTools.Markdig.Footnote2
{
    /// <summary>
    /// Extension to allow footnotes2.
    /// </summary>
    /// <seealso cref="IMarkdownExtension" />
    public class Footnote2Extension : IMarkdownExtension
    {
        public static string Footnote2AnchorFormatter => "Footnote2AnchorFormatter";

        /// <summary>
        /// Configures this extension for the specified pipeline stage.
        /// </summary>
        public void Setup(MarkdownPipelineBuilder pipeline)
        {
            if (!pipeline.BlockParsers.Contains<Footnote2Parser>())
            {
                // Insert the parser before any other parsers
                pipeline.BlockParsers.Insert(0, new Footnote2Parser());
            }
        }

        /// <summary>
        /// Configures this extension for the specified pipeline stage.
        /// </summary>
        public void Setup(MarkdownPipeline pipeline, IMarkdownRenderer renderer)
        {
            if (renderer is HtmlRenderer htmlRenderer)
            {
                htmlRenderer.ObjectRenderers.AddIfNotAlready(new HtmlFootnote2GroupRenderer());
                htmlRenderer.ObjectRenderers.AddIfNotAlready(new HtmlFootnote2LinkRenderer());
            }
        }
    }
}
