using EnterprisePayroll.Application.Interfaces.Persistence;
using EnterprisePayroll.Domain.Common;
using EnterprisePayroll.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EnterprisePayroll.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Company> Companies => Set<Company>();

    public DbSet<Branch> Branches => Set<Branch>();

    public DbSet<Department> Departments => Set<Department>();

    public DbSet<Designation> Designations => Set<Designation>();

    public DbSet<Employee> Employees => Set<Employee>();

    public DbSet<EmployeeBankAccount> EmployeeBankAccounts
        => Set<EmployeeBankAccount>();

    public DbSet<EmploymentContract> EmploymentContracts
        => Set<EmploymentContract>();

    public DbSet<SalaryComponent> SalaryComponents
        => Set<SalaryComponent>();

    public DbSet<SalaryStructure> SalaryStructures
        => Set<SalaryStructure>();

    public DbSet<SalaryStructureComponent> SalaryStructureComponents
        => Set<SalaryStructureComponent>();

    public DbSet<EmployeeSalaryAssignment> EmployeeSalaryAssignments
        => Set<EmployeeSalaryAssignment>();

    public DbSet<PayrollPeriod> PayrollPeriods
        => Set<PayrollPeriod>();

    public DbSet<PayrollRun> PayrollRuns
        => Set<PayrollRun>();

    public DbSet<Payslip> Payslips
        => Set<Payslip>();

    public DbSet<PayslipLine> PayslipLines
        => Set<PayslipLine>();

    public DbSet<PayrollApproval> PayrollApprovals
        => Set<PayrollApproval>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema("payroll");

        ConfigureEntities(modelBuilder);
    }

    public override Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        UpdateAuditFields();

        return base.SaveChangesAsync(cancellationToken);
    }

    private void UpdateAuditFields()
    {
        var entries = ChangeTracker.Entries<BaseEntity>();

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAtUtc = DateTime.UtcNow;
                entry.Entity.UpdatedAtUtc = null;
            }

            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAtUtc = DateTime.UtcNow;

                entry.Property(x => x.CreatedAtUtc).IsModified = false;
            }
        }
    }
    private static void ConfigureEntities(ModelBuilder modelBuilder)
    {
        // All entities inherit from BaseEntity.
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(Domain.Common.BaseEntity)
                .IsAssignableFrom(entityType.ClrType))
            {
                modelBuilder.Entity(entityType.ClrType)
                    .Property(nameof(Domain.Common.BaseEntity.Id))
                    .ValueGeneratedNever();
            }
        }

        // Organization
        modelBuilder.Entity<Company>(entity =>
        {
            entity.ToTable("companies");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.CompanyCode)
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(x => x.Name)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(x => x.CountryCode)
                .HasMaxLength(2)
                .IsRequired();

            entity.Property(x => x.CurrencyCode)
                .HasMaxLength(3)
                .IsRequired();

            entity.HasIndex(x => x.CompanyCode)
                .IsUnique();
        });

        modelBuilder.Entity<Branch>(entity =>
        {
            entity.ToTable("branches");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.BranchCode)
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(x => x.Name)
                .HasMaxLength(200)
                .IsRequired();

            entity.HasIndex(x => new
            {
                x.CompanyId,
                x.BranchCode
            }).IsUnique();

            entity.HasOne(x => x.Company)
                .WithMany(x => x.Branches)
                .HasForeignKey(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.ToTable("departments");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.DepartmentCode)
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(x => x.Name)
                .HasMaxLength(150)
                .IsRequired();

            entity.HasIndex(x => new
            {
                x.CompanyId,
                x.DepartmentCode
            }).IsUnique();

            entity.HasOne(x => x.Company)
                .WithMany(x => x.Departments)
                .HasForeignKey(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Designation>(entity =>
        {
            entity.ToTable("designations");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.DesignationCode)
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(x => x.Name)
                .HasMaxLength(150)
                .IsRequired();

            entity.HasIndex(x => new
            {
                x.CompanyId,
                x.DesignationCode
            }).IsUnique();

            entity.HasOne(x => x.Company)
                .WithMany()
                .HasForeignKey(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Employee
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.ToTable("employees");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.EmployeeCode)
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(x => x.FirstName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.LastName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.Email)
                .HasMaxLength(200);

            entity.Property(x => x.Nationality)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.CurrencyCode)
                .HasMaxLength(3)
                .IsRequired();

            entity.Property(x => x.Status)
                .HasConversion<string>()
                .HasMaxLength(30);

            entity.Property(x => x.EmploymentType)
                .HasConversion<string>()
                .HasMaxLength(30);

            entity.HasIndex(x => new
            {
                x.CompanyId,
                x.EmployeeCode
            }).IsUnique();

            entity.HasOne(x => x.Company)
                .WithMany(x => x.Employees)
                .HasForeignKey(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Branch)
                .WithMany(x => x.Employees)
                .HasForeignKey(x => x.BranchId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Department)
                .WithMany(x => x.Employees)
                .HasForeignKey(x => x.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Designation)
                .WithMany(x => x.Employees)
                .HasForeignKey(x => x.DesignationId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Employee bank accounts
        modelBuilder.Entity<EmployeeBankAccount>(entity =>
        {
            entity.ToTable("employee_bank_accounts");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.BankName)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(x => x.AccountHolderName)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(x => x.Iban)
                .HasMaxLength(100)
                .IsRequired();

            entity.HasIndex(x => new
            {
                x.EmployeeId,
                x.IsPrimary
            });

            entity.HasOne(x => x.Employee)
                .WithMany(x => x.BankAccounts)
                .HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Employment contracts
        modelBuilder.Entity<EmploymentContract>(entity =>
        {
            entity.ToTable("employment_contracts");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.ContractNumber)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(x => x.EmploymentRegime)
                .HasMaxLength(50)
                .IsRequired();

            entity.HasIndex(x => new
            {
                x.EmployeeId,
                x.ContractNumber
            }).IsUnique();

            entity.HasOne(x => x.Employee)
                .WithMany(x => x.Contracts)
                .HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Salary components
        modelBuilder.Entity<SalaryComponent>(entity =>
        {
            entity.ToTable("salary_components");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.ComponentCode)
                .HasMaxLength(40)
                .IsRequired();

            entity.Property(x => x.Name)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(x => x.ComponentType)
                .HasConversion<string>()
                .HasMaxLength(30);

            entity.HasIndex(x => new
            {
                x.CompanyId,
                x.ComponentCode
            }).IsUnique();

            entity.HasOne(x => x.Company)
                .WithMany()
                .HasForeignKey(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Salary structures
        modelBuilder.Entity<SalaryStructure>(entity =>
        {
            entity.ToTable("salary_structures");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.StructureCode)
                .HasMaxLength(40)
                .IsRequired();

            entity.Property(x => x.Name)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(x => x.CurrencyCode)
                .HasMaxLength(3)
                .IsRequired();

            entity.HasIndex(x => new
            {
                x.CompanyId,
                x.StructureCode
            }).IsUnique();

            entity.HasOne(x => x.Company)
                .WithMany()
                .HasForeignKey(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<SalaryStructureComponent>(entity =>
        {
            entity.ToTable("salary_structure_components");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Amount)
                .HasPrecision(19, 4);

            entity.Property(x => x.Percentage)
                .HasPrecision(9, 4);

            entity.Property(x => x.CalculationType)
                .HasConversion<string>()
                .HasMaxLength(30);

            entity.HasIndex(x => new
            {
                x.SalaryStructureId,
                x.SalaryComponentId
            }).IsUnique();

            entity.HasOne(x => x.SalaryStructure)
                .WithMany(x => x.Components)
                .HasForeignKey(x => x.SalaryStructureId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.SalaryComponent)
                .WithMany(x => x.StructureComponents)
                .HasForeignKey(x => x.SalaryComponentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Employee salary assignments
        modelBuilder.Entity<EmployeeSalaryAssignment>(entity =>
        {
            entity.ToTable("employee_salary_assignments", table =>
                {
                    table.HasCheckConstraint(
                        "ck_employee_salary_nonnegative",
                        "\"BasicSalary\" >= 0");

                    table.HasCheckConstraint(
                        "ck_employee_salary_dates",
                        "\"EffectiveTo\" IS NULL OR \"EffectiveTo\" >= \"EffectiveFrom\"");
                });

            entity.HasKey(x => x.Id);

            entity.Property(x => x.BasicSalary)
                .HasPrecision(19, 4);

            entity.Property(x => x.CurrencyCode)
                .HasMaxLength(3)
                .IsRequired();

            entity.HasIndex(x => new
            {
                x.EmployeeId,
                x.EffectiveFrom
            }).IsUnique();

            entity.HasOne(x => x.Employee)
                .WithMany(x => x.SalaryAssignments)
                .HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.SalaryStructure)
                .WithMany(x => x.EmployeeAssignments)
                .HasForeignKey(x => x.SalaryStructureId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Payroll periods
        modelBuilder.Entity<PayrollPeriod>(entity =>
        {
            entity.ToTable("payroll_periods", table =>
                {
                    table.HasCheckConstraint(
                        "ck_payroll_period_dates",
                        "\"EndDate\" >= \"StartDate\"");
                });

            entity.HasKey(x => x.Id);

            entity.Property(x => x.PeriodName)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(x => x.Status)
                .HasConversion<string>()
                .HasMaxLength(30);

            entity.HasIndex(x => new
            {
                x.CompanyId,
                x.PeriodName
            }).IsUnique();

            entity.HasOne(x => x.Company)
                .WithMany()
                .HasForeignKey(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Payroll runs
        modelBuilder.Entity<PayrollRun>(entity =>
        {
            entity.ToTable("payroll_runs");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.RunNumber)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(x => x.Status)
                .HasConversion<string>()
                .HasMaxLength(30);

            entity.Property(x => x.TotalEarnings)
                .HasPrecision(19, 4);

            entity.Property(x => x.TotalDeductions)
                .HasPrecision(19, 4);

            entity.Property(x => x.NetPay)
                .HasPrecision(19, 4);

            entity.HasIndex(x => new
            {
                x.CompanyId,
                x.RunNumber
            }).IsUnique();

            entity.HasOne(x => x.PayrollPeriod)
                .WithMany(x => x.PayrollRuns)
                .HasForeignKey(x => x.PayrollPeriodId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Payslips
        modelBuilder.Entity<Payslip>(entity =>
        {
            entity.ToTable("payslips", table =>
                {
                    table.HasCheckConstraint(
                        "ck_payslip_amounts",
                        "\"BasicSalary\" >= 0 AND \"TotalEarnings\" >= 0 AND \"TotalDeductions\" >= 0 AND \"NetPay\" >= 0");
                });

            entity.HasKey(x => x.Id);

            entity.Property(x => x.PayslipNumber)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(x => x.EmployeeCodeSnapshot)
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(x => x.EmployeeNameSnapshot)
                .HasMaxLength(250)
                .IsRequired();

            entity.Property(x => x.CurrencyCode)
                .HasMaxLength(3)
                .IsRequired();

            entity.Property(x => x.BasicSalary)
                .HasPrecision(19, 4);

            entity.Property(x => x.TotalEarnings)
                .HasPrecision(19, 4);

            entity.Property(x => x.TotalDeductions)
                .HasPrecision(19, 4);

            entity.Property(x => x.NetPay)
                .HasPrecision(19, 4);

            entity.Property(x => x.Status)
                .HasConversion<string>()
                .HasMaxLength(30);

            entity.HasIndex(x => new
            {
                x.PayrollRunId,
                x.EmployeeId
            }).IsUnique();

            entity.HasIndex(x => x.PayslipNumber)
                .IsUnique();

            entity.HasOne(x => x.PayrollRun)
                .WithMany(x => x.Payslips)
                .HasForeignKey(x => x.PayrollRunId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Employee)
                .WithMany(x => x.Payslips)
                .HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PayslipLine>(entity =>
        {
            entity.ToTable("payslip_lines");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.ComponentCodeSnapshot)
                .HasMaxLength(40)
                .IsRequired();

            entity.Property(x => x.ComponentNameSnapshot)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(x => x.ComponentType)
                .HasConversion<string>()
                .HasMaxLength(30);

            entity.Property(x => x.Amount)
                .HasPrecision(19, 4);

            entity.HasOne(x => x.Payslip)
                .WithMany(x => x.Lines)
                .HasForeignKey(x => x.PayslipId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Payroll approvals
        modelBuilder.Entity<PayrollApproval>(entity =>
        {
            entity.ToTable("payroll_approvals");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Decision)
                .HasConversion<string>()
                .HasMaxLength(30);

            entity.Property(x => x.Comments)
                .HasMaxLength(1000);

            entity.HasIndex(x => new
            {
                x.PayrollRunId,
                x.ApprovalLevel
            }).IsUnique();

            entity.HasOne(x => x.PayrollRun)
                .WithMany(x => x.Approvals)
                .HasForeignKey(x => x.PayrollRunId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Common entity configuration
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(Domain.Common.BaseEntity)
                .IsAssignableFrom(entityType.ClrType))
            {
                var entity = modelBuilder.Entity(entityType.ClrType);

                entity.Property(nameof(Domain.Common.BaseEntity.CreatedAtUtc))
                    .IsRequired();

                entity.Property(nameof(Domain.Common.BaseEntity.UpdatedAtUtc));

                entity.Property(nameof(Domain.Common.BaseEntity.IsActive))
                    .IsRequired();
            }
        }
    }
}