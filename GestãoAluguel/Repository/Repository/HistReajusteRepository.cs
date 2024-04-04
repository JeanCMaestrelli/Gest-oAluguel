using Dapper;
using GestãoAluguel.Context;
using GestãoAluguel.DTO;
using GestãoAluguel.Repository.Interface;
using Oracle.ManagedDataAccess.Client;

namespace GestãoAluguel.Repository.Repository
{
    public class HistReajusteRepository : IHistReajusteRepository
    {
        private readonly DapperContext _context;

        public HistReajusteRepository(DapperContext context)
        {
            _context = context;
        }

        public ResponseDto AddHistReajuste(HistReajusteDto histReajusteDto)
        {
            var query = @"INSERT INTO CHISTREAJUSTE (CODCOLIGADA, DATAREAJUSTE, CODINDICE, PERCENTUAL, OBS, VALORFIXO, VALORMINIMO, DTCRIACAO, DTALTERACAO, USRCRIACAO, USRALTERACAO, IDCONTRATO)
                        VALUES (:CODCOLIGADA, :DATAREAJUSTE, :CODINDICE, :PERCENTUAL, :OBS, :VALORFIXO, :VALORMINIMO, :DTCRIACAO, :DTALTERACAO, :USRCRIACAO, :USRALTERACAO, :IDCONTRATO)";

            try
            {
                using (OracleConnection connection = _context.CreateConnection())
                using (OracleCommand command = new OracleCommand(query, connection))
                {
                    command.Parameters.Add("CODCOLIGADA", histReajusteDto.CodColigada);
                    command.Parameters.Add("DATAREAJUSTE", histReajusteDto.DataReajuste); ;
                    command.Parameters.Add("CODINDICE", histReajusteDto.CodIndice);
                    command.Parameters.Add("PERCENTUAL", histReajusteDto.Percentual);
                    command.Parameters.Add("OBS", histReajusteDto.Obs);
                    command.Parameters.Add("VALORFIXO", histReajusteDto.ValorFixo);
                    command.Parameters.Add("VALORMINIMO", histReajusteDto.ValorMinimo);
                    command.Parameters.Add("DTCRIACAO", DateTime.Now);
                    command.Parameters.Add("DTALTERACAO", DateTime.Now);
                    command.Parameters.Add("USRCRIACAO", histReajusteDto.UsrCriacao);
                    command.Parameters.Add("USRALTERACAO", histReajusteDto.UsrAlteracao);
                    command.Parameters.Add("IDCONTRATO", histReajusteDto.IdContrato);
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

        public ResponseDto DeleteHistReajuste(HistReajusteDto histReajusteDto)
        {
            string query = @"DELETE FROM CHISTREAJUSTE WHERE CODCOLIGADA = :CODCOLIGADA AND IDCONTRATO = :IDCONTRATO AND DATAREAJUSTE = :DATAREAJUSTE";

            try
            {
                using (OracleConnection connection = _context.CreateConnection())
                using (OracleCommand command = new OracleCommand(query, connection))
                {
                    command.Parameters.Add("CODCOLIGADA", histReajusteDto.CodColigada);
                    command.Parameters.Add("IDCONTRATO", histReajusteDto.IdContrato);
                    command.Parameters.Add("DATAREAJUSTE", histReajusteDto.DataReajuste);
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

        public ResponseDtoWithData<HistReajusteDto> GetHistReajuste(int idContrato)
        {
            var query = "SELECT * FROM CHISTREAJUSTE WHERE IDCONTRATO = " + idContrato + " ORDER BY DTCRIACAO desc";
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    OracleCommand cmd = new OracleCommand(query, connection);
                    connection.Open();
                    cmd.CommandText = query;
                    OracleDataReader dr = cmd.ExecuteReader();

                    var result = connection.Query<HistReajusteDto>(query);

                    connection.Close();

                    return new ResponseDtoWithData<HistReajusteDto>
                    {
                        IsOk = true,
                        Data = result.ToList()
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResponseDtoWithData<HistReajusteDto>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }
    }
}
