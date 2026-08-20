using Markdig.Parsers;
using Markdig.Syntax;
using System;
using System.Collections.Generic;

namespace HiraokaHyperTools.Markdig.Footnote2
{
    /// <summary>
    /// A block for a footnote.
    /// </summary>
    /// <seealso cref="ContainerBlock" />
    public class Footnote2 : ContainerBlock
    {
        /// <summary>
        /// Initializes a new instance of the Footnote class.
        /// </summary>
        public Footnote2(BlockParser parser) : base(parser)
        {
            Order = -1;
        }

        /// <summary>
        /// Gets or sets the label used by this footnote.
        /// </summary>
        public string Label { get; set; }

        /// <summary>
        /// Gets or sets the order of this footnote (determined by the order of the <see cref="Footnote2Link"/> in the document)
        /// </summary>
        public int Order { get; set; }

        /// <summary>
        /// Gets the links referencing this footnote.
        /// </summary>
        public List<Footnote2Link> Links { get; } = new List<Footnote2Link>();

        /// <summary>
        /// The label span
        /// </summary>
        public SourceSpan LabelSpan;

        internal bool IsLastLineEmpty { get; set; }

        internal Func<int, string> Footnote2AnchorFormatter { get; set; }
    }
}
