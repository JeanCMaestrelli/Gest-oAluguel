using GestãoAluguel.DTO;

namespace GestãoAluguel.Repository.Interface
{
    public interface IOrigemContabilRepository
    {
        public ResponseDtoWithData<OrigemContabilDto> GetAllOrigemContabil();
        public ResponseDtoWithData<OrigemContabilDto> GetAllCOrigemContabil();
        public ResponseDtoWithData<OrigemContabilDto> AddOrigemContabil(OrigemContabilDto origemContabil);
        public ResponseDto UpdateOrigemContabil(OrigemContabilDto origemContabil);
        public ResponseDto DeleteOrigemContabil(OrigemContabilDto origemContabil);
    }
}
