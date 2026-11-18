namespace PICARDOCHRISTOPHERJOHN_24_1635_FUNDAMENTALOFPROGRAMMING.Models.NestedIfElse;

public class PICARDOCHRISTOPHERJOHN_24_1635_NumberCheckModel
{
    public int? Value { get; set; }

    public string? Result { get; private set; }

    public void Calculate()
    {
        int number = Value.GetValueOrDefault();
        if (number >= 0)
        {
            if (number == 0)
                Result = "The number is zero.";
            else
                Result = "The number is positive.";
        }
        else
        {
            Result = "The number is negative.";
        }
    }
}
