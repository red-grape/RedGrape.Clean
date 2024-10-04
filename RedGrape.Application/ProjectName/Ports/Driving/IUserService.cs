using RedGrape.Application.ProjectName.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedGrape.Application.ProjectName.Ports.Driving
{
    public interface IUserService
    {
        int Add(UserRes user);
    }
}
