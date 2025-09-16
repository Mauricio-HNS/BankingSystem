namespace BankingSystem.Domain.Entities;

public class Transaction
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid AccountId { get; set; }
    public decimal Monto { get; set; }
    public TransactionType Tipo { get; set; }
    public TransactionState Estado { get; set; } = TransactionState.Pendente;
}
