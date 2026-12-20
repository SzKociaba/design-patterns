namespace Zadanie
{
    public class NoCash : State
    {
        public NoCash(Context context) : base(context) { }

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
            System.Console.WriteLine($"Brak środków na koncie.");
        }
    }
}