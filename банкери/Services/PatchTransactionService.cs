using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using банкери.Models;
using System.Security.Cryptography;

namespace банкери.Services
{
    public class PatchTransactionService
    {
        private RestClient _restClient;
        public PatchTransactionService(RestClient restClient)
        {
           _restClient = restClient;
        }

        private HashSet<string> _invalidTransactionIds = new HashSet<string>();
        public async Task<bool> SendResultsAsync(string sessionId, string competitorId, List<TransactionPatch> transactions, string transactionBatchId)
        {
            JsonSerializerOptions jsonSerializerOptions = new JsonSerializerOptions() { WriteIndented = true, PropertyNameCaseInsensitive = true };
            string jsonBody = JsonSerializer.Serialize(transactions, jsonSerializerOptions );
            string hash = ComputeSha256Hash(jsonBody);
            RestRequest restRequest = new RestRequest($"transaction-batches/{transactionBatchId}", Method.Patch);
            restRequest.AddHeader("Session-Id", sessionId);
            restRequest.AddHeader("Competitor-Id", competitorId);
            restRequest.AddHeader("Results-Hash", hash);

            restRequest.AddJsonBody(jsonBody);


            RestResponse response = await _restClient.ExecuteAsync(restRequest);

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                return true;
            }
            return false;
        }
        private string ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();
                foreach (var b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}
