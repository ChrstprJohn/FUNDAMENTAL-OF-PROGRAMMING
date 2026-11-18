namespace PICARDOCHRISTOPHERJOHN_24_1635_FUNDAMENTALOFPROGRAMMING.Models.BasicIO;

public class PICARDOCHRISTOPHERJOHN_24_1635_CircleModel
{
    public double? Radius { get; set; }

    public string? Result { get; private set; }

    public void Calculate()
    {
        double radius = Radius.GetValueOrDefault();
        double area = Math.PI * radius * radius;
        double circumference = 2 * Math.PI * radius;
        Result = $"Area: {area:F2} square units; Circumference: {circumference:F2} units";
    }
}
