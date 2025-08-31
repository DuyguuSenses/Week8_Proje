using Microsoft.AspNetCore.Mvc;

namespace MVC.Controllers
{
    public class HomeController : Controller
    {
       public IActionResult Index()
        {
            return View();
        }

         public IActionResult About()
        {
            return View("CompanyInfo");  //Action adı ile geriye dönülen view adı farklı olduğu için parametre ile belirtmem gerekiyor.
        }
    }
}
