using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;

namespace PlantTracker.Middleware;

public class DatabaseExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<DatabaseExceptionMiddleware> _logger;

    public DatabaseExceptionMiddleware(RequestDelegate next, ILogger<DatabaseExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogWarning(ex, "A database update error occurred.");
            await HandleDatabaseExceptionAsync(context, ex);
        }
    }

    private static Task HandleDatabaseExceptionAsync(HttpContext context, DbUpdateException exception)
    {
        context.Response.ContentType = "application/json";

        // Default to a general 400 Bad Request
        context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
        var message = "An error occurred while saving records.";

        // Check if the underlying root cause is a MySQL database error
        if (exception.InnerException is MySqlException mySqlEx)
        {
            // Error Code 1062 is MySQL's native code for ALL duplicate entry constraints
            if (mySqlEx.Number == 1062)
            {
                context.Response.StatusCode = (int)HttpStatusCode.Conflict; // 409 Conflict

                // Dynamically extract the name of the column causing the issue from the MySQL message
                // MySQL messages look like: Duplicate entry 'value' for key 'table.IX_Users_Email'
                var rawMessage = mySqlEx.Message;
                var keyName = ExtractKeyName(rawMessage);

                message = $"The value you provided violates a unique constraint on field: '{keyName}'.";
            }
        }

        var response = new { error = message };
        return context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }

    private static string ExtractKeyName(string message)
    {
        try
        {
            // Simple parsing to extract the property name out of the index suffix (e.g., IX_Users_Email -> Email)
            int lastIndex = message.LastIndexOf('_');
            if (lastIndex != -1)
            {
                return message.Substring(lastIndex + 1).Replace("'", "");
            }
        }
        catch
        {
            // Fallback if parsing fails
        }
        return "Unknown Field";
    }
}
