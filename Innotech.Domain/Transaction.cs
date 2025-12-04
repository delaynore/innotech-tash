namespace Innotech.Domain;

public sealed class Transaction
{
    public Guid Id { get; set; }
    
    public DateTime OperationDate { get; set; }
    
    public Guid AtmId { get; set; }
    
    public TransactionType Type { get; set; }
    
    public decimal Amount { get; set; }
        
    public Atm Atm { get; set; }
}