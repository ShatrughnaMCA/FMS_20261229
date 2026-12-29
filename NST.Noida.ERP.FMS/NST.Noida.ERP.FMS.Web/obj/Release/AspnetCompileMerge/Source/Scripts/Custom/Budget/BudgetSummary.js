var BudgetSummaryPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.BudgetId = ko.observable(32);
    self.FinancialYearId = ko.observable(5);
    self.FinancialYear = ko.observable("2023-24");
    self.DepartmentId = ko.observable();
    self.DivisionId = ko.observable();
    self.Division = ko.observable();
    self.DeptConfiguration = ko.observable();
    self.ProposedAmount = ko.observable();
    self.RevisedAmount = ko.observable();
    self.ExpenseAmount = ko.observable();
    self.BalanceAmount = ko.observable();
    self.AmountRef = ko.observable("Lakh");
    self.INRRef = ko.observable("Lakh");
    self.BudgetType = ko.observable("Proposed");
    self.ReturnTypeId = ko.observable();
}

var BudgetAllocationVVM = function () {
    var self = this;
    self.BudgetSummaryVM = ko.observable(new BudgetSummaryPrototype());
   
    self.DepartmentDropDown = ko.observableArray([]);
    self.DivisionDropDown = ko.observableArray([]);

    self.FinancialYearList = ko.observableArray([]);
    
    self.BudgetTypeList = ko.observableArray(
        [
            { Name: "Proposed", IsSelected: ko.observable(true) },
            { Name: "Revised", IsSelected: ko.observable(false) }
        ]
    );
    self.SelectedBudgetType = ko.observable("Proposed");

    self.InitializeSummaryPage = function () {
        self.BindDepartmentDropDown();
        self.BindFinancialYearList();

        self.SearchBudgetAllocations();
    }

    self.BindFinancialYearList = function () {
        Common.Ajax('GET', '/Budget/GetFinancialYearListAsDataSource', {}, 'json', BindingFinancialYearSuccessHandler);
        function BindingFinancialYearSuccessHandler(response) {
            ko.mapping.fromJS(response.Data, {}, self.FinancialYearList);

            var FY = response.Data.find(x => x.IsCurrentFinancialYear == true);
            self.BudgetSummaryVM().FinancialYearId(FY.FinancialYearId);
            self.BudgetSummaryVM().FinancialYear(FY.FinancialYear);
        }
    }

    self.BudgetSummaryVM().FinancialYear.subscribe(function (fycode) {
        var fid; var ycode;
        if (fycode != "" && fycode != undefined) {
            var FY = self.FinancialYearList().find(f => f.FinancialYear() == fycode);
            fid = FY.FinancialYearId();
            ycode = fycode;
        }
        else {
            fid = 3;
            ycode = "2021-22";
        }
        self.BudgetSummaryVM().FinancialYearId(fid);
        self.BudgetSummaryVM().FinancialYear(ycode);
        //self.SearchBudgetAllocations();
        self.ReadAllottedBudgets();
    })


    self.BindDepartmentDropDown = function () {
        Common.Ajax('GET', '/Budget/GetDepartmentListAsDataSource', {}, 'json', DepartmentBindingSuccessHandler);
        function DepartmentBindingSuccessHandler(response) {
            ko.mapping.fromJS(response.Data, {}, self.DepartmentDropDown);
        }
    }

    self.BudgetSummaryVM().DepartmentId.subscribe(function (item) {
        if (item != undefined && item != "") {
            Common.Ajax('GET', '/Budget/GetDivisionListAsDataSource', { DepartmentId: item }, 'json', DivisionBindingSuccessHandler);
            function DivisionBindingSuccessHandler(response) {
                ko.mapping.fromJS(response.Data, {}, self.DivisionDropDown);
            }
        }
        else {
            self.DivisionDropDown([]);
        }
    });

    self.BudgetSummaryVM().DivisionId.subscribe(function (item) {
        if (item != undefined && item != "") {
            var wc = self.DivisionDropDown().find(x => x.DivisionId() == item);
            if (wc != undefined && wc != null && wc != "") {
                self.BudgetSummaryVM().DeptConfiguration(wc.Division());
            }
        }
        else {
            self.DivisionDropDown([]);
        }
    });

    self.SaveBudgetSummary = function () {
        if ($("#budget-summary-container").validationEngine('validate', { validateNonVisibleFields: false })) {
            //self.PrimaryBudget().BudgetType($('input[type=radio][name=BudgetType]:checked').val());
            //self.PrimaryBudget().AmountRef("Lakh");
            var url = '/Budget/SaveBudgetSummaryDetail';

            var dataToPost = ko.toJSON(self.BudgetSummaryVM());
            //var dataToPost = ko.toJS(self.BudgetSummaryVM());
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', SaveBudgetSuccessHandler);
            function SaveBudgetSuccessHandler(response) {
                if (response.ReturnTypeId != null) {
                    if (response.ReturnTypeId == '1') {
                        $("#popupwindow").data("kendoWindow").close();
                        alertify.success("Budget saved successfully");
                        jQuery("#AllocatedBudged").data("kendoGrid").dataSource.read();
                    } else {
                        //Common.DisplayError(response.Message);
                        Common.DisplayError("Provider failed to save budget;");
                    }
                }
                else {
                    Common.DisplayError('something went wrong');
                }
            }
        }
        else {
            $("#BudgetAllocate").validationEngine({});
        }
    }

    self.RedirectBudgetById = function (deptId, configId,fyid) {
        //alert(deptId + "-" + configId);
        window.location.href = "/Budget/AllocationByDepartment?departmentId=" + deptId + "&configId=" + configId + "&fy=" + fyid;
    }

    self.ReadAllottedBudgets = function () {
        jQuery("#AllocatedBudged").data("kendoGrid").dataSource.read();
    }

    self.FilterSearchParameter = function () {
        return ko.toJS(self.BudgetSummaryVM());
    }

    self.SearchBudgetAllocations = function () {
       
       var grid= jQuery("#AllocatedBudged").kendoGrid({
            "columns": [
               { "title": "Id", "field": "Id", "hidden": true, "encoded": true , "headerAttributes": { "data-field": "Id", "data-title": "Id" }},
               { "title": "Department", "field": "DepartmentId", "hidden": true, "encoded": true , "headerAttributes": { "data-field": "DepartmentId", "data-title": "Department" }},
               { "title": "Department", "field": "Division", "encoded": true , "headerAttributes": { "data-field": "Division", "data-title": "Division" }},
               { "title": "Proposed Budget", "field": "ProposedAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "ProposedAmount", "data-title": "ProposedAmount" }, attributes: { style: "text-align: right;"}},
               { "title": "Revised Budget", "headerAttributes": { "data-field": "RevisedAmount", "data-title": "RevisedAmount" }, "field": "RevisedAmount", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }},
               { "title": "Amount Ref", "field": "AmountRef", "encoded": true , "headerAttributes": { "data-field": "AmountRef", "data-title": "AmountRef" }},
               {
                    command: [{
                        name: "view",
                        // for click to work when there is template, add class "k-grid-[command.name]" to some element, otherwise the click handler will not be triggered
                        template: "<a href='' class='lbl-view k-grid-view'><span class='k-icon k-i-preview k-i-eye k-icon-24 k-i-view'></span>View</a>",
                        click(e) {
                            //kendo.alert("kendo alert!");
                            // prevent page scroll position change
                            e.preventDefault();
                            // e.target is the DOM element representing the button
                            var tr = $(e.target).closest("tr"); // get the current table row (tr)
                            // get the data bound to the current table row
                            var data = this.dataItem(tr);
                            //console.log("Details for: " + data.Id);
                            self.RedirectBudgetById(data.DepartmentId, data.DivisionId, data.FinancialYearId);
                        }
                    }],
                    width: "150px"
               }
            ],
            "toolbar": ["excel"],
            "excel": { "fileName": "BudgetSummary.xlsx", "filterable": true, "allPages": true, "proxyURL": "https://fms.mynoida.in/Budget/export" },
           "excelExport": self.ExportExcelWithHeaderTemplate,
            //"pdfExport": self.ExportPdfWithTemplate,
            "pdf": {
                "allPages": true,
                "avoidLinks": true,
                "paperSize": "A4",
                "margin": { top: "2cm", left: "1cm", right: "1cm", bottom: "1cm" },
                "landscape": true,
                "repeatHeaders": true,
                "template": $("#page-template").html(),
                "scale": 0.8
            },
            "pageable": { "input": true, "buttonCount": 5, pageSizes: [50, 100, 500] }, resizable: true,
            "sortable": true, "filterable": true, "scrollable": { "height": "200px" },
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetBudgetSummaryListAsDataSource", "data": self.FilterSearchParameter } },
                "pageSize": 50, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "group": [{ "field": "Department" }],
                "schema": {
                    "data": "Data",
                    "total": "Total",
                    "model": {
                        "fields": {
                            "Id": { "type": "number" },
                            "DepartmentId": { "type": "number" },
                            "Department": { "type": "string", "defaultValue": null },
                            "DivisionId": { "type": "number" },
                            "Division": { "type": "string" },
                            "ProposedAmount": { "type": "number", "defaultValue": null },
                            "RevisedAmount": { "type": "number" },
                            "AmountRef": { "type": "string" }
                        }
                    }
                }
            }
       }).data("kendoGrid");
    }

    self.ExportExcelWithHeaderTemplate = function (e) {
        var hname = "Budget Summary: " + self.BudgetSummaryVM().FinancialYear();
        
        var sheet = e.workbook.sheets[0];
        sheet.frozenRows = 2;
        sheet.mergedCells = ["A1:E1"];
        sheet.name = "Budget Summary";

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

    self.ExportPdfWithTemplate = function (e) {
        e.sender.hideColumn(6);
        //e.preventDefault();
        exportFlag = true;
        //jQuery("#AllocatedBudged").data("kendoGrid").saveAsPDF();
        //e.sender.saveAsPDF().then(function () {
        //    e.sender.showColumn(6);
        //    exportFlag = false;
        //});
    }

    //function pdfExport(e) {
    //    e.sender.hideColumn(5);
    //    e.preventDefault();
    //    exportFlag = true;

    //    e.sender.saveAsPDF().then(function () {
    //        e.sender.showColumn(5);
    //        exportFlag = false;
    //    });
    //};

}