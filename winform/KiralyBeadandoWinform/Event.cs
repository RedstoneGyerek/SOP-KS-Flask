using System.Text.Json.Serialization;

namespace KiralyBeadandoWinform
{
    internal class Event
    {
        [JsonPropertyName("event_id")] public int EventId { get; set; }
        [JsonPropertyName("organizer_code")] public string OrganizerCode { get; set; } = "";
        [JsonPropertyName("title")] public string Title { get; set; } = "";
        [JsonPropertyName("event_date")] public string EventDate { get; set; } = "";
        [JsonPropertyName("start_time")] public string StartTime { get; set; } = "";
        [JsonPropertyName("end_time")] public string EndTime { get; set; } = "";
        [JsonPropertyName("event_type")] public string EventType { get; set; } = "";
        [JsonPropertyName("description")] public string Description { get; set; } = "";
    }

    internal class EventNew
    {
        [JsonPropertyName("organizer_code")] public string OrganizerCode { get; set; } = "";
        [JsonPropertyName("title")] public string Title { get; set; } = "";
        [JsonPropertyName("event_date")] public string EventDate { get; set; } = "";
        [JsonPropertyName("start_time")] public string StartTime { get; set; } = "";
        [JsonPropertyName("end_time")] public string EndTime { get; set; } = "";
        [JsonPropertyName("event_type")] public string EventType { get; set; } = "";
        [JsonPropertyName("description")] public string Description { get; set; } = "";
    }
}
