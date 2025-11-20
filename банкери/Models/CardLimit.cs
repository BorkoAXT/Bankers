using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using банкери.Enums;

namespace банкери.Models
{
    public class CardLimit
    {

        [JsonPropertyName("standard")]
        public Limit Standard { get; set; }

        [JsonPropertyName("premium")]
        public Limit Premium { get; set; }
    }
}
