using OptimaTech.BuildingManager.Finance.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaTech.BuildingManager.Finance.Infrastructure.Repositories
{
    public class DebtorTypeRepository : BusinessRepositoryBase<DebtorTypeApplicationModel>
    {
        public DebtorTypeRepository(AppDbContext context) : base(context)
        {

        }
    }

}

