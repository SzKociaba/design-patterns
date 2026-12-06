namespace Zadanie
{
    public class Program
    {
        static void Main(string[] args)
        {
            JpegImage jpg = new JpegImage();
            jpg.Load("testowy_jpeg.jpg");
            jpg.Display();

            PngImage png = new PngImage();
            png.Load("testowy_png.png");
            png.Display();

            GifHandler gifHandler = new GifHandler();
            GifImageAdapter gifAdapter = new GifImageAdapter(gifHandler);
            gifAdapter.Load("testowy_gif.gif");
            gifAdapter.Display();
        }
    }
}
