using RedGrape.Domain.ProjectName.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedGrape.Application.ProjectName.Ports.Driven.DB
{
    public interface ICommonDataRepo
    {
        public IEnumerable<CommonDataModel> GetCommonData();
    }
}
