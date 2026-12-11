namespace TaskFlowApi.Exceptions;

/// <summary>Нарушено бизнес-правило → 422.</summary>
public class BusinessRuleException(string message) : Exception(message);
