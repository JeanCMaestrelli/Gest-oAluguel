using Dapper;
using GestãoAluguel.Context;
using GestãoAluguel.DTO;
using GestãoAluguel.Repository.Interface;
using Oracle.ManagedDataAccess.Client;

namespace GestãoAluguel.Repository.Repository
{
    public class PerfilRepository : IPerfilRepository
    {
        private readonly DapperContext _context;

        public PerfilRepository(DapperContext context)
        {
            _context = context;
        }

        public List<PerfilDto> GetPerfil()
        {
            var query = "SELECT * FROM GPERFIL";
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    OracleCommand cmd = new OracleCommand(query, connection);
                    connection.Open();
                    cmd.CommandText = query;
                    OracleDataReader dr = cmd.ExecuteReader();

                    var result = connection.Query<PerfilDto>(query);

                    connection.Close();

                    return result.ToList();
                }
            }
            catch (Exception ex)
            {
                throw ex.InnerException;
            }
        }
    }
}
