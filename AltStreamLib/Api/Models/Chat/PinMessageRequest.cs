#if NET461 || NET472 || NET481
using Newtonsoft.Json;
#elif NET9_0_OR_GREATER
using System.Text.Json.Serialization;
#endif

namespace AltStreamLib.Api.Models.Chat
{
#if NET461 || NET472 || NET481
    public class PinMessageRequest
    {
        [JsonProperty("channel")]
        public string Channel { get; set; }

        [JsonProperty("messageId")]
        public string MessageId { get; set; }

        public PinMessageRequest(string channel, string messageId)
        {
            this.Channel = channel;
            this.MessageId = messageId;
        }

        public PinMessageRequest() { }
    }
#elif NET9_0_OR_GREATER
    public record PinMessageRequest(
        [property: JsonPropertyName("channel")] string Channel,
        [property: JsonPropertyName("messageId")] string MessageId
    );
#endif
}
