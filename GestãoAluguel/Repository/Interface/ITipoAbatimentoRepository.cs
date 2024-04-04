using GestãoAluguel.DTO;

namespace GestãoAluguel.Repository.Interface
{
    public interface ITipoAbatimentoRepository
    {
        public ResponseDtoWithData<TipoAbatimentoDto> GetTipoAbatimento();
        public ResponseDtoWithData<TipoAbatimentoDto> AddTipoAbatimento(TipoAbatimentoDto tipoAbatimento);
        public ResponseDtoWithData<TipoAbatimentoDto> DeleteTipoAbatimento(int idTipoAbatimento);
        public ResponseDtoWithData<TipoAbatimentoDto> UpdateTipoAbatimento(TipoAbatimentoDto tipoAbatimento);
        public ResponseDtoWithData<int> GetMaxCodDeducao();
    }
}
