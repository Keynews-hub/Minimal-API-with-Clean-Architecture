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
    public class BankAccountCreditorRepository : BusinessBasicRepositoryBase<BankAccountCreditorApplicationModel>, IBankAccountCreditorRepository
    {
        public BankAccountCreditorRepository(AppDbContext context) : base(context)
        {

        }

        public async Task<BankAccountCreditorApplicationModel?> FindByBankAccountIdAsync(Guid id)
        {           
           return await this._context.BankAccountCreditors.Where(t => t.BankAccountId == id).FirstOrDefaultAsync();
        }
    }


}
