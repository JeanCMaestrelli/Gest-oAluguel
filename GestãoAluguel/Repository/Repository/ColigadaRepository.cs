using Dapper;
using GestãoAluguel.Context;
using GestãoAluguel.DTO;
using GestãoAluguel.Repository.Interface;
using Oracle.ManagedDataAccess.Client;

namespace GestãoAluguel.Repository.Repository
{
    public class ColigadaRepository : IColigadaRepository
    {
        private readonly DapperContext _context;

        public ColigadaRepository(DapperContext context)
        {
            _context = context;
        }

        public ResponseDtoWithData<ColigadaDto> GetAllColigada()
        {
            var query = "SELECT codcoligada, nome FROM rm.GCOLIGADA WHERE ativo = 'T' AND codcoligada <> 0";
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    OracleCommand cmd = new OracleCommand(query, connection);
                    connection.Open();
                    cmd.CommandText = query;
                    OracleDataReader dr = cmd.ExecuteReader();

                    var result = connection.Query<ColigadaDto>(query);

                    connection.Close();

                    return new ResponseDtoWithData<ColigadaDto>
                    {
                        IsOk = true,
                        Data = result.ToList()
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResponseDtoWithData<ColigadaDto>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }
    }
}
