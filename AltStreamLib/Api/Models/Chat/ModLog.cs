#if NET461 || NET472 || NET481
using Newtonsoft.Json;
#elif NET9_0_OR_GREATER
using System.Text.Json.Serialization;
#endif

namespace AltStreamLib.Api.Models.Chat
{
#if NET461 || NET472 || NET481
    public class ModLog
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("channel")]
        public string Channel { get; set; }

        [JsonProperty("action")]
        public string Action { get; set; }

        [JsonProperty("actorUsername")]
        public string ActorUsername { get; set; }

        [JsonProperty("targetUsername")]
        public string TargetUsername { get; set; }

        [JsonProperty("reason")]
        public string Reason { get; set; }

        [JsonProperty("details")]
        public string Details { get; set; }

        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }

        public ModLog(int id, string channel, string action, string actorUsername,
            string targetUsername, string reason, string details, string createdAt)
        {
            this.Id = id;
            this.Channel = channel;
            this.Action = action;
            this.ActorUsername = actorUsername;
            this.TargetUsername = targetUsername;
            this.Reason = reason;
            this.Details = details;
            this.CreatedAt = createdAt;
        }

        public ModLog() { }
    }
#elif NET9_0_OR_GREATER
    public record ModLog(
        [property: JsonPropertyName("id")] int Id,
        [property: JsonPropertyName("channel")] string Channel,
        [property: JsonPropertyName("action")] string Action,
        [property: JsonPropertyName("actorUsername")] string ActorUsername,
        [property: JsonPropertyName("targetUsername")] string TargetUsername,
        [property: JsonPropertyName("reason")] string? Reason,
        [property: JsonPropertyName("details")] string Details,
        [property: JsonPropertyName("createdAt")] string CreatedAt
    );
#endif
}
