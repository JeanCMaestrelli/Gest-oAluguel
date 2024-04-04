using GestãoAluguel.DTO;
using GestãoAluguel.ViewModel;

namespace GestãoAluguel.Services.Interface
{
    public interface ITipoDocumentoService
    {
        public ResponseDtoWithData<TipoDocumentoViewModel> GetAllTipoDocumento(string codColigada);
    }
}
