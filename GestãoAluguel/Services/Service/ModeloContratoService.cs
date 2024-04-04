using AutoMapper;
using GestãoAluguel.DTO;
using GestãoAluguel.Repository.Interface;
using GestãoAluguel.Services.Interface;
using GestãoAluguel.ViewModel;

namespace GestãoAluguel.Services.Service
{
    public class ModeloContratoService : IModeloContratoService
    {
        private readonly IModeloContratoRepository _modeloContratoRepository;
        public readonly IMapper _mapper;

        public ModeloContratoService(IMapper mapper, IModeloContratoRepository modeloContratoRepository)
        {
            _mapper = mapper;
            _modeloContratoRepository = modeloContratoRepository;
        }

        public ResponseDtoWithData<ModeloContratoDto> AddContrato(ModeloContratoViewModel modeloContratoViewModel)
        {
            throw new NotImplementedException();
        }

        public ResponseDtoWithData<ModeloContratoViewModel> DeleteContrato(string modContrato)
        {
            var result = _modeloContratoRepository.DeleteContrato(modContrato);

            return new ResponseDtoWithData<ModeloContratoViewModel>
            {
                IsOk = result.IsOk ? true : false,
                Error = result.Error
            };
        }

        public ResponseDtoWithData<ModeloContratoViewModel> GetModeloContratos()
        {
            var result = _modeloContratoRepository.GetModeloContratos();

            return new ResponseDtoWithData<ModeloContratoViewModel>
            {
                IsOk = true,
                Data = _mapper.Map<List<ModeloContratoDto>, List<ModeloContratoViewModel>>(result.Data)
            };
        }

        public ResponseDtoWithData<ModeloContratoViewModel> UpdateContrato(ModeloContratoViewModel modeloContratoViewModel)
        {
            var result = _modeloContratoRepository.UpdateContrato(_mapper.Map<ModeloContratoViewModel, ModeloContratoDto>(modeloContratoViewModel));

            return new ResponseDtoWithData<ModeloContratoViewModel>
            {
                IsOk = result.IsOk ? true : false,
                Error = result.Error
            };
        }
    }
}
