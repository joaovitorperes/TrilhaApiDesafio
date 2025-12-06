using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using TrilhaApiDesafio.Context;

var builder = WebApplication.CreateBuilder(args);

// Adiciona o Contexto do Entity Framework
// Configura o banco de dados SQL Server lendo a string de conexão do appsettings.json
builder.Services.AddDbContext<OrganizadorContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ConexaoPadrao")));

// Adiciona suporte a Controllers e configura o serializador JSON
// O JsonStringEnumConverter garante que o EnumStatusTarefa seja exibido como "Pendente" ou "Finalizado" (string) no JSON, e não como 0 ou 1 (int).
builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Adiciona suporte ao Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configura o HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

// Mapeia os controllers (necessário para o TarefaController funcionar)
app.MapControllers();

app.Run();