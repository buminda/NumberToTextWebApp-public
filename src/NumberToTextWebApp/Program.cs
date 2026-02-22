using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<NumberToTextConverter>();
var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapPost("/api/number-to-text",
    ([FromBody] ConvertRequest request, [FromServices] NumberToTextConverter converter) =>
{

    if (request is null || string.IsNullOrWhiteSpace(request.Input))
        return Results.BadRequest(new ConvertResponse(false, "", "Input is required."));

    try
    {
        var result = converter.ConvertCurrencyToText(request.Input);
        return Results.Ok(new ConvertResponse(true, result, null));
    }
    catch (FormatException ex)
    {
        return Results.BadRequest(new ConvertResponse(false, "", ex.Message));
    }
    catch (ArgumentOutOfRangeException ex)
    {
        return Results.BadRequest(new ConvertResponse(false, "", ex.Message));
    }
    catch (Exception ex)
    {
        return Results.Problem( title: "Unexpected Error Occurred", detail: "Internal Server Error", statusCode: StatusCodes.Status500InternalServerError);
    }
});

app.Run();


public record ConvertRequest(string Input);
public record ConvertResponse(bool Ok, string Output, string? Error);