using AutoMapper;
using GestãoAluguel.DTO;
using GestãoAluguel.Repository.Interface;
using GestãoAluguel.Services.Interface;
using GestãoAluguel.ViewModel;

namespace GestãoAluguel.Services.Service
{
    public class MoedaService : IMoedaService
    {
        private readonly IMoedaRepository _moedaRepository;
        public readonly IMapper _mapper;

        public MoedaService(IMapper mapper, IMoedaRepository moedaRepository)
        {
            _mapper = mapper;
            _moedaRepository = moedaRepository;
        }

        public ResponseDtoWithData<MoedaViewModel> GetAllMoeda()
        {
            var result = _moedaRepository.GetAllMoeda();

            return new ResponseDtoWithData<MoedaViewModel>
            {
                IsOk = result.IsOk,
                Data = _mapper.Map<List<MoedaDto>, List<MoedaViewModel>>(result.Data),
                Error = result.Error
            };
        }
    }
}
