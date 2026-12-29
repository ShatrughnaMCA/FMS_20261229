var RTGSPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.RTGS_VoucherNo = ko.observable();
    self.RTGS_LockId = ko.observable();
    self.RTGS_ChequeNo = ko.observable();
    self.RTGS_ChequeAmount = ko.observable();
    self.RTGS_ChequeDate = ko.observable();
    self.Is_RTGS_Dispatched = ko.observable();
    self.RTGS_Description = ko.observable("APPROVED");

    self.IsChequePrinted = ko.observable();
    self.ChequeContent = ko.observable();
    self.ChequePrintDate = ko.observable();
    self.Remarks = ko.observable();
    self.PayModeId = ko.observable();
    self.PayForTypeId = ko.observable();
    self.StatusId = ko.observable();
    self.PartyId = ko.observable();
    self.DispatchDate = ko.observable();
    self.DispatchNo = ko.observable();
    self.IsPaidByBank = ko.observable();
    self.BankClearanceDate = ko.observable();
    self.FinancialYearCode = ko.observable();

    self.PartyCode = ko.observable();
    self.PaymentMode = ko.observable();
    self.BankId = ko.observable();
    self.BankName = ko.observable();
    self.BankCode = ko.observable();
    self.BranchId = ko.observable();
    self.BranchAddress = ko.observable();
    self.StartDate = ko.observable();
    self.EndDate = ko.observable();
    self.ActionType = ko.observable("CHEQUE_STATUS");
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
    self.ActionType = ko.observable();
}

var RTGSKOVM = function () {
    var self = this;
    self.RTGSVM = ko.observable(new RTGSPrototype());
    self.PaymentVM = ko.observable(new PaymentVoucherPrototype());

    self.PaymentVoucherList = ko.observableArray([]);
    self.LockedPyVoucherList = ko.observableArray([]);
    self.BankDropdownList = ko.observableArray([]);
    self.BranchDropdownList = ko.observableArray([]);

    self.IsCurrentFinancialYear = ko.observable();
    self.ActivePage = ko.observable("RTGS");
    self.ActivePopupWindow = ko.observable("RTGS");

    self.InitializeBasicInfo = function (id) {
        self.ActivePage("RTGSDetail");
        self.BindRTGSDetailById(id);
        self.BindPaymentVoucherListByLockId(id);
    }

    self.InitializeRTGSDetailPage = function (id) {
        self.ActivePage("RTGSDetail");
        self.InitializeRTGSChequeWindow();
        self.InitializeRTGSApproverWindow();

        self.BindRTGSDetailById(id);
        self.BindPaymentVoucherListByLockId(id);
    }

    self.InitializeRTGSVouchers = function () {
        self.ActivePage("RTGS");
        self.BindFinancialYearDropDownList();
        self.BindBankDropdownnList();
        //self.BindPaymentVouchersForRTGSLock();
    }

    self.InitializeLockedRTGSPage = function () {
        self.ActivePage("LockedRTGS");
        self.BindFinancialYearDropDownList();
        self.BindLockIdDropDownList();
        self.BindPaymentVoucherDropDownList();
    }

    self.InitializeManageRTGSPage = function () {
        self.ActivePage("ManageRTGS");
        self.BindFinancialYearDropDownList();
        self.BindBankDropdownnList();
        //self.BindPaymentVouchersForRTGSLock();
    }

    self.InitializeRTGSChequeWindow = function () {
        $('#rtgs-cheque-popup-window').kendoWindow({
            modal: true,
            title: "RTGS CHEQUE PRINT",
            visible: false,
            position: {
                top: 60, // or "100px"
                left: "30%"
            },
            width: "768"
        });
    }

    self.InitializeRTGSApproverWindow = function () {
        $('#rtgslist-approver-window').kendoWindow({
            modal: true,
            title: "Approver Option",
            visible: false,
            position: {
                top: 60, // or "100px"
                left: "30%"
            },
            width: "500"
        });
    }

    self.BindFinancialYearDropDownList = function () {
        jQuery("#FinancialYearDropDownList").kendoDropDownList({
            "dataBound": self.FinancialYearDropDownListDataBoundEvent,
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
            "optionLabel": "--select--",
            "cascade": self.LockVoucherCascadeEvent,
        });
    };

    self.FinancialYearDropDownListDataBoundEvent = function (e) {
        var _FY = e.sender.dataSource.data().find(x => x.IsCurrentFinancialYear == true);
        self.RTGSVM().FinancialYearCode(_FY.FYYearCode);
        self.PaymentVM().FinancialYearCode(_FY.FYYearCode);
        jQuery("#FinancialYearDropDownList").data("kendoDropDownList").value(_FY.FYYearCode);
        var flag = (_FY != undefined && _FY != null) ? true : false;
        self.IsCurrentFinancialYear(flag);
        
        if (self.ActivePage() == "RTGS") {
            self.BindPaymentVouchersForRTGSLock();
        }
        if (self.ActivePage() == "ManageRTGS") {
            self.ReadRTGSPaymentKendoGrid();
        }
    }

    self.FinancialDropDownListChangeEvent = function (e) {       
        if (e.sender._cascadedValue != "" && e.sender._cascadedValue != undefined) {
            var _FY = e.sender.dataSource.data().find(x => x.FYYearCode == e.sender._cascadedValue);
            var flag = _FY.IsCurrentFinancialYear;
            self.IsCurrentFinancialYear(flag);
        }

        if (self.ActivePage() == "RTGS") {
            self.BindPaymentVouchersForRTGSLock();
        }

        if (self.ActivePage() == "LockedRTGS") {
            jQuery("#LockIdDropDownList").data("kendoDropDownList").text("");
            self.RTGSVM(new RTGSPrototype());
            self.LockedPyVoucherList([]);

            //jQuery("#LockIdDropDownList").data("kendoDropDownList").dataSource.read();
            jQuery("#PaymentVoucherDropDownList").data("kendoDropDownList").dataSource.read();         
        }

        if (self.ActivePage() == "ManageRTGS") {
            self.ReadRTGSPaymentKendoGrid();
        }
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
            "optionLabel": "--select--",
            "cascade": self.LockVoucherCascadeEvent,
        });
    };

    self.LockVoucherCascadeEvent = function (e) {
        var _FY = jQuery("#FinancialYearDropDownList").data("kendoDropDownList");
        var _rtgs = jQuery("#LockIdDropDownList").data("kendoDropDownList");
        var _vouchers = jQuery("#PaymentVoucherDropDownList").data("kendoDropDownList");
        if (self.ActivePage() == "LockedRTGS") {
            if (_FY.value()) { //check if parents have value
                _rtgs.enable(true); //enable the widget
                _vouchers.enable(true); //enable the widget
                _rtgs.dataSource.filter([ //filter the dataSource
                    { field: "FinancialYearCode", operator: "eq", value: _FY.value() }
                ]);
                _vouchers.dataSource.filter([ //filter the dataSource
                    { field: "FinancialYearCode", operator: "eq", value: _FY.value() }
                ]);
            } else {
                _rtgs.value(""); //clear the value
                _vouchers.value(""); //clear the value
                _rtgs.enable(false); //disable the widget
                _vouchers.enable(false); //disable the widget
            }
        }

        //if (region.value() && category.value() && manufacturer.value()) { //check if parents have value
        //    model.enable(true); //enable the widget
        //    model.dataSource.filter([ //filter the dataSource
        //        { field: "region", operator: "eq", value: parseInt(region.value()) },
        //        { field: "category", operator: "eq", value: parseInt(category.value()) },
        //        { field: "manufacturer", operator: "eq", value: parseInt(manufacturer.value()) }
        //    ]);
        //} else {
        //    model.value(""); //clear the value
        //    model.enable(false); //disable the widget
        //}
    }

    self.FilterFinancialYearCode = function () {
        return {
            FinancialYearCode: jQuery("#FinancialYearDropDownList").data("kendoDropDownList").value() //"2023-24"
        }
    }

    self.LockIdDropDownListChangeEvent = function (e) {
        if (e.sender._old != '' && e.sender._old != undefined) {
            self.BindRTGSDetailById(e.sender._old);
            self.BindLockedVoucherListByLockId(e.sender._old);
        }
        else {
            self.RTGSVM(new RTGSPrototype());
        }
    }

    self.FilterBankCode = function () {
        return {
            BankCode: self.RTGSVM().BankId(),
            BankId: self.RTGSVM().BankId(),
            BranchCode: self.RTGSVM().BranchId(),
            BranchId: self.RTGSVM().BranchId(),
            FinancialYearCode: self.RTGSVM().FinancialYearCode(),
            LockId: self.RTGSVM().Id()
        }
    }

    self.BindPaymentVoucherDropDownList = function () {
        jQuery("#PaymentVoucherDropDownList").kendoDropDownList({
            "change": self.PaymentVoucherDropDownListChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetPaymentVouchersForRTGSLock", data: self.FilterBankCode } },
                "pageSize": 100, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "VoucherNumber",
            "dataValueField": "VoucherCode",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "optionLabel": "--select--",
            "cascade": self.LockVoucherCascadeEvent,
        });
    };

    self.PaymentVoucherDropDownListChangeEvent = function (e) {
        if (e.sender._old != '' && e.sender._old != undefined) {
            self.BindPaymentVoucherListByLockId(e.sender._old);
        }
        else {
            self.PaymentVoucherList([]);
        }
    }

    self.BindRTGSDetailById = function (Id) {
        var lockId = Id;
        Common.Ajax('GET', '/Payment/GetRTGSLockIdListAsDataSource', { Id: lockId }, 'json', self.RTGSDetailSuccessResponse);
    }

    self.RTGSDetailSuccessResponse = function (response) {
        ko.mapping.fromJS(response.Data[0], {}, self.RTGSVM);
    }

    self.BindPaymentVoucherListByLockId = function (Id) {
        var lockId = Id;
        if (self.ActivePage() == "LockedRTGS") {
            Common.Ajax('GET', '/Payment/GetRTGSPaymentVoucherAsDataSource', { VoucherCode: lockId }, 'json', self.PaymentVoucherSuccessResponse);
        }
        else {
            Common.Ajax('GET', '/Payment/GetRTGSPaymentVoucherAsDataSource', { LockId: lockId }, 'json', self.PaymentVoucherSuccessResponse);
        }
    }

    self.PaymentVoucherSuccessResponse = function (response) {
        ko.mapping.fromJS(response.Data, {}, self.PaymentVoucherList);
    }

    self.BindLockedVoucherListByLockId = function (Id) {
        var lockId = Id;
        Common.Ajax('GET', '/Payment/GetRTGSPaymentVoucherAsDataSource', { LockId: lockId }, 'json', self.LockedVoucherSuccessResponse);
    }

    self.LockedVoucherSuccessResponse = function (response) {
        ko.mapping.fromJS(response.Data, {}, self.LockedPyVoucherList);
    }

    self.BindBankDropdownnList = function () {
        Common.Ajax('GET', '/Payment/GetBankListAsDataSource', { BankType: "Debit" }, 'json', self.BankDropdownnListSuccessResponse);
    }
    self.BankDropdownnListSuccessResponse = function (response) {
        ko.mapping.fromJS(response.Data, {}, self.BankDropdownList);
    }

    self.RTGSVM().BankId.subscribe(function (item) {
        if (item != null && item != undefined) {
            if (self.ActivePage() == "ManageRTGS") {
                self.ReadRTGSPaymentKendoGrid();
            }
        }
    })

    self.PaymentVM().BankId.subscribe(function (item) {
        if (item != null && item != undefined) {
            Common.Ajax('GET', '/Payment/GetBanksBranchListAsDataSource', { bankId: item }, 'json', self.BranchDropDownListSuccessResponse);
        }
    })
    self.BranchDropDownListSuccessResponse = function (response) {
        ko.mapping.fromJS(response.Data, {}, self.BranchDropdownList);
    }

    self.BindPaymentVouchersForRTGSLock = function () {
        var paramData = ko.toJS(self.PaymentVM());
        var dataTosend = ko.toJSON(self.PaymentVM());
        Common.Ajax('GET', '/Payment/GetPaymentVouchersForRTGSLock', paramData, 'application/json; charset=utf-8', self.RTGSPaymentVoucherSuccessResponse);      
    }
    self.RTGSPaymentVoucherSuccessResponse = function (response) {
        if (response != null && response != undefined) {
            ko.mapping.fromJS(response.Data, {}, self.PaymentVoucherList);
        }
    }

    self.SearchPaymentVouchers = function () {
        //$('#PaymentVouchersKendoGrid').data("kendoGrid").dataSource.read();
        self.BindPaymentVouchersForRTGSLock();
    }

    self.ReadRTGSPaymentKendoGrid = function () {
        $('#RTGSKendoGrid').data("kendoGrid").dataSource.read();
    }


    self.SaveChequeDetail = function () {
        if ($("#rtgs-cheque-detail").validationEngine('validate', { validateNonVisibleFields: true })) {
            var _printDate = self.RTGSVM().ChequePrintDate();
            if (new Date((self.RTGSVM().RTGS_ChequeDate())) == 'Invalid Date' && self.RTGSVM().RTGS_ChequeDate() != null) {
                self.RTGSVM().RTGS_ChequeDate(new Date(parseInt(self.RTGSVM().RTGS_ChequeDate().replace(/(^.*\()|([+-].*$)/g, ''))));
            }
            if (_printDate != undefined && _printDate != '' && _printDate != null && typeof (_printDate) == 'string') {
                self.RTGSVM().ChequePrintDate(new Date(parseInt(_printDate.replace('/Date(', ''))));
            }
            Common.Ajax('POST', '/Payment/SaveRTGSChequeDetail', ko.toJSON(self.RTGSVM), 'application/json; charset=utf-8', self.SaveChequeDetailSuccessResponse);
        }
    }
    self.SaveChequeDetailSuccessResponse = function (response) {
        if (response.Message == "SUCCESS") {
            alertify.alert("RTGS PAYMENT", "Cheque Detail updated successfully for RTGS", function () { window.location.href = "/Payment/ManageRTGS"; });
        }
    }

    self.RTGSChequeStatusAction = function () {
        self.RTGSVM().ActionType("CHEQUE_STATUS");
        self.RTGSChequeInfoStatusAction();
    }

    self.RTGSChequePrintStatusAction = function () {
        self.RTGSVM().ActionType("PRINT_STATUS");
        self.RTGSChequeInfoStatusAction();
    }

    self.RTGSDispatchStatusAction = function () {
        self.RTGSVM().ActionType("DISPATCH_STATUS");
        self.RTGSChequeInfoStatusAction();
    }

    self.RTGSChequeInfoStatusAction = function () {
        var _chqNo = self.RTGSVM().RTGS_ChequeNo();
        var _chqDate = self.RTGSVM().RTGS_ChequeDate();
        var _chqPrintDate = self.RTGSVM().ChequePrintDate();
        if (_chqNo == undefined || _chqNo == "" || _chqDate == undefined || _chqDate == "") {
            alertify.error("Please update cheque no & date.");
            return false;
        }
        else if (_chqPrintDate == undefined || _chqPrintDate == "") {
            alertify.error("Please update cheque print date.");
            return false;
        }
        else {
            //if (new Date((self.RTGSVM().RTGS_ChequeDate())) == 'Invalid Date' && self.RTGSVM().RTGS_ChequeDate() != null) {
            //    self.RTGSVM().RTGS_ChequeDate(new Date(parseInt(self.RTGSVM().RTGS_ChequeDate().replace(/(^.*\()|([+-].*$)/g, ''))));
            //}
            //if (new Date((self.RTGSVM().ChequePrintDate())) == 'Invalid Date' && self.RTGSVM().ChequePrintDate() != null) {
            //    self.RTGSVM().ChequePrintDate(new Date(parseInt(self.RTGSVM().ChequePrintDate().replace(/(^.*\()|([+-].*$)/g, ''))));
            //}
            //Common.Ajax('GET', '/Payment/GetRTGSLockIdListAsDataSource', { Id: lockId }, 'json', self.RTGSDetailSuccessResponse);
            var _chequeDate = self.RTGSVM().RTGS_ChequeDate();
            var _printDate = self.RTGSVM().ChequePrintDate();
            var _dispatchDate = self.RTGSVM().DispatchDate();
            var _clearanceDate = self.RTGSVM().BankClearanceDate();
            if (_chequeDate != undefined && _chequeDate != '' && _chequeDate != null && typeof (_chequeDate) == 'string') {
                self.RTGSVM().RTGS_ChequeDate(new Date(parseInt(_chequeDate.replace('/Date(', ''))));
            }
            if (_printDate != undefined && _printDate != '' && _printDate != null && typeof (_printDate) == 'string') {
                self.RTGSVM().ChequePrintDate(new Date(parseInt(_printDate.replace('/Date(', ''))));
            }
            if (_dispatchDate != undefined && _dispatchDate != '' && _dispatchDate != null && typeof (_dispatchDate) == 'string') {
                self.RTGSVM().DispatchDate(new Date(parseInt(_dispatchDate.replace('/Date(', ''))));
            }
            if (_clearanceDate != undefined && _clearanceDate != '' && _clearanceDate != null && typeof (_clearanceDate) == 'string') {
                self.RTGSVM().BankClearanceDate(new Date(parseInt(_clearanceDate.replace('/Date(', ''))));
            }
            var _rtgs = ko.toJSON(self.RTGSVM);
            $.ajax({
                url: '/Payment/SaveRTGSChequeStatusInfo',
                type: 'POST',
                //dataType: 'json',
                contentType: 'application/json; charset=utf-8',
                data: _rtgs,
                success: function (result) {
                    if (result != null && result.Message == "SUCCESS") {
                        alertify.success("Cheque Print status updated successfully.");
                        window.location.reload(true);
                    }
                    else {
                        alertify.error("Provider failed to update.");
                        //return false;
                    }
                },
                error: function (ajaxRequest, strError) {
                    var respText = ajaxRequest.responseText;
                    //alert(respText);
                    return false;
                }
            });
        }
    }

    self.SaveLockedVouchers = function () {
        if (self.LockedPyVoucherList != null && self.LockedPyVoucherList != undefined && self.LockedPyVoucherList().length > 0) {
            let _PyVoucherList = ko.mapping.toJS(self.LockedPyVoucherList);
            let _AltVoucherList = _PyVoucherList.filter(x => x.ActionType == "REMOVED" || x.ActionType == "ADDED");
            if (_AltVoucherList.length > 0) {
                Common.Ajax('POST', '/Payment/SaveLockedPyVoucherList', ko.toJSON(self.LockedPyVoucherList), 'application/json', self.SaveLockedVoucherSuccessResponse);
            }
            else {
                alertify.Message("No changes!");
            }
        }
        else {
            Common.DisplayError("select lock Id to update.");
        }
    }

    self.SaveLockedVoucherSuccessResponse = function (e) {
        alertify.success("SUCCESS");
    }

    self.SaveTransactionRefNo = function () {
        Common.Ajax('POST', '/Payment/SaveRTGSPaymentTransactionReferenceNo', ko.toJSON(self.PaymentVoucherList()), 'application/json', self.TransactionReferenceSuccessResponse);
    }

    self.TransactionReferenceSuccessResponse = function(response) {
        if (response)
            Common.DisplaySuccess("UTR Nos. updated Successfully.");
        else
            Common.DisplayError("Error in Updating UTR Nos.");
    }

    self.CancelAction = function () {
        window.location.href = "/Payment/ManageRTGS";
    }

    self.LockPaymentVouchers = function () {
        if (self.PaymentVoucherList() != null && self.PaymentVoucherList() != undefined && self.PaymentVoucherList().length > 0) {
            var url = '/Payment/LockRTGSPaymentVouchersList';
            var pvdata = self.PaymentVoucherList().filter(x => x.IsDispatched() == true);
            var dataToPost = ko.toJSON(pvdata);
            if (pvdata.length > 0) {
                Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.LockPaymentVoucherSuccessResponse);
            }
            else {
                alertify.error("Please select at least one vouchers!");
            }
        } else {
            Common.DisplayError("no data found.");
        }
    }

    self.LockPaymentVoucherSuccessResponse = function (response) {
        if (response.Message == "SUCCESS") {
            alertify.alert("RTGS PAYMENT", "Lock Id [" + response.LockId + "] generated successfully.", function () { window.location.href = "/Payment/ManageRTGS"; })
        }
    }


    self.AddPyVoucherInLockedList = function (data) {
        var _rtgsId = self.RTGSVM().Id();
        if (_rtgsId != undefined && _rtgsId != "" && parseInt(_rtgsId) > 0) {
            if (data != null && data != undefined) {
                data.LockId(_rtgsId);
                data.StatusId(0);
                data.IsDispatched(true);
                data.IsPaidByBank(null);
                data.ActionType("ADDED");
                self.LockedPyVoucherList.push(data);
                self.PaymentVoucherList.remove(data);
            }
        }
        else {
            alertify.error("Please select RTGS Lock Id");
        }
    }

    self.RemoveVoucherFromLockedList = function (data) {
        if (data != null && data != undefined) {
            if (self.LockedPyVoucherList != null && self.LockedPyVoucherList != undefined) {
                if (data.ActionType() == "ADDED") { //(data.IsDispatched() == false && data.StatusId() == 0)
                    self.LockedPyVoucherList.remove(data);
                } else{
                    data.IsDispatched(false);
                    data.IsPaidByBank(true);
                    data.ActionType("REMOVED");
                }
            }
        }
    }

    self.UndoPyVoucherInLockedList = function (data) {
        if (data != null && data != undefined) {
            if (data.IsDispatched() != null) {
                var flag = data.IsDispatched() == true ? false : true;
                data.IsDispatched(flag);
                data.IsPaidByBank(null);
                data.ActionType("IN-PRECESS");
            }
        }
    }

    self.DisplayRTGSApproverWindow = function () {
        self.ActivePopupWindow("LIST_DOWNLOAD");
        $("#rtgslist-approver-window").data("kendoWindow").center().open();
    }

    self.ApproverWindowAction = function () {
        if (self.ActivePopupWindow() == "LIST_DOWNLOAD") {
            var _approver = $('input[name="rtgs-approver-option"]:checked').val();
            $("#rtgslist-approver-window").data("kendoWindow").close();
            window.location.href = "/Report/DownloadRTGSList?Id=" + _vvm.RTGSVM().Id() + "&approver=" + _approver;
        }
        if (self.ActivePopupWindow() == "CHEQUE_PRINT") {
            var _approver = $('input[name="rtgs-approver-option"]:checked').val();
            if (_approver == "CFAO") {
                $('.lbl-fc').html("CFAO");
                $('.lbl-cfao').html("FAO/SFAO");
            }
            else {
                $('.lbl-fc').html("FC");
                $('.lbl-cfao').html("CFAO");
            }
            $("#rtgslist-approver-window").data("kendoWindow").close();
            self.DisplayRTGSChequePrint();
        }
    }

    self.DisplayChequeApproverWindow = function () {
        self.ActivePopupWindow("CHEQUE_PRINT");
        $("#rtgslist-approver-window").data("kendoWindow").center().open();
    }

    self.DisplayRTGSChequePrint = function () {
        $.ajax({
            url: '/Report/PrintPartyCheque',
            type: 'POST',
            dataType: 'json',
            data: { id: lockId },
            success: function (result) {
                if (result != null) {
                    //result[result.length - 1]
                    //$('.span-amount-in-word').html(result[result.length - 1].AmountInWords);
                    //$('.lbl-amount').html("Rs: " + $('#span-total-amount').html());
                    var ta = result[result.length - 1].TotalAmount;
                    $('.span-amount-in-word').html(result[result.length - 1].TotalAmountInWords + " ONLY");
                    //$('.lbl-amount').html(" *****" + result[result.length - 1].TotalAmount.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",") + ".00");
                    $('.lbl-amount').html(" *****" + result[result.length - 1].TotalAmount.toLocaleString('en-IN') + ".00");
                    ////$('.span-account-no').html(result[result.length - 1].PartyAccountNumber);
                    //if (ta > 10000000) {
                    //    $('.lbl-fc').html("FC");
                    //    $('.lbl-cfao').html("CFAO");
                    //}
                    //else {
                    //    $('.lbl-fc').html("CFAO");
                    //    $('.lbl-cfao').html("AO");
                    //}

                    $("#rtgs-cheque-popup-window").data("kendoWindow").center().open();
                }
                else {
                    alertify.error("Form fee not paid.");
                }
            },
            error: function (ajaxRequest, strError) {
                var respText = ajaxRequest.responseText;
                //alert(respText);
            }
        });
    }

    self.PrintRTGSChequeContent = function () {
        var contents = document.getElementById("divChequeContent").innerHTML;
        var frame1 = document.createElement('iframe');
        frame1.name = "frame1";
        frame1.style.position = "absolute";
        document.body.appendChild(frame1);
        var frameDoc = frame1.contentWindow ? frame1.contentWindow : frame1.contentDocument.document ? frame1.contentDocument.document : frame1.contentDocument;
        frameDoc.document.open();
        frameDoc.document.write('<html><head><title></title>');
        frameDoc.document.write('<style>.spn-bearer{padding-left: 70px;} .span-amount-in-word{padding-left: 40px;}</style>');
        frameDoc.document.write('</head><body style="width: 768px; height: 350px; transform: rotateZ(-90deg);padding:0px 180px 240px 0px; ">');
        frameDoc.document.write(contents);
        frameDoc.document.write('</body></html>');
        frameDoc.document.close();

        //var cheque = UpdateCheque(contents);
        setTimeout(function () {
            window.frames["frame1"].focus();
            window.frames["frame1"].print();
            document.body.removeChild(frame1);
            $("#rtgs-cheque-popup-window").data("kendoWindow").center().close();
        }, 500);

        return false;
    }
}
