namespace Zadanie
{
    public class Program
    {
        static void Main(string[] args)
        {
            PaymentService paymentService = new PaymentService();

            SwiftPayment swiftPayment = new SwiftPayment(123, "1111 2222 3333 4444 5555 6666 00");
            SwiftPayment swiftPayment2 = new SwiftPayment(0, "1111 2222 3333 4444 5555 6666 00");
            SwiftPayment swiftPayment3 = new SwiftPayment(123, "   ");

            paymentService.ProcessPayment(swiftPayment);
            paymentService.ProcessPayment(swiftPayment2);
            paymentService.ProcessPayment(swiftPayment3);

            var phoneToBankAccount = new Dictionary<string, string>
            {
                ["500600700"] = "9999 8888 7777 6666 5555 4444 00",
            };

            BlikPayment blikPayment = new BlikPayment(50, "500600700");
            BlikPayment blikPayment2 = new BlikPayment(50, "111222333");

            paymentService.ProcessPayment(new MobileToBankPaymentAdapter(blikPayment, phoneToBankAccount));
            paymentService.ProcessPayment(new MobileToBankPaymentAdapter(blikPayment2, phoneToBankAccount));
        }
    }
}
