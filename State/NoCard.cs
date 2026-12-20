namespace Zadanie
{
    public class NoCard : State
    {
        public NoCard(Context context) : base(context) { }

        public override void InsertCard()
        {
            System.Console.WriteLine("Przyjmuję kartę...");
            _context.ChangeState(new CardInserted(_context));
        }

        public override void EjectCard()
        {
            System.Console.WriteLine("Brak karty, operacja niemozliwa.");
        }

        public override void InsertPin()
        {
            System.Console.WriteLine("Brak karty, operacja niemozliwa.");
        }

        public override void WithdrawCash()
        {
            System.Console.WriteLine("Brak karty, operacja niemozliwa.");
        }
    }
}