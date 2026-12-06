using System;
using System.Collections.Generic;
using System.Text;
using System.Reflection;

namespace BO
{
    internal  static class Tools
    {
       public  static string ToStringProperty<T>(this T item)
        {

            string result = "";
            foreach (PropertyInfo prop in typeof(T).GetProperties())
            {
                object? value = prop.GetValue(item);

                if (value is IEnumerable enumerable && value is not string)
                {
                    result += $"{prop.Name}:\n";
                    foreach (object? element in enumerable)
                    {
                        result += $"   {element}\n";
                    }
                }
                else
                {
                    result += $"{prop.Name}: {value}\n";
                }
            }
            return result;
        }
    }
}
