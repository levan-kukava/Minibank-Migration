namespace MiniBank.Helpers;

// Thrown when a request breaks a bank rule, for example "Insufficient funds"
public class BankException : Exception
{
    public BankException(string message) : base(message) { }
}
