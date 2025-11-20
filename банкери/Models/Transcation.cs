using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using банкери.Enums;

namespace банкери.Models
{
    public class Transcation
    {
        [JsonPropertyName("transaction_id")]
        public string TransactionId { get; set; }

        [JsonPropertyName("card_id")]
        public string CardId { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        [JsonPropertyName("card_type")]
        public CardType CardType { get; set; }

        [JsonPropertyName("client_id")]
        public string ClientId { get; set; }

        [JsonPropertyName("amount")]
        public decimal TranscationSum { get; set; }

        [JsonPropertyName("timestamp")]
        public DateTime TranscationTime { get; set; } = DateTime.Now;

        [JsonConverter(typeof(JsonStringEnumConverter))]
        [JsonPropertyName("type")]
        public TranscationType TranscationType { get; set; }

    }
}
