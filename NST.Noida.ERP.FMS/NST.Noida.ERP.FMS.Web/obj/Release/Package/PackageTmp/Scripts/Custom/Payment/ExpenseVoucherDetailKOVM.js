var VoucherMasterPrototype = function () {
    var self = this;
    self.VoucherCode = ko.observable();
    self.VoucherNumber = ko.observable();
    self.VoucherDate = ko.observable();
    self.DepartmentId = ko.observable(0);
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
    self.TypeEntry = ko.observable();
    self.TaxApplicableType = ko.observable();

    self.ProjectType = ko.observable();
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
    self.VoucherTypeId = ko.observable(1);
    self.ProjectOrderTypeId = ko.observable(1);
    self.FYCode = ko.observable("2023-24");
    self.DivisionRegisterNo = ko.observable();
    self.CentralAccountRegisterNo = ko.observable();
    self.GrossAmount = ko.observable();
    self.TotalGST = ko.observable();
    self.Narration = ko.observable();

    self.Department = ko.observable();
    self.SubDepartment = ko.observable();
};

var VoucherDetailsPrototype = function () {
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

    self.CGSTPercentage = ko.observable(9);
    self.SGSTPercentage = ko.observable(9);
    self.IGSTPercentage = ko.observable(18);

    self.TDSPercentage = ko.observable(6);
    self.ITSectionName = ko.observable();
    self.ITSection = ko.observable();
    self.TDS = ko.observable();
    self.EPF = ko.observable();
    self.ESI = ko.observable();
    self.EmployerPercent = ko.observable();
    self.EmployerCommission = ko.observable();
    self.PayableAmount = ko.observable();
    self.Description = ko.observable();
    self.IsActive = ko.observable(true);
    self.Variation = ko.observable(0);
    self.Compensation = ko.observable(0);
    self.Allowance = ko.observable(0);
    self.DebitAdjustment = ko.observable(0);
    self.CreditAdjustment = ko.observable(0);
    self.GrossAmount = ko.observable();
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
};

var ExpenseVoucherVVM = function () {
    var self = this;
    self.VoucherMasterVM = ko.observable(new VoucherMasterPrototype());
    self.VoucherDetailVM = ko.observable(new VoucherDetailsPrototype());
    self.VoucherWorkCodeVM = ko.observable(new VoucherWorkCodePrototype());
    self.WorkCodeRelationVM = ko.observable(new VoucherWorkCodePrototype());
    self.VoucherDeductionVM = ko.observable(new VoucherDeductionPrototype());
    self.ProjectVM = ko.observable(new ProjectPrototype());
    self.RefundVM = ko.observable(new VoucherRefundPrototype());


    self.VoucherDetailsList = ko.observableArray([]);
    self.VoucherDetailsList.push(new VoucherDetailsPrototype());
    self.VoucherWorkCodeList = ko.observableArray([]);
    //self.VoucherWorkCodeList.push(new VoucherWorkCodePrototype());
    self.VoucherOrderDetailList = ko.observableArray([]);
    self.VoucherDeductionList = ko.observableArray([]);

    self.IsWorkCode = ko.observable("1");
    self.CheckTaxType = ko.observable("1");

    self.EPF = ko.observable();
    self.ESI = ko.observable();
    self.EmployerPercent = ko.observable(2.5);
    self.EmployerCommission = ko.observable(0);
    self.ExpDetailGrossAmount = ko.observable();

    self.ITSectionDropDown = ko.observableArray(
        [
            { Text: "IT-1", Value: 17 },
            { Text: "IT-2", Value: 18 },
            { Text: "IT-3", Value: 19 }
        ]
    );

    self.InitializeExpenseVoucher = function (voucerCode) {
        self.BindExpenseVoucherMaster(voucerCode);
        self.BindExpenseVoucherDetails(voucerCode);
        self.BindExpenseVoucherWorkCodeRelation(voucerCode);
        self.BindExpenseVoucherOrderDetail(voucerCode);
        self.BindExpenseVoucherDeductions(voucerCode);
        self.BindExpenseVoucherRefundDetail(voucerCode);
    };
    //Expense Voucher Master
    self.BindExpenseVoucherMaster = function (VoucherID) {
        Common.Ajax('GET', '/Payment/GetExpenseVoucherMasterByVoucherCode', { VoucherCode: VoucherID }, 'json', self.ExpenseVoucherMasterSuccessResponse);
    };
    self.ExpenseVoucherMasterSuccessResponse = function (response) {
        ko.mapping.fromJS(response, {}, self.VoucherMasterVM);

        if (response.TaxApplicableType == "IGST") {
            self.CheckTaxType("2");
            $("#ExpenseGrid").data("kendoGrid").showColumn(3);
            $("#ExpenseGrid").data("kendoGrid").hideColumn(4);
            $("#ExpenseGrid").data("kendoGrid").hideColumn(5);
        }
        else if (response.TaxApplicableType == "SGST") {
            self.CheckTaxType("1");
            $("#ExpenseGrid").data("kendoGrid").hideColumn(3);
            $("#ExpenseGrid").data("kendoGrid").showColumn(4);
            $("#ExpenseGrid").data("kendoGrid").showColumn(5);
        }
        // WorkCode/WithoutWorkCode
        if (response.IsWorkCode == true) {
            self.IsWorkCode("1");
        }
        else { self.IsWorkCode("0"); }
    };

    //Expense Voucher Details
    self.BindExpenseVoucherDetails = function (VoucherID) {
        Common.Ajax('GET', '/Payment/GetExpenseVoucherMasterDetailByVoucherCode', { VoucherCode: VoucherID }, 'json', self.ExpenseVoucherDetailsSuccessResponse);
    };
    self.ExpenseVoucherDetailsSuccessResponse = function (response) {
        ko.mapping.fromJS(response, {}, self.VoucherDetailsList);
        ko.mapping.fromJS(response[0], {}, self.VoucherDetailVM);
        if (self.VoucherMasterVM().ProjectOrderTypeId() == 7) {
            self.EPF(response[0].EPF);
            self.ESI(response[0].ESI);
            self.EmployerPercent(response[0].EmployerPercent);
            self.EmployerCommission(response[0].EmployerCommission);
            //var gross = response[0].Amount + response[0].EPF + response[0].ESI + response[0].EmployerCommission;
            self.ExpDetailGrossAmount(response[0].GrossAmount);
        }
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
        ko.mapping.fromJS(response, {}, self.VoucherOrderDetailList);
        ko.mapping.fromJS(response[0], {}, self.ProjectVM);
    };
    //Expense Voucher Deduction
    self.BindExpenseVoucherDeductions = function (VoucherID) {
        Common.Ajax('GET', '/Payment/GetExpenseVoucherDeductionsByVoucherCode', { VoucherCode: VoucherID }, 'json', self.ExpenseVoucherDeductionSuccessResponse);
    };
    self.ExpenseVoucherDeductionSuccessResponse = function (response) {
        ko.mapping.fromJS(response, {}, self.VoucherDeductionList);
    };
    //Expense Voucher Refund detail
    self.BindExpenseVoucherRefundDetail = function (VoucherID) {
        Common.Ajax('GET', '/Payment/GetExpenseVoucherRefundsByVoucherCode', { VoucherCode: VoucherID }, 'json', self.ExpenseVoucherRefundSuccessResponse);
    };
    self.ExpenseVoucherRefundSuccessResponse = function (response) {
        if (response != null) {
            ko.mapping.fromJS(response, {}, self.RefundVM);
        } 
    };

    //Reject Expense voucher 
    self.RejectExpenseVoucher = function () {
        $('#SetRemarkPopUp').modal('show');
        self.VoucherMasterVM().Remarks("REJECTED");
        self.VoucherMasterVM().IsApproved(0);
        self.VoucherMasterVM().ApprovedBy(parseInt(UserId));
    };

    //Approve Expense voucher 
    self.ApproveExpenseVoucher = function () {
        var _grossAmount = self.VoucherMasterVM().GrossAmount();
        var flag = true;
        if (self.VoucherWorkCodeList().length > 0) {
            var wc = self.VoucherWorkCodeList()[0];
            if (wc != undefined && wc != null) {
                var balanceAmount = wc.Balance();
                if (self.VoucherMasterVM().IsWorkCode() == true) {
                    //if (parseInt(_grossAmount) > parseInt(balanceAmount)) {
                    //    alertify.error("Gross Amount is greater than Balance Amount, Contact A.O. to Transfer Budget");
                    //    flag = false;
                    //    return false;
                    //}
                }
            }
            else {
                alertify.error("Work Code detail is not updated, Contact Administration");
                flag = false;
                return false;
            }
        }

        if (flag) {
            $('#SetRemarkPopUp').modal('show');
            self.VoucherMasterVM().Remarks("APPROVED");
            self.VoucherMasterVM().IsApproved(parseInt(approved));
            self.VoucherMasterVM().ApprovedBy(parseInt(UserId));
        }
    };

    self.SaveExpenseVoucherStatus = function () {
        var _remarks = self.VoucherMasterVM().Remarks();
        var _crno = self.VoucherMasterVM().CentralAccountRegisterNo();
        var flag = true;
        var msg = "";
        if (_remarks == undefined || _remarks == "" || _remarks == null) {
            alertify.error("Please enter remarks");
            flag = false;
            return false;
        }
        else if (_crno == undefined || _crno == '' || _crno == null) {
            alertify.error("Please enter central account register no");
            flag = false;
            return false;
        }
        else {
            var dataToPost = ko.toJSON(self.VoucherMasterVM);
            var url = '/Payment/SaveExpenseVoucherMasterStatus';
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.ExpenseVoucherStatusResponse);
        }  
    };

    self.ExpenseVoucherStatusResponse = function (response) {
        if (response != null) {
            //alertify.alert('Expense Voucher', 'Voucher Updated Successfully.', function () { window.location.reload(true); });
            window.location.href = "/Payment/ManageExpenseVoucher";
        }
        else {
            alertify.error("Provider failed to update status, try again later");
        }
    };

};
