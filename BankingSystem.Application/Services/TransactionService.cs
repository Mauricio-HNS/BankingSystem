using BankingSystem.Domain.Entities;
using BankingSystem.Domain.Interfaces;
using System;
using System.Threading.Tasks;

namespace BankingSystem.Application.Services;

public class TransactionService
{
    private readonly IUnitOfWork _uow;

    public TransactionService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<(bool ok, string reason)> ValidateAsync(Transaction tx)
    {
        if (tx.Tipo == TransactionType.Retiro)
        {
            var account = await _uow.Accounts.GetAsync(tx.AccountId);
            if (account == null) return (false, "Conta não encontrada");
            if (account.Saldo < tx.Monto) return (false, "Saldo insuficiente");
        }

        return (true, string.Empty);
    }

    public async Task<Transaction> ProcessTransactionAsync(Transaction tx, string user)
    {
        var account = await _uow.Accounts.GetAsync(tx.AccountId);
        if (account == null)
        {
            tx.Estado = TransactionState.Fallida;
            return tx;
        }

        switch (tx.Tipo)
        {
            case TransactionType.Deposito:
                account.Saldo += tx.Monto;
                break;
            case TransactionType.Retiro:
                if (account.Saldo < tx.Monto)
                {
                    tx.Estado = TransactionState.Fallida;
                    return tx;
                }
                account.Saldo -= tx.Monto;
                break;
        }

        tx.Estado = TransactionState.Completada;

        await _uow.Transactions.AddAsync(tx);
        await _uow.SaveChangesAsync();

        await _uow.Audits.AddAsync(new AuditEntry
        {
            TransactionId = tx.Id,
            User = user,
            Timestamp = DateTime.UtcNow,
            Action = $"Processed {tx.Tipo}"
        });
        await _uow.SaveChangesAsync();

        return tx;
    }

    public async Task<Transaction?> GetTransactionAsync(Guid id)
    {
        return await _uow.Transactions.GetAsync(id);
    }
}
