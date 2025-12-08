namespace NanoKids.Core.Entities;

/// <summary>
/// Tenant subscription to a plan
/// </summary>
public class Subscription
{
    public Guid Id { get; set; }
    public string TenantId { get; set; } = null!;
    public Guid PlanId { get; set; }
    
    // Subscription Period
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime? RenewalDate { get; set; }
    public DateTime? CancelledAt { get; set; }
    
    // Status
    public SubscriptionStatus Status { get; set; }
    public bool AutoRenew { get; set; } = true;
    
    // Trial
    public bool IsTrialPeriod { get; set; }
    public DateTime? TrialEndDate { get; set; }
    
    // Audit
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Navigation
    public Plan Plan { get; set; } = null!;
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}

public enum SubscriptionStatus
{
    Active,
    PastDue,
    Cancelled,
    Expired,
    Trial
}

/// <summary>
/// Invoice for subscription payments
/// </summary>
public class Invoice
{
    public Guid Id { get; set; }
    public string InvoiceNumber { get; set; } = null!; // e.g., INV-2025-0001
    public Guid SubscriptionId { get; set; }
    public string TenantId { get; set; } = null!;
    
    // Amounts
    public decimal Subtotal { get; set; }
    public decimal? Discount { get; set; }
    public decimal Tax { get; set; }
    public decimal Total { get; set; }
    public string Currency { get; set; } = "EGP";
    
    // Dates
    public DateTime IssueDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? PaidDate { get; set; }
    
    // Status
    public InvoiceStatus Status { get; set; }
    public PaymentMethod? PaymentMethod { get; set; }
    
    // Billing Info
    public string BillingName { get; set; } = null!;
    public string BillingEmail { get; set; } = null!;
    public string? BillingAddress { get; set; }
    public string? BillingCity { get; set; }
    public string? BillingState { get; set; }
    public string? BillingCountry { get; set; }
    public string? BillingPostalCode { get; set; }
    public string? TaxId { get; set; }
    
    // Payment Details
    public string? PaymentTransactionId { get; set; }
    public string? PaymentGateway { get; set; } // e.g., "stripe", "paypal"
    public string? Notes { get; set; }
    
    // Audit
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Navigation
    public Subscription Subscription { get; set; } = null!;
    public ICollection<InvoiceItem> Items { get; set; } = new List<InvoiceItem>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}

public enum InvoiceStatus
{
    Draft,
    Pending,
    Paid,
    PartiallyPaid,
    Overdue,
    Cancelled,
    Refunded
}

public enum PaymentMethod
{
    CreditCard,
    DebitCard,
    BankTransfer,
    PayPal,
    Stripe,
    Cash,
    Other
}

/// <summary>
/// Individual line items on an invoice
/// </summary>
public class InvoiceItem
{
    public Guid Id { get; set; }
    public Guid InvoiceId { get; set; }
    
    public string Description { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal? Discount { get; set; }
    public decimal Total { get; set; }
    
    public DateTime? PeriodStart { get; set; }
    public DateTime? PeriodEnd { get; set; }
    
    // Navigation
    public Invoice Invoice { get; set; } = null!;
}

/// <summary>
/// Payment records for invoices
/// </summary>
public class Payment
{
    public Guid Id { get; set; }
    public Guid InvoiceId { get; set; }
    
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public PaymentMethod PaymentMethod { get; set; }
    public PaymentStatus Status { get; set; }
    
    public string? TransactionId { get; set; }
    public string? Gateway { get; set; }
    public string? GatewayResponse { get; set; }
    
    public DateTime PaymentDate { get; set; }
    public DateTime CreatedAt { get; set; }
    
    public string? Notes { get; set; }
    
    // Navigation
    public Invoice Invoice { get; set; } = null!;
}

public enum PaymentStatus
{
    Pending,
    Processing,
    Completed,
    Failed,
    Refunded,
    Cancelled
}
