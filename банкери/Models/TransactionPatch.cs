using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using банкери.Enums;

namespace банкери.Models
{
    public class TransactionPatch
    {
        [JsonPropertyName("transaction_id")]
        public string TransactionId { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        [JsonPropertyName("status")]
        public StatusType Status { get; set; }
    }
}
