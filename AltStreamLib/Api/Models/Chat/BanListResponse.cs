#if NET461 || NET472 || NET481
using System.Collections.Generic;
using Newtonsoft.Json;
#elif NET9_0_OR_GREATER
using System.Text.Json.Serialization;
#endif

namespace AltStreamLib.Api.Models.Chat
{
#if NET461 || NET472 || NET481
    public class BanListResponse
    {
        [JsonProperty("bans")]
        public List<ChannelBan> Bans { get; set; }

        public BanListResponse(List<ChannelBan> bans)
        {
            this.Bans = bans;
        }

        public BanListResponse() { }
    }
#elif NET9_0_OR_GREATER
    public record BanListResponse(
        [property: JsonPropertyName("bans")] List<ChannelBan> Bans
    );
#endif
}
