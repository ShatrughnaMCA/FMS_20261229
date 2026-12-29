var PaymentVoucherPrototype = function () {
    self = this;
    self.BankCode = ko.observable();
    self.BranchCode = ko.observable();
    self.ModeOfPaymentCode = ko.observable();
    self.VoucherDate = ko.observable();
    self.FromDate = ko.observable();
    self.ToDate = ko.observable();
    self.FinancialYearCode = ko.observable("2022-23");
}

var BankWiseRTGS = function () {
    var self = this;
    self.BankId = ko.observable();
    self.BranchId = ko.observable();
    self.FromDate = ko.observable();
    self.ToDate = ko.observable();
}

var BankWiseRTGSKOVM = function () {
    var self = this;
    self.PaymentMasterVM = ko.observable(new PaymentVoucherPrototype());
    //self.BankWiseRTGS = ko.observable(new BankWiseRTGS());
    self.BankDropdownList = ko.observableArray([]);
    self.BranchDropdownList = ko.observableArray([]);
    self.PaymentDetails = ko.observableArray([]);

    self.ChequeIssueRTGSDispatch = ko.observableArray([]); // For Manage Cheque Issue RTGS Dispatch Grid/View

    self.BindPaymentVouchers = function () {
        self.BindBankDropdownnList();
        self.SearchPaymentVouchers();
    }

    self.BindBankDropdownnList = function () {
        Common.Ajax('GET', '/Payment/GetBankListAsDataSource', { BankType: "Debit" }, 'json', self.BindBankDropdownnListResponse);
    }
    self.BindBankDropdownnListResponse = function (response) {
        ko.mapping.fromJS(response.Data, {}, self.BankDropdownList);
    }

    self.PaymentMasterVM().BankCode.subscribe(function(item){
        if (item != null && item != undefined) {
            Common.Ajax('GET', '/Payment/GetBanksBranchListAsDataSource', { bankId: item }, 'json', self.BindBankBranchDropDownListResponse);
        }
    })

    self.BindBankBranchDropDownListResponse = function (response) {
        ko.mapping.fromJS(response.Data, {}, self.BranchDropdownList);
    }

    //function GetBranchDetailsSuccessHandler(response) {
    //    ko.mapping.fromJS(response.Data, {}, self.BranchDropdownList);
    //}
    //self.PaymentMasterVM().FinancialYearCode.subscribe(function (item) {
    //    var dataTosend = {
    //        VoucherCode: 1,
    //        BankCode: self.PaymentMasterVM().BankCode(),
    //        BranchCode: self.PaymentMasterVM().BranchCode(),
    //        FromDate: self.PaymentMasterVM().FromDate(),
    //        ToDate: self.PaymentMasterVM().ToDate(),
    //        FinancialYearCode: self.PaymentMasterVM().FinancialYearCode()
    //    };
    //    Common.Ajax('GET', '/Payment/GetPaymentVouchersForDispatch', dataTosend, 'application/json; charset=utf-8', self.SearchPaymentVouchersResponse);
    //})

   

    self.SearchPaymentVouchers = function () {
        var paramData = ko.toJS(self.PaymentMasterVM());
        var dataTosend = {
            VoucherCode: 1,
            BankCode: self.PaymentMasterVM().BankCode(),
            BranchCode: self.PaymentMasterVM().BranchCode(),
            FromDate: self.PaymentMasterVM().FromDate(),
            ToDate: self.PaymentMasterVM().ToDate(),
            FinancialYearCode: self.PaymentMasterVM().FinancialYearCode()
        };
        Common.Ajax('GET', '/Payment/GetPaymentVouchersForDispatch', dataTosend, 'application/json; charset=utf-8', self.SearchPaymentVouchersResponse);
        //if ($("#VoucherRTGS").validationEngine('validate', { validateNonVisibleFields: true })) {
        //    Common.Ajax('GET', '/Payment/GetPaymentVouchersForDispatch', dataTosend, 'application/json; charset=utf-8', self.SearchPaymentVouchersResponse);
        //}
    }
    self.SearchPaymentVouchersResponse = function (response) {
        if (response != null && response != undefined) {
            ko.mapping.fromJS(response.PaymentVoucherVendorMasterList, {}, self.PaymentDetails);
        }   
    }

    //self.SearchPayments = function () {
    //    var _fromDate = CorrectDate(self.BankWiseRTGS().FromDate());
    //    var _toDate = CorrectDate(self.BankWiseRTGS().ToDate());
    //    var _bankId = self.BankWiseRTGS().BankId();
    //    var _branchId = self.BankWiseRTGS().BranchId();

    //    if ($("#VoucherRTGS").validationEngine('validate', { validateNonVisibleFields: true })) {
    //        Common.Ajax('GET', '/Payment/GetPaymentDetailsByBank', { bankId: _bankId, branchId: _branchId, fromDate: _fromDate, toDate: _toDate }, 'json', GetPaymentDetailsSuccessHandler);
    //    }
    //}

    //function GetPaymentDetailsSuccessHandler(response) {
    //    if (response != null && response != undefined)
    //        ko.mapping.fromJS(response, {}, self.PaymentDetails);
    //}

    self.Cancel = function () {
        window.location.href = "/Payment/ManageAuthorityChequeDispatch";
    }

    self.GenerateLock = function () {
        if (self.PaymentDetails() != null && self.PaymentDetails() != undefined && self.PaymentDetails().length > 0) {
            //var url = '/Payment/GenerateLockIdForVouchers';
            var url = '/Payment/SavePaymentDispatchVouchers';
            var dataToPost = ko.toJSON({ PaymentVoucherVendorMasterList: self.PaymentDetails() });
            //Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', successGenerateLockIdForVouchersHandler);
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SavePaymentDispatchVouchersResponse);
        } else {
            Common.DisplayError("no data found.");
        }
    }

    self.SavePaymentDispatchVouchersResponse = function (response) {
        if (response.ReturnType == "SUCCESS") {
            alertify.success("Lock Id generated successfully.");
            alertify.alert("RTGS PAYMENT", "Lock Id [" + response.LockId +"] generated successfully.", function () { window.location.href = "/Payment/ManageAuthorityChequeDispatch"; })
        }
    }

    //function successGenerateLockIdForVouchersHandler(response) {
    //    if (response != null && response != undefined) {
    //        if (response.Status == "5") {
    //            Common.DisplaySuccess(response.Message);
    //            window.location.href = "/Payment/ManageChequeIssueRTGSDispatch";
    //        }
    //        else { Common.DisplayError(response.Message); }
    //    }
    //}

    //self.GetChequeIssueRTGSDispatch = function () {
    //    Common.Ajax('GET', '/Payment/GetChequeIssueRTGSDispatch', null, 'json', GetChequeIssueRTGSDispatchSuccessHandler);
    //}

    //function GetChequeIssueRTGSDispatchSuccessHandler(response) {
    //    ko.mapping.fromJS(response, {}, self.ChequeIssueRTGSDispatch);
    //}

    self.CalculatePayableAmount = function (data) {
        let total = 0.00;
        if (data != undefined && data != null) {
            $.each(data, function (index, val) {
                total = total + val.AmountPaid();
            });
        }
        return total;
    }
}