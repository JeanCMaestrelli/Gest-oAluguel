using GestãoAluguel.Services.Interface;
using GestãoAluguel.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net;

namespace GestãoAluguel.Controllers.Sistema
{
    public class UsuarioController : Controller
    {
        private IUserService _userService;
        private IPerfilAcessoService _perfilAcessoService;

        public UsuarioController(IUserService userService, IPerfilAcessoService perfilAcessoService)
        {
            _userService = userService;
            _perfilAcessoService = perfilAcessoService;
        }

        public IActionResult Index()
        {
            ViewBag.ListaPerfis = _perfilAcessoService.GetPerfil().ConvertAll(a =>
            {
                return new SelectListItem()
                {
                    Text = a.DESCRICAO.ToString(),
                    Value = a.CODPERFIL.ToString(),
                    Selected = false
                };
            });
            var users = _userService.GetAllUsers();
            return View(users);
        }

        [HttpPost]
        public IActionResult NewUser([FromBody]UserViewModel userViewModel)
        {
            var response = _userService.AddUser(userViewModel);

            if (!response.IsOk)
            {
                return StatusCode((int)HttpStatusCode.BadRequest, response);
            }

            return Ok();
        }

        [HttpGet]
        public IActionResult GetAllUser()
        {
            return Json(_userService.GetAllUsers());
        }

        [HttpGet]
        public IActionResult GetAllPerfil()
        {
            var lstPerfil = _perfilAcessoService.GetPerfil().ConvertAll(a =>
            {
                return new SelectListItem()
                {
                    Text = a.DESCRICAO.ToString(),
                    Value = a.CODPERFIL.ToString()
                };
            });
            return Json(lstPerfil);
        }

        [HttpDelete]
        public IActionResult DeleteUser(string codUsuario)
        {
            var response = _userService.DeleteUser(codUsuario);

            if (!response.IsOk)
            {
                return StatusCode((int)HttpStatusCode.BadRequest, response);
            }

            return Ok();
        }

        [HttpGet]
        public IActionResult GetUserById(string codUsuario)
        {
            var response = _userService.GetUserById(codUsuario);

            if (response == null)
            {
                return StatusCode((int)HttpStatusCode.BadRequest, response);
            }

            return Json(response);
        }

        [HttpPost]
        public IActionResult UpdateUser([FromBody] UserViewModel userViewModel)
        {
            var response = _userService.UpdateUser(userViewModel);

            if (!response.IsOk)
            {
                return StatusCode((int)HttpStatusCode.BadRequest, response);
            }

            return Ok();
        }

        [HttpGet]
        public IActionResult LoginUser(string user, string password)
        {
            var loginViewModel = new LoginViewModel
            {
                User = user,
                Password = password
            };

            var response = _userService.GetUserLogin(loginViewModel);

            return Json(response);
        }
    }
}
