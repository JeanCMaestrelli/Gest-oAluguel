using AutoMapper;
using GestãoAluguel.DTO;
using GestãoAluguel.Repository.Interface;
using GestãoAluguel.Services.Interface;
using GestãoAluguel.ViewModel;

namespace GestãoAluguel.Services.Service
{
    public class TipoDocumentoService : ITipoDocumentoService
    {
        private readonly ITipoDocumentoRepository _tipoDocumentoRepository;
        public readonly IMapper _mapper;

        public TipoDocumentoService(IMapper mapper, ITipoDocumentoRepository tipoDocumentoRepository)
        {
            _mapper = mapper;
            _tipoDocumentoRepository = tipoDocumentoRepository;
        }

        public ResponseDtoWithData<TipoDocumentoViewModel> GetAllTipoDocumento(string codColigada)
        {
            var result = _tipoDocumentoRepository.GetAllTipoDocumento();

            return new ResponseDtoWithData<TipoDocumentoViewModel>
            {
                IsOk = result.IsOk,
                Data = _mapper.Map<List<TipoDocumentoDto>, List<TipoDocumentoViewModel>>(result.Data.Where(x => x.CodColigada.Equals(codColigada)).ToList()),
                Error = result.Error
            };
        }
    }
}
