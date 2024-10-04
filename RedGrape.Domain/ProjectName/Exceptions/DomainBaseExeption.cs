using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Text;
using System.Threading.Tasks;

namespace RedGrape.Domain.ProjectName.Exceptions
{
    public abstract class DomainBaseExeption : Exception
    {

        //protected DomainBaseExeption() : base()
        //{
        //}
        //protected DomainBaseExeption(string message) : base(message)
        //{
        //}
        //protected DomainBaseExeption(string? message, Exception? innerException) : base(message, innerException)
        //{
        //}
        //protected DomainBaseExeption(int errorCode, string? message, Exception? innerException) : base(message, innerException)
        //{
        //    this.ErrorCode = errorCode;
        //}


        public int ErrorCode { get; private set; }


        public DomainBaseExeption(int errorCode) : base(CreateMessageFromResource(errorCode)) 
        {           
            ErrorCode = errorCode;
        }

        protected static string CreateMessageFromResource(int errorCode)
        {
            var msg = DomainErrorResource.ResourceManager.GetString(errorCode.ToString())?.ToString();
            if (msg == null)
            {
                msg = $"Error code {errorCode.ToString()}";
            }
            return msg;
        }
    }

}
