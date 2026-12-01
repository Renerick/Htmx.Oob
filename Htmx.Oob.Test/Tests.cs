using Htmx.Oob.Example.Controllers;
using Htmx.Oob.Example.Pages;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;
using Shouldly;
using RouteData = Microsoft.AspNetCore.Routing.RouteData;

namespace Htmx.Oob.Test;

public class Tests
{
    public static IEnumerable<object?[]> Swaps = new List<object?[]>()
    {
        new object?[] { null, "true" },
        new object?[] { "true", "true" },
        new object?[] { "beforebegin", "beforebegin" },
        new object?[] { "afterbegin", "afterbegin" },
        new object?[] { "beforeend", "beforeend" },
        new object?[] { "afterend", "afterend" },
        new object?[] { "outerHTML", "outerHTML" },
        new object?[] { "innerHTML", "innerHTML" },
        new object?[] { "none", "none" },
        new object?[] { "delete", "delete" },
        new object?[] { "delete:#123", "delete:#123" },
    };

    public static TheoryData<string?, string> HxPartialSwaps { get; } = new()
    {
        { null, "innerHTML" },
        { "innerHTML", "innerHTML" },
        { "beforebegin", "beforebegin" },
        { "afterbegin", "afterbegin" },
        { "beforeend", "beforeend" },
        { "afterend", "afterend" },
        { "none", "none" },
        { "delete", "delete" },
    };

    [Theory]
    [MemberData(nameof(Swaps))]
    public void ControllerPartialTests(string? input, string swap)
    {
        var controller = new TestController();
        var result = controller.PartialAction(input);

        var partialResult = result.ShouldBeOfType<PartialViewResult>();
        var model = partialResult.Model.ShouldBeOfType<HtmxOobBuilder>();
        model.MainResult.ShouldBeOfType<PartialViewResult>();
        var oobItem = model.OobItems.ShouldHaveSingleItem();

        oobItem.ShouldBeOfType<OobPartial>().Swap.ShouldBe(swap);
    }

    [Theory]
    [MemberData(nameof(Swaps))]
    public void ControllerViewComponentsTests(string? input, string swap)
    {
        var controller = new TestController();
        var result = controller.ViewComponentAction(input);

        var partialResult = result.ShouldBeOfType<PartialViewResult>();
        var model = partialResult.Model.ShouldBeOfType<HtmxOobBuilder>();
        model.MainResult.ShouldBeOfType<ViewComponentResult>();
        var oobItem = model.OobItems.ShouldHaveSingleItem();

        oobItem.ShouldBeOfType<OobViewComponent>().Swap.ShouldBe(swap);
    }

    [Theory]
    [MemberData(nameof(Swaps))]
    public void PagePartialTests(string? input, string swap)
    {
        var page = CreatePage();
        var result = page.OnGetPartial(input);

        var partialResult = result.ShouldBeOfType<PartialViewResult>();
        var model = partialResult.Model.ShouldBeOfType<HtmxOobBuilder>();
        model.MainResult.ShouldBeOfType<PartialViewResult>();
        var oobItem = model.OobItems.ShouldHaveSingleItem();

        oobItem.ShouldBeOfType<OobPartial>().Swap.ShouldBe(swap);
    }

    [Theory]
    [MemberData(nameof(Swaps))]
    public void PageViewComponentsTests(string? input, string swap)
    {
        var page = CreatePage();
        var result = page.OnGetViewComponent(input);

        var partialResult = result.ShouldBeOfType<PartialViewResult>();
        var model = partialResult.Model.ShouldBeOfType<HtmxOobBuilder>();
        model.MainResult.ShouldBeOfType<ViewComponentResult>();
        var oobItem = model.OobItems.ShouldHaveSingleItem();

        oobItem.ShouldBeOfType<OobViewComponent>().Swap.ShouldBe(swap);
    }

    [Theory]
    [MemberData(nameof(HxPartialSwaps))]
    public void ControllerPartialInFragmentTests(string? input, string swap)
    {
        var controller = new TestController();
        var result = controller.PartialInFragmentAction(input);

        var view = AssertHxPartial<PartialViewResult>(result, "#partial-oob", swap);
        view.ViewName.ShouldBe("_TestPartial");
    }

    [Theory]
    [MemberData(nameof(HxPartialSwaps))]
    public void ControllerViewComponentInFragmentTests(string? input, string swap)
    {
        var controller = new TestController();
        var result = controller.ViewComponentInFragmentAction(input);

        var view = AssertHxPartial<ViewComponentResult>(result, "#vc-oob", swap);
        view.ViewComponentName.ShouldBe("Test");
    }

    [Theory]
    [MemberData(nameof(HxPartialSwaps))]
    public void PagePartialInFragmentTests(string? input, string swap)
    {
        var page = CreatePage();
        var result = page.OnGetPartialInFragment(input);

        var view = AssertHxPartial<PartialViewResult>(result, "#partial-oob", swap);
        view.ViewName.ShouldBe("_TestPartial");
    }

    [Theory]
    [MemberData(nameof(HxPartialSwaps))]
    public void PageViewComponentInFragmentTests(string? input, string swap)
    {
        var page = CreatePage();
        var result = page.OnGetViewComponentInFragment(input);

        var view = AssertHxPartial<ViewComponentResult>(result, "#vc-oob", swap);
        view.ViewComponentName.ShouldBe("Test");
    }

    private static T AssertHxPartial<T>(IActionResult result, string target, string swap) where T : IActionResult
    {
        var partialResult = result.ShouldBeOfType<PartialViewResult>();
        partialResult.ViewName.ShouldBe("OobView");

        var model = partialResult.Model.ShouldBeOfType<HtmxOobBuilder>();
        model.MainResult.ShouldBeOfType<T>();
        var fragment = model.OobItems.ShouldHaveSingleItem().ShouldBeOfType<HxPartial>();
        fragment.target.ShouldBe(target);
        fragment.Swap.ShouldBe(swap);
        return fragment.view.ShouldBeOfType<T>();
    }

    private static TestPage CreatePage()
    {
        var httpContext = new DefaultHttpContext();
        var modelState = new ModelStateDictionary();
        var actionContext = new ActionContext(httpContext, new RouteData(), new PageActionDescriptor(), modelState);
        var modelMetadataProvider = new EmptyModelMetadataProvider();
        var viewData = new ViewDataDictionary(modelMetadataProvider, modelState);
        var tempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>());
        var pageContext = new PageContext(actionContext)
        {
            ViewData = viewData
        };
        return new TestPage()
        {
            MetadataProvider = modelMetadataProvider,
            PageContext = pageContext,
            TempData = tempData,
            Url = new UrlHelper(actionContext)
        };
    }
}
