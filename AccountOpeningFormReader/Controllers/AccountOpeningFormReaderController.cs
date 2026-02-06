using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AccountOpeningFormReader.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountOpeningFormReaderController : ControllerBase
    {

        public AccountOpeningFormReaderController() { }


        [HttpPost("RetailAccounting")]
        public async Task<IActionResult> AccountOpeningForm(IFormFile fileopload)
        {

            return Ok(fileopload);
        }


    }
}
