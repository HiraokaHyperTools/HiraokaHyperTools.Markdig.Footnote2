using Markdig.Parsers;
using Markdig.Syntax;

namespace HiraokaHyperTools.Markdig.Footnote2
{
    /// <summary>
    /// A block that contains all the footnotes at the end of a <see cref="MarkdownDocument"/>.
    /// </summary>
    /// <seealso cref="ContainerBlock" />
    public class Footnote2Group : ContainerBlock
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Footnote2Group"/> class.
        /// </summary>
        /// <param name="parser">The parser used to create this block.</param>
        public Footnote2Group(BlockParser parser) : base(parser)
        {
        }

        internal int CurrentOrder { get; set; }
    }
}
