var TaxDetailVM = function () {
    var self = this;
    self.Id = ko.observable();
    self.DepartmentId = ko.observable();
    self.DivisionId = ko.observable();
    self.TaxTypeId = ko.observable(139);

    self.Department = ko.observable();
    self.Division = ko.observable();
    self.TaxTypeName = ko.observable("Deduction");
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
    var endate = new Date();
    endate.setDate(endate.getDate() - 15);
    self.StartDate = ko.observable(endate);
    //self.EndDate = ko.observable(new Date());
    self.EndDate = ko.observable('2022-07-22');
    self.ExVoucherDate = ko.observable();
    self.PyVoucherDate = ko.observable();
    self.DispatchDate = ko.observable();
    self.FinancialYearCode = ko.observable();
}

var TaxReportVVM = function () {
    var self = this;
    self.TaxReport = ko.observable(new TaxDetailVM());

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
        self.BindFinancialYearDropDown();
        self.BindDivisionDropDown();
        self.BindDeductedTaxTypeDropDown();

        self.GetDeductedTaxByType();
    }

    self.InitializeForTaxSummary = function (Id) {
        self.TaxReport().TaxTypeName("TaxSummary");
        self.BindFinancialYearDropDown();

        self.GetTaxSummary();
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

    self.BindDivisionDropDown = function () {
        jQuery("#DivisionDropDown").kendoDropDownList({
            "change": self.SearchDeductedTaxByType,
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

    self.BindDeductedTaxTypeDropDown = function () {
        jQuery("#DeductedTaxTypeDropDown").kendoDropDownList({
            "change": self.DeductedTaxTypeChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Report/GetTaxDeductionListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "TaxTypeName",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            //"template": "\u003clabel\u003e#: data.PartyName #   \u003c/br\u003e\u003cb\u003e[Party Code - #: data.PartyCode #]\u003c/b\u003e\u003c/label\u003e",
            "dataValueField": "TaxTypeId",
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

    //self.TaxReport().TaxTypeName.subscribe(function (type) {
    //    if (type == "IncomeTax") {
    //        $('#TaxHead').text("[ INCOME Tax ]");
    //        $('.tax-amt').html('TDS Amount');
    //    }
    //    else if (type == "Land") {
    //        $('#TaxHead').text("[ LAND ]");
    //        $('.tax-amt').html('TDS Amount');
    //    }
    //    else if (type == "Deduction") {
    //        var typeid = self.TaxReport().TaxTypeId();
            
    //        var tax = jQuery("#DeductedTaxTypeDropDown").data("kendoDropDownList").dataSource._data.find(f => f.TaxTypeId == typeid);
    //        if (tax != null && tax != undefined && tax != "") {
    //            var tname = "[ " + tax.TaxTypeName + " ]";
    //            $('#TaxHead').text(tname);
    //            $('.tax-amt').html(tax.TaxTypeName);
    //        }
    //        else {
    //            $('#TaxHead').text("[ Deduction ]");
    //            $('.tax-amt').html('TDS Amount');
    //        }
    //    }
    //});

    self.RedirectTaxSummaryReport = function () {
        var a = document.createElement('a');
        a.target = "_blank";
        a.href = "/Report/TaxSummary";
        a.click();
    }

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
        window.location.href = url + "?divisionId=" + divisionId + "&taxTypeId=" + taxtypeid + "&fycode=" + fycode + "&taxType=" + self.TaxReport().TaxTypeName() + "&startDate=" + self.TaxReport().StartDate().toJSON() + "&endDate=" + self.TaxReport().EndDate().toJSON() + "&taxheadname=" + taxheadname;
    }

    self.SearchDeductedTaxByType = function () {
        if (self.TaxReport().TaxTypeName() == "TaxSummary") {
            jQuery("#TaxSummaryContent").data("kendoGrid").dataSource.read();
        }
        else {
            jQuery("#TaxReportContent").data("kendoGrid").dataSource.read();
        }
        
    }

    self.DownloadDeductionReport = function () {
        window.location.href = "/Report/DownloadPaymentDeduction?divisionId=" + self.TaxReport().DivisionId() + "&sdate=" + self.TaxReport().StartDate().toJSON() + "&edate=" + self.TaxReport().EndDate().toJSON() + "&taxTypeId=" + self.TaxReport().TaxTypeId();
    }

    self.FilterSearchParameter = function () {
        return ko.toJS(self.TaxReport());
        //return ko.toJSON(self.TaxReport());
    }

    self.GetDeductedTaxByType = function () {
        //var dataToSend = ko.toJS(self.TaxReport());
        var grid = jQuery("#TaxReportContent").kendoGrid({
            "columns": [
                { "title": "FY Code", "field": "FinancialYearCode", "hidden": true, "encoded": true },
                { "title": "Tax Type Id", "field": "TaxTypeId", "hidden": true, "encoded": true },
                { "title": "Ex Voucher No", "field": "ExVoucherNo", "encoded": true },
                { "title": "Division Id", "field": "DivisionId", "hidden": true, "encoded": true, "headerAttributes": { "data-field": "DivisionId", "data-title": "DivisionId" } },
                { "title": "Division", "field": "Division", "encoded": true, "headerAttributes": { "data-field": "Division", "data-title": "Division" } },
                { "title": "Party Code", "field": "PartyCode", "encoded": true, "headerAttributes": { "data-field": "PartyCode", "data-title": "PartyCode" } },
                { "title": "Party Name", "field": "PartyName", "encoded": true, "headerAttributes": { "data-field": "PartyName", "data-title": "PartyName" } },
                { "title": "Gross Amount", "field": "GrossAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "GrossAmount", "data-title": "Amount", style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "GrossAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { style: "text-align: right;" } },
                { "title": "Paid Amount", "field": "PaidAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "PaidAmount", "data-title": "Amount", style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "PaidAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { style: "text-align: right;" } },
                { "title": "Deduction", "field": "DeductionAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "DeductionAmount", "data-title": "Tax Amount", "class": "tax-amt", style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "DeductionAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { style: "text-align: right;" } },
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
            "excel": { "fileName": "TaxReport.xlsx", "filterable": true, "allPages": true },
            "excelExport": self.ExportTaxGridWithTemplatesContent,
            "pageable": { "input": true, "buttonCount": 5, pageSizes: [50, 100, 500] }, resizable: true,
            "sortable": true, "filterable": true, "scrollable": { "height": "200px" },
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Report/GetUSPDeductionReportAsDataSource", "data": self.FilterSearchParameter } },
                "pageSize": 50, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                //"group": [{ "field": "Department" }],
                "aggregate": [
                    { "field": "GrossAmount", "aggregate": "sum" },
                    { "field": "PaidAmount", "aggregate": "sum" },
                    { "field": "DeductionAmount", "aggregate": "sum" }
                ],
                //"sort": [{ "field": "Id", "dir": "desc" }],
                "schema": {
                    "data": "Data",
                    "total": "Total",
                    "model": {
                        "fields": {
                            "TaxTypeId": { "type": "number" },
                            "DivisionId": { "type": "number" },
                            "Division": { "type": "string" },
                            "ExVoucherNo": { "type": "string" },
                            "PartyCode": { "type": "string" },
                            "PartyName": { "type": "string" },
                            "FinancialYearCode": { "type": "string" },
                            "GrossAmount": { "type": "number", "defaultValue": null },
                            "PaidAmount": { "type": "number", "defaultValue": null },
                            "DeductionAmount": { "type": "number" }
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


    self.GetTaxSummary = function () {
        self.TaxReport().TaxTypeName("TaxSummary");
        //var dataToSend = ko.toJS(self.TaxReport());
        var grid = jQuery("#TaxSummaryContent").kendoGrid({
            "columns": [
                { "title": "FY Code", "field": "FinancialYearCode", "hidden": true, "encoded": true },
                { "title": "Tax Type Id", "field": "TaxTypeId", "hidden": true, "encoded": true },
                { "title": "Division Id", "field": "DivisionId", "hidden": true, "encoded": true, "headerAttributes": { "data-field": "DivisionId", "data-title": "DivisionId" } },
                { "title": "DIVISION", "field": "Division", "encoded": true, "headerAttributes": { "data-field": "Division", "data-title": "Division" } },
                { "title": "GROSS AMOUNT", "field": "GrossAmount", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "GrossAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { style: "text-align: right;" } },
                //{ "title": "NET AMOUNT", "field": "NetPayable", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "NetPayable", "data-title": "Amount" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "NetPayable", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { style: "text-align: right;" } },
                { "title": "TDS", "field": "TDSAmount", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "TDSAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { style: "text-align: right;" } },
                { "title": "CGST(1%)", "field": "CGSTTDS", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "CGSTTDS", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { style: "text-align: right;" } },
                { "title": "SGST(1%)", "field": "SGSTTDS", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "SGSTTDS", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { style: "text-align: right;" } },
                { "title": "IGST(2%)", "field": "IGSTTDS", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "IGSTTDS", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { style: "text-align: right;" } },
                { "title": "LABOUR CESS", "field": "LabourCess", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "LabourCess", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { style: "text-align: right;" } },
                //{
                //    command: [{
                //        name: "view",
                //        // for click to work when there is template, add class "k-grid-[command.name]" to some element, otherwise the click handler will not be triggered
                //        template: "<a href='' class='lbl-view k-grid-view'><span class='k-icon k-i-preview k-i-eye k-icon-24 k-i-view'></span>View</a>",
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
                //    width: "80px"
                //}
            ],
            "toolbar": ["excel"],
            "excel": { "fileName": "TaxReport.xlsx", "filterable": true, "allPages": true },
            "excelExport": self.ExportTaxGridWithTemplatesContent,
            "pageable": { "input": true, "buttonCount": 5, pageSizes: [50, 100, 500] }, resizable: true,
            //"sortable": true, "filterable": true, "scrollable": { "height": "200px" },
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Report/GetTaxReportAsDataSource", "data": self.FilterSearchParameter } },
                "pageSize": 50, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                //"group": [{ "field": "Department" }],
                "aggregate": [
                    { "field": "GrossAmount", "aggregate": "sum" },
                    { "field": "NetPayable", "aggregate": "sum" },
                    { "field": "TDSAmount", "aggregate": "sum" },
                    { "field": "CGSTTDS", "aggregate": "sum" },
                    { "field": "SGSTTDS", "aggregate": "sum" },
                    { "field": "IGSTTDS", "aggregate": "sum" },
                    { "field": "LabourCess", "aggregate": "sum" }
                ],
                //"sort": [{ "field": "Id", "dir": "desc" }],
                "schema": {
                    "data": "Data",
                    "total": "Total",
                    "model": {
                        "fields": {
                            "TaxTypeId": { "type": "number" },
                            "DivisionId": { "type": "number" },
                            "Division": { "type": "string" },
                            "FinancialYearCode": { "type": "string" },
                            "PaidAmount": { "type": "number", "defaultValue": null },
                            "GrossAmount": { "type": "number" },
                            "TDSAmount": { "type": "number" },
                            "CGSTTDS": { "type": "number" },
                            "SGSTTDS": { "type": "number" },
                            "IGSTTDS": { "type": "number" },
                            "LabourCess": { "type": "number" }
                        }
                    }
                }
            }
        }).data("kendoGrid");
    }
}