namespace Zadanie
{
    public class Program
    {
        private static int _passed = 0;
        private static int _failed = 0;

        static void Main(string[] args)
        {
            // Scenariusze uzupełnione z uzyciem AI
            Scenario("1. Poprawna ścieżka: karta -> PIN -> wypłata", () =>
            {
                var atm = new Context();
                atm.InsertCard();
                Check(atm.CurrentState == nameof(CardInserted), "po włożeniu karty stan to CardInserted");
                atm.InsertPin();
                Check(atm.CurrentState == nameof(PinInserted), "po PIN-ie stan to PinInserted");
                atm.WithdrawCash();
                Check(atm.Statement() == 0, "środki zostały wypłacone (saldo = 0)");
            });

            Scenario("2. Wypłata bez karty", () =>
            {
                var atm = new Context();
                atm.WithdrawCash();
                Check(atm.CurrentState == nameof(NoCard), "stan pozostaje NoCard");
                Check(atm.Statement() == 100, "saldo bez zmian");
            });

            Scenario("3. PIN bez karty", () =>
            {
                var atm = new Context();
                atm.InsertPin();
                Check(atm.CurrentState == nameof(NoCard), "stan pozostaje NoCard");
            });

            Scenario("4. Zwrot karty, gdy nie ma karty", () =>
            {
                var atm = new Context();
                atm.EjectCard();
                Check(atm.CurrentState == nameof(NoCard), "stan pozostaje NoCard");
            });

            Scenario("5. Ponowne włożenie karty", () =>
            {
                var atm = new Context();
                atm.InsertCard();
                atm.InsertCard();
                Check(atm.CurrentState == nameof(CardInserted), "stan pozostaje CardInserted");
            });

            Scenario("6. Wypłata bez PIN-u", () =>
            {
                var atm = new Context();
                atm.InsertCard();
                atm.WithdrawCash();
                Check(atm.CurrentState == nameof(CardInserted), "stan pozostaje CardInserted");
                Check(atm.Statement() == 100, "saldo bez zmian");
            });

            Scenario("7. Zwrot karty po włożeniu", () =>
            {
                var atm = new Context();
                atm.InsertCard();
                atm.EjectCard();
                Check(atm.CurrentState == nameof(NoCard), "stan to NoCard");
            });

            Scenario("8. Zwrot karty po wprowadzeniu PIN-u", () =>
            {
                var atm = new Context();
                atm.InsertCard();
                atm.InsertPin();
                atm.EjectCard();
                Check(atm.CurrentState == nameof(NoCard), "stan to NoCard");
            });

            Scenario("9. Ponowne wprowadzenie PIN-u", () =>
            {
                var atm = new Context();
                atm.InsertCard();
                atm.InsertPin();
                atm.InsertPin();
                Check(atm.CurrentState == nameof(PinInserted), "stan pozostaje PinInserted");
            });

            Scenario("10. Wyczerpanie środków -> NoCash", () =>
            {
                var atm = new Context();
                atm.InsertCard();
                atm.InsertPin();
                atm.WithdrawCash();
                atm.WithdrawCash();
                Check(atm.CurrentState == nameof(NoCash), "po drugiej wypłacie stan to NoCash");
            });

            Scenario("11. Stan NoCash: wypłata nic nie zmienia", () =>
            {
                var atm = BrakSrodkow();
                atm.WithdrawCash();
                Check(atm.CurrentState == nameof(NoCash), "stan pozostaje NoCash");
                Check(atm.Statement() == 0, "saldo pozostaje 0");
            });

            Scenario("12. Stan NoCash: zwrot karty", () =>
            {
                var atm = BrakSrodkow();
                atm.EjectCard();
                Check(atm.CurrentState == nameof(NoCard), "karta zwrócona, stan to NoCard");
            });

            Console.WriteLine();
            Console.WriteLine($"Wynik: {_passed} OK, {_failed} FAIL");
        }

        // Bankomat doprowadzony do stanu NoCash (karta włożona, PIN podany, środki wyczerpane).
        private static Context BrakSrodkow()
        {
            var atm = new Context();
            atm.InsertCard();
            atm.InsertPin();
            atm.WithdrawCash();
            atm.WithdrawCash();
            return atm;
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
