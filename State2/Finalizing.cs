namespace Zadanie
{
    public class Finalizing : State
    {
        public Finalizing(VendingMachine machine) : base(machine) { }

        public override void InsertMoney(int amount)
        {
            Console.WriteLine("Trwa realizacja transakcji, poczekaj.");
        }

        public override void SelectProduct(string name)
        {
            Console.WriteLine("Trwa realizacja transakcji, poczekaj.");
        }

        public override void Dispense()
        {
            Product? product = _machine.GetProduct(_machine.SelectedProduct ?? "");
            _machine.SelectedProduct = null;

            if (product == null || product.Quantity == 0)
            {
                Console.WriteLine("Produkt niedostępny. Wybierz inny produkt.");
                _machine.ChangeState(new HasMoney(_machine));
                return;
            }

            if (_machine.InsertedMoney < product.Price)
            {
                Console.WriteLine($"Za mało środków: {product.Name} kosztuje {product.Price} zł, kredyt: {_machine.InsertedMoney} zł.");
                _machine.ChangeState(new HasMoney(_machine));
                return;
            }

            product.Quantity--;
            int change = _machine.InsertedMoney - product.Price;
            _machine.InsertedMoney = 0;
            Console.WriteLine($"Wydaję produkt: {product.Name}.");
            if (change > 0)
            {
                Console.WriteLine($"Wydaję resztę: {change} zł.");
            }
            _machine.ChangeState(new WaitingForMoney(_machine));
        }

        public override void ReturnMoney()
        {
            Console.WriteLine("Trwa realizacja transakcji, poczekaj.");
        }
    }
}
