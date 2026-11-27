using EnterprisePayroll.Domain.Common;

namespace EnterprisePayroll.Domain.Entities;

public class Branch : BaseEntity
{
    public Guid CompanyId { get; set; }

    public string BranchCode { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Address { get; set; }

    public string? Emirate { get; set; }

    public Company Company { get; set; } = null!;

    public ICollection<Employee> Employees { get; set; }
        = new List<Employee>();
}