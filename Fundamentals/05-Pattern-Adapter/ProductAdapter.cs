using csBases_.Fundamentals._04_Inheritance;
namespace csBases_.Fundamentals._05_Pattern_Adapter;

public class ProductAdapter
{
  public static ProductDto ToDto(Product product)
  {
    return new ProductDto
    {
      Name = product.Name ?? "Without Name ",  
      Price = product.Price,
      Code = $"P-{product.Id}-{product.UniqueCode.ToString().Substring(0, 8)}"
    };
  }
}