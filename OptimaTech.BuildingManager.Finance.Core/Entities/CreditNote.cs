using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaTech.BuildingManager.Finance.Core.Entities
{
    public class CreditNote : EntityBase
    {
        public required Guid ReceiptPaymentId { get; set; }
        public required DateTime IssuedDate { get; set; }
        public required decimal Amount { get; set; }
        public string? Description { get; set; }


        // Navigation property      
        public ReceiptPayment? ReceiptPayment { get; set; }
    }
}
