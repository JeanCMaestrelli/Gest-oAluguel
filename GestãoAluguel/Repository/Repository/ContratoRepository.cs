using Dapper;
using GestãoAluguel.Context;
using GestãoAluguel.DTO;
using GestãoAluguel.Repository.Interface;
using Oracle.ManagedDataAccess.Client;

namespace GestãoAluguel.Repository.Repository
{
    public class ContratoRepository : IContratoRepository
    {
        private readonly DapperContext _context;

        public ContratoRepository(DapperContext context)
        {
            _context = context;
        }

        public ResponseDtoWithData<ContratoDto> AddContrato(ContratoDto contrato)
        {
            var query = @"INSERT INTO CONTRATO (
            MODCONTRATO,CODCOLIGADA,CODFILIAL,CODCCUSTO,CODCOLCCUSTO,ALIQUOTAIMPOSTO,CODINDICEREAJ,DATABASE,DATAINICIO,DATAFIM,
            EVENTOS,NUMEROCONTRATO,STATUSCONTRATO,VALORFIXO,VALORMINIMO,
            CODTDOFIN,CODCOLORCAMENTO,CODTBORCAMENTO,DIAVENCIMENTO,OBS,DTCRIACAO,DTALTERACAO,USRCRIACAO,USRALTERACAO,IDCONTRATO) 
            VALUES
            (:MODCONTRATO,:CODCOLIGADA,:CODFILIAL,:CODCCUSTO,:CODCOLCCUSTO,:ALIQUOTAIMPOSTO,:CODINDICEREAJ,:DATABASE,:DATAINICIO,:DATAFIM,
            :EVENTOS,:NUMEROCONTRATO,:STATUSCONTRATO,:VALORFIXO,:VALORMINIMO,
            :CODTDOFIN,:CODCOLORCAMENTO,:CODTBORCAMENTO,:DIAVENCIMENTO,:OBS,:DTCRIACAO,:DTALTERACAO,:USRCRIACAO,:USRALTERACAO,SEQ_CONTRATOID.NextVal)";

            try
            {
                using (OracleConnection connection = _context.CreateConnection())
                using (OracleCommand command = new OracleCommand(query, connection))
                {
                    command.Parameters.Add("MODCONTRATO", contrato.ModContrato);
                    command.Parameters.Add("CODCOLIGADA", contrato.CodColigada); ;
                    command.Parameters.Add("CODFILIAL", contrato.CodFilial);
                    command.Parameters.Add("CODCCUSTO", contrato.CodCCusto);
                    command.Parameters.Add("CODCOLCCUSTO", contrato.CodColigada);
                    command.Parameters.Add("ALIQUOTAIMPOSTO", contrato.AliquotaImposto);
                    command.Parameters.Add("CODINDICEREAJ", contrato.CodIndiceReaj);
                    command.Parameters.Add("DATABASE", contrato.DataBase);
                    command.Parameters.Add("DATAINICIO", contrato.DataInicio);
                    command.Parameters.Add("DATAFIM", contrato.DataFim);
                    command.Parameters.Add("EVENTOS", "1");//contrato.Eventos
                    command.Parameters.Add("NUMEROCONTRATO", contrato.NumeroContrato);
                    command.Parameters.Add("STATUSCONTRATO", contrato.StatusContrato);//contrato.StatusContrato
                    command.Parameters.Add("VALORFIXO", contrato.ValorFixo);
                    command.Parameters.Add("VALORMINIMO", contrato.ValorMinimo);
                    command.Parameters.Add("CODTDOFIN", contrato.CodTdoFin);
                    command.Parameters.Add("CODCOLORCAMENTO", contrato.CodColOrcamento);
                    command.Parameters.Add("CODTBORCAMENTO", contrato.CodTbOrcamento);
                    command.Parameters.Add("DIAVENCIMENTO", contrato.DiaVencimento);
                    command.Parameters.Add("OBS", contrato.Obs);
                    command.Parameters.Add("DTCRIACAO", DateTime.Now);
                    command.Parameters.Add("DTALTERACAO", DateTime.Now);
                    command.Parameters.Add("USRCRIACAO", contrato.UsrCriacao);
                    command.Parameters.Add("USRALTERACAO", contrato.UsrAlteracao);
                    command.Connection.Open();
                    command.ExecuteNonQuery();
                    command.Connection.Close();
                }

                return new ResponseDtoWithData<ContratoDto>()
                {
                    IsOk = true
                };
            }
            catch (Exception e)
            {
                return new ResponseDtoWithData<ContratoDto>()
                {
                    IsOk = false,
                    Error = string.Concat(e.Message, e.StackTrace)
                };
            }
        }

        public ResponseDtoWithData<ContratoDto> DeleteContrato(string idContrato)
        {
            throw new NotImplementedException();
        }

        public ResponseDtoWithData<ContratoDto> GetContrato()
        {
            var query = @"SELECT C.*, GCFILIAL.NOMEFANTASIA AS NOME FROM CONTRATO C
                        INNER JOIN rm.GFILIAL GCFILIAL ON C.CODCOLIGADA = GCFILIAL.CODCOLIGADA AND C.CODFILIAL = GCFILIAL.CODFILIAL
                        ORDER BY IDCONTRATO ASC";

            try
            {
                using (var connection = _context.CreateConnection())
                {
                    OracleCommand cmd = new OracleCommand(query, connection);
                    connection.Open();
                    cmd.CommandText = query;
                    OracleDataReader dr = cmd.ExecuteReader();

                    var result = connection.Query<ContratoDto>(query);

                    connection.Close();

                    return new ResponseDtoWithData<ContratoDto>
                    {
                        IsOk = true,
                        Data = result.ToList()
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResponseDtoWithData<ContratoDto>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }

        public ResponseDtoWithData<int> GetMaxIdContract()
        {
            var query = "SELECT max(IDCONTRATO) FROM CONTRATO";
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    OracleCommand cmd = new OracleCommand(query, connection);
                    connection.Open();
                    cmd.CommandText = query;
                    OracleDataReader dr = cmd.ExecuteReader();

                    var result = connection.Query<int>(query);

                    connection.Close();

                    return new ResponseDtoWithData<int>
                    {
                        IsOk = true,
                        Data = result.ToList()
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResponseDtoWithData<int>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }

        public ResponseDto UpdateContrato(ContratoDto contrato)
        {
            var query = @"UPDATE CONTRATO 
                        SET MODCONTRATO = :MODCONTRATO,CODCOLIGADA = :CODCOLIGADA,CODFILIAL = :CODFILIAL,CODCCUSTO = :CODCCUSTO,
                        CODCOLCCUSTO = :CODCOLCCUSTO,ALIQUOTAIMPOSTO = :ALIQUOTAIMPOSTO,CODINDICEREAJ = :CODINDICEREAJ,DATABASE = :DATABASE,DATAINICIO = :DATAINICIO,DATAFIM = :DATAFIM,
                        EVENTOS = :EVENTOS,NUMEROCONTRATO = :NUMEROCONTRATO,STATUSCONTRATO = :STATUSCONTRATO,VALORFIXO = :VALORFIXO,VALORMINIMO = :VALORMINIMO,CODTDOFIN = :CODTDOFIN,
                        CODCOLORCAMENTO = :CODCOLORCAMENTO,CODTBORCAMENTO = :CODTBORCAMENTO,DIAVENCIMENTO = :DIAVENCIMENTO,OBS = :OBS, DTALTERACAO = :DTALTERACAO, USRALTERACAO = :USRALTERACAO
                        WHERE IDCONTRATO = :IDCONTRATO";

            try
            {
                using (OracleConnection connection = _context.CreateConnection())
                using (OracleCommand command = new OracleCommand(query, connection))
                {
                    command.Parameters.Add("MODCONTRATO", contrato.ModContrato);
                    command.Parameters.Add("CODCOLIGADA", contrato.CodColigada); ;
                    command.Parameters.Add("CODFILIAL", contrato.CodFilial);
                    command.Parameters.Add("CODCCUSTO", contrato.CodCCusto);
                    command.Parameters.Add("CODCOLCCUSTO", contrato.CodColigada);
                    command.Parameters.Add("ALIQUOTAIMPOSTO", contrato.AliquotaImposto);
                    command.Parameters.Add("CODINDICEREAJ", contrato.CodIndiceReaj);
                    command.Parameters.Add("DATABASE", contrato.DataBase);
                    command.Parameters.Add("DATAINICIO", contrato.DataInicio);
                    command.Parameters.Add("DATAFIM", contrato.DataFim);
                    command.Parameters.Add("EVENTOS", "1");//contrato.Eventos
                    command.Parameters.Add("NUMEROCONTRATO", contrato.NumeroContrato);
                    command.Parameters.Add("STATUSCONTRATO", contrato.StatusContrato);//contrato.StatusContrato
                    command.Parameters.Add("VALORFIXO", contrato.ValorFixo);
                    command.Parameters.Add("VALORMINIMO", contrato.ValorMinimo);
                    command.Parameters.Add("CODTDOFIN", contrato.CodTdoFin);
                    command.Parameters.Add("CODCOLORCAMENTO", contrato.CodColOrcamento);
                    command.Parameters.Add("CODTBORCAMENTO", contrato.CodTbOrcamento);
                    command.Parameters.Add("DIAVENCIMENTO", contrato.DiaVencimento);
                    command.Parameters.Add("OBS", contrato.Obs);
                    command.Parameters.Add("DTALTERACAO", DateTime.Now);
                    command.Parameters.Add("USRALTERACAO", contrato.UsrAlteracao);
                    command.Parameters.Add("IDCONTRATO", contrato.IdContrato);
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
    }
}
