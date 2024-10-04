using Microsoft.EntityFrameworkCore;
using RedGrape.DB.ProjectName.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedGrape.DB.ProjectName.Adapters
{
    public abstract class BaseRepository<TEntity> where TEntity : BaseEntity
    {
        private readonly ProjectNameDbContext dbContext;

        public BaseRepository(ProjectNameDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public int Add(TEntity entity)
        {
            this.dbContext.Set<TEntity>().Add(entity);
            return entity.ID;
        }

        public void Update(TEntity entity)
        {
            this.dbContext.Set<TEntity>().Update(entity);
        }

        public void Remove(TEntity entity) 
        {
            this.dbContext.Set<TEntity>().Remove(entity);
        }

        public TEntity? GetSingle(int id)
        {
            return this.dbContext.Set<TEntity>().AsNoTracking().FirstOrDefault(a => a.ID == id);
        }        
    }
}
