using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaTech.BuildingManager.Finance.Core.Entities
{
    public class BankTransaction
    {
        public required Guid Id { get; set; }
        public required Guid TransactionId { get; set; }
        public required Guid BankAccountId { get; set; }

        // Navigation property      
        public Transaction? Transaction { get; set; }
        public BankAccount? BankAccount { get; set; }
    }
}
