using Dapper;
using GestãoAluguel.Context;
using GestãoAluguel.DTO;
using GestãoAluguel.Repository.Interface;
using Oracle.ManagedDataAccess.Client;

namespace GestãoAluguel.Repository.Repository
{
    public class ValoresAdicionaisRepository : IValoresAdicionaisRepository
    {
        private readonly DapperContext _context;

        public ValoresAdicionaisRepository(DapperContext context)
        {
            _context = context;
        }

        public ResponseDtoWithData<ValoresAdicionaisDto> AddValoresAdicionais(ValoresAdicionaisDto valoresAdicionais)
        {
            var query = @"INSERT INTO CVALORESADICIONAIS VALUES (:CODDEDUCAO, :VALOR, :OBS, :CODCOLIGADA, :DTCRIACAO, :DTALTERACAO, :USRCRIACAO, :USRALTERACAO, :IDCONTRATO)";

            try
            {
                using (OracleConnection connection = _context.CreateConnection())
                using (OracleCommand command = new OracleCommand(query, connection))
                {
                    command.Parameters.Add("CODDEDUCAO", valoresAdicionais.CodDeducao);
                    command.Parameters.Add("VALOR", valoresAdicionais.Valor);
                    command.Parameters.Add("OBS", valoresAdicionais.Obs);
                    command.Parameters.Add("CODCOLIGADA", valoresAdicionais.CodColigada);
                    command.Parameters.Add("DTCRIACAO", DateTime.Now);
                    command.Parameters.Add("DTALTERACAO", DateTime.Now);
                    command.Parameters.Add("USRCRIACAO", valoresAdicionais.UsrCriacao);
                    command.Parameters.Add("USRALTERACAO", valoresAdicionais.UsrAlteracao);
                    command.Parameters.Add("IDCONTRATO", valoresAdicionais.IdContrato);
                    command.Connection.Open();
                    command.ExecuteNonQuery();
                    command.Connection.Close();
                }

                return new ResponseDtoWithData<ValoresAdicionaisDto>()
                {
                    IsOk = true
                };
            }
            catch (Exception e)
            {
                return new ResponseDtoWithData<ValoresAdicionaisDto>()
                {
                    IsOk = false,
                    Error = string.Concat(e.Message, e.StackTrace)
                };
            }
        }

        public ResponseDto DeleteValoresAdicionais(ValoresAdicionaisDto valoresAdicionais)
        {
            var query = @"DELETE CVALORESADICIONAIS WHERE CODCOLIGADA = " + valoresAdicionais.CodColigada + " AND IDCONTRATO = " + valoresAdicionais.IdContrato + " AND CODDEDUCAO = '" + valoresAdicionais.CodDeducao + "'";

            try
            {
                using (OracleConnection connection = _context.CreateConnection())
                using (OracleCommand command = new OracleCommand(query, connection))
                {
                    command.Connection.Open();
                    command.ExecuteNonQuery();
                    command.Connection.Close();
                }

                return new ResponseDto()
                {
                    IsOk = true
                };
            }
            catch (Exception e)
            {
                return new ResponseDto()
                {
                    IsOk = false,
                    Error = string.Concat(e.Message, e.StackTrace)
                };
            }
        }

        public ResponseDtoWithData<ValoresAdicionaisDto> GetAllCValoresAdicionais()
        {
            var query = @"SELECT td.descricao, va.* 
                        FROM CVALORESADICIONAIS va
                        INNER JOIN GTIPODEDUCAO td on td.coddeducao = va.coddeducao";
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    OracleCommand cmd = new OracleCommand(query, connection);
                    connection.Open();
                    cmd.CommandText = query;
                    OracleDataReader dr = cmd.ExecuteReader();

                    var result = connection.Query<ValoresAdicionaisDto>(query);

                    connection.Close();

                    return new ResponseDtoWithData<ValoresAdicionaisDto>
                    {
                        IsOk = true,
                        Data = result.ToList()
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResponseDtoWithData<ValoresAdicionaisDto>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }

        public ResponseDtoWithData<ValoresAdicionaisDto> GetAllValoresAdicionais()
        {
            var query = "SELECT codcoligada, codcfo, nomefantasia, cgccfo FROM rm.fcfo WHERE pagrec <> 1";
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    OracleCommand cmd = new OracleCommand(query, connection);
                    connection.Open();
                    cmd.CommandText = query;
                    OracleDataReader dr = cmd.ExecuteReader();

                    var result = connection.Query<ValoresAdicionaisDto>(query);

                    connection.Close();

                    return new ResponseDtoWithData<ValoresAdicionaisDto>
                    {
                        IsOk = true,
                        Data = result.ToList()
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResponseDtoWithData<ValoresAdicionaisDto>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }

        public ResponseDto UpdateValoresAdicionais(ValoresAdicionaisDto valoresAdicionais)
        {
            var query = @"UPDATE CVALORESADICIONAIS SET VALOR = :VALOR, OBS = :OBS, USRALTERACAO = :USRALTERACAO, DTALTERACAO = SYSDATE
                        WHERE CODCOLIGADA = " + valoresAdicionais.CodColigada + " AND IDCONTRATO = " + valoresAdicionais.IdContrato + " AND CODDEDUCAO = '" + valoresAdicionais.CodDeducao + "'";

            try
            {
                using (OracleConnection connection = _context.CreateConnection())
                using (OracleCommand command = new OracleCommand(query, connection))
                {
                    command.Parameters.Add("VALOR", valoresAdicionais.Valor);
                    command.Parameters.Add("OBS", valoresAdicionais.Obs);
                    command.Parameters.Add("USRALTERACAO", valoresAdicionais.UsrAlteracao);
                    command.Connection.Open();
                    command.ExecuteNonQuery();
                    command.Connection.Close();
                }

                return new ResponseDto()
                {
                    IsOk = true
                };
            }
            catch (Exception e)
            {
                return new ResponseDto()
                {
                    IsOk = false,
                    Error = string.Concat(e.Message, e.StackTrace)
                };
            }
        }
    }
}
