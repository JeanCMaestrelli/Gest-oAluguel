using AutoMapper;
using GestãoAluguel.DTO;
using GestãoAluguel.Repository.Interface;
using GestãoAluguel.Services.Interface;
using GestãoAluguel.ViewModel;

namespace GestãoAluguel.Services.Service
{
    public class PerfilAcessoService : IPerfilAcessoService
    {
        private readonly IPerfilRepository _perfilRepository;
        public readonly IMapper _mapper;

        public PerfilAcessoService(IPerfilRepository perfilRepository, IMapper mapper)
        {
            _perfilRepository = perfilRepository;
            _mapper = mapper;
        }

        public List<PerfilViewModel> GetPerfil()
        {
            return _mapper.Map<List<PerfilDto>, List<PerfilViewModel>>(_perfilRepository.GetPerfil());
        }
    }
}
