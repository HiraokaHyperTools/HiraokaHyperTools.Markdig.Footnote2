using Markdig.Renderers;
using Markdig.Renderers.Html;

namespace HiraokaHyperTools.Markdig.Footnote2
{
    /// <summary>
    /// A HTML renderer for a <see cref="Footnote2Link"/>.
    /// </summary>
    /// <seealso cref="HtmlObjectRenderer{Footnote2Link}" />
    public class HtmlFootnote2LinkRenderer : HtmlObjectRenderer<Footnote2Link>
    {
        /// <summary>
        /// Initializes a new instance of the HtmlFootnote2LinkRenderer class.
        /// </summary>
        public HtmlFootnote2LinkRenderer()
        {
            BackLinkString = "&#8617;";
            FootnoteLinkClass = "footnote-ref";
            FootnoteBackLinkClass = "footnote-back-ref";
        }
        /// <summary>
        /// Gets or sets the back link string.
        /// </summary>
        public string BackLinkString { get; set; }

        /// <summary>
        /// Gets or sets the footnote link class.
        /// </summary>
        public string FootnoteLinkClass { get; set; }

        /// <summary>
        /// Gets or sets the footnote back link class.
        /// </summary>
        public string FootnoteBackLinkClass { get; set; }

        /// <summary>
        /// Writes the object to the specified renderer.
        /// </summary>
        protected override void Write(HtmlRenderer renderer, Footnote2Link link)
        {
            var order = link.Footnote.Order;
            var formatter = link.Footnote.Footnote2AnchorFormatter;
            renderer.Write(link.IsBackLink
                ? $"<a href=\"#fnref:{formatter(link.Index)}\" class=\"{FootnoteBackLinkClass}\">{BackLinkString}</a>"
                : $"<a id=\"fnref:{formatter(link.Index)}\" href=\"#fn:{formatter(order)}\" class=\"{FootnoteLinkClass}\"><sup>{order}</sup></a>");
        }
    }
}
