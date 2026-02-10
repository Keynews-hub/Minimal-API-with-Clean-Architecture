using OptimaTech.BuildingManager.Finance.Application.Models;

namespace OptimaTech.BuildingManager.Finance.Infrastructure.Repositories
{
    public class CashBookRepository : BusinessRepositoryBase<CashBookApplicationModel>
    {
        public CashBookRepository(AppDbContext context) : base(context)
        {
        }
    }
}