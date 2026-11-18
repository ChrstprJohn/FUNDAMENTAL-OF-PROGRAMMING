namespace PICARDOCHRISTOPHERJOHN_24_1635_FUNDAMENTALOFPROGRAMMING.Models.BasicIO;

public class PICARDOCHRISTOPHERJOHN_24_1635_BmiModel
{
    public double? Weight { get; set; }

    public double? Height { get; set; }

    public string? Result { get; private set; }

    public void Calculate()
    {
        double heightInMetres = Height.GetValueOrDefault() / 100;
        double bmi = Weight.GetValueOrDefault() / (heightInMetres * heightInMetres);
        Result = $"BMI: {bmi:F2} kg/m²";
    }
}
