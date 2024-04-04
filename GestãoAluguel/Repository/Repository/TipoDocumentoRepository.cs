using Dapper;
using GestãoAluguel.Context;
using GestãoAluguel.DTO;
using GestãoAluguel.Repository.Interface;
using Oracle.ManagedDataAccess.Client;

namespace GestãoAluguel.Repository.Repository
{
    public class TipoDocumentoRepository : ITipoDocumentoRepository
    {
        private readonly DapperContext _context;

        public TipoDocumentoRepository(DapperContext context)
        {
            _context = context;
        }

        public ResponseDtoWithData<TipoDocumentoDto> GetAllTipoDocumento()
        {
            var query = "SELECT codcoligada, codtdo, descricao FROM rm.ftdo WHERE pagrec = 2";
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    OracleCommand cmd = new OracleCommand(query, connection);
                    connection.Open();
                    cmd.CommandText = query;
                    OracleDataReader dr = cmd.ExecuteReader();

                    var result = connection.Query<TipoDocumentoDto>(query);

                    connection.Close();

                    return new ResponseDtoWithData<TipoDocumentoDto>
                    {
                        IsOk = true,
                        Data = result.ToList()
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResponseDtoWithData<TipoDocumentoDto>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }
    }
}
