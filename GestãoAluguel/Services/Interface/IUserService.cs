using GestãoAluguel.DTO;
using GestãoAluguel.ViewModel;

namespace GestãoAluguel.Services.Interface
{
    public interface IUserService
    {
        public ResponseDtoWithData<UserViewModel> GetUserLogin(LoginViewModel loginViewModel);
        public List<UserViewModel> GetAllUsers();
        public ResponseDto AddUser(UserViewModel user);
        public ResponseDto DeleteUser(string codUsuario);

        public UserViewModel GetUserById(string codUsuario);

        public ResponseDto UpdateUser(UserViewModel user);
    }
}
