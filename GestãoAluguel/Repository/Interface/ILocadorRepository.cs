using GestãoAluguel.DTO;

namespace GestãoAluguel.Repository.Interface
{
    public interface ILocadorRepository
    {
        public ResponseDtoWithData<LocadorDto> GetAllLocador();
        public ResponseDtoWithData<CLocadorDto> GetAllCLocador();
        public ResponseDto AddLocador(LocadorDto locador);
        public ResponseDto UpdateLocador(LocadorDto locador);
        public ResponseDto DeleteLocador(int idContrato);
    }
}
