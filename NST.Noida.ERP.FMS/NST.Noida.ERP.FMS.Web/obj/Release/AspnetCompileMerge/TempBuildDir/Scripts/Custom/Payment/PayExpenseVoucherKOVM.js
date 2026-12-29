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
    self.ModeOfPaymentCode = ko.observable();
    self.BranchLedgerCode = ko.observable();
    self.BranchCode = ko.observable();
    self.UniqueTransactionNumber = ko.observable();
    self.IsDispatch = ko.observable();
    self.LockID = ko.observable();
    self.FinancialYearCode = ko.observable("2023-24");

    self.PartyTypeId = ko.observable();
    self.VendorName = ko.observable();
    self.PartyCode = ko.observable();
    self.BankName = ko.observable();
    self.BranchName = ko.observable();
    self.Address = ko.observable();
    self.AccountNo = ko.observable();
    self.PanNo = ko.observable();
    self.VoucherTypeId = ko.observable();
    self.PaymentBankName = ko.observable();
    self.PaymentBranchName = ko.observable();
    self.ModeOfPaymentName = ko.observable();
}

var PaymentVoucherVendorDetail = function () {
    var self = this;
    self.ID = ko.observable();
    self.VoucherCode = ko.observable();
    self.InvoiceDate = ko.observable();
    self.InvoiceNumber = ko.observable();
    self.Amount = ko.observable();
    self.AmountPaid = ko.observable();
    self.DueDate = ko.observable();
    self.DueAmount = ko.observable();
    self.Desciprtion = ko.observable();
    self.PayStatus = ko.observable();
    self.ExpenseVoucherCode = ko.observable();
    self.IsActive = ko.observable(true);
    self.CreatedBy = ko.observable();
    self.CreatedOn = ko.observable();
    self.ModifiedBy = ko.observable();
    self.ModifiedOn = ko.observable();
    self.PartyId = ko.observable();

    self.ToPay = ko.observable();
    self.PayStatusView = ko.observable();
    self.IsPay = ko.observable(false);// checked /uncheked
    self.VoucherNumber = ko.observable();
    self.VoucherDate = ko.observable();
    self.PaymentVoucherNumber = ko.observable();
}

var VendorPaymentVoucher = function (data) {
    var self = this;
    self.PaymentMasterVM = ko.observable(new PaymentVoucherVendorMaster());
    self.PaymentDetailVM = ko.observableArray([new PaymentVoucherVendorDetail()]);

    self.FinancialYearList = ko.observableArray([]);
   
    self.ModeOfPaymentName = ko.observable('');

    self.PaidExpenseVoucherList = ko.observableArray([]); // for popup window show

    self.IsPayByCheque = ko.observable(false);
    self.IsPayByCash = ko.observable(false);

    //self.BranchLedgerCode = ko.observable();

    self.VoucherTypeDropDownList = ko.observableArray(
        [
            { VoucherType: "GENERAL", VoucherTypeId: 1 },
            { VoucherType: "SALARY", VoucherTypeId: 2 },
            { VoucherType: "LAND", VoucherTypeId: 3 },
            { VoucherType: "LABOUR", VoucherTypeId: 4 },
            { VoucherType: "CASH", VoucherTypeId: 5 }
        ]
    );

    self.PartyTypeDropDownList = ko.observableArray(
        [
            { PartyType: "CONTRACTOR", PartyTypeId: 27 },
            { PartyType: "VENDOR/SUPPLIER", PartyTypeId: 71 },
            { PartyType: "ALLOTTEE/CUSTOMER/DEPOSITOR", PartyTypeId: 32 },
            { PartyType: "EMPLOYEE", PartyTypeId: 28 }
        ]
    );

    self.PaymentModeDropDownList = ko.observableArray(
        [
            { PaymentMode: "RTGS", PaymentModeId: 31 },
            { PaymentMode: "CHEQUE", PaymentModeId: 29 },
            { PaymentMode: "CASH", PaymentModeId: 68 }
        ]
    );

    self.InitializeBasicData = function () {
        self.BindFinancialYearDropDownList();
        self.BindPartyDropDownList();
        self.BindBankDropDownList();
        self.BindBanksBranchDropDownList();
        //self.FinancialYearCode("2022-23");
    }

    self.BindFinancialYearDropDownList = function () {
        Common.Ajax('GET', '/Payment/GetFinancialYearList', {}, 'json', self.BindingFinancialYearDropDownListResponse);
    }
    self.BindingFinancialYearDropDownListResponse = function (response) {
        ko.mapping.fromJS(response, {}, self.FinancialYearList);
    }

    self.FinancialYearDataBoundEvent = function (e) {
        if (e.sender.dataSource.data().length > 0) {
            //alert("FinancialYearDataBoundEvent");
            var FY = e.sender.dataSource.data().find(x => x.IsCurrentFinancialYear == true);
            $("#FinancialYearDropDownList").data("kendoDropDownList").value(FY.FYYearCode);
            self.PaymentMasterVM().FinancialYearCode(FY.FYYearCode);
        }
    }

    self.PaymentMasterVM().FinancialYearCode.subscribe(function (fycode) {
        var partyId = self.PaymentMasterVM().VendorCode();
        var vtypeId = self.PaymentMasterVM().VoucherTypeId();
        self.GetExpenseVoucherListForPayment(partyId, vtypeId, fycode);
    });

    self.BindPartyDropDownList = function () {
        jQuery("#PartyDropDownList").kendoDropDownList({
            "change": self.PartyNameChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetPartyDetailForPaymentAsDataSource", "data": self.FilterPartyTypeId } },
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
            "optionLabel": "--select--"//,
            //"cascadeFrom": "PartyTypeId",
            //"cascadeFromField": "PartyTypeId"
        });
    };

    self.FilterPartyTypeId = function () {
        return {
            PartyTypeId: self.PaymentMasterVM().PartyTypeId()
        }
    }

    self.PartyNameChangeEvent = function (e) {
        if (e.sender._cascadedValue != undefined && e.sender._cascadedValue != "") {
            var partylist = jQuery("#PartyDropDownList").data("kendoDropDownList").dataSource._data;
            var party = partylist.find(x => x.PartyId == e.sender._cascadedValue);
            self.PaymentMasterVM().VendorName(party.PartyName);
            self.PaymentMasterVM().PartyCode(party.PartyCode);
            self.PaymentMasterVM().BankName(party.BankName);
            self.PaymentMasterVM().BranchName(party.BranchName);
            self.PaymentMasterVM().Address(party.PartyAddress);
            self.PaymentMasterVM().AccountNo(party.PartyAcno);
            self.PaymentMasterVM().PanNo(party.PanNo);
            self.PaymentMasterVM().PartyId(party.PartyId);
            self.PaymentMasterVM().LedgerId(party.LedgerId);
        }
        else {
            self.PaymentMasterVM().VendorName('');
            self.PaymentMasterVM().PartyCode('');
            self.PaymentMasterVM().BankName('');
            self.PaymentMasterVM().BranchName('');
            self.PaymentMasterVM().Address('');
            self.PaymentMasterVM().AccountNo('');
            self.PaymentMasterVM().PanNo('');
            self.PaymentMasterVM().PartyId('');
            self.PaymentMasterVM().LedgerId('');
        }
    }

    //get voucher detail
    self.PaymentMasterVM().VendorCode.subscribe(function (item) {
        if (item != undefined && item != "") {
            //Common.Ajax('GET', '/Payment/GetExpVoucherListForPaymentByType', { PartyId: item, VoucherTypeId: self.PaymentMasterVM().VoucherTypeId(), FinancialYearCode: self.FinancialYearCode() }, 'json', self.GetExpenseVoucherResponse);
            var partyId = item;
            var vtypeId = self.PaymentMasterVM().VoucherTypeId();
            var fycode = self.PaymentMasterVM().FinancialYearCode()
            self.GetExpenseVoucherListForPayment(partyId, vtypeId, fycode);
        }
        else {
            self.PaymentDetailVM.removeAll();
        }
    });

    self.GetExpenseVoucherListForPayment = function (partyId, vtypeId, fycode) {
        Common.Ajax('GET', '/Payment/GetExpVoucherListForPaymentByType', { PartyId: partyId, VoucherTypeId: vtypeId, FinancialYearCode: fycode }, 'json', self.GetExpenseVoucherResponse);
    }

    self.GetExpenseVoucherResponse = function (response) {
        if (response != null) {
            ko.mapping.fromJS(response.PaymentVoucherVendorDetailsVM, {}, self.PaymentDetailVM);
        }
    }

    self.PaymentMasterVM().ModeOfPaymentCode.subscribe(function (item) {
        if (item != undefined && item != "") {
            if (item == 31) {
                self.ModeOfPaymentName('RTGS');
                self.IsPayByCheque = ko.observable(true);
                self.IsPayByCash = ko.observable(false);
            }
            else if (item == 29) {
                self.ModeOfPaymentName('Cheque');
                self.IsPayByCheque = ko.observable(true);
                self.IsPayByCash = ko.observable(false);
            }
            else if (item == 68) {
                self.ModeOfPaymentName('Cash');
                self.IsPayByCheque = ko.observable(false);
                self.IsPayByCash = ko.observable(true);
            }
        }
        else {
            self.ModeOfPaymentName('Cheque');
            self.IsPayByCheque = ko.observable(true);
            self.IsPayByCash = ko.observable(false);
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

    self.OpenPayPopupWindow = function () {
        var Count = 0;
        $.each(self.PaymentDetailVM(), function (index, val) {
            var amt = self.ValidatePayAmount(val.Amount(), val.AmountPaid());
            if (val.IsPay() !== null && val.IsPay() != false) //&& parseFloat(val.ToPay()) > 0
            {
                if (parseFloat(amt) < parseFloat(val.ToPay())) {
                    Count = 2;
                    return;
                }
                else if (parseFloat(val.ToPay()) <= 0) {
                    Count = 3;
                    return;
                }
                else {
                    if (Count == 0) {
                        Count = 1;
                    }
                }
            }
        });

        if (Count == 1) {
            $('#PayPopupWindowModal').modal('show');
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
   
    self.OpenPaidDetailPopupWindow = function (data) {
        var voucherCode = data.VoucherCode();
        if (voucherCode != undefined && voucherCode != "") {
            Common.Ajax('GET', '/Payment/GetPaidPaymentVoucherDetails', { VoucherCode: voucherCode }, 'json', GetPaidVoucherDetailResponse);
            function GetPaidVoucherDetailResponse(response) {
                if (response != null) {
                    ko.mapping.fromJS(response.PaymentVoucherVendorMasterList, {}, self.PaidExpenseVoucherList);
                    if (response.PaymentVoucherVendorMasterList.length > 0) {
                        if (response.PaymentVoucherVendorMasterList[0].ModeOfPaymentCode != undefined && response.PaymentVoucherVendorMasterList[0].ModeOfPaymentCode == 3) {
                            $('#PaymentDetails').data("kendoGrid").hideColumn(4);
                            $('#PaymentDetails').data("kendoGrid").hideColumn(5);
                            $('#PaymentDetails').data("kendoGrid").hideColumn(7);
                           
                            self.ModeOfPaymentName(response.PaymentVoucherVendorMasterList[0].ModeOfPaymentName);
                        }
                        else {
                            $('#PaymentDetails').data("kendoGrid").showColumn(4);
                            $('#PaymentDetails').data("kendoGrid").showColumn(5);
                            $('#PaymentDetails').data("kendoGrid").showColumn(7);
                            self.ModeOfPaymentName(response.PaymentVoucherVendorMasterList[0].ModeOfPaymentName);
                        }
                    }
                    else {
                        self.ModeOfPaymentName("Cheque");
                    }
                    $('#PaidDetailPopupWindowModal').modal('show');
                }
                else {
                    alertify.error("Provider failed to access data, try agian.");
                }
            }
        }
    }

    self.Back = function () {
        window.location.href = "/Payment/ManagePaymentVoucher";
    }

    self.ClosePayPopupWindow = function () {
        $('#PayPopupWindowModal').modal('hide');
    }
    self.ClosePaidDetailWindow = function () {
        $('#PaidDetailPopupWindowModal').modal('hide');
    }
    self.SavePaymentVoucher = function () {
        if ($("#PaymentVoucher").validationEngine('validate', { validateNonVisibleFields: false })) {
            //var url = '/Payment/CreatePaymentVoucherVendor';
            var url = '/Payment/SavePaymentVoucherData';
            self.PaymentDetailVM.remove(function (val) { return val.IsPay() === null || val.IsPay() === false });
            $.each(self.PaymentDetailVM(), function (index, val) {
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

            if (self.PaymentMasterVM().ModeOfPaymentCode() == "31") { self.PaymentMasterVM().UniqueTransactionNumber(''); self.PaymentMasterVM().ChequeNumber('');}
            var dataToPost = ko.toJSON({
                PaymentVoucherVendorMasterVM: self.PaymentMasterVM,
                PaymentVoucherVendorDetailsVM: self.PaymentDetailVM
            });
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SavePaymentVoucherResponse);
        }
    }
    self.SavePaymentVoucherResponse = function (response) {
        $('#PayPopupWindowModal').modal('hide');
        if (response.ReturnType == "SUCCESS") {
            $('#PayPopupWindowModal').modal('hide');
            alertify.alert("Payment Voucher", "Payment Voucher [" + response.PaymentVoucherVendorMasterVM.VoucherNumber + " ] saved and processed for payment successfully.", function () { window.location.reload(true); });
        }
        else {
            alertify.error("Provider failed to save data, try again.");
        }

        //if (self.PaymentMasterVM().VendorCode != undefined && self.PaymentMasterVM().VendorCode != "") {
        //    Common.Ajax('GET', '/Payment/GetPaymentDetail', { VendorCode: self.PaymentMasterVM().VendorCode }, 'json', self.GetPaymentDetailSuccessHandler);
        //}

        var partyId = self.PaymentMasterVM().VendorCode();
        var vtypeId = self.PaymentMasterVM().VoucherTypeId();
        var fycode = self.PaymentMasterVM().FinancialYearCode()
        self.GetExpenseVoucherListForPayment(partyId, vtypeId, fycode);
    }

    self.CalculatePayAmount = function (Amount, AmountPaid) {
        if (isNaN(parseFloat(Amount)))
            Amount = 0;
        if (isNaN(parseFloat(AmountPaid)))
            AmountPaid = 0;

        var AmountNotPaid = parseFloat(Amount) - parseFloat(AmountPaid);
        if (isNaN(AmountNotPaid)) { AmountNotPaid = 0; }
        return AmountNotPaid.toFixed(2);
    }

    self.ValidatePayAmount = function (Amount, AmountPaid) {
        if (isNaN(parseFloat(Amount)))
            Amount = 0;
        if (isNaN(parseFloat(AmountPaid)))
            AmountPaid = 0;

        var CalculatedAmount = parseFloat(Amount) - parseFloat(AmountPaid);
        if (isNaN(CalculatedAmount)) { CalculatedAmount = 0; }
        return CalculatedAmount.toFixed(2);
    }   
}


