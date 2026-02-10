using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaTech.BuildingManager.Finance.Core.Entities
{
    public class BankAccountDebtor : IBasic
    {
        public required Guid Id { get; set; }
        public required Guid TenantId { get; set; }
        public required Guid DebtorId { get; set; }
        public required Guid BankAccountId { get; set; }

        // Navigation property      
        public Debtor? Debtor { get; set; }
        public BankAccount? BankAccount { get; set; }
    }
}
