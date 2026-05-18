using System.Text.Json;
using LaboratorioP.Models;

namespace LaboratorioP.Services;

public class ProductService
{
    private readonly string _filePath = "products.json";
    private List<Product> _products = new();

    public async Task<List<Product>> GetProductsAsync()
    {
        if (_products.Count == 0 && File.Exists(_filePath))
        {
            try
            {
                var json = await File.ReadAllTextAsync(_filePath);
                _products = JsonSerializer.Deserialize<List<Product>>(json) ?? new List<Product>();
            }
            catch
            {
                _products = new List<Product>();
            }
        }
        return _products;
    }

    public async Task SaveProductAsync(Product product)
    {
        var products = await GetProductsAsync();
        products.Add(product);
        
        var options = new JsonSerializerOptions { WriteIndented = true };
        var json = JsonSerializer.Serialize(products, options);
        await File.WriteAllTextAsync(_filePath, json);
    }
}
