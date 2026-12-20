namespace Zadanie
{
    public class WaitingForMoney : State
    {
        public WaitingForMoney(VendingMachine machine) : base(machine) { }

        public override void InsertMoney(int amount)
        {
            _machine.InsertedMoney += amount;
            Console.WriteLine($"Włożono {amount} zł. Kredyt: {_machine.InsertedMoney} zł.");
            _machine.ChangeState(new HasMoney(_machine));
        }

        public override void SelectProduct(string name)
        {
            Console.WriteLine("Najpierw włóż pieniądze.");
        }

        public override void Dispense()
        {
            Console.WriteLine("Najpierw włóż pieniądze.");
        }

        public override void ReturnMoney()
        {
            Console.WriteLine("Brak pieniędzy do zwrotu.");
        }
    }
}
