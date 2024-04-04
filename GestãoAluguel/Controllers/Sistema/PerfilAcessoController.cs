using GestãoAluguel.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace GestãoAluguel.Controllers.Sistema
{
    public class PerfilAcessoController : Controller
    {
        private IPerfilAcessoService _perfilAcessoService;
        public PerfilAcessoController(IPerfilAcessoService perfilAcessoService)
        {
            _perfilAcessoService = perfilAcessoService;
        }

        public IActionResult Index()
        {
            return Json(_perfilAcessoService.GetPerfil());
        }
    }
}
