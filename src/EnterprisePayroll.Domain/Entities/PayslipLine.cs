using EnterprisePayroll.Domain.Common;
using EnterprisePayroll.Domain.Enums;

namespace EnterprisePayroll.Domain.Entities;

public class PayslipLine : BaseEntity
{
    public Guid PayslipId { get; set; }

    public string ComponentCodeSnapshot { get; set; }
        = string.Empty;

    public string ComponentNameSnapshot { get; set; }
        = string.Empty;

    public SalaryComponentType ComponentType { get; set; }

    public decimal Amount { get; set; }

    public Payslip Payslip { get; set; } = null!;
}