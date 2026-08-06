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
        }
    }
}
