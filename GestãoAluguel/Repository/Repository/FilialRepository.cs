using Dapper;
using GestãoAluguel.Context;
using GestãoAluguel.DTO;
using GestãoAluguel.Repository.Interface;
using Oracle.ManagedDataAccess.Client;

namespace GestãoAluguel.Repository.Repository
{
    public class FilialRepository : IFilialRepository
    {
        private readonly DapperContext _context;

        public FilialRepository(DapperContext context)
        {
            _context = context;
        }

        public ResponseDtoWithData<FilialDto> GetAllFilialByColigada(int codColigada)
        {
            var query = "SELECT CODFILIAL,NOMEFANTASIA,CGC FROM rm.GFILIAL WHERE CODCOLIGADA = " + codColigada + " AND ATIVO = 1";
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    OracleCommand cmd = new OracleCommand(query, connection);
                    connection.Open();
                    cmd.CommandText = query;
                    OracleDataReader dr = cmd.ExecuteReader();

                    var result = connection.Query<FilialDto>(query);

                    connection.Close();

                    return new ResponseDtoWithData<FilialDto>
                    {
                        IsOk = true,
                        Data = result.ToList()
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResponseDtoWithData<FilialDto>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }
    }
}
