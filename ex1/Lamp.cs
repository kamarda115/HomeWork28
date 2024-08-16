namespace ex1;

internal class Lamp
{
    public bool TurnedOn { get; init; }

    public string GetLampStatus()
    {
        return TurnedOn ? "Lamp is on" : "Lamp is off";
    }
}