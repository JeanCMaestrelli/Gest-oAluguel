using GestãoAluguel.Services.Interface;
using GestãoAluguel.ViewModel;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace GestãoAluguel.Controllers.Contrato
{
    public class ReajusteController : Controller
    {
        private IHistReajusteService _histReajusteService;
        public ReajusteController(IHistReajusteService histReajusteService)
        {
            _histReajusteService = histReajusteService;
        }

        [HttpPost]
        public IActionResult NewReadjustment([FromBody] ReajusteViewModel reajusteViewModel)
        {
            var response = _histReajusteService.CreateNewReadjustToContract(reajusteViewModel);

            if (!response.IsOk)
            {
                return StatusCode((int)HttpStatusCode.BadRequest, response);
            }

            return Ok();
        }

        [HttpGet]
        public IActionResult GetAllReadjust(int idContrato)
        {
            return Json(_histReajusteService.GetAllReadjustByContract(idContrato));
        }

        [HttpGet]
        public IActionResult GetAllReadjustFaixa(int idContrato, string histReadjuste)
        {
            return Json(_histReajusteService.GetAllReadjustFaixaByContract(idContrato, histReadjuste));
        }

        [HttpDelete]
        public IActionResult DeleteReadjustment(int idContrato, string dataReajuste)
        {
            var reajusteViewModel = new ReajusteViewModel
            {
                IdContrato = idContrato,
                DataReajuste = Convert.ToDateTime(dataReajuste)
            };

            return Json(_histReajusteService.DeleteReadjustment(reajusteViewModel));
        }
    }
}
