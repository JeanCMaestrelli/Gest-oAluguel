using Dapper;
using GestãoAluguel.Context;
using GestãoAluguel.DTO;
using GestãoAluguel.Repository.Interface;
using Oracle.ManagedDataAccess.Client;

namespace GestãoAluguel.Repository.Repository
{
    public class TipoAbatimentoRepository : ITipoAbatimentoRepository
    {
        private readonly DapperContext _context;

        public TipoAbatimentoRepository(DapperContext context)
        {
            _context = context;
        }

        public ResponseDtoWithData<TipoAbatimentoDto> AddTipoAbatimento(TipoAbatimentoDto tipoAbatimento)
        {
            string query = @"INSERT INTO GTIPODEDUCAO VALUES (:codDeducao, :descricao, :tipoDedAcre, :obs, SYSDATE, null, :usrCriacao, null)";

            try
            {
                using (OracleConnection connection = _context.CreateConnection())
                using (OracleCommand command = new OracleCommand(query, connection))
                {
                    command.Parameters.Add("codDeducao", tipoAbatimento.CodDeducao);
                    command.Parameters.Add("descricao", tipoAbatimento.Descricao); ;
                    command.Parameters.Add("tipoDedAcre", tipoAbatimento.TipoDedAcre);
                    command.Parameters.Add("obs", tipoAbatimento.Obs);
                    command.Parameters.Add("usrCriacao", "");
                    command.Connection.Open();
                    command.ExecuteNonQuery();
                    command.Connection.Close();
                }

                return new ResponseDtoWithData<TipoAbatimentoDto>()
                {
                    IsOk = true
                };
            }
            catch (Exception e)
            {
                return new ResponseDtoWithData<TipoAbatimentoDto>()
                {
                    IsOk = false,
                    Error = string.Concat(e.Message, e.StackTrace)
                };
            }
        }

        public ResponseDtoWithData<TipoAbatimentoDto> DeleteTipoAbatimento(int idTipoAbatimento)
        {
            string query = @"DELETE FROM GTIPODEDUCAO WHERE CODDEDUCAO = :codDeducao";

            try
            {
                using (OracleConnection connection = _context.CreateConnection())
                using (OracleCommand command = new OracleCommand(query, connection))
                {
                    command.Parameters.Add("codDeducao", idTipoAbatimento);
                    command.Connection.Open();
                    command.ExecuteNonQuery();
                    command.Connection.Close();
                }

                return new ResponseDtoWithData<TipoAbatimentoDto>() { IsOk = true };
            }
            catch (Exception e)
            {
                return new ResponseDtoWithData<TipoAbatimentoDto>()
                {
                    IsOk = false,
                    Error = string.Concat(e.Message, e.StackTrace)
                };
            }
        }

        public ResponseDtoWithData<int> GetMaxCodDeducao()
        {
            var query = "SELECT MAX(CODDEDUCAO) FROM GTIPODEDUCAO";
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    OracleCommand cmd = new OracleCommand(query, connection);
                    connection.Open();
                    cmd.CommandText = query;
                    OracleDataReader dr = cmd.ExecuteReader();

                    var result = connection.Query<int>(query);

                    connection.Close();

                    return new ResponseDtoWithData<int>
                    {
                        IsOk = true,
                        Data = result.ToList()
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResponseDtoWithData<int>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }

        public ResponseDtoWithData<TipoAbatimentoDto> GetTipoAbatimento()
        {
            var query = "SELECT * FROM GTIPODEDUCAO";
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    OracleCommand cmd = new OracleCommand(query, connection);
                    connection.Open();
                    cmd.CommandText = query;
                    OracleDataReader dr = cmd.ExecuteReader();

                    var result = connection.Query<TipoAbatimentoDto>(query);

                    connection.Close();

                    return new ResponseDtoWithData<TipoAbatimentoDto>
                    {
                        IsOk = true,
                        Data = result.ToList()
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResponseDtoWithData<TipoAbatimentoDto>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }

        public ResponseDtoWithData<TipoAbatimentoDto> UpdateTipoAbatimento(TipoAbatimentoDto tipoAbatimento)
        {
            string query = @"UPDATE GTIPODEDUCAO SET DESCRICAO = :descricao, OBS = :obs, TIPODEDACRE = :tipo, DTALTERACAO = SYSDATE, USRALTERACAO = :usrAlteracao
                            WHERE CODDEDUCAO = :codDeducao";

            try
            {
                using (OracleConnection connection = _context.CreateConnection())
                using (OracleCommand command = new OracleCommand(query, connection))
                {
                    command.Parameters.Add("descricao", tipoAbatimento.Descricao);
                    command.Parameters.Add("obs", tipoAbatimento.Obs);
                    command.Parameters.Add("tipo", tipoAbatimento.TipoDedAcre);
                    command.Parameters.Add("usrAlteracao", tipoAbatimento.UsrAlteracao);
                    command.Parameters.Add("codDeducao", tipoAbatimento.CodDeducao);
                    command.Connection.Open();
                    command.ExecuteNonQuery();
                    command.Connection.Close();
                }

                return new ResponseDtoWithData<TipoAbatimentoDto>()
                {
                    IsOk = true
                };
            }
            catch (Exception e)
            {
                return new ResponseDtoWithData<TipoAbatimentoDto>()
                {
                    IsOk = false,
                    Error = string.Concat(e.Message, e.StackTrace)
                };
            }
        }
    }
}
