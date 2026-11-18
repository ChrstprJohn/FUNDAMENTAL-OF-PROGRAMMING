namespace PICARDOCHRISTOPHERJOHN_24_1635_FUNDAMENTALOFPROGRAMMING.Models.NestedIfElse;

public class PICARDOCHRISTOPHERJOHN_24_1635_LargestNumberModel
{
    public int? First { get; set; }

    public int? Second { get; set; }

    public int? Third { get; set; }

    public string? Result { get; private set; }

    public void Calculate()
    {
        int first = First.GetValueOrDefault();
        int second = Second.GetValueOrDefault();
        int third = Third.GetValueOrDefault();
        int largest;
        if (first >= second)
        {
            if (first >= third)
                largest = first;
            else
                largest = third;
        }
        else
        {
            if (second >= third)
                largest = second;
            else
                largest = third;
        }
        Result = $"Largest number: {largest}";
    }
}
