using OptimaTech.BuildingManager.Finance.Application.Models;

namespace OptimaTech.BuildingManager.Finance.Infrastructure.Repositories
{
    public class CashBookTypeRepository : BusinessRepositoryBase<CashBookTypeApplicationModel>
    {
        public CashBookTypeRepository(AppDbContext context) : base(context)
        {
        }
    }
}