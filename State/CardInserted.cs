namespace Zadanie
{
    public class CardInserted : State
    {
        public CardInserted(Context context) : base(context) { }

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
            System.Console.WriteLine("Wprowadzono pin, sprawdzam...");
            _context.ChangeState(new PinInserted(_context));
        }

        public override void WithdrawCash()
        {
            System.Console.WriteLine("Najpierw nalezy wprowadzić PIN.");
        }
    }
}