using Dapper;
using GestãoAluguel.Context;
using GestãoAluguel.DTO;
using GestãoAluguel.Repository.Interface;
using Oracle.ManagedDataAccess.Client;

namespace GestãoAluguel.Repository.Repository
{
    public class UnidadeRepository : IUnidadeRepository
    {
        private readonly DapperContext _context;

        public UnidadeRepository(DapperContext context)
        {
            _context = context;
        }

        public ResponseDtoWithData<UnidadeDto> GetAllUnidade()
        {
            var query = "SELECT codcoligada, codccusto, nome FROM rm.GCCUSTO WHERE PERMITELANC = 'T' AND ATIVO = 'T'";
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    OracleCommand cmd = new OracleCommand(query, connection);
                    connection.Open();
                    cmd.CommandText = query;
                    OracleDataReader dr = cmd.ExecuteReader();

                    var result = connection.Query<UnidadeDto>(query);

                    connection.Close();

                    return new ResponseDtoWithData<UnidadeDto>
                    {
                        IsOk = true,
                        Data = result.ToList()
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResponseDtoWithData<UnidadeDto>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }
    }
}
