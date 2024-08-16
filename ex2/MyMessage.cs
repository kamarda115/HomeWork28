namespace ex2;

internal class MyMessage
{
    public string MessageType { get; }
    public string Message { get; }

    public MyMessage(string type, string message)
    {
        MessageType = type;
        Message = message;
    }
}