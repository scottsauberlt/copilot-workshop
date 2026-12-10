using System.ComponentModel.DataAnnotations;

namespace HrApp.Endpoints;

public static class ValidationHelper
{
    /// <summary>
    /// Runs DataAnnotations validation and returns a ValidationProblem result when the model is invalid.
    /// </summary>
    public static IResult? Validate(object model)
    {
        var results = new List<ValidationResult>();
        if (Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true))
        {
            return null;
        }

        var errors = results
            .SelectMany(r => r.MemberNames.DefaultIfEmpty(string.Empty), (r, member) => (member, r.ErrorMessage ?? "Invalid value."))
            .GroupBy(x => x.member)
            .ToDictionary(g => g.Key, g => g.Select(x => x.Item2).ToArray());

        return Results.ValidationProblem(errors);
    }
}
