namespace Zadanie
{
    public class GifImageAdapter : IImage
    {
        private readonly GifHandler _gifHandler;

        public GifImageAdapter(GifHandler gifHandler)
        {
            _gifHandler = gifHandler;
        }

        public void Load(String filename)
        {
            _gifHandler.OpenFile(filename);
        }

        public void Display()
        {
            _gifHandler.RenderGif();
        }
    }
}