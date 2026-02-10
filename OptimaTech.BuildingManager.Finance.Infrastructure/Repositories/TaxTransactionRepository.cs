using OptimaTech.BuildingManager.Finance.Application.Models;

namespace OptimaTech.BuildingManager.Finance.Infrastructure.Repositories
{
    public class TaxTransactionRepository : BusinessRepositoryBase<TaxTransactionApplicationModel>
    {
        public TaxTransactionRepository(AppDbContext context) : base(context)
        {
        }
    }
}