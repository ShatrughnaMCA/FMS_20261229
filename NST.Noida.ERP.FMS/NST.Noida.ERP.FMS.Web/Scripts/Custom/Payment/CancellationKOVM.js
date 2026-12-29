
var PaymentVoucherPrototype = function () {
    var self = this;
    self.VoucherCode = ko.observable();
    self.VoucherNumber = ko.observable();
    self.VoucherDate = ko.observable();
    self.VendorCode = ko.observable();
    self.PartyId = ko.observable();
    self.PartyName = ko.observable();
    self.PartyCode = ko.observable();
    self.BankCode = ko.observable();
    self.BranchCode = ko.observable();
    self.BankName = ko.observable();
    self.BranchName = ko.observable();
    self.LedgerId = ko.observable();
    self.BranchLedgerCode = ko.observable();
    self.AccountNo = ko.observable();
    self.PaidAmount = ko.observable();
    self.IsActive = ko.observable(true);
    self.IsDispatched = ko.observable();
    self.ModeOfPaymentCode = ko.observable(29);
    self.FinancialYearCode = ko.observable("2021-22");
    self.PayModeId = ko.observable("29");
    self.Narration = ko.observable();

    self.ExVoucherCode = ko.observable();
    self.ExVoucherNumber = ko.observable();
    self.ExVoucherDate = ko.observable();
    self.GrossAmount = ko.observable();
    self.NetPayable = ko.observable();
    self.TDSAmount = ko.observable();
    self.TotalDeduction = ko.observable();
    self.TotalGST = ko.observable();
    self.VoucherTypeId = ko.observable();
    self.Remarks = ko.observable();
}

var PaymentVoucherVM = function (data) {
    var self = this;
    self.PaymentVM = ko.observable(new PaymentVoucherPrototype());
    self.ExpenseVM = ko.observable(new PaymentVoucherPrototype());

    self.PaymentVoucherTempList = ko.observableArray([]);
    self.ExpenseVoucherTempList = ko.observableArray([]);

    self.PaymentModeDropDownList = ko.observableArray(
        [
            { PaymentMode: "RTGS", PaymentModeId: 31 },
            { PaymentMode: "CHEQUE", PaymentModeId: 29 },
            { PaymentMode: "CASH", PaymentModeId: 68 }
        ]
    );

    self.InitializeBasicData = function () {
        self.BindFinancialYearDropDownList();
        self.BindVoucherDropDownList();
        //self.BindBankDropDownList();
        //self.BindBanksBranchDropDownList();
        //self.BindPaymentModeDropDownList();
        self.BindDropDownExVoucherMaster();
    }

    self.BindPaymentModeDropDownList = function () {
        jQuery("#PaymentModeDropDownList").kendoDropDownList({
            "dataSource": { "data": self.PaymentModeDropDownList() },
            "dataTextField": "PaymentMode",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "PaymentModeId",
            "optionLabel": "--select--"
        });
    };

    self.BindFinancialYearDropDownList = function () {
        jQuery("#FinancialYearDropDownList").kendoDropDownList({
            "dataBound": self.FinancialYearDataBoundEvent,
            "change": self.FinancialYearChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetFinanialYearListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "FYYearCode",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "FYYearCode",
            "optionLabel": "--select--"
        });
    };

    self.FinancialYearDataBoundEvent = function (e) {
        var fy = e.sender.dataSource._data.find(x => x.IsCurrentFinancialYear == true);
        self.PaymentVM().FinancialYearCode(fy.FYYearCode);
        jQuery("#FinancialYearDropDownList").data("kendoDropDownList").text(fy.FYYearCode);

    }

    self.FinancialYearChangeEvent = function (e) {
        jQuery("#VoucherDropDownList").data("kendoDropDownList").dataSource.read();
        jQuery("#DropDownExVoucherMaster").data("kendoDropDownList").dataSource.read();
    }

    self.FilterFinancialYear = function () {
        return { FinancialYearCode : self.PaymentVM().FinancialYearCode() };
    }

    self.BindVoucherDropDownList = function () {
        jQuery("#VoucherDropDownList").kendoDropDownList({
            "select": self.VoucherDropDownListSelectEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetPaymentVoucherListAsDataSource", "data": self.FilterFinancialYear } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "VoucherNumber",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "VoucherCode",
            "optionLabel": "--select--"
        });
    };

    self.VoucherDropDownListSelectEvent = function (e) {
        var _pyvoucher = jQuery("#VoucherDropDownList").data("kendoDropDownList").dataSource._data;
        self.PaymentVM().VoucherNumber(e.dataItem.VoucherNumber);
        self.PaymentVM().VoucherDate(e.dataItem.VoucherDate);
        self.PaymentVM().PartyCode(e.dataItem.PartyCode);
        self.PaymentVM().PartyId(e.dataItem.PartyCode);
        self.PaymentVM().PartyName(e.dataItem.PartyName);
        self.PaymentVM().BankName(e.dataItem.BankName);
        self.PaymentVM().BranchName(e.dataItem.BranchName);
        self.PaymentVM().PaidAmount(e.dataItem.PaidAmount);
        self.PaymentVM().LedgerId(e.dataItem.LedgerId);
        self.PaymentVM().BranchLedgerCode(e.dataItem.BranchLedgerCode);
    }

    self.BindDropDownExVoucherMaster = function () {
        jQuery("#DropDownExVoucherMaster").kendoDropDownList({
            "select": self.ExpenseVoucherSelectEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetDropDownExpenseVoucherAsDataSource", "data": self.FilterFinancialYear } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true,
                "filter": [], "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "VoucherNumber",
            "filter": "contains",
            "dataValueField": "VoucherCode",
            "optionLabel": "---select voucher---"
        });
    }

    self.ExpenseVoucherSelectEvent = function (e) {
        if (e != undefined && e != null) {
            self.ExpenseVM().ExVoucherNumber(e.dataItem.VoucherNumber);
            self.ExpenseVM().ExVoucherDate(e.dataItem.VoucherDate);
            self.ExpenseVM().PartyCode(e.dataItem.PartyCode);
            self.ExpenseVM().PartyName(e.dataItem.PartyName);
            self.ExpenseVM().TotalGST(e.dataItem.TotalGST);
            self.ExpenseVM().GrossAmount(e.dataItem.GrossAmount);
            self.ExpenseVM().NetPayable(e.dataItem.NetPayable);
            self.ExpenseVM().TDSAmount(e.dataItem.TDSTotal);
        }

    }

    self.BindBankDropDownList = function () {
        jQuery("#BankDropDownList").kendoDropDownList({
            "select": self.BankNameSelectEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetBankListAsDataSource", "data": self.FilterBankType } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "optionLabel": "--select--",
            "dataTextField": "bankName",
            "dataValueField": "bankId",
            "filter": "contains",
            "height": 290,
            "minLength": 3
        });
    };
    self.BankNameSelectEvent = function (e) {
        if (e != undefined) {
            //ko.mapping.fromJS(e.dataItem, {}, self.BankMasterVM);
            //self.PaymentVM().BankCode(e.dataItem.bankId);
        }
    }
    self.FilterBankType = function () {
        return { BankType: null };
    }

    self.BindBanksBranchDropDownList = function () {
        jQuery("#BankBranchDropDownList").kendoDropDownList({
            "select": self.BanksBranchNameSelectEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetBanksBranchListAsDataSource", "data": self.FilterBankId } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "optionLabel": "--select--",
            "dataTextField": "branchName",
            "dataValueField": "branchId",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "cascadeFrom": "BankDropDownList",
            "cascadeFromField": "bankId",
            "template": "<span>#: data.branchName # <b> [ #: data.Bank_BranchCode # ]</b><span>"
        });
    };
    self.BanksBranchNameSelectEvent = function (e) {
        if (e != undefined) {
            //ko.mapping.fromJS(e.dataItem, {}, self.BanksBranchVM);
            //self.PaymentVM().BranchLedgerCode(e.dataItem.BranchLedgerId);
            //self.PaymentVM().BranchCode(e.dataItem.branchId);
        }
    }

    self.FilterBankId = function () {
        return { bankId: self.PaymentVM().BankCode() };
    }
  

    self.Back = function () {
        window.location.href = "/Payment/Index";
    }

    self.AddPaymentVoucher = function () {
        var nrsn = self.PaymentVM().Narration();
        if (nrsn != undefined && $.trim(nrsn) != "") {
            var _payvoucher = new PaymentVoucherPrototype();
            ko.mapping.fromJS(self.PaymentVM(), {}, _payvoucher);
            _payvoucher.VoucherTypeId(2);
            self.PaymentVoucherTempList.push(_payvoucher);
        }
        else {
            alertify.error("Please Fill Narration(Reason For Cancellation)!");
        }
    };

    self.AddExpenseVoucher = function () {
        var nrsn = self.ExpenseVM().Narration();
        if (nrsn != undefined && $.trim(nrsn) != "") {
            var _payvoucher = new PaymentVoucherPrototype();
            ko.mapping.fromJS(self.ExpenseVM(), {}, _payvoucher);
            _payvoucher.VoucherTypeId(1);
            self.ExpenseVoucherTempList.push(_payvoucher);
        }
        else {
            alertify.error("Please Fill Narration(Reason For Cancellation)!");
        }
    };

    self.SaveExpenseVoucher = function () {
        if ($("#PaymentContainer").validationEngine('validate', { validateNonVisibleFields: false })) {
            var url = '/Payment/SaveCancellationDetail';
            var dataToPost = ko.toJSON(self.ExpenseVoucherTempList);
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SavePaymentVoucherSuccessResponse);
        }
    }
 
    self.SavePaymentVoucher = function () {
        if ($("#PaymentContainer").validationEngine('validate', { validateNonVisibleFields: false })) {
            var url = '/Payment/SaveCancellationDetail';           
            var dataToPost = ko.toJSON(self.PaymentVoucherTempList);
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SavePaymentVoucherSuccessResponse);
        }
    }
    self.SavePaymentVoucherSuccessResponse = function (response) {
        if (response.Status == "SUCCESS") {
            alertify.alert("Exp/Pay Voucher Info", "Voucher updated successfully.", function () { window.location.reload(true); });
        }
        else {
            alertify.error("Provider failed to save data, try again.");
        }
    }


    self.RemoveVoucher = function (data) {
        if (data != null && data != undefined) {
            if (self.PaymentVoucherTempList != null && self.PaymentVoucherTempList != undefined) {
                self.PaymentVoucherTempList.remove(data);
            }
        }
    }

    self.RemoveExpenseVoucher = function (data) {
        if (data != null && data != undefined) {
            if (self.ExpenseVoucherTempList != null && self.ExpenseVoucherTempList != undefined) {
                self.ExpenseVoucherTempList.remove(data);
            }
        }
    }

    self.ActivateVoucherPanel = function (id) {
        if (id == 1) {
            $('#collapse1').on('shown.bs.collapse', function () {
                console.log("Payment Voucher Opened")
                self.ExpenseVM().VoucherTypeId(id);
            });

            $('#collapse1').on('hidden.bs.collapse', function () {
                console.log("Closed")
                self.ExpenseVM().VoucherTypeId(0);
            });
        }
        if (id == 2) {
            $('#collapse2').on('shown.bs.collapse', function () {
                console.log("Expense Voucher Opened")
                self.PaymentVM().VoucherTypeId(id);
            });

            $('#collapse2').on('hidden.bs.collapse', function () {
                console.log("Closed")
                self.PaymentVM().VoucherTypeId(0);
            });
        }
    }
}



