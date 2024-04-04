using GestãoAluguel.Context;
using GestãoAluguel.Repository;
using GestãoAluguel.Services;
using GestãoAluguel.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace GestãoAluguel.Controllers
{
    public class LoginController : Controller
    {
        private readonly ILogger<LoginController> _logger;

        public LoginController(ILogger<LoginController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
