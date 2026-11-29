#if NET461 || NET472 || NET481
using Newtonsoft.Json;
#elif NET9_0_OR_GREATER
using System.Text.Json.Serialization;
#endif

namespace AltStreamLib.Api.Models.Chat
{
#if NET461 || NET472 || NET481
    public class PinnedMessage
    {
        [JsonProperty("channel")]
        public string Channel { get; set; }

        [JsonProperty("messageId")]
        public string MessageId { get; set; }

        [JsonProperty("author")]
        public string Author { get; set; }

        [JsonProperty("authorUsername")]
        public string AuthorUsername { get; set; }

        [JsonProperty("authorImage")]
        public string AuthorImage { get; set; }

        [JsonProperty("text")]
        public string Text { get; set; }

        [JsonProperty("stickerUrl")]
        public string StickerUrl { get; set; }

        [JsonProperty("userColor")]
        public string UserColor { get; set; }

        [JsonProperty("pinnedBy")]
        public string PinnedBy { get; set; }

        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }

        public PinnedMessage(string channel, string messageId, string author, string authorUsername,
            string authorImage, string text, string stickerUrl, string userColor, string pinnedBy, string createdAt)
        {
            this.Channel = channel;
            this.MessageId = messageId;
            this.Author = author;
            this.AuthorUsername = authorUsername;
            this.AuthorImage = authorImage;
            this.Text = text;
            this.StickerUrl = stickerUrl;
            this.UserColor = userColor;
            this.PinnedBy = pinnedBy;
            this.CreatedAt = createdAt;
        }

        public PinnedMessage() { }
    }
#elif NET9_0_OR_GREATER
    public record PinnedMessage(
        [property: JsonPropertyName("channel")] string Channel,
        [property: JsonPropertyName("messageId")] string MessageId,
        [property: JsonPropertyName("author")] string Author,
        [property: JsonPropertyName("authorUsername")] string AuthorUsername,
        [property: JsonPropertyName("authorImage")] string? AuthorImage,
        [property: JsonPropertyName("text")] string? Text,
        [property: JsonPropertyName("stickerUrl")] string? StickerUrl,
        [property: JsonPropertyName("userColor")] string? UserColor,
        [property: JsonPropertyName("pinnedBy")] string PinnedBy,
        [property: JsonPropertyName("createdAt")] string CreatedAt
    );
#endif
}
