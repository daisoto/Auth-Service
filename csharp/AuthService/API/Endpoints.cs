using Application.Services;
using Microsoft.AspNetCore.Identity.Data;

namespace API;

public static class Endpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/auth");

        group.MapPost("/register", Register)
             .Produces(StatusCodes.Status200OK)
             .Produces(StatusCodes.Status400BadRequest);
        
        group.MapPost("/login", Login)
             .Produces(StatusCodes.Status200OK)
             .Produces(StatusCodes.Status401Unauthorized);
    }

    private static async Task<IResult> Register(Request request, AuthService authService)
    {
        var result = await authService.RegisterAsync(request.Login, request.Password);
        return result.IsSuccess ? Results.Ok() : Results.BadRequest(result.Error);
    }

    private static async Task<IResult> Login(Request request, AuthService authService)
    {
        var result = await authService.LoginAsync(request.Login, request.Password);
        return result.IsSuccess ? Results.Ok(result.Value) : Results.Unauthorized();
    }
        
    public record Request(string Login, string Password);
}