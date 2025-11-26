using csBases_.Fundamentals._04_Inheritance;

namespace csBases_.Fundamentals._06_Dependency_Injection;
public class LabelService : ILabelService
{
  public string GenerateLabel(Product product)
  {
    return $"{product.Name} - Price: {product.Price} - Code: {product.GetType().Name}-{product.GetHashCode()}";
  }
  
}