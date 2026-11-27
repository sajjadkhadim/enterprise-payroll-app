using EnterprisePayroll.Domain.Common;
using EnterprisePayroll.Domain.Enums;

namespace EnterprisePayroll.Domain.Entities;

public class SalaryComponent : BaseEntity
{
    public Guid CompanyId { get; set; }

    public string ComponentCode { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public SalaryComponentType ComponentType { get; set; }

    public bool IsBasicSalary { get; set; }

    public bool IsWpsApplicable { get; set; }

    public bool IsGratuityEligible { get; set; }

    public Company Company { get; set; } = null!;

    public ICollection<SalaryStructureComponent> StructureComponents
        { get; set; } = new List<SalaryStructureComponent>();
}