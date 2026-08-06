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
            #region Q3
            /*
             
             a) What is this[int index] and its purpose




It is called an Indexer. It allows instances of a class to be indexed like an array 


b) What happens with register[10] = "Ali" & how to make it safer



It will throw an IndexOutOfRangeException because the array length is 5
To make it safer, add validation inside the get and set blocks


           C ) Can a class have more than one indexer?


Yes, by overloading the indexer with different parameter types 
             */

            #endregion
            #region Q4
            /*
            A) What does static mean on TotalOrders?


The static keyword means TotalOrders belongs to the Class itself, shared across all instances, whereas Item belongs to a specific object instance

b) Can a static method access Item directly?


No, A static method belongs to the class level and runs without an instance, while Item is an instance field that requires a specific object context to exist.
             
             */
            #endregion
        }
    }
}
