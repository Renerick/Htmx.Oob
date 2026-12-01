using Microsoft.AspNetCore.Mvc;

public interface IOobItem
{
    string Swap { get; }
}
public record OobDelete(string Id) : IOobItem
{
    public string Swap => "delete";
}

public record OobPartial(string ViewName, object? Model = null, string Swap = "true") : IOobItem;

[NonViewComponent]
public record OobViewComponent(string Swap = "true") : IOobItem
{
    public string? ViewComponentName { get; }

    public Type? ViewComponentType { get; }

    public object? Arguments { get; set; }

    public OobViewComponent(string viewComponentName, object? arguments = null, string swap = "true") : this(swap)
    {
        ViewComponentName = viewComponentName;
        Arguments = arguments;
    }

    public OobViewComponent(Type viewComponentType, object? arguments = null, string swap = "true") : this(swap)
    {
        ViewComponentType = viewComponentType;
        Arguments = arguments;
    }
}

public record HxPartial(object? view, string target, string swap = "true") : IOobItem
{
    public string Swap => swap;
}