using OptimaTech.BuildingManager.Finance.Application.Models;
using OptimaTech.BuildingManager.Finance.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaTech.BuildingManager.Finance.Infrastructure.Repositories
{
    public class InvoiceRepository : BusinessRepositoryBase<InvoiceApplicationModel>
    {
        public InvoiceRepository(AppDbContext context) : base(context)
        {

        }
    }
}


