using Dapper;
using GestãoAluguel.Context;
using GestãoAluguel.DTO;
using GestãoAluguel.Repository.Interface;
using Oracle.ManagedDataAccess.Client;

namespace GestãoAluguel.Repository.Repository
{
    public class OrigemContabilRepository : IOrigemContabilRepository
    {
        private readonly DapperContext _context;

        public OrigemContabilRepository(DapperContext context)
        {
            _context = context;
        }

        public ResponseDtoWithData<OrigemContabilDto> AddOrigemContabil(OrigemContabilDto origemContabil)
        {
            var query = @"INSERT INTO CORIGEMCONTABIL VALUES (:CODCOLCONTA, :CODCONTA, :CODCOLIGADA, :DTCRIACAO, :DTALTERACAO, :TIPO, :USRCRIACAO, :USRALTERACAO, :IDCONTRATO)";

            try
            {
                using (OracleConnection connection = _context.CreateConnection())
                using (OracleCommand command = new OracleCommand(query, connection))
                {
                    command.Parameters.Add("CODCOLCONTA", origemContabil.CodColigada);
                    command.Parameters.Add("CODCONTA", origemContabil.CodConta);
                    command.Parameters.Add("CODCOLIGADA", origemContabil.CodColigada);
                    command.Parameters.Add("DTCRIACAO", DateTime.Now);
                    command.Parameters.Add("DTALTERACAO", DateTime.Now);
                    command.Parameters.Add("TIPO", origemContabil.Tipo);
                    command.Parameters.Add("USRCRIACAO", origemContabil.UsrCriacao);
                    command.Parameters.Add("USRALTERACAO", origemContabil.UsrAlteracao);
                    command.Parameters.Add("IDCONTRATO", origemContabil.IdContrato);

                    command.Connection.Open();
                    command.ExecuteNonQuery();
                    command.Connection.Close();
                }

                return new ResponseDtoWithData<OrigemContabilDto>()
                {
                    IsOk = true
                };
            }
            catch (Exception e)
            {
                return new ResponseDtoWithData<OrigemContabilDto>()
                {
                    IsOk = false,
                    Error = string.Concat(e.Message, e.StackTrace)
                };
            }
        }

        public ResponseDto DeleteOrigemContabil(OrigemContabilDto origemContabil)
        {
            var query = @"DELETE FROM CORIGEMCONTABIL WHERE CODCONTA = '" + origemContabil.CodConta + "' AND IDCONTRATO = " + origemContabil.IdContrato + " AND CODCOLIGADA = " + origemContabil.CodColigada + " AND CODCOLCONTA = '" + origemContabil.CodColConta + "'";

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

        public ResponseDtoWithData<OrigemContabilDto> GetAllCOrigemContabil()
        {
            var query = @"SELECT cc.reduzido, cc.descricao, oc.* from CORIGEMCONTABIL oc
                        INNER JOIN rm.cconta cc on cc.codconta = oc.codconta
                        WHERE cc.inativa = 0 
                        AND cc.analitica = 1 
                        AND (cc.codconta like '3%' or cc.codconta like '4%')";
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    OracleCommand cmd = new OracleCommand(query, connection);
                    connection.Open();
                    cmd.CommandText = query;
                    OracleDataReader dr = cmd.ExecuteReader();

                    var result = connection.Query<OrigemContabilDto>(query);

                    connection.Close();

                    return new ResponseDtoWithData<OrigemContabilDto>
                    {
                        IsOk = true,
                        Data = result.ToList()
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResponseDtoWithData<OrigemContabilDto>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }

        public ResponseDtoWithData<OrigemContabilDto> GetAllOrigemContabil()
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

                    var result = connection.Query<OrigemContabilDto>(query);

                    connection.Close();

                    return new ResponseDtoWithData<OrigemContabilDto>
                    {
                        IsOk = true,
                        Data = result.ToList()
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResponseDtoWithData<OrigemContabilDto>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }

        public ResponseDto UpdateOrigemContabil(OrigemContabilDto origemContabil)
        {
            var query = @"UPDATE CORIGEMCONTABIL SET TIPO = :TIPO, USRALTERACAO = :USRALTERACAO, DTALTERACAO = SYSDATE
                        WHERE CODCONTA = '" + origemContabil.CodConta + "' AND IDCONTRATO = " + origemContabil.IdContrato + " AND CODCOLIGADA = " + origemContabil.CodColigada + " AND CODCOLCONTA = " + origemContabil.CodColigada;

            try
            {
                using (OracleConnection connection = _context.CreateConnection())
                using (OracleCommand command = new OracleCommand(query, connection))
                {
                    command.Parameters.Add("TIPO", origemContabil.Tipo);
                    command.Parameters.Add("USRALTERACAO", origemContabil.UsrAlteracao);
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
