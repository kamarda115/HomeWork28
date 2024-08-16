namespace ex2;

internal class Phone
{
    public static void ReceiveSms(MyMessage msg)
    {
        if (msg.MessageType == "sms")
        {
            Console.WriteLine($"Received SMS: {msg.Message}");
        }
    }
}