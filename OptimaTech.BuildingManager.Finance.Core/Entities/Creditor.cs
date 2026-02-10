using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaTech.BuildingManager.Finance.Core.Entities
{
    public class Creditor : EntityBase
    {
        public required Guid CreditorTypeId { get; set; }
        public string? NIK { get; set; }
        public string? NPWP { get; set; }
        public string? Address { get; set; }
        public string? Village { get; set; }
        public string? District { get; set; }
        public string? City { get; set; }
        public string? Province { get; set; }
        public string? PICName { get; set; }
        public string? OfficePhone { get; set; }
        public string? Email { get; set; }
        public string? MobilePhone { get; set; }

        // Navigation property      
        public CreditorType? CreditorType { get; set; }
    }
}
