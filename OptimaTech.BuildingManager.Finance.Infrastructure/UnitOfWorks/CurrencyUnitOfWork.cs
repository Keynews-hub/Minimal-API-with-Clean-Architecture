using OptimaTech.BuildingManager.Finance.Application.Models;
using OptimaTech.BuildingManager.Finance.Application.Services;
using OptimaTech.BuildingManager.Finance.Infrastructure.Repositories;

namespace OptimaTech.BuildingManager.Finance.Infrastructure.UnitOfWorks
{
    public class CurrencyUnitOfWork(
        AppDbContext context,
        IBusinessRepository<CurrencyApplicationModel> repository
    ) : IUnitOfWork<CurrencyApplicationModel>
    {
        protected readonly AppDbContext _context = context;
        protected readonly IBusinessRepository<CurrencyApplicationModel> _repository = repository;

        public IBusinessRepository<CurrencyApplicationModel> Repository
        {
            get => _repository;
        }

        public Task CommitAsync()
        {
            return _context.SaveChangesAsync();
        }
    }
}