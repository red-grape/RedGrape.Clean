using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedGrape.Application.ProjectName.Dtos
{
    public class PaginationRequest
    {
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }

    public class PaginationRequest<T> : PaginationRequest
    {
        public T Data { get; set; }
    }
}
