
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

    //self.StartDate = ko.observable("2022-09-01");
    //self.EndDate = ko.observable("2022-09-30");
    var endate = new Date();
    endate.setDate(endate.getDate() - 15);
    self.StartDate = ko.observable(endate);
    self.EndDate = ko.observable(new Date());
    self.ExVoucherDate = ko.observable();
    self.PyVoucherDate = ko.observable();
    self.DispatchDate = ko.observable();
    self.FinancialYearCode = ko.observable("2022-23");
    self.FilterType = ko.observable("ALL");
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

    }

    self.BindFinancialYearDropDown = function () {
        jQuery("#FinancialYearDropDown").kendoDropDownList({
            "change": self.SearchPaymentChecklist,
            "dataBound": self.FinancialYearDropDownDataBoundEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetFinancialYearListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "FinancialYear",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "FinancialYear",
            "optionLabel": "--select--"
        });
    };

    self.FinancialYearDropDownDataBoundEvent = function (e) {
        var FY = e.sender.dataSource.data().find(x => x.IsCurrentFinancialYear == true);
        if (FY != undefined) {
            self.TaxReport().FinancialYearCode(FY.FinancialYear);
            jQuery("#FinancialYearDropDown").data("kendoDropDownList").value(FY.FinancialYear);
        }
    }

    self.BindDivisionDropDown = function () {
        jQuery("#DivisionDropDown").kendoDropDownList({
            //"change": self.SearchPaymentChecklist,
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

    self.DeductedTaxTypeChangeEvent = function () {
        self.SearchPaymentChecklist();
    }

    self.FilterSearchParameter = function () {
        return ko.toJS(self.TaxReport());
    }

    self.SearchPaymentChecklist = function () {
        //var dataToSend = ko.toJS(self.TaxReport());
        var grid = jQuery("#TaxReportContent").kendoGrid({
            "columns": [
                { "title": "Division Id", "field": "DivisionId", "hidden": true, "encoded": true, "headerAttributes": { "data-field": "DivisionId", "data-title": "DivisionId" } },
                { "title": "Division", "field": "Division", "encoded": true, "headerAttributes": { "data-field": "Division", "data-title": "Division" } },
                { "title": "Exp Voucher", "field": "ExVoucherNo", "encoded": true, "headerAttributes": { "data-field": "ExVoucherNo", "data-title": "Exp VoucherNo" } },
                { "title": "Pay Voucher", "field": "PyVoucherNo", "encoded": true, "headerAttributes": { "data-field": "PyVoucherNo", "data-title": "Pay VoucherNo" } },
                { "title": "Payment Date", "field": "PyVoucherDate", "encoded": true, template: "#= kendo.toString(kendo.parseDate(PyVoucherDate, 'yyyy-MM-dd'), 'dd-MM-yyyy') #", "headerAttributes": { "data-field": "PyVoucherNo", "data-title": "Pay VoucherNo" } },
                { "title": "BankCode", "field": "BankBranchCode", "encoded": true, "headerAttributes": { "data-field": "BankBranchCode", "data-title": "BankBranchCode" } },
                { "title": "PartyCode", "field": "PartyCode", "encoded": true, "headerAttributes": { "data-field": "PartyCode", "data-title": "Pay VoucherNo" } },
                { "title": "Party Name", "field": "PartyName", "encoded": true, "headerAttributes": { "data-field": "PartyName", "data-title": "Pay VoucherNo" } },
                { "title": "CBNo", "field": "ContractBondNo", "encoded": true, "template": "<span>#=ContractBondNo#,<br> WorkName: #=ContractWorkName#</span>" },
                { "title": "Bond Amount", "field": "BondAmount", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "field": "BondAmount", "format": "{0:n}", "encoded": true },
                { "title": "Workcode", "field": "Workcode", "encoded": true, "headerAttributes": { "data-field": "Workcode", "data-title": "Workcode" } },
                { "title": "Taxable Amt", "field": "TaxableAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "TaxableAmount", "data-title": "Amount" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "TaxableAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "CGST", "field": "CGSTAmount", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "CGSTAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "SGST", "field": "SGSTAmount", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "SGSTAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "IGST", "field": "IGSTAmount", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "IGSTAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "Gross Amt", "field": "GrossAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "GrossAmount", "data-title": "Amount" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "GrossAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" }  },
                { "title": "TDS", "field": "TDSAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "TDSAmount", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "TDSAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "Labour Cess", "field": "LabourCess", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "LabourCess", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "LabourCess", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "CGST(1%)", "field": "CGSTTDS", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "CGSTTDS", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "CGSTTDS", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "SGST(1%)", "field": "SGSTTDS", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "SGSTTDS", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "SGSTTDS", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "IGST(2%)", "field": "IGSTTDS", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "IGSTTDS", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "IGSTTDS", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "Security", "field": "SecurityAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "SecurityAmount", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "SecurityAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "Withheld Amt", "field": "WithheldAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "WithheldAmount", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "WithheldAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "Pmt Deduction", "field": "PermanentDeduction", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "PermanentDeduction", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "PermanentDeduction", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" }  },
                { "title": "Net Amount", "field": "PaidAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "PaidAmount", "data-title": "Amount" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "PaidAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "PAN", "field": "PAN", "encoded": true, "headerAttributes": { "data-field": "PAN", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" } },
                { "title": "GSTNo", "field": "GSTNo", "encoded": true, "headerAttributes": { "data-field": "GSTNo", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" } },
                //{ "title": "Penalty", "field": "PenaltyAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "PenaltyAmount", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "PenaltyAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" }  },
                //{ "title": "TE Report", "field": "TEReportDeduction", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "TEReportDeduction", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "TEReportDeduction", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                //{ "title": "Workcode", "field": "Workcode", "encoded": true, "headerAttributes": { "data-field": "Workcode", "data-title": "Workcode" } },
                //{ "title": "Workcode Description", "field": "WorkcodeDescription", "encoded": true, "headerAttributes": { "data-field": "WorkcodeDescription", "data-title": "Workcode" } }
            ],
            "toolbar": ["excel"],
            "excel": { "fileName": "PaymentChecklist.xlsx", "filterable": true, "allPages": true, "proxyURL": "https://fms.mynoida.in/Budget/export" },
            "excelExport": self.ExportExcelWithHeading,
            "pageable": { "input": true, "buttonCount": 5, pageSizes: [50, 100, 500] }, resizable: true,
            "sortable": true, "filterable": true, "scrollable": { "height": "200px" },
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Report/GetChecklistReportAsDataSource", "data": self.FilterSearchParameter } },
                "pageSize": 50, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "aggregate": [
                    { "field": "GrossAmount", "aggregate": "sum" },
                    { "field": "TaxableAmount", "aggregate": "sum" },
                    { "field": "CGSTAmount", "aggregate": "sum" },
                    { "field": "SGSTAmount", "aggregate": "sum" },
                    { "field": "IGSTAmount", "aggregate": "sum" },
                    { "field": "PaidAmount", "aggregate": "sum" },
                    { "field": "TDSAmount", "aggregate": "sum" },
                    { "field": "PermanentDeduction", "aggregate": "sum" },
                    { "field": "WithheldAmount", "aggregate": "sum" },
                    { "field": "OtherDeduction", "aggregate": "sum" },
                    { "field": "CGSTTDS", "aggregate": "sum" },
                    { "field": "SGSTTDS", "aggregate": "sum" },
                    { "field": "IGSTTDS", "aggregate": "sum" },
                    { "field": "LabourCess", "aggregate": "sum" },
                    { "field": "SecurityAmount", "aggregate": "sum" },
                    { "field": "PenaltyAmount", "aggregate": "sum" },
                    { "field": "TEReportDeduction", "aggregate": "sum" }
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
                            "BankBranchCode": { "type": "string" },
                            "PartyCode": { "type": "string" },
                            "PartyName": { "type": "string" },
                            "ContractBondNo": { "type": "string" },
                            "Workcode": { "type": "string" },
                            "WorkcodeDescription": { "type": "string" },
                            "PaidAmount": { "type": "number", "defaultValue": null },
                            "TDSAmount": { "type": "number" },
                            "TaxableAmount": { "type": "number" },
                            "CGSTAmount": { "type": "number" },
                            "SGSTAmount": { "type": "number" },
                            "IGSTAmount": { "type": "number" },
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
                            "BondAmount": { "type": "number" },
                            "PyVoucherDate": { "type": "date" }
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

    self.ExportExcelWithHeading = function (e) {
        var flag = $('#DivisionDropDown').val();
        var hname = "All";
        var hnameSubstring = " [ From " + $('#StartDate').val() + " To " + $('#EndDate').val() + " ]";
        if (flag != "" && flag != undefined) {
            hname = $('#DivisionDropDown').data("kendoDropDownList").text() + " Checklist " + hnameSubstring;
        }
        else {
            hname = "All Division Checklist " + hnameSubstring;
        }

        var sheet = e.workbook.sheets[0];
        sheet.frozenRows = 2;
        sheet.mergedCells = ["A1:V1"];
        sheet.name = "Payment Checklist";

        var myHeaders = [{
            value: hname.toUpperCase(),
            textAlign: "center",
            background: "#7a7a7a",
            color: "#ffffff",
            font: "bold",
            fontSize: 16,
            border: 1,
            borderColor: "#000"
        }];

        sheet.rows.splice(0, 0, { cells: myHeaders, type: "header", height: 30 });
    }
}