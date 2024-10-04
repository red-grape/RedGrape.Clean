using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedGrape.DB.ProjectName.Entities
{
    public class CommonDataDtlEntity : BaseEntity
    {
        public string? Tag { get; set; }
        public int FkCommonData { get; set; }
        public required string Caption { get; set; }
        public bool IsUserDefine { get; set; }
        public virtual required CommonDataEntity CommonData { get; set; }


    }
}
