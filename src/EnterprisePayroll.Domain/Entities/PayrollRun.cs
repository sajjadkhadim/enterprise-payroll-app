using EnterprisePayroll.Domain.Common;
using EnterprisePayroll.Domain.Enums;

namespace EnterprisePayroll.Domain.Entities;

public class PayrollRun : BaseEntity
{
    public Guid CompanyId { get; set; }

    public Guid PayrollPeriodId { get; set; }

    public string RunNumber { get; set; } = string.Empty;

    public PayrollRunStatus Status { get; set; }
        = PayrollRunStatus.Draft;

    public DateTime? ProcessedAtUtc { get; set; }

    public DateTime? ApprovedAtUtc { get; set; }

    public DateTime? FinalizedAtUtc { get; set; }

    public decimal TotalEarnings { get; set; }

    public decimal TotalDeductions { get; set; }

    public decimal NetPay { get; set; }

    public PayrollPeriod PayrollPeriod { get; set; } = null!;

    public ICollection<Payslip> Payslips { get; set; }
        = new List<Payslip>();

    public ICollection<PayrollApproval> Approvals { get; set; }
        = new List<PayrollApproval>();
}