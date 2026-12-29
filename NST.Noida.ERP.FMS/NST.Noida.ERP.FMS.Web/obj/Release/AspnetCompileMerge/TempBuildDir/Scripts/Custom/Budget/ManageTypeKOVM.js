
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



var BudgetAllocation = function () {
    var self = this;

    self.budgetAllocationData = ko.observable(new AllocationPrototype());
    self.primaryBudgetAllocationDetailVM = ko.observableArray([]);
  
    self.DepartmentDropDown = ko.observableArray([]);
    self.ProjectTypeDropDown = ko.observableArray([]);
    self.ProjectCategoryDropDown = ko.observableArray([]);
    self.WorkCircleDropDown = ko.observableArray([]);
    self.WorkCodeDropDown = ko.observableArray([]);
    self.ProjectCodeDropDown = ko.observableArray([]);
    //self.IsVisible = ko.observable(false);
    self.IsRemainingDropDown = ko.observable(false);


    self.FinancialYears = ko.observableArray();
    self.IsWorkCodeExists = ko.observable(true);
    self.DataAsDataSource = ko.observable([]);

    self.DisplayBasicData = function (Id) {
        self.BindBudgetTypeComboBox();
        self.SearchBudgetAllocations();
    }

    self.BindBudgetTypeComboBox = function () {
        jQuery("#ComboBoxBudgetType").kendoComboBox({
            //"change": self.WorkCodeChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetBudgetTypeMasterAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "BudgetTypeName",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "BudgetTypeId",
            "placeholder": "--select type--"
        });
    }

    self.Back = function () {
        window.location.href = "/Budget/Index/198";
    }


    self.editBudgetGrid = function (budget) {
        var YearId = self.FinancialYear().Id();
        window.location.href = "/Budget/Edit?id=" + budget.Id + "&YearId=" + YearId;
    }


    self.SearchBudgetAllocations = function () {
        var dataToSend = self.budgetAllocationData();
        jQuery("#AllocatedBudged").kendoGrid({
            "columns": [
                { "title": "Id", "headerAttributes": { "data-field": "Id", "data-title": "Id" }, "hidden": true, "field": "Id", "encoded": true },
                { "title": "Id", "headerAttributes": { "data-field": "BudgetTypeId", "data-title": "BudgetTypeId" }, "field": "BudgetTypeId", "encoded": true, width: "120px" },
                { "title": "Budget Type", "headerAttributes": { "data-field": "BudgetTypeName", "data-title": "BudgetTypeName" }, "field": "BudgetTypeName", "encoded": true },
                { "title": "Status", "headerAttributes": { "data-field": "IsActive", "data-title": "IsActive" }, "field": "IsActive", "encoded": true, width: "120px" },
                { "title": "Description", "headerAttributes": { "data-field": "Description", "data-title": "Description" }, "field": "Description", "encoded": true },
                {
                    command: [{
                        name: "view",
                        // for click to work when there is template, add class "k-grid-[command.name]" to some element, otherwise the click handler will not be triggered
                        template: "<a href='' class='lbl-view k-grid-view'><span class='k-icon k-i-preview k-i-eye k-icon-24 k-i-view'></span>View</a>",
                        //template: "#if(BudgetAmount == '0') {#<div class='customClass'>View</div>#} else{#-- #}#",
                        click(e) {
                            //kendo.alert("Settings clicked!");
                            // prevent page scroll position change
                            e.preventDefault();
                            // e.target is the DOM element representing the button
                            var tr = $(e.target).closest("tr"); // get the current table row (tr)
                            // get the data bound to the current table row
                            var data = this.dataItem(tr);
                            //console.log("Details for: " + data.Id);
                            if (data.BudgetAmount == 0) {
                                kendo.alert("Budget is not allocated");
                            }
                            else {
                                budgetAllocation.editBudgetGrid(data);
                            }

                        }
                    }],
                    width: "120px"
                }
            ],
            "pageable": { "input": true, "buttonCount": 5, pageSizes: [10, 50, 100] }, resizable: true,
            "sortable": true, "filterable": true, "scrollable": { "height": "200px" }, //groupable: true,
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": "aspnetmvc-ajax",
                //"transport": { "read": { "url": "/Budget/GetBudgetTypeMasterAsDataSource", "data": dataToSend } },
                "transport": { "read": { "url": "/Budget/GetBudgetTypeMasterAsDataSource" } },
                "pageSize": 10, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                //"sort": [{ "field": "Id", "dir": "desc" }],
                "schema": {
                    "data": "Data",
                    "total": "Total",
                    "model": {
                        "fields": {
                            "Id": { "type": "number" },
                            "BudgetTypeId": { "type": "number" },
                            "BudgetTypeName": { "type": "string" },
                            "IsActive": { "type": "bool" },
                            "Description": { "type": "string" },
                            "ConfigId": { "type": "number" },
                            "RefId": { "type": "number" }
                        }
                    }
                }
            }
        });
    }

}