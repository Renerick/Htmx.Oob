using Microsoft.AspNetCore.Mvc;

namespace Htmx.Oob.Example.Controllers;

[Route("test-controller")]
public class TestController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet("/partial")]
    public IActionResult PartialAction(string? swap)
    {
        return this.OobView(
            PartialView("_TestPartial")
                .WithOob()
                .AddPartial("_TestPartial", swap ?? "true")
        );
    }

    [HttpGet("/vc")]
    public IActionResult ViewComponentAction(string? swap)
    {
        return this.OobView(
            ViewComponent("Test")
                .WithOob()
                .AddViewComponent("Test", swap ?? "true")
        );
    }

    [HttpGet("/partial/hx-partial")]
    public IActionResult PartialInFragmentAction(string? swap)
    {
        return this.OobView(
            PartialView("_TestPartial")
                .WithOob()
                .AddHxPartial(PartialView("_TestPartial"), target: "#partial-oob", swap: swap ?? "innerHTML")
        );
    }

    [HttpGet("/vc/hx-partial")]
    public IActionResult ViewComponentInFragmentAction(string? swap)
    {
        return this.OobView(
            ViewComponent("Test")
                .WithOob()
                .AddHxPartial(ViewComponent("Test"), target: "#vc-oob", swap: swap ?? "innerHTML")
        );
    }
}
