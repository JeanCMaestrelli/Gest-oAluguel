using Dapper;
using GestãoAluguel.Context;
using GestãoAluguel.DTO;
using GestãoAluguel.Repository.Interface;
using Oracle.ManagedDataAccess.Client;

namespace GestãoAluguel.Repository.Repository
{
    public class LocadorRepository : ILocadorRepository
    {
        private readonly DapperContext _context;

        public LocadorRepository(DapperContext context)
        {
            _context = context;
        }

        public ResponseDto AddLocador(LocadorDto locador)
        {
            var query = @"INSERT INTO CLOCADOR VALUES (:CODCFO, :CODCOLCFO, :PERCENTUAL, :NUMEROVAGAS, :CODCOLIGADA, :DTCRIACAO, :DTALTERACAO, :USRCRIACAO, :USRALTERACAO, :IDCONTRATO)";

            try
            {
                using (OracleConnection connection = _context.CreateConnection())
                using (OracleCommand command = new OracleCommand(query, connection))
                {
                    command.Parameters.Add("CODCFO", locador.CodCfo);
                    command.Parameters.Add("CODCOLCFO", locador.CodColigada);
                    command.Parameters.Add("PERCENTUAL", locador.Participacao);
                    command.Parameters.Add("NUMEROVAGAS", locador.NroVagas);
                    command.Parameters.Add("CODCOLIGADA", locador.CodColigada);
                    command.Parameters.Add("DTCRIACAO", DateTime.Now);
                    command.Parameters.Add("DTALTERACAO", DateTime.Now);
                    command.Parameters.Add("USRCRIACAO", locador.UsrCriacao);
                    command.Parameters.Add("USRALTERACAO", locador.UsrAlteracao);
                    command.Parameters.Add("IDCONTRATO", locador.IdContrato);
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

        public ResponseDto DeleteLocador(int idContrato)
        {
            var query = @"DELETE CLOCADOR WHERE IDCONTRATO = " + idContrato;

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

        public ResponseDtoWithData<CLocadorDto> GetAllCLocador()
        {
            var query = @"SELECT fcfo.nomeFantasia, cl.* 
                        FROM CLOCADOR cl 
                        INNER JOIN rm.fcfo fcfo on fcfo.Codcfo = cl.codcfo 
                        WHERE fcfo.pagrec <> 1";
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    OracleCommand cmd = new OracleCommand(query, connection);
                    connection.Open();
                    cmd.CommandText = query;
                    OracleDataReader dr = cmd.ExecuteReader();

                    var result = connection.Query<CLocadorDto>(query);

                    connection.Close();

                    return new ResponseDtoWithData<CLocadorDto>
                    {
                        IsOk = true,
                        Data = result.ToList()
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResponseDtoWithData<CLocadorDto>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }

        public ResponseDtoWithData<LocadorDto> GetAllLocador()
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

                    var result = connection.Query<LocadorDto>(query);

                    connection.Close();

                    return new ResponseDtoWithData<LocadorDto>
                    {
                        IsOk = true,
                        Data = result.ToList()
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResponseDtoWithData<LocadorDto>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }

        public ResponseDto UpdateLocador(LocadorDto locador)
        {
            var query = @"UPDATE CLOCADOR SET PERCENTUAL = :PERCENTUAL, NUMEROVAGAS = :NUMEROVAGAS, USRALTERACAO = :USRALTERACAO, DTALTERACAO = SYSDATE
                        WHERE CODCOLIGADA = " + locador.CodColigada + " AND IDCONTRATO = " + locador.IdContrato + " AND CODCFO = '" + locador.CodCfo + "' AND CODCOLCFO = " + locador.CodColigada;

            try
            {
                using (OracleConnection connection = _context.CreateConnection())
                using (OracleCommand command = new OracleCommand(query, connection))
                {
                    command.Parameters.Add("PERCENTUAL", locador.Participacao);
                    command.Parameters.Add("NUMEROVAGAS", locador.NroVagas);
                    command.Parameters.Add("USRALTERACAO", "");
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
