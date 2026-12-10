using FinanzBro.Core.Entities.BaseEntities;

namespace FinanzBro.Core.Entities;

public class Transaction : NamedEntity
{
    #region ctor

    public Transaction(string name, decimal amount, DateTime date, Guid userId)
    {
        Name = name;
        Amount = amount;
        Date = date;
        UserId = userId;
    }

    #endregion ctor

    #region properties

    public Guid UserId { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }

    #endregion properties
}