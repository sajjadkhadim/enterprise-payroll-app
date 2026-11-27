using EnterprisePayroll.Domain.Common;

namespace EnterprisePayroll.Domain.Entities;

public class Designation : BaseEntity
{
    public Guid CompanyId { get; set; }

    public string DesignationCode { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public Company Company { get; set; } = null!;

    public ICollection<Employee> Employees { get; set; }
        = new List<Employee>();
}