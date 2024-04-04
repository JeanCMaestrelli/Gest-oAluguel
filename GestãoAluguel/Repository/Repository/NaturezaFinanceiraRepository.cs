using Dapper;
using GestãoAluguel.Context;
using GestãoAluguel.DTO;
using GestãoAluguel.Repository.Interface;
using Oracle.ManagedDataAccess.Client;

namespace GestãoAluguel.Repository.Repository
{
    public class NaturezaFinanceiraRepository : INaturezaFinanceiraRepository
    {
        private readonly DapperContext _context;

        public NaturezaFinanceiraRepository(DapperContext context)
        {
            _context = context;
        }

        public ResponseDtoWithData<NaturezaFinanceiraDto> GetAllNaturezaFinanceira()
        {
            var query = "SELECT codcoligada, codtborcamento, descricao FROM rm.ttborcamento WHERE codcoligada <> 0 AND SINTETICOANALITICO = 1 AND INATIVO = 0 ORDER BY descricao";
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    OracleCommand cmd = new OracleCommand(query, connection);
                    connection.Open();
                    cmd.CommandText = query;
                    OracleDataReader dr = cmd.ExecuteReader();

                    var result = connection.Query<NaturezaFinanceiraDto>(query);

                    connection.Close();

                    return new ResponseDtoWithData<NaturezaFinanceiraDto>
                    {
                        IsOk = true,
                        Data = result.ToList()
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResponseDtoWithData<NaturezaFinanceiraDto>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }
    }
}
