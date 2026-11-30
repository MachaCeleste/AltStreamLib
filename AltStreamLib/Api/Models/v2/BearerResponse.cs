#if NET461 || NET472 || NET481
using Newtonsoft.Json;
using System.Collections.Generic;
#elif NET9_0_OR_GREATER
using System.Text.Json.Serialization;
#endif

namespace AltStreamLib.Api.Models.v2
{
#if NET461 || NET472 || NET481
    public class BearerResponse
    {
        [JsonProperty("tokens")]
        public List<Bearer> Tokens { get; set; }

        public BearerResponse(List<Bearer> Tokens)
        {
            this.Tokens = Tokens;
        }

        public BearerResponse() { }
    }
#elif NET9_0_OR_GREATER
    public record BearerResponse(
        [property: JsonPropertyName("tokens")] List<Bearer> Tokens
    );
#endif
}
