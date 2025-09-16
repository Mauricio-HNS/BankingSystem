using BankingSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace BankingSystem.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IRepository<Transaction> Transactions { get; }
    IRepository<Account> Accounts { get; }
    IRepository<AuditEntry> Audits { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
    Task<IDbContextTransaction> BeginTransactionAsync();
}
