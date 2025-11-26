
 using csBases_.Fundamentals._04_Inheritance;

namespace csBases_.Fundamentals._07_Asynchronous_Methods;

public class ProductRepository
{
  public async Task<Product> GetProduct(int id)
  {

    // Retrieve from a database,
    // a call to an external API
    // or it could be from a file system

    WriteLine("Simulating async operation ...");
    await Task.Delay(2000);
    return new Product("Simulated Product   ", 500);
  }
}