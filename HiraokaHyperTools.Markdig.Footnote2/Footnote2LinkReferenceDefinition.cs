using Markdig.Syntax;

namespace HiraokaHyperTools.Markdig.Footnote2
{
    /// <summary>
    /// A link reference definition stored at the <see cref="MarkdownDocument"/> level.
    /// </summary>
    /// <seealso cref="LinkReferenceDefinition" />
    public class Footnote2LinkReferenceDefinition : LinkReferenceDefinition
    {
        /// <summary>
        /// Initializes a new instance of the Footnote2LinkReferenceDefinition class.
        /// </summary>
        public Footnote2LinkReferenceDefinition(Footnote2 footnote)
        {
            Footnote = footnote;
        }

        /// <summary>
        /// Gets or sets the footnote related to this link reference definition.
        /// </summary>
        public Footnote2 Footnote { get; set; }
    }

}
