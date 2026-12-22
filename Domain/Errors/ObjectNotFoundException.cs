namespace Domain.Errors;

public sealed class ObjectNotFoundException : Exception
{
    /// <summary>
    /// Исключение выбрасывается, если объект не найден
    /// </summary>
    /// <param name="objectType">Тип объекта</param>
    /// <param name="objectId">Идентификатор объекта</param>
    public ObjectNotFoundException(string objectType, Guid objectId)
    : base($"Объект типа {objectType} с идентификатором {objectId} не найден")
    {}
}
