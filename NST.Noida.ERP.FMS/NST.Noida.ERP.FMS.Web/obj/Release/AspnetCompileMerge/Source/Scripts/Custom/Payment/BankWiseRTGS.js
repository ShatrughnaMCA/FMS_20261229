var BankWiseRTGS = function () {
    var self = this;
    self.BankId = ko.observable();
    self.BranchId = ko.observable();
    self.FromDate = ko.observable();
    self.ToDate = ko.observable();
}

var BankWiseRTGSKOVM = function () {
    var self = this;
    self.BankWiseRTGS = ko.observable(new BankWiseRTGS());
    self.BankDropdownList = ko.observableArray([]);
    self.BranchDropdownList = ko.observableArray([]);
    self.PaymentDetails = ko.observableArray([]);

    self.ChequeIssueRTGSDispatch = ko.observableArray([]); // For Manage Cheque Issue RTGS Dispatch Grid/View

    self.GetBankDropdownnList = function () {
        Common.Ajax('GET', '/Setup/GetBankDetails', null, 'json', GetBankDetailsSuccessHandler);
    }

    self.BankWiseRTGS().BankId.subscribe(function (data) {
        if (data != null && data != undefined) {
            Common.Ajax('GET', '/Setup/GetBranchNameData', { BankId: data }, 'json', GetBranchDetailsSuccessHandler);
        }
    })

    function GetBankDetailsSuccessHandler(response) {
        ko.mapping.fromJS(response, {}, bankWiseRTGSKOVM.BankDropdownList);
    }

    function GetBranchDetailsSuccessHandler(response) {
        ko.mapping.fromJS(response, {}, bankWiseRTGSKOVM.BranchDropdownList);
    }

    self.GetBankDropdownnList();

    self.SearchPayments = function () {
        var _fromDate = CorrectDate(self.BankWiseRTGS().FromDate());
        var _toDate = CorrectDate(self.BankWiseRTGS().ToDate());
        var _bankId = self.BankWiseRTGS().BankId();
        var _branchId = self.BankWiseRTGS().BranchId();

        if ($("#VoucherRTGS").validationEngine('validate', { validateNonVisibleFields: true })) {
            Common.Ajax('GET', '/Payment/GetPaymentDetailsByBank', { bankId: _bankId, branchId: _branchId, fromDate: _fromDate, toDate: _toDate }, 'json', GetPaymentDetailsSuccessHandler);
        }
    }

    function GetPaymentDetailsSuccessHandler(response) {
        if (response != null && response != undefined)
            ko.mapping.fromJS(response, {}, bankWiseRTGSKOVM.PaymentDetails);
    }

    self.Cancel = function () {
        window.location.href = "/Payment/ManageChequeIssueRTGSDispatch";
    }

    self.GenerateLockII = function () {
        var request = $.ajax({
            url: '/Payment/GenerateLockIdForVouchers',
            data: ko.toJSON(self.PaymentDetails()),
            contentType: 'application/json; charset=utf-8',
            method: 'POST',
            type: 'POST',
            success: function (response) {
                if (response != null && response != undefined) {
                    if (response.Status == "5") {
                        Common.DisplaySuccess(response.Message);
                        window.location.href = "/Payment/ManageChequeIssueRTGSDispatch";
                    }
                    else { Common.DisplayError(response.Message); }
                }
            },
            error: function () {
                alertify.error("Network Error, try again");
            }
        });
    }

    self.GenerateLock = function () {
        if (self.PaymentDetails() != null && self.PaymentDetails() != undefined && self.PaymentDetails().length > 0) {
            var url = '/Payment/GenerateLockIdForVouchers';
            var dataToPost = ko.toJSON(self.PaymentDetails());
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', successGenerateLockIdForVouchersHandler);
        } else {
            Common.DisplayError("no data found.");
        }
    }

    function successGenerateLockIdForVouchersHandler(response) {
        if (response != null && response != undefined) {
            if (response.Status == "5") {
                Common.DisplaySuccess(response.Message);
                window.location.href = "/Payment/ManageChequeIssueRTGSDispatch";
            }
            else { Common.DisplayError(response.Message); }
        }
    }

    self.GetChequeIssueRTGSDispatch = function () {
        Common.Ajax('GET', '/Payment/GetChequeIssueRTGSDispatch', null, 'json', GetChequeIssueRTGSDispatchSuccessHandler);
    }

    function GetChequeIssueRTGSDispatchSuccessHandler(response) {
        ko.mapping.fromJS(response, {}, bankWiseRTGSKOVM.ChequeIssueRTGSDispatch);
    }

    self.calculateAmount = function (data) {
        let total = 0.00;
        if (data != undefined && data != null) {
            $.each(data, function (index, val) {
                total = total + val.AmountPaid();
            });
        }
        return total;
    }
}