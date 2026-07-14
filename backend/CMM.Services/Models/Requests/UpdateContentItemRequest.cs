using System.ComponentModel.DataAnnotations;

namespace CMM.Domain.Models.Requests
{
    public class UpdateContentItemRequest
    {
        [Required(AllowEmptyStrings = false)]
        public string ExternalId { get; set; } = string.Empty;
        [Required(AllowEmptyStrings = false)]
        public string Title { get; set; } = string.Empty;
        [Required]
        [AllowedValues("fr", "en")]
        public string Language { get; set; } = string.Empty;
        [Required]
        [AllowedValues("draft", "published", "archived")]
        public string Status { get; set; } = string.Empty;
        public List<string> Tags { get; set; } = new();
        public DateTime? PublishedAt { get; set; }
        public string Body { get; set; } = string.Empty;
    }
}
