namespace TaskFlowApi.Entities;

/// <summary>Статус задачи.</summary>
public enum TaskItemStatus { ToDo = 0, InProgress = 1, Done = 2 }

/// <summary>Приоритет задачи (API v2).</summary>
public enum TaskPriority { Low = 0, Medium = 1, High = 2 }
