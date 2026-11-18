using Microsoft.AspNetCore.Mvc;
using PICARDOCHRISTOPHERJOHN_24_1635_FUNDAMENTALOFPROGRAMMING.Models.Arrays;

namespace PICARDOCHRISTOPHERJOHN_24_1635_FUNDAMENTALOFPROGRAMMING.Controllers;

public class PICARDOCHRISTOPHERJOHN_24_1635_ArraysController : Controller
{
    [HttpGet("/arrays")]
    public IActionResult Index()
    {
        return View("PICARDOCHRISTOPHERJOHN_24-1635_arrays", new PICARDOCHRISTOPHERJOHN_24_1635_ArraysPageModel());
    }

    [HttpPost("/array-sum")]
    public IActionResult Sum(PICARDOCHRISTOPHERJOHN_24_1635_ArraySumModel Sum)
    {
        ValidateEntries(Sum.Numbers, "Sum.Numbers", 5, "Fill all five array elements.");

        if (ModelState.IsValid)
            Sum.Calculate();

        var inputs = Sum.Numbers ?? [];
        if (inputs.Length < 5)
        {
            Array.Resize(ref inputs, 5);
            Sum.Numbers = inputs;
        }

        var pageModel = new PICARDOCHRISTOPHERJOHN_24_1635_ArraysPageModel();
        pageModel.Sum = Sum;
        return View("PICARDOCHRISTOPHERJOHN_24-1635_arrays", pageModel);
    }

    [HttpPost("/array-largest")]
    public IActionResult Largest(PICARDOCHRISTOPHERJOHN_24_1635_ArrayLargestModel Largest)
    {
        ValidateEntries(Largest.Numbers, "Largest.Numbers", 5, "Fill all five array elements.");

        if (ModelState.IsValid)
            Largest.Calculate();

        var inputs = Largest.Numbers ?? [];
        if (inputs.Length < 5)
        {
            Array.Resize(ref inputs, 5);
            Largest.Numbers = inputs;
        }

        var pageModel = new PICARDOCHRISTOPHERJOHN_24_1635_ArraysPageModel();
        pageModel.Largest = Largest;
        return View("PICARDOCHRISTOPHERJOHN_24-1635_arrays", pageModel);
    }

    [HttpPost("/row-column-totals")]
    public IActionResult Totals(PICARDOCHRISTOPHERJOHN_24_1635_MatrixTotalsModel Totals)
    {
        ValidateEntries(Totals.Cells, "Totals.Cells", 9, "Fill all nine array cells.");

        if (ModelState.IsValid)
            Totals.Calculate();
        var cells = Totals.Cells ?? [];
        if (cells.Length < 9)
        {
            Array.Resize(ref cells, 9);
            Totals.Cells = cells;
        }
        var pageModel = new PICARDOCHRISTOPHERJOHN_24_1635_ArraysPageModel();
        pageModel.Totals = Totals;
        return View("PICARDOCHRISTOPHERJOHN_24-1635_arrays", pageModel);
    }

    [HttpPost("/highest-lowest")]
    public IActionResult Extremes(PICARDOCHRISTOPHERJOHN_24_1635_MatrixExtremesModel Extremes)
    {
        ValidateEntries(Extremes.Cells, "Extremes.Cells", 4, "Fill all four array cells.");

        if (ModelState.IsValid)
            Extremes.Calculate();
        var cells = Extremes.Cells ?? [];
        if (cells.Length < 4)
        {
            Array.Resize(ref cells, 4);
            Extremes.Cells = cells;
        }
        var pageModel = new PICARDOCHRISTOPHERJOHN_24_1635_ArraysPageModel();
        pageModel.Extremes = Extremes;
        return View("PICARDOCHRISTOPHERJOHN_24-1635_arrays", pageModel);
    }

    [HttpPost("/multiplication-grid")]
    public IActionResult Grid(PICARDOCHRISTOPHERJOHN_24_1635_MultiplicationGridModel Grid)
    {
        if (Grid.Rows is not (>= 1 and <= 10))
            ModelState.AddModelError(nameof(Grid) + "." + nameof(Grid.Rows), "Enter a number from 1 to 10.");
        if (Grid.Columns is not (>= 1 and <= 10))
            ModelState.AddModelError(nameof(Grid) + "." + nameof(Grid.Columns), "Enter a number from 1 to 10.");

        if (ModelState.IsValid)
            Grid.Calculate();
        var pageModel = new PICARDOCHRISTOPHERJOHN_24_1635_ArraysPageModel();
        pageModel.Grid = Grid;
        return View("PICARDOCHRISTOPHERJOHN_24-1635_arrays", pageModel);
    }

    private void ValidateEntries(int?[]? entries, string field, int expectedLength, string lengthError)
    {
        if (entries is null || entries.Length != expectedLength)
        {
            ModelState.AddModelError($"{field}[0]", lengthError);
            return;
        }

        for (int index = 0; index < entries.Length; index++)
        {
            if (entries[index] is not (>= -1000 and <= 1000))
                ModelState.AddModelError($"{field}[{index}]", "Enter a whole number from -1000 to 1000.");
        }
    }
}
