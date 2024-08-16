namespace ex2;

internal abstract class Program
{
    private static void Main()
    {
        MessageManager messageManager = new MessageManager();

        messageManager.NewMessage += Phone.ReceiveSms;
        messageManager.NewMessage += Mail.ReceiveMail;

        Console.WriteLine("Enter message type (sms/email): ");
        string type = Console.ReadLine();

        Console.WriteLine("Enter message: ");
        string message = Console.ReadLine();

        MyMessage myMessage = new MyMessage(type, message);
        messageManager.SendMessage(myMessage);
    }
}