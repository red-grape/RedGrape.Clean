using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedGrape.Domain.ProjectName.Ports.Driven.DB.Utils
{
    public interface IUnitOfWork
    {
        void Commit();
        void BeginTransaction();
        void CommitTransaction();
        void Rollback();
        void SaveChange();
    }
}
