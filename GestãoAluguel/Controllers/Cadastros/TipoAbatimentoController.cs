using GestãoAluguel.Services.Interface;
using GestãoAluguel.ViewModel;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace GestãoAluguel.Controllers.Cadastros
{
    public class TipoAbatimentoController : Controller
    {
        private ITipoAbatimentoService _tipoAbatimentoService;

        public IActionResult Index()
        {
            return View();
        }

        public TipoAbatimentoController(ITipoAbatimentoService tipoAbatimentoService)
        {
            _tipoAbatimentoService = tipoAbatimentoService;
        }

        [HttpGet]
        public IActionResult GetTipoAbatimento(int codDeducao)
        {
            return Json(_tipoAbatimentoService.GetTipoAbatimento(codDeducao));
        }

        [HttpGet]
        public IActionResult GetMaxCodDeducao()
        {
            return Json(_tipoAbatimentoService.GetMaxCodDeducao());
        }

        [HttpDelete]
        public IActionResult DeleteTipoAbatimento(int idTipoAbatimento)
        {
            var response = _tipoAbatimentoService.DeleteTipoAbatimento(idTipoAbatimento);

            if (!response.IsOk)
            {
                return StatusCode((int)HttpStatusCode.BadRequest, response);
            }

            return Ok();
        }

        [HttpPost]
        public IActionResult CreateTipoAbatimento([FromBody]TipoAbatimentoViewModel tipoAbatimento)
        {
            var response = _tipoAbatimentoService.AddTipoAbatimento(tipoAbatimento);

            if (!response.IsOk)
            {
                return StatusCode((int)HttpStatusCode.BadRequest, response);
            }

            return Ok();
        }

        [HttpPost]
        public IActionResult UpdateTipoAbatimento([FromBody] TipoAbatimentoViewModel tipoAbatimento)
        {
            var response = _tipoAbatimentoService.UpdateTipoAbatimento(tipoAbatimento);

            if (!response.IsOk)
            {
                return StatusCode((int)HttpStatusCode.BadRequest, response);
            }

            return Ok();
        }
    }
}
