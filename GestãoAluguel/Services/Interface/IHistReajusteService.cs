using GestãoAluguel.DTO;
using GestãoAluguel.ViewModel;

namespace GestãoAluguel.Services.Interface
{
    public interface IHistReajusteService
    {
        public ResponseDtoWithData<ReajusteViewModel> GetAllReadjustByContract(int idContrato);
        public ResponseDtoWithData<HistReajusteFaixaViewModel> GetAllReadjustFaixaByContract(int idContrato, string histReadjuste);
        public ResponseDto CreateNewReadjustToContract(ReajusteViewModel reajusteViewModel);
        public ResponseDto DeleteReadjustment(ReajusteViewModel reajusteViewModel);
    }
}
