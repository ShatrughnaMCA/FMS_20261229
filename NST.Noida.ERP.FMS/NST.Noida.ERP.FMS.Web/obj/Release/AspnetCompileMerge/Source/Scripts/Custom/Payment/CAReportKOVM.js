
var TaxDetailVM = function () {
    var self = this;
    self.Id = ko.observable();
    self.DepartmentId = ko.observable();
    self.DivisionId = ko.observable();
    self.TaxTypeId = ko.observable(139);

    self.Department = ko.observable();
    self.Division = ko.observable();
    self.TaxTypeName = ko.observable("IncomeTax");
    self.PartyCode = ko.observable();
    self.PartyName = ko.observable();
    self.PartyAccountNo = ko.observable();
    self.MobileNo = ko.observable();
    self.GSTNo = ko.observable();
    self.GSTRate = ko.observable();
    self.PAN = ko.observable();
    self.TINNo = ko.observable();
    self.Description = ko.observable();
    self.StateCode = ko.observable();
    self.State = ko.observable();
    self.ExVoucherNo = ko.observable();
    self.PyVoucherNo = ko.observable();
    self.RTGSLockId = ko.observable();
    self.ChequeNo = ko.observable();
    self.Workcode = ko.observable();
    self.WorkcodeDescription = ko.observable();
    self.BankName = ko.observable();
    self.BranchAddress = ko.observable();
    self.BankBranchCode = ko.observable();
    self.BankAccountNo = ko.observable();

    self.GrossAmount = ko.observable();
    self.TaxableAmount = ko.observable();
    self.PaidAmount = ko.observable();
    self.CGSTAmount = ko.observable();
    self.SGSTAmount = ko.observable();
    self.IGSTAmount = ko.observable();
    self.TotalAmount = ko.observable();
    self.TaxAmount = ko.observable();
    self.TDSAmount = ko.observable();

    self.StartDate = ko.observable("2022-01-01");
    self.EndDate = ko.observable(new Date());
    self.ExVoucherDate = ko.observable();
    self.PyVoucherDate = ko.observable();
    self.DispatchDate = ko.observable();
    self.FinancialYearCode = ko.observable("2021-22");
}

var TaxReportVVM = function () {
    var self = this;
    self.TaxReport = ko.observable(new TaxDetailVM());

    self.DepartmentDropDown = ko.observableArray([]);
    self.DivisionDropDown = ko.observableArray([]);
    self.FinancialYearDropDown = ko.observableArray([]);
    //self.DeductedTaxTypeDropDown = ko.observableArray([]);

    //initialize data
    self.InitializeBasicData = function (Id) {
        self.BindFinancialYearDropDown();
        self.BindDivisionDropDown();
        //self.BindDeductedTaxTypeDropDown();
        self.BindPaymentReport();
    }

    self.BindFinancialYearDropDown = function () {
        jQuery("#FinancialYearDropDown").kendoDropDownList({
            "dataBound": self.FinancialYearDropDownListDataBoundEvent,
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
            "dataValueField": "FYYearCode",
            "optionLabel": "--select--"
        });
    };

    self.FinancialYearDropDownListDataBoundEvent = function (e) {
        var _FY = e.sender.dataSource.data().find(x => x.IsCurrentFinancialYear == true);
        self.TaxReport().FinancialYearCode(_FY.FYYearCode);
        //self.PaymentVM().FinancialYearCode(_FY.FYYearCode);
        jQuery("#FinancialYearDropDown").data("kendoDropDownList").value(_FY.FYYearCode);
        //var flag = (_FY != undefined && _FY != null) ? true : false;
        //self.IsCurrentFinancialYear(flag);

        //if (self.ActivePage() == "RTGS") {
        //    self.BindPaymentVouchersForRTGSLock();
        //}
        //if (self.ActivePage() == "ManageRTGS") {
        //    self.ReadRTGSPaymentKendoGrid();
        //}
    }

    self.BindDivisionDropDown = function () {
        jQuery("#DivisionDropDown").kendoDropDownList({
            "change": self.SearchPaymentChecklist,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Report/GetDepartmentsDivisionAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Division",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "DivisionId",
            "optionLabel": "--select--"
        });
    };

    //self.BindDeductedTaxTypeDropDown = function () {
    //    jQuery("#DeductedTaxTypeDropDown").kendoDropDownList({
    //        "change": self.DeductedTaxTypeChangeEvent,
    //        "dataSource": {
    //            "type": "aspnetmvc-ajax",
    //            "transport": { "read": { "url": "/Report/GetTaxDeductionListAsDataSource" } },
    //            "pageSize": 999, "page": 0, "total": 0,
    //            "serverPaging": true, "serverFiltering": true, "filter": [],
    //            "schema": { "data": "Data", "total": "Total" }
    //        },
    //        "dataTextField": "TaxTypeName",
    //        "filter": "contains",
    //        "height": 290,
    //        "minLength": 3,
    //        //"template": "\u003clabel\u003e#: data.PartyName #   \u003c/br\u003e\u003cb\u003e[Party Code - #: data.PartyCode #]\u003c/b\u003e\u003c/label\u003e",
    //        "dataValueField": "TaxTypeId",
    //        "optionLabel": "--select--"//,
    //        //"cascadeFrom": "PartyTypeId",
    //        //"cascadeFromField": "PartyTypeId"
    //    });
    //};

    //self.DeductedTaxTypeChangeEvent = function () {
    //    self.SearchPaymentChecklist();
    //}

    self.SearchPaymentChecklist = function () {
        jQuery("#TaxReportContent").data("kendoGrid").dataSource.read();
    }

    self.BindPaymentReport = function () {
        var dataToSend = ko.toJS(self.TaxReport());
        var grid = jQuery("#TaxReportContent").kendoGrid({
            "columns": [
                { "title": "Division Id", "field": "DivisionId", "hidden": true, "encoded": true, "headerAttributes": { "data-field": "DivisionId", "data-title": "DivisionId" } },
                { "title": "Division", "field": "Division", "encoded": true, "headerAttributes": { "data-field": "Division", "data-title": "Division" } },
                { "title": "Exp Voucher", "field": "ExVoucherNo", "encoded": true, "headerAttributes": { "data-field": "ExVoucherNo", "data-title": "Exp VoucherNo" } },
                { "title": "Voucher Date", "field": "ExVoucherDate", "encoded": true, "type": "date", "format": "{0:dd-MMM-yyyy}"},
                { "title": "Pay Voucher", "field": "PyVoucherNo", "encoded": true, "headerAttributes": { "data-field": "PyVoucherNo", "data-title": "Pay VoucherNo" } },
                { "title": "Payment Date", "field": "PyVoucherDate", "encoded": true, "type": "date", "format": "{0:dd-MMM-yyyy}" },
                { "title": "Gross Amt", "field": "GrossAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "GrossAmount", "data-title": "Amount" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "GrossAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" }  },
                { "title": "Net Payable", "field": "NetPayable", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "NetPayable", "data-title": "Amount" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "NetPayable", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" }  },
                { "title": "Paid Amount", "field": "PaidAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "PaidAmount", "data-title": "Amount" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "PaidAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" }  },
                { "title": "TDS Amount", "field": "TDSAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "TDSAmount", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "TDSAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "PartyCode", "field": "PartyCode", "encoded": true, "headerAttributes": { "data-field": "PartyCode", "data-title": "Pay VoucherNo" } },
                { "title": "Party Name", "field": "PartyName", "encoded": true, "headerAttributes": { "data-field": "PartyName", "data-title": "Pay VoucherNo" } },
                { "title": "Bank", "field": "BankName", "encoded": true, "headerAttributes": { "data-field": "BankName", "data-title": "Bank" } },
                { "title": "Bank Code", "field": "BankBranchCode", "encoded": true, "headerAttributes": { "data-field": "BankBranchCode", "data-title": "Pay VoucherNo" } },
                { "title": "Branch Address", "field": "BranchAddress", "encoded": true, "headerAttributes": { "data-field": "BranchAddress", "data-title": "Pay VoucherNo" } },
                { "title": "AccountNo", "field": "AccountNo", "encoded": true, "headerAttributes": { "data-field": "AccountNo", "data-title": "Pay VoucherNo" } },
                { "title": "Ledger Name", "field": "LedgerName", "encoded": true, "headerAttributes": { "data-field": "LedgerName", "data-title": "Pay VoucherNo" } },
                { "title": "Workcode", "field": "Workcode", "encoded": true, "headerAttributes": { "data-field": "Workcode", "data-title": "Workcode" } },
                { "title": "Workcode Description", "field": "WorkcodeDescription", "encoded": true, "headerAttributes": { "data-field": "WorkcodeDescription", "data-title": "Workcode" } }
            ],
            "toolbar": ["excel"],
            "excel": { "fileName": "PaymentChecklist.xlsx", "filterable": true, "allPages": true, "proxyURL": "https://fms.mynoida.in/Budget/export" },
            "pageable": { "input": true, "buttonCount": 5, pageSizes: [10,50, 100, 500] }, resizable: true,
            "sortable": true, "filterable": true, "scrollable": { "height": "200px" },
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetPaymentReportForCAAsDataSource", "data": dataToSend } },
                "pageSize": 10, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "aggregate": [
                    { "field": "GrossAmount", "aggregate": "sum" },
                    { "field": "NetPayable", "aggregate": "sum" },
                    { "field": "PaidAmount", "aggregate": "sum" },
                    { "field": "TDSAmount", "aggregate": "sum" }//,
                    //{ "field": "PermanentDeduction", "aggregate": "sum" },
                    //{ "field": "WithheldAmount", "aggregate": "sum" },
                    //{ "field": "OtherDeduction", "aggregate": "sum" },
                    //{ "field": "CGSTTDS", "aggregate": "sum" },
                    //{ "field": "SGSTTDS", "aggregate": "sum" },
                    //{ "field": "IGSTTDS", "aggregate": "sum" },
                    //{ "field": "LabourCess", "aggregate": "sum" },
                    //{ "field": "SecurityAmount", "aggregate": "sum" },
                    //{ "field": "PenaltyAmount", "aggregate": "sum" }
                ],
                "schema": {
                    "data": "Data",
                    "total": "Total",
                    "model": {
                        "fields": {
                            "DivisionId": { "type": "number" },
                            "Division": { "type": "string" },
                            "ExVoucherNo": { "type": "string" },
                            "PyVoucherNo": { "type": "string" },
                            "PartyCode": { "type": "string" },
                            "PartyName": { "type": "string" },
                            "Workcode": { "type": "string" },
                            "WorkcodeDescription": { "type": "string" },
                            "PaidAmount": { "type": "number", "defaultValue": null },
                            "TDSAmount": { "type": "number" },
                            "NetPayable": { "type": "number" },
                            "GrossAmount": { "type": "number" },
                            "PermanentDeduction": { "type": "number" },
                            "WithheldAmount": { "type": "number" },
                            "OtherDeduction": { "type": "number" },
                            "CGSTTDS": { "type": "number" },
                            "SGSTTDS": { "type": "number" },
                            "IGSTTDS": { "type": "number" },
                            "LabourCess": { "type": "number" },
                            "SecurityAmount": { "type": "number" },
                            "PenaltyAmount": { "type": "number" },
                            "PyVoucherDate": { "type": "date" },
                            "ExVoucherDate": { "type": "date" }
                        }
                    }
                }
            },
            "dataBound": function () {
                for (var i = 0; i < this.columns.length; i++) {
                    this.autoFitColumn(i);
                }
            }
        }).data("kendoGrid");
    }

    
}