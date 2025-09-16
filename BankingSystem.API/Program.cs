using BankingSystem.Infrastructure;
using BankingSystem.Application.Services;
using Microsoft.EntityFrameworkCore;
using BankingSystem.Domain.Interfaces;
using Microsoft.AspNetCore.Builder;

var builder = WebApplication.CreateBuilder(args);

// Configura banco em memória
builder.Services.AddDbContext<BankingDbContext>(opt =>
    opt.UseInMemoryDatabase("BankingDB"));

// Injeta UnitOfWork e Services
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<TransactionService>();

// OpenAPI (Swagger)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwagger();
}

app.UseHttpsRedirection();

// Endpoints de contas
app.MapGet("/accounts/{id:guid}", async (Guid id, IUnitOfWork uow) =>
{
    var acc = await uow.Accounts.GetAsync(id);
    return acc is not null ? Results.Ok(acc) : Results.NotFound();
})
.WithName("GetAccountById");

// Endpoints de transações
app.MapPost("/transactions", async (TransactionRequest req, TransactionService service) =>
{
    var tx = await service.ProcessTransactionAsync(new BankingSystem.Domain.Entities.Transaction
    {
        AccountId = req.AccountId,
        Monto = req.Monto,
        Tipo = req.Tipo
    }, "system");

    return Results.Ok(tx);
})
.WithName("CreateTransaction");

app.MapGet("/transactions", async (string? tipo, IUnitOfWork uow) =>
{
    var txs = await uow.Transactions.Query().ToListAsync();

    if (!string.IsNullOrEmpty(tipo))
        txs = (List<BankingSystem.Domain.Entities.Transaction>)txs.Where(t => t.Tipo.ToString().Equals(tipo, StringComparison.OrdinalIgnoreCase));

    return Results.Ok(txs);
})
.WithName("GetTransactions");

app.Run();

record TransactionRequest(Guid AccountId, decimal Monto, BankingSystem.Domain.Entities.TransactionType Tipo);
