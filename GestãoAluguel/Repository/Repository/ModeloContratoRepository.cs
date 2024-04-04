using Dapper;
using GestãoAluguel.Context;
using GestãoAluguel.DTO;
using GestãoAluguel.Repository.Interface;
using Oracle.ManagedDataAccess.Client;

namespace GestãoAluguel.Repository.Repository
{
    public class ModeloContratoRepository : IModeloContratoRepository
    {
        private readonly DapperContext _context;

        public ModeloContratoRepository(DapperContext context)
        {
            _context = context;
        }

        public ResponseDtoWithData<ModeloContratoDto> AddContrato(ModeloContratoDto contrato)
        {
            throw new NotImplementedException();
        }

        public ResponseDtoWithData<ModeloContratoDto> DeleteContrato(string idContrato)
        {
            string query = @"DELETE FROM GMODELOCONTRATO WHERE MODCONTRATO = :modcontrato";

            try
            {
                using (OracleConnection connection = _context.CreateConnection())
                using (OracleCommand command = new OracleCommand(query, connection))
                {
                    command.Parameters.Add("modcontrato", idContrato);
                    command.Connection.Open();
                    command.ExecuteNonQuery();
                    command.Connection.Close();
                }

                return new ResponseDtoWithData<ModeloContratoDto>() { IsOk = true };
            }
            catch (Exception e)
            {
                return new ResponseDtoWithData<ModeloContratoDto>()
                {
                    IsOk = false,
                    Error = string.Concat(e.Message, e.StackTrace)
                };
            }
        }

        public ResponseDtoWithData<ModeloContratoDto> GetModeloContratos()
        {
            var query = "SELECT * FROM GMODELOCONTRATO";
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    OracleCommand cmd = new OracleCommand(query, connection);
                    connection.Open();
                    cmd.CommandText = query;
                    OracleDataReader dr = cmd.ExecuteReader();

                    var result = connection.Query<ModeloContratoDto>(query);

                    connection.Close();

                    return new ResponseDtoWithData<ModeloContratoDto>
                    {
                        IsOk = true,
                        Data = result.ToList()
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResponseDtoWithData<ModeloContratoDto>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }

        public ResponseDtoWithData<ModeloContratoDto> UpdateContrato(ModeloContratoDto contrato)
        {
            string query = @"UPDATE GMODELOCONTRATO SET DESCRICAO = :descricao, OBS = :obs, DTALTERACAO = SYSDATE, USRALTERACAO = :usrAlteracao
                            WHERE MODCONTRATO = :modContrato";

            try
            {
                using (OracleConnection connection = _context.CreateConnection())
                using (OracleCommand command = new OracleCommand(query, connection))
                {
                    command.Parameters.Add("descricao", contrato.Descricao);
                    command.Parameters.Add("obs", contrato.Obs); ;
                    command.Parameters.Add("usrAlteracao", contrato.UsrAlteracao);
                    command.Parameters.Add("modContrato", contrato.ModContrato);
                    command.Connection.Open();
                    command.ExecuteNonQuery();
                    command.Connection.Close();
                }

                return new ResponseDtoWithData<ModeloContratoDto>()
                {
                    IsOk = true
                };
            }
            catch (Exception e)
            {
                return new ResponseDtoWithData<ModeloContratoDto>()
                {
                    IsOk = false,
                    Error = string.Concat(e.Message, e.StackTrace)
                };
            }
        }
    }
}
