using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using банкери.Enums;
using банкери.Models;

namespace банкери.Services
{
    public class TransactionProcessService
    {
        private readonly SpendingLimit _spendingLimit;

        
        private readonly List<Transcation> _approvedAuthorizations = new();
        private readonly List<Transcation> _approvedRefunds = new();

        public TransactionProcessService(SpendingLimit spendingLimit)
        {
            _spendingLimit = spendingLimit;
        }

        public List<TransactionPatch> Process(TransactionBatchResponse batch)
        {
            if (batch == null || batch.Transactions.Count == 0)
                return new List<TransactionPatch>();

            List<TransactionPatch> results = new List<TransactionPatch>();

            foreach (var t in batch.Transactions)
            {
                StatusType result;

                if (t.TranscationType == TranscationType.authorization)
                {
                    result = ProcessAuthorization(t);
                }
                else
                {
                    result = ProcessRefund(t);
                }

                results.Add(new TransactionPatch
                {
                    TransactionId = t.TransactionId,
                    Status = result
                });
            }

            return results;
        }

        private StatusType ProcessAuthorization(Transcation t)
        {
            DateTime now = t.TranscationTime;
            if (t.TranscationSum < 0)
            {
                return StatusType.declined;
            }
           
            decimal userDaily = _approvedAuthorizations
                .Where(x => x.ClientId == t.ClientId &&
                            x.TranscationTime.Date == now.Date)
                .Sum(x => x.TranscationSum);

            if (userDaily + t.TranscationSum > _spendingLimit.DailyClientLimit)
                return StatusType.declined;

           
            decimal cardDaily = _approvedAuthorizations
                .Where(x => x.CardId == t.CardId &&
                            x.TranscationTime.Date == now.Date)
                .Sum(x => x.TranscationSum);

            int cardDailyLimit = t.CardType == CardType.standard ?
                _spendingLimit.CardLimits.Standard.DailyLimit :
                _spendingLimit.CardLimits.Premium.DailyLimit;

            if (cardDaily + t.TranscationSum > cardDailyLimit)
                return StatusType.declined;

            
            DateTime weekStart = now.Date.AddDays(-(int)now.DayOfWeek + 1);
            DateTime weekEnd = weekStart.AddDays(7);

            decimal userWeek = _approvedAuthorizations
                .Where(x => x.ClientId == t.ClientId &&
                            x.TranscationTime >= weekStart &&
                            x.TranscationTime < weekEnd)
                .Sum(x => x.TranscationSum);

            if (userWeek + t.TranscationSum > _spendingLimit.WeeklyClientLimit)
                return StatusType.declined;

           
            decimal cardWeek = _approvedAuthorizations
                .Where(x => x.CardId == t.CardId &&
                            x.TranscationTime >= weekStart &&
                            x.TranscationTime < weekEnd)
                .Sum(x => x.TranscationSum);

            int cardWeeklyLimit = t.CardType == CardType.standard ?
                _spendingLimit.CardLimits.Standard.WeeklyLimit :
                _spendingLimit.CardLimits.Premium.WeeklyLimit;

            if (cardWeek + t.TranscationSum > cardWeeklyLimit)
                return StatusType.declined;

           
            DateTime tenSecAgo = now.AddSeconds(-10);

            int recent = _approvedAuthorizations
                .Where(x => x.CardId == t.CardId &&
                            x.TranscationTime >= tenSecAgo)
                .Count();

            if (recent >= _spendingLimit.AllowedTransactionsPer10s)
                return StatusType.declined;

            // APPROVE
            _approvedAuthorizations.Add(t);
            return StatusType.approved;
        }

        private StatusType ProcessRefund(Transcation refund)
        {
           if (refund.TranscationSum >= 0)
            {
                return StatusType.declined;
            }
            var original = _approvedAuthorizations
                .FirstOrDefault(x => x.TransactionId == refund.TransactionId);

            if (original == null)
                return StatusType.declined;

            
            decimal alreadyRefunded = _approvedRefunds
                .Where(r => r.TransactionId == refund.TransactionId)
                .Sum(r => r.TranscationSum);

            if (alreadyRefunded + refund.TranscationSum > original.TranscationSum)
                return StatusType.declined;

          

            
            if ((refund.TranscationTime - original.TranscationTime).TotalDays > 7)
                return StatusType.declined;

           
            _approvedRefunds.Add(refund);
            return StatusType.approved;
        }
    }
}
