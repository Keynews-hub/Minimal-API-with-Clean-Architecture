using OptimaTech.BuildingManager.Finance.Application.Models;

namespace OptimaTech.BuildingManager.Finance.Infrastructure.Repositories
{
    public class TaxTypeRepository : BusinessRepositoryBase<TaxTypeApplicationModel>
    {
        public TaxTypeRepository(AppDbContext context) : base(context)
        {
        }
    }
}