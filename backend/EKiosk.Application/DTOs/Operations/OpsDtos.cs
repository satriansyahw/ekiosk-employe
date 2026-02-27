namespace EKiosk.Application.DTOs.Operations;

public record SuggestionRequest(string Title, string Content, bool IsAnonymous);
