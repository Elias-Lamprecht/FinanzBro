namespace FinanzBro.Core.Entities.BaseEntities;

public class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
}