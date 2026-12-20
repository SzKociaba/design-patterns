namespace Zadanie
{
    public class Program
    {
        private static int _passed = 0;
        private static int _failed = 0;

        static void Main(string[] args)
        {
            // Scenariusze utworzone z pomocą AI
            Scenario("1. Zakup z odliczoną kwotą", () =>
            {
                var machine = NowyAutomat();
                machine.InsertMoney(5);
                Check(machine.CurrentState == nameof(HasMoney), "po włożeniu pieniędzy stan to HasMoney");
                machine.SelectProduct("Cola");
                Check(machine.CurrentState == nameof(WaitingForMoney), "po zakupie powrót do stanu początkowego");
                Check(machine.InsertedMoney == 0, "kredyt wyzerowany");
                Check(machine.GetProduct("Cola")!.Quantity == 1, "zapas Coli zmniejszony o 1");
            });

            Scenario("2. Zakup z resztą", () =>
            {
                var machine = NowyAutomat();
                machine.InsertMoney(10);
                machine.SelectProduct("Woda");
                Check(machine.CurrentState == nameof(WaitingForMoney), "powrót do stanu początkowego");
                Check(machine.InsertedMoney == 0, "reszta wydana, kredyt wyzerowany");
            });

            Scenario("3. Kilkukrotne wkładanie pieniędzy", () =>
            {
                var machine = NowyAutomat();
                machine.InsertMoney(2);
                machine.InsertMoney(2);
                machine.InsertMoney(1);
                Check(machine.InsertedMoney == 5, "automat sumuje włożone kwoty");
                machine.SelectProduct("Cola");
                Check(machine.GetProduct("Cola")!.Quantity == 1, "Cola wydana");
            });

            Scenario("4. Za mało pieniędzy, potem dopłata", () =>
            {
                var machine = NowyAutomat();
                machine.InsertMoney(3);
                machine.SelectProduct("Cola");
                Check(machine.CurrentState == nameof(HasMoney), "powrót do wyboru produktu");
                Check(machine.InsertedMoney == 3, "kredyt bez zmian");
                Check(machine.GetProduct("Cola")!.Quantity == 2, "zapas bez zmian");
                machine.InsertMoney(2);
                machine.SelectProduct("Cola");
                Check(machine.CurrentState == nameof(WaitingForMoney), "po dopłacie zakup się udał");
            });

            Scenario("5. Produkt wyprzedany", () =>
            {
                var machine = NowyAutomat();
                machine.InsertMoney(10);
                machine.SelectProduct("Sok");
                Check(machine.CurrentState == nameof(HasMoney), "powrót do wyboru produktu");
                Check(machine.InsertedMoney == 10, "kredyt bez zmian");
            });

            Scenario("6. Nieznany produkt", () =>
            {
                var machine = NowyAutomat();
                machine.InsertMoney(10);
                machine.SelectProduct("Piwo");
                Check(machine.CurrentState == nameof(HasMoney), "powrót do wyboru produktu");
            });

            Scenario("7. Wyczerpanie zapasu", () =>
            {
                var machine = NowyAutomat();
                machine.InsertMoney(5);
                machine.SelectProduct("Cola");
                machine.InsertMoney(5);
                machine.SelectProduct("Cola");
                Check(machine.GetProduct("Cola")!.Quantity == 0, "zapas Coli wynosi 0");
                machine.InsertMoney(5);
                machine.SelectProduct("Cola");
                Check(machine.CurrentState == nameof(HasMoney), "trzecia Cola niedostępna");
                Check(machine.InsertedMoney == 5, "kredyt bez zmian");
            });

            Scenario("8. Wybór produktu bez pieniędzy", () =>
            {
                var machine = NowyAutomat();
                machine.SelectProduct("Cola");
                Check(machine.CurrentState == nameof(WaitingForMoney), "stan pozostaje WaitingForMoney");
                Check(machine.GetProduct("Cola")!.Quantity == 2, "zapas bez zmian");
            });

            Scenario("9. Zwrot pieniędzy", () =>
            {
                var machine = NowyAutomat();
                machine.InsertMoney(7);
                machine.ReturnMoney();
                Check(machine.CurrentState == nameof(WaitingForMoney), "powrót do stanu początkowego");
                Check(machine.InsertedMoney == 0, "kredyt wyzerowany");
            });

            Scenario("10. Zwrot pieniędzy, gdy nic nie włożono", () =>
            {
                var machine = NowyAutomat();
                machine.ReturnMoney();
                Check(machine.CurrentState == nameof(WaitingForMoney), "stan pozostaje WaitingForMoney");
            });

            Scenario("11. Wydanie bez wyboru produktu", () =>
            {
                var machine = NowyAutomat();
                machine.InsertMoney(5);
                machine.Dispense();
                Check(machine.CurrentState == nameof(HasMoney), "stan pozostaje HasMoney");
                Check(machine.InsertedMoney == 5, "kredyt bez zmian");
            });

            Console.WriteLine();
            Console.WriteLine($"Wynik: {_passed} OK, {_failed} FAIL");
        }

        private static VendingMachine NowyAutomat()
        {
            var machine = new VendingMachine();
            machine.AddProduct("Cola", 5, 2);
            machine.AddProduct("Woda", 3, 5);
            machine.AddProduct("Sok", 4, 0);
            return machine;
        }

        private static void Scenario(string name, Action body)
        {
            Console.WriteLine();
            Console.WriteLine($"=== {name}");
            body();
        }

        private static void Check(bool condition, string description)
        {
            if (condition) _passed++; else _failed++;
            Console.WriteLine($"  [{(condition ? "OK" : "FAIL")}] {description}");
        }
    }
}
