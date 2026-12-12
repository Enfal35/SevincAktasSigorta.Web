namespace SevincAktasSigorta.Web.Models;

public class InsuranceProduct
{
    public required string Slug { get; init; }
    public required string Category { get; init; }
    public required string Title { get; init; }
    public required string Summary { get; init; }

    public IReadOnlyList<string> DiscussionTopics { get; init; }
        = Array.Empty<string>();
}