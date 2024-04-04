using AutoMapper;
using GestãoAluguel.DTO;
using GestãoAluguel.Repository.Interface;
using GestãoAluguel.Services.Interface;
using GestãoAluguel.ViewModel;

namespace GestãoAluguel.Services.Service
{
    public class HistReajusteService : IHistReajusteService
    {
        private readonly IHistReajusteRepository _histReajusteRepository;
        private readonly IContratoRepository _contratoRepository;
        private readonly IFaixaFaturamentoRepository _faixaFaturamentoRepository;
        private readonly IHistReajusteFaixaRepository _histReajusteFaixaRepository;
        public readonly IMapper _mapper;

        public HistReajusteService(IMapper mapper, IHistReajusteRepository histReajusteRepository, IContratoRepository contratoRepository,
                                IFaixaFaturamentoRepository faixaFaturamentoRepository, IHistReajusteFaixaRepository histReajusteFaixaRepository)
        {
            _mapper = mapper;
            _histReajusteRepository = histReajusteRepository;
            _contratoRepository = contratoRepository;
            _faixaFaturamentoRepository = faixaFaturamentoRepository;
            _histReajusteFaixaRepository = histReajusteFaixaRepository;
        }

        public ResponseDtoWithData<ReajusteViewModel> GetAllReadjustByContract(int idContrato)
        {
            var result = _histReajusteRepository.GetHistReajuste(idContrato);

            return new ResponseDtoWithData<ReajusteViewModel>
            {
                IsOk = result.IsOk,
                Data = _mapper.Map<List<HistReajusteDto>, List<ReajusteViewModel>>(result.Data.ToList()),
                Error = result.Error
            };
        }

        public ResponseDtoWithData<HistReajusteFaixaViewModel> GetAllReadjustFaixaByContract(int idContrato, string histReadjuste)
        {
            var result = _histReajusteFaixaRepository.GetHistReajuste(idContrato);

            return new ResponseDtoWithData<HistReajusteFaixaViewModel>
            {
                IsOk = result.IsOk,
                Data = _mapper.Map<List<HistReajusteFaixaDto>, List<HistReajusteFaixaViewModel>>(result.Data.Where(x => x.DataReajuste == Convert.ToDateTime(histReadjuste)).ToList()),
                Error = result.Error
            };
        }

        public ResponseDto CreateNewReadjustToContract(ReajusteViewModel reajusteViewModel)
        {
            ResponseDto response = new ResponseDto()
            {
                IsOk = true,
            };

            //Busca contrato
            var contract = _contratoRepository.GetContrato().Data.Where(x => x.IdContrato == reajusteViewModel.IdContrato).FirstOrDefault();
            //Busca faixas de faturamento de contrato
            var faixaFaturamento = _faixaFaturamentoRepository.GetAllCFaixaFaturamento().Data.Where(x => x.IdContrato == reajusteViewModel.IdContrato).ToList();

            reajusteViewModel.ValorMinimo = contract.ValorMinimo;
            reajusteViewModel.ValorFixo = contract.ValorFixo;
            reajusteViewModel.CodColigada = contract.CodColigada;

            //Salva histórico do reajuste do contrato
            var retAddHistReajuste = _histReajusteRepository.AddHistReajuste(_mapper.Map<ReajusteViewModel, HistReajusteDto>(reajusteViewModel));
            if (!retAddHistReajuste.IsOk)
            {
                response.IsOk = false;
                response.Error = retAddHistReajuste.Error;

                return response;
            }

            //Salva histórico do reajuste da faixa de faturamento 
            if (faixaFaturamento.Count > 0)
            {
                foreach (var item in faixaFaturamento)
                {
                    HistReajusteFaixaViewModel histReajusteFaixa = new HistReajusteFaixaViewModel()
                    {
                        IdContrato = item.IdContrato,
                        CodColigada = item.CodColigada,
                        IdFaixa = item.IdFaixa,
                        Inicial = item.Inicial,
                        Final = item.Final,
                        Percentual = item.Percentual,
                        UsrAlteracao = item.UsrAlteracao,
                        UsrCriacao = item.UsrCriacao,
                        DataReajuste = reajusteViewModel.DataReajuste

                    };

                    var retAddHistFaixaReajuste = _histReajusteFaixaRepository.AddHistReajuste(_mapper.Map<HistReajusteFaixaViewModel, HistReajusteFaixaDto>(histReajusteFaixa));
                    if (!retAddHistFaixaReajuste.IsOk)
                    {
                        response.IsOk = false;
                        response.Error = retAddHistFaixaReajuste.Error;

                        return response;
                    }
                }
            }

            //Update valor contrato
            contract.ValorMinimo = reajusteViewModel.Percentual / 100 * contract.ValorMinimo + contract.ValorMinimo;
            contract.ValorFixo = reajusteViewModel.Percentual / 100 * contract.ValorFixo + contract.ValorFixo;

            var retUpdateContract = _contratoRepository.UpdateContrato(contract);
            if (!retAddHistReajuste.IsOk)
            {
                response.IsOk = false;
                response.Error = retUpdateContract.Error;

                return response;
            }

            //Update faixa faturamento
            if (faixaFaturamento.Count > 0)
            {
                foreach (var item in faixaFaturamento)
                {
                    item.Inicial = reajusteViewModel.Percentual / 100 * item.Inicial + item.Inicial;
                    item.Final = reajusteViewModel.Percentual / 100 * item.Final + item.Final;

                    var retUpdateFaixaFaturamento = _faixaFaturamentoRepository.UpdateFaixaFaturamento(item);
                    if (!retUpdateFaixaFaturamento.IsOk)
                    {
                        response.IsOk = false;
                        response.Error = retUpdateContract.Error;

                        return response;
                    }
                }
            }

            return response;
        }

        public ResponseDto DeleteReadjustment(ReajusteViewModel reajusteViewModel)
        {
            ResponseDto response = new ResponseDto()
            {
                IsOk = true,
            };

            //get contract
            var contract = _contratoRepository.GetContrato().Data.Where(x => x.IdContrato == reajusteViewModel.IdContrato).FirstOrDefault();

            if (contract == null)
            {
                response.IsOk = false;
                response.Error = "Erro ao retornar contrato/contrato não existe.";
                return response;
            }

            reajusteViewModel.CodColigada = contract.CodColigada;

            var result = _histReajusteRepository.DeleteHistReajuste(_mapper.Map<ReajusteViewModel, HistReajusteDto>(reajusteViewModel));

            if (!result.IsOk)
            {
                response.IsOk = false;
                response.Error = result.Error;
                return response;
            }

            return response;
        }
    }
}
