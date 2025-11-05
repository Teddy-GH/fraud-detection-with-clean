using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FraudDetection.Core.Model
{
    public class ApplicationData
    {
        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        public string FullName => $"{FirstName} {LastName}";

        [Required]
        public string Gender { get; set; }

        [Required]
        public string PhoneNumber { get; set; }

        public string TinNumber { get; set; }

        public string NidNumber { get; set; }

        public decimal LoanAmount { get; set; }

        public DateTime ApplicationDate { get; set; } = DateTime.UtcNow;

        public decimal MonthlyIncome { get; set; }

        public string Email { get; set; }

        public DateTime? DateOfBirth { get; set; }
    }
}
