using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RedGrape.Application.ProjectName.Dtos;
using RedGrape.Application.ProjectName.Ports.Driving;
using RedGrape.Domain.ProjectName.Util;

namespace RedGrape.Rest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CommonDataController : ControllerBase
    {
        private readonly ICommonDataService _commonDataService;
        private readonly ILogger<CommonDataController> logger;
        public CommonDataController(ICommonDataService commonDataService, ILogger<CommonDataController> logger)
        {
            _commonDataService = commonDataService;
            this.logger = logger;
        }

        [HttpGet]
        public IEnumerable<CommonDataResponse> GetAll([FromQuery] PaginationRequest pageRequest)
        {

            var result =  _commonDataService.GetAll(pageRequest);
            return result;
        }

        [HttpPost]
        public void Add([FromBody] CommonDataRequest request)
        {
            _commonDataService.Add(request);
        }
    }
}
