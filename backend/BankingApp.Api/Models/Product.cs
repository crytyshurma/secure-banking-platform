namespace BankingApp.Api.Models;

// A banking product customers can apply for (e.g. Personal Loan).
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ProductType Type { get; set; }
    public string Description { get; set; } = string.Empty;
}
