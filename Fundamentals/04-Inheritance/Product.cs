
using csBases_.Fundamentals._08_Attribute;

namespace csBases_.Fundamentals._04_Inheritance;
// namespace is a way to organize code and avoid naming conflicts
// here we define a class named Product that implements the IProduct interface
// the class has properties like Id, Name, Description, Price, IsAvaible, CreatedAt, and UniqueCode

// some rules in namespaces:
// 1. Namespaces can be nested
// 2. Classes in different namespaces can have the same name
// 3. Use the 'using' directive to simplify access to types in a namespace
// 4. Avoid deep nesting of namespaces for better readability
// 5. Follow naming conventions for namespaces (PascalCase)
// 6. Keep namespaces organized by functionality or feature
// 7. Use namespaces to control the scope of types and avoid naming collisions
// 8. Consider using global usings in .NET 6 and later to reduce repetitive using directives
// 9. Document namespaces to clarify their purpose and usage
// 10. Regularly review and refactor namespaces to maintain a clean codebase
// 11. Avoid using too many levels of nesting in namespaces
// 12. Use namespaces to group related classes, interfaces, and enums together
// 13. Be consistent with namespace naming conventions across the project
// 14. Use namespaces to encapsulate implementation details and expose only necessary types
// 15. Consider the impact of namespace changes on existing code and dependencies
// 16. Use namespaces to facilitate code organization and navigation in large projects
// 17. Avoid using generic names for namespaces that do not convey their purpose
// 18. Use namespaces to separate public APIs from internal implementation details
// 19. Leverage namespaces to enhance code readability and maintainability
// 20. Regularly review and update namespaces as the project evolves and new features are added


// filosophy of programming, classes are blueprints for creating objects
// that encapsulate data for the object and methods to manipulate that data.    
// They are fundamental to object-oriented programming and help in organizing code,
// promoting reusability, and modeling real-world entities.
// A class can implement interfaces to adhere to specific contracts,
// enabling polymorphism and ensuring that certain methods are implemented.
// Inheritance allows classes to inherit properties and methods from other classes,
// promoting code reuse and establishing hierarchical relationships between classes.
public class Product : IProduct
{
  public int Id { get; set; }
  [UpperCase]
  public string? Name { get; set; }
  [UpperCase]
  public string? Description { get; set; }

  public decimal Price { get; set; }
  public bool IsAvaible { get; set; }
  public DateTime CreatedAt { get; set; }
  public Guid UniqueCode { get; set; }

  public Product(string name, decimal price)
  {
    Name = name;
    Price = price;
    CreatedAt = DateTime.Now;
    UniqueCode = Guid.NewGuid();
  }
  public void ApplyDiscount(decimal percentage)
  {
    var discountAmount = Price * (percentage / 100);
    Price -= discountAmount;
  }
  public virtual string GetDescription()
  {
    return $"{Name} - {Price:C}";
  }
}
class ServiceProduct : Product
{
  public int DurationInDays { get; set; }
  public ServiceProduct(string name, decimal price, int duration) : base(name, price)
  {
    DurationInDays = duration;
  }
  public override string GetDescription()
  {
    return $"{base.GetDescription()} - Duración: {DurationInDays} días";
  }
}
