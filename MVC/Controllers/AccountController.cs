using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;

namespace MVC.Controllers
{
    public class AccountController : Controller
    {
       public string CreateAccount()
        {
            return "Bu saydada hesap oluşturulacak";
        }
    }
}
