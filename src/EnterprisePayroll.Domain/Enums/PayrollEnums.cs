namespace EnterprisePayroll.Domain.Enums;

public enum EmployeeStatus
{
    Active = 1,
    OnLeave = 2,
    Suspended = 3,
    Terminated = 4,
    Resigned = 5
}

public enum EmploymentType
{
    FullTime = 1,
    PartTime = 2,
    Temporary = 3,
    Contract = 4
}

public enum SalaryComponentType
{
    Earning = 1,
    Deduction = 2
}

public enum SalaryCalculationType
{
    FixedAmount = 1,
    Percentage = 2
}

public enum PayrollPeriodStatus
{
    Open = 1,
    Processing = 2,
    Closed = 3
}

public enum PayrollRunStatus
{
    Draft = 1,
    Processing = 2,
    PendingApproval = 3,
    Approved = 4,
    Rejected = 5,
    Finalized = 6,
    Paid = 7,
    Cancelled = 8
}

public enum PayslipStatus
{
    Draft = 1,
    Approved = 2,
    Finalized = 3,
    Paid = 4
}

public enum ApprovalDecision
{
    Pending = 1,
    Approved = 2,
    Rejected = 3
}