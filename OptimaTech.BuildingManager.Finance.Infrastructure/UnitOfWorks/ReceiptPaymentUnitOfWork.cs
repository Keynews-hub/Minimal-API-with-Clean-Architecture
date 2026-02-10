using OptimaTech.BuildingManager.Finance.Application.Models;
using OptimaTech.BuildingManager.Finance.Application.Services;
using OptimaTech.BuildingManager.Finance.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaTech.BuildingManager.Finance.Infrastructure.UnitOfWorks
{
    public class ReceiptPaymentUnitOfWork(AppDbContext context, IBusinessRepository<ReceiptPaymentApplicationModel> repository) : IUnitOfWork<ReceiptPaymentApplicationModel>
    {
        protected readonly AppDbContext _context = context;
        protected readonly IBusinessRepository<ReceiptPaymentApplicationModel> _repository = repository;
        public IBusinessRepository<ReceiptPaymentApplicationModel> Repository { get => _repository; }

        public Task CommitAsync()
        {
            return _context.SaveChangesAsync();
        }
    }
}



