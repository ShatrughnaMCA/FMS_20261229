
var TaxDetailVM = function () {
    var self = this;
    self.Id = ko.observable();
    self.DepartmentId = ko.observable(3);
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

    self.StartDate = ko.observable("2022-04-01");
    self.EndDate = ko.observable(new Date());
    self.ExVoucherDate = ko.observable();
    self.PyVoucherDate = ko.observable();
    self.DispatchDate = ko.observable();
}

var ReceiptPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.HeadId = ko.observable();
    self.ReportTypeId = ko.observable("1");
    self.DepartmentId = ko.observable();
    self.DivisionId = ko.observable(1024);
    self.BankId = ko.observable();
    self.ReceiptSubHeadId = ko.observable();
    self.HeadName = ko.observable();
    self.CreditAmount = ko.observable();
    self.DebitAmount = ko.observable();
    self.StartDate = ko.observable("2022-04-01");
    self.EndDate = ko.observable(new Date());
}

var TaxReportVVM = function () {
    var self = this;
    self.TaxReport = ko.observable(new TaxDetailVM());
    self.ReceiptVM = ko.observable(new ReceiptPrototype());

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
       
        self.BindDepartmentDropDown();
        self.BindBankDropDown();
        self.BindReceiptTypeDropDown();
        self.SearchSummaryReceiptByType();

        jQuery("#DepartmentDropDown").data("kendoDropDownList").enable(false);
    }

    self.ReceiptVM().ReportTypeId.subscribe(function (item) {
        if (item == 1) {
            self.ReceiptVM().DepartmentId('');
           
            jQuery("#DepartmentDropDown").data("kendoDropDownList").enable(false);
            jQuery("#BankDropDown").data("kendoDropDownList").enable(true);
            jQuery("#ReceiptHeadDropDown").data("kendoDropDownList").enable(true);
        }
        if (item == 2) {
            self.ReceiptVM().BankId('');
            jQuery("#BankDropDown").data("kendoDropDownList").enable(false);

            jQuery("#DepartmentDropDown").data("kendoDropDownList").enable(true);
            jQuery("#ReceiptHeadDropDown").data("kendoDropDownList").enable(true);
        }
        if (item == 3) {
            self.ReceiptVM().ReceiptSubHeadId('');
            jQuery("#ReceiptHeadDropDown").data("kendoDropDownList").enable(false);

            jQuery("#DepartmentDropDown").data("kendoDropDownList").enable(true);
            jQuery("#BankDropDown").data("kendoDropDownList").enable(true);
        }
    });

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

    self.BindDepartmentDropDown = function () {
        jQuery("#DepartmentDropDown").kendoDropDownList({
            //"change": self.SearchDeductedTaxByType,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetDepartmentListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Department",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "DepartmentId",
            "optionLabel": "--select--"
        });
    };

    self.BindBankDropDown = function () {
        jQuery("#BankDropDown").kendoDropDownList({
            //"change": self.SearchDeductedTaxByType,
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

    self.BindReceiptTypeDropDown = function () {
        jQuery("#ReceiptHeadDropDown").kendoDropDownList({
            //"change": self.DeductedTaxTypeChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetChallanReceiptSubHeadAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "Id",
            "optionLabel": "--select--"
        });
    };

    self.DeductedTaxTypeChangeEvent = function (e) {
        if (self.TaxReport().TaxTypeName() == "IncomeTax") {
            $('#TaxHead').text("[ INCOME Tax ]");
            $('.tax-amt').html('TDS Amount');
        }
        else if (self.TaxReport().TaxTypeName() == "Land") {
            $('#TaxHead').text("[ LAND ]");
            $('.tax-amt').html('TDS Amount');
        }
        else if (self.TaxReport().TaxTypeName() == "Deduction") {
            var tax = e.sender.dataSource._data.find(f => f.TaxTypeId == e.sender._cascadedValue);
            if (tax != null && tax != undefined && tax != "") {
                var tname = "[ " + tax.TaxTypeName + " ]";
                $('#TaxHead').text(tname);
                $('.tax-amt').html(tax.TaxTypeName);
            }
            else {
                $('#TaxHead').text("[ Deduction ]");
                $('.tax-amt').html('TDS Amount');
            }
        }
        self.SearchDeductedTaxByType();
    }

    self.TaxReport().TaxTypeName.subscribe(function (type) {
        if (type == "IncomeTax") {
            $('#TaxHead').text("[ INCOME Tax ]");
            $('.tax-amt').html('TDS Amount');
        }
        else if (type == "Land") {
            $('#TaxHead').text("[ LAND ]");
            $('.tax-amt').html('TDS Amount');
        }
        else if (type == "Deduction") {
            var typeid = self.TaxReport().TaxTypeId();
            
            var tax = jQuery("#DeductedTaxTypeDropDown").data("kendoDropDownList").dataSource._data.find(f => f.TaxTypeId == typeid);
            if (tax != null && tax != undefined && tax != "") {
                var tname = "[ " + tax.TaxTypeName + " ]";
                $('#TaxHead').text(tname);
                $('.tax-amt').html(tax.TaxTypeName);
            }
            else {
                $('#TaxHead').text("[ Deduction ]");
                $('.tax-amt').html('TDS Amount');
            }
        }
    });

    self.RedirectBudgetById = function (divisionId, taxtypeid, fycode) {
        //var url = "/Report/TaxDeductionDetail";
        //if (divisionId == 1062) {
        //    url = "/Report/LandPaymentDetail"
        //}
        //var taxheadname = "";
        //if (self.TaxReport().TaxTypeName() == "Deduction") {
        //    var tid = self.TaxReport().TaxTypeId();
        //    taxheadname = jQuery("#DeductedTaxTypeDropDown").data("kendoDropDownList").dataSource._data.find(x => x.TaxTypeId == tid).TaxTypeName;
        //}
        //else {
        //    taxheadname = self.TaxReport().TaxTypeName();
        //}
        //window.location.href = url + "?divisionId=" + divisionId + "&taxTypeId=" + taxtypeid + "&fycode=" + fycode + "&taxType=" + self.TaxReport().TaxTypeName() + "&startDate=" + self.TaxReport().StartDate() + "&endDate=" + self.TaxReport().EndDate() + "&taxheadname=" + taxheadname;
    }

    self.SearchReceiptReport = function () {
        jQuery("#ReceiptKendoGrid").data("kendoGrid").dataSource.read();
    }

    self.SearchParameter = function () {
        return ko.toJS(self.ReceiptVM());
    }

    self.SearchSummaryReceiptByType = function () {
        //var dataToSend = ko.toJS(self.TaxReport());
        var grid = jQuery("#ReceiptKendoGrid").kendoGrid({
            "columns": [
                { "title": "Head Id", "field": "HeadId", "hidden": true, "encoded": true },
                { "title": "Head Name", "field": "HeadName", "encoded": true, "headerAttributes": { "data-field": "HeadName", "data-title": "HeadName" } },
                { "title": "Debit Amount", "field": "DebitAmount", "encoded": true, "format": "{0:C}", "headerAttributes": { "data-field": "DebitAmount", "data-title": "DebitAmount" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, 'C')#", "field": "DebitAmount", "format": "{0:C}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { style: "text-align: right;" } },
                { "title": "Credit Amount", "field": "CreditAmount", "encoded": true, "format": "{0:C}", "headerAttributes": { "data-field": "CreditAmount", "data-title": "CreditAmount", "class": "tax-amt" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, 'C')#", "field": "CreditAmount", "format": "{0:C}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { style: "text-align: right;" } },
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
            "toolbar": ["excel"],
            "excel": { "fileName": "ReceiptReport.xlsx", "filterable": true, "allPages": true },
            //"excelExport": self.ExportTaxGridWithTemplatesContent,
            "pageable": { "input": true, "buttonCount": 5, pageSizes: [50, 100, 500] }, resizable: true,
            "sortable": true, "filterable": true, "scrollable": { "height": "200px" },
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Report/GetUSPSummaryReceiptReportAsDataSource", "data": self.SearchParameter } },
                "pageSize": 50, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "aggregate": [{ "field": "DebitAmount", "aggregate": "sum" }, { "field": "CreditAmount", "aggregate": "sum" }],
                "schema": {
                    "data": "Data",
                    "total": "Total",
                    "model": {
                        "fields": {
                            "Id": { "type": "number" },
                            "HeadId": { "type": "number" },
                            "Head": { "type": "string" },
                            "DebitAmount": { "type": "number", "defaultValue": null },
                            "CreditAmount": { "type": "number" }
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
        sheet.mergedCells = ["A1:C1"];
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
            hname = "Income Tax Report" + hnameSubstring;
            tcolnanme = "TDS";
        }

        var data = e.data;
        var gridColumns = e.sender.columns;
        var sheet = e.workbook.sheets[0];

        var sheet = e.workbook.sheets[0];
        sheet.frozenRows = 2;
        sheet.mergedCells = ["A1:C1"];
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
                row.cells[2].value = tcolnanme;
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