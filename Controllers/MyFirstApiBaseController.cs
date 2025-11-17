using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MyFristApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public abstract class MyFirstApiBaseController : ControllerBase
    {
        public string Author {get;set;} = "Joao Angello";

        [HttpGet("heathy")]
        public IActionResult Heathy()
        {
            return Ok("It's working");
        }

        protected string GetCustomKey()
        {
           return Request.Headers["MyKey"].ToString();
        }
    }
}
