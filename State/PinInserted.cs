namespace Zadanie
{
    public class PinInserted : State
    {
        public PinInserted(Context context) : base(context) { }

        public override void InsertCard()
        {
            System.Console.WriteLine("Karta została juz włozona, operacja przerwana.");
        }

        public override void EjectCard()
        {
            System.Console.WriteLine("Zwracam kartę...");
            _context.ChangeState(new NoCard(_context));
        }

        public override void InsertPin()
        {
            System.Console.WriteLine("Pin został juz potwierdzony, operacja przerwana.");
        }

        public override void WithdrawCash()
        {
            int cashAmount = _context.Statement();
            if (cashAmount > 0)
            {
                _context.withdraw(cashAmount);
                System.Console.WriteLine($"Wypłacam gotówkę ({cashAmount})...");
            }
            else
            {
                System.Console.WriteLine($"Brak środków na koncie.");
                _context.ChangeState(new NoCash(_context));
            }
        }
    }
}