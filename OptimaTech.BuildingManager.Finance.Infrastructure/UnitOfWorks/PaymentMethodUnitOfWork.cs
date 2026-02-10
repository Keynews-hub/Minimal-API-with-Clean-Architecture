using OptimaTech.BuildingManager.Finance.Application.Models;
using OptimaTech.BuildingManager.Finance.Application.Services;
using OptimaTech.BuildingManager.Finance.Infrastructure.Repositories;

namespace OptimaTech.BuildingManager.Finance.Infrastructure.UnitOfWorks
{
    public class PaymentMethodUnitOfWork(
        AppDbContext context,
        IBusinessRepository<PaymentMethodApplicationModel> repository
    ) : IUnitOfWork<PaymentMethodApplicationModel>
    {
        protected readonly AppDbContext _context = context;
        protected readonly IBusinessRepository<PaymentMethodApplicationModel> _repository = repository;

        public IBusinessRepository<PaymentMethodApplicationModel> Repository
        {
            get => _repository;
        }

        public Task CommitAsync()
        {
            return _context.SaveChangesAsync();
        }
    }
}