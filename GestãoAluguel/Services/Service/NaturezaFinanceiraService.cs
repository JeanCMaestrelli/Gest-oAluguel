using AutoMapper;
using GestãoAluguel.DTO;
using GestãoAluguel.Repository.Interface;
using GestãoAluguel.Services.Interface;
using GestãoAluguel.ViewModel;

namespace GestãoAluguel.Services.Service
{
    public class NaturezaFinanceiraService : INaturezaFinanceiraService
    {
        private readonly INaturezaFinanceiraRepository _naturezaFinanceiraRepository;
        public readonly IMapper _mapper;

        public NaturezaFinanceiraService(IMapper mapper, INaturezaFinanceiraRepository naturezaFinanceiraRepository)
        {
            _mapper = mapper;
            _naturezaFinanceiraRepository = naturezaFinanceiraRepository;
        }

        public ResponseDtoWithData<NaturezaFinanceiraViewModel> GetAllNaturezaFinanceira()
        {
            var result = _naturezaFinanceiraRepository.GetAllNaturezaFinanceira();

            return new ResponseDtoWithData<NaturezaFinanceiraViewModel>
            {
                IsOk = result.IsOk,
                Data = _mapper.Map<List<NaturezaFinanceiraDto>, List<NaturezaFinanceiraViewModel>>(result.Data),
                Error = result.Error
            };
        }
    }
}
