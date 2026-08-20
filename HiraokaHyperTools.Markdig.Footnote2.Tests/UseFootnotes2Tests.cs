using Markdig;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;

namespace HiraokaHyperTools.Markdig.Footnote2.Tests
{
    public class UseFootnotes2Tests
    {
        private readonly bool _generateTestData = false;

        private string ResolveFiles(string file)
            => Path.Combine(
                TestContext.CurrentContext.WorkDirectory,
                "..",
                "..",
                "..",
                "Files",
                file
            );

        public enum FormatterType
        {
            Default,
            Use2,
            Use2Null,
            Use2Invalid,
            Use2Valid,
        }

        public static IEnumerable<object[]> GenerateTestRegressions()
        {
            foreach (var caseName in "Case0,Case1,Case2".Split(','))
            {
                foreach (var type in new FormatterType[] {
                    FormatterType.Default,
                    FormatterType.Use2,
                    FormatterType.Use2Null,
                    FormatterType.Use2Invalid,
                    FormatterType.Use2Valid,
                })
                {
                    yield return new object[] { caseName, type };
                }
            }
        }

        [Test]
        [TestCaseSource(nameof(GenerateTestRegressions))]
        public void TestRegressions(string prefix, FormatterType type)
        {
            MarkdownPipeline pipeline;
            MarkdownParserContext context;

            if (false) { }
            else if (type == FormatterType.Use2Valid)
            {
                context = new MarkdownParserContext();
                context.Properties[Footnote2Extension.Footnote2AnchorFormatter] =
                    (Func<int, string>)(order => $"_xyz_{order}_zyx_");

                pipeline = new MarkdownPipelineBuilder()
                    .UseFootnotes2()
                    .Build();
            }
            else if (type == FormatterType.Use2Invalid)
            {
                context = new MarkdownParserContext();
                context.Properties[Footnote2Extension.Footnote2AnchorFormatter] = "xxx";

                pipeline = new MarkdownPipelineBuilder()
                    .UseFootnotes2()
                    .Build();
            }
            else if (type == FormatterType.Use2Null)
            {
                context = new MarkdownParserContext();
                context.Properties[Footnote2Extension.Footnote2AnchorFormatter] = null;

                pipeline = new MarkdownPipelineBuilder()
                    .UseFootnotes2()
                    .Build();
            }
            else if (type == FormatterType.Use2)
            {
                context = null;
                pipeline = new MarkdownPipelineBuilder()
                    .UseFootnotes2()
                    .Build();
            }
            else
            {
                context = null;
                pipeline = new MarkdownPipelineBuilder()
                    .Build();
            }

            var html = Markdown.ToHtml(
                File.ReadAllText(ResolveFiles($"{prefix}.txt")),
                pipeline,
                context
            );

            var caseId = $"{prefix}-{type}";

            if (_generateTestData)
            {
                File.WriteAllText(
                    ResolveFiles($"{caseId}.html"),
                    html
                );
            }
            else
            {
                Assert.That(
                    html,
                    Is.EqualTo(
                        File.ReadAllText(
                            ResolveFiles($"{caseId}.html")
                        )
                    )
                );
            }
        }

        [Test]
        public void DemoCode()
        {
            var context = new MarkdownParserContext();
            context.Properties[Footnote2Extension.Footnote2AnchorFormatter] =
                (Func<int, string>)(order => $"id12345:{order}");

            var pipeline = new MarkdownPipelineBuilder()
                .UseFootnotes2()
                .Build();

            var html = Markdown.ToHtml(
                "Test [^1]\n\n[^1]: Footnote",
                pipeline,
                context
            );

            Console.WriteLine(html);

            // ```html
            // <p>Test <a id="fnref:id12345:1" href="#fn:id12345:1" class="footnote-ref"><sup>1</sup></a></p>
            // <div class="footnotes">
            // <hr />
            // <ol>
            // <li id="fn:id12345:1">
            // <p>Footnote<a href="#fnref:id12345:1" class="footnote-back-ref">&#8617;</a></p>
            // </li>
            // </ol>
            // </div>
            // ```
        }
    }
}
