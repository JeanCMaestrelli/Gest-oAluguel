using AutoMapper;
using GestãoAluguel.DTO;
using GestãoAluguel.Repository.Interface;
using GestãoAluguel.Services.Interface;
using GestãoAluguel.ViewModel;

namespace GestãoAluguel.Services.Service
{
    public class FilialService : IFilialService
    {
        private readonly IFilialRepository _filialRepository;
        public readonly IMapper _mapper;

        public FilialService(IMapper mapper, IFilialRepository filialRepository)
        {
            _mapper = mapper;
            _filialRepository = filialRepository;
        }

        public ResponseDtoWithData<FilialViewModel> GetAllFilialByColigada(int codColigada)
        {
            var result = _filialRepository.GetAllFilialByColigada(codColigada);

            return new ResponseDtoWithData<FilialViewModel>
            {
                IsOk = result.IsOk,
                Data = _mapper.Map<List<FilialDto>, List<FilialViewModel>>(result.Data.ToList()),
                Error = result.Error
            };
        }
    }
}
