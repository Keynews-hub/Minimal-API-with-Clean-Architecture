using System.ComponentModel.DataAnnotations.Schema;

namespace OptimaTech.BuildingManager.Finance.Core.Entities
{
    public class Currency : EntityBase
    {
        public string? Description { get; set; }
    }
}