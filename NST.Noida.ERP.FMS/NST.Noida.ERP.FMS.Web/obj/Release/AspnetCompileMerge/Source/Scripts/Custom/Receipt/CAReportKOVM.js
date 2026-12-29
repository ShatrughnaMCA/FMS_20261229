var ReceiptPrototype = function () {
    var self = this;
    self.BankId = ko.observable();
    self.BankCode = ko.observable();
    self.SourceReferenceNo = ko.observable();
    self.VoucherNo = ko.observable();
    self.VoucherDate = ko.observable();
    self.DepositeDate = ko.observable("2022-01-28");
    self.PaymentReceivedViaTypeId = ko.observable();
    self.Description = ko.observable();
    self.ChallanNo = ko.observable();
    self.ChallanAmount = ko.observable();
    self.DepartmentId = ko.observable();
    self.PartyId = ko.observable();
    self.DepositorName = ko.observable();
    self.RecieptType = ko.observable();
    self.Sector = ko.observable();
    self.Block = ko.observable();
    self.PlotNo = ko.observable();
    self.RegistrationId = ko.observable();
    self.GSTNo = ko.observable();
    self.ApplicantName = ko.observable();
    self.Address = ko.observable();
    self.HeadDetailVMs = ko.observableArray([]);
    self.SourceTypeId = ko.observable("2");
    self.SearchResult = ko.observable(false);

    //self.StartDate = ko.observable(new Date());
    self.StartDate = ko.observable("2022-09-01");
    self.EndDate = ko.observable("2022-09-15");
    self.FinancialYearId = ko.observable(4);
    self.PaymentReceiveTypeId = ko.observable();
};

var ReceiptVVM = function () {
    var self = this;
    self.Receipt = ko.observable(new ReceiptPrototype());
    self.BankDropDownList = ko.observableArray([]);
    self.BankBranchDropDownList = ko.observableArray([]);
    self.DepartmentDropDownList = ko.observableArray([]);
    
    self.BankBranchMaster = new Array();

    self.InitializeBasicData = function () {
        self.BindFinancialYearDropDown();
        self.BindDepartmentDropDownList();
        self.BindBankDropDownList();
        self.BindBankBranchDropDownList();
        self.BindPartyComboBoxDropDown();
        self.BindPaymentModeDropDown();

        //jQuery("#EndDate").kendoDatePicker({
        //    "format": "dd-MM-yyyy",
        //    "min": new Date(1900, 0, 1, 0, 0, 0, 0),
        //    "max": new Date(2099, 11, 31, 0, 0, 0, 0)
        //});

        self.BindReceiptReportData();

    };

    self.BindFinancialYearDropDown = function () {
        jQuery("#FinancialYearDropDown").kendoDropDownList({
            "change": self.SearchPaymentChecklist,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetFinanialYearListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "FYYearCode",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "Id",
            "optionLabel": "--select--"
        });
    };

    self.BindDepartmentDropDownList = function () {
        jQuery("#DepartmentId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {"read": {"url": "/Common/GetDepartmentListAsDataSource"}},
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Department", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindBankDropDownList = function () {
        jQuery("#BankId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetBankListAsDataSource", } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "BankName", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    }

    self.BindBankBranchDropDownList = function () {
        jQuery("#BranchId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetBanksBranchListAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "BranchName", "dataValueField": "BanksBranchCode", "filter": "contains", "optionLabel": "---select---",
            "cascadeFrom": "BankId", "cascadeFromField": "BankId"
        });
    }

    self.BindPaymentModeDropDown = function () {
        jQuery("#PaymentModeList").kendoDropDownList({
            //"select": onSelect,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": { "url": "/Common/GetDropDownListByTypeAsDataSource", "data": {"FilterType": "Configuration", "Type": "ModeOfPayment"} } },
                "pageSize": 80, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            //"virtual": { "valueMapper": valueMapper, "itemHeight": 26 },
            //"template": "#= PartyName #",
            "dataValueField": "Id",
            "optionLabel": "--Select--"
        });
    }

    self.BindPartyComboBoxDropDown = function () {
        jQuery("#PartyNameList").kendoComboBox({
            //"select": onSelect,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Receipt/GetReceiptPartyDetails" } },
                "pageSize": 80, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "PartyName",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "template": "#= PartyName #",
            "dataValueField": "PartyId",
            "placeholder": "Select Party"
        });
    }

    self.CancelData = function () {
        window.location.href = "/Receipt/Landing";
    }

    self.DownloadExcel = function () {
        alert(self.Receipt().StartDate());
        alert(self.Receipt().EndDate());
        var _sdte = new Date(self.Receipt().StartDate());
        var _edte = new Date(_rvm.Receipt().EndDate());
        //window.location.href = "/Report/DownloadReceiptDetailReportForCAAsExcel?startDate=" + self.Receipt().StartDate() + "&endDate=" + self.Receipt().EndDate();
        window.location.href = "/Report/DownloadReceiptDetailReportForCAAsExcel?startdate=" + $('#StartDate').val() + "&edate=" + $('#EndDate').val();
    }

    self.SearchReceiptData = function () {
        $('#ReceiptKendoGrid').data('kendoGrid').dataSource.read();
    }

    self.ReceiptKendoGridBindingEvent = function () {
        for (var i = 0; i < this.columns.length; i++) {
            this.autoFitColumn(i);
        }
    }

    self.FilterReceiptKendoGridSearchParameter = function () {
        return ko.toJS(self.Receipt());
    }

    self.BindReceiptReportData = function () {
        jQuery("#ReceiptKendoGrid").kendoGrid({
            "dataBinding": self.ReceiptKendoGridBindingEvent,
            "columns": [
                { "title": "Receipt Id", "headerAttributes": { "data-field": "ReceiptIncomeId", "data-title": "Receipt Id" }, "hidden": true, "field": "ReceiptIncomeId", "encoded": true },
                { "title": "Receipt Voucher Number", "headerAttributes": { "data-field": "VoucherNo", "data-title": "Receipt Voucher Number" }, "field": "VoucherNo", "encoded": true },
                { "title": "Challan No", "headerAttributes": { "data-field": "ChallanNo", "data-title": "Challan No" }, "field": "ChallanNo", "encoded": true },
                { "title": "Department", "headerAttributes": { "data-field": "DepartmentName", "data-title": "Department" }, "field": "DepartmentName", "encoded": true },
                { "title": "Challan Amount", "attributes": { "style": "text-align:right; " }, "headerAttributes": { "data-field": "ChallanAmount", "data-title": "Amount(₹)" }, "field": "ChallanAmount", "format": "{0:n}", "encoded": true },
                { "title": "Receipt Head", "headerAttributes": { "data-field": "ReceiptSubHead", "data-title": "Receipt Head" }, "field": "ReceiptSubHead", "encoded": true },
                { "title": "Taxable Amount", "attributes": { "style": "text-align:right; " }, "headerAttributes": { "data-field": "TaxableAmount", "data-title": "Amount(₹)" }, "field": "TaxableAmount", "format": "{0:n}", "encoded": true },
                { "title": "CGST Amount", "attributes": { "style": "text-align:right; " }, "headerAttributes": { "data-field": "CGSTPayableAmount", "data-title": "Amount(₹)" }, "field": "CGSTPayableAmount", "format": "{0:n}", "encoded": true },
                { "title": "SGST Amount", "attributes": { "style": "text-align:right; " }, "headerAttributes": { "data-field": "SGSTPayableAmount", "data-title": "Amount(₹)" }, "field": "SGSTPayableAmount", "format": "{0:n}", "encoded": true },
                { "title": "IGST Amount", "attributes": { "style": "text-align:right; " }, "headerAttributes": { "data-field": "IGSTPayableAmount", "data-title": "Amount(₹)" }, "field": "IGSTPayableAmount", "format": "{0:n}", "encoded": true },
                { "title": "Entry Date", "headerAttributes": { "data-field": "VoucherDate", "data-title": "Entry Date" }, "field": "VoucherDate", "format": "{0:dd-MM-yyyy}", "encoded": true },
                { "title": "Deposit Date", "headerAttributes": { "data-field": "DepositeDate", "data-title": "Deposit Date" }, "field": "DepositeDate", "format": "{0:dd-MM-yyyy}", "encoded": true },
                { "title": "Clearence Date", "headerAttributes": { "data-field": "ClearanceDate", "data-title": "Clearence Date" }, "field": "ClearanceDate", "format": "{0:dd-MM-yyyy}", "encoded": true },
                { "title": "Depositor", "headerAttributes": { "data-field": "DepositorName", "data-title": "Depositor" }, "field": "DepositorName", "encoded": true },
                { "title": "Applicant", "headerAttributes": { "data-field": "ApplicantName", "data-title": "Applicant" }, "field": "ApplicantName", "encoded": true },
                { "title": "Applicant Address", "headerAttributes": { "data-field": "ApplicantAddress", "data-title": "Applicant Address" }, "field": "ApplicantAddress", "encoded": true },
                { "title": "Sector", "headerAttributes": { "data-field": "SectorName", "data-title": "Sector" }, "field": "SectorName", "encoded": true },
                { "title": "Block", "headerAttributes": { "data-field": "BlockName", "data-title": "Block" }, "field": "BlockName", "encoded": true },
                { "title": "Plot No", "headerAttributes": { "data-field": "PlotName", "data-title": "Plot No" }, "field": "PlotName", "encoded": true },
                { "title": "Property No", "headerAttributes": { "data-field": "PropertyNo", "data-title": "Property No" }, "field": "PropertyNo", "encoded": true },
                { "title": "Registration Id", "headerAttributes": { "data-field": "RegId", "data-title": "Registration Id" }, "field": "RegId", "encoded": true },
                { "title": "Bank Code", "headerAttributes": { "data-field": "BankCode", "data-title": "Bank Code" }, "field": "BankCode", "encoded": true },
                { "title": "Bank Name", "headerAttributes": { "data-field": "BankName", "data-title": "Bank Name" }, "field": "BankName", "encoded": true },
                { "title": "Branch Address", "headerAttributes": { "data-field": "BranchAddress", "data-title": "Branch Address" }, "field": "BranchAddress", "encoded": true },
                { "title": "Account No", "headerAttributes": { "data-field": "AccountNo", "data-title": "Account No" }, "field": "AccountNo", "encoded": true },
                { "title": "Payment Mode", "headerAttributes": { "data-field": "PaymentReceivedType", "data-title": "Payment Mode" }, "field": "PaymentReceivedType", "encoded": true },
                { "title": "Pay Ref No", "headerAttributes": { "data-field": "SourceReferenceNo", "data-title": "Pay Ref No" }, "field": "SourceReferenceNo", "encoded": true },
                { "title": "GST No", "headerAttributes": { "data-field": "GSTNo", "data-title": "GST No" }, "field": "GSTNo", "encoded": true },
                { "title": "Status", "headerAttributes": { "data-field": "IsEditable", "data-title": "Status" }, "template": "#if(IsEditable){#\u003cspan\u003eActive\u003c/span\u003e#}else{#\u003cspan\u003eCancelled\u003c/span\u003e#}#", "field": "IsEditable", "encoded": true },
                { "title": "Action", "headerAttributes": { "data-field": "ReceiptIncomeId", "data-title": "Action" }, "width": "110px", "template": "#if(IsEditable){#\u003ca href=\u0027/Receipt/History/${ReceiptIncomeId}\u0027\u003eView\u003c/a\u003e#}#", "field": "ReceiptIncomeId", "filterable": false, "encoded": true }
            ],
            "pageable": { "input": true, "refresh": true, "pageSizes": [10, 50, 100, 500], "buttonCount": 5 },
            "sortable": true, "filterable": true,
            "excel": { "fileName": "ReceiptList.xlsx", "allPages": true, "filterable": true },
            "resizable": true, "scrollable": { "height": "200px" },
            "toolbar": ["excel"],
            //"toolbar": { "command": [{ "name": null, "attr": " type=\"button\"", "buttonType": "ImageAndText", "text": "Export to Excel" }] },
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": (function () { if (kendo.data.transports['aspnetmvc-ajax']) { return 'aspnetmvc-ajax'; } else { throw new Error('The kendo.aspnetmvc.min.js script is not included.'); } })(),
                "transport": { "read": { "url": "/Receipt/GetReceiptIncomeReportForCAAsDataSource", "data": self.FilterReceiptKendoGridSearchParameter }, "prefix": "" },
                "pageSize": 10, "page": 1, "total": 0,
                "serverPaging": true, "serverSorting": true, "serverFiltering": true, "serverGrouping": true, "serverAggregates": true, "filter": [],
                "schema": {
                    "data": "Data", "total": "Total", "errors": "Errors",
                    "model": {
                        "id": "ReceiptIncomeId",
                        "fields": {
                            "Id": { "type": "number", "defaultValue": null },
                            "ReceiptId": { "type": "number", "defaultValue": null },
                            "SourceTypeId": { "type": "number", "defaultValue": null },
                            "ReceiptIncomeId": { "type": "number", "defaultValue": null },
                            "BankId": { "type": "number", "defaultValue": null }, "BranchId": { "type": "number", "defaultValue": null },
                            "DepartmentId": { "type": "number", "defaultValue": null }, "PaymentReceivedViaTypeId": { "type": "number", "defaultValue": null },
                            "SectorId": { "type": "number", "defaultValue": null }, "BlockId": { "type": "number", "defaultValue": null },
                            "FinancialYearId": { "type": "number", "defaultValue": null }, "RegId": { "type": "number", "defaultValue": null },
                            "PlotNoId": { "type": "number", "defaultValue": null }, "ModifiedBy": { "type": "number", "defaultValue": null },
                            "LedgerId": { "type": "number", "defaultValue": null }, "PaymentReceiveTypeId": { "type": "number", "defaultValue": null },
                            "CreatedBy": { "type": "number", "defaultValue": null }, "OldReceiptId": { "type": "number", "defaultValue": null },
                            "DepositHeadId": { "type": "number", "defaultValue": null }, "SubDepositHeadId": { "type": "number", "defaultValue": null },
                            "ItemSlno": { "type": "number", "defaultValue": null }, "ReceiptHeadId": { "type": "number", "defaultValue": null },
                            "ReceiptSubheadId": { "type": "number", "defaultValue": null }, "SourceReferenceNo": { "type": "string" },
                            "VoucherNo": { "type": "string" }, "BankCode": { "type": "string" }, "BankName": { "type": "string" },
                            "BranchAddress": { "type": "string" }, "IFSC": { "type": "string" }, "AccountNo": { "type": "string" }, "Description": { "type": "string" },
                            "ChallanNo": { "type": "string" }, "DepartmentName": { "type": "string" }, "DepositorName": { "type": "string" }, "SectorName": { "type": "string" },
                            "BlockName": { "type": "string" }, "PlotName": { "type": "string" }, "GSTNo": { "type": "string" }, "ApplicantName": { "type": "string" },
                            "ApplicantAddress": { "type": "string" }, "TypeInfo": { "type": "string" }, "TypeDesc": { "type": "string" }, "PIMSReceiptStatus": { "type": "string" },
                            "FinancialYearCode": { "type": "string" }, "PaymentReceivedType": { "type": "string" }, "ReceiptHead": { "type": "string" },
                            "ReceiptSubHead": { "type": "string" }, "PropertyNo": { "type": "string" }, "IsYearClosed": { "type": "boolean", "defaultValue": null },
                            "IsEditable": { "type": "boolean", "defaultValue": null }, "IsActive": { "type": "boolean", "defaultValue": null },
                            "ChallanAmount": { "type": "number", "defaultValue": null }, "TaxableAmount": { "type": "number", "defaultValue": null },
                            "CGSTPayableAmount": { "type": "number", "defaultValue": null }, "SGSTPayableAmount": { "type": "number", "defaultValue": null },
                            "IGSTPayableAmount": { "type": "number", "defaultValue": null }, "VoucherDate": { "type": "date", "defaultValue": null },
                            "DepositeDate": { "type": "date", "defaultValue": null }, "CreatedOn": { "type": "date", "defaultValue": null },
                            "ModifiedOn": { "type": "date", "defaultValue": null }, "ClearanceDate": { "type": "date", "defaultValue": null },
                            "StartDate": { "type": "date", "defaultValue": null },
                            "EndDate": { "type": "date", "defaultValue": null }
                        }
                    }
                }
            },
            "dataBound": function () {
                for (var i = 0; i < this.columns.length; i++) {
                    this.autoFitColumn(i);
                }
            }
        });
    }

}