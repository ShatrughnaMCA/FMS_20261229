var RTGSDispatchPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.VoucherCode = ko.observable();
    self.VoucherNumber = ko.observable();
    self.VoucherDate = ko.observable();
    self.LockId = ko.observable();
    self.ChequeNumber = ko.observable();
    self.ChequeAmount = ko.observable();
    self.ChequeDate = ko.observable();
    self.PaymentModeId = ko.observable();
    self.BankId = ko.observable();
    self.BranchId = ko.observable();
    self.IsDispatched = ko.observable();
    self.DispatchDate = ko.observable();
    self.DispatchNo = ko.observable();
    self.IsChequePrinted = ko.observable();
    self.ChequePrintDate = ko.observable();
    self.ChequeContent = ko.observable();
    self.Description = ko.observable("APPROVED");
    self.StatusId = ko.observable();
    self.AmountInWords = ko.observable();
    self.Remarks = ko.observable("APPROVED");
    self.IsPaidByBank = ko.observable();
    self.BankClearanceDate = ko.observable();
    self.CreatedBy = ko.observable();
    self.CreatedOn = ko.observable();
    self.ModifiedBy = ko.observable();
    self.ModifiedOn = ko.observable();
    self.FinancialYearCode = ko.observable();

    self.BankName = ko.observable();
    self.BankCode = ko.observable();
    self.BrachAddress = ko.observable();
    self.IFSC = ko.observable();
    self.AccountNo = ko.observable();
    self.PaymentMode = ko.observable("RTGS");
}

var PaymentVoucherPrototype = function () {
    var self = this;
    self.VoucherCode = ko.observable();
    self.VoucherNumber = ko.observable();
    self.VoucherDate = ko.observable();
    self.VendorCompanyCode = ko.observable();
    self.VendorCode = ko.observable();
    self.ChequeNumber = ko.observable();
    self.ChequeDate = ko.observable();
    self.IsActive = ko.observable();
    self.PartyId = ko.observable();
    self.PaymentModeId = ko.observable();
    self.BankId = ko.observable();
    self.BankCode = ko.observable();
    self.BankName = ko.observable();
    self.BranchId = ko.observable();
    self.BranchAddress = ko.observable();
    self.TransactionRefNo = ko.observable();
    self.IsDispatched = ko.observable();
    self.LockId = ko.observable();
    self.Status = ko.observable();
    self.BankClearanceDate = ko.observable();
    self.Narration = ko.observable();
    self.FinancialYearCode = ko.observable();
    self.TotalAmount = ko.observable();
    self.PaidAmount = ko.observable();
    self.StartDate = ko.observable();
    self.EndDate = ko.observable();
}

var RTGSDispatchVVM = function () {
    var self = this;
    //self.RTGSVM = ko.observable(new RTGSPrototype());
    self.DispatchVM = ko.observable(new RTGSDispatchPrototype());
    self.PaymentVM = ko.observable(new PaymentVoucherPrototype());

    self.PaymentVoucherList = ko.observableArray([]);
    //self.LockedPyVoucherList = ko.observableArray([]);
    //self.BankDropdownList = ko.observableArray([]);
    //self.BranchDropdownList = ko.observableArray([]);

    self.ActivePage = ko.observable("RTGS");
    self.IsLockIdSelected = ko.observable(false);
    self.InitializeBasicInfo = function (id) {
        self.ActivePage("RTGSDetail");
        self.BindRTGSDetailById(id);
        self.BindPaymentVoucherListByLockId(id);
    }

    self.InitializeRTGSPage = function () {
        self.ActivePage("RTGS");
        self.BindFinancialYearDropDownList();
        self.BindLockIdDropDownList();

        //self.BindRTGSDetailById(id);
        //self.BindPaymentVoucherListByLockId('');
    }

    self.BindFinancialYearDropDownList = function () {
        jQuery("#FinancialYearDropDownList").kendoDropDownList({
            "dataBound": self.FinancialDropDownListDataBoundEvent,
            "change": self.FinancialDropDownListChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetFinanialYearListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "FYYearCode",
            "dataValueField": "FYYearCode",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "optionLabel": "--select--"
        });
    };

    self.FinancialDropDownListDataBoundEvent = function (e) {
        if (e.sender != undefined) {
            var FY = e.sender.dataSource._data.find(x => x.IsCurrentFinancialYear == true);
            //self.DispatchVM().FinancialYearId(FY.Id);
            self.DispatchVM().FinancialYearCode(FY.FYYearCode);
            jQuery("#FinancialYearDropDownList").data("kendoDropDownList").value(FY.FYYearCode);
            jQuery("#LockIdDropDownList").data("kendoDropDownList").dataSource.read();
        }
    }

    self.FinancialDropDownListChangeEvent = function (e) {
        self.IsLockIdSelected(false);
        self.DispatchVM(new RTGSDispatchPrototype());
        self.PaymentVoucherList([]);
        jQuery("#LockIdDropDownList").data("kendoDropDownList").dataSource.read();
    }

    self.BindLockIdDropDownList = function () {
        jQuery("#LockIdDropDownList").kendoDropDownList({
            "change": self.LockIdDropDownListChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetRTGSLockIdListAsDataSource", data: self.FilterFinancialYearCode } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "RTGS_LockId",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "Id",
            "optionLabel": "--select--"
        });
    };

    self.FilterFinancialYearCode = function () {
        return {
            FinancialYearCode: jQuery("#FinancialYearDropDownList").data("kendoDropDownList").value() //"2023-24"
        }
    }

    self.LockIdDropDownListChangeEvent = function (e) {
        if (e.sender._old != '' && e.sender._old != undefined) {
            self.BindRTGSDispatchDetailById(e.sender._old);
            self.BindLockedVoucherListByLockId(e.sender._old);
            self.IsLockIdSelected(true);
        }
        else {
            self.IsLockIdSelected(false);
            self.DispatchVM(new RTGSDispatchPrototype());
            self.PaymentVoucherList([]);
        }
    }

    self.BindRTGSDispatchDetailById = function (Id) {
        var lockId = Id;
        Common.Ajax('GET', '/Report/GetRTGSDispatchPayment', { Id: lockId }, 'json', self.RTGSDispatchSuccessResponse);
    }

    self.RTGSDispatchSuccessResponse = function (response) {
        ko.mapping.fromJS(response, {}, self.DispatchVM);
    }

    self.BindLockedVoucherListByLockId = function (Id) {
        if (Id != undefined && Id != '' && Id != null) {
            var lockId = Id;
            Common.Ajax('GET', '/Payment/GetRTGSPaymentVoucherAsDataSource', { LockId: lockId }, 'json', self.LockedVoucherSuccessResponse);
        }
        else {
            self.DispatchVM(new RTGSDispatchPrototype());
            self.IsLockIdSelected(false);
        }
    }

    self.LockedVoucherSuccessResponse = function (response) {
        ko.mapping.fromJS(response.Data, {}, self.PaymentVoucherList);
        self.IsLockIdSelected(true);
    }

    self.SaveRTGSDispatch = function () {
        if ($("#rtgs-area-container").validationEngine('validate', { validateNonVisibleFields: true })) {
            var _chequeDate = self.DispatchVM().ChequeDate();
            var _dispatchDate = self.DispatchVM().DispatchDate();
            var _clearanceDate = self.DispatchVM().BankClearanceDate();
            if (_chequeDate != undefined && _chequeDate != '' && _chequeDate != null && typeof (_chequeDate) == 'string') {
                self.DispatchVM().ChequeDate(new Date(parseInt(_chequeDate.replace('/Date(', ''))));
            }
            if (_dispatchDate != undefined && _dispatchDate != '' && _dispatchDate != null && typeof (_dispatchDate) == 'string') {
                self.DispatchVM().DispatchDate(new Date(parseInt(_dispatchDate.replace('/Date(', ''))));
            }
            if (_clearanceDate != undefined && _clearanceDate != '' && _clearanceDate != null && typeof (_clearanceDate) == 'string') {
                self.DispatchVM().BankClearanceDate(new Date(parseInt(_clearanceDate.replace('/Date(', ''))));
            }
            Common.Ajax('POST', '/Report/SaveRTGSDispatchedPayment', ko.toJSON(self.DispatchVM), 'application/json; charset=utf-8', self.SaveDispatchDetailSuccessResponse);
        }
    }

    self.SaveDispatchDetailSuccessResponse = function (response) {
            alertify.success("Dispatch Detail saved successfully.");
    }

    self.DownloadRTGSDetail = function () {
        if (self.DispatchVM().Id() != undefined && self.DispatchVM().Id() != '' && self.DispatchVM().Id() != null) {
            window.location.href = '/Report/DownloadRTGSPayment/' + self.DispatchVM().Id();
        }
        else {
            alertify.error("Please select Lock Id");
        }
    }

    self.CancelAction = function () {
        window.location.href = "/Report/RTGS";
    }

}
