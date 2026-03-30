using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using DatBanNhaHang.Models;
using AspNetCoreGeneratedDocument;

namespace DatBanNhaHang.Controllers
{
    [Route("Index")] 
    public class ProductsController : Controller
    {
      

        [HttpGet("")] 
        public IActionResult Index()
        {
            return View();
        }
    }
}
