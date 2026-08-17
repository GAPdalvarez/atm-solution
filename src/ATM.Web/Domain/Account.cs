namespace ATM.Web.Domain;

public class Account
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public byte[] RowVersion { get; set; } = null!;
}
