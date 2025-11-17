using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyFristApi.Entities;

namespace MyFristApi.Controllers
{
    public class DeviceController : MyFirstApiBaseController
    {
        [HttpGet]
        public IActionResult GetDevice()
        {
            var laptop = new Laptop();
            
            var model = laptop.GetModel();
            
            var getBrand = laptop.GetBrand();

            laptop.Demonstrate();
            
            var demonstrate = laptop.Demonstrate();
            
            var key = GetCustomKey();
            
            return Ok(new { GetBrand = getBrand, Model = model , Key = key});
        }
    }
}
