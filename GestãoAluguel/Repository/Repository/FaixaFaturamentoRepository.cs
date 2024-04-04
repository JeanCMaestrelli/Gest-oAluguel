using Dapper;
using GestãoAluguel.Context;
using GestãoAluguel.DTO;
using GestãoAluguel.Repository.Interface;
using Oracle.ManagedDataAccess.Client;

namespace GestãoAluguel.Repository.Repository
{
    public class FaixaFaturamentoRepository : IFaixaFaturamentoRepository
    {
        private readonly DapperContext _context;

        public FaixaFaturamentoRepository(DapperContext context)
        {
            _context = context;
        }

        public ResponseDtoWithData<FaixaFaturamentoDto> AddFaixaFaturamento(FaixaFaturamentoDto faixaFaturamento)
        {
            var query = @"INSERT INTO CFAIXAFATURAMENTO VALUES (:INICIAL, :IDFAIXA, :FINAL, :PERCENTUAL, :CODCOLIGADA, :DTCRIACAO, :DTALTERACAO, :USRCRIACAO, :USRALTERACAO, :IDCONTRATO)";

            try
            {
                using (OracleConnection connection = _context.CreateConnection())
                using (OracleCommand command = new OracleCommand(query, connection))
                {
                    command.Parameters.Add("INICIAL", faixaFaturamento.Inicial);
                    command.Parameters.Add("IDFAIXA", faixaFaturamento.IdFaixa);
                    command.Parameters.Add("FINAL", faixaFaturamento.Final);
                    command.Parameters.Add("PERCENTUAL", faixaFaturamento.Percentual);
                    command.Parameters.Add("CODCOLIGADA", faixaFaturamento.CodColigada);
                    command.Parameters.Add("DTCRIACAO", DateTime.Now);
                    command.Parameters.Add("DTALTERACAO", DateTime.Now);
                    command.Parameters.Add("USRCRIACAO", "");
                    command.Parameters.Add("USRALTERACAO", "");
                    command.Parameters.Add("IDCONTRATO", faixaFaturamento.IdContrato);
                    command.Connection.Open();
                    command.ExecuteNonQuery();
                    command.Connection.Close();
                }

                return new ResponseDtoWithData<FaixaFaturamentoDto>()
                {
                    IsOk = true
                };
            }
            catch (Exception e)
            {
                return new ResponseDtoWithData<FaixaFaturamentoDto>()
                {
                    IsOk = false,
                    Error = string.Concat(e.Message, e.StackTrace)
                };
            }
        }

        public ResponseDto DeleteFaixaFaturamento(FaixaFaturamentoDto faixaFaturamento)
        {
            var query = @"DELETE CFAIXAFATURAMENTO
                        WHERE IDFAIXA = " + faixaFaturamento.IdFaixa + " AND IDCONTRATO = " + faixaFaturamento.IdContrato + " AND CODCOLIGADA = " + faixaFaturamento.CodColigada;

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

        public ResponseDtoWithData<FaixaFaturamentoDto> GetAllCFaixaFaturamento()
        {
            var query = "SELECT * FROM CFAIXAFATURAMENTO";
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    OracleCommand cmd = new OracleCommand(query, connection);
                    connection.Open();
                    cmd.CommandText = query;
                    OracleDataReader dr = cmd.ExecuteReader();

                    var result = connection.Query<FaixaFaturamentoDto>(query);

                    connection.Close();

                    return new ResponseDtoWithData<FaixaFaturamentoDto>
                    {
                        IsOk = true,
                        Data = result.ToList()
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResponseDtoWithData<FaixaFaturamentoDto>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }

        public ResponseDtoWithData<FaixaFaturamentoDto> GetAllFaixaFaturamento()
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

                    var result = connection.Query<FaixaFaturamentoDto>(query);

                    connection.Close();

                    return new ResponseDtoWithData<FaixaFaturamentoDto>
                    {
                        IsOk = true,
                        Data = result.ToList()
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResponseDtoWithData<FaixaFaturamentoDto>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }

        public ResponseDto UpdateFaixaFaturamento(FaixaFaturamentoDto faixaFaturamento)
        {
            var query = @"UPDATE CFAIXAFATURAMENTO SET INICIAL = :INICIAL, FINAL = :FINAL, PERCENTUAL = :PERCENTUAL, DTALTERACAO = SYSDATE, USRALTERACAO = :USRALTERACAO
                        WHERE IDFAIXA = " + faixaFaturamento.IdFaixa + " AND IDCONTRATO = " + faixaFaturamento.IdContrato + " AND CODCOLIGADA = " + faixaFaturamento.CodColigada;

            try
            {
                using (OracleConnection connection = _context.CreateConnection())
                using (OracleCommand command = new OracleCommand(query, connection))
                {
                    command.Parameters.Add("INICIAL", faixaFaturamento.Inicial);
                    command.Parameters.Add("FINAL", faixaFaturamento.Final);
                    command.Parameters.Add("PERCENTUAL", faixaFaturamento.Percentual);
                    command.Parameters.Add("USRALTERACAO", faixaFaturamento.UsrAlteracao);
                    command.Connection.Open();
                    var teste = command.ExecuteNonQuery();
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
