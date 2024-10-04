using RedGrape.Domain.ProjectName.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedGrape.Domain.ProjectName.Ports.Driven.DB.Repo
{
    public interface ICommonDataRepo
    {
        IEnumerable<CommonData> GetCommonData(Util.PaginationInput pageRequest);
        void Add(CommonData model);
    }
}
