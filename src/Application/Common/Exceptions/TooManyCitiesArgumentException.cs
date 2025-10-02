namespace Framna.Application.Common.Exceptions
{
    public class TooManyCitiesArgumentException : Exception
    {
        public TooManyCitiesArgumentException() : base("Cant process request, only up to 3 cities are allowed")
        {

        }
    }
}
