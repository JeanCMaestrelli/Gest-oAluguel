namespace GestãoAluguel.ViewModel
{
    public class ContratoViewModel
    {
        public long CodColigada { get; set; }
        public long IdContrato { get; set; }
        public long ModContrato { get; set; }
        public long CodFilial { get; set; }
        public string CodCCusto { get; set; }
        public string CodCCustoPessoal { get; set; }
        public long CodColCCusto { get; set; }
        public decimal AliquotaImposto { get; set; }
        public string CodIndiceReaj { get; set; }
        public string DataBase { get; set; }
        public string DataInicio { get; set; }
        public string DataFim { get; set; }
        public string Eventos { get; set; }
        public string NumeroContrato { get; set; }
        public string StatusContrato { get; set; }
        public decimal ValorFixo { get; set; }
        public decimal ValorMinimo { get; set; }
        public string CodDtoDofin { get; set; }
        public long CodColOrcamento { get; set; }
        public string CodTbOrcamento { get; set; }
        public string DiaVencimento { get; set; }
        public string Obs { get; set; }
        public DateTime DtCriacao { get; set; }
        public DateTime DtAlteracao { get; set; }
        public string UsrCriacao { get; set; }
        public string UsrAlteracao { get; set; }
        public string CodTdo { get; set; }
        public List<LocadorViewModel> LstLocador { get; set; }
        public List<FaixaFaturamentoViewModel> LstFaixaFaturamento { get; set; }
        public List<OrigemContabilViewModel> LstReceita { get; set; }
        public List<OrigemContabilViewModel> LstCustoOperacional { get; set; }
        public List<ValoresAdicionaisViewModel> LstTipoAbatimento { get; set; }
        public string Nome { get; set; }
    }
}
