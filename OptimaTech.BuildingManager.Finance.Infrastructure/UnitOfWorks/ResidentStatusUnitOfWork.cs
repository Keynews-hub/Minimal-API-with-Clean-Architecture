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
    public class ResidentStatusUnitOfWork(AppDbContext context, IBusinessRepository<ResidentStatusApplicationModel> repository) : IUnitOfWork<ResidentStatusApplicationModel>
    {
        protected readonly AppDbContext _context = context;
        protected readonly IBusinessRepository<ResidentStatusApplicationModel> _repository = repository;
        public IBusinessRepository<ResidentStatusApplicationModel> Repository { get => _repository; }

        public Task CommitAsync()
        {
            return _context.SaveChangesAsync();
        }
    }
    
    
}
