#if NET461 || NET472 || NET481
using Newtonsoft.Json;
#elif NET9_0_OR_GREATER
using System.Text.Json.Serialization;
#endif

namespace AltStreamLib.Api.Models.Rewards
{
#if NET461 || NET472 || NET481
    public class RedemptionsAction
    {
        [JsonProperty("channel")]
        public string Channel { get; set; }

        [JsonProperty("action")]
        public string Action { get; set; }

        public RedemptionsAction(string channel, string action)
        {
            this.Channel = channel;
            this.Action = action;
        }

        public RedemptionsAction() { }
    }
#elif NET9_0_OR_GREATER
    public record RedemptionsAction(
        [property: JsonPropertyName("channel")] string Channel,
        [property: JsonPropertyName("action")] string Action
    );
#endif
}
