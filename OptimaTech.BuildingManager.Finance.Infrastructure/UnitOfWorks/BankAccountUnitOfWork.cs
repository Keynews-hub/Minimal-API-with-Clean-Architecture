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
    public class BankAccountUnitOfWork(AppDbContext context, IBusinessRepository<BankAccountApplicationModel> bankAccountRepository, IBankAccountCreditorRepository bankAccountCreditorRepository, IBankAccountDebtorRepository bankAccountDebtorRepository) : IBankAccountUnitOfWork
    {
        protected readonly AppDbContext _context = context;
        protected readonly IBusinessRepository<BankAccountApplicationModel> _bankAccountRepository = bankAccountRepository;
        protected readonly IBankAccountCreditorRepository _bankAccountCreditorRepository = bankAccountCreditorRepository;
        protected readonly IBankAccountDebtorRepository _bankAccountDebtorRepository = bankAccountDebtorRepository;
        public IBusinessRepository<BankAccountApplicationModel> BankAccountRepository { get => _bankAccountRepository; }
        public IBankAccountCreditorRepository BankAccountCreditorRepository { get => _bankAccountCreditorRepository; }
        public IBankAccountDebtorRepository BankAccountDebtorRepository { get => _bankAccountDebtorRepository; }
        

        public Task CommitAsync()
        {
            return _context.SaveChangesAsync();
        }
    }

}
