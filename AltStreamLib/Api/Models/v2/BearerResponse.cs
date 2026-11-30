#if NET461 || NET472 || NET481
using Newtonsoft.Json;
#elif NET9_0_OR_GREATER
using System.Text.Json.Serialization;
#endif

namespace AltStreamLib.Api.Models.v2
{
#if NET461 || NET472 || NET481
    public class BearerResponse
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("channel")]
        public string Channel { get; set; }

        [JsonProperty("botName")]
        public string BotName { get; set; }

        [JsonProperty("tokenPrefix")]
        public string TokenPrefix { get; set; }

        [JsonProperty("createdById")]
        public string CreatedById { get; set; }

        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }

        [JsonProperty("revokedAt")]
        public string RevokedAt { get; set; }

        public BearerResponse(string id, string channel, string botName,
            string tokenPrefix, string createdById, string createdAt, string revokedAt)
        {
            this.Id = id;
            this.Channel = channel;
            this.BotName = botName;
            this.TokenPrefix = tokenPrefix;
            this.CreatedById = createdById;
            this.CreatedAt = createdAt;
            this.RevokedAt = revokedAt;
        }

        public BearerResponse() { }
    }
#elif NET9_0_OR_GREATER
    public record BearerResponse(
        [property: JsonPropertyName("id")] string Id,
        [property: JsonPropertyName("channel")] string Channel,
        [property: JsonPropertyName("botName")] string BotName,
        [property: JsonPropertyName("tokenPrefix")] string TokenPrefix,
        [property: JsonPropertyName("createdById")] string CreatedById,
        [property: JsonPropertyName("createdAt")] string CreatedAt,
        [property: JsonPropertyName("revokedAt")] string? RevokedAt
    );
#endif
}
