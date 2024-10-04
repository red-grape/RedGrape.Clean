using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedGrape.Domain.ProjectName.Exceptions
{
    public enum DomainErrorCode
    {
        unknown = 1000,
        enid_is_not_empty = 1001,
        enid_must_be_16_charachter = 1002,
        pageindex_is_invalid = 1003,
        invalid_param = 1004,
    }
}
