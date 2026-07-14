namespace CMM.Data.Entities;

public class ContentItem
{
    public Guid Id { get; set; }
    public string ExternalId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public string Status { get; set; } = "draft";
    public List<string> Tags { get; set; } = new();
    public DateTime? PublishedAt { get; set; }
    public string Body { get; set; } = string.Empty;
}
