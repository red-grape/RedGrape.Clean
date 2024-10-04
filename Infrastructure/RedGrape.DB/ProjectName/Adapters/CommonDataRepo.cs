using Microsoft.EntityFrameworkCore;
using RedGrape.DB.ProjectName.Entities;
using RedGrape.Domain.ProjectName.Models.Entities;
using RedGrape.Domain.ProjectName.Ports.Driven.DB.Repo;
using RedGrape.Domain.ProjectName.Ports.Driven.DB.Utils;

namespace RedGrape.DB.ProjectName.Adapters
{
    public class CommonDataRepo : ICommonDataRepo
    {
        private ProjectNameDbContext _dbContext;

        public CommonDataRepo(ProjectNameDbContext dbContext) 
        {
            this._dbContext = dbContext;            
        }

        public void Add(CommonData model)
        {
            var entity = new CommonDataEntity();
            entity.Tag = model.Tag;
            entity.ID = model.ID;
            entity.Caption = model.Caption;
            entity.FixID = model.FixID;

            _dbContext.CommonDatas.Add(entity);
        }

        public IEnumerable<CommonData> GetCommonData(Domain.ProjectName.Util.PaginationInput paginationInput)
        {
            var result = _dbContext
                .CommonDatas
                .Skip((paginationInput.PageIndex - 1) * paginationInput.PageSize)
                .Take(paginationInput.PageSize)
                .AsNoTracking()
                .ToList()
                .Select(a => new CommonData()
            {
                ID = a.ID,
                Caption = a.Caption,
                FixID = a.FixID,
                Tag = a.Tag
            });

            return result;

        }
    }
}

