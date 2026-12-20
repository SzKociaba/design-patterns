namespace Zadanie
{
    public abstract class State
    {
        protected VendingMachine _machine;

        protected State(VendingMachine machine)
        {
            _machine = machine;
        }

        public abstract void InsertMoney(int amount);
        public abstract void SelectProduct(string name);
        public abstract void Dispense();
        public abstract void ReturnMoney();
    }
}
