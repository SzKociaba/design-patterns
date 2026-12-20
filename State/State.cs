namespace Zadanie
{
    public abstract class State
    {
        protected Context _context;

        protected State(Context context)
        {
            _context = context;
        }

        public abstract void InsertCard();
        public abstract void EjectCard();
        public abstract void InsertPin();
        public abstract void WithdrawCash();
    }
}