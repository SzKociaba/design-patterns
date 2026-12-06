namespace Zadanie
{
    public class PaymentService
    {
        public void ProcessPayment(IBankPayment bankPayment)
        {
            if (bankPayment.Amount() <= 0)
            {
                Console.WriteLine("Kwota płatności musi być większa od 0");
                return;
            }

            if (!ValidateBankAccount(bankPayment.BankAccount()))
            {
                Console.WriteLine("Nieprawidłowy numer konta bankowego");
                return;
            }

            Console.WriteLine($"Zrealizowano płatność {bankPayment.Amount()} na konto {bankPayment.BankAccount()}");
        }

        private static bool ValidateBankAccount(string bankAccount)
        {
            if (string.IsNullOrWhiteSpace(bankAccount))
            {
                return false;
            }

            string digits = bankAccount.Replace(" ", "");
            return digits.Length > 0 && digits.All(char.IsDigit);
        }
    }
}
