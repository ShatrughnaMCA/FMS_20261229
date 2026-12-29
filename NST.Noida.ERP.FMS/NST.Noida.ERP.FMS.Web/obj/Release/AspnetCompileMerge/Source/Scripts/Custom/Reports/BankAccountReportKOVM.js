var SearchPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.DepartmentId = ko.observable();
    self.DivisionId = ko.observable();
    self.Department = ko.observable();
    self.Division = ko.observable();
    self.BankId = ko.observable();
    self.BankName = ko.observable();
    self.BranchId = ko.observable();
    self.BranchAddress = ko.observable();
    self.BankBranchCode = ko.observable();
    self.BankAccountNo = ko.observable();
    self.StartDate = ko.observable("01-Apr-2022");
    self.EndDate = ko.observable("30-Apr-2022");
}

var TaxReportVVM = function () {
    var self = this;
    self.TaxReport = ko.observable(new SearchPrototype());

    self.DepartmentDropDown = ko.observableArray([]);
    self.DivisionDropDown = ko.observableArray([]);
    self.FinancialYearDropDown = ko.observableArray([]);
    self.DeductedTaxTypeDropDown = ko.observableArray([]);

    self.TaxTypeDropDown = ko.observableArray([
        { Text: "Income Tax", Value: "IncomeTax" },
        { Text: "Land", Value: "Land" },
        { Text: "Deduction", Value: "Deduction" }
    ]);

    //initialize data
    self.InitializeBasicData = function (Id) {
        //self.BindFinancialYearDropDown();
        self.BindBankDropDown();
        self.GetDeductedTaxByType();
    }

    self.BindFinancialYearDropDown = function () {
        jQuery("#FinancialYearDropDown").kendoDropDownList({
            "change": self.SearchDeductedTaxByType,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetFinancialYearListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "FinancialYearCode",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "FinancialYearCode",
            "optionLabel": "--select--"
        });
    };

    self.BindBankDropDown = function () {
        jQuery("#BankDropDown").kendoDropDownList({
            "change": self.SearchDeductedTaxByType,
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
            "dataValueField": "BankId",
            "optionLabel": "--select--"
        });
    };
    
    self.RedirectBudgetById = function (divisionId, taxtypeid, fycode) {
        var url = "/Report/TaxDeductionDetail";
        if (divisionId == 1062) {
            url = "/Report/LandPaymentDetail"
        }
        var taxheadname = "";
        if (self.TaxReport().TaxTypeName() == "Deduction") {
            var tid = self.TaxReport().TaxTypeId();
            taxheadname = jQuery("#DeductedTaxTypeDropDown").data("kendoDropDownList").dataSource._data.find(x => x.TaxTypeId == tid).TaxTypeName;
        }
        else {
            taxheadname = self.TaxReport().TaxTypeName();
        }
        window.location.href = url + "?divisionId=" + divisionId + "&taxTypeId=" + taxtypeid + "&fycode=" + fycode + "&taxType=" + self.TaxReport().TaxTypeName() + "&startDate=" + self.TaxReport().StartDate() + "&endDate=" + self.TaxReport().EndDate() + "&taxheadname=" + taxheadname;
    }

    self.SearchDeductedTaxByType = function () {
        jQuery("#BankAccountReportContent").data("kendoGrid").dataSource.read();
    }

    self.FilterSearchParameter = function () {
        return ko.toJS(self.TaxReport());
        //return { StartDate: '2022-04-01', EndDate: '2022-04-30' };
    }

    self.GetDeductedTaxByType = function () {
        var grid = jQuery("#BankAccountReportContent").kendoGrid({
            "columns": [
                { "title": "FY Code", "field": "BankId", "hidden": true, "encoded": true },
                { "title": "Bank Name", "field": "BankName",  "encoded": true },
                { "title": "Branch Address", "field": "BranchName", "encoded": true, "headerAttributes": { "data-field": "BranchName", "data-title": "BranchName" } },
                { "title": "Account No", "field": "AccountNo", "encoded": true, "headerAttributes": { "data-field": "AccountNo", "data-title": "AccountNo" } },
                //{ "title": "Opening Balance", "field": "CapitalAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "CapitalAmount", "data-title": "Amount", style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "aggregates": ["sum"], "footerAttributes": { style: "text-align: right;" } },
                { "title": "Opening Balance", "field": "OpeningBalance", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "OpeningBalance", "data-title": "Opening Balance", style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "aggregates": ["sum"], "footerAttributes": { style: "text-align: right;" } },
                { "title": "Debit Amount", "field": "DebitAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "DebitAmount", "data-title": "DebitAmount", style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "aggregates": ["sum"], "footerAttributes": { style: "text-align: right;" } },
                { "title": "Credit Amount", "field": "CreditAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "CreditAmount", "data-title": "Credit Amount", style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "aggregates": ["sum"], "footerAttributes": { style: "text-align: right;" } },
                { "title": "Closing Balance", "field": "ClosingBalance", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "ClosingBalance", "data-title": "Balance Amount", style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "aggregates": ["sum"], "footerAttributes": { style: "text-align: right;" } },
                //{
                //    command: [{
                //        name: "view",
                //        // for click to work when there is template, add class "k-grid-[command.name]" to some element, otherwise the click handler will not be triggered
                //        template: "<a href='' class='lbl-view k-grid-view'><span class='k-icon k-i-preview k-i-eye k-icon-24 k-i-view'></span>View Payment</a>",
                //        click(e) {
                //            //kendo.alert("kendo alert!");
                //            // prevent page scroll position change
                //            e.preventDefault();
                //            // e.target is the DOM element representing the button
                //            var tr = $(e.target).closest("tr"); // get the current table row (tr)
                //            // get the data bound to the current table row
                //            var data = this.dataItem(tr);
                //            //console.log("Details for: " + data.Id);
                //            //self.RedirectBudgetById(data.DepartmentId, data.DeptConfigId, fyid);
                //            self.RedirectBudgetById(data.DivisionId, data.TaxTypeId, data.FinancialYearCode);
                //        }
                //    }],
                //    width: "150px"
                //}
            ],
            //"toolbar": ["excel"],
            //"excel": { "fileName": "TaxReport.xlsx", "filterable": true, "allPages": true },
            //"excelExport": self.ExportTaxGridWithTemplatesContent,
            "pageable": { "input": true, "buttonCount": 5, pageSizes: [50, 100, 500] }, resizable: true,
            "sortable": true, "filterable": true, "scrollable": { "height": "200px" },
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Report/GetUSPBankAccountBalanceReportAsDataSource", "data": self.FilterSearchParameter } },
                "pageSize": 50, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                //"group": [{ "field": "BankName" }],
                "aggregate": [
                    { "field": "OpeningBalance", "aggregate": "sum" },
                    //{ "field": "CapitalAmount", "aggregate": "sum" },
                    { "field": "DebitAmount", "aggregate": "sum" },
                    { "field": "CreditAmount", "aggregate": "sum" },
                    { "field": "ClosingBalance", "aggregate": "sum" }
                ],
                "schema": {
                    "data": "Data",
                    "total": "Total",
                    "model": {
                        "fields": {
                            "BankId": { "type": "number" },
                            "BranchId": { "type": "number" },
                            "BankName": { "type": "string" },
                            "BranchName": { "type": "string" },
                            "CapitalAmount": { "type": "number", "defaultValue": null },
                            "DebitAmount": { "type": "number", "defaultValue": null },
                            "CreditAmount": { "type": "number" },
                            "BalanceAmount": { "type": "number" }
                        }
                    }
                }
            }
        }).data("kendoGrid");
    }

    self.ExportExcelWithHeading = function (e) {
        var ttn = self.TaxReport().TaxTypeName();
        var hname = "Income Tax";
        var tcolnanme = "TDS";
        if (ttn == "Deduction") {
            hname = $('#DeductedTaxTypeDropDown').data("kendoDropDownList").text() + " Deduction Report";
            tcolnanme = $('#DeductedTaxTypeDropDown').data("kendoDropDownList").text();
        }
        else {
            hname = "Income Tax Report";
            tcolnanme = "TDS";
        }

        var sheet = e.workbook.sheets[0];
        sheet.frozenRows = 2;
        sheet.mergedCells = ["A1:G1"];
        sheet.name = "Tax Report";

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

   
    self.ExportTaxGridWithTemplatesContent = function (e) {
        var ttn = self.TaxReport().TaxTypeName();
        var hname = "Income Tax";
        //var hnameSubstring = " [ From " + $('#StartDate').data("kendoDatePicker")._oldText + " To " + $('#EndDate').data("kendoDatePicker")._oldText + " ]";
        var hnameSubstring = " [ From " + $('#StartDate').val() + " To " + $('#EndDate').val() + " ]";
        var tcolnanme = "TDS";

        if (ttn == "Deduction") {
            hname = $('#DeductedTaxTypeDropDown').data("kendoDropDownList").text() + hnameSubstring;
            tcolnanme = $('#DeductedTaxTypeDropDown').data("kendoDropDownList").text();
        }
        else {
            hname = ((self.TaxReport().TaxTypeName() == "TaxSummary" || self.TaxReport().TaxTypeName() == "TaxSummaryII") ? "Tax Summary Report" : "Income Tax Report")  + hnameSubstring;
            tcolnanme = "TDS";
        }

        var data = e.data;
        var gridColumns = e.sender.columns;
        var sheet = e.workbook.sheets[0];

        var sheet = e.workbook.sheets[0];
        sheet.frozenRows = 2;
        sheet.mergedCells = (self.TaxReport().TaxTypeName() == "TaxSummary" || self.TaxReport().TaxTypeName() == "TaxSummaryII") ? ["A1:G1"] : ["A1:D1"];
        sheet.name = "Tax Report";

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

        //sheet.rows.splice(0, 0, { cells: myHeaders, type: "header", height: 20 });
        sheet.rows.splice(0, 0, { cells: myHeaders, type: "header", height: 30 });

        var visibleGridColumns = [];
        var columnTemplates = [];
        var dataItem;
        // Create element to generate templates in.
        var elem = document.createElement('div');

        // Get a list of visible columns
        for (var i = 0; i < gridColumns.length; i++) {
            if (!gridColumns[i].hidden) {
                visibleGridColumns.push(gridColumns[i]);
            }
        }

        // Create a collection of the column templates, together with the current column index
        for (var i = 0; i < visibleGridColumns.length; i++) {
            if (visibleGridColumns[i].template) {
                columnTemplates.push({ cellIndex: i, template: kendo.template(visibleGridColumns[i].template) });
            }
        }

        // Traverse all exported rows.
        for (var i = 1; i < sheet.rows.length; i++) {
            var row = sheet.rows[i];
            if (row.type == "header") {
                if (self.TaxReport().TaxTypeName() != "TaxSummaryII") {
                    row.cells[3].value = tcolnanme;
                }
            }

            // Traverse the column templates and apply them for each row at the stored column position.

            // Get the data item corresponding to the current row.
            var dataItem = data[i - 1];
            for (var j = 0; j < columnTemplates.length; j++) {
                var columnTemplate = columnTemplates[j];
                // Generate the template content for the current cell.
                elem.innerHTML = columnTemplate.template(dataItem);
                if (row.cells[columnTemplate.cellIndex] != undefined)
                    // Output the text content of the templated cell into the exported cell.
                    row.cells[columnTemplate.cellIndex].value = elem.textContent || elem.innerText || "";
            }
        }
    }


}