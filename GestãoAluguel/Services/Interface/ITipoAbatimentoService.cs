using GestãoAluguel.DTO;
using GestãoAluguel.ViewModel;

namespace GestãoAluguel.Services.Interface
{
    public interface ITipoAbatimentoService
    {
        public ResponseDtoWithData<TipoAbatimentoViewModel> GetTipoAbatimento(int codDeducao);
        public ResponseDtoWithData<TipoAbatimentoViewModel> AddTipoAbatimento(TipoAbatimentoViewModel tipoAbatimento);
        public ResponseDtoWithData<TipoAbatimentoViewModel> DeleteTipoAbatimento(int idTipoAbatimento);
        public ResponseDtoWithData<TipoAbatimentoViewModel> UpdateTipoAbatimento(TipoAbatimentoViewModel tipoAbatimento);
        public ResponseDtoWithData<int> GetMaxCodDeducao();
    }
}
