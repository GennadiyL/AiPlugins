using Business.Models.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Shared.Contracts;

namespace TemplateSolution.WebApi;

/// <summary>
/// Defines the Web API exception handler.
/// Logs unhandled exceptions and converts known business failures into HTTP problem details.
/// ASP.NET Core resolves the handler from dependency injection during exception processing.
/// It recognizes business exceptions without exposing concrete business implementations.
/// It does not throw business exceptions or implement service validation.
/// </summary>
internal sealed class WebApiExceptionHandler
{
	private readonly ISharedContext _sharedContext;

	public WebApiExceptionHandler(ISharedContext sharedContext)
	{
		_sharedContext = sharedContext;
	}

	public static Task HandleAsync(HttpContext context)
	{
		WebApiExceptionHandler handler = context.RequestServices.GetRequiredService<WebApiExceptionHandler>();
		Exception error = context.Features.GetRequiredFeature<IExceptionHandlerFeature>().Error;
		return handler.WriteErrorAsync(context, error);
	}

	private Task WriteErrorAsync(HttpContext context, Exception error)
	{
		_sharedContext.LogService.Error(error);

		int statusCode = error is InvalidAuditEventSearchException ?
			StatusCodes.Status400BadRequest :
			StatusCodes.Status500InternalServerError;
		context.Response.StatusCode = statusCode;
		ProblemDetails problem = new()
		{
			Status = statusCode,
			Title = statusCode == StatusCodes.Status500InternalServerError ?
				"An unexpected error occurred." :
				error.Message
		};

		return context.Response.WriteAsJsonAsync(problem, context.RequestAborted);
	}
}
