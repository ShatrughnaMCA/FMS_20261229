var ReverseVoucherPrototype = function () {
    var self = this;
    self.VoucherCode = ko.observable();
    self.VoucherNumber = ko.observable();
    self.VoucherDate = ko.observable();
    self.DepartmentId = ko.observable();
    self.DivisionId = ko.observable();
    self.TaxableAmount = ko.observable();
    self.GSTAmount = ko.observable();
    self.TDSAmount = ko.observable();
    self.GrossAmount = ko.observable();
    self.DeductionAmount = ko.observable();
    self.PayableAmount = ko.observable();
    self.LedgerId = ko.observable();
    self.PartyId = ko.observable();
    self.PartyCode = ko.observable();
    self.PartyName = ko.observable();
    self.PartyAddress = ko.observable();
    self.BankName = ko.observable();
    self.BranchAddress = ko.observable();
    self.IFSC = ko.observable();
    self.AccountNo = ko.observable();
    self.Description = ko.observable();
    self.ExVoucherCode = ko.observable();
    self.ExVoucherNo = ko.observable();
    self.PyVoucherCode = ko.observable();
    self.PyVoucherNo = ko.observable();
    self.ReVoucherCode = ko.observable();
    self.ReVoucherNo = ko.observable();
    self.ChequeNo = ko.observable();
    self.LockId = ko.observable();
    self.IsActive = ko.observable();
    self.StatusId = ko.observable();
    self.ApprovedBy = ko.observable();
    self.ApproverRemarks = ko.observable();
    self.ReferenceNo = ko.observable();
    self.DivisionRegisterNo = ko.observable();
    self.CentralAccountRegNo = ko.observable();
    self.FinancialYear = ko.observable();
    self.Narration = ko.observable();
    self.CreatedBy = ko.observable();
    self.CreatedOn = ko.observable();
    self.ModifiedBy = ko.observable();
    self.ModifiedOn = ko.observable();

    self.Department = ko.observable();
    self.Division = ko.observable();
    self.LedgerName = ko.observable();
    self.Status = ko.observable();
    self.Approver = ko.observable();
    self.Message = ko.observable();
    self.UserRefId = ko.observable();

    self.SanctionOfficer = ko.observable("FC");
    self.OfficerName = ko.observable();
    self.ExVoucherDate = ko.observable();
    self.PyVoucherDate = ko.observable();
};

var ReversalPaymentVoucherVVM = function () {
    var self = this;
    self.VoucherVM = ko.observable(new ReverseVoucherPrototype());

    self.ActionType = ko.observable("SAVE");
    self.ActivePage = ko.observable("Manage");

    self.SanctionOfficerDropDownList = ko.observableArray(
        [
            { Text: "FAO", Value: 'FAO' },
            { Text: "SFAO", Value: 'SFAO' },
            { Text: "FC", Value: 'FC' },
            { Text: "CFAO", Value: 'CFAO' },
            { Text: "OSD", Value: 'OSD' },
            { Text: "DCEO", Value: 'DCEO' },
            { Text: "ACEO", Value: 'ACEO' },
            { Text: "CEO", Value: 'CEO' }
        ]
    );

    self.InitializeManagePyReversalPage = function () {
        self.ActivePage("Manage");
        self.BindCurrentFinancialYear();
        self.BindFinancialYearDropDownList(); 
    };

    self.InitializePyReversalPage = function () {
        self.ActivePage("Reversal");
        self.BindCurrentFinancialYear();
        self.BindFinancialYearDropDownList();
        self.BindExpenseVoucherDropDownList();
        //self.BindSanctionOfficerDropDownList();
        self.BindApproverComboBoxList();
    };
   
    self.InitializePyReversalVPage = function (id) {
        self.ActivePage("ReversalV");
        self.BindReversalPaymentVoucherDetail(id);
    };

    self.InitializePyReversalEPage = function (id) {
        self.ActivePage("ReversalE");
        self.BindReversalPaymentVoucherDetail(id);
        self.BindReverseVoucherDropDownList();
    };

    self.BindCurrentFinancialYear = function () {
        $.get("/Common/GetFinancialYearListAsDataSource", function (data, status) {
            var currentFY = data.Data.find(x => x.IsCurrentFinancialYear == true).FYYearCode;   
            self.VoucherVM().FinancialYear(currentFY);
            jQuery("#FinancialYearDropDownList").data("kendoDropDownList").text(currentFY);
        });
    };

    self.BindFinancialYearDropDownList = function () {
        jQuery("#FinancialYearDropDownList").kendoDropDownList({
            "change": self.FinancialYearChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetFinancialYearListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "FYYearCode",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "FYYearCode",
            "optionLabel": "--select--"
        });
    };

    self.FinancialYearChangeEvent = function (e) {
        if (self.ActivePage() == "Manage") {
            $('#ReversalVoucherKGrid').data('kendoGrid').dataSource.read();
        } 
    };

    self.BindExpenseVoucherDropDownList = function () {
        jQuery("#ExVoucherDropDownList").kendoDropDownList({    
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetDropDownExpenseVoucherAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true,
                "filter": [], "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "VoucherNumber",
            "filter": "contains",
            "dataValueField": "VoucherCode",
            "optionLabel": "---select---",
            "cascadeFrom": "FinancialYearDropDownList",
            "cascadeFromField": "FinancialYearCode"
        });
    };

    self.BindReverseVoucherDropDownList = function () {
        jQuery("#ReVoucherDropDownList").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetDropDownExpenseVoucherAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true,
                "filter": [], "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "VoucherNumber",
            "filter": "contains",
            "dataValueField": "VoucherCode",
            "optionLabel": "---select---",
            "cascadeFrom": "FinancialYear",
            "cascadeFromField": "FinancialYearCode"
        });
    };

    self.BindApproverComboBoxList = function () {
        jQuery("#ApproverDropDownList").kendoComboBox({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetApproverListAsDataSource", "data": self.FilterApproverByApplication } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "FullName",
            "dataValueField": "UserRefId",
            "template": "<label>#=FullName# [#=UserName#]</label>",
            "placeholder": "--select approver--",
            "filter": "contains",
            "height": 290,
            "minLength": 3
        });
    };

    self.BindSanctionOfficerDropDownList = function () {
        jQuery("#SanctionOfficerDropDownList").kendoDropDownList({
            "dataSource": {
                "data": self.SanctionOfficerDropDownList()
            },
            "dataTextField": "Text",
            "height": 290,
            "minLength": 3,
            "dataValueField": "Value"
        });
    };

    self.VoucherVM().ExVoucherCode.subscribe(function (id) {
        if (self.ActivePage() == "Reversal") {
            if (id != undefined && id != "") {
                Common.Ajax('POST', '/Payment/GetPaymentVoucherDetailForReversalByVoucherCode', ko.toJSON({ ExVoucherCode: id }), 'application/json; charset=utf-8', self.PaymentVoucherBindingSuccessResponse);
            } 
        }
    });

    self.BindReversalPaymentVoucherDetail = function (id) {
        if (id != undefined && id != "") {
            Common.Ajax('POST', '/Payment/GetPaymentReversalInfoByVoucherCode', ko.toJSON({ VoucherCode: id }), 'application/json; charset=utf-8', self.PaymentVoucherBindingSuccessResponse);
        }
    };

    self.PaymentVoucherBindingSuccessResponse = function (response) {
        ko.mapping.fromJS(response, {}, self.VoucherVM);
        if (self.ActivePage() == "ReversalE") {
            self.VoucherVM().Narration("");
        }
    };

    self.SavePaymentReversal = function () {
        if ($("#form-container").validationEngine('validate', { validateNonVisibleFields: false })) {
            var flag = true;
            var _FinancialYear = self.VoucherVM().FinancialYear();
            var _ExVoucherDate = self.VoucherVM().ExVoucherDate();
            var _PyVoucherDate = self.VoucherVM().PyVoucherDate();
            if (_FinancialYear == undefined || _FinancialYear == "") {
                alertify.error("Please select financial year.");
                flag = false;
                return false;
            }
            if (_ExVoucherDate != undefined && _ExVoucherDate != '' && _ExVoucherDate != null && typeof (_ExVoucherDate) == 'string') {
                self.VoucherVM().ExVoucherDate(new Date(parseInt(_ExVoucherDate.replace('/Date(', ''))));
            }
            if (_PyVoucherDate != undefined && _PyVoucherDate != '' && _PyVoucherDate != null && typeof (_PyVoucherDate) == 'string') {
                self.VoucherVM().PyVoucherDate(new Date(parseInt(_PyVoucherDate.replace('/Date(', ''))));
            }

            if (flag) {
                self.VoucherVM().ApproverRemarks("APPROVED");
                //self.VoucherVM().Narration(self.VoucherVM().Description());
                if (self.ActivePage() == "ReversalE") {
                    var _reVoucherNo = jQuery("#ReVoucherDropDownList").data("kendoDropDownList").text();
                    self.VoucherVM().ReVoucherNo(_reVoucherNo);
                }

                $.ajax({
                    type: "post",
                    dataType: "Json",
                    url: '/Payment/SavePaymentVoucherReversal',
                    data: ko.toJSON(self.VoucherVM()),
                    contentType: 'application/json; charset=utf-8',
                    success: function (response) {
                        if (response.Message == "SUCCESS") {
                            alertify.success("Payment Reversal Saved Successfully.");
                        }
                    },
                    error: function (textStatus, errorThrown) {
                        alertify.error("Network Error, try again later.").dismissOthers();
                    }
                });
            }
            else {
                alertify.error("Validation Field Missing.");
            }
        }
        else {
            $("#form-container").validationEngine({});
        }
    };

    self.DownloadInvoiceDocument = function () {
        window.location.href = "/Report/DownloadReversalPaymentDetail?voucherCode=" + self.VoucherVM().VoucherCode();
    };
};