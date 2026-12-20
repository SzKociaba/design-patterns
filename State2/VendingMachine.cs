namespace Zadanie
{
    public class VendingMachine // Context
    {
        private State _state;
        private Dictionary<string, Product> _products = new Dictionary<string, Product>();

        public int InsertedMoney { get; set; }
        public string? SelectedProduct { get; set; }

        public VendingMachine()
        {
            _state = new WaitingForMoney(this);
        }

        public string CurrentState => _state.GetType().Name;

        public void InsertMoney(int amount) => _state.InsertMoney(amount);
        public void SelectProduct(string name) => _state.SelectProduct(name);
        public void Dispense() => _state.Dispense();
        public void ReturnMoney() => _state.ReturnMoney();

        public void ChangeState(State state)
        {
            _state = state;
        }

        public void AddProduct(string name, int price, int quantity)
        {
            _products[name] = new Product(name, price, quantity);
        }

        public Product? GetProduct(string name)
        {
            return _products.TryGetValue(name, out var product) ? product : null;
        }
    }
}
