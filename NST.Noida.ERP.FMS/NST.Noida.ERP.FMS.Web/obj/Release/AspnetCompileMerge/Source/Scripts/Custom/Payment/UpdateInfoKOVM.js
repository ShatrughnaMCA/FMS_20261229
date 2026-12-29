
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
    self.PaymentModeId = ko.observable();
}

var PaymentVoucherVM = function (data) {
    var self = this;
    self.PaymentVM = ko.observable(new PaymentVoucherPrototype());

    self.PaymentVoucherTempList = ko.observableArray([]);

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
        self.BindBankDropDownList();
        self.BindBanksBranchDropDownList();
        self.BindPaymentModeDropDownList();

        self.PaymentVM().PaymentModeId("29");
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
            //"change": self.SearchDeductedTaxByType,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetFinancialYearListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "FinancialYearCode",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "FinancialYearCode",
            "optionLabel": "--select--"
        });
    };

    self.BindVoucherDropDownList = function () {
        var datatosend = { "PaymentModeId": _voucher.PaymentVM().PaymentModeId() };
        jQuery("#VoucherDropDownList").kendoDropDownList({
            "select": self.VoucherDropDownListSelectEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                //"transport": { "read": { "url": "/Payment/GetPaymentVoucherListAsDataSource", "data": ko.toJSON(self.PaymentVM()) } },
                "transport": {
                    "read": { "url": "/Payment/GetPaymentVoucherByTypeAsDataSource", "data": { "PaymentModeId": _voucher.PaymentVM().PaymentModeId() } }
                },
                "pageSize": 100, "page": 0, "total": 0,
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
        if (self.PaymentVM().PaymentModeId() == "31") {
            var _pyvoucher = jQuery("#VoucherDropDownList").data("kendoDropDownList").dataSource._data;
            self.PaymentVM().VoucherNumber(e.dataItem.VoucherNumber);
            self.PaymentVM().VoucherDate(e.dataItem.VoucherDate);
            //self.PaymentVM().PartyCode(e.dataItem.PartyCode);
            //self.PaymentVM().PartyId(e.dataItem.PartyCode);
            //self.PaymentVM().PartyName(e.dataItem.PartyName);
            self.PaymentVM().BankName(e.dataItem.BankName);
            self.PaymentVM().BranchName(e.dataItem.BranchName);
            self.PaymentVM().PaidAmount(e.dataItem.PaidAmount);
            //self.PaymentVM().LedgerId(e.dataItem.LedgerId);
            //self.PaymentVM().BranchLedgerCode(e.dataItem.BranchLedgerCode);
        }
        else {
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
    }

    self.PaymentVM().PaymentModeId.subscribe(function (typeId) {
        _voucher.PaymentVM().PaymentModeId(typeId);
        jQuery("#VoucherDropDownList").data("kendoDropDownList").dataSource.read();
    });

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
        return { BankType: "Debit" };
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

    self.AddModifiedVoucher = function () {
        var _payvoucher = new PaymentVoucherPrototype();
        ko.mapping.fromJS(self.PaymentVM(), {}, _payvoucher);
        var banklist = jQuery("#BankDropDownList").data("kendoDropDownList").dataSource._data;
        var branchlist = jQuery("#BankBranchDropDownList").data("kendoDropDownList").dataSource._data;
        _payvoucher.BankName(banklist.find(b => b.bankId == self.PaymentVM().BankCode()).bankName);
        _payvoucher.BranchName(branchlist.find(b => b.branchId == self.PaymentVM().BranchCode()).branchName);
        self.PaymentVoucherTempList.push(_payvoucher);
    };

 
    self.SavePaymentVoucher = function () {
        if ($("#PaymentContainer").validationEngine('validate', { validateNonVisibleFields: false })) {
            var url = '/Payment/UpdatePaymentVoucherMasterDetail';
            
            var dataToPost = ko.toJSON(self.PaymentVoucherTempList);
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SavePaymentVoucherSuccessResponse);
        }
    }
    self.SavePaymentVoucherSuccessResponse = function (response) {
        if (response.Status == "SUCCESS") {
            alertify.alert("Payment Voucher", "Payment Voucher updated successfully.", function () { window.location.reload(true); });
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
}



