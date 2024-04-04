using AutoMapper;
using GestãoAluguel.DTO;
using GestãoAluguel.Repository.Interface;
using GestãoAluguel.Services.Interface;
using GestãoAluguel.ViewModel;

namespace GestãoAluguel.Services.Service
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        public readonly IMapper _mapper;

        public UserService(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public List<UserViewModel> GetAllUsers()
        {
            return _mapper.Map<List<UserDto>, List<UserViewModel>>(_userRepository.GetUsers());

        }

        public ResponseDtoWithData<UserViewModel> GetUserLogin(LoginViewModel loginViewModel)
        {
            var user = _userRepository.GetUsers().Where(x => x.CODUSUARIO.Equals(loginViewModel.User) && x.SENHA.Equals(loginViewModel.Password)).FirstOrDefault();
            if (user == null)
            {
                return new ResponseDtoWithData<UserViewModel>()
                {
                    IsOk = false,
                };
            }

            List<UserViewModel> users = new List<UserViewModel>();
            users.Add(_mapper.Map<UserDto, UserViewModel>(user));

            return new ResponseDtoWithData<UserViewModel>()
            {
                IsOk = true,
                Data = users
            };
        }

        public ResponseDto AddUser(UserViewModel user)
        {
            return _userRepository.AddUser(_mapper.Map<UserViewModel, UserDto>(user));
        }

        public ResponseDto DeleteUser(string codUsuario)
        {
            return _userRepository.DeleteUser(codUsuario); ;
        }

        public UserViewModel GetUserById(string codUsuario)
        {
            var user = _userRepository.GetUsers().Where(x => x.CODUSUARIO.Equals(codUsuario)).FirstOrDefault();
            return _mapper.Map<UserDto, UserViewModel>(user);
        }

        public ResponseDto UpdateUser(UserViewModel user)
        {
            return _userRepository.UpdateUser(_mapper.Map<UserViewModel, UserDto>(user));
        }
    }
}
