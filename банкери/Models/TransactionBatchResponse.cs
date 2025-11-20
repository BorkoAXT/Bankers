using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace банкери.Models
{
    public class TransactionBatchResponse
    {
        [JsonPropertyName("transactionsBatchId")]

        public string TransactionBatchId { get; set; }

        [JsonPropertyName("transactions")]

        public List<Transcation> Transactions { get; set; }
    }
}
