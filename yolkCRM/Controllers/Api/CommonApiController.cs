using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using yolkCRM.IService;

namespace yolkCRM.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CommonApiController : ControllerBase
    {
        private readonly ICommonService _commonService;

        public CommonApiController(ICommonService commonService)
        {
            _commonService = commonService;
        }

        [HttpGet("Counties")]
        public IActionResult GetCounties()
        {
            return Ok(_commonService.GetAllCounty());
        }

        [HttpGet("Townships")]
        public IActionResult GetTownships([FromQuery] string countyId)
        {
            if (string.IsNullOrWhiteSpace(countyId))
                return BadRequest(new { success = false, message = "countyId 為必填" });

            return Ok(_commonService.GetTownList(countyId));
        }

        [HttpGet("BusinessTypes")]
        public IActionResult GetBusinessTypes()
        {
            return Ok(_commonService.GetAllBussinessType());
        }

        [HttpGet("PaymentTypes")]
        public IActionResult GetPaymentTypes()
        {
            return Ok(_commonService.GetAllPaymentType());
        }
    }
}
