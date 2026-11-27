using EnterprisePayroll.Domain.Common;

namespace EnterprisePayroll.Domain.Entities;

public class EmployeeBankAccount : BaseEntity
{
    public Guid EmployeeId { get; set; }

    public string BankName { get; set; } = string.Empty;

    public string AccountHolderName { get; set; } = string.Empty;

    public string Iban { get; set; } = string.Empty;

    public string? SwiftCode { get; set; }

    public string? BankRoutingCode { get; set; }

    public bool IsPrimary { get; set; }

    public Employee Employee { get; set; } = null!;
}