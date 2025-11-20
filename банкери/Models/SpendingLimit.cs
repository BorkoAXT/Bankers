using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace банкери.Models
{
    public class SpendingLimit
    {
        [JsonPropertyName("dailyClientLimit")]
        public int DailyClientLimit { get; set; }

        [JsonPropertyName("weeklyClientLimit")]
        public int WeeklyClientLimit { get; set; }

        [JsonPropertyName("allowedTransactionsPer10s")]
        public int AllowedTransactionsPer10s { get; set; }

        [JsonPropertyName("interchangeFeePercentage")]
        public decimal InterchangeFeePercentage { get; set; }

        [JsonPropertyName("cardLimits")]
        public CardLimit CardLimits { get; set; }
    }
}
