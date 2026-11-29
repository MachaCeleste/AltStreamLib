#if NET461 || NET472 || NET481
using Newtonsoft.Json;
#elif NET9_0_OR_GREATER
using System.Text.Json.Serialization;
#endif

namespace AltStreamLib.Api.Models.Chat
{
#if NET461 || NET472 || NET481
    public class PinResponse
    {
        [JsonProperty("pinned")]
        public PinnedMessage Pinned { get; set; }

        public PinResponse(PinnedMessage pinned)
        {
            this.Pinned = pinned;
        }

        public PinResponse() { }
    }
#elif NET9_0_OR_GREATER
    public record PinResponse(
        [property: JsonPropertyName("pinned")] PinnedMessage Pinned
    );
#endif
}
