//#:property PublishAot=false
//#:property PublishAot=false
using System;
using System.Security.Cryptography.X509Certificates;
//using System.Common.Data;

class Program
{
    static void Main()
    {
        try
        {
            Console.Write("Enter a number to divide 100 by: ");
            string input = Console.ReadLine();
            int divisor = int.Parse(input); // Can throw FormatException or OverflowException

            int result = 100 / divisor;     // Can throw DivideByZeroException
            Console.WriteLine($"Result: {result}");

            throw new Exception("Something is broken :(");

        }
        catch (FormatException ex)
        {
            Console.WriteLine($"Invalid input format: {ex.Message}");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Cannot divide by zero.");
        }
        catch (Exception ex) // Catch-all fallback (must come last)
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine($"Message: {ex.Message}");
            Console.WriteLine($"StackTrace: {ex.StackTrace}");
            Console.WriteLine($"InnerException: { ex.InnerException }");
            Console.WriteLine("------------------------------------------");

        }
        finally
        {
            // Always executes, whether an exception occurred or not
            Console.WriteLine("Execution attempt finished. Cleaning up resources...");
           
        }




        //generic structure and syntaxt class kai bare mai batao


        //public class datastore<T> {

        //private T _data;
        //public void save(T item) {
        //    _data = item;

        // }



    //    class MyClass<T>
    //{
    //    public void Display(T value)
    //    {
    //        Console.WriteLine(value);
    //    }
    //}

























}
}