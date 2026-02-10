using OptimaTech.BuildingManager.Finance.Application.Models;

namespace OptimaTech.BuildingManager.Finance.Infrastructure.Repositories
{
    public class TransactionTypeRepository : BusinessRepositoryBase<TransactionTypeApplicationModel>
    {
        public TransactionTypeRepository(AppDbContext context) : base(context)
        {
        }
    }
}