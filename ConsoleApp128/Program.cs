using HiraokaHyperTools.Markdig.Footnote2;
using Markdig;
using System;

namespace ConsoleApp128
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var html = new MarkdownUtil2().ToHtml(@"
テスト A [^2]

テスト B [^1] [^1]


[^1]: フットノート 1
[^2]: フットノート 2
",
                order => $"k1-{order}"
);

            Console.WriteLine(html);
        }

        public class MarkdownUtil2
        {
            MarkdownPipeline pipeline = new MarkdownPipelineBuilder()
                .UsePipeTables()
                .UseGridTables()
                .UseEmphasisExtras()
                .UseGenericAttributes()
                .UseDefinitionLists()
                .UseFootnotes2()
                .UseAutoLinks()
                .UseTaskLists()
                .UseMediaLinks()
                .UseAbbreviations()
                .UseCitations()
                .UseCustomContainers()
                .UseFigures()
                .UseFooters()
                .UseMathematics()
                .UseSoftlineBreakAsHardlineBreak()
                .UseEmojiAndSmiley()
                .UseSmartyPants()
                .UseDiagrams()
                .UseYamlFrontMatter()
                //.UseAdvancedExtensions()
                .UseBootstrap()
                .Build();

            public string ToHtml(string markdown, Func<int, string> footnote2AnchorFormatter)
            {
                var context = new MarkdownParserContext();
                context.Properties[Footnote2Extension.Footnote2AnchorFormatter] = footnote2AnchorFormatter;
                return Markdig.Markdown.ToHtml(
                    markdown ?? "",
                    pipeline,
                    context
                );
            }
        }
    }
}
