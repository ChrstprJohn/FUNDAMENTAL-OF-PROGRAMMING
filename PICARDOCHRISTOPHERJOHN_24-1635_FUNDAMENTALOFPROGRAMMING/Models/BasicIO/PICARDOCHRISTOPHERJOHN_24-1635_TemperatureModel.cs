namespace PICARDOCHRISTOPHERJOHN_24_1635_FUNDAMENTALOFPROGRAMMING.Models.BasicIO;

public class PICARDOCHRISTOPHERJOHN_24_1635_TemperatureModel
{
    public double? Value { get; set; }

    public string Direction { get; set; } = "c-to-f";

    public string? Result { get; private set; }

    public void Calculate()
    {
        double temperature = Value.GetValueOrDefault();
        if (Direction == "c-to-f")
            Result = $"{temperature * 9 / 5 + 32:F2} °F";
        else
            Result = $"{(temperature - 32) * 5 / 9:F2} °C";
    }
}
