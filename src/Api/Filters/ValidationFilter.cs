using FluentValidation;

namespace Api.Filters;

public static class ValidationFilter
{
    public static async Task<object?> ValidateAsync<T>(T dto, IValidator<T> validator)
    {
        var result = await validator.ValidateAsync(dto);
        if (!result.IsValid)
        {
            return Results.ValidationProblem(result.ToDictionary());
        }
        return null;
    }
}
