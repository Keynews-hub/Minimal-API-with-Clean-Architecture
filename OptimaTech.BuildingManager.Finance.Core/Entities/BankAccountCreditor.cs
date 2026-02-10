using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaTech.BuildingManager.Finance.Core.Entities
{
    public class BankAccountCreditor : IBasic
    {
        public required Guid Id { get; set; }
        public required Guid TenantId { get; set; }
        public required Guid CreditorId { get; set; }
        public required Guid BankAccountId { get; set; }

        // Navigation property      
        public Creditor? Creditor { get; set; }
        public BankAccount? BankAccount { get; set; }
     
    }
}
