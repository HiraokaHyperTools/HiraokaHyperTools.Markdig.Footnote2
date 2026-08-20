# HiraokaHyperTools.Markdig.Footnote2

A private footnote2 extension for Markdig: [xoofx/markdig: A fast, powerful, CommonMark compliant, extensible Markdown processor for .NET](https://github.com/xoofx/markdig)

```csharp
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
```
