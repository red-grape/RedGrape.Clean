using RedGrape.Application.ProjectName.Dtos;
using RedGrape.Application.ProjectName.Ports.Driving;
using RedGrape.Domain.ProjectName.Models;
using RedGrape.Domain.ProjectName.Ports.Driven.DB.Repo;
using RedGrape.Domain.ProjectName.Ports.Driven.DB.Utils;
using RedGrape.Domain.ProjectName.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedGrape.Application.ProjectName.Services
{
    public class CommonDataService : ICommonDataService
    {
        private readonly ICommonDataRepo commonDataRepo;
        private readonly IUnitOfWork unitOfWork;

        public CommonDataService(ICommonDataRepo commonDataRepo,IUnitOfWork unitOfWork)
        {
            this.commonDataRepo = commonDataRepo;
            this.unitOfWork = unitOfWork;
        }



        public void Add(CommonDataRequest commonDataRequest)
        {
            var cmdModel = new RedGrape.Domain.ProjectName.Models.Entities.CommonData();
            cmdModel.Caption = commonDataRequest.Caption;
            cmdModel.Tag = commonDataRequest.Tag;
            cmdModel.FixID = commonDataRequest.FixID;
            commonDataRepo.Add(cmdModel);
            unitOfWork.SaveChange();
        }

        public IEnumerable<CommonDataResponse> GetAll(PaginationRequest pageRequest)
        {
            var pdata = new PaginationInput();
            pdata.PageSize = pageRequest.PageSize;
            pdata.PageIndex = pageRequest.PageIndex;

            var commonDatas = commonDataRepo.GetCommonData(pdata);
            var result = new List<CommonDataResponse>();
            foreach (var item in commonDatas)
            {
                result.Add(new CommonDataResponse()
                {
                    Caption = item.Caption,
                    FixId = item.FixID,
                    Id = item.ID,
                    Tag = item.Tag

                });

            }
            return result;
        }
    }
}
