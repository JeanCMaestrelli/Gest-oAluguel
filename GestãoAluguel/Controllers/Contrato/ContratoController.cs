using GestãoAluguel.Services.Interface;
using GestãoAluguel.ViewModel;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace GestãoAluguel.Controllers.Contrato
{
    public class ContratoController : Controller
    {
        private IContratoService _contratoService;

        public ContratoController(IContratoService contratoService)
        {
            _contratoService = contratoService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult NewContract([FromBody] ContratoViewModel contratoViewModel)
        {
            var response = _contratoService.AddContrato(contratoViewModel);

            if (!response.IsOk)
            {
                return StatusCode((int)HttpStatusCode.BadRequest, response);
            }

            return Ok();
        }

        [HttpPost]
        public IActionResult UpdateContract([FromBody] ContratoViewModel contratoViewModel)
        {
            if(contratoViewModel == null) 
            {
                return StatusCode((int)HttpStatusCode.BadRequest);
            }

            var response = _contratoService.UpdateContrato(contratoViewModel);

            if (!response.IsOk)
            {
                return StatusCode((int)HttpStatusCode.BadRequest, response);
            }

            return Ok();
        }

        [HttpGet]
        public IActionResult GetContract(int idContrato)
        {
            return Json(_contratoService.GetContrato(idContrato));
        }

        [HttpGet]
        public IActionResult GetLocadorContract(int idContrato)
        {
            return Json(_contratoService.GetLocadorContrato(idContrato));
        }

        [HttpGet]
        public IActionResult GetValoresAdicionaisContract(int idContrato)
        {
            return Json(_contratoService.GetValoresAdicionaisContrato(idContrato));
        }

        [HttpGet]
        public IActionResult GetFaixaFaturamentoContract(int idContrato)
        {
            return Json(_contratoService.GetFaixaFaturamentoContrato(idContrato));
        }

        [HttpGet]
        public IActionResult GetOrigemContabilContract(int idContrato)
        {
            return Json(_contratoService.GetOrigemContabilContrato(idContrato));
        }
    }
}
