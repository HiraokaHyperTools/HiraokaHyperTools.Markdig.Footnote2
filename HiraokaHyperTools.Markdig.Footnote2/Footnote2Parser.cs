using Markdig;
using Markdig.Helpers;
using Markdig.Parsers;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;
using System;

namespace HiraokaHyperTools.Markdig.Footnote2
{
    /// <summary>
    /// The block parser for a <see cref="Footnote2"/>.
    /// </summary>
    /// <seealso cref="BlockParser" />
    public class Footnote2Parser : BlockParser
    {
        /// <summary>
        /// The key used to store at the document level the pending <see cref="Footnote2Group"/>
        /// </summary>
        private static readonly object DocumentKey = typeof(Footnote2);

        /// <summary>
        /// Initializes a new instance of the FootnoteParser class.
        /// </summary>
        public Footnote2Parser()
        {
            OpeningCharacters = new char[] { '[' };
        }

        /// <summary>
        /// Attempts to open a block at the current parser position.
        /// </summary>
        public override BlockState TryOpen(BlockProcessor processor)
        {
            return TryOpen(processor, false);
        }

        private BlockState TryOpen(BlockProcessor processor, bool isContinue)
        {
            // We expect footnote to appear only at document level and not indented more than a code indent block
            var currentContainer = processor.GetCurrentContainerOpened();
            if (processor.IsCodeIndent || (!isContinue && currentContainer.GetType() != typeof(MarkdownDocument)) || (isContinue && !(currentContainer is Footnote2Group)))
            {
                return BlockState.None;
            }

            var saved = processor.Column;
            int start = processor.Start;
            if (!LinkHelper.TryParseLabel(ref processor.Line, false, out string label, out SourceSpan labelSpan) || !label.StartsWith("^") || processor.CurrentChar != ':')
            {
                processor.GoToColumn(saved);
                return BlockState.None;
            }

            // Advance the column
            int deltaColumn = processor.Start - start;
            processor.Column += deltaColumn;

            processor.NextChar(); // Skip ':'

            var footnote = new Footnote2(this)
            {
                Label = label,
                LabelSpan = labelSpan,
                Column = processor.Column,
                Span = new SourceSpan(processor.Start, processor.Line.End),
                Footnote2AnchorFormatter = GetFootnote2AnchorFormatter(processor.Context),
            };

            // Maintain a list of all footnotes at document level
            var footnotes = processor.Document.GetData(DocumentKey) as Footnote2Group;
            if (footnotes == null)
            {
                footnotes = new Footnote2Group(this);
                processor.Document.Add(footnotes);
                processor.Document.SetData(DocumentKey, footnotes);
                processor.Document.ProcessInlinesEnd += Document_ProcessInlinesEnd;
            }
            footnotes.Add(footnote);

            var linkRef = new Footnote2LinkReferenceDefinition(footnote)
            {
                CreateLinkInline = CreateLinkToFootnote,
                Line = processor.LineIndex,
                Column = saved,
                Span = new SourceSpan(start, processor.Start - 2), // account for ]:
                LabelSpan = labelSpan,
                Label = label
            };
            processor.Document.SetLinkReferenceDefinition(footnote.Label, linkRef, true);
            processor.NewBlocks.Push(footnote);
            return BlockState.Continue;
        }

        private Func<int, string> GetFootnote2AnchorFormatter(MarkdownParserContext context)
        {
            object any = null;
            context?.Properties?.TryGetValue("Footnote2AnchorFormatter", out any);
            var func = any as Func<int, string>;
            return func ?? (order => order.ToString());
        }

        /// <summary>
        /// Attempts to continue parsing the specified block.
        /// </summary>
        public override BlockState TryContinue(BlockProcessor processor, Block block)
        {
            var footnote = (Footnote2)block;

            if (processor.CurrentBlock == null || processor.CurrentBlock.IsBreakable)
            {
                if (processor.IsBlankLine)
                {
                    footnote.IsLastLineEmpty = true;
                    return BlockState.ContinueDiscard;
                }

                if (processor.Column == 0)
                {
                    if (footnote.IsLastLineEmpty)
                    {
                        // Close the current footnote
                        processor.Close(footnote);

                        // Parse any opening footnote
                        return TryOpen(processor);
                    }

                    // Make sure that consecutive footnotes without a blanklines are parsed correctly
                    if (TryOpen(processor, true) == BlockState.Continue)
                    {
                        processor.Close(footnote);
                        return BlockState.Continue;
                    }
                }
            }
            footnote.IsLastLineEmpty = false;

            if (processor.IsCodeIndent)
            {
                processor.GoToCodeIndent();
            }

            return BlockState.Continue;
        }

        /// <summary>
        /// Add footnotes to the end of the document
        /// </summary>
        /// <param name="state">The processor.</param>
        /// <param name="inline">The inline.</param>
        private void Document_ProcessInlinesEnd(InlineProcessor state, Inline inline)
        {
            var footnotes = (Footnote2Group)state.Document.GetData(DocumentKey);
            // Remove the footnotes from the document and readd them at the end
            state.Document.Remove(footnotes);
            state.Document.Add(footnotes);
            state.Document.RemoveData(DocumentKey);

            footnotes.Sort(
                (leftObj, rightObj) =>
                {
                    var left = (Footnote2)leftObj;
                    var right = (Footnote2)rightObj;

                    return left.Order >= 0 && right.Order >= 0
                        ? left.Order.CompareTo(right.Order)
                        : 0;
                });

            int linkIndex = 0;
            for (int i = 0; i < footnotes.Count; i++)
            {
                var footnote = (Footnote2)footnotes[i];
                if (footnote.Order < 0)
                {
                    // Remove this footnote if it doesn't have any links
                    footnotes.RemoveAt(i);
                    i--;
                    continue;
                }

                // Insert all footnote backlinks
                var paragraphBlock = footnote.LastChild as ParagraphBlock;
                if (paragraphBlock is null)
                {
                    paragraphBlock = new ParagraphBlock();
                    footnote.Add(paragraphBlock);
                }

                if (paragraphBlock.Inline == null)
                {
                    paragraphBlock.Inline = new ContainerInline();
                }

                foreach (var link in footnote.Links)
                {
                    linkIndex++;
                    link.Index = linkIndex;
                    var backLink = new Footnote2Link(footnote)
                    {
                        Index = linkIndex,
                        IsBackLink = true
                    };
                    paragraphBlock.Inline.AppendChild(backLink);
                }
            }
        }

        private static Inline CreateLinkToFootnote(InlineProcessor state, LinkReferenceDefinition linkRef, Inline child)
        {
            var footnote = ((Footnote2LinkReferenceDefinition)linkRef).Footnote;
            if (footnote.Order < 0)
            {
                var footnotes = (Footnote2Group)state.Document.GetData(DocumentKey);
                footnotes.CurrentOrder++;
                footnote.Order = footnotes.CurrentOrder;
            }

            var link = new Footnote2Link(footnote);
            footnote.Links.Add(link);

            return link;
        }
    }

}
