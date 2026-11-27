using EnterprisePayroll.Domain.Common;
using EnterprisePayroll.Domain.Enums;

namespace EnterprisePayroll.Domain.Entities;

public class Employee : BaseEntity
{
    public Guid CompanyId { get; set; }

    public Guid BranchId { get; set; }

    public Guid DepartmentId { get; set; }

    public Guid DesignationId { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string? MiddleName { get; set; }

    public string? Email { get; set; }

    public string? MobileNumber { get; set; }

    public DateOnly DateOfBirth { get; set; }

    public DateOnly JoiningDate { get; set; }

    public DateOnly? TerminationDate { get; set; }

    public string Nationality { get; set; } = string.Empty;

    public string? EmiratesId { get; set; }

    public string? PassportNumber { get; set; }

    public string? VisaNumber { get; set; }

    public string? LabourCardNumber { get; set; }

    public EmploymentType EmploymentType { get; set; }

    public EmployeeStatus Status { get; set; }
        = EmployeeStatus.Active;

    public string CurrencyCode { get; set; } = "AED";

    public Company Company { get; set; } = null!;

    public Branch Branch { get; set; } = null!;

    public Department Department { get; set; } = null!;

    public Designation Designation { get; set; } = null!;

    public ICollection<EmployeeBankAccount> BankAccounts { get; set; }
        = new List<EmployeeBankAccount>();

    public ICollection<EmploymentContract> Contracts { get; set; }
        = new List<EmploymentContract>();

    public ICollection<EmployeeSalaryAssignment> SalaryAssignments { get; set; }
        = new List<EmployeeSalaryAssignment>();

    public ICollection<Payslip> Payslips { get; set; }
        = new List<Payslip>();
}