using Markdig.Renderers;
using Markdig.Renderers.Html;

namespace HiraokaHyperTools.Markdig.Footnote2
{
    /// <summary>
    /// A HTML renderer for a <see cref="Footnote2Group"/>.
    /// </summary>
    /// <seealso cref="HtmlObjectRenderer{Footnote2Group}" />
    public class HtmlFootnote2GroupRenderer : HtmlObjectRenderer<Footnote2Group>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="HtmlFootnote2GroupRenderer"/> class.
        /// </summary>
        public HtmlFootnote2GroupRenderer()
        {
            GroupClass = "footnotes";
        }

        /// <summary>
        /// Gets or sets the CSS group class used when rendering the &lt;div&gt; of this instance.
        /// </summary>
        public string GroupClass { get; set; }

        /// <summary>
        /// Writes the object to the specified renderer.
        /// </summary>
        protected override void Write(HtmlRenderer renderer, Footnote2Group footnotes)
        {
            renderer.EnsureLine();
            renderer.WriteLine($"<div class=\"{GroupClass}\">");
            renderer.WriteLine("<hr />");
            renderer.WriteLine("<ol>");

            for (int i = 0; i < footnotes.Count; i++)
            {
                var footnote = (Footnote2)footnotes[i];
                renderer.WriteLine($"<li id=\"fn:{footnote.Footnote2AnchorFormatter(footnote.Order)}\">");
                renderer.WriteChildren(footnote);
                renderer.WriteLine("</li>");
            }
            renderer.WriteLine("</ol>");
            renderer.WriteLine("</div>");
        }
    }
}
