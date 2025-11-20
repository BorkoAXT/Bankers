using RestSharp;
using System.Text.Json;
using System.Text.Json.Serialization;
using банкери.Models;
using банкери.Services;
using Uri = банкери.Models.Uri;
namespace банкери
{
    public class Program
    {
        static async Task Main(string[] args)
        {
            string config = File.ReadAllText("C:\\Users\\borko\\source\\repos\\банкери\\банкери\\config\\config.json");
            JsonSerializerOptions options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true, WriteIndented = true};
            SessionSettings settings = JsonSerializer.Deserialize<SessionSettings>(config, options);

            Uri uri = new Uri(Environment.GetEnvironmentVariable("URI"));
            RestClient restClient = new RestClient("https://competition-engine-production.up.railway.app/");

            SessionService sessionService = new SessionService(restClient);

            bool newSession = await sessionService.InitializeSession(Enums.SessionType.test, settings.CompetitorId, settings.GitSha);

            if (!newSession)
            {
                Console.WriteLine("Failed to initialize session.");
                return;
            }
            Console.WriteLine($"Session initialized with Session-id {sessionService.sessionId}");

            Console.WriteLine(JsonSerializer.Serialize(sessionService.spendingLimits, options));

            TransactionBatchService transactionBatchService = new TransactionBatchService(restClient, sessionService.sessionId, settings.CompetitorId);

            TransactionBatchResponse transactions = await transactionBatchService.GetBatches();
            if (transactions == null)
            {
                Console.WriteLine("Failed to retrieve batches!");
                return;
            }
            Console.WriteLine($"Transactions received with id {transactions.TransactionBatchId}");
            foreach (Transcation transaction in transactions.Transactions)
            {
                Console.WriteLine($"{JsonSerializer.Serialize(transaction, options)}");
            }
            TransactionProcessService transactionProcessService = new TransactionProcessService(sessionService.spendingLimits);
            List<TransactionPatch> patchedTransactions = transactionProcessService.Process(transactions);
            
            foreach (var result in patchedTransactions)
            {
                Console.WriteLine(result.TransactionId + " " + result.Status);
            }

            PatchTransactionService patchTransactionService = new PatchTransactionService(restClient);

            while (true)
            {
                // 1. Get next batch
                TransactionBatchResponse batch = await transactionBatchService.GetBatches();

                if (batch == null)
                {
                    Console.WriteLine("Failed to retrieve batch!");
                    return;
                }

                // 2. If empty batch → break loop
                if (batch.Transactions.Count == 0)
                {
                    Console.WriteLine("All batches processed!");
                    break;
                }

                Console.WriteLine($"Processing batch {batch.TransactionBatchId}");

                // 3. Process batch
                List<TransactionPatch> results = transactionProcessService.Process(batch);

                // 4. Send PATCH
                bool ok = await patchTransactionService.SendResultsAsync(
                    sessionService.sessionId,
                    settings.CompetitorId,
                    results,
                    batch.TransactionBatchId
                );

                if (!ok)
                {
                    Console.WriteLine($"Failed to patch batch {batch.TransactionBatchId}");
                    return;
                }

                Console.WriteLine($"Batch {batch.TransactionBatchId} submitted.");
            }

            // AFTER THE LOOP — NOW you can get report configuration
            ReportConfigurationService reportConfigService = new ReportConfigurationService(restClient);
            var configResult = await reportConfigService.GetConfiguration(sessionService.sessionId, settings.CompetitorId);

            

        }
    }
}
