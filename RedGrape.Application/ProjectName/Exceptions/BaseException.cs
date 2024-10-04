using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedGrape.Application.ProjectName.Exceptions
{
    public abstract class BaseException : Exception
    {
        public BaseException() : base()
        { 
            this.Guid = Guid.NewGuid();
            this.DateTime = DateTime.UtcNow;
        }
        public BaseException(string message) : base(message)
        {

        }

        public Guid Guid { get; private set; }
        public DateTime DateTime { get; private set; }
        public ExceptionIDS ExceptionID { get; protected set; }
    }
}
