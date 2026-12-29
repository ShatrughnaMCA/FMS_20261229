
var RTGSPrototype = function () {
    var self = this;
    self.ID = ko.observable();
    self.VoucherNumber = ko.observable();
    self.LockID = ko.observable();
    self.ChequeNumber = ko.observable();
    self.ChequeAmount = ko.observable();
    self.ChequeDate = ko.observable();
    self.Description = ko.observable();
    self.BankId = ko.observable();
    self.BranchId = ko.observable();
    self.BranchName = ko.observable();   
    self.PaymentId = ko.observable();
    self.FinancialYearCode = ko.observable();

    //self.BranchMaster = ko.observable(new BranchModel());
    self.PaymentVoucherVendorMasters = ko.observableArray([]);
}

//Add/Remove Voucher
var AddRemovePaymentVouchers = function () {
    var self = this;
    self.RTGSVM = ko.observable(new RTGSPrototype());

    self.LockedPyVoucherList = ko.observableArray([]);
    self.PaymentVoucherList = ko.observableArray([]);

    self.InitializeBasicData = function () {
        self.BindLockIdDropDown();
        self.BindPaymentVoucherDropDown();
    }

    self.BindLockIdDropDown = function () {
        var FilterRTGS = { FinancialYearCode : "2022-23"};
        jQuery("#LockIdDropDown").kendoDropDownList({
            "select": self.LockIdDropDownSelectEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetLockedVoucherListAsDataSource",data: FilterRTGS } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "RTGSLockId",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            //"template": "\u003clabel\u003e#: data.PartyName #   \u003c/br\u003e\u003cb\u003e[Party Code - #: data.PartyCode #]\u003c/b\u003e\u003c/label\u003e",
            "dataValueField": "LockId",
            "optionLabel": "--select--"
        });
    };

    self.LockIdDropDownSelectEvent = function (e) {
        if (e.dataItem.LockId != "") {
            self.RTGSVM().VoucherNumber(e.dataItem.VoucherNumber)
            self.RTGSVM().BranchName(e.dataItem.BankName + ", " + e.dataItem.BranchName)
            self.RTGSVM().ChequeAmount(e.dataItem.ChequeAmount)

            self.RTGSVM().FinancialYearCode(e.dataItem.FinancialYearCode)
            self.RTGSVM().BankId(e.dataItem.BankId)
            self.RTGSVM().BranchId(e.dataItem.BranchId)
        }
        else {
            self.RTGSVM().VoucherNumber('')
            self.RTGSVM().BranchName('')
            self.RTGSVM().ChequeAmount('')

            self.RTGSVM().FinancialYearCode('')
            self.RTGSVM().BankId('')
            self.RTGSVM().BranchId('')
        }

        //self.GetLockedPaymentVoucherList();
    }

    self.FilterBankCode = function () {
        return {
            BankCode: self.RTGSVM().BankId(),
            BankId: self.RTGSVM().BankId(),
            BranchCode: self.RTGSVM().BranchId(),
            BranchId: self.RTGSVM().BranchId(),
            FinancialYearCode: self.RTGSVM().FinancialYearCode(),
            LockId: self.RTGSVM().ID()
        }
    }

    self.BindPaymentVoucherDropDown = function () {
        jQuery("#PaymentVoucherDropDown").kendoDropDownList({
            //"change": self.DeductedTaxTypeChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetPaymentVoucherListForRTGSLockAsDataSource", data: self.FilterBankCode} },
                "pageSize": 100, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "PyVoucherNumber",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            //"template": "\u003clabel\u003e#: data.PartyName #   \u003c/br\u003e\u003cb\u003e[Party Code - #: data.PartyCode #]\u003c/b\u003e\u003c/label\u003e",
            "dataValueField": "PyVoucherCode",
            "optionLabel": "--select--"//,
            //"cascadeFrom": "LockIdDropDown",
            //"cascadeFromField": "BankCode"
        });
    };

    self.GetLockedPaymentVoucherList = function () {
        Common.Ajax('GET', '/Payment/GetPaymentVoucherListByLockIdAsDataSource', { LockId: self.RTGSVM().ID() }, 'json', GetVoucherListSuccessHandler);
        function GetVoucherListSuccessHandler(response) {
            ko.mapping.fromJS(response.Data, {}, self.LockedPyVoucherList);
        }
    }

    

    //self.GetAllLockRTGS();

    //subscribe event of LockID/ID
    self.RTGSVM().ID.subscribe(function (data) {
        if (data != null && data != undefined && data != "") {
            //if (self.LockIDDropdownList != null && self.LockIDDropdownList != undefined) {
            //    let lockIdData = ko.mapping.toJS(self.LockIDDropdownList);
            //    let locklst = lockIdData.filter(item => item.ID == parseInt(data));
            //    if (locklst[0] != null && locklst[0] != undefined) {
            //        ko.mapping.fromJS(locklst[0], {}, self.ChequeIssueRTGSDispatchVM);
            //        self.GetAllPaymentVoucherVendorMasters();
            //    }
            //}
            self.GetLockedPaymentVoucherList();
            jQuery("#PaymentVoucherDropDown").data("kendoDropDownList").dataSource.read();
        }
        else {
            self.LockedPyVoucherList([]);
            self.PaymentVoucherList([]);
        }
        
    })

    self.RTGSVM().PaymentId.subscribe(function (data) {
        if (data != null && data != undefined && data != "") {
            //if (self.PaymentVoucherDropdownList != null && self.PaymentVoucherDropdownList != undefined) {
            //    let paymentData = ko.mapping.toJS(self.PaymentVoucherDropdownList);
            //    let paymentlst = paymentData.filter(item => item.VoucherCode == parseInt(data));
            //    if (paymentlst[0] != null && paymentlst[0] != undefined) {
            //        ko.mapping.fromJS(paymentlst, {}, self.PaymentVoucherLst);
            //    }
            //}
            var pydata = jQuery("#PaymentVoucherDropDown").data("kendoDropDownList").dataSource._data;
            var dt = pydata.filter(i => i.PyVoucherCode == data);
            ko.mapping.fromJS(dt, {}, self.PaymentVoucherList);
        }
        else {
            self.PaymentVoucherList([]);
        }
    })

    self.AddPyVoucher = function (data) {
        if (data != null && data != undefined) {
            //if (self.ChequeIssueRTGSDispatchVM != null && self.ChequeIssueRTGSDispatchVM != undefined) {

            //    let paymentData = ko.mapping.toJS(self.ChequeIssueRTGSDispatchVM().PaymentVoucherVendorMasters);
            //    let paymentlst = paymentData.filter(item => item.VoucherCode == parseInt(data.VoucherCode()));

            //    if (paymentlst == null || paymentlst == undefined || paymentlst.length == 0) {

            //        self.PaymentVoucherLst.remove(data);// removes from grid
            //        addRemovePaymentVouchersKOVM.PaymentVoucherDropdownList.remove(function (item) { return item.VoucherCode == parseInt(data.VoucherCode()); });// remove from drop down
            //        self.ChequeIssueRTGSDispatchVM().PaymentVoucherVendorMasters.push(data);// added to grid
            //    } else { Common.DisplayError("voucher already added."); }
            //}
            data.IsPayment(true);
            data.IsDispatched(null);
            self.LockedPyVoucherList.push(data);
            self.PaymentVoucherList.remove(data);
        }
    }

    self.RemovePyVoucher = function (data) {
        if (data != null && data != undefined) {
            if (self.LockedPyVoucherList != null && self.LockedPyVoucherList != undefined) {
                if (data.IsDispatched() == null) {
                    self.LockedPyVoucherList.remove(data);
                } else {
                    data.IsDispatched(false);
                    //data.IsChequePrinted(false);
                    data.IsPayment(false);
                }
            }
        }
    }

    self.UndoPyVoucher = function (data) {
        if (data != null && data != undefined) {
            if (data.IsDispatched() != null) {
                if (data.IsChequePrinted() == true) {
                    data.IsDispatched(true);
                }
                else if (data.IsChequePrinted() == false) {
                    data.IsDispatched(false);
                }
                data.IsPayment(true);
            }
        }
    }

    self.CancelData = function () {
        window.location.href = "/Payment/ManageAuthorityChequeDispatch";
    }

    self.SaveLockedVouchers = function () {
        if (self.RTGSVM != null && self.RTGSVM != undefined && self.RTGSVM().ID() != undefined) {
            //if (self.ChequeIssueRTGSDispatchVM().PaymentVoucherVendorMasters != null) {

            //    let chequePaymentData = ko.mapping.toJS(addRemovePaymentVouchersKOVM.ChequeIssueRTGSDispatchVM().PaymentVoucherVendorMasters);
            //    let paymentlst = chequePaymentData.filter(item => item.IsDispatch == null);
            //    if (paymentlst.length > 0) {
            //        Common.Ajax('POST', '/Payment/UpdateChequePaymentVouchers', ko.toJSON(addRemovePaymentVouchersKOVM.ChequeIssueRTGSDispatchVM), 'application/json', UpdateChequePaymentVouchersSuccessHandler);
            //    } else { Common.DisplayError("no changes."); }
            //}
            if (self.LockedPyVoucherList != null) {
                let chequePaymentData = ko.mapping.toJS(self.LockedPyVoucherList);
                let paymentlst = chequePaymentData.filter(item => item.IsDispatch == null);
                if (paymentlst.length > 0) {
                    //Common.Ajax('POST', '/Payment/UpdateChequePaymentVouchers', ko.toJSON(self.LockedPyVoucherList), 'application/json', UpdateChequePaymentVouchersSuccessHandler);
                    Common.Ajax('POST', '/Payment/UpdateLockedPaymentVouchers', ko.toJSON(self.LockedPyVoucherList), 'application/json', self.SaveLockedVoucherSuccessHandler);
                } else { Common.DisplayError("no changes."); }
            }
        } else {
            Common.DisplayError("select lock Id to update.");
        }
    }

    self.SaveLockedVoucherSuccessHandler= function(response) {
        if (response != null && response != undefined) {
            if (response.Status == "5") {
                Common.DisplaySuccess(response.Message);
                window.location.href = "/Payment/ManageAuthorityChequeDispatch";
            }
            else { Common.DisplayError(response.Message); }
        }
    }
}