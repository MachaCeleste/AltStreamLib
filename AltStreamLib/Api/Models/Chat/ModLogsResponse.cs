#if NET461 || NET472 || NET481
using System.Collections.Generic;
using Newtonsoft.Json;
#elif NET9_0_OR_GREATER
using System.Text.Json.Serialization;
#endif

namespace AltStreamLib.Api.Models.Chat
{
#if NET461 || NET472 || NET481
    public class ModLogsResponse
    {
        [JsonProperty("logs")]
        public List<ModLog> Logs { get; set; }

        public ModLogsResponse(List<ModLog> Logs)
        {
            this.Logs = Logs;
        }

        public ModLogsResponse() { }
    }
#elif NET9_0_OR_GREATER
    public record ModLogsResponse(
        [property: JsonPropertyName("logs")] List<ModLog> Logs
    );
#endif
}
