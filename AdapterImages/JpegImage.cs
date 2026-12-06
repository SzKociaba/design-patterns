namespace Zadanie
{
    public class JpegImage : IImage
    {
        public void Load(String filename)
        {
            System.Console.WriteLine($"Ładuję plik JPEG: {filename}");
        }

        public void Display()
        {
            System.Console.WriteLine("Wyświetlam plik JPEG...");
        }
    }
}