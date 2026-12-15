#if NET461 || NET472 || NET481
using System.Collections.Generic;
using Newtonsoft.Json;
#elif NET9_0_OR_GREATER
using System.Text.Json.Serialization;
#endif

namespace AltStreamLib.Api.Models.Live
{
#if NET461 || NET472 || NET481
    public class UpdateTagsRequest
    {
        [JsonProperty("key")]
        public string Key { get; set; }

        [JsonProperty("tags")]
        public List<string> Tags { get; set; }

        [JsonProperty("username")]
        public string Username { get; set; }

        public UpdateTagsRequest(string key, List<string> tags, string username)
        {
            this.Key = key;
            this.Tags = tags;
            this.Username = username;
        }

        public UpdateTagsRequest() { }
    }
#elif NET9_0_OR_GREATER
    public record UpdateTagsRequest(
        [property: JsonPropertyName("key")] string Key,
        [property: JsonPropertyName("tags")] List<string> Tags,
        [property: JsonPropertyName("username")] string Username
    );
#endif
}
