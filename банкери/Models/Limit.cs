using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace банкери.Models
{
    public class Limit
    {
        [JsonPropertyName("dailyLimit")]
        public int DailyLimit { get; set; }

        [JsonPropertyName("weeklyLimit")]
        public int WeeklyLimit { get; set; }
    }
}
