namespace PICARDOCHRISTOPHERJOHN_24_1635_FUNDAMENTALOFPROGRAMMING.Models.Arrays;

public class PICARDOCHRISTOPHERJOHN_24_1635_ArrayLargestModel
{
    public int?[] Numbers { get; set; } = [1, 2, 3, 4, 5];

    public string? ArrayContents { get; private set; }

    public string? Result { get; private set; }

    private int[] PopulateArray()
    {
        int[] numbers = new int[5];
        for (int index = 0; index < numbers.Length; index++)
            numbers[index] = Numbers[index].GetValueOrDefault();

        ArrayContents = "int[] numbers = { " + string.Join(", ", numbers) + " };";
        return numbers;
    }

    public void Calculate()
    {
        int[] numbers = PopulateArray();
        int largest = numbers[0];
        foreach (int number in numbers)
        {
            if (number > largest)
                largest = number;
        }
        Result = $"Largest value: {largest}";
    }
}
