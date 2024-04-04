using AutoMapper;
using GestãoAluguel.DTO;
using GestãoAluguel.Repository.Interface;
using GestãoAluguel.Services.Interface;
using GestãoAluguel.ViewModel;

namespace GestãoAluguel.Services.Service
{
    public class ContaService : IContaService
    {
        private readonly IContaRepository _contaRepository;
        public readonly IMapper _mapper;

        public ContaService(IMapper mapper, IContaRepository contaRepository)
        {
            _mapper = mapper;
            _contaRepository = contaRepository;
        }

        public ResponseDtoWithData<ContaViewModel> GetAllConta()
        {
            var result = _contaRepository.GetAllContas();

            return new ResponseDtoWithData<ContaViewModel>
            {
                IsOk = result.IsOk,
                Data = _mapper.Map<List<ContaDto>, List<ContaViewModel>>(result.Data.ToList()),
                Error = result.Error
            };
        }
    }
}
