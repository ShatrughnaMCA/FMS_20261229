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
    self.PartyCode = ko.observable();
    self.FinancialYearCode = ko.observable();

    self.DispatchDate = ko.observable();
    self.DispatchNo = ko.observable();
    self.IsPaidByBank = ko.observable();
    self.BankClearanceDate = ko.observable();

    self.PaymentMode = ko.observable();
    self.BankId = ko.observable();
    self.BankName = ko.observable();
    self.BankCode = ko.observable();
    self.BranchId = ko.observable();
    self.BranchAddress = ko.observable();
    self.StartDate = ko.observable();
    self.EndDate = ko.observable();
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

var RTGSPaymentVVM = function () {
    var self = this;
    self.RTGSVM = ko.observable(new RTGSPrototype());
    self.PaymentVM = ko.observable(new PaymentVoucherPrototype());

    self.LockedPyVoucherList = ko.observableArray([]);
    self.PaymentVoucherList = ko.observableArray([]);

    self.InitializeBasicData = function () {
        self.InitializeRTGSApproverWindow();
        self.InitializeRTGSChequeWindow();
        self.BindFinancialYearDropDownList();
        self.BindLockIdDropDownList();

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
            "change": self.FinancialYearDropDownListChangeEvent,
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

        //self.IsCurrentFinancialYear(flag);

        //if (self.ActivePage() == "RTGS") {
        //    self.BindPaymentVouchersForRTGSLock();
        //}
        //if (self.ActivePage() == "ManageRTGS") {
        //    self.ReadRTGSPaymentKendoGrid();
        //}
    }

    self.FinancialYearDropDownListChangeEvent = function (e) {
        if (e.sender._cascadedValue != "" && e.sender._cascadedValue != undefined) {
            var _FY = e.sender.dataSource.data().find(x => x.FYYearCode == e.sender._cascadedValue);
            jQuery("#LockIdDropDownList").data("kendoDropDownList").text("");
            self.RTGSVM(new RTGSPrototype());
            self.LockedPyVoucherList([]);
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
        if (_FY.value()) { //check if parents have value
            _rtgs.enable(true); //enable the widget
            _rtgs.dataSource.filter([ //filter the dataSource
                { field: "FinancialYearCode", operator: "eq", value: _FY.value() }
            ]);
            //_vouchers.dataSource.filter([ //filter the dataSource
            //    { field: "FinancialYearCode", operator: "eq", value: _FY.value() }
            //]);
        } else {
            _rtgs.value(""); //clear the value
            _rtgs.enable(false); //disable the widget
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

    self.BindRTGSDetailById = function (Id) {
        var lockId = Id;
        Common.Ajax('GET', '/Payment/GetRTGSLockIdListAsDataSource', { Id: lockId }, 'json', self.RTGSDetailSuccessResponse);
    }

    self.RTGSDetailSuccessResponse = function (response) {
        ko.mapping.fromJS(response.Data[0], {}, self.RTGSVM);
    }

    self.BindLockedVoucherListByLockId = function (Id) {
        var lockId = Id;
        Common.Ajax('GET', '/Payment/GetRTGSPaymentVoucherAsDataSource', { LockId: lockId }, 'json', self.LockedVoucherSuccessResponse);
    }

    self.LockedVoucherSuccessResponse = function (response) {
        ko.mapping.fromJS(response.Data, {}, self.PaymentVoucherList);//PaymentVoucherList
    }

    self.CancelAction = function () {
        window.location.href = "/Payment/ManageRTGS";
    }

    self.SaveDispatchDetail = function () {
        if ($("#rtgs-form-container").validationEngine('validate', { validateNonVisibleFields: true })) {
            //var dataToPost = ko.toJSON(self.RTGSVM());
            //if (new Date((self.RTGSVM().RTGS_ChequeDate())) == 'Invalid Date' && self.RTGSVM().RTGS_ChequeDate() != null) {
            //    self.RTGSVM().RTGS_ChequeDate(new Date(parseInt(self.RTGSVM().RTGS_ChequeDate().replace(/(^.*\()|([+-].*$)/g, ''))));
            //}
            var _dispatchDate = self.RTGSVM().DispatchDate();
            var _clearanceDate = self.RTGSVM().BankClearanceDate();
            if (_dispatchDate != undefined && _dispatchDate != '' && _dispatchDate != null && typeof (_dispatchDate) == 'string') {
                self.RTGSVM().DispatchDate(new Date(parseInt(_dispatchDate.replace('/Date(', ''))));
            }
            if (_clearanceDate != undefined && _clearanceDate != '' && _clearanceDate != null && typeof (_clearanceDate) == 'string') {
                self.RTGSVM().BankClearanceDate(new Date(parseInt(_clearanceDate.replace('/Date(', ''))));
            }
            Common.Ajax('POST', '/Payment/SaveRTGSChequePrintStatus', ko.toJSON(self.RTGSVM), 'application/json; charset=utf-8', self.SaveDispatchDetailSuccessResponse);
        }
    }
    self.SaveDispatchDetailSuccessResponse = function (response) {
        if (response.Message == "SUCCESS") {
            alertify.success("Dispatch Info saved successfully.");
            //alertify.alert("RTGS PAYMENT", "Cheque Detail updated successfully for RTGS", function () { window.location.href = "/Payment/ManageRTGS"; });
        }
    }

    self.SaveTransactionRefNo = function () {
        Common.Ajax('POST', '/Payment/SaveRTGSPaymentTransactionReferenceNo', ko.toJSON(self.PaymentVoucherList()), 'application/json', self.TransactionReferenceSuccessResponse);
    }

    self.TransactionReferenceSuccessResponse = function (response) {
        if (response)
            Common.DisplaySuccess("UTR Nos. updated Successfully.");
        else
            Common.DisplayError("Error in Updating UTR Nos.");
    }

    self.DisplayChequeApproverWindow = function () {
        $("#rtgslist-approver-window").data("kendoWindow").center().open();
    }

    self.ApproverWindowAction = function () {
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
        self.DisplayRTGSChequePrint(self.RTGSVM().Id());
    }

    self.DisplayRTGSChequePrint = function (lockId) {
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

        //to do
        setTimeout(function () {
            window.frames["frame1"].focus();
            window.frames["frame1"].print();
            document.body.removeChild(frame1);
            $("#rtgs-cheque-popup-window").data("kendoWindow").center().close();
        }, 500);

        return false;
    }

    self.PrintRTGSCheque = function () {
        var contents = document.getElementById("divChequeContent").innerHTML;
        var frame1 = document.createElement('iframe');
        frame1.name = "frame1";
        frame1.style.position = "absolute";
        frame1.style.top = "-1000000px";
        document.body.appendChild(frame1);
        var frameDoc = frame1.contentWindow ? frame1.contentWindow : frame1.contentDocument.document ? frame1.contentDocument.document : frame1.contentDocument;
        frameDoc.document.open();
        frameDoc.document.write('<html><head><title></title>');
        frameDoc.document.write('<style>.spn-bearer{padding-left: 70px;} .span-amount-in-word{padding-left: 110px;}</style>');
        //frameDoc.document.write('</head><body style="width: 768px; height: 350px; transform: rotateZ(90deg);padding:235px 0 0 200px; border:1px solid balck;">');
        frameDoc.document.write('</head><body style="width: 768px; height: 350px; transform: rotateZ(-90deg);padding:0px 180px 200px 0px; border:1px solid balck;">');
        frameDoc.document.write(contents);
        frameDoc.document.write('</body></html>');
        frameDoc.document.close();
        //var flag = self.UpdatePrintedCheque();//update status
        setTimeout(function () {
            window.frames["frame1"].focus();
            window.frames["frame1"].print();
            document.body.removeChild(frame1);
        }, 500);
        return false;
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

    self.UpdatePrintedCheque = function() {
        $.ajax({
            url: '/Payment/SavePrintedRTGSChequeStatus',
            type: 'POST',
            dataType: 'json',
            data: { ID: self.ChequeIssueRTGSDispatchVM().ID() },
            success: function (result) {
                if (result != null && result.IsChequePrinted == true) {
                    return true;
                }
                else {
                    //alertify.error("Cheque not saved.");
                    return false;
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
