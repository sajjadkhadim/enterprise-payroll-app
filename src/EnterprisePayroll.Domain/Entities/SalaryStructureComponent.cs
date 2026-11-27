using EnterprisePayroll.Domain.Common;
using EnterprisePayroll.Domain.Enums;

namespace EnterprisePayroll.Domain.Entities;

public class SalaryStructureComponent : BaseEntity
{
    public Guid SalaryStructureId { get; set; }

    public Guid SalaryComponentId { get; set; }

    public SalaryCalculationType CalculationType { get; set; }

    public decimal Amount { get; set; }

    public decimal Percentage { get; set; }

    public SalaryStructure SalaryStructure { get; set; } = null!;

    public SalaryComponent SalaryComponent { get; set; } = null!;
}