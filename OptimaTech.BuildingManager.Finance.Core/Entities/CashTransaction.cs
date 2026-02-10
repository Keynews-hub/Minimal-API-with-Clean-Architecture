using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaTech.BuildingManager.Finance.Core.Entities
{
    public class CashTransaction
    {
        public required Guid Id { get; set; }
        public required Guid TransactionId { get; set; }
        public required Guid CashBookId { get; set; }

        // Navigation property      
        public Transaction? Transaction { get; set; }
        public CashBook? CashBook { get; set; }
    }
}
