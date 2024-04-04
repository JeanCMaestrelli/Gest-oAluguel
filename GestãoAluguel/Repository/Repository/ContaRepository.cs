using Dapper;
using GestãoAluguel.Context;
using GestãoAluguel.DTO;
using GestãoAluguel.Repository.Interface;
using Oracle.ManagedDataAccess.Client;

namespace GestãoAluguel.Repository.Repository
{
    public class ContaRepository : IContaRepository
    {
        private readonly DapperContext _context;

        public ContaRepository(DapperContext context)
        {
            _context = context;
        }

        public ResponseDtoWithData<ContaDto> GetAllContas()
        {
            var query = "select codcoligada, codconta, reduzido, descricao from rm.cconta where inativa = 0 and analitica = 1 and (codconta like '3%' or codconta like '4%')";
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    OracleCommand cmd = new OracleCommand(query, connection);
                    connection.Open();
                    cmd.CommandText = query;
                    OracleDataReader dr = cmd.ExecuteReader();

                    var result = connection.Query<ContaDto>(query);

                    connection.Close();

                    return new ResponseDtoWithData<ContaDto>
                    {
                        IsOk = true,
                        Data = result.ToList()
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResponseDtoWithData<ContaDto>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }
    }
}
