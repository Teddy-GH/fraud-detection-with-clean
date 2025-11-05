using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FraudDetection.Core.Model
{
    public class FraudResult
    {
        public bool IsFraud { get; set; }
        public decimal FraudScore { get; set; }
        public List<string> FraudReasons { get; set; } = new List<string>();
        public string FinalDecision => IsFraud ? "REJECT" : "APPROVE";

        public void AddFraudReason(string reason, decimal score)
        {
            FraudReasons.Add(reason);
            FraudScore += score;
            if (FraudScore >= 1.0m) 
                IsFraud = true;
        }
    }
}
