using GestãoAluguel.DTO;

namespace GestãoAluguel.Repository.Interface
{
    public interface IModeloContratoRepository
    {
        public ResponseDtoWithData<ModeloContratoDto> GetModeloContratos();
        public ResponseDtoWithData<ModeloContratoDto> AddContrato(ModeloContratoDto contrato);
        public ResponseDtoWithData<ModeloContratoDto> DeleteContrato(string idContrato);
        public ResponseDtoWithData<ModeloContratoDto> UpdateContrato(ModeloContratoDto contrato);
    }
}
