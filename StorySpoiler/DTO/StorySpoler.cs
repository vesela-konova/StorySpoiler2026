using System.Text.Json.Serialization;

namespace StorySpoiler2026.DTO
{
    internal class StorySpoilerDTO
    {
        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [JsonPropertyName("imageUrl")]
        public string? ImageUrl { get; set; }
    }
}
