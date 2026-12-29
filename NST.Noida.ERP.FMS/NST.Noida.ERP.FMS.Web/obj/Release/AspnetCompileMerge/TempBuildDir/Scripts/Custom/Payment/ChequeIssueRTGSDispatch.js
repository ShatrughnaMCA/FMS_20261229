var ChequeIssueRTGSDispatchModel = function () {
    var self = this;
    self.ID = ko.observable();
    self.VoucherNumber = ko.observable();
    self.LockID = ko.observable();
    self.ChequeNumber = ko.observable();
    self.ChequeAmount = ko.observable();
    self.ChequeDate = ko.observable();
    self.Description = ko.observable();
    self.BranchId = ko.observable();

    self.BankId = ko.observable();
    self.PaymentId = ko.observable();

    self.BranchMaster = ko.observable(new BranchModel());
    self.PaymentVoucherVendorMasters = ko.observableArray([]);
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
    self.ChequeIssueRTGSDispatchVM = ko.observable(new ChequeIssueRTGSDispatchModel());
    self.BankDropdownList = ko.observableArray([]);
    self.BranchDropdownList = ko.observableArray([]);

    //Added by Himanshu to find if IsDispatched true or not
    self.IsDispatchVal = ko.observable(false);

    self.GetChequeIssueRTGSDispatch = function (Id) {
        var lockId = Id;
        Common.Ajax('GET', '/Payment/GetChequeIssueRTGSDispatchByID', { Id: lockId }, 'json', GetChequeIssueRTGSDispatchByIDSuccessHandler);
    }

    function GetChequeIssueRTGSDispatchByIDSuccessHandler(response) {
        ko.mapping.fromJS(response, {}, self.ChequeIssueRTGSDispatchVM);
        ko.mapping.fromJS(response.PaymentVoucherVendorMasters, {}, self.ChequeIssueRTGSDispatchVM().PaymentVoucherVendorMasters);
        self.IsDispatchVal(self.ChequeIssueRTGSDispatchVM().PaymentVoucherVendorMasters()[0].IsDispatch());
        ko.mapping.fromJS(response.BranchMaster, {}, self.ChequeIssueRTGSDispatchVM().BranchMaster);
    }

    self.GetBankDropdownnList = function () {
        Common.Ajax('GET', '/Setup/GetBankDetails', null, 'json', GetBankDetailsSuccessHandler);
    }

    self.ChequeIssueRTGSDispatchVM().BankId.subscribe(function (data) {
        if (data != null && data != undefined) {
            Common.Ajax('GET', '/Setup/GetBranchNameData', { BankId: data }, 'json', GetBranchDetailsSuccessHandler);
        }
    })

    function GetBankDetailsSuccessHandler(response) {
        ko.mapping.fromJS(response, {}, self.BankDropdownList);
        chequeIssueRTGSDispatchKOVM.ChequeIssueRTGSDispatchVM().BankId(chequeIssueRTGSDispatchKOVM.ChequeIssueRTGSDispatchVM().BranchMaster().BankId());
    }

    function GetBranchDetailsSuccessHandler(response) {
        ko.mapping.fromJS(response, {}, self.BranchDropdownList);
        chequeIssueRTGSDispatchKOVM.ChequeIssueRTGSDispatchVM().BranchId(chequeIssueRTGSDispatchKOVM.ChequeIssueRTGSDispatchVM().BranchId());
    }

    self.GetBankDropdownnList();

    self.DispatchCheque = function () {
        if ($("#updateDispatchChequeIssuedForRTGS").validationEngine('validate', { validateNonVisibleFields: true })) {
            if (self.ChequeIssueRTGSDispatchVM() != null && self.ChequeIssueRTGSDispatchVM() != undefined) {

                if (self.ChequeIssueRTGSDispatchVM().PaymentVoucherVendorMasters().length > 0) {
                    var url = '/Payment/UpdateChequeIssueRTGSDispatch';
                    var dataToPost = ko.toJSON(self.ChequeIssueRTGSDispatchVM());
                    Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', successUpdateChequeIssueRTGSDispatchHandler);
                } else {
                    Common.DisplayError("no payment vouchers to dispatch.");
                }
            } else {
                Common.DisplayError("no data found.");
            }
        }
    }

    function successUpdateChequeIssueRTGSDispatchHandler(response) {
        if (response != null && response != undefined) {
            if (response.Status == "5") {
                Common.DisplaySuccess(response.Message);
                window.location.href = "/Payment/ManageChequeIssueRTGSDispatch";
            }
            else { Common.DisplayError(response.Message); }
        }
    }

    self.CancelData = function () {
        window.location.href = "/Payment/ManageChequeIssueRTGSDispatch";
    }

    self.UpdateData = function () {
        Common.Ajax('POST', '/Payment/UpdateChequeRTGSDispatchData', ko.toJSON(self.ChequeIssueRTGSDispatchVM().PaymentVoucherVendorMasters()), 'application/json', ChequeRTGSDispatchUpdateSuccessHandler);
    }

    function ChequeRTGSDispatchUpdateSuccessHandler(response) {
        if (response)
            Common.DisplaySuccess("UTR Nos. updated Successfully.");
        else
            Common.DisplayError("Error in Updating UTR Nos.");
    }


    self.CancelData = function () {
        window.location.href = "/Payment/ManageChequeIssueRTGSDispatch";
    }

    self.PrintCheque = function () {
        Common.Ajax('POST', '/Report/PrintPartyCheque', ko.toJSON(self.ChequeIssueRTGSDispatchVM().ID()), 'application/json', PrintChequeSuccessHandler);
    }

    function PrintChequeSuccessHandler(response) {
        if (response)
            Common.DisplaySuccess("UTR Nos. updated Successfully.");
        else
            Common.DisplayError("Error in Updating UTR Nos.");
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

//Add/Remove Voucher
var AddRemovePaymentVouchers = function () {
    var self = this;

    self.LockIDDropdownList = ko.observableArray([]);
    self.PaymentVoucherDropdownList = ko.observableArray([]);

    self.PaymentVoucherLst = ko.observableArray([]);
    self.ChequeIssueRTGSDispatchVM = ko.observable(new ChequeIssueRTGSDispatchModel());

    self.GetAllLockRTGS = function () {
        Common.Ajax('GET', '/Payment/GetAllLockIds', null, 'json', GetAllLockRTGSSuccessHandler);
    }

    function GetAllLockRTGSSuccessHandler(response) {
        ko.mapping.fromJS(response, {}, self.LockIDDropdownList);
    }

    self.GetAllPaymentVoucherVendorMasters = function () {
        Common.Ajax('GET', '/Payment/GetAllPaymentVoucherVendorMasters', { bankId: self.ChequeIssueRTGSDispatchVM().BranchMaster().BankId(), branchId: self.ChequeIssueRTGSDispatchVM().BranchId() }, 'json', GetAllPaymentVoucherVendorMastersSuccessHandler);
    }

    function GetAllPaymentVoucherVendorMastersSuccessHandler(response) {
        ko.mapping.fromJS(response, {}, self.PaymentVoucherDropdownList);
    }

    self.GetAllLockRTGS();

    //subscribe event of LockID/ID
    self.ChequeIssueRTGSDispatchVM().ID.subscribe(function (data) {
        if (data != null && data != undefined) {
            Common.Ajax('GET', '/Payment/GetChequeIssueRTGSDispatchByID', { Id: data }, 'json', GetChequeIssueRTGSDispatchByLockIdSuccessHandler);
            function GetChequeIssueRTGSDispatchByLockIdSuccessHandler(response) {
                ko.mapping.fromJS(response, {}, self.ChequeIssueRTGSDispatchVM);
                self.GetAllPaymentVoucherVendorMasters();
            }

            //if (self.LockIDDropdownList != null && self.LockIDDropdownList != undefined) {
            //    let lockIdData = ko.mapping.toJS(self.LockIDDropdownList);
            //    let locklst = lockIdData.filter(item => item.ID == parseInt(data));
            //    if (locklst[0] != null && locklst[0] != undefined) {
            //        ko.mapping.fromJS(locklst[0], {}, self.ChequeIssueRTGSDispatchVM);
            //        self.GetAllPaymentVoucherVendorMasters();
            //    }
            //}
        }
    })

    self.ChequeIssueRTGSDispatchVM().PaymentId.subscribe(function (data) {
        if (data != null && data != undefined) {
            if (self.PaymentVoucherDropdownList != null && self.PaymentVoucherDropdownList != undefined) {
                let paymentData = ko.mapping.toJS(self.PaymentVoucherDropdownList);
                let paymentlst = paymentData.filter(item => item.VoucherCode == parseInt(data));
                if (paymentlst[0] != null && paymentlst[0] != undefined) {
                    ko.mapping.fromJS(paymentlst, {}, self.PaymentVoucherLst);
                }
            }
        }
    })

    self.addVoucher = function (data) {
        if (data != null && data != undefined) {
            if (self.ChequeIssueRTGSDispatchVM != null && self.ChequeIssueRTGSDispatchVM != undefined) {

                let paymentData = ko.mapping.toJS(self.ChequeIssueRTGSDispatchVM().PaymentVoucherVendorMasters);
                let paymentlst = paymentData.filter(item => item.VoucherCode == parseInt(data.VoucherCode()));

                if (paymentlst == null || paymentlst == undefined || paymentlst.length == 0) {

                    self.PaymentVoucherLst.remove(data);// removes from grid
                    addRemovePaymentVouchersKOVM.PaymentVoucherDropdownList.remove(function (item) { return item.VoucherCode == parseInt(data.VoucherCode()); });// remove from drop down
                    self.ChequeIssueRTGSDispatchVM().PaymentVoucherVendorMasters.push(data);// added to grid
                } else { Common.DisplayError("voucher already added."); }
            }
        }
    }

    self.removeVoucher = function (data) {
        if (data != null && data != undefined) {
            if (self.ChequeIssueRTGSDispatchVM != null && self.ChequeIssueRTGSDispatchVM != undefined) {
                if (data.IsDispatch() == null && (data.LockID() == null || data.LockID == 0)) {
                    self.ChequeIssueRTGSDispatchVM().PaymentVoucherVendorMasters.remove(data);
                } else {
                    data.IsDispatch(null);
                }
            }
        }
    }

    self.undoVoucher = function (data) {
        if (data != null && data != undefined) {
            if (data.LockID() != null) {
                data.IsDispatch(false);
            }
        }
    }

    self.CancelData = function () {
        window.location.href = "/Payment/ManageChequeIssueRTGSDispatch";
    }

    self.SaveData = function () {
        if (self.ChequeIssueRTGSDispatchVM != null && self.ChequeIssueRTGSDispatchVM != undefined && self.ChequeIssueRTGSDispatchVM().ID() != undefined) {
            if (self.ChequeIssueRTGSDispatchVM().PaymentVoucherVendorMasters != null) {

                let chequePaymentData = ko.mapping.toJS(addRemovePaymentVouchersKOVM.ChequeIssueRTGSDispatchVM().PaymentVoucherVendorMasters);
                let paymentlst = chequePaymentData.filter(item => item.IsDispatch == null);
                if (paymentlst.length > 0) {
                    Common.Ajax('POST', '/Payment/UpdateChequePaymentVouchers', ko.toJSON(addRemovePaymentVouchersKOVM.ChequeIssueRTGSDispatchVM), 'application/json', UpdateChequePaymentVouchersSuccessHandler);
                } else { Common.DisplayError("no changes."); }
            }
        } else {
            Common.DisplayError("select lock Id to update.");
        }
    }

    function UpdateChequePaymentVouchersSuccessHandler(response) {
        if (response != null && response != undefined) {
            if (response.Status == "5") {
                Common.DisplaySuccess(response.Message);
                window.location.href = "/Payment/ManageChequeIssueRTGSDispatch";
            }
            else { Common.DisplayError(response.Message); }
        }
    }
}