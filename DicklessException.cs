namespace Dickless.Sdk;

public class DicklessException : Exception
{
    public string Code { get; }
    public DicklessException(string message, string code) : base(message)
    {
        Code = code;
    }
}
