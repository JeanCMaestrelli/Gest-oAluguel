using Dapper;
using GestãoAluguel.Context;
using GestãoAluguel.DTO;
using GestãoAluguel.Repository.Interface;
using Oracle.ManagedDataAccess.Client;

namespace GestãoAluguel.Repository.Repository
{
    public class HistReajusteFaixaRepository : IHistReajusteFaixaRepository
    {
        private readonly DapperContext _context;

        public HistReajusteFaixaRepository(DapperContext context)
        {
            _context = context;
        }

        public ResponseDto AddHistReajuste(HistReajusteFaixaDto histReajusteFaixaDto)
        {
            var query = @"INSERT INTO CHISTREAJUSTEFAIXA (CODCOLIGADA, DATAREAJUSTE, IDFAIXA, INICIAL, FINAL, PERCENTUAL, DTCRIACAO, DTALTERACAO, USRCRIACAO, USRALTERACAO, IDCONTRATO)
                        VALUES (:CODCOLIGADA, :DATAREAJUSTE, :IDFAIXA, :INICIAL, :FINAL, :PERCENTUAL, :DTCRIACAO, :DTALTERACAO, :USRCRIACAO, :USRALTERACAO, :IDCONTRATO)";

            try
            {
                using (OracleConnection connection = _context.CreateConnection())
                using (OracleCommand command = new OracleCommand(query, connection))
                {
                    command.Parameters.Add("CODCOLIGADA", histReajusteFaixaDto.CodColigada);
                    command.Parameters.Add("DATAREAJUSTE", histReajusteFaixaDto.DataReajuste); ;
                    command.Parameters.Add("IDFAIXA", histReajusteFaixaDto.IdFaixa);
                    command.Parameters.Add("INICIAL", histReajusteFaixaDto.Inicial);
                    command.Parameters.Add("FINAL", histReajusteFaixaDto.Final);
                    command.Parameters.Add("PERCENTUAL", histReajusteFaixaDto.Percentual);
                    command.Parameters.Add("DTCRIACAO", DateTime.Now);
                    command.Parameters.Add("DTALTERACAO", DateTime.Now);
                    command.Parameters.Add("USRCRIACAO", histReajusteFaixaDto.UsrCriacao);
                    command.Parameters.Add("USRALTERACAO", histReajusteFaixaDto.UsrAlteracao);
                    command.Parameters.Add("IDCONTRATO", histReajusteFaixaDto.IdContrato);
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

        public ResponseDto DeleteHistReajuste(HistReajusteFaixaDto histReajusteFaixaDto)
        {
            string query = @"DELETE FROM CHISTREAJUSTEFAIXA WHERE CODCOLIGADA = :CODCOLIGADA AND IDCONTRATO = :IDCONTRATO AND DATAREAJUSTE = :DATAREAJUSTE AND IDFAIXA = :IDFAIXA";

            try
            {
                using (OracleConnection connection = _context.CreateConnection())
                using (OracleCommand command = new OracleCommand(query, connection))
                {
                    command.Parameters.Add("CODCOLIGADA", histReajusteFaixaDto.CodColigada);
                    command.Parameters.Add("IDCONTRATO", histReajusteFaixaDto.IdContrato);
                    command.Parameters.Add("DATAREAJUSTE", histReajusteFaixaDto.DataReajuste);
                    command.Parameters.Add("IDFAIXA", histReajusteFaixaDto.IdFaixa);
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

        ResponseDtoWithData<HistReajusteFaixaDto> IHistReajusteFaixaRepository.GetHistReajuste(int idContrato)
        {
            var query = "SELECT * FROM CHISTREAJUSTEFAIXA WHERE IDCONTRATO = " + idContrato + " ORDER BY DTCRIACAO desc";
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    OracleCommand cmd = new OracleCommand(query, connection);
                    connection.Open();
                    cmd.CommandText = query;
                    OracleDataReader dr = cmd.ExecuteReader();

                    var result = connection.Query<HistReajusteFaixaDto>(query);

                    connection.Close();

                    return new ResponseDtoWithData<HistReajusteFaixaDto>
                    {
                        IsOk = true,
                        Data = result.ToList()
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResponseDtoWithData<HistReajusteFaixaDto>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }
    }
}
