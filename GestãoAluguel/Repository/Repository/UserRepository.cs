using Dapper;
using GestãoAluguel.Context;
using GestãoAluguel.DTO;
using GestãoAluguel.Repository.Interface;
using Oracle.ManagedDataAccess.Client;

namespace GestãoAluguel.Repository.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly DapperContext _context;

        public UserRepository(DapperContext context)
        {
            _context = context;
        }

        public ResponseDto AddUser(UserDto user)
        {
            string query = @"INSERT INTO GUSUARIOS (CODUSUARIO, NOME, SENHA, ATIVO, EMAIL, OBS, CODPERFIL, DTCRIACAO, DTALTERACAO, ULTIMOLOGINVALIDO, ULTIMATENTATIVA)
                            values (:CODUSUARIO,:NOME,:SENHA,:ATIVO,:EMAIL,:OBS,:CODPERFIL,:DTCRIACAO,:DTALTERACAO,:ULTIMOLOGINVALIDO,:ULTIMATENTATIVA)";

            try
            {
                using (OracleConnection connection = _context.CreateConnection())
                using (OracleCommand command = new OracleCommand(query, connection))
                {
                    command.Parameters.Add("CODUSUARIO", user.CODUSUARIO);
                    command.Parameters.Add("NOME", user.NOME);
                    command.Parameters.Add("SENHA", "teste");
                    command.Parameters.Add("ATIVO", user.ATIVO.Equals("True") ? '1' : '2');
                    //command.Parameters.Add("ATIVO", user.ATIVO);
                    command.Parameters.Add("EMAIL", user.EMAIL);
                    command.Parameters.Add("OBS", user.OBS);
                    command.Parameters.Add("CODPERFIL", user.CODPERFIL);
                    command.Parameters.Add("DTCRIACAO", DateTime.Now);
                    command.Parameters.Add("DTALTERACAO", null);
                    command.Parameters.Add("ULTIMOLOGINVALIDO", null);
                    command.Parameters.Add("ULTIMATENTATIVA", null);
                    command.Connection.Open();
                    command.ExecuteNonQuery();
                    command.Connection.Close();
                }

                return new ResponseDto() { IsOk = true };
            }
            catch (Exception e)
            {
                return new ResponseDto() { IsOk = false, Error = string.Concat(e.Message, e.StackTrace) };
            }

        }

        public ResponseDto DeleteUser(string codUsuario)
        {
            string query = @"DELETE FROM GUSUARIOS WHERE CODUSUARIO = :CODUSUARIO";

            try
            {
                using (OracleConnection connection = _context.CreateConnection())
                using (OracleCommand command = new OracleCommand(query, connection))
                {
                    command.Parameters.Add("CODUSUARIO", codUsuario);
                    command.Connection.Open();
                    command.ExecuteNonQuery();
                    command.Connection.Close();
                }

                return new ResponseDto() { IsOk = true };
            }
            catch (Exception e)
            {
                return new ResponseDto() { IsOk = false, Error = string.Concat(e.Message, e.StackTrace) };
            }
        }

        public List<UserDto> GetUsers()
        {
            var query = "SELECT * FROM GUSUARIOS ORDER BY NOME";
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    OracleCommand cmd = new OracleCommand(query, connection);
                    connection.Open();
                    cmd.CommandText = query;
                    OracleDataReader dr = cmd.ExecuteReader();

                    var result = connection.Query<UserDto>(query);

                    connection.Close();

                    return result.ToList();
                }
            }
            catch (Exception ex)
            {
                throw ex.InnerException;
            }
        }

        public ResponseDto UpdateUser(UserDto user)
        {
            string query = @"UPDATE GUSUARIOS SET NOME = :nome, SENHA = :senha, ATIVO = :ativo, EMAIL = :email , OBS = :obs, CODPERFIL = :CODPERFIL, DTALTERACAO = SYSDATE
                            WHERE CODUSUARIO = '" + user.CODUSUARIO + "'";

            try
            {
                using (OracleConnection connection = _context.CreateConnection())
                using (OracleCommand command = new OracleCommand(query, connection))
                {
                    command.Parameters.Add("nome", user.NOME);
                    command.Parameters.Add("senha", user.SENHA);
                    command.Parameters.Add("ativo", user.ATIVO.Equals("True") ? '1' : '2');
                    command.Parameters.Add("email", user.EMAIL);
                    command.Parameters.Add("obs", user.OBS);
                    command.Parameters.Add("CODPERFIL", user.CODPERFIL);
                    command.Connection.Open();
                    command.ExecuteNonQuery();
                    command.Connection.Close();
                }

                return new ResponseDto() { IsOk = true };
            }
            catch (Exception e)
            {
                return new ResponseDto() { IsOk = false, Error = string.Concat(e.Message, e.StackTrace) };
            }
        }
    }
}
