#if NET461 || NET472 || NET481
using Newtonsoft.Json;
#elif NET9_0_OR_GREATER
using System.Text.Json.Serialization;
#endif

namespace AltStreamLib.Api.Models.Chat
{
#if NET461 || NET472 || NET481
    public class BanRequest
    {
        [JsonProperty("channel")]
        public string Channel { get; set; }

        [JsonProperty("targetUsername")]
        public string TargetUsername { get; set; }

        [JsonProperty("modNote")]
        public string ModNote { get; set; }

        public BanRequest(string channel, string targetUsername, string modNote)
        {
            this.Channel = channel;
            this.TargetUsername = targetUsername;
            this.ModNote = modNote;
        }

        public BanRequest() { }
    }
#elif NET9_0_OR_GREATER
    public record BanRequest(
        [property: JsonPropertyName("channel")] string Channel,
        [property: JsonPropertyName("targetUsername")] string TargetUsername,
        [property: JsonPropertyName("modNote")] string? ModNote
    );
#endif
}
