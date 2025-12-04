namespace Innotech.Domain;

public sealed class Atm
{
    public Guid Id { get; set; }
    
    public string Address { get; set; }
    
    public DateTime InstallationDate { get; set; }

    public ICollection<Transaction> Transactions { get; set; }
}