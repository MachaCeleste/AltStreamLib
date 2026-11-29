#if NET461 || NET472 || NET481
using Newtonsoft.Json;
#elif NET9_0_OR_GREATER
using System.Text.Json.Serialization;
#endif

namespace AltStreamLib.Api.Models.Chat
{
#if NET461 || NET472 || NET481
    public class ChannelBan
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("channel")]
        public string Channel { get; set; }

        [JsonProperty("targetUsername")]
        public string TargetUsername { get; set; }

        [JsonProperty("bannedUntil")]
        public string BannedUntil { get; set; }

        [JsonProperty("modNote")]
        public string ModNote { get; set; }

        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("image")]
        public string Image { get; set; }

        [JsonProperty("bannedUser")]
        public string BannedUser { get; set; }

        public ChannelBan(int id, string channel, string targetUsername, string bannedUntil,
            string modNote, string createdAt, string name, string image, string bannedUser)
        {
            this.Id = id;
            this.Channel = channel;
            this.TargetUsername = targetUsername;
            this.BannedUntil = bannedUntil;
            this.ModNote = modNote;
            this.CreatedAt = createdAt;
            this.Name = name;
            this.Image = image;
            this.BannedUser = bannedUser;
        }

        public ChannelBan() { }
    }
#elif NET9_0_OR_GREATER
    public record ChannelBan(
        [property: JsonPropertyName("id")] int Id,
        [property: JsonPropertyName("channel")] string Channel,
        [property: JsonPropertyName("targetUsername")] string TargetUsername,
        [property: JsonPropertyName("bannedUntil")] string? BannedUntil,
        [property: JsonPropertyName("modNote")] string? ModNote,
        [property: JsonPropertyName("createdAt")] string CreatedAt,
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("image")] string Image,
        [property: JsonPropertyName("bannedUser")] string BannedUser
    );
#endif
}
