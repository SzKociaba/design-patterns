namespace Zadanie
{
    public class Context // ATM
    {
        private State _state;
        private int _cashAmount = 100;

        public Context()
        {
            _state = new NoCard(this);
        }

        public string CurrentState => _state.GetType().Name;

        public void InsertCard() => _state.InsertCard();
        public void EjectCard() => _state.EjectCard();
        public void InsertPin() => _state.InsertPin();
        public void WithdrawCash() => _state.WithdrawCash();

        public void ChangeState(State state)
        {
            _state = state;
        }

        public int Statement()
        {
            return _cashAmount;
        }

        public void withdraw(int amount)
        {
            _cashAmount -= amount;
        }
    }
}