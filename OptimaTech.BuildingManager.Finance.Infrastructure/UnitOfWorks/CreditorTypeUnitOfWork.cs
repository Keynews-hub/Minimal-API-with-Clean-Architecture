using OptimaTech.BuildingManager.Finance.Application.Models;
using OptimaTech.BuildingManager.Finance.Application.Services;
using OptimaTech.BuildingManager.Finance.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace OptimaTech.BuildingManager.Finance.Infrastructure.UnitOfWorks
{
    public class CreditorTypeUnitOfWork(AppDbContext context, IBusinessRepository<CreditorTypeApplicationModel> repository) : IUnitOfWork<CreditorTypeApplicationModel>
    {
        protected readonly AppDbContext _context = context;
        protected readonly IBusinessRepository<CreditorTypeApplicationModel> _repository = repository;
        public IBusinessRepository<CreditorTypeApplicationModel> Repository { get => _repository; }

        public Task CommitAsync()
        {
            return _context.SaveChangesAsync();
        }
    }
       
}
