using AutoMapper;
using GestãoAluguel.DTO;
using GestãoAluguel.Repository.Interface;
using GestãoAluguel.Services.Interface;
using GestãoAluguel.ViewModel;

namespace GestãoAluguel.Services.Service
{
    public class ColigadaService : IColigadaService
    {
        private readonly IColigadaRepository _coligadaRepository;
        public readonly IMapper _mapper;

        public ColigadaService(IMapper mapper, IColigadaRepository coligadaRepository)
        {
            _mapper = mapper;
            _coligadaRepository = coligadaRepository;
        }

        public ResponseDtoWithData<ColigadaViewModel> GetAllColigada()
        {
            var result = _coligadaRepository.GetAllColigada();

            return new ResponseDtoWithData<ColigadaViewModel>
            {
                IsOk = result.IsOk,
                Data = _mapper.Map<List<ColigadaDto>, List<ColigadaViewModel>>(result.Data),
                Error = result.Error
            };
        }
    }
}
