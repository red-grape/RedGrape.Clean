using RedGrape.Domain.ProjectName.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedGrape.Domain.ProjectName.Util
{
    public class PaginationInput
    {
        private int pageIndex;
        private int pageSize;

        public int PageIndex 
        {
            get
            {
                return pageIndex;
            }
            set
            {
                if (value <= 0) 
                {
                    throw new InvalidParamException();
                }

                pageIndex = value;
            }
        }
        public int PageSize { get => pageSize; set => pageSize = value; }
    }

    public class PaginationData<T> : PaginationInput where T : class
    {
        public T Data { get; set; }
    }
}
