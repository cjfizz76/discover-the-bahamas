namespace DiscoverTheBahamas.Models;

public sealed record CultureTopic(
    string Title, string Slug, string Image, string Headline,
    string Summary, GuideEntry[] Entries, string? LinkText = null, string? SectionTitle = null,
    string? SecondTitle = null, GuideEntry[]? SecondEntries = null, string? ImageAlt = null);
