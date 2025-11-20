using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace банкери.Services
{
    public class ReportConfigurationService
    {
        private RestClient _restClient;

        public ReportConfigurationService(RestClient restClient)
        {
            _restClient = restClient;
        }
        public async Task<string> GetConfiguration(string sessionId, string competitorId)
        {
            RestRequest request = new RestRequest("report-configuration", Method.Get);
            request.AddHeader("Session-Id", sessionId);
            request.AddHeader("Competitor-Id", competitorId);
            
            RestResponse response = await _restClient.ExecuteAsync(request);
            string body = JsonSerializer.Serialize(response.Content);
            return "string";
        }
    }
}
