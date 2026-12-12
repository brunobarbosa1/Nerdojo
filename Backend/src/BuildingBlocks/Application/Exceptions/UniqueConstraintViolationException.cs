namespace Service.Kanban.Study.BuildingBlocks.Application.Exceptions;

public sealed class UniqueConstraintViolationException : Exception
{
    public UniqueConstraintViolationException()
        : base("A unique constraint was violated.")
    {
    }

    public UniqueConstraintViolationException(Exception innerException)
        : base("A unique constraint was violated.", innerException)
    {
    }
}
