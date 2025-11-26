
using csBases_.Fundamentals._04_Inheritance;
namespace csBases_.Fundamentals._06_Dependency_Injection;

public interface ILabelService
{
  string GenerateLabel(Product product);
}