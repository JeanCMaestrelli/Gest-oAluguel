using Microsoft.AspNetCore.Mvc;

namespace GestãoAluguel.Controllers.PrestacaoContas
{
    public class PrestacaoContasController : Controller
    {
        [HttpGet]
        public IActionResult GetAllPrestacaoContas()
        {
            return Json("{teste:teste}");
        }
    }
}
