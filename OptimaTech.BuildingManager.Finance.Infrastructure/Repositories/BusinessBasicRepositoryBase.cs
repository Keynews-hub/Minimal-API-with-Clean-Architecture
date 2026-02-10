using OptimaTech.BuildingManager.Finance.Application.Services;
using OptimaTech.BuildingManager.Finance.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaTech.BuildingManager.Finance.Infrastructure.Repositories
{
    public abstract class BusinessBasicRepositoryBase<T> : BasicRepositoryBase<T>, IBusinessBasicRepository<T> where T : class, IBasic
    {
        protected BusinessBasicRepositoryBase(AppDbContext context) : base(context)
        {

        }

        public virtual Task DeleteAsync(Guid parentId)
        {
            throw new NotImplementedException();
        }

        public virtual Task InsertAsync(T entity)
        {
            return Task.Run(() => { _context.Set<T>().Add(entity); });
        }

        public virtual Task UpdateAsync(T entity)
        {
            return Task.Run(() => { _context.Set<T>().Update(entity); });
        }
    }
}
