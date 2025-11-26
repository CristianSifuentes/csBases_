namespace csBases_.Fundamentals._08_Attribute;


[AttributeUsage(AttributeTargets.Property)]
public class UpperCaseAttribute : Attribute
{
}

// a static class is used to process the attributes
// and apply the desired behavior
// in this case, converting string properties to uppercase
// if they are decorated with the UpperCaseAttribute
// This class can be called whenever an object needs to have
// its properties processed for the UpperCaseAttribute
public static class AttributeProcessor
{
  public static void ApplyUpperCase(object obj)
  {
    var props = obj.GetType().GetProperties();

    foreach (var prop in props)
    {
      // Verify that the property has the attribute and is of type string
      if (prop.PropertyType == typeof(string) &&
          Attribute.IsDefined(prop, typeof(UpperCaseAttribute)))
      {
        var value = prop.GetValue(obj) as string;

        if (!string.IsNullOrWhiteSpace(value))
        {
          // Sets the value to uppercase
          prop.SetValue(obj, value.ToUpper());
        }
      }
    }
  }
}