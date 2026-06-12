using EnterpriseApp.Application.DTOs;
using EnterpriseApp.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EnterpriceApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConversionController
        : BaseController
    {
        private readonly IConversionService _service;

        public ConversionController(
            IConversionService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Convert(
            ConversionRequest request)
        {
            var result =
                await _service.ConvertAsync(request);

            return Success(
                result,
                "Conversion Successful");
        }
    }
}
