namespace EnterprisePayroll.Domain.Enums;

public enum PayrollStatus
{
    Draft = 1,
    Processing = 2,
    PendingApproval = 3,
    Approved = 4,
    Rejected = 5,
    Finalized = 6,
    Paid = 7,
    Cancelled = 8
}