using OptimaTech.BuildingManager.Finance.Application.Models;

namespace OptimaTech.BuildingManager.Finance.Infrastructure.Repositories
{
    public class TransactionRepository : BusinessRepositoryBase<TransactionApplicationModel>
    {
        public TransactionRepository(AppDbContext context) : base(context)
        {
        }
    }
}