namespace BankingSystem.Domain.Entities;

public class Account
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Owner { get; set; } = string.Empty;
    public decimal Saldo { get; set; }
}
