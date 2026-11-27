using EnterprisePayroll.Domain.Common;
using EnterprisePayroll.Domain.Enums;

namespace EnterprisePayroll.Domain.Entities;

public class PayrollPeriod : BaseEntity
{
    public Guid CompanyId { get; set; }

    public string PeriodName { get; set; } = string.Empty;

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public PayrollPeriodStatus Status { get; set; }
        = PayrollPeriodStatus.Open;

    public Company Company { get; set; } = null!;

    public ICollection<PayrollRun> PayrollRuns { get; set; }
        = new List<PayrollRun>();
}