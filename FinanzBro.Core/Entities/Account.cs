using FinanzBro.Core.Entities.BaseEntities;

namespace FinanzBro.Core.Entities;

public class Account : NamedEntity
{
    #region ctor

    public Account(string name, Guid userId)
    {
        Name = name;
        UserId = userId;
    }

    #endregion ctor

    #region properties

    public Guid UserId { get; set; }
    public List<Transaction> Transactions { get; private set; } = new();

    #endregion properties
}