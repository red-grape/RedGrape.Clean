using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedGrape.DB.ProjectName.Entities
{
    public class CommonDataEntity : BaseEntity
    {
        public CommonDataEntity()
        {
            this.CommonDataDtls = new List<CommonDataDtlEntity>();
        }

        public int FixID { get; set; }
        public string? Tag { get; set; }
        public string Caption { get; set; }  
        public virtual ICollection<CommonDataDtlEntity> CommonDataDtls { get; set; }

    }
}
