namespace ex1;

internal abstract class Program
{
    private delegate string StateDelegate();

    private static void Main()
    {
        Lamp lamp = new Lamp { TurnedOn = true };
        Cat cat = new Cat();

        StateDelegate stateDelegate = lamp.GetLampStatus;
        stateDelegate += cat.WhatIdDoingNow;
        stateDelegate += Man.WhatHeIsDoingNow;

        ReadState(stateDelegate);
    }

    private static void ReadState(StateDelegate stateDelegate)
    {
        foreach (StateDelegate del in stateDelegate.GetInvocationList())
        {
            Console.WriteLine(del());
        }
    }
}