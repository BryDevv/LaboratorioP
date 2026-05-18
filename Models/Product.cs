using System.Text.Json.Serialization;

namespace LaboratorioP.Models;

[JsonDerivedType(typeof(Food), typeDiscriminator: "food")]
[JsonDerivedType(typeof(Electronic), typeDiscriminator: "electronic")]
[JsonDerivedType(typeof(Book), typeDiscriminator: "book")]
public abstract class Product
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal PurchasePrice { get; set; }
    public decimal SalePrice { get; set; }
}
