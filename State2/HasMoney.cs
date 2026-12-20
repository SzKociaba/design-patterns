namespace Zadanie
{
    public class HasMoney : State
    {
        public HasMoney(VendingMachine machine) : base(machine) { }

        public override void InsertMoney(int amount)
        {
            _machine.InsertedMoney += amount;
            Console.WriteLine($"Włożono {amount} zł. Kredyt: {_machine.InsertedMoney} zł.");
        }

        public override void SelectProduct(string name)
        {
            Console.WriteLine($"Wybrano produkt: {name}.");
            _machine.SelectedProduct = name;
            _machine.ChangeState(new Finalizing(_machine));
            _machine.Dispense();
        }

        public override void Dispense()
        {
            Console.WriteLine("Najpierw wybierz produkt.");
        }

        public override void ReturnMoney()
        {
            Console.WriteLine($"Zwracam {_machine.InsertedMoney} zł.");
            _machine.InsertedMoney = 0;
            _machine.ChangeState(new WaitingForMoney(_machine));
        }
    }
}
