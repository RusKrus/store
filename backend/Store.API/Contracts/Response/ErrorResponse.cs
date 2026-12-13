namespace Store.API.Contracts.Response;

public record ErrorResponse(string Message, string[]? StackTrace = null);

public record ErrorResponseWithSeveralMessages(string[] Message, string[]? StackTrace = null);
