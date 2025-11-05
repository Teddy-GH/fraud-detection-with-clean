using FraudDetection.Core.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FraudDetection.Core.Interfaces
{
    public interface IRuleEngine
    {
        Task<FraudResult> EvaluateAsync(ApplicationData application);
    }
}
