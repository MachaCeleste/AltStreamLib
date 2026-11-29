#if NET461 || NET472 || NET481
using Newtonsoft.Json;
#elif NET9_0_OR_GREATER
using System.Text.Json.Serialization;
#endif

namespace AltStreamLib.Api.Models.Chat
{
#if NET461 || NET472 || NET481
    public class TimeoutRequest
    {
        [JsonProperty("channel")]
        public string Channel { get; set; }

        [JsonProperty("durationMinutes")]
        public int DurationMinutes { get; set; }

        [JsonProperty("targetUsername")]
        public string TargetUsername { get; set; }

        public TimeoutRequest(string channel, int durationMinutes, string targetUsername)
        {
            this.Channel = channel;
            this.DurationMinutes = durationMinutes;
            this.TargetUsername = targetUsername;
        }

        public TimeoutRequest() { }
    }
#elif NET9_0_OR_GREATER
    public record TimeoutRequest(
        [property: JsonPropertyName("channel")] string Channel,
        [property: JsonPropertyName("durationMinutes")] int DurationMinutes,
        [property: JsonPropertyName("targetUsername")] string TargetUsername
    );
#endif
}
