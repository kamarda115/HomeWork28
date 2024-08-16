namespace ex2;

internal class Mail
{
    public static void ReceiveMail(MyMessage msg)
    {
        if (msg.MessageType == "email")
        {
            Console.WriteLine($"Received Email: {msg.Message}");
        }
    }
}