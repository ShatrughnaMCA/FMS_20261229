var ChequePrototype = function () {
    var self = this;
    self.ID = ko.observable();
    self.ExVoucherCode = ko.observable();
    self.PyVoucherCode = ko.observable();
    self.BankId = ko.observable();
    self.BranchId = ko.observable();
    self.PartyId = ko.observable();
    self.CreatedBy = ko.observable();
    self.ModifiedBy = ko.observable();
    self.PayModeId = ko.observable();
    self.PayForTypeId = ko.observable();
    self.Status = ko.observable();
    self.LedgerId = ko.observable();
    self.RtgsChequeId = ko.observable();
    self.DivisionId = ko.observable();

    self.VoucherNumber = ko.observable();
    self.PyVoucherNo = ko.observable();
    self.ExVoucherNo = ko.observable();
    self.LockID = ko.observable();
    self.PartyCode = ko.observable();
    self.PartyName = ko.observable();
    self.ChequeNumber = ko.observable();
    self.CancelledChequeNo = ko.observable();
    self.Description = ko.observable();
    self.Remarks = ko.observable();
    self.ChequeContent = ko.observable();
    self.AmountInWords = ko.observable();
    self.ApproverI = ko.observable();
    self.ApproverII = ko.observable();
    self.PayMode = ko.observable();
    self.PayForType = ko.observable();
    self.BankName = ko.observable();
    self.BranchName = ko.observable();
    self.FinancialYearCode = ko.observable();
    self.ChequeType = ko.observable();
    self.RequestorNotes = ko.observable();
    self.ApproverNotes = ko.observable();
    self.BankBranchCode = ko.observable();
    self.WorkCode = ko.observable();
    self.WorkCodeDescription = ko.observable();
    self.Division = ko.observable();

    self.ChequeAmount = ko.observable();
    self.PayableAmount = ko.observable();
    self.PaidAmount = ko.observable();
    self.TotalAmount = ko.observable();

    self.ChequeDate = ko.observable();
    self.CancelledChequeDate = ko.observable();
    self.CreatedOn = ko.observable();
    self.ModifiedOn = ko.observable();
    var fdt = new Date();
    var tdt = fdt.setDate(fdt.getDate() - 15);
    //self.FromDate = ko.observable(tdt);
    //self.ToDate = ko.observable(fdt);
  
    self.FromDate = ko.observable("2025-04-01");
    self.ToDate = ko.observable("2025-04-30");
    self.ChequePrintDate = ko.observable();
    self.DispatchDate = ko.observable();
    self.RequestDate = ko.observable();

    self.IsDispatch = ko.observable();
    self.IsChequePrinted = ko.observable();
    self.IsActive = ko.observable();
}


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

    self.StartDate = ko.observable("2021-10-01");
    self.EndDate = ko.observable("2021-10-13");
    self.ExVoucherDate = ko.observable();
    self.PyVoucherDate = ko.observable();
    self.DispatchDate = ko.observable();
}

var TaxReportVVM = function () {
    var self = this;
    self.TaxReport = ko.observable(new ChequePrototype());

    self.DepartmentDropDown = ko.observableArray([]);
    self.DivisionDropDown = ko.observableArray([]);
    self.FinancialYearDropDown = ko.observableArray([]);
    self.BankDropDown = ko.observableArray([]);

    //initialize data
    self.InitializeBasicData = function (Id) {
        self.BindFinancialYearDropDown();
        self.BindDivisionDropDown();
        self.BindBankDropDown();

    }

    self.FinancialYearDataBoundEvent = function (e) {
        var fy = e.sender.dataSource.data().find(x => x.IsCurrentFinancialYear == true);
        if (fy != null && fy != undefined) {
            //self.TaxReport().FinancialYearId(fy.FinancialYearId);
            self.TaxReport().FinancialYearCode(fy.FinancialYear);
        }
    }

    self.BindFinancialYearDropDown = function () {
        jQuery("#FinancialYearDropDown").kendoDropDownList({
            //"change": self.SearchPaymentChecklist,
            "dataBound": self.FinancialYearDataBoundEvent,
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

    self.BindBankDropDown = function () {
        jQuery("#BankDropDown").kendoDropDownList({
            //"change": self.DeductedTaxTypeChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetBankListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "BankName",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            //"template": "\u003clabel\u003e#: data.PartyName #   \u003c/br\u003e\u003cb\u003e[Party Code - #: data.PartyCode #]\u003c/b\u003e\u003c/label\u003e",
            "dataValueField": "BankId",
            "optionLabel": "--select--"//,
            //"cascadeFrom": "PartyTypeId",
            //"cascadeFromField": "PartyTypeId"
        });
    };

    self.DownloadChequeList = function () {
        window.location.href = "/Report/DownloadChequeListPDFReport?fycode=" + self.TaxReport().FinancialYearCode() + "&bankId=" + self.TaxReport().BankId() + "&divisionId=" + self.TaxReport().DivisionId() + "&sdate=" + self.TaxReport().FromDate().toJSON() + "&edate=" + self.TaxReport().ToDate().toJSON();// + "&edate=2022-09-21"; 
    }

    self.DeductedTaxTypeChangeEvent = function () {
        self.SearchPaymentChecklist();
    }

    self.SearchCheckListParameter = function () {
        return ko.toJS(self.TaxReport());
        //return self.TaxReport();
    }

    self.SearchPaymentChecklist = function () {
        //var dataToSend = ko.toJS(self.TaxReport());
        var grid = jQuery("#TaxReportContent").kendoGrid({
            "columns": [
                { "title": "ID", "field": "ID", "hidden": true, "encoded": true },
                { "title": "Select", "field": "ID", "encoded": true, "selectable": "true", "template": "<input class='k-checkbox' 'type'='checkbox' />" },
                { "title": "Cheque No", "field": "ChequeNumber", "encoded": true },
                { "title": "Exp Voucher", "field": "ExVoucherNo", "encoded": true, "headerAttributes": { "data-field": "ExVoucherNo", "data-title": "Exp VoucherNo" } },
                { "title": "Pay Voucher", "field": "PyVoucherNo", "encoded": true, "headerAttributes": { "data-field": "PyVoucherNo", "data-title": "Pay VoucherNo" } },
                { "title": "Payment Date", "field": "PyVoucherDate", "encoded": true, template: "#= kendo.toString(kendo.parseDate(PyVoucherDate, 'yyyy-MM-dd'), 'dd-MM-yyyy') #" },
                { "title": "Cheque Date", "field": "ChequeDate", "encoded": true, template: "#= kendo.toString(kendo.parseDate(ChequeDate, 'yyyy-MM-dd'), 'dd-MM-yyyy') #" },
                { "title": "Division", "field": "Division", "encoded": true },
                { "title": "Amount", "field": "ChequeAmount", "encoded": true, "format": "{0:c0}", "headerAttributes": { "data-field": "ChequeAmount", "data-title": "Amount" }, attributes: { style: "text-align: right;" } },
                { "title": "Bank Code", "field": "BankBranchCode", "encoded": true, "headerAttributes": { "data-field": "BankBranchCode", "data-title": "Bank Code" } },
                { "title": "Bank Name", "field": "BankName", "encoded": true, "headerAttributes": { "data-field": "BankName", "data-title": "Bank Name" } },
                { "title": "PartyCode", "field": "PartyCode", "encoded": true, "headerAttributes": { "data-field": "PartyCode", "data-title": "Pay VoucherNo" } },
                { "title": "Party Name", "field": "PartyName", "encoded": true, "headerAttributes": { "data-field": "PartyName", "data-title": "Pay VoucherNo" } },
                { "title": "Workcode", "field": "WorkCode", "encoded": true, "headerAttributes": { "data-field": "Workcode", "data-title": "Workcode" } },
                { "title": "Workcode Description", "field": "WorkCodeDescription", "encoded": true, "headerAttributes": { "data-field": "WorkCodeDescription", "data-title": "Workcode" } },
                { "title": "I Auth", "field": "ApproverI", "encoded": true, "headerAttributes": { "data-field": "ApproverI", "data-title": "ApproverI" } },
                { "title": "II Auth", "field": "ApproverII", "encoded": true, "headerAttributes": { "data-field": "ApproverII", "data-title": "ApproverII" } },
                { "title": "Remarks", "field": "ApproverNotes", "encoded": true, "headerAttributes": { "data-field": "ApproverNotes", "data-title": "Workcode" } }
            ],
            "toolbar": ["excel"],
            "excel": { "fileName": "PaidChequelist.xlsx", "filterable": true, "allPages": true },
            "excelExport": self.ExportExcelWithHeaderTemplate,
            "pageable": { "input": true, "buttonCount": 5, pageSizes: [10, 50, 100, 500] }, resizable: true,
            "sortable": true, "filterable": true, "scrollable": { "height": "200px" },
            "selectable": "multiple, row",
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Report/GetDispatchedChequeListAsDataSource", "data": self.SearchCheckListParameter } },
                "pageSize": 10, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": {
                    "data": "Data",
                    "total": "Total",
                    "model": {
                        "fields": {
                            "DivisionId": { "type": "number" },
                            "ChequeNumber": { "type": "string" },
                            "Division": { "type": "string" },
                            "ExVoucherNo": { "type": "string" },
                            "PyVoucherNo": { "type": "string" },
                            "BankBranchCode": { "type": "string" },
                            "BankName": { "type": "string" },
                            "PartyCode": { "type": "string" },
                            "PartyName": { "type": "string" },
                            "Workcode": { "type": "string" },
                            "WorkcodeDescription": { "type": "string" },
                            "ApproverI": { "type": "string" },
                            "ApproverII": { "type": "string" },
                            "ApproverNotes": { "type": "string" },
                            "ChequeAmount": { "type": "number", "defaultValue": null },
                            "ChequeDate": { "type": "date" }
                        }
                    }
                }
            },
            "dataBound": function (e) {
                for (var i = 0; i < this.columns.length; i++) {
                    this.autoFitColumn(i);
                }
                $(".checkbox").bind("click", function (e) {
                    e.stopPropagation();
                    $(e.target).closest("tr").toggleClass("k-selected");
                });
                var rows = e.sender.element.find("tr");
                rows.each(function (e) {
                    $(this).children().first().on("click", onFirstTDClick);
                });
            },
            "change": function (e) {
                $('tr').find('[type=checkbox]').prop('checked', false);
                $('tr.k-selected').find('[type=checkbox]').prop('checked', true);
            }
        }).data("kendoGrid");
    };

    function onFirstTDClick(e) {
        e.stopPropagation();
        var tr = $(e.target).closest("tr");

        tr.find('[type=checkbox]').prop('checked', !tr.hasClass("k-selected"));
        tr.toggleClass("k-selected");
    };

    self.ExportExcelWithHeaderTemplate = function (e) {
        //var ttn = self.TaxReport().TaxTypeName();
        var hname = "Cheque List";
        var hnameSubstring = " [ From " + $('#StartDate').val() + " To " + $('#EndDate').val() + " ]";
        var tcolnanme = "TDS";

        //if (ttn == "Deduction") {
        //    hname = $('#DivisionDropDown').data("kendoDropDownList").text() + hnameSubstring;
        //    tcolnanme = $('#DeductedTaxTypeDropDown').data("kendoDropDownList").text();
        //}
        //else {
        //    hname = "Income Tax Report" + hnameSubstring;
        //    tcolnanme = "TDS";
        //}

        hname = "Cheque List Report: " + $('#DivisionDropDown').data("kendoDropDownList").text() + hnameSubstring;

        var data = e.data;
        var gridColumns = e.sender.columns;
        var sheet = e.workbook.sheets[0];

        var sheet = e.workbook.sheets[0];
        sheet.frozenRows = 2;
        sheet.mergedCells = ["A1:O1"];
        sheet.name = "Cheque Report";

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