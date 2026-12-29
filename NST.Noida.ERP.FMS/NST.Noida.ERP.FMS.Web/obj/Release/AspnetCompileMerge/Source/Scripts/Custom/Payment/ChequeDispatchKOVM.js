var ChequeIssueRTGSDispatchModel = function () {
    var self = this;
    self.ID = ko.observable();
    self.VoucherNumber = ko.observable();
    self.LockID = ko.observable();
    self.PayModeId = ko.observable();
    self.PayForTypeId = ko.observable();
    self.ChequeNumber = ko.observable();
    self.ChequeAmount = ko.observable();
    self.PayableAmount = ko.observable();
    self.ChequeDate = ko.observable();
    self.DispatchDate = ko.observable();
    self.IsDispatch = ko.observable();
    self.Description = ko.observable();
    self.BranchId = ko.observable();
    self.BankBranchCode = ko.observable();
    self.IsChequePrinted = ko.observable();
    self.ChequePrintDate = ko.observable();
    self.PayMode = ko.observable();
    self.PayForType = ko.observable();
    self.FinancialYearCode = ko.observable();

    //self.BankId = ko.observable();
    //self.PaymentId = ko.observable();

    //self.BranchMaster = ko.observable(new BranchModel());
    //self.PaymentVoucherVendorMasters = ko.observableArray([]);
}

var PyVoucherMasterPrototype = function () {
    var self = this;
    self.VoucherCode = ko.observable();
    self.VoucherNumber = ko.observable();
    self.VoucherDate = ko.observable();
    self.VendorCompanyCode = ko.observable();
    self.VendorCode = ko.observable();
    self.BankCode = ko.observable();
    self.ChequeNumber = ko.observable();
    self.ChequeDate = ko.observable();
    self.IsActive = ko.observable();
    self.CreatedBy = ko.observable();
    self.CreatedOn = ko.observable();
    self.ModifiedBy = ko.observable();
    self.ModifiedOn = ko.observable();
    self.PartyId = ko.observable();
    self.LedgerId = ko.observable();
    self.ModeOfPaymentCode = ko.observable();
    self.BranchLedgerCode = ko.observable();
    self.BranchCode = ko.observable();
    self.UniqueTransactionNumber = ko.observable();
    self.IsDispatch = ko.observable();
    self.LockID = ko.observable();

    self.BankMaster = ko.observable();
    self.BranchMaster = ko.observable();
    self.PartyMaster = ko.observable();
    self.PaymentVoucherVendorDetails = ko.observableArray([]);
}

var PaymentVoucherModel = function () {
    var self = this;
    self.VoucherNumber = ko.observable();
}

var BranchModel = function () {
    var self = this;
    self.BankId = ko.observable();
    self.Bank_BranchCode = ko.observable();
    self.BranchId = ko.observable();
    self.BranchName = ko.observable();
    self.IFSCcode = ko.observable();
}

var ChequeIssueRTGSDispatch = function () {
    var self = this;
    //self.ChequeIssueRTGSDispatchVM = ko.observable(new ChequeIssueRTGSDispatchModel());
    self.DispatchVM = ko.observable(new ChequeIssueRTGSDispatchModel());
    self.PyVoucherMasterVM = ko.observable(new PyVoucherMasterPrototype());
    self.PaymentVoucherVendorMasters = ko.observableArray([]);
    self.BranchMaster = ko.observable(new BranchModel());

    self.PartyVM = ko.observable();
    self.BankVM = ko.observable();
    self.BanksBranchVM = ko.observable();
   
    self.BankDropdownList = ko.observableArray([]);
    self.BranchDropdownList = ko.observableArray([]);

    //Added by Himanshu to find if IsDispatched true or not
    self.IsDispatchVal = ko.observable(false);

    self.GetChequeIssueRTGSDispatch = function (Id) {
        var lockId = Id;
        //Common.Ajax('GET', '/Payment/GetChequeIssueRTGSDispatchByID', { Id: lockId }, 'json', GetChequeIssueRTGSDispatchByIDSuccessHandler);
        Common.Ajax('GET', '/Payment/GetPaymentDispatchMasterDetail', { ID: lockId }, 'json', GetChequeIssueRTGSDispatchByIDSuccessHandler);
    }

    function GetChequeIssueRTGSDispatchByIDSuccessHandler(response) {
        ko.mapping.fromJS(response.ChequeDispatchViewModel, {}, self.DispatchVM);
        ko.mapping.fromJS(response.PaymentVoucherVendorMasterVM, {}, self.PyVoucherMasterVM);
        ko.mapping.fromJS(response.PaymentVoucherVendorMasterList, {}, self.PaymentVoucherVendorMasters);

        $('#spn-party-name').html(response.PaymentVoucherVendorMasterVM.PartyMaster.PartyName);
        $('#spn-party-address').html(response.PaymentVoucherVendorMasterVM.PartyMaster.PartyAddress);
        $('#spn-party-code').html(response.PaymentVoucherVendorMasterVM.PartyMaster.PartyCode);
        $('#spn-party-mobileno').html(response.PaymentVoucherVendorMasterVM.PartyMaster.MobileNo);
        $('#spn-bank-name').text(response.PaymentVoucherVendorMasterVM.BankMaster.bankName);
        $('#spn-branch-name').text(response.PaymentVoucherVendorMasterVM.BranchMaster.branchName);
        //ko.mapping.fromJS(response.PaymentVoucherVendorMasters, {}, self.DispatchVM().PaymentVoucherVendorMasters);
        //self.IsDispatchVal(self.DispatchVM().PaymentVoucherVendorMasters()[0].IsDispatch());
        //ko.mapping.fromJS(response.BranchMaster, {}, self.DispatchVM().BranchMaster);
    }

    //self.GetBankDropdownnList = function () {
    //    Common.Ajax('GET', '/Setup/GetBankDetails', null, 'json', GetBankDetailsSuccessHandler);
    //}

    //self.DispatchVM().BankId.subscribe(function (data) {
    //    if (data != null && data != undefined) {
    //        Common.Ajax('GET', '/Setup/GetBranchNameData', { BankId: data }, 'json', GetBranchDetailsSuccessHandler);
    //    }
    //})

    //function GetBankDetailsSuccessHandler(response) {
    //    ko.mapping.fromJS(response, {}, self.BankDropdownList);
    //    chequeIssueRTGSDispatchKOVM.DispatchVM().BankId(chequeIssueRTGSDispatchKOVM.DispatchVM().BranchMaster().BankId());
    //}

    //function GetBranchDetailsSuccessHandler(response) {
    //    ko.mapping.fromJS(response, {}, self.BranchDropdownList);
    //    chequeIssueRTGSDispatchKOVM.DispatchVM().BranchId(chequeIssueRTGSDispatchKOVM.DispatchVM().BranchId());
    //}

    //self.GetBankDropdownnList();

    //self.DispatchCheque = function () {
    //    if ($("#updateDispatchChequeIssuedForRTGS").validationEngine('validate', { validateNonVisibleFields: true })) {
    //        if (self.DispatchVM() != null && self.DispatchVM() != undefined) {
    //            if (self.DispatchVM().ChequeNumber() != undefined && self.DispatchVM().ChequeNumber() != '' && self.DispatchVM().ChequeDate() != undefined && self.DispatchVM().ChequeDate() != '') {
    //                var url = '/Payment/UpdateChequeIssueRTGSDispatch';
    //                var dataToPost = ko.toJSON(self.DispatchVM());
    //                Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', successUpdateChequeIssueRTGSDispatchHandler);
    //            } else {
    //                Common.DisplayError("no payment vouchers to dispatch.");
    //            }
    //        } else {
    //            Common.DisplayError("no data found.");
    //        }
    //    }
    //}
    self.DispatchCheque = function () {
        if ($("#updateDispatchChequeIssuedForRTGS").validationEngine('validate', { validateNonVisibleFields: true })) {
            if (self.DispatchVM() != null && self.DispatchVM() != undefined) {
                if (self.DispatchVM().ChequeNumber() != undefined && self.DispatchVM().ChequeNumber() != '' && self.DispatchVM().ChequeDate() != undefined && self.DispatchVM().ChequeDate() != '') {
                    var url = '/Payment/SavePaymentDispatchVouchers';
                    var voucherMaster = {
                        ReturnTypeId: 2,
                        Id: self.DispatchVM().ID(),
                        LockId: self.DispatchVM().LockID(),
                        VoucherNumber: self.DispatchVM().VoucherNumber(),
                        ChequeIssueRTGSDispatchVM: ko.toJS(self.DispatchVM),
                        ChequeDispatchViewModel: ko.toJS(self.DispatchVM)
                    }
                    var dataToPost = ko.toJSON(self.DispatchVM());
                    Common.Ajax('POST', url, ko.toJSON(voucherMaster), 'application/json; charset=utf-8', self.DispatchChequeDetailResponse);
                } else {
                    Common.DisplayError("no payment vouchers to dispatch.");
                }
            } else {
                Common.DisplayError("no data found.");
            }
        }
    }
    self.DispatchChequeDetailResponse = function (response) {
        if (response.ReturnType == "SUCCESS") {
            alertify.alert("Cheque Dispatch", "Cheque Detail updated successfully for RTGS", function () { window.location.href = "/Payment/ManageAuthorityChequeDispatch"; });
        }
    }

    function successUpdateChequeIssueRTGSDispatchHandler(response) {
        if (response != null && response != undefined) {
            if (response.Status == "5") {
                Common.DisplaySuccess(response.Message);
                window.location.href = "/Payment/ManageAuthorityChequeDispatch";
            }
            else { Common.DisplayError(response.Message); }
        }
    }

    self.CancelData = function () {
        window.location.href = "/Payment/ManageAuthorityChequeDispatch";
    }

    self.UpdateData = function () {
        Common.Ajax('POST', '/Payment/UpdateChequeRTGSDispatchData', ko.toJSON(self.DispatchVM().PaymentVoucherVendorMasters()), 'application/json', ChequeRTGSDispatchUpdateSuccessHandler);
    }

    function ChequeRTGSDispatchUpdateSuccessHandler(response) {
        if (response)
            Common.DisplaySuccess("UTR Nos. updated Successfully.");
        else
            Common.DisplayError("Error in Updating UTR Nos.");
    }

    //self.PrintCheque = function () {
    //    Common.Ajax('POST', '/Report/PrintPartyCheque', ko.toJSON(self.DispatchVM().ID()), 'application/json', PrintChequeSuccessHandler);
    //}

    //function PrintChequeSuccessHandler(response) {
    //    if (response)
    //        Common.DisplaySuccess("UTR Nos. updated Successfully.");
    //    else
    //        Common.DisplayError("Error in Updating UTR Nos.");
    //}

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
