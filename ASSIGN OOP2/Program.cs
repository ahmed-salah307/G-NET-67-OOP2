namespace ASSIGN_OOP2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            /*
             Q1  BankAccount Encapsulation

a) 

Direct Public Access: Balance and Owner are public fields, allowing external code to modify them directly without validation like setting Balance = -5000)

Lack of Validation in Methods The Withdraw method allows withdrawing any amount without checking if amount <= 0 or if amount > Balance (overdraft protection)





b) How to fix this class



Make fields private and expose them using properties with get and private set

Add validation inside the Withdraw method to ensure the amount is valid and less than or equal to the balance





c) Why exposing fields directly is bad practice



It violates Encapsulation by hiding data controls Outside code can set invalid states break internal logic and prevent adding validation later without breaking external dependencies
             */
            #endregion
            #region Q2
            /*
             
             Field vs Property

Difference:

A Field is a variable stored directly in memory 

A Property provides a flexible mechanism to read, write, or compute the value of a private field using get and set accessors





Can a property contain logic?


Yes, properties can contain custom logic in their get and set blocks





Read-only  example

            public class Rectangle
{
    public double Width { get; set; }
    public double Height { get; set; }

    // Read-only calculated property
    public double Area
    {
        get { return Width * Height;}
    }
}
             
             */
            #endregion
        }
    }
}
