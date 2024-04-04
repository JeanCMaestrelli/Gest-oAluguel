using GestãoAluguel.DTO;

namespace GestãoAluguel.Repository.Interface
{
    public interface IUserRepository
    {
        public List<UserDto> GetUsers();
        public ResponseDto AddUser(UserDto user);
        public ResponseDto DeleteUser(string codUsuario);
        public ResponseDto UpdateUser(UserDto user);
    }
}
