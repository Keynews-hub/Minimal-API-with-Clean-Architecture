using OptimaTech.BuildingManager.Finance.Application.Models;

namespace OptimaTech.BuildingManager.Finance.Infrastructure.Repositories
{
    public class CurrencyRepository : BusinessRepositoryBase<CurrencyApplicationModel>
    {
        public CurrencyRepository(AppDbContext context) : base(context)
        {
        }
    }
}