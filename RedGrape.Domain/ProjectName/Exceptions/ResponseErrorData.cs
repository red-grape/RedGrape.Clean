using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedGrape.Domain.ProjectName.Exceptions
{
    public class ResponseErrorData
    {
        public required int ErrorCode { get; set; }
        public required Guid Guid { get; set; } 
        public required string Message { get; set; }
    }
}
