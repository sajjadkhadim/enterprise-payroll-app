using EnterprisePayroll.Domain.Common;

namespace EnterprisePayroll.Domain.Entities;

public class EmploymentContract : BaseEntity
{
    public Guid EmployeeId { get; set; }

    public string ContractNumber { get; set; } = string.Empty;

    public DateOnly StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public DateOnly? ProbationEndDate { get; set; }

    public string EmploymentRegime { get; set; } = "UAE_MAINLAND";

    public string? ContractType { get; set; }

    public int? WeeklyWorkingHours { get; set; }

    public Employee Employee { get; set; } = null!;
}