#if NET461 || NET472 || NET481
using Newtonsoft.Json;
#elif NET9_0_OR_GREATER
using System.Text.Json.Serialization;
#endif


namespace AltStreamLib.Api.Models.Chat
{
#if NET461 || NET472 || NET481
    public class ChannelRequest
    {
        [JsonProperty("channel")]
        public string Channel { get; set; }

        public ChannelRequest(string channel)
        {
            this.Channel = channel;
        }

        public ChannelRequest() { }
    }
#elif NET9_0_OR_GREATER
    public record ChannelRequest(
        [property: JsonPropertyName("channel")] string Channel
    );
#endif
}
