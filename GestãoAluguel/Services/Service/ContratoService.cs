using AutoMapper;
using GestãoAluguel.DTO;
using GestãoAluguel.Enums;
using GestãoAluguel.Repository.Interface;
using GestãoAluguel.Services.Interface;
using GestãoAluguel.ViewModel;

namespace GestãoAluguel.Services.Service
{
    public class ContratoService : IContratoService
    {
        public readonly IMapper _mapper;
        private IContratoRepository _contratoRepository;
        private ILocadorRepository _locadorRepository;
        private IFaixaFaturamentoRepository _faixaFaturamentoRepository;
        private IOrigemContabilRepository _origemContabilRepository;
        private IValoresAdicionaisRepository _valoresAdicionaisRepository;

        public ContratoService(IMapper mapper, IContratoRepository contratoRepository, ILocadorRepository locadorRepository,
            IFaixaFaturamentoRepository faixaFaturamento, IOrigemContabilRepository origemContabilRepository, IValoresAdicionaisRepository valoresAdicionaisRepository)
        {
            _mapper = mapper;
            _contratoRepository = contratoRepository;
            _locadorRepository = locadorRepository;
            _faixaFaturamentoRepository = faixaFaturamento;
            _origemContabilRepository = origemContabilRepository;
            _valoresAdicionaisRepository = valoresAdicionaisRepository;
        }

        public ResponseDto AddContrato(ContratoViewModel contratoViewModel)
        {
            ResponseDto response = new ResponseDto();
            var result = _contratoRepository.AddContrato(_mapper.Map<ContratoViewModel, ContratoDto>(contratoViewModel));
            if (!result.IsOk)
            {
                response.IsOk = false;
                response.Error = result.Error;
            }
            var idContrato = Convert.ToInt64(GetMaxIdContract().Data.FirstOrDefault());

            //salvar lista de locadores
            if (contratoViewModel.LstLocador.Count() > 0)
            {
                foreach (var locador in contratoViewModel.LstLocador)
                {
                    var locadorToAdd = _mapper.Map<LocadorViewModel, LocadorDto>(locador);
                    locadorToAdd.IdContrato = idContrato;
                    locadorToAdd.CodColigada = contratoViewModel.CodColigada;
                    var resultLocador = _locadorRepository.AddLocador(locadorToAdd);
                    if (!resultLocador.IsOk)
                    {
                        response.IsOk = false;
                        response.Error = resultLocador.Error;
                    }
                }
            }

            //salvar faixa de faturamento
            if (contratoViewModel.LstFaixaFaturamento.Count() > 0)
            {
                var cont = 1;
                foreach (var faixaFaturamento in contratoViewModel.LstFaixaFaturamento)
                {
                    var faixaFaturamentoToAdd = _mapper.Map<FaixaFaturamentoViewModel, FaixaFaturamentoDto>(faixaFaturamento);
                    faixaFaturamentoToAdd.IdContrato = idContrato;
                    faixaFaturamentoToAdd.CodColigada = contratoViewModel.CodColigada;
                    faixaFaturamentoToAdd.IdFaixa = cont;
                    cont++;

                    var resultFaixaFaturamento = _faixaFaturamentoRepository.AddFaixaFaturamento(faixaFaturamentoToAdd);
                    if (!resultFaixaFaturamento.IsOk)
                    {
                        response.IsOk = false;
                        response.Error = resultFaixaFaturamento.Error;
                    }
                }
            }

            //salvar Receita/CustoOperacional
            if (contratoViewModel.LstReceita.Count() > 0)
            {
                foreach (var receita in contratoViewModel.LstReceita)
                {
                    var receitaToAdd = _mapper.Map<OrigemContabilViewModel, OrigemContabilDto>(receita);
                    receitaToAdd.Tipo = (int)TipoOrigemContabilEnum.Receita;
                    receitaToAdd.CodColigada = contratoViewModel.CodColigada;
                    receitaToAdd.IdContrato = idContrato;

                    var resultReceita = _origemContabilRepository.AddOrigemContabil(receitaToAdd);
                    if (!resultReceita.IsOk)
                    {
                        response.IsOk = false;
                        response.Error = resultReceita.Error;
                    }
                }
            }

            if (contratoViewModel.LstCustoOperacional.Count() > 0)
            {
                foreach (var custoOperacional in contratoViewModel.LstCustoOperacional)
                {
                    var receitaToAdd = _mapper.Map<OrigemContabilViewModel, OrigemContabilDto>(custoOperacional);
                    receitaToAdd.Tipo = (int)TipoOrigemContabilEnum.CustoOperacional;
                    receitaToAdd.CodColigada = contratoViewModel.CodColigada;
                    receitaToAdd.IdContrato = idContrato;

                    var resultCustoOperacional = _origemContabilRepository.AddOrigemContabil(receitaToAdd);
                    if (!resultCustoOperacional.IsOk)
                    {
                        response.IsOk = false;
                        response.Error = resultCustoOperacional.Error;
                    }
                }
            }

            //salvar deduções acréscimos.
            if (contratoViewModel.LstTipoAbatimento.Count() > 0)
            {
                foreach (var tipoAbatimento in contratoViewModel.LstTipoAbatimento)
                {
                    var tipoAbatimentoToAdd = _mapper.Map<ValoresAdicionaisViewModel, ValoresAdicionaisDto>(tipoAbatimento);
                    tipoAbatimentoToAdd.IdContrato = idContrato;
                    tipoAbatimentoToAdd.CodColigada = contratoViewModel.CodColigada;

                    var resultValoresAdicionais = _valoresAdicionaisRepository.AddValoresAdicionais(tipoAbatimentoToAdd);
                    if (!resultValoresAdicionais.IsOk)
                    {
                        response.IsOk = false;
                        response.Error = resultValoresAdicionais.Error;
                    }
                }
            }

            response.IsOk = true;
            return response;
        }

        public ResponseDtoWithData<ContratoViewModel> DeleteContrato(string codUsuario)
        {
            throw new NotImplementedException();
        }

        public ResponseDtoWithData<ContratoViewModel> GetContrato(int idContrato)
        {
            var result = _contratoRepository.GetContrato();

            return new ResponseDtoWithData<ContratoViewModel>
            {
                IsOk = result.IsOk,
                Data = _mapper.Map<List<ContratoDto>, List<ContratoViewModel>>(result.Data),
                Error = result.Error
            };
        }

        public ResponseDtoWithData<CLocadorViewModel> GetLocadorContrato(int idContrato)
        {
            var result = _locadorRepository.GetAllCLocador();

            return new ResponseDtoWithData<CLocadorViewModel>
            {
                IsOk = result.IsOk,
                Data = _mapper.Map<List<CLocadorDto>, List<CLocadorViewModel>>(result.Data.Where(x => x.IdContrato == idContrato).ToList()),
                Error = result.Error
            };
        }

        public ResponseDtoWithData<FaixaFaturamentoViewModel> GetFaixaFaturamentoContrato(int idContrato)
        {
            var result = _faixaFaturamentoRepository.GetAllCFaixaFaturamento();

            return new ResponseDtoWithData<FaixaFaturamentoViewModel>
            {
                IsOk = result.IsOk,
                Data = _mapper.Map<List<FaixaFaturamentoDto>, List<FaixaFaturamentoViewModel>>(result.Data.Where(x => x.IdContrato == idContrato).ToList()),
                Error = result.Error
            };
        }

        public ResponseDtoWithData<int> GetMaxIdContract()
        {
            return _contratoRepository.GetMaxIdContract();
        }

        public ResponseDto UpdateContrato(ContratoViewModel contratoViewModel)
        {
            ResponseDto response = new ResponseDto()
            {
                IsOk = true
            };
            var ContratoDto = _mapper.Map<ContratoViewModel, ContratoDto>(contratoViewModel);
            var result = _contratoRepository.UpdateContrato(ContratoDto);
            if (!result.IsOk)
            {
                response.IsOk = false;
                response.Error = result.Error;
            }
            var idContrato = contratoViewModel.IdContrato;

            //############ salvar lista de locadores ###############
            if (contratoViewModel.LstLocador.Count() > 0)
            {
                //Remover todos os Locadores 
                var removeLocador = _locadorRepository.DeleteLocador(Convert.ToInt32(idContrato));
                if (!removeLocador.IsOk)
                {
                    response.IsOk = false;
                    response.Error = removeLocador.Error;
                }

                //Incluir locadores novamente
                foreach (var locador in contratoViewModel.LstLocador)
                {                   
                    var locadorToAdd = _mapper.Map<LocadorViewModel, LocadorDto>(locador);
                    locadorToAdd.IdContrato = idContrato;

                    var resultLocador = _locadorRepository.AddLocador(locadorToAdd);

                    if (!resultLocador.IsOk)
                    {
                        response.IsOk = false;
                        response.Error = resultLocador.Error;
                    }
                }
            }
            //############ Fim salvar lista de locadores ###############

            //############ salvar faixa de faturamento ###############
            if (contratoViewModel.LstFaixaFaturamento.Count() > 0)
            {
                var cont = 1;
                foreach (var faixaFaturamento in contratoViewModel.LstFaixaFaturamento)
                {
                    var faixaFaturamentoToAdd = _mapper.Map<FaixaFaturamentoViewModel, FaixaFaturamentoDto>(faixaFaturamento);
                    faixaFaturamentoToAdd.IdContrato = idContrato;
                    faixaFaturamentoToAdd.CodColigada = contratoViewModel.CodColigada;
                    faixaFaturamentoToAdd.IdFaixa = cont;
                    cont++;

                    var resultFaixaFaturamento = _faixaFaturamentoRepository.DeleteFaixaFaturamento(faixaFaturamentoToAdd);
                    if (!resultFaixaFaturamento.IsOk)
                    {
                        response.IsOk = false;
                        response.Error = resultFaixaFaturamento.Error;
                    }
                }

                cont = 1;
                foreach (var faixaFaturamento in contratoViewModel.LstFaixaFaturamento)
                {
                    var faixaFaturamentoToAdd = _mapper.Map<FaixaFaturamentoViewModel, FaixaFaturamentoDto>(faixaFaturamento);
                    faixaFaturamentoToAdd.IdContrato = idContrato;
                    faixaFaturamentoToAdd.CodColigada = contratoViewModel.CodColigada;
                    faixaFaturamentoToAdd.IdFaixa = cont;
                    cont++;

                    var resultFaixaFaturamento = _faixaFaturamentoRepository.AddFaixaFaturamento(faixaFaturamentoToAdd);
                    if (!resultFaixaFaturamento.IsOk)
                    {
                        response.IsOk = false;
                        response.Error = resultFaixaFaturamento.Error;
                    }
                }
            }
            //############ fim salvar faixa de faturamento ###############

            //############ salvar Receita ###############
            if (contratoViewModel.LstReceita.Count() > 0)
            {
                foreach (var receita in contratoViewModel.LstReceita)
                {
                    var receitaToAdd = _mapper.Map<OrigemContabilViewModel, OrigemContabilDto>(receita);
                    receitaToAdd.Tipo = (int)TipoOrigemContabilEnum.Receita;
                    receitaToAdd.CodColigada = contratoViewModel.CodColigada;
                    receitaToAdd.IdContrato = idContrato;
                    receitaToAdd.CodColConta = contratoViewModel.CodColigada.ToString();

                    var resultReceita = _origemContabilRepository.DeleteOrigemContabil(receitaToAdd);
                    if (!resultReceita.IsOk)
                    {
                        response.IsOk = false;
                        response.Error = resultReceita.Error;
                    }
                }

                foreach (var receita in contratoViewModel.LstReceita)
                {
                    var receitaToAdd = _mapper.Map<OrigemContabilViewModel, OrigemContabilDto>(receita);
                    receitaToAdd.Tipo = (int)TipoOrigemContabilEnum.Receita;
                    receitaToAdd.CodColigada = contratoViewModel.CodColigada;
                    receitaToAdd.IdContrato = idContrato;
                    receitaToAdd.CodColConta = contratoViewModel.CodColigada.ToString();

                    var resultReceita = _origemContabilRepository.AddOrigemContabil(receitaToAdd);
                    if (!resultReceita.IsOk)
                    {
                        response.IsOk = false;
                        response.Error = resultReceita.Error;
                    }

                }

            }
            //############ Fim salvar Receita ###############


            //############ CustoOperacional ###############
            if (contratoViewModel.LstCustoOperacional.Count() > 0)
            {
                foreach (var custoOperacional in contratoViewModel.LstCustoOperacional)
                {
                    var receitaToAdd = _mapper.Map<OrigemContabilViewModel, OrigemContabilDto>(custoOperacional);
                    receitaToAdd.Tipo = (int)TipoOrigemContabilEnum.CustoOperacional;
                    receitaToAdd.CodColigada = contratoViewModel.CodColigada;
                    receitaToAdd.IdContrato = idContrato;
                    receitaToAdd.CodColConta = contratoViewModel.CodColigada.ToString();

                    var resultCustoOperacional = _origemContabilRepository.DeleteOrigemContabil(receitaToAdd);
                    if (!resultCustoOperacional.IsOk)
                    {
                        response.IsOk = false;
                        response.Error = resultCustoOperacional.Error;
                    }
                }

                foreach (var custoOperacional in contratoViewModel.LstCustoOperacional)
                {
                    var receitaToAdd = _mapper.Map<OrigemContabilViewModel, OrigemContabilDto>(custoOperacional);
                    receitaToAdd.Tipo = (int)TipoOrigemContabilEnum.CustoOperacional;
                    receitaToAdd.CodColigada = contratoViewModel.CodColigada;
                    receitaToAdd.IdContrato = idContrato;
                    receitaToAdd.CodColConta = contratoViewModel.CodColigada.ToString();

                    var resultCustoOperacional = _origemContabilRepository.AddOrigemContabil(receitaToAdd);
                    if (!resultCustoOperacional.IsOk)
                    {
                        response.IsOk = false;
                        response.Error = resultCustoOperacional.Error;
                    }
                }
            }
            //############ fim CustoOperacional ###############



            //############ salvar deduções acréscimos ###############
            if (contratoViewModel.LstTipoAbatimento.Count() > 0)
            {
                foreach (var tipoAbatimento in contratoViewModel.LstTipoAbatimento)
                {
                    var tipoAbatimentoToAdd = _mapper.Map<ValoresAdicionaisViewModel, ValoresAdicionaisDto>(tipoAbatimento);
                    tipoAbatimentoToAdd.IdContrato = idContrato;
                    tipoAbatimentoToAdd.CodColigada = contratoViewModel.CodColigada;

                    var resultValoresAdicionais = _valoresAdicionaisRepository.UpdateValoresAdicionais(tipoAbatimentoToAdd);
                    if (!resultValoresAdicionais.IsOk)
                    {
                        response.IsOk = false;
                        response.Error = resultValoresAdicionais.Error;
                    }
                }
            }

            //############ fim salvar deduções acréscimos ###############

            return response;
        }

        public ResponseDtoWithData<ValoresAdicionaisViewModel> GetValoresAdicionaisContrato(int idContrato)
        {
            var result = _valoresAdicionaisRepository.GetAllCValoresAdicionais();

            return new ResponseDtoWithData<ValoresAdicionaisViewModel>
            {
                IsOk = result.IsOk,
                Data = _mapper.Map<List<ValoresAdicionaisDto>, List<ValoresAdicionaisViewModel>>(result.Data.Where(x => x.IdContrato == idContrato).ToList()),
                Error = result.Error
            };
        }

        public ResponseDtoWithData<OrigemContabilViewModel> GetOrigemContabilContrato(int idContrato)
        {
            var result = _origemContabilRepository.GetAllCOrigemContabil();

            return new ResponseDtoWithData<OrigemContabilViewModel>
            {
                IsOk = result.IsOk,
                Data = _mapper.Map<List<OrigemContabilDto>, List<OrigemContabilViewModel>>(result.Data.Where(x => x.IdContrato == idContrato).ToList()),
                Error = result.Error
            };
        }
    }
}
