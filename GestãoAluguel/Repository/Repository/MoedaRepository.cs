using Dapper;
using GestãoAluguel.Context;
using GestãoAluguel.DTO;
using GestãoAluguel.Repository.Interface;
using Oracle.ManagedDataAccess.Client;

namespace GestãoAluguel.Repository.Repository
{
    public class MoedaRepository : IMoedaRepository
    {
        private readonly DapperContext _context;

        public MoedaRepository(DapperContext context)
        {
            _context = context;
        }

        public ResponseDtoWithData<MoedaDto> GetAllMoeda()
        {
            var query = "SELECT simbolo, descricao FROM rm.gmoeda";
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    OracleCommand cmd = new OracleCommand(query, connection);
                    connection.Open();
                    cmd.CommandText = query;
                    OracleDataReader dr = cmd.ExecuteReader();

                    var result = connection.Query<MoedaDto>(query);

                    connection.Close();

                    return new ResponseDtoWithData<MoedaDto>
                    {
                        IsOk = true,
                        Data = result.ToList()
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResponseDtoWithData<MoedaDto>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }
    }
}
