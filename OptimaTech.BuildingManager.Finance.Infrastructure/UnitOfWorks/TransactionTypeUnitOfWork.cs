using OptimaTech.BuildingManager.Finance.Application.Models;
using OptimaTech.BuildingManager.Finance.Application.Services;
using OptimaTech.BuildingManager.Finance.Infrastructure.Repositories;

namespace OptimaTech.BuildingManager.Finance.Infrastructure.UnitOfWorks
{
    public class TransactionTypeUnitOfWork(
        AppDbContext context,
        IBusinessRepository<TransactionTypeApplicationModel> repository
    ) : IUnitOfWork<TransactionTypeApplicationModel>
    {
        protected readonly AppDbContext _context = context;
        protected readonly IBusinessRepository<TransactionTypeApplicationModel> _repository = repository;

        public IBusinessRepository<TransactionTypeApplicationModel> Repository
        {
            get => _repository;
        }

        public Task CommitAsync()
        {
            return _context.SaveChangesAsync();
        }
    }
}