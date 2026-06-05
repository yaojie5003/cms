namespace Blog.Application.Contents.Services;

public class MarkdownRenderer
{
    public string Render(string markdown)
    {
        return Markdown.ToHtml(markdown);
    }
}