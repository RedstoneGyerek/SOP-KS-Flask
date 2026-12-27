using System.Text.Json.Serialization;

namespace KiralyBeadandoWinform
{
    internal sealed class Organizer
    {
        [JsonPropertyName("organizer_code")]
        public string OrganizerCode { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("contact_email")]
        public string ContactEmail { get; set; } = string.Empty;
    }
}
