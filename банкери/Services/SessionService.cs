using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using банкери.Enums;
using банкери.Models;
using Uri = банкери.Models.Uri;

namespace банкери.Services
{
    public class SessionService
    {
        private readonly RestClient _restClient;
        private readonly Uri _uri;

        public string sessionId { get; set; }
        public SpendingLimit spendingLimits { get; set; }
        public SessionService(RestClient restClient)
        {
            _restClient = restClient;
        }
        public async Task<bool> InitializeSession(SessionType sessionType, string competitorId, string gitSha)
        {
            SessionSettings settings = new SessionSettings(sessionType, competitorId, gitSha);

            if (settings == null)
                return false;

            var request = new RestRequest("sessions", Method.Post).AddJsonBody(settings);
            RestResponse response = await _restClient.ExecuteAsync(request);

            if (!response.IsSuccessStatusCode)
                return false;

            SessionResponse? sessionResponse =
                JsonSerializer.Deserialize<SessionResponse>(response.Content);

            if (sessionResponse == null)
                return false;

            sessionId = sessionResponse.SessionId;
            spendingLimits = sessionResponse.SpendingLimits;


            return true;
        }

    }
}
