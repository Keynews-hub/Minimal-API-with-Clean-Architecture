using OptimaTech.BuildingManager.Finance.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaTech.BuildingManager.Finance.Infrastructure.Repositories
{
    public class ResidentStatusRepository : BusinessRepositoryBase<ResidentStatusApplicationModel>
    {
        public ResidentStatusRepository(AppDbContext context) : base(context)
        {

        }
    }
    
    
}
