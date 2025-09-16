using BankingSystem.Application.Services;
using BankingSystem.Infrastructure;
using BankingSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BankingSystem.Tests;

public class TransactionServiceTests
{
    private TransactionService GetService(out BankingDbContext ctx)
    {
        var options = new DbContextOptionsBuilder<BankingDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        ctx = new BankingDbContext(options);
        var uow = new UnitOfWork(ctx);
        return new TransactionService(uow);
    }

    [Fact]
    public async Task Retiro_SaldoInsuficiente_DeveFalhar()
    {
        var svc = GetService(out var ctx);
        var acc = new Account { Saldo = 50m, Owner = "João" };
        ctx.Accounts.Add(acc);
        await ctx.SaveChangesAsync();

        var tx = new Transaction { AccountId = acc.Id, Monto = 100m, Tipo = TransactionType.Retiro };

        var (ok, reason) = await svc.ValidateAsync(tx);

        Assert.False(ok);
        Assert.Equal("Saldo insuficiente", reason);
    }

    [Fact]
    public async Task Deposito_DeveAumentarSaldo()
    {
        var svc = GetService(out var ctx);
        var acc = new Account { Saldo = 100m, Owner = "Maria" };
        ctx.Accounts.Add(acc);
        await ctx.SaveChangesAsync();

        var tx = new Transaction { AccountId = acc.Id, Monto = 50m, Tipo = TransactionType.Deposito };

        var result = await svc.ProcessTransactionAsync(tx, "tester");

        Assert.Equal(TransactionState.Completada, result.Estado);
        Assert.Equal(150m, acc.Saldo);
    }
}
