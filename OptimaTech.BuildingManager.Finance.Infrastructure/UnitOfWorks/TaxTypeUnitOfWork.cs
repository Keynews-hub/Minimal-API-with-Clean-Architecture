using OptimaTech.BuildingManager.Finance.Application.Models;
using OptimaTech.BuildingManager.Finance.Application.Services;
using OptimaTech.BuildingManager.Finance.Infrastructure.Repositories;

namespace OptimaTech.BuildingManager.Finance.Infrastructure.UnitOfWorks
{
    public class TaxTypeUnitOfWork(
        AppDbContext context,
        IBusinessRepository<TaxTypeApplicationModel> repository
    ) : IUnitOfWork<TaxTypeApplicationModel>
    {
        protected readonly AppDbContext _context = context;
        protected readonly IBusinessRepository<TaxTypeApplicationModel> _repository = repository;

        public IBusinessRepository<TaxTypeApplicationModel> Repository
        {
            get => _repository;
        }

        public Task CommitAsync()
        {
            return _context.SaveChangesAsync();
        }
    }
}