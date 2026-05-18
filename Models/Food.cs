namespace LaboratorioP.Models;

public class Food : Product
{
    public DateTime ExpirationDate { get; set; } = DateTime.Now.AddMonths(1);
    public string UnitOfMeasure { get; set; } = string.Empty;
}
