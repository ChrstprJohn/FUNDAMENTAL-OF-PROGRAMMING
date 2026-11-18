using Microsoft.AspNetCore.Mvc;
using PICARDOCHRISTOPHERJOHN_24_1635_FUNDAMENTALOFPROGRAMMING.Models.Loops;

namespace PICARDOCHRISTOPHERJOHN_24_1635_FUNDAMENTALOFPROGRAMMING.Controllers;

public class PICARDOCHRISTOPHERJOHN_24_1635_LoopsController : Controller
{
    [HttpGet("/loops")]
    public IActionResult Index()
    {
        return View("PICARDOCHRISTOPHERJOHN_24-1635_loops", new PICARDOCHRISTOPHERJOHN_24_1635_LoopsPageModel());
    }

    [HttpPost("/multiplication-table")]
    public IActionResult Table(PICARDOCHRISTOPHERJOHN_24_1635_MultiplicationModel Table)
    {
        if (Table.Number is not (>= 1 and <= 100))
            ModelState.AddModelError(nameof(Table) + "." + nameof(Table.Number), "Enter a number from 1 to 100.");

        if (ModelState.IsValid)
            Table.Calculate();

        var pageModel = new PICARDOCHRISTOPHERJOHN_24_1635_LoopsPageModel();
        pageModel.Table = Table;
        return View("PICARDOCHRISTOPHERJOHN_24-1635_loops", pageModel);
    }

    [HttpPost("/count-to-n")]
    public IActionResult Count(PICARDOCHRISTOPHERJOHN_24_1635_CountModel Count)
    {
        if (Count.Limit is not (>= 1 and <= 20))
            ModelState.AddModelError(nameof(Count) + "." + nameof(Count.Limit), "Enter a number from 1 to 20.");

        if (ModelState.IsValid)
            Count.Calculate();

        var pageModel = new PICARDOCHRISTOPHERJOHN_24_1635_LoopsPageModel();
        pageModel.Count = Count;
        return View("PICARDOCHRISTOPHERJOHN_24-1635_loops", pageModel);
    }

    [HttpPost("/star-line")]
    public IActionResult StarLine(PICARDOCHRISTOPHERJOHN_24_1635_StarLineModel StarLine)
    {
        if (StarLine.Count is not (>= 1 and <= 50))
            ModelState.AddModelError(nameof(StarLine) + "." + nameof(StarLine.Count), "Enter a number from 1 to 50.");

        if (ModelState.IsValid)
            StarLine.Calculate();

        var pageModel = new PICARDOCHRISTOPHERJOHN_24_1635_LoopsPageModel();
        pageModel.StarLine = StarLine;
        return View("PICARDOCHRISTOPHERJOHN_24-1635_loops", pageModel);
    }

    [HttpPost("/countdown")]
    public IActionResult Countdown(PICARDOCHRISTOPHERJOHN_24_1635_CountdownModel Countdown)
    {
        if (Countdown.Start is not (>= 1 and <= 20))
            ModelState.AddModelError(nameof(Countdown) + "." + nameof(Countdown.Start), "Enter a number from 1 to 20.");

        if (ModelState.IsValid)
            Countdown.Calculate();

        var pageModel = new PICARDOCHRISTOPHERJOHN_24_1635_LoopsPageModel();
        pageModel.Countdown = Countdown;
        return View("PICARDOCHRISTOPHERJOHN_24-1635_loops", pageModel);
    }

    [HttpPost("/star-triangle")]
    public IActionResult StarTriangle(PICARDOCHRISTOPHERJOHN_24_1635_StarTriangleModel StarTriangle)
    {
        if (StarTriangle.Rows is not (>= 1 and <= 20))
            ModelState.AddModelError(nameof(StarTriangle) + "." + nameof(StarTriangle.Rows), "Enter a number from 1 to 20.");

        if (ModelState.IsValid)
            StarTriangle.Calculate();

        var pageModel = new PICARDOCHRISTOPHERJOHN_24_1635_LoopsPageModel();
        pageModel.StarTriangle = StarTriangle;
        return View("PICARDOCHRISTOPHERJOHN_24-1635_loops", pageModel);
    }
}
