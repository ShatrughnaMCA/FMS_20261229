var PaymentVoucherVendorMaster = function () {
    var self = this;
    self.VoucherCode = ko.observable();
    self.VoucherNumber = ko.observable();
    self.VoucherDate = ko.observable();
    self.VendorCompanyCode = ko.observable();
    self.VendorCode = ko.observable();
    self.BankCode = ko.observable();
    self.ChequeNumber = ko.observable();
    self.ChequeDate = ko.observable();
    self.IsActive = ko.observable(true);
    self.CreatedBy = ko.observable();
    self.CreatedDate = ko.observable();
    self.ModifiedBy = ko.observable();
    self.ModifiedDate = ko.observable();

    self.PartyId = ko.observable();
    self.LedgerId = ko.observable();

    self.VendorName = ko.observable();
    self.BankName = ko.observable();
    self.BranchName = ko.observable();
    self.Address = ko.observable();
    self.AccountNo = ko.observable();

    self.ModeOfPaymentCode = ko.observable(29);
    self.BranchCode = ko.observable();
    self.BranchLedgerCode = ko.observable();

    self.PaymentBankName = ko.observable();
    self.PaymentBranchName = ko.observable();
    self.ModeOfPaymentName = ko.observable("Cheque");

    self.UniqueTransactionNumber = ko.observable();
    self.FinancialYearCode = ko.observable("2023-24");
}

var PaymentVoucherVendorDetail = function () {
    var self = this;
    self.ID = ko.observable();
    self.VoucherCode = ko.observable();
    self.Amount = ko.observable();
    self.AmountPaid = ko.observable();
    self.DueAmount = ko.observable();
    self.ToPay = ko.observable();

    self.Desciprtion = ko.observable();
    self.PayStatus = ko.observable();
    self.PayStatusView = ko.observable();
    self.IsPay = ko.observable(false);// checked /uncheked
    self.ExpenseVoucherCode = ko.observable(false);

    self.IsActive = ko.observable(true);

    self.VoucherNumber = ko.observable();
    self.VoucherDate = ko.observable();
    self.PaymentVoucherNumber = ko.observable();
}

var PaymentVoucherVVM = function (data) {
    var self = this;
    self.PaymentMasterVM = ko.observable(new PaymentVoucherVendorMaster());
    self.PaymentDetailsVM = ko.observableArray([new PaymentVoucherVendorDetail()]);
    
    self.PaidVoucherList = ko.observableArray([]); // Paid Expense Voucher View

    self.PaymentModeDropDownList = ko.observableArray(
        [
            { PaymentMode: "RTGS", PaymentModeId: 31 },
            { PaymentMode: "CHEQUE", PaymentModeId: 29 },
            { PaymentMode: "CASH", PaymentModeId: 68 }
        ]
    );

    self.InitializeBasicData = function () {
        self.BindFinancialYearList();
        self.BindPartyNameListComboBox();
        self.BindBankDropDownList();
        self.BindBanksBranchDropDownList();
        
    }

    self.BindFinancialYearList = function () {
        $("#FinancialYearDropDownList").kendoDropDownList({
            dataTextField: "FYYearCode",
            dataValueField: "FYYearCode",
            dataSource: {
                transport: {
                    read: {
                        type: "GET",
                        dataType: "json",
                        url: '/Budget/GetFinancialYearList'
                    }
                }
            },
            //index: 4,
            change: self.FinancialYearChangeEvent,
            dataBound: self.FinancialYearDataBoundEvent
        });
    }

    self.FinancialYearDataBoundEvent = function (e) {
        var FY = e.sender.dataSource.data().find(x => x.IsCurrentFinancialYear == true);
        $("#FinancialYearDropDownList").data("kendoDropDownList").value(FY.FYYearCode);
        self.PaymentMasterVM().FinancialYearCode(FY.FYYearCode);
    }

    self.FinancialYearChangeEvent = function (e) {
        var partyId = self.PaymentMasterVM().VendorCode();
        var fycode = self.PaymentMasterVM().FinancialYearCode();
        self.ReadPaymentDetailsByParty(partyId, fycode);
    }

    self.BindPartyNameListComboBox = function () {
        jQuery("#PartyListComboBox").kendoComboBox({
            "change": self.PartyNameChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetExpensePartyDetailsAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "PartyWithCode",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "template": "\u003clabel\u003e#: data.PartyName #   \u003c/br\u003e\u003cb\u003e[Party Code - #: data.PartyCode #]\u003c/b\u003e\u003c/label\u003e",
            "dataValueField": "PartyId",
            "placeholder": "---Select Party---"
        });
    };

    self.PartyNameChangeEvent = function (e) {
        if (e.sender._cascadedValue != undefined && e.sender._cascadedValue != "") {
            var partylist = jQuery("#PartyListComboBox").data("kendoComboBox").dataSource._data;
            var party = partylist.find(x => x.PartyId == e.sender._cascadedValue);
            self.PaymentMasterVM().VendorName(party.PartyName);
            self.PaymentMasterVM().BankName(party.BankName);
            self.PaymentMasterVM().BranchName(party.BranchName);
            self.PaymentMasterVM().Address(party.PartyAddress);
            self.PaymentMasterVM().AccountNo(party.PartyAcno);
        }
        else {
            self.PaymentMasterVM().VendorName('');
            self.PaymentMasterVM().BankName('');
            self.PaymentMasterVM().BranchName('');
            self.PaymentMasterVM().Address('');
            self.PaymentMasterVM().AccountNo('');
        }
    }

    self.PaymentMasterVM().ModeOfPaymentCode.subscribe(function (item) {
        if (item != undefined && item != "") {
            if (parseInt(item) == 31) {
                self.PaymentMasterVM().ModeOfPaymentName('RTGS');
            }
            else if (parseInt(item) == 29) {
                self.PaymentMasterVM().ModeOfPaymentName('Cheque');
            }
            else if (parseInt(item) == 68) {
                self.PaymentMasterVM().ModeOfPaymentName('Cash/Reference');
            }
            else if (parseInt(item) == 72) {
                self.PaymentMasterVM().ModeOfPaymentName('Demand Draft');
            }
        }
        else {
            self.PaymentMasterVM().ModeOfPaymentName('Reference');
        }
    });

    self.BindBankDropDownList = function () {
        jQuery("#BankDropDownList").kendoDropDownList({
            "change": self.BankNameChangeEvent,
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

    self.BankNameChangeEvent = function (e) {
        if (e.sender._cascadedValue != undefined && e.sender._cascadedValue != "") {
            var banklist = jQuery("#BankDropDownList").data("kendoDropDownList").dataSource._data;
            var bank = banklist.find(b => b.bankId == e.sender._cascadedValue);
            self.PaymentMasterVM().BankCode(e.sender._cascadedValue);
        }
        else {
            self.PaymentMasterVM().BankCode("");
        }
    }
    self.FilterBankType = function () {
        return { BankType: null };
    }

    self.BindBanksBranchDropDownList = function () {
        jQuery("#BanksBranchDropDownList").kendoDropDownList({
            "change": self.BanksBranchNameChangeEvent,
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
            //"template": "<label>#=branchName# [#=Bank_BranchCode#]</label>",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "cascadeFrom": "BankDropDownList",
            "cascadeFromField": "bankId"
        });
    };

    self.BanksBranchNameChangeEvent = function (e) {
        if (e.sender._cascadedValue != undefined && e.sender._cascadedValue != "") {
            var branchlist = jQuery("#BanksBranchDropDownList").data("kendoDropDownList").dataSource._data;
            var branch = branchlist.find(br => br.branchId == e.sender._cascadedValue);
            self.PaymentMasterVM().BranchCode(branch.branchId);
            self.PaymentMasterVM().BranchLedgerCode(branch.BranchLedgerId);
        }
        else {
            self.PaymentMasterVM().BranchCode("");
            self.PaymentMasterVM().BranchLedgerCode("");
        }
    }

    self.FilterBankId = function () {
        return { bankId: self.PaymentMasterVM().BankCode() };
    }

    self.PaymentMasterVM().VendorCode.subscribe(function (item) {       
        if (item != undefined && item != "") {
            self.PaymentMasterVM().PartyId(item);
            var fycode = self.PaymentMasterVM().FinancialYearCode();
            self.ReadPaymentDetailsByParty(item, fycode);
        }
        else {
            self.PaymentDetailsVM.removeAll();
        }
    });

    self.ReadPaymentDetailsByParty = function (partyId, fycode) {
        if (partyId != undefined && partyId != "") {
            Common.Ajax('GET', '/Payment/GetPaymentDetailByParty', { VendorCode: partyId, FinancialYearCode: fycode }, 'json', self.PaymentDetailSuccessResponse);
        }
        else {
            self.PaymentDetailsVM.removeAll();
        }
    }

    self.PaymentDetailSuccessResponse = function (response) {
        if (response != null) {
            ko.mapping.fromJS(response, {}, self.PaymentDetailsVM);
        }
    }


    self.OpenWindowForPayment = function () {
        //ClearData();
        $('#OpenPopUpModal').modal('hide');
        var Count = 0;
        $.each(self.PaymentDetailsVM(), function (index, val) {
            var amt = self.ValidatePaidAmount(val.Amount(), val.AmountPaid());
            if (val.IsPay() !== null && val.IsPay() != false) //&& parseFloat(val.ToPay()) > 0
            {
                if (parseFloat(amt) < parseFloat(val.ToPay())) {
                    Count = 2;
                    return;
                }
                else if (parseFloat(val.ToPay()) <= 0) {
                    Count = 3; return;
                }
                else {
                    if (Count == 0) {
                        Count = 1;
                    }
                }
            }
        });

        if (Count == 1) {
            $('#OpenPopUpModal').modal('show');
            //ClearData();
            return;
        }
        else if (Count == 0) {
            Common.DisplayError("Select at least one entry for payment.");

        } else if (Count == 3) {
            Common.DisplayError("To Pay amount should be greater than zero.");
        }
        else if (Count == 2) { Common.DisplayError("Amount shouldn't be less than sum of Paid Amount And To Pay Amount"); }
    }
    
    self.OpenPaidVoucherKendoWindow = function (data) {
        $('#OpenPopUpModalView').modal('show');
        var voucherCode = data.VoucherCode();
        if (voucherCode != undefined && voucherCode != "") {
            Common.Ajax('GET', '/Payment/GetPaymentVoucherVendorDetails', { ExpenseVoucherNumber: voucherCode }, 'json', GetPaymentDetailSuccessHandler);
            function GetPaymentDetailSuccessHandler(response) {
                if (response != null) {
                    ko.mapping.fromJS(response, { }, self.PaidVoucherList);
                }
            }
        }
    }

    self.Back = function () {
        window.location.href = "/Payment/Index/196";
    }

    self.ClosePaymentWindow = function () {
        $('#OpenPopUpModal').modal('hide');
    }
    self.ClosePaidVoucherWindow = function () {
        $('#OpenPopUpModalView').modal('hide');
    }

    self.CreatePaymentVoucherVendor = function () {
        if ($("#PaymentVoucher").validationEngine('validate', { validateNonVisibleFields: false })) {
            var url = '/Payment/CreatePaymentVoucherVendor';

            self.PaymentDetailsVM.remove(function (val) { return val.IsPay() === null || val.IsPay() === false });
            $.each(self.PaymentDetailsVM(), function (index, val) {
                val.VoucherDate(new Date(parseInt(val.VoucherDate().replace(/(^.*\()|([+-].*$)/g, ''))));

                if (parseFloat(val.ToPay()) + parseFloat(val.AmountPaid()) == parseFloat(val.Amount())) {
                    val.PayStatus(1);
                }
                else {
                    val.PayStatus(3);
                }

                val.IsActive(true);
                val.AmountPaid(val.ToPay());
            });

            //self.PaymentMasterVM().BranchLedgerCode(self.BranchLedgerCode());
            //self.PaymentMasterVM().FinancialYearCode("2021-22");
            if (self.PaymentMasterVM().ModeOfPaymentCode() == "31") { self.PaymentMasterVM().UniqueTransactionNumber(''); self.PaymentMasterVM().ChequeNumber(''); }
            var dataToPost = ko.toJSON({
                PaymentVoucherVendorMasterVM: self.PaymentMasterVM,
                PaymentVoucherVendorDetailsVM: self.PaymentDetailsVM
            });
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.PaymentVoucherSuccessResponse);
        }
    }
    self.PaymentVoucherSuccessResponse = function (response) {
        var jvNumber = response.PaymentVoucherVendorMasterVM.VoucherNumber;
        var message = "Payment Voucher " + jvNumber + " generated Successfully."
        Common.DisplaySuccess(message);
        //alertify.alert("Payment Voucher", "Voucher saved successfully. Voucher No.[" + response.PaymentVoucherVendorMasterVM.VoucherNumber + "]", function () { window.location.reload(true); });

        $('#OpenPopUpModal').modal('hide');

        if (self.PaymentMasterVM().VendorCode != undefined && self.PaymentMasterVM().VendorCode != "") {
            //Common.Ajax('GET', '/Payment/GetPaymentDetail', { VendorCode: self.PaymentMasterVM().VendorCode }, 'json', self.GetPaymentDetailSuccessHandler);
            var partyId = self.PaymentMasterVM().VendorCode();
            var fycode = self.PaymentMasterVM().FinancialYearCode();
            self.ReadPaymentDetailsByParty(partyId, fycode);
        }
    }

    self.ValidatePaidAmount = function (Amount, AmountPaid) {
        if (isNaN(parseFloat(Amount)))
            Amount = 0;
        if (isNaN(parseFloat(AmountPaid)))
            AmountPaid = 0;

        var CalculatedAmount = parseFloat(Amount) - parseFloat(AmountPaid);
        if (isNaN(CalculatedAmount)) { CalculatedAmount = 0; }
        return CalculatedAmount.toFixed(2);
    }

}
