namespace GestãoAluguel.ViewModel
{
    public class UserViewModel
    {
        public string CODUSUARIO { get; set; }
        public string NOME { get; set; }
        public string SENHA { get; set; }
        public bool ATIVO { get; set; }
        public string EMAIL { get; set; }
        public string OBS { get; set; }
        public string CODPERFIL { get; set; }
        public DateTime DTCRIACAO { get; set; }
        public DateTime DTALTERACAO { get; set; }
        public DateTime ULTIMOLOGINVALIDO { get; set; }
        public DateTime ULTIMATENTATIVA { get; set; }
    }
}
