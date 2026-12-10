namespace FinanzBro.Core.Entities.BaseEntities;

public abstract class NamedEntity : BaseEntity
{
    #region properties

    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Name cannot be null or whitespace.");

            if (value.Length > 32) throw new ArgumentException("Name cannot exceed 32 characters.");

            _name = value;
        }
    }

    private string _name;

    #endregion properties
}