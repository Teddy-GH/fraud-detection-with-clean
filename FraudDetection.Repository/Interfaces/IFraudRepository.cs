using FraudDetection.Core.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FraudDetection.Repository.Interfaces
{
    public interface IFraudRepository
    {
        Task<bool> HasActiveLoanAsync(string identifier);
        Task<List<ApplicationData>> GetRecentApplicationsAsync(string name, string gender, int hours);
        Task<bool> IsTinRegisteredWithDifferentNameAsync(string tin, string name);
        Task<bool> IsNidRegisteredWithDifferentNameAsync(string nid, string name);
        Task<bool> IsInFraudDatabaseAsync(ApplicationData application);
        Task<int> GetApplicationsCountAsync(string identifier, int hours);
        Task AddToFraudDatabaseAsync(ApplicationData application);
    }
}
