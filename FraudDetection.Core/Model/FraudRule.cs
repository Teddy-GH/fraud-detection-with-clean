using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FraudDetection.Core.Model
{
    public class FraudRule
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Weight { get; set; } // 0.0 to 1.0
        public bool IsActive { get; set; } = true;
        public string RuleType { get; set; } // "Basic", "Identity", "Behavior"
    }
}
