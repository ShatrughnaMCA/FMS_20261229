var AllocationPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.PrimaryBudgetId = ko.observable();
    self.AccountCategoryId = ko.observable();
    self.AccountHeadId = ko.observable();
    self.PrimaryAccountId = ko.observable();
    self.IntermediateAccountId = ko.observable();
    self.DepartmentId = ko.observable();
    self.TypeId = ko.observable();
    self.ProjectCategoryId = ko.observable();
    self.ProjectCategoryName = ko.observable();
    self.ProjectTypeId = ko.observable();
    self.Sector_VillageId = ko.observable();
    self.IsVillageVal = ko.observable();
    self.WorkCircleId = ko.observable();
    self.WorkCodeId = ko.observable();
    self.ProjectId = ko.observable();
    self.BudgetAmount = ko.observable();
    self.IsVisible = ko.observable(false);
    self.AccountCategory = ko.observable();
    self.AccountHead = ko.observable();
    self.PrimaryAccount = ko.observable();
    self.IntermediateAccount = ko.observable();
    self.WorkCircle = ko.observable();
    self.WorkCode = ko.observable();
    self.Project = ko.observable();
    self.IsAllocatedBudgetExist = false;

    self.FinancialYearId = ko.observable(2);
    self.FinancialYearCode = ko.observable();
}

var WorkCodePrototype = function () {
    var self = this;
    self.WorkId = ko.observable();
    self.WorkCodeId = ko.observable();
    self.WorkCodeDescription = ko.observable();
    self.WorkAccountCode = ko.observable();
    self.DepartmentId = ko.observable();
    self.WorkDepartmentId = ko.observable();
    self.LedgerId = ko.observable();
    self.LegacyAccountCode = ko.observable();
    self.WorkCodeTypeId = ko.observable();
    self.WorkType = ko.observable();
}

var FinancialYearPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.FYStartDate = ko.observable();
    self.FYEndDate = ko.observable();
    self.FYYearCode = ko.observable();
    self.IsActive = ko.observable();
    self.IsCurrentFinancialYear = ko.observable();
}

var BudgetAllocationVVM = function () {
    var self = this;
    self.BudgetAllocationVM = ko.observable(new AllocationPrototype());
    self.FinancialYearVM = ko.observable(new FinancialYearPrototype());
    self.WorkCodeVM = ko.observable(new WorkCodePrototype());

    //self.primaryBudgetAllocationDetailVM = ko.observableArray([]);
   
    self.DepartmentDropDown = ko.observableArray([]);
    self.ProjectTypeDropDown = ko.observableArray([]);
    self.ProjectCategoryDropDown = ko.observableArray([]);
    self.WorkCircleDropDown = ko.observableArray([]);
    self.WorkCodeDropDown = ko.observableArray([]);
    self.ProjectCodeDropDown = ko.observableArray([]);
    //self.IsVisible = ko.observable(false);
    self.IsRemainingDropDown = ko.observable(false);

   
    self.FinancialYearList = ko.observableArray([]);

    self.IsWorkCodeExists = ko.observable(true);
    self.DataAsDataSource = ko.observable([]);

    self.ActivePage = ko.observable();

    self.DisplayBasicData = function (Id) {
        if (Id != '') {
            Id = parseInt(Id);
            self.FinancialYearVM().Id(Id);
            Common.Ajax('GET', '/Budget/GetBudgetAllocationData', { FinancialYearId: self.FinancialYearVM().Id() }, 'json', BasicDataSuccessHandler);
        }
        else
            Common.Ajax('GET', '/Budget/GetBudgetAllocationData', { FinancialYearId: 0 }, 'json', BasicDataSuccessHandler);

        function BasicDataSuccessHandler(response) {
            ko.mapping.fromJS(response.Departments, {}, self.DepartmentDropDown);
            ko.mapping.fromJS(response.FinancialYears, {}, self.FinancialYearList);
            ko.mapping.fromJS(response.FinancialYear, {}, self.FinancialYearVM);
            
            $.each(self.FinancialYearList(), function (index, val) {
                if (Id == "")
                    Id = 1;
                if (val.Id() == Id)
                    FYYearCode = val.FYYearCode();
            });
            self.FinancialYearVM().FYYearCode(FYYearCode);
            self.BudgetAllocationVM().IsAllocatedBudgetExist = response.IsAllocatedBudgetExist;
            if (response.IsAllocatedBudgetExist == true) {
                budgetAllocation.SearchBudgetAllocations();
            }
        }
    }

    self.InitializeAllocationByDepartmentPage = function () {
        self.ActivePage("AllocationByDepartment");
        self.SearchBudgetAllocations();
    }

    self.Back = function () {
        window.location.href = "/Budget/Index/198";
    }

    self.DisplayAllocationDetailPage = function (budget) {
        var YearId = self.FinancialYearVM().Id();
        window.location.href = "/Budget/AllocationDetail?id=" + budget.Id + "&YearId=" + budget.FinancialYearId;
    }
   
    self.SearchBudgetAllocations = function () {
        var dataToSend = { DepartmentId: DEPARTMENT_ID, FinancialYearId: FY_ID, WorkCircleId: WORKCIRCLE_ID };//self.BudgetAllocationVM();
        self.BudgetAllocationVM().PrimaryBudgetId(self.FinancialYearVM().Id());
        jQuery("#AllocatedBudged").kendoGrid({
            "columns": [
                { "title": "Id", "headerAttributes": { "data-field": "Id", "data-title": "Id" }, "hidden": true, "field": "Id", "encoded": true },
                { "title": "Department", "headerAttributes": { "data-field": "DepartmentName", "data-title": "DepartmentName" }, "hidden": true, "field": "DepartmentName", "encoded": true },
                { "title": "Ac Head", "headerAttributes": { "data-field": "AccountHead", "data-title": "AccountHead" }, "hidden": true, "field": "AccountHead", "encoded": true },
                { "title": "Pr Account", "headerAttributes": { "data-field": "PrimaryAccount", "data-title": "PrimaryAccount" }, "hidden": true, "field": "PrimaryAccount", "encoded": true },
                { "title": "Sec Account", "headerAttributes": { "data-field": "IntermediateAccount", "data-title": "IntermediateAccount" }, "hidden": true, "field": "IntermediateAccount", "encoded": true },
                { "title": "Department", "headerAttributes": { "data-field": "WorkCircle", "data-title": "WorkCircle" }, "hidden": true, "field": "WorkCircle", "encoded": true, width: "150px" },
                { "title": "Work Code", "headerAttributes": { "data-field": "WorkCode", "data-title": "WorkCode" }, "field": "WorkCode", "encoded": true, width: "120px" },
                { "title": "Work Code Description", "headerAttributes": { "data-field": "WorkCodeDescription", "data-title": "WorkCodeDescription" }, "field": "WorkCodeDescription", "encoded": true },
                { "title": "Account Code", "headerAttributes": { "data-field": "LegacyAccountCode", "data-title": "LegacyAccountCode" }, "field": "LegacyAccountCode", "encoded": true, width: "150px"},
                { "title": "Proposed Amount", "headerAttributes": { "data-field": "ProposedBudget", "data-title": "ProposedBudget" }, "hidden": false, "field": "ProposedBudget", "encoded": true, format: "{0:n0}", width: "150px" },
                { "title": "Budget Amount", "headerAttributes": { "data-field": "BudgetAmount", "data-title": "BudgetAmount" }, "attributes": {"class": "text-right"}, "field": "BudgetAmount", "encoded": true, format: "{0:n0}", width: "150px" },
                //{ "title": "", "headerAttributes": { "data-field": "Id", "data-title": "Id" }, "template": "\u003ca  href=\u0027\\#\u0027 oncontextmenu=\u0027return false;\u0027 onclick=\u0027click:budgetAllocation.editBudgetGrid\u0027\u003eView\u003c/a\u003e", "field": "Id", "encoded": true},
                //{ command: { text: "View Details",  title: " " }
                {
                    command: [{
                        name: "view",
                        // for click to work when there is template, add class "k-grid-[command.name]" to some element, otherwise the click handler will not be triggered
                        template: "<a href='' class='lbl-view k-grid-view'><span class='k-icon k-i-preview k-i-eye k-icon-24 k-i-view'></span>View</a>",
                        click(e) {
                            //kendo.alert("Settings clicked!");
                            // prevent page scroll position change
                            e.preventDefault();
                            // e.target is the DOM element representing the button
                            var tr = $(e.target).closest("tr"); // get the current table row (tr)
                            // get the data bound to the current table row
                            var data = this.dataItem(tr);
                            //console.log("Details for: " + data.Id);
                            _vvm.DisplayAllocationDetailPage(data);
                        }
                    }],
                    width: "120px"
                }
            ],
            "toolbar": ["excel"],
            "excel": { "fileName": "DepartmentBudget.xlsx", "filterable": true, "allPages": true, "proxyURL": "https://fms.mynoida.in/Budget/export" },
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
            "pageable": { "input": true, "buttonCount": 5, pageSizes: [50,100,500] }, resizable: true,
            "sortable": true, "filterable": true, "scrollable": { "height": "200px" },
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/SearchAllocatedBudgetAsDataSource", "data": dataToSend } },
                "pageSize": 50, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "group": [{ "field": "ProjectType" }],
                "schema": {
                    "data": "Data",
                    "total": "Total",
                    "model": {
                        "fields": {
                            "Id": { "type": "number" },
                            "DepartmentName": { "type": "string", "defaultValue": null },
                            "AccountHead": { "type": "string" },
                            "PrimaryAccount": { "type": "string", "defaultValue": null },
                            "IntermediateAccount": { "type": "string" },
                            "WorkCircle": { "type": "string" },
                            "WorkCode": { "type": "string" },
                            "Project": { "type": "string" },
                            "ProposedBudget": { "type": "number" },
                            "BudgetAmount": { "type": "number" },
                            "WorkCodeTypeId": { "type": "number" },
                            "LegacyAccountCode": { "type": "string" },
                            "WorkCodeDescription": { "type": "string" },
                            "ProjectType": {"type": "string"}
                        }
                    }
                }
            }
        });
    }

}