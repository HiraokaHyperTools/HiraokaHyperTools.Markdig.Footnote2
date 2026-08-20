using Markdig.Syntax.Inlines;

namespace HiraokaHyperTools.Markdig.Footnote2
{
    /// <summary>
    /// A inline link to a <see cref="Footnote2"/>.
    /// </summary>
    /// <seealso cref="Inline" />
    public class Footnote2Link : Inline
    {
        /// <summary>
        /// Initializes a new instance of the Footnote2Link class.
        /// </summary>
        public Footnote2Link(Footnote2 footnote)
        {
            Footnote = footnote;
        }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is back link (from a footnote to the link)
        /// </summary>
        public bool IsBackLink { get; set; }

        /// <summary>
        /// Gets or sets the global index number of this link.
        /// </summary>
        public int Index { get; set; }

        /// <summary>
        /// Gets or sets the footnote this link refers to.
        /// </summary>
        public Footnote2 Footnote { get; set; }
    }
}
