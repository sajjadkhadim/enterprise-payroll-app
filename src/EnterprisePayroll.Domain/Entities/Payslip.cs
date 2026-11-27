using EnterprisePayroll.Domain.Common;
using EnterprisePayroll.Domain.Enums;

namespace EnterprisePayroll.Domain.Entities;

public class Payslip : BaseEntity
{
    public Guid PayrollRunId { get; set; }

    public Guid EmployeeId { get; set; }

    public string PayslipNumber { get; set; } = string.Empty;

    public string EmployeeCodeSnapshot { get; set; } = string.Empty;

    public string EmployeeNameSnapshot { get; set; } = string.Empty;

    public string CurrencyCode { get; set; } = "AED";

    public decimal BasicSalary { get; set; }

    public decimal TotalEarnings { get; set; }

    public decimal TotalDeductions { get; set; }

    public decimal NetPay { get; set; }

    public PayslipStatus Status { get; set; }
        = PayslipStatus.Draft;

    public PayrollRun PayrollRun { get; set; } = null!;

    public Employee Employee { get; set; } = null!;

    public ICollection<PayslipLine> Lines { get; set; }
        = new List<PayslipLine>();
}