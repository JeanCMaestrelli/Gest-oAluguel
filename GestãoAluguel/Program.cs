using GestãoAluguel.Context;
using GestãoAluguel.Repository.Interface;
using GestãoAluguel.Repository.Repository;
using GestãoAluguel.Services.Interface;
using GestãoAluguel.Services.Service;
using Microsoft.Net.Http.Headers;
using Serilog;
using Serilog.Events;

var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, lc) => lc
    //.WriteTo.Console(LogEventLevel.Debug)
    .WriteTo.File("C:/Logs/log.txt",
        //LogEventLevel.Error,
        rollingInterval: RollingInterval.Day));

// Add services to the container.
builder.Services.AddControllersWithViews();

//AutoMapper
builder.Services.AddSingleton<DapperContext>();

//Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IContratoRepository, ContratoRepository>();
builder.Services.AddScoped<IModeloContratoRepository, ModeloContratoRepository>();
builder.Services.AddScoped<ITipoAbatimentoRepository, TipoAbatimentoRepository>();
builder.Services.AddScoped<IColigadaRepository, ColigadaRepository>();
builder.Services.AddScoped<IUnidadeRepository, UnidadeRepository>();
builder.Services.AddScoped<IMoedaRepository, MoedaRepository>();
builder.Services.AddScoped<INaturezaFinanceiraRepository, NaturezaFinanceiraRepository>();
builder.Services.AddScoped<ITipoDocumentoRepository, TipoDocumentoRepository>();
builder.Services.AddScoped<ILocadorRepository, LocadorRepository>();
builder.Services.AddScoped<IContaRepository, ContaRepository>();
builder.Services.AddScoped<IFaixaFaturamentoRepository, FaixaFaturamentoRepository>();
builder.Services.AddScoped<IOrigemContabilRepository, OrigemContabilRepository>();
builder.Services.AddScoped<IValoresAdicionaisRepository, ValoresAdicionaisRepository>();
builder.Services.AddScoped<IFilialRepository, FilialRepository>();
builder.Services.AddScoped<IHistReajusteRepository, HistReajusteRepository>();
builder.Services.AddScoped<IHistReajusteFaixaRepository, HistReajusteFaixaRepository>();

//Services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IPerfilRepository, PerfilRepository>();
builder.Services.AddScoped<IPerfilAcessoService, PerfilAcessoService>();
builder.Services.AddScoped<IModeloContratoService, ModeloContratoService>();
builder.Services.AddScoped<IContratoService, ContratoService>();
builder.Services.AddScoped<ITipoAbatimentoService, TipoAbatimentoService>();
builder.Services.AddScoped<IColigadaService, ColigadaService>();
builder.Services.AddScoped<IUnidadeService, UnidadeService>();
builder.Services.AddScoped<IMoedaService, MoedaService>();
builder.Services.AddScoped<INaturezaFinanceiraService, NaturezaFinanceiraService>();
builder.Services.AddScoped<ITipoDocumentoService, TipoDocumentoService>();
builder.Services.AddScoped<ILocadorService, LocadorService>();
builder.Services.AddScoped<IContaService, ContaService>();
builder.Services.AddScoped<IFilialService, FilialService>();
builder.Services.AddScoped<IHistReajusteService, HistReajusteService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
    builder =>
    {
        builder.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseCors(MyAllowSpecificOrigins);

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}");

app.Run();
