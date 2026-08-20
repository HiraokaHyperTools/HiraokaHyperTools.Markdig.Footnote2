using Markdig;
using Markdig.Extensions.Footnotes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HiraokaHyperTools.Markdig.Footnote2
{
    public static class UseFootnotes2Extension
    {
        public static MarkdownPipelineBuilder UseFootnotes2(this MarkdownPipelineBuilder pipeline)
        {
            pipeline.Extensions.AddIfNotAlready<Footnote2Extension>();
            return pipeline;
        }
    }
}
