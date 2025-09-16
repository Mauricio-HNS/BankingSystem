using BankingSystem.Domain.Entities;
using BankingSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;
using System.Threading;
using System.Threading.Tasks;

namespace BankingSystem.Infrastructure;

public class UnitOfWork : IUnitOfWork
{
    private readonly BankingDbContext _ctx;

    public IRepository<Transaction> Transactions { get; }
    public IRepository<Account> Accounts { get; }
    public IRepository<AuditEntry> Audits { get; }

    public UnitOfWork(BankingDbContext ctx)
    {
        _ctx = ctx;
        Transactions = new Repository<Transaction>(_ctx);
        Accounts = new Repository<Account>(_ctx);
        Audits = new Repository<AuditEntry>(_ctx);
    }

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await _ctx.SaveChangesAsync(ct);

    public async Task<IDbContextTransaction> BeginTransactionAsync()
        => await _ctx.Database.BeginTransactionAsync();

    public void Dispose() => _ctx.Dispose();
}
