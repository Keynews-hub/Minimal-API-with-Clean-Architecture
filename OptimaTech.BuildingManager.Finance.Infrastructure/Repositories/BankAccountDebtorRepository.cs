using Microsoft.EntityFrameworkCore;
using OptimaTech.BuildingManager.Finance.Application.Models;
using OptimaTech.BuildingManager.Finance.Application.Services;
using OptimaTech.BuildingManager.Finance.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaTech.BuildingManager.Finance.Infrastructure.Repositories
{
    public class BankAccountDebtorRepository : BusinessBasicRepositoryBase<BankAccountDebtorApplicationModel>, IBankAccountDebtorRepository
    {
        public BankAccountDebtorRepository(AppDbContext context) : base(context)
        {

        }

        public async Task<BankAccountDebtorApplicationModel?> FindByBankAccountIdAsync(Guid id)
        {           
            return await this._context.BankAccountDebtors.Where(t=>t.BankAccountId == id).FirstOrDefaultAsync();
        }
    }
}
