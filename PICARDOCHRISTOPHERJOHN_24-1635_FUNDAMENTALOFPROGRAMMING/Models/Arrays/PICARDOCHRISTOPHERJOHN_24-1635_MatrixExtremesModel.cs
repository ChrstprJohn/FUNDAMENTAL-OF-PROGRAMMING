namespace PICARDOCHRISTOPHERJOHN_24_1635_FUNDAMENTALOFPROGRAMMING.Models.Arrays;

public class PICARDOCHRISTOPHERJOHN_24_1635_MatrixExtremesModel
{
    public int?[] Cells { get; set; } = [10, 20, 30, 40];
    public string? ArrayContents { get; private set; }
    public string? Result { get; private set; }

    private int[,] PopulateArray()
    {
        int[,] numbers = new int[2, 2];
        for (int row = 0; row < 2; row++)
        {
            for (int column = 0; column < 2; column++)
                numbers[row, column] = Cells[row * 2 + column].GetValueOrDefault();
        }
        ArrayContents = "int[,] numbers = { { " + numbers[0, 0] + ", " + numbers[0, 1]
            + " }, { " + numbers[1, 0] + ", " + numbers[1, 1] + " } };";
        return numbers;
    }

    public void Calculate()
    {
        int[,] numbers = PopulateArray();
        int highest = numbers[0, 0];
        int lowest = numbers[0, 0];
        for (int row = 0; row < 2; row++)
        {
            for (int column = 0; column < 2; column++)
            {
                if (numbers[row, column] > highest) highest = numbers[row, column];
                if (numbers[row, column] < lowest) lowest = numbers[row, column];
            }
        }
        var highPositions = new List<string>();
        var lowPositions = new List<string>();
        for (int row = 0; row < 2; row++)
        {
            for (int column = 0; column < 2; column++)
            {
                string position = $"numbers[{row},{column}]";
                if (numbers[row, column] == highest) highPositions.Add(position);
                if (numbers[row, column] == lowest) lowPositions.Add(position);
            }
        }
        Result = $"Highest: {highest} at {string.Join("; ", highPositions)}\nLowest: {lowest} at {string.Join("; ", lowPositions)}";
    }
}
