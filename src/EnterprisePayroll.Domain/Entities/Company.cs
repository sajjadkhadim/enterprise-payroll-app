using EnterprisePayroll.Domain.Common;

namespace EnterprisePayroll.Domain.Entities;

public class Company : BaseEntity
{
    public string CompanyCode { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? LegalName { get; set; }

    public string CountryCode { get; set; } = "AE";

    public string CurrencyCode { get; set; } = "AED";

    public string? TradeLicenseNumber { get; set; }

    public string? TaxRegistrationNumber { get; set; }

    public string? Address { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Email { get; set; }

    public ICollection<Branch> Branches { get; set; }
        = new List<Branch>();

    public ICollection<Department> Departments { get; set; }
        = new List<Department>();

    public ICollection<Employee> Employees { get; set; }
        = new List<Employee>();
}