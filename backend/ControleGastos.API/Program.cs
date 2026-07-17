using ControleGastos.API.Data;
using ControleGastos.API.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Banco de dados SQLite: os dados são gravados em um arquivo local
// (ControleGastos.db) e persistem entre execuções da aplicação, ou seja,
// continuam disponíveis mesmo após fechar o backend ou reiniciar a máquina.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Injeção de dependência dos serviços que concentram as regras de negócio.
builder.Services.AddScoped<IPessoaService, PessoaService>();
builder.Services.AddScoped<ITransacaoService, TransacaoService>();
builder.Services.AddScoped<ITotalService, TotalService>();

// Controllers, serializando enums (Tipo) como texto no JSON de resposta
// (ex.: "Despesa"/"Receita" em vez de 0/1), o que facilita o consumo pelo frontend.
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Controle de Gastos Residenciais API",
        Version = "v1",
        Description = "API para cadastro de pessoas, transações e consulta de totais."
    });
});

// CORS liberando o frontend React (Vite) a consumir a API localmente.
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
                      ?? new[] { "http://localhost:5173" };
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Garante que o banco de dados e seu schema existam antes de qualquer
// requisição. Como usamos EnsureCreated (em vez de Migrations, mais
// simples para o escopo deste desafio), o arquivo .db é criado
// automaticamente na primeira execução, se ainda não existir.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Controle de Gastos API v1"));
}

app.UseCors("FrontendPolicy");
app.UseAuthorization();
app.MapControllers();

app.Run();
