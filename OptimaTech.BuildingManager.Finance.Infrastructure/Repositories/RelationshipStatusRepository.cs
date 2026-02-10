using OptimaTech.BuildingManager.Finance.Application.Models;
using OptimaTech.BuildingManager.Finance.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaTech.BuildingManager.Finance.Infrastructure.Repositories
{
    public class RelationshipStatusRepository : BusinessRepositoryBase<RelationshipStatusApplicationModel>
    {
        public RelationshipStatusRepository(AppDbContext context) : base(context)
        {

        }
    }
    
}
