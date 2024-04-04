using AutoMapper;
using GestãoAluguel.DTO;
using GestãoAluguel.Repository.Interface;
using GestãoAluguel.Services.Interface;
using GestãoAluguel.ViewModel;

namespace GestãoAluguel.Services.Service
{
    public class LocadorService : ILocadorService
    {
        private readonly ILocadorRepository _locadorRepository;
        public readonly IMapper _mapper;

        public LocadorService(IMapper mapper, ILocadorRepository locadorRepository)
        {
            _mapper = mapper;
            _locadorRepository = locadorRepository;
        }

        public ResponseDtoWithData<LocadorViewModel> GetAllLocador()
        {
            var result = _locadorRepository.GetAllLocador();

            return new ResponseDtoWithData<LocadorViewModel>
            {
                IsOk = result.IsOk,
                Data = _mapper.Map<List<LocadorDto>, List<LocadorViewModel>>(result.Data.ToList()),
                Error = result.Error
            };
        }
    }
}
