using AutoMapper;
using GestãoAluguel.DTO;
using GestãoAluguel.Repository.Interface;
using GestãoAluguel.Services.Interface;
using GestãoAluguel.ViewModel;

namespace GestãoAluguel.Services.Service
{
    public class UnidadeService : IUnidadeService
    {
        private readonly IUnidadeRepository _unidadeRepository;
        public readonly IMapper _mapper;

        public UnidadeService(IMapper mapper, IUnidadeRepository unidadeRepository)
        {
            _mapper = mapper;
            _unidadeRepository = unidadeRepository;
        }

        public ResponseDtoWithData<UnidadeViewModel> GetAllUnidade(string codColigada)
        {
            var result = _unidadeRepository.GetAllUnidade();

            return new ResponseDtoWithData<UnidadeViewModel>
            {
                IsOk = result.IsOk,
                Data = _mapper.Map<List<UnidadeDto>, List<UnidadeViewModel>>(result.Data.Where(x => x.CodColigada.Equals(codColigada)).ToList()),
                Error = result.Error
            };
        }
    }
}
