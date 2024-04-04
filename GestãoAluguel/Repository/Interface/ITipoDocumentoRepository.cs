using GestãoAluguel.DTO;

namespace GestãoAluguel.Repository.Interface
{
    public interface ITipoDocumentoRepository
    {
        public ResponseDtoWithData<TipoDocumentoDto> GetAllTipoDocumento();
    }
}
