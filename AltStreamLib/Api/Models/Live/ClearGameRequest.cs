#if NET461 || NET472 || NET481
using Newtonsoft.Json;
#elif NET9_0_OR_GREATER
using System.Text.Json.Serialization;
#endif

namespace AltStreamLib.Api.Models.Live
{
#if NET461 || NET472 || NET481
    public class ClearGameRequest
    {
        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonProperty("streamKey")]
        public string StreamKey { get; set; }

        public ClearGameRequest(string username, string streamKey)
        {
            this.Username = username;
            this.StreamKey = streamKey;
        }

        public ClearGameRequest() { }
    }
#elif NET9_0_OR_GREATER
    public record ClearGameRequest(
        [property: JsonPropertyName("username")] string Username,
        [property: JsonPropertyName("streamKey")] string StreamKey
    );
#endif
}
