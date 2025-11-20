using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using банкери.Enums;

namespace банкери.Models
{
    public class SessionSettings
    {
        [JsonPropertyName("competitorId")]
        public string CompetitorId {  get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        [JsonPropertyName("sessionType")]
        public SessionType SessionType { get; set; }

        [JsonPropertyName("gitSha")]
        public string GitSha { get; set; }

        public SessionSettings(SessionType sessionType, string competitorId, string gitsha)
        {
            this.SessionType = SessionType.test;
            this.CompetitorId = competitorId;
            this.GitSha = gitsha;
        }
    }
}
