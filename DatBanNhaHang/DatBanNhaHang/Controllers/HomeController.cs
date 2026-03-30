using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using DatBanNhaHang.Models;

namespace DatBanNhaHang.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
    public IActionResult Contact()
    {
        return View();
    }
    public IActionResult Menu()
    {
        var menuItems = new List<dynamic>
    {
        new { Name = "Cà Phê Đen", Price = 150000, ImageUrl = "/images/Hinh17.jpg" },
        new { Name = "Bạc Xỉu", Price = 120000, ImageUrl = "/images/Hinh15.jpg" },
        new { Name = "Trà dâu ", Price = 120000, ImageUrl = "/images/Monan_20.jpg" },
        new { Name = "Trà Sữa", Price = 120000, ImageUrl = "/images/Monan_26.jpg" },
        new { Name = "Trà Đào Cam Xả", Price = 120000, ImageUrl = "/images/Monan_30.jpg" },
        new { Name = "Trái Dừa", Price = 250000, ImageUrl = "/images/Monan_0.jpg" }

    };

        ViewBag.MenuItems = menuItems;
        return View();
    }
    public IActionResult Gallery()
    {
        return View();
    }
    public IActionResult Products()
    {
        return View();
    }
}
