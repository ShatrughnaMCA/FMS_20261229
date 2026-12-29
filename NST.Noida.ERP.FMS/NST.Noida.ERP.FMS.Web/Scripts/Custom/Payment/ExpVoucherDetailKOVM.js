var ExpenseVoucherMasterPrototype = function () {
    var self = this;
    self.VoucherCode = ko.observable();
    self.VoucherNumber = ko.observable();
    self.VoucherDate = ko.observable();
    self.DepartmentId = ko.observable(0);
    self.Department = ko.observable();
    self.SubDepartment = ko.observable();
    self.InvoiceNo = ko.observable();
    self.InvoiceDate = ko.observable();
    self.ContractorVendorCode = ko.observable();
    self.ContractorNameId = ko.observable();
    self.PaymentTerm = ko.observable();
    self.InvoicePDFPath = ko.observable();
    self.Amount = ko.observable();
    self.NetPayable = ko.observable();
    self.Description = ko.observable();
    self.IsActive = ko.observable(true);
    self.IsApproved = ko.observable();
    self.ApprovedBy = ko.observable();
    self.Remarks = ko.observable();
    self.ReferenceNumber = ko.observable();
    self.CreatedOn = ko.observable();
    self.ModifiedOn = ko.observable();
    self.ReferenceVoucherCode = ko.observable();
    self.PartyId = ko.observable();
    self.LedgerId = ko.observable();
    self.TypeEntry = ko.observable("N");
    self.TaxApplicableType = ko.observable();

    self.ProjectType = ko.observable("NP");
    self.Security = ko.observable();
    self.MiscellaneousDeposit = ko.observable();
    self.LabourCess = ko.observable();
    self.OtherDeductionOrRecoveryAmount = ko.observable();
    self.CGSTOutput = ko.observable();
    self.SGSTOutput = ko.observable();
    self.IGSTOutput = ko.observable();
    self.ProjectID = ko.observable();
    self.EntryType = ko.observable();
    self.IsWorkCode = ko.observable(); // WorkCode/WithoutWorkCode
    self.SubDepartmentId = ko.observable(0); //added on 2nd feb 2021
    self.TDSTotal = ko.observable();
    self.OtherDeductionTotal = ko.observable();
    self.TotalGST = ko.observable();
    self.GrossAmount = ko.observable();
    self.WorkOrderName = ko.observable();
    self.ProjectOrderTypeId = ko.observable();
    self.PartyCode = ko.observable();
    self.VoucherTypeId = ko.observable();
    self.ContractBondNo = ko.observable();
    self.ProjectName = ko.observable();
    self.FYCode = ko.observable("2021-22");
    self.DivisionRegisterNo = ko.observable();
    self.CentralAccountRegisterNo = ko.observable();

    self.VoucherType = ko.observable();
    self.PaymentType = ko.observable();
};

var ExpenseVoucherDetailsPrototype = function () {
    var self = this;
    self.ID = ko.observable();
    self.VoucherCode = ko.observable();
    self.ServiceCode = ko.observable();
    self.AccountHeadCode = ko.observable();
    self.CreatedOn = ko.observable();

    self.AccountCode = ko.observable();
    self.LedgerName = ko.observable();

    self.Amount = ko.observable();
    self.CGST = ko.observable();
    self.SGST = ko.observable();
    self.IGST = ko.observable();
    self.EPF = ko.observable();
    self.ESI = ko.observable();

    self.CGSTPercentage = ko.observable(9);
    self.SGSTPercentage = ko.observable(9);
    self.IGSTPercentage = ko.observable(18);

    self.TDSPercentage = ko.observable(6);
    self.ITSectionName = ko.observable();
    self.ITSection = ko.observable(1);
    self.TDS = ko.observable();
    self.PayableAmount = ko.observable();
    self.GrossAmount = ko.observable();
    self.EmployerPercent = ko.observable();
    self.EmployerCommission = ko.observable();
    self.Variation = ko.observable();
    self.Compensation = ko.observable();
    self.Allowance = ko.observable();
    self.Description = ko.observable();
    self.IsActive = ko.observable(true);
    self.DebitAdjustment = ko.observable(0);
    self.CreditAdjustment = ko.observable(0);

    self.IsDeleted = ko.observable(false);
    self.Is_Visible = ko.observable(true);
};

var VoucherWorkCodePrototype = function () {
    var self = this;
    self.ID = ko.observable();
    self.VoucherCode = ko.observable();
    self.WorkCode = ko.observable();
    self.WorkCodeId = ko.observable();
    self.WorkCodeDescription = ko.observable();
    self.Balance = ko.observable();
    self.ExpenseAmount = ko.observable();
    self.WorkCodeBudget = ko.observable();
    self.AccountCode = ko.observable();
    self.IsActive = ko.observable(true);
    self.Is_Visible = ko.observable(true);
    self.CreatedOn = ko.observable();
    self.ProjectID = ko.observable();

    self.ProposedBudget = ko.observable();
    self.RevisedBudget = ko.observable();
    self.BudgetExpense = ko.observable();
    self.BudgetBalance = ko.observable();
    self.EstimatedBudgetExpense = ko.observable();
    self.EstimatedBudgetBalance = ko.observable();
};

var VoucherDeductionPrototype = function () {
    var self = this;
    self.DeductionMasterId = ko.observable();
    self.DeductionId = ko.observable();
    self.DeductionName = ko.observable();
    self.Reason = ko.observable();
    self.DeductionAmount = ko.observable();
    self.ExpenseVoucherId = ko.observable();
    self.Is_Visible = ko.observable(true);
};

var ProjectPrototype = function () {
    var self = this;
    self.VoucherCode = ko.observable();
    self.OrderTypeId = ko.observable();
    self.PartyId = ko.observable();
    self.PartyCode = ko.observable();
    self.ProjectId = ko.observable();
    self.BondNo = ko.observable();
    self.PayAmount = ko.observable();
    self.Description = ko.observable();
    self.IsActive = ko.observable(true);

    self.PartyName = ko.observable();
    self.PartyAddress = ko.observable();
    self.BankName = ko.observable();
    self.BranchAddress = ko.observable();
    self.IFSC = ko.observable();
    self.AccountNo = ko.observable();
    self.MobileNo = ko.observable();
    self.Email = ko.observable();
    self.PAN = ko.observable();
    self.GSTNo = ko.observable();

    self.OrderType = ko.observable();
    self.ProjectName = ko.observable();
    self.ContractBondNo = ko.observable();
    self.ContractorCode = ko.observable();
    self.WorkCodeId = ko.observable();
};

var VoucherRefundPrototype = function () {
    var self = this;
    self.VoucherCode = ko.observable();
    self.RefundTypeId = ko.observable();
    self.ReferenceId = ko.observable();
    self.ReferenceNo = ko.observable();
    self.RefundAmount = ko.observable();
    self.Description = ko.observable();
    self.UDF1 = ko.observable();
    self.UDF2 = ko.observable();
    self.UDF3 = ko.observable();
    self.UDF4 = ko.observable();
    self.UDF5 = ko.observable();
    self.IsActive = ko.observable(true);

    self.RefundType = ko.observable();
    self.IsPropertyRefund = ko.observable(true);
};

var ExpenseVoucherVVM = function (data) {
    var self = this;
    self.VoucherMasterVM = ko.observable(new ExpenseVoucherMasterPrototype());
    self.VoucherDetailVM = ko.observable(new ExpenseVoucherDetailsPrototype());
    self.VoucherWorkCodeVM = ko.observable(new VoucherWorkCodePrototype());
    self.ProjectVM = ko.observable(new ProjectPrototype());
    self.VoucherRefundVM = ko.observable(new VoucherRefundPrototype());

    self.ExpenseVoucherDetailsList = ko.observableArray([]);
    self.ProjectPartyList = ko.observableArray([]);
    self.ExpenseDeductionList = ko.observableArray([]);
    self.VoucherWorkCodeList = ko.observableArray([]);

    self.IsWorkCode = ko.observable("1");
    self.IsMultipleParty = ko.observable('0');

    self.ExpenseVoucherTypeDropDown = ko.observableArray(
        [
            { Text: "GENERAL", Value: 1 },
            { Text: "SALARY", Value: 2 },
            { Text: "LAND", Value: 3 },
            { Text: "LABOUR", Value: 4 },
            { Text: "CASH", Value: 5 }
        ]
    );

    self.ProjectOrderTypeDropDown = ko.observableArray(
        [
            { Text: "CONTRACT BOND", Value: 1 },
            { Text: "WORK ORDER", Value: 2 },
            { Text: "SUPPLY ORDER", Value: 3 },
            { Text: "EOI", Value: 4 },
            { Text: "MOU", Value: 5 },
            { Text: "OTHER", Value: 6 }
        ]
    );

    self.InitializeExpenseVoucher = function (voucherCode) {
        self.BindExpenseVoucherMaster(voucherCode);
        self.BindExpenseVoucherDetails(voucherCode);
        self.BindExpenseVoucherWorkCodeRelation(voucherCode);
        self.BindExpenseVoucherOrderDetail(voucherCode);
        self.BindExpenseVoucherDeductions(voucherCode);
        self.BindExpenseVoucherRefundDetail(voucherCode);
    };

    //Expense Voucher Master
    self.BindExpenseVoucherMaster = function (VoucherID) {
        Common.Ajax('GET', '/Payment/GetExpenseVoucherMasterByVoucherCode', { VoucherCode: VoucherID }, 'json', self.ExpenseVoucherMasterSuccessResponse);
    };
    self.ExpenseVoucherMasterSuccessResponse = function (response) {
        ko.mapping.fromJS(response, {}, self.VoucherMasterVM);

        if (response.VoucherTypeId != 4) {
            if (response.TaxApplicableType == "IGST") {
                $("#ExpenseGrid").data("kendoGrid").hideColumn(4);
                $("#ExpenseGrid").data("kendoGrid").hideColumn(5);
                $("#ExpenseGrid").data("kendoGrid").hideColumn(6);
                $("#ExpenseGrid").data("kendoGrid").hideColumn(7);
            }
            else if (response.TaxApplicableType == "SGST") {
                $("#ExpenseGrid").data("kendoGrid").hideColumn(3);
                $("#ExpenseGrid").data("kendoGrid").hideColumn(6);
                $("#ExpenseGrid").data("kendoGrid").hideColumn(7);
            }
        }
        else {
            if (response.TaxApplicableType == "IGST") {
                $("#ExpenseGrid").data("kendoGrid").hideColumn(4);
                $("#ExpenseGrid").data("kendoGrid").hideColumn(5);
                //$("#ExpenseGrid").data("kendoGrid").showColumn(6);
                //$("#ExpenseGrid").data("kendoGrid").showColumn(7);
            }
            else if (response.TaxApplicableType == "SGST") {
                $("#ExpenseGrid").data("kendoGrid").hideColumn(3);
                //$("#ExpenseGrid").data("kendoGrid").showColumn(4);
                //$("#ExpenseGrid").data("kendoGrid").showColumn(5);
            }
        }

        // WorkCode/WithoutWorkCode
        if (response.IsWorkCode == true) {
            self.IsWorkCode("1");
        }
        else { self.IsWorkCode("0"); }

        self.DisplayProjectOrderTypeById(response.ProjectOrderTypeId);
    };

    //Expense Voucher Details
    self.BindExpenseVoucherDetails = function (VoucherID) {
        Common.Ajax('GET', '/Payment/GetExpenseVoucherMasterDetailByVoucherCode', { VoucherCode: VoucherID }, 'json', self.ExpenseVoucherDetailsSuccessResponse);
    };
    self.ExpenseVoucherDetailsSuccessResponse = function (response) {
        ko.mapping.fromJS(response, {}, self.ExpenseVoucherDetailsList);
        ko.mapping.fromJS(response[0], {}, self.VoucherDetailVM);
    };

    //Expense Voucher WorkCode Relation
    self.BindExpenseVoucherWorkCodeRelation = function (VoucherID) {
        Common.Ajax('GET', '/Payment/GetExpenseVoucherWorkCodeDetailRelationByVoucherCode', { VoucherCode: VoucherID }, 'json', self.ExpenseVoucherWorkCodeRelationSuccessResponse);
    };
    self.ExpenseVoucherWorkCodeRelationSuccessResponse = function (response) {
        ko.mapping.fromJS(response, {}, self.VoucherWorkCodeList);
        ko.mapping.fromJS(response[0], {}, self.VoucherWorkCodeVM);
    };

    //Expense Voucher Order Detail
    self.BindExpenseVoucherOrderDetail = function (VoucherID) {
        Common.Ajax('GET', '/Payment/GetExpenseVoucherOrderDetailByVoucherCode', { VoucherCode: VoucherID }, 'json', self.ExpenseVoucherOrderDetailSuccessResponse);
    };
    self.ExpenseVoucherOrderDetailSuccessResponse = function (response) {
        ko.mapping.fromJS(response, {}, self.ProjectPartyList);
        ko.mapping.fromJS(response[0], {}, self.ProjectVM);
        if (response.length > 1) {
            self.IsMultipleParty("1");
        }
        else {
            self.IsMultipleParty("0");
        }
    };

    //Expense Voucher Deduction
    self.BindExpenseVoucherDeductions = function (VoucherID) {
        Common.Ajax('GET', '/Payment/GetExpenseVoucherDeductionsByVoucherCode', { VoucherCode: VoucherID }, 'json', self.ExpenseVoucherDeductionSuccessResponse);
    };
    self.ExpenseVoucherDeductionSuccessResponse = function (response) {
        ko.mapping.fromJS(response, {}, self.ExpenseDeductionList);
    };

    //Expense Voucher Refund detail
    self.BindExpenseVoucherRefundDetail = function (VoucherID) {
        Common.Ajax('GET', '/Payment/GetExpenseVoucherRefundsByVoucherCode', { VoucherCode: VoucherID }, 'json', self.ExpenseVoucherRefundSuccessResponse);
    };
    self.ExpenseVoucherRefundSuccessResponse = function (response) {
        if (response != null) {
            ko.mapping.fromJS(response, {}, self.VoucherRefundVM);
        }
    };

    self.DisplayProjectOrderTypeById = function (item) {
        var ordno = "Contract Bond No";
        var ordname = "Project Work Name";
        if (item != undefined && item != "") {
            if (item == 1) {
                ordno = "Contract Bond No";
                ordname = "Project Work Name";
            }
            else {
                ordno = "Order Reference No";
                ordname = "Work Order Name";
            }
        }
        $('.lbl-project-order-no').html(ordno);
        $('.lbl-project-order-name').html(ordname);
    };


    self.CancelData = function (expense) {
        window.location.href = "/Payment/ManageExVouchers";
    };

    self.Approved = function () {
        $('#SetRemarkPopUp').modal('show');
        self.VoucherMasterVM().IsApproved(parseInt(approved));
        //self.VoucherMasterVM().EntryType(self.EntryType());
        self.VoucherMasterVM().ApprovedBy(parseInt(UserId));
    };

    self.Rejected = function () {
        $('#SetRemarkPopUp').modal('show');
        self.VoucherMasterVM().IsApproved(parseInt(rejected));
        self.VoucherMasterVM().ApprovedBy(parseInt(UserId));
    };

    self.SaveVoucherStatus = function () {
        var totalpayAmount = 0;
        var balanceAmount = 0;
        $.each(self.ExpenseVoucherDetailsList(), function (index, val) {
            totalpayAmount = parseInt(totalpayAmount) + parseInt(val.PayableAmount());
        });
        if (self.VoucherWorkCodeList() != undefined && self.VoucherWorkCodeList().length > 0) {
            $.each(self.VoucherWorkCodeList(), function (index, val) {
                balanceAmount = parseInt(balanceAmount) + parseInt(val.Balance());
            });
        }

        if (balanceAmount > 0 && parseInt(totalpayAmount) > parseInt(balanceAmount)) {
            alertify.error("Payable Amount is greater than Balance Amount, Contact Administration");
            return false;
        }
        else if ($("#ExpenseVoucher").validationEngine('validate', { validateNonVisibleFields: false })) {
            var url = '/Payment/SaveExpenseVoucherStatus';

            if (self.VoucherMasterVM().VoucherCode() != undefined && self.VoucherMasterVM().VoucherCode() != null && self.VoucherMasterVM().VoucherCode() != "") {
                var dataToPost = ko.toJSON({
                    ExpenseVoucherMasterVM: self.VoucherMasterVM,
                    ExpenseVoucherDetailsVM: self.ExpenseVoucherDetailsList,
                    ExpenseOrderDetailVM: self.ProjectPartyList,
                    ExpenseVoucherWorkDetailsRelationVM: self.VoucherWorkCodeList,
                    ExpenseDeductionVM: self.ExpenseDeductionList
                });
                Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveVoucherStatusSuccessResponse);
            }
            else {
                //to do
            }
        }
        else {
            $("#ExpenseVoucher").validationEngine({});
        }
    };

    self.SaveVoucherStatusSuccessResponse = function (response) {
        if (response.ReturnType == "SUCCESS") {
            alertify.alert('EXPENSE VOUCHER', 'Voucher status updated successfully!', function () { window.location.href = "/Payment/ManageExVouchers"; });
        }
        else
            Common.DisplayError('Provider failed to update. Please Contact Admin.');
    };
};
