using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaTech.BuildingManager.Finance.Core.Entities
{
    public class BankAccount : EntityBase
    {
        public required Guid CurrencyId { get; set; }
        public required string AccountNumber { get; set; }
        public required string BankName { get; set; }
        public required string BankBranchName { get; set; }
        public required AccountType AccountType { get; set; }
        public required OwnerType OwnerType { get; set; }

        // Navigation property      
        public Currency? Currency { get; set; }
    }
}
