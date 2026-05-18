namespace LaboratorioP.Models;

public class Book : Product
{
    public string Publisher { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
}
