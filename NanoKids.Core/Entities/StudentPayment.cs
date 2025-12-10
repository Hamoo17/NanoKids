namespace NanoKids.Core.Entities;

/// <summary>
/// Represents a payment transaction for a student subscription within a branch.
/// </summary>
public class StudentPayment : BranchScopedEntity
{
    public Guid Student_SubId { get; set; }
    public StudentSubscription StudentSubscription { get; set; } = null!;

    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public string? TransactionType { get; set; }
    public StudentPaymentType PaymentType { get; set; }
    public string? Source_Type { get; set; }
    public string? Source_ID { get; set; }
    public string? Description { get; set; }
}

public enum StudentPaymentType
{
    Cash,
    CreditCard,
    DebitCard,
    BankTransfer,
    Cheque,
    Online
}
