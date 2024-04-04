using GestãoAluguel.DTO;
using GestãoAluguel.ViewModel;

namespace GestãoAluguel.Services.Interface
{
    public interface IPerfilAcessoService
    {
        public List<PerfilViewModel> GetPerfil();
    }
}
