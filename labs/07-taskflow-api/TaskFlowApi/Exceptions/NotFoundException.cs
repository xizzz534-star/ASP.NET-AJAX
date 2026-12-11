namespace TaskFlowApi.Exceptions;

/// <summary>Ресурс не найден → 404.</summary>
public class NotFoundException(string message) : Exception(message);
