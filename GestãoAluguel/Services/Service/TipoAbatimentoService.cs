using AutoMapper;
using GestãoAluguel.DTO;
using GestãoAluguel.Repository.Interface;
using GestãoAluguel.Services.Interface;
using GestãoAluguel.ViewModel;

namespace GestãoAluguel.Services.Service
{
    public class TipoAbatimentoService : ITipoAbatimentoService
    {
        private readonly ITipoAbatimentoRepository _tipoAbatimentoRepository;
        public readonly IMapper _mapper;

        public TipoAbatimentoService(IMapper mapper, ITipoAbatimentoRepository tipoAbatimentoRepository)
        {
            _mapper = mapper;
            _tipoAbatimentoRepository = tipoAbatimentoRepository;
        }

        public ResponseDtoWithData<TipoAbatimentoViewModel> GetTipoAbatimento(int codDeducao)
        {
            var result = _tipoAbatimentoRepository.GetTipoAbatimento();

            if (codDeducao > 0)
                result.Data = result.Data.Where(x => x.CodDeducao == codDeducao).ToList();

            return new ResponseDtoWithData<TipoAbatimentoViewModel>
            {
                IsOk = result.IsOk ? true : false,
                Data = _mapper.Map<List<TipoAbatimentoDto>, List<TipoAbatimentoViewModel>>(result.Data.OrderBy(x => x.CodDeducao).ToList()),
                Error = result.Error
            };
        }

        public ResponseDtoWithData<TipoAbatimentoViewModel> AddTipoAbatimento(TipoAbatimentoViewModel tipoAbatimento)
        {
            var result = _tipoAbatimentoRepository.AddTipoAbatimento(_mapper.Map<TipoAbatimentoViewModel, TipoAbatimentoDto>(tipoAbatimento));

            return new ResponseDtoWithData<TipoAbatimentoViewModel>
            {
                IsOk = result.IsOk ? true : false,
                Error = result.Error
            };
        }

        public ResponseDtoWithData<TipoAbatimentoViewModel> DeleteTipoAbatimento(int idTipoAbatimento)
        {
            var result = _tipoAbatimentoRepository.DeleteTipoAbatimento(idTipoAbatimento);

            return new ResponseDtoWithData<TipoAbatimentoViewModel>
            {
                IsOk = result.IsOk ? true : false,
                Error = result.Error
            };
        }

        public ResponseDtoWithData<TipoAbatimentoViewModel> UpdateTipoAbatimento(TipoAbatimentoViewModel tipoAbatimento)
        {
            var result = _tipoAbatimentoRepository.UpdateTipoAbatimento(_mapper.Map<TipoAbatimentoViewModel, TipoAbatimentoDto>(tipoAbatimento));

            return new ResponseDtoWithData<TipoAbatimentoViewModel>
            {
                IsOk = result.IsOk ? true : false,
                Error = result.Error
            };
        }

        public ResponseDtoWithData<int> GetMaxCodDeducao()
        {
            var result = _tipoAbatimentoRepository.GetMaxCodDeducao();

            return new ResponseDtoWithData<int>
            {
                IsOk = result.IsOk ? true : false,
                Data = result.Data,
                Error = result.Error
            };
        }
    }
}
