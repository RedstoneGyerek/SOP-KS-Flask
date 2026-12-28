using System.Text.Json.Serialization;

namespace KiralyBeadandoWinform
{
    internal class Organizer
    {
        [JsonPropertyName("organizer_code")] public string OrganizerCode { get; set; } = "";
        [JsonPropertyName("name")] public string Name { get; set; } = "";
        [JsonPropertyName("contact_email")] public string ContactEmail { get; set; } = "";
    }
}
