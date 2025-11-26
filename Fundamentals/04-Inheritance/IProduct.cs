using System;

namespace csBases_.Fundamentals._04_Inheritance;

// A interface is a contract that defines a set of methods
// that a class must implement.

// In this case, IProduct defines two methods:
// ApplyDiscount and GetDescription.
// Any class that implements IProduct must provide
// concrete implementations for these methods.

// in filosophy of programming, interfaces are used to
// achieve abstraction and to define capabilities that
// can be shared across different classes, regardless
// of their position in the class hierarchy.

public interface IProduct
{
  void ApplyDiscount(decimal percentage);
  string GetDescription();
}
