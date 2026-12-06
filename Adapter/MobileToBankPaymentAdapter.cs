namespace Zadanie
{
    public class MobileToBankPaymentAdapter : IBankPayment
    {
        private readonly IMobilePayment _mobilePayment;
        private readonly Dictionary<string, string> _phoneToBankAccount;

        public MobileToBankPaymentAdapter(
            IMobilePayment mobilePayment,
            Dictionary<string, string> phoneToBankAccount)
        {
            _mobilePayment = mobilePayment;
            _phoneToBankAccount = phoneToBankAccount;
        }

        public int Amount() => _mobilePayment.Amount();

        public string BankAccount()
        {
            string phoneNumber = _mobilePayment.PhoneNumber();
            _phoneToBankAccount.TryGetValue(phoneNumber, out string bankAccount);
            return bankAccount;
        }
    }
}
