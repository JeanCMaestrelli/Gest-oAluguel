using GestãoAluguel.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace GestãoAluguel.Controllers
{
    public class HelperController : Controller
    {
        private IColigadaService _coligadaService;
        private IUnidadeService _unidadeService;
        private IMoedaService _moedaService;
        private INaturezaFinanceiraService _naturezaFinanceiraService;
        private ITipoDocumentoService _tipoDocumentoService;
        private ILocadorService _locadorService;
        private IContaService _contaService;
        private IFilialService _filialService;

        public HelperController(IColigadaService coligadaService, IUnidadeService unidadeService, IMoedaService moedaService,
                                INaturezaFinanceiraService naturezaFinanceiraService, ITipoDocumentoService tipoDocumentoService,
                                ILocadorService locadorService, IContaService contaService, IFilialService filialService)
        {
            _coligadaService = coligadaService;
            _unidadeService = unidadeService;
            _moedaService = moedaService;
            _naturezaFinanceiraService = naturezaFinanceiraService;
            _tipoDocumentoService = tipoDocumentoService;
            _locadorService = locadorService;
            _contaService = contaService;
            _filialService = filialService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult GetAllColigada()
        {
            return Json(_coligadaService.GetAllColigada());
        }

        [HttpGet]
        public IActionResult GetUnidadeByColigada(string codColigada)
        {
            return Json(_unidadeService.GetAllUnidade(codColigada));
        }

        [HttpGet]
        public IActionResult GetFilialByColigada(int codColigada)
        {
            return Json(_filialService.GetAllFilialByColigada(codColigada));
        }

        [HttpGet]
        public IActionResult GetAllMoeda()
        {
            return Json(_moedaService.GetAllMoeda());
        }

        [HttpGet]
        public IActionResult GetAllNaturezaFinanceira()
        {
            return Json(_naturezaFinanceiraService.GetAllNaturezaFinanceira());
        }

        [HttpGet]
        public IActionResult GetTipoDocumentoByColigada(string codColigada)
        {
            return Json(_tipoDocumentoService.GetAllTipoDocumento(codColigada));
        }

        [HttpGet]
        public IActionResult GetAllLocador()
        {
            return Json(_locadorService.GetAllLocador());
        }

        [HttpGet]
        public IActionResult GetAllConta()
        {
            return Json(_contaService.GetAllConta());
        }
    }
}
