using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using банкери.Models;

namespace банкери.Services
{
    public class TransactionBatchService
    {
        private RestClient _restClient { get; set; }

        private readonly string sessionId, competitorId;
        public TransactionBatchService(RestClient restclient, string sessionId, string competitorId)
        {
            _restClient = restclient;
            this.sessionId = sessionId;
            this.competitorId = competitorId;
            
        }
        public async Task<TransactionBatchResponse> GetBatches(CancellationToken cancellation = default)
        {
           RestRequest request = new RestRequest("transaction-batches", Method.Get);
            request.AddHeader("Session-Id", sessionId);
            request.AddHeader("Competitor-Id", competitorId);

            RestResponse response = await _restClient.ExecuteAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }
            return JsonSerializer.Deserialize<TransactionBatchResponse>(response.Content);
        }
    }
}
