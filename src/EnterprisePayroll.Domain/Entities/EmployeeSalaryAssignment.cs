using EnterprisePayroll.Domain.Common;

namespace EnterprisePayroll.Domain.Entities;

public class EmployeeSalaryAssignment : BaseEntity
{
    public Guid EmployeeId { get; set; }

    public Guid SalaryStructureId { get; set; }

    public decimal BasicSalary { get; set; }

    public DateOnly EffectiveFrom { get; set; }

    public DateOnly? EffectiveTo { get; set; }

    public string CurrencyCode { get; set; } = "AED";

    public Employee Employee { get; set; } = null!;

    public SalaryStructure SalaryStructure { get; set; } = null!;
}