using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedGrape.Application.ProjectName.Exceptions
{
    public class NullRequestException : BaseException
    {
        public NullRequestException() : base("requset is null")
        {
            this.ExceptionID = ExceptionIDS.NullRequest;
        }
    }
}
