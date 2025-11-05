using FraudDetection.Core.Interfaces;
using FraudDetection.Core.Model;
using FraudDetection.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FraudDetection.Services.Implementations
{
    public class RuleEngine : IRuleEngine
    {
        private readonly IFraudRepository _repository;
        public RuleEngine(IFraudRepository repository)
        {
            _repository = repository;
        }
        public async Task<FraudResult> EvaluateAsync(ApplicationData application)
        {
            var result = new FraudResult();

            // Rule 1: Fraud if applicant has active loan
            await CheckActiveLoanRule(application, result);

            // Rule 2: Fraud if varying phone number with similar name and gender
            await CheckSimilarNameDifferentPhoneRule(application, result);

            // Rule 3: Fraud if second application within 24 hours of first loan
            await CheckRapidReapplicationRule(application, result);

            // Rule 4: Fraud if matches known fraudulent users
            await CheckFraudDatabaseRule(application, result);

            // Rule 5: Fraud if reapplies more than twice in a day altering financial data
            await CheckMultipleApplicationsRule(application, result);

            // Rule 6: Fraud if TIN registered with different name
            await CheckTinNameMismatchRule(application, result);

            // Rule 7: Fraud if NID registered with different name
            await CheckNidNameMismatchRule(application, result);

            return result;
        }

        private async Task CheckActiveLoanRule(ApplicationData application, FraudResult result)
        {
            var hasActiveLoan = await _repository.HasActiveLoanAsync(application.PhoneNumber)
                             || await _repository.HasActiveLoanAsync(application.NidNumber)
                             || await _repository.HasActiveLoanAsync(application.TinNumber);

            if (hasActiveLoan)
                result.AddFraudReason("Applicant has active loan", 0.8m);
        }

        private async Task CheckSimilarNameDifferentPhoneRule(ApplicationData application, FraudResult result)
        {
            var recentApplications = await _repository.GetRecentApplicationsAsync(application.FullName, application.Gender, 24);

            var similarApplications = recentApplications
                .Where(a => CalculateNameSimilarity(a.FullName, application.FullName) > 0.8
                         && a.PhoneNumber != application.PhoneNumber)
                .ToList();

            if (similarApplications.Any())
                result.AddFraudReason("Similar name with different phone number detected", 0.7m);
        }

        private async Task CheckRapidReapplicationRule(ApplicationData application, FraudResult result)
        {
            var recentAppsCount = await _repository.GetApplicationsCountAsync(application.PhoneNumber, 24);
            if (recentAppsCount >= 2)
                result.AddFraudReason("Multiple applications within 24 hours", 0.6m);
        }

        private async Task CheckFraudDatabaseRule(ApplicationData application, FraudResult result)
        {
            var isInFraudDb = await _repository.IsInFraudDatabaseAsync(application);
            if (isInFraudDb)
                result.AddFraudReason("Matches known fraudulent user", 1.0m);
        }

        private async Task CheckMultipleApplicationsRule(ApplicationData application, FraudResult result)
        {
            var appsCount = await _repository.GetApplicationsCountAsync(application.PhoneNumber, 24);
            if (appsCount > 2)
                result.AddFraudReason("More than two applications in one day", 0.9m);
        }

        private async Task CheckTinNameMismatchRule(ApplicationData application, FraudResult result)
        {
            if (!string.IsNullOrEmpty(application.TinNumber))
            {
                var tinMismatch = await _repository.IsTinRegisteredWithDifferentNameAsync(
                    application.TinNumber, application.FullName);

                if (tinMismatch)
                    result.AddFraudReason("TIN number registered with different name", 0.8m);
            }
        }

        private async Task CheckNidNameMismatchRule(ApplicationData application, FraudResult result)
        {
            if (!string.IsNullOrEmpty(application.NidNumber))
            {
                var nidMismatch = await _repository.IsNidRegisteredWithDifferentNameAsync(
                    application.NidNumber, application.FullName);

                if (nidMismatch)
                    result.AddFraudReason("NID registered with different name", 0.8m);
            }
        }

        private double CalculateNameSimilarity(string name1, string name2)
        {
            // Simple similarity calculation - you can implement more sophisticated algorithm
            var words1 = name1.ToLower().Split(' ');
            var words2 = name2.ToLower().Split(' ');

            var commonWords = words1.Intersect(words2).Count();
            var totalWords = Math.Max(words1.Length, words2.Length);

            return (double)commonWords / totalWords;
        }
    }
}
