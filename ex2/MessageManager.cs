namespace ex2;

internal class MessageManager
{
    public delegate void NewMessageHandler(MyMessage msg);
    public event NewMessageHandler NewMessage;

    public void SendMessage(MyMessage msg)
    {
        NewMessage?.Invoke(msg);
    }
}