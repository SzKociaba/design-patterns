namespace Zadanie
{
    public class PngImage : IImage
    {
        public void Load(String filename)
        {
            System.Console.WriteLine($"Ładuję plik PNG: {filename}");
        }

        public void Display()
        {
            System.Console.WriteLine($"Wyświetlam plik PNG...");
        }
    }
}