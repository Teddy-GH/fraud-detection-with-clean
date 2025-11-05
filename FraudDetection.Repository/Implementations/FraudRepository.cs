using FraudDetection.Core.Model;
using FraudDetection.Repository.Data;
using FraudDetection.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FraudDetection.Repository.Implementations
{
    public class FraudRepository : IFraudRepository
    {
        private readonly FraudDbContext _context;
        public FraudRepository(FraudDbContext context)
        {
            _context = context;
        }
        public async Task AddToFraudDatabaseAsync(ApplicationData application)
        {
            await _context.AddAsync(application);
            await _context.SaveChangesAsync();
        }

        public async Task<int> GetApplicationsCountAsync(string identifier, int hours)
        {
            return await _context.Applications
                .CountAsync(a => (a.PhoneNumber == identifier || a.NidNumber == identifier)
                              && a.ApplicationDate >= DateTime.UtcNow.AddHours(-hours));
        }

        public async  Task<List<ApplicationData>> GetRecentApplicationsAsync(string name, string gender, int hours)
        {
            return await _context.Applications
                .Where(a => a.Gender == gender
                         && a.ApplicationDate >= DateTime.UtcNow.AddHours(-hours))
                .ToListAsync();
        }

        public async Task<bool> HasActiveLoanAsync(string identifier)
        {
            // Simulate database check - in real scenario, this would query actual loan database
            var activeLoans = await _context.Applications
                                .Where(a => (a.PhoneNumber == identifier || a.TinNumber == identifier || a.NidNumber == identifier)
                                    && a.ApplicationDate > DateTime.UtcNow.AddDays(-30))
                                .ToListAsync();
            return activeLoans.Any();
        }

        public async  Task<bool> IsInFraudDatabaseAsync(ApplicationData application)
        {
            // Check against known fraud patterns
            return await _context.FraudulentApplications.AnyAsync(
                  f => f.PhoneNumber == application.PhoneNumber 
                     || f.NidNumber == application.NidNumber 
                     || f.TinNumber == application.TinNumber
                );
        }

        public async Task<bool> IsNidRegisteredWithDifferentNameAsync(string nid, string name)
        {
            if (string.IsNullOrEmpty(nid)) return false;

            // Simulate NID verification - in real scenario, this would call external NID service
            var existingRecord = await _context.Applications
                .FirstOrDefaultAsync(a => a.NidNumber == nid && a.FullName != name);

            return existingRecord != null;
        }

        public async  Task<bool> IsTinRegisteredWithDifferentNameAsync(string tin, string name)
        {
            if (string.IsNullOrEmpty(tin)) return false;

            // Simulate TIN verification - in real scenario, this would call external TIN service
            var existingRecord = await _context.Applications
                .FirstOrDefaultAsync(a => a.TinNumber == tin && a.FullName != name);

            return existingRecord != null;
        }
    }
}
