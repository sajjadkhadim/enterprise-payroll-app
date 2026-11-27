using EnterprisePayroll.Domain.Common;

namespace EnterprisePayroll.Domain.Entities;

public class SalaryStructure : BaseEntity
{
    public Guid CompanyId { get; set; }

    public string StructureCode { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string CurrencyCode { get; set; } = "AED";

    public Company Company { get; set; } = null!;

    public ICollection<SalaryStructureComponent> Components
        { get; set; } = new List<SalaryStructureComponent>();

    public ICollection<EmployeeSalaryAssignment> EmployeeAssignments
        { get; set; } = new List<EmployeeSalaryAssignment>();
}