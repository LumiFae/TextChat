namespace TextChat.API.Features;

public class UIException : Exception
{
    public UIException(string msg) : base(msg)
    {
    }
}