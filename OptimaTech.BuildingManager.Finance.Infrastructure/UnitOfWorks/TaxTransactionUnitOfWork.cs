using OptimaTech.BuildingManager.Finance.Application.Models;
using OptimaTech.BuildingManager.Finance.Application.Services;
using OptimaTech.BuildingManager.Finance.Infrastructure.Repositories;

namespace OptimaTech.BuildingManager.Finance.Infrastructure.UnitOfWorks
{
    public class TaxTransactionUnitOfWork(
        AppDbContext context,
        IBusinessRepository<TaxTransactionApplicationModel> repository
    ) : IUnitOfWork<TaxTransactionApplicationModel>
    {
        protected readonly AppDbContext _context = context;
        protected readonly IBusinessRepository<TaxTransactionApplicationModel> _repository = repository;

        public IBusinessRepository<TaxTransactionApplicationModel> Repository
        {
            get => _repository;
        }

        public Task CommitAsync()
        {
            return _context.SaveChangesAsync();
        }
    }
}