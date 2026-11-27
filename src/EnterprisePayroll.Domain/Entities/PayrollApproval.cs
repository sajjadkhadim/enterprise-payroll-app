using EnterprisePayroll.Domain.Common;
using EnterprisePayroll.Domain.Enums;

namespace EnterprisePayroll.Domain.Entities;

public class PayrollApproval : BaseEntity
{
    public Guid PayrollRunId { get; set; }

    public Guid ApproverUserId { get; set; }

    public int ApprovalLevel { get; set; }

    public ApprovalDecision Decision { get; set; }
        = ApprovalDecision.Pending;

    public DateTime? DecisionAtUtc { get; set; }

    public string? Comments { get; set; }

    public PayrollRun PayrollRun { get; set; } = null!;
}