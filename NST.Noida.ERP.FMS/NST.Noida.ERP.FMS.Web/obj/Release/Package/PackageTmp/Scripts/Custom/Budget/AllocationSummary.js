
var AllocationPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.FinancialYearId = ko.observable(2);
    self.FinancialYearCode = ko.observable();
    self.DepartmentId = ko.observable();
    self.DivisionId = ko.observable();
    self.DeptConfigId = ko.observable();
    self.DeptConfiguration = ko.observable();
    self.ProposedAmount = ko.observable();
    self.RevisedAmount = ko.observable();
    self.BudgetAmount = ko.observable();
    self.AmountRef = ko.observable("Lakh");
    self.BudgetType = ko.observable("Proposed");
}

var BudgetAllocation = function () {
    var self = this;
    self.budgetAllocationData = ko.observable(new AllocationPrototype());
    self.FinancialYearList = ko.observableArray([]);

    self.DisplayBasicData = function (Id) {
        self.BindFinancialYearList();
        if (Id != '') {
            Id = parseInt(Id);
            self.budgetAllocationData().FinancialYearId(Id);
        }
        else {
            self.budgetAllocationData().FinancialYearId(2);
        }
         
        budgetAllocation.SearchBudgetAllocations();
    }

    self.BindFinancialYearList = function () {
        Common.Ajax('GET', '/Budget/GetFinancialYearListAsDataSource', {}, 'json', BindingFinancialYearSuccessHandler);
        function BindingFinancialYearSuccessHandler(response) {
            ko.mapping.fromJS(response.Data, {}, self.FinancialYearList);
            self.budgetAllocationData().FinancialYearCode("2020-21");
        }
    }

    self.budgetAllocationData().FinancialYearCode.subscribe(function (fycode) {
        var fid; var ycode;
        if (fycode != "" && fycode != undefined) {
            var FY = self.FinancialYearList().find(f => f.FinancialYearCode() == fycode);
            fid = FY.FinancialYearId();
            ycode = fycode;
        }
        else {
            fid = 2;
            ycode = "2020-21";
        }
        self.budgetAllocationData().FinancialYearId(fid);
        self.budgetAllocationData().FinancialYearCode(ycode);
        self.SearchBudgetAllocations();
    })

    self.Back = function () {
        window.location.href = "/Budget/Index/198";
    }

    self.editBudgetGrid = function (budget) {
        var YearId = self.FinancialYear().Id();
        //window.location.href = "/Budget/Edit?id=" + budget.Id + "&YearId=" + YearId;
        window.location.href = "/Budget/AllocationByDepartment?departmentId=" + budget.DepartmentId + "&configId=" + budget.WorkCircleId + "&fy=" + YearId;
    }
   

    self.RedirectBudgetById = function (deptId, configId,fyid) {
        //alert(deptId + "-" + configId);
        window.location.href = "/Budget/AllocationByDepartment?departmentId=" + deptId + "&configId=" + configId + "&fy=" + fyid;
    }

    self.SearchBudgetAllocations = function () {
        var fyid = self.budgetAllocationData().FinancialYearId();
        var dataToSend = { FinancialYearId: self.budgetAllocationData().FinancialYearId()};
       var grid= jQuery("#AllocatedBudged").kendoGrid({
            "columns": [
                { "title": "Id", "headerAttributes": { "data-field": "Id", "data-title": "Id" }, "hidden": true, "field": "Id", "encoded": true },
                { "title": "Department", "headerAttributes": { "data-field": "Department", "data-title": "Department" }, "hidden": true, "field": "Department", "encoded": true },
                { "title": "Department", "headerAttributes": { "data-field": "DeptConfiguration", "data-title": "DeptConfiguration" }, "field": "DeptConfiguration", "encoded": true },
               { "title": "Budget Amount", "headerAttributes": { "data-field": "ProposedAmount", "data-title": "ProposedAmount" }, "attributes": {"class": "text-right"}, "field": "ProposedAmount", "encoded": true, "format": "{0:n0}" ,aggregates: ["sum"], groupHeaderColumnTemplate: "Sum: #=sum#"},
                //{ "title": "Revised Amount", "headerAttributes": { "data-field": "RevisedAmount", "data-title": "RevisedAmount" }, "field": "RevisedAmount", "encoded": true },
                { "title": "Amount Ref", "headerAttributes": { "data-field": "AmountRef", "data-title": "AmountRef" }, "field": "AmountRef", "encoded": true },
                //{ "title": "Created", "headerAttributes": { "data-field": "CreatedDate", "data-title": "CreatedDate" }, "field": "CreatedDate", "encoded": true, format: "{0: dd-MMM-yyyy}" },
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
                            self.RedirectBudgetById(data.DepartmentId, data.DeptConfigId,fyid);
                        }
                    }],
                    width: "150px"
                }
            ],
            "toolbar": ["excel"],
            "excel": { "fileName": "BudgetSummary.xlsx", "filterable": true, "allPages": true, "proxyURL": "https://fms.mynoida.in/Budget/export" },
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
            //"pdfExport": function (e) {
            //    //grid.hideColumn(5);
            //    //grid.showColumn(5);
            //    e.sender.hideColumn(5);
            //    e.preventDefault();
            //    exportFlag = true;

            //    e.sender.saveAsPDF().then(function () {
            //        e.sender.showColumn(5);
            //        exportFlag = false;
            //    });
            //},
            "pageable": { "input": true, "buttonCount": 5, pageSizes: [50, 100, 500] }, resizable: true,
            "sortable": true, "filterable": true, "scrollable": { "height": "200px" },
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetBudgetSummaryListAsDataSource", "data": dataToSend } },
                //"transport": { "read": { "url": "/Budget/GetBudgetSummaryListAsDataSource" } },
                "pageSize": 50, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "group": [{ "field": "Department" }],
                //"aggregate": [{ "field": "ProposedAmount", "aggregate": "sum" }],
                //"sort": [{ "field": "Id", "dir": "desc" }],
                "schema": {
                    "data": "Data",
                    "total": "Total",
                    "model": {
                        "fields": {
                            "Id": { "type": "number" },
                            "Department": { "type": "string", "defaultValue": null },
                            "DeptConfiguration": { "type": "string" },
                            "ProposedAmount": { "type": "number", "defaultValue": null },
                            //"RevisedAmount": { "type": "number" },
                            "AmountRef": { "type": "string" },
                            //"CreatedDate": { "type": "date" },
                            //"ModfiedDate": { "type": "date" },
                            //"BudgetAmount": { "type": "number" }
                        }
                    }
                }
            }
       }).data("kendoGrid");

    }

    function pdfExport(e) {
        e.sender.hideColumn(5);
        e.preventDefault();
        exportFlag = true;

        e.sender.saveAsPDF().then(function () {
            e.sender.showColumn(5);
            exportFlag = false;
        });
    };

}