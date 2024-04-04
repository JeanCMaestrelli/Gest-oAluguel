using GestãoAluguel.Services.Interface;
using GestãoAluguel.ViewModel;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace GestãoAluguel.Controllers.Cadastros
{
    public class ModeloContratosController : Controller
    {
        private IModeloContratoService _modeloContratoService;

        public IActionResult Index()
        {
            return View();
        }

        public ModeloContratosController(IModeloContratoService modeloContratoService)
        {
            _modeloContratoService = modeloContratoService;
        }

        [HttpGet]
        public IActionResult GetAllModeloContratos()
        {
            return Json(_modeloContratoService.GetModeloContratos());
        }

        [HttpDelete]
        public IActionResult DeleteModeloContrato(string modContrato)
        {
            var response = _modeloContratoService.DeleteContrato(modContrato);

            if (!response.IsOk)
            {
                return StatusCode((int)HttpStatusCode.BadRequest, response);
            }

            return Ok();
        }

        [HttpPost]
        public IActionResult UpdateContrato([FromBody] ModeloContratoViewModel modeloContratoViewModel)
        {
            var response = _modeloContratoService.UpdateContrato(modeloContratoViewModel);

            if (!response.IsOk)
            {
                return StatusCode((int)HttpStatusCode.BadRequest, response);
            }

            return Ok();
        }
    }
}
