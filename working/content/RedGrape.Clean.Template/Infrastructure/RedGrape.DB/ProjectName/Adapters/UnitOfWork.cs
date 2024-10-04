using RedGrape.Domain.ProjectName.Ports.Driven.DB.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedGrape.DB.ProjectName.Adapters
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ProjectNameDbContext dbContext;

        public UnitOfWork(ProjectNameDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public void BeginTransaction()
        {
            throw new NotImplementedException();
        }

        public void Commit()
        {
            throw new NotImplementedException();
        }

        public void CommitTransaction()
        {
            throw new NotImplementedException();
        }

        public void Rollback()
        {
            throw new NotImplementedException();
        }

        public void SaveChange()
        {
            this.dbContext.SaveChanges();
        }
    }
}
