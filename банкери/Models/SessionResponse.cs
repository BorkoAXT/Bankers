using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace банкери.Models
{
    public class SessionResponse
    {

        [JsonPropertyName("sessionId")]
        public string SessionId { get; set; }

        [JsonPropertyName("spendingLimits")]
        public SpendingLimit SpendingLimits { get; set; }

        public SessionResponse(string sessionId, SpendingLimit spendingLimits)
        {
            this.SessionId = sessionId;
            this.SpendingLimits = spendingLimits;
        }
    }
}
