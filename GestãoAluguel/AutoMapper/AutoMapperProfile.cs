using AutoMapper;
using GestãoAluguel.DTO;
using GestãoAluguel.ViewModel;

namespace GestãoAluguel.AutoMapper
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<UserDto, UserViewModel>()
                .ForMember(dest => dest.ATIVO, opt => opt.MapFrom(src => src.ATIVO.Equals("1") ? true : false )).ReverseMap();
            CreateMap<PerfilDto, PerfilViewModel>().ReverseMap();
            CreateMap<FilialDto, FilialViewModel>().ReverseMap();
            CreateMap<ContratoDto, ContratoViewModel>()
                .ForMember(dest => dest.DataInicio, opt => opt.MapFrom(src => src.DataInicio.ToString("yyyy-MM-dd")))
                .ForMember(dest => dest.DataFim, opt => opt.MapFrom(src => src.DataFim.ToString("yyyy-MM-dd")))
                .ForMember(dest => dest.DataBase, opt => opt.MapFrom(src => src.DataBase.ToString("yyyy-MM-dd")))
                .ForMember(dest => dest.CodTdo, opt => opt.MapFrom(src => src.CodTdoFin))
                .ForMember(dest => dest.CodCCustoPessoal, opt => opt.MapFrom(src => src.CodCCustoPessoal))
                .ReverseMap();
            CreateMap<ModeloContratoDto, ModeloContratoViewModel>().ReverseMap();
            CreateMap<TipoAbatimentoDto, TipoAbatimentoViewModel>().ReverseMap();
            CreateMap<ColigadaDto, ColigadaViewModel>().ReverseMap();
            CreateMap<UnidadeDto, UnidadeViewModel>().ReverseMap();
            CreateMap<MoedaDto, MoedaViewModel>().ReverseMap();
            CreateMap<NaturezaFinanceiraDto, NaturezaFinanceiraViewModel>().ReverseMap();
            CreateMap<TipoDocumentoDto, TipoDocumentoViewModel>().ReverseMap();
            CreateMap<LocadorDto, LocadorViewModel>()
                .ForMember(dest => dest.Percentual, opt => opt.MapFrom(src => src.Participacao))
                .ReverseMap();
            CreateMap<ContaDto, ContaViewModel>().ReverseMap();
            CreateMap<FaixaFaturamentoDto, FaixaFaturamentoViewModel>()
                .ForMember(dest => dest.ValorFinal, opt => opt.MapFrom(src => src.Final))
                .ForMember(dest => dest.ValorInicial, opt => opt.MapFrom(src => src.Inicial))
                .ForMember(dest => dest.Porcentagem, opt => opt.MapFrom(src => src.Percentual))
                .ReverseMap();
            CreateMap<OrigemContabilDto, OrigemContabilViewModel>().ReverseMap();
            CreateMap<ValoresAdicionaisDto, ValoresAdicionaisViewModel>().ReverseMap();
            CreateMap<OrigemContabilViewModel, OrigemContabilDto>()
                .ForMember(dest => dest.CodColConta, opt => opt.MapFrom(src => src.CodConta));
            CreateMap<ValoresAdicionaisViewModel, ValoresAdicionaisDto>()
                .ForMember(dest => dest.Obs, opt => opt.MapFrom(src=>src.Observacoes)).ReverseMap();
            CreateMap<CLocadorViewModel, CLocadorDto>()
                .ForMember(dest => dest.NumeroVagas, opt => opt.MapFrom(src => src.NroVagas))
                .ReverseMap();
            CreateMap<HistReajusteDto, ReajusteViewModel>().ReverseMap();
            CreateMap<HistReajusteFaixaDto, HistReajusteFaixaViewModel>().ReverseMap();
        }
    }
}
