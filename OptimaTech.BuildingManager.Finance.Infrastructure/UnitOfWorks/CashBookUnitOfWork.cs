using OptimaTech.BuildingManager.Finance.Application.Models;
using OptimaTech.BuildingManager.Finance.Application.Services;
using OptimaTech.BuildingManager.Finance.Infrastructure.Repositories;

namespace OptimaTech.BuildingManager.Finance.Infrastructure.UnitOfWorks
{
    public class CashBookUnitOfWork(
        AppDbContext context,
        IBusinessRepository<CashBookApplicationModel> repository
    ) : IUnitOfWork<CashBookApplicationModel>
    {
        protected readonly AppDbContext _context = context;
        protected readonly IBusinessRepository<CashBookApplicationModel> _repository = repository;

        public IBusinessRepository<CashBookApplicationModel> Repository
        {
            get => _repository;
        }

        public Task CommitAsync()
        {
            return _context.SaveChangesAsync();
        }
    }
}