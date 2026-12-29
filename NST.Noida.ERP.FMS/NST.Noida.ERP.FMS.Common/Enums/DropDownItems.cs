using System;

namespace NST.Noida.ERP.FMS.Common.Enums
{
    public enum DropDownItems
    {
        BudgetSource,
        BudgetFundingCostType,
        DocumentNumberingModule,
        DocumentNumberingStyle,
        DocumentNumberingType,
        PartyType,
        Gender,
        EntityType
    }

    public enum PaymentStatus
    {
        Paid = 1,
        NotPaid = 2,
        PatiallyPaid = 3
    }

    public enum Status
    {
        Active = 1, InActive = 0
    }

    public enum ReportFilterType
    {
        Normal = 1,
        Group = 2,
        All = 3
    }

    public enum ReportDataType
    {
        AsOnDate = 1,
        FinancialYear = 2,
        Periodic = 3
    }

    // chart of account type
    //public enum COAAccountType
    //{
    //    AccountCategory = 1,
    //    AccountHead = 2,
    //    PrimaryAccount = 3,
    //    IntermediateAccount = 4,
    //    DivisionalAccount = 5
    //}

    public enum SectorEnum
    {
        All = 1,
        NA = 2
    }

    public enum BudgetEstimateApprovalStatus
    {
        Approved = 1,
        Rejected = 2,
        WaitingForApproval = 3
    }

    //public enum BudgetEstimateApproverIds
    //{
    //    ApproverL1 = 1343,
    //    ApproverL2 = 1344,
    //    ApproverL3 = 1345,
    //    ApproverL4 = 1346,
    //    AdminId = 1338
    //}

    //public enum AdminRoleId
    //{
    //   RoleId = 2216
    //}

    public enum BudgetEstimateApproverIds
    {
        ApproverL1 = 1411,
        ApproverL2 = 1413,
        ApproverL3 = 1414,
        ApproverL4 = 1415,
        ApproverL5 = 1416,
        AdminId = 1409
    }

    public enum AdminRoleId
    {
        RoleId = 2224
    }
}
