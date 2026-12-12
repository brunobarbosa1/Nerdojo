using System.Text.Json;
using Service.Kanban.Study.BuildingBlocks.Application.Validation;
using Microsoft.AspNetCore.Mvc;

namespace Service.Kanban.Study.API.Configuration.Errors;

internal static class InvalidRequestResponse
{
    private const string Title = "Dados inválidos";

    private const string Detail = "Confira os campos e tente de novo.";

    private const string WholeBody = "corpo";

    private const string JsonPathRoot = "$.";

    private static readonly string[] MalformedValue = ["O valor não é válido."];

    public static ProblemDetails ProblemFor(InvalidCommandException exception) =>
        Problem(exception.ErrorsByProperty.Select(property => (property.Key, property.Value)));

    public static IActionResult ForMalformedRequest(ActionContext context) =>
        new BadRequestObjectResult(Problem(context.ModelState
            .Where(entry => entry.Value is { Errors.Count: > 0 })
            .Select(entry => (entry.Key, MalformedValue))))
        {
            ContentTypes = { "application/problem+json" },
        };

    private static ValidationProblemDetails Problem(IEnumerable<(string Property, string[] Messages)> errors) =>
        new(errors.GroupBy(error => FieldName(error.Property)).ToDictionary(
            field => field.Key,
            field => field.SelectMany(error => error.Messages).Distinct().ToArray()))
        {
            Status = StatusCodes.Status400BadRequest,
            Title = Title,
            Detail = Detail,
        };

    private static string FieldName(string property)
    {
        var name = property.StartsWith(JsonPathRoot, StringComparison.Ordinal) ? property[JsonPathRoot.Length..] : property;

        return name.Length == 0 || name is "$" or "request" ? WholeBody : JsonNamingPolicy.CamelCase.ConvertName(name);
    }
}
