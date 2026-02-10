using OptimaTech.BuildingManager.Finance.Application.Models;

namespace OptimaTech.BuildingManager.Finance.Infrastructure.Repositories
{
    public class PaymentMethodRepository : BusinessRepositoryBase<PaymentMethodApplicationModel>
    {
        public PaymentMethodRepository(AppDbContext context) : base(context)
        {
        }
    }
}