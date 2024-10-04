using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedGrape.Application.ProjectName.Dtos
{
    public class IdResponse<T>
    {
        public required T ID { get; set; }
    }
}
