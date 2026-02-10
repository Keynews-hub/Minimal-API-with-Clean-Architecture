using OptimaTech.BuildingManager.Finance.Application.Models;
using OptimaTech.BuildingManager.Finance.Application.Services;
using OptimaTech.BuildingManager.Finance.Infrastructure.Repositories;

namespace OptimaTech.BuildingManager.Finance.Infrastructure.UnitOfWorks
{
    public class TransactionUnitOfWork(
        AppDbContext context,
        IBusinessRepository<TransactionApplicationModel> repository
    ) : IUnitOfWork<TransactionApplicationModel>
    {
        protected readonly AppDbContext _context = context;
        protected readonly IBusinessRepository<TransactionApplicationModel> _repository = repository;

        public IBusinessRepository<TransactionApplicationModel> Repository
        {
            get => _repository;
        }

        public Task CommitAsync()
        {
            return _context.SaveChangesAsync();
        }
    }
}