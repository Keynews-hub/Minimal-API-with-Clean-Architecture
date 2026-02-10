using OptimaTech.BuildingManager.Finance.Application.Models;
using OptimaTech.BuildingManager.Finance.Application.Services;
using OptimaTech.BuildingManager.Finance.Infrastructure.Repositories;

namespace OptimaTech.BuildingManager.Finance.Infrastructure.UnitOfWorks
{
    public class CashBookTypeUnitOfWork(
        AppDbContext context,
        IBusinessRepository<CashBookTypeApplicationModel> repository
    ) : IUnitOfWork<CashBookTypeApplicationModel>
    {
        protected readonly AppDbContext _context = context;
        protected readonly IBusinessRepository<CashBookTypeApplicationModel> _repository = repository;

        public IBusinessRepository<CashBookTypeApplicationModel> Repository
        {
            get => _repository;
        }

        public Task CommitAsync()
        {
            return _context.SaveChangesAsync();
        }
    }
}