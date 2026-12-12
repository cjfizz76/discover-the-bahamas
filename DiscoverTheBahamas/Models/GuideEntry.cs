namespace DiscoverTheBahamas.Models;

// Example: new("Heading", "Description", "/images/example.jpg")
public sealed record GuideEntry(string Heading, string Text, string Image, string? Alt = null);
