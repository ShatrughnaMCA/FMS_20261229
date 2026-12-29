var AllocationPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.BudgetId = ko.observable(44);
    self.FinancialYear = ko.observable("2026-27");
    self.DepartmentId = ko.observable();
    self.DivisionId = ko.observable();
    self.BudgetTypeId = ko.observable();
    self.WorkCodeId = ko.observable();
    self.ApprovedAmount = ko.observable();
    self.RevisedAmount = ko.observable();
    self.CutoffAmount = ko.observable();
    self.BudgetAmount = ko.observable();
    self.IsActive = ko.observable();
    self.StatusId = ko.observable();
    self.ApproverId = ko.observable();
    self.ApproverLevelId = ko.observable();
    self.ApprovalDate = ko.observable();
    self.IsBudgetClosed = ko.observable();
    self.ClosureDate = ko.observable();
    self.Description = ko.observable();
    self.Remarks = ko.observable();

    self.FinancialYearId = ko.observable();
    self.Department = ko.observable();
    self.Division = ko.observable();
    self.BudgetType = ko.observable();
    self.WorkCode = ko.observable();
    self.WorkCodeDescription = ko.observable();
    self.WorkCodeTypeId = ko.observable();
    self.Approver = ko.observable();
    self.ApproverLevel = ko.observable();
    self.LedgerId = ko.observable();
    self.LedgerName = ko.observable();
    self.Status = ko.observable();
    self.Message = ko.observable();

    self.WorkCodeBudget = ko.observable();
    self.BudgetBalance = ko.observable();
    self.BudgetExpense = ko.observable();
    self.EstimatedExpense = ko.observable();
    self.EstimatedBalance = ko.observable();

    self.ActionTypeId = ko.observable();
    self.ActionType = ko.observable();
    self.ReturnTypeId = ko.observable();
    self.ReturnType = ko.observable();
    self.FilterTypeId = ko.observable();
    self.FilterType = ko.observable();
};

var BudgetAllocationVVM = function () {
    var self = this;
    self.AllocationVM = ko.observable(new AllocationPrototype());
    //self.primaryBudgetAllocationDetailVM = ko.observableArray([]);
    //self.WorkCode = ko.observable(new WorkCodePrototype());

    self.FinancialYearList = ko.observableArray([]);
    self.DepartmentDropDown = ko.observableArray([]);
    self.WorkCircleDropDown = ko.observableArray([]);
    self.WorkCodeDropDown = ko.observableArray([]);
    self.ProjectTypeDropDown = ko.observableArray([]);
    self.BudgetTypeDropDown = ko.observableArray([]);

    self.ActivePage = ko.observable();
    self.DisplayBasicData = function (Id) {
        self.BindFinancialYearList();
        self.BindDivisionDropDownList();

        self.BindDepartmentDropDownList();
        self.BindWorkCodeComboBox();
        //self.BindProjectTypeDropDownList();
        self.BindBudgetTypeDropDownList();
        self.SearchBudgetAllocations();
    };

    self.InitializeManagePage = function (Id) {
        self.ActivePage("Manage");
        self.BindFinancialYearList();
        self.BindDivisionDropDownList();

        self.BindDepartmentDropDownList();
        self.BindWorkCodeComboBox();
        //self.BindProjectTypeDropDownList();
        self.BindBudgetTypeDropDownList();
        self.SearchBudgetAllocations();
    };

    self.Back = function () {
        window.location.href = "/Budget/Index/198";
    };

    self.BindFinancialYearList = function () {
        jQuery("#FinancialYearDropDownList").kendoDropDownList({
            "dataBound": self.FinancialYearDropDownDataBoundEvent,
            "change": self.FinancialYearDropDownChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetFinancialYearListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "FinancialYear",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "FinancialYear",
            "optionLabel": "--select fy--"
        });
    };

    self.FinancialYearDropDownDataBoundEvent = function (e) {
        var _fy = e.sender.dataSource.data().find(x => x.IsCurrentFinancialYear == true);
        self.AllocationVM().FinancialYear(_fy.FinancialYear);
        self.AllocationVM().FinancialYearId(_fy.FinancialYearId);
        self.AllocationVM().BudgetId(_fy.PrimaryBudgetId);
        if (self.ActivePage() == "Manage") {
            jQuery("#FinancialYearDropDownList").data("kendoDropDownList").value(_fy.FinancialYearId);
            jQuery("#FinancialYearDropDownList").data("kendoDropDownList").text(_fy.FinancialYear);
            self.SearchBudgetAllocations();
        }       
    };

    self.FinancialYearDropDownChangeEvent = function (e) {
        self.SearchBudgetAllocations();
    };

    self.BindDepartmentDropDownList = function () {
        Common.Ajax('GET', '/Budget/GetDepartmentListAsDataSource', {}, 'json', BindingDepartmentSuccessHandler);
        function BindingDepartmentSuccessHandler(response) {
            ko.mapping.fromJS(response.Data, {}, self.DepartmentDropDown);
        }
    };


    self.BindDivisionDropDownList = function () {
        jQuery("#DivisionDropDownList").kendoDropDownList({
            "change": self.SearchBudgetAllocations,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetDivisionListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Division",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "DivisionId",
            "optionLabel": "--select division--"
        });
    };

    self.AllocationVM().BudgetTypeId.subscribe(function (item) {
        if (item != "" && !isNaN(item) && item != null) {
            self.AllocationVM().ProjectTypeId(item);
        }
        else {
            self.AllocationVM().ProjectTypeId('');
        }
        self.SearchBudgetAllocations();
    });

    self.BindWorkCodeComboBox = function () {
        jQuery("#ComboBoxWorkCode").kendoComboBox({
            "change": self.WorkCodeChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetWorkCodeListAsDataSource", "data": self.FilterWorkCodeByDepartment } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "WorkCode",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "Id",
            "placeholder": "--select work code--"
        });
    };

    self.FilterWorkCodeByDepartment = function () {
        return {
            DepartmentId: self.AllocationVM().DepartmentId(),
            DivisionId: self.AllocationVM().DivisionId()
        };
    };

    self.WorkCodeChangeEvent = function (e) {
        self.SearchBudgetAllocations();
    };

    self.BindProjectTypeDropDownList = function () {
        Common.Ajax('GET', '/Budget/GetProjectTypeListAsDataSource', {}, 'json', BindingProjectTypeSuccessHandler);
        function BindingProjectTypeSuccessHandler(response) {
            ko.mapping.fromJS(response.Data, {}, self.ProjectTypeDropDown);
        }
    };

    self.BindBudgetTypeDropDownList = function () {
        Common.Ajax('GET', '/Budget/GetBudgetTypeMasterAsDataSource', {}, 'json', BindingBudgetTypeSuccessResponse);
        function BindingBudgetTypeSuccessResponse(response) {
            ko.mapping.fromJS(response.Data, {}, self.BudgetTypeDropDown);
        }
    }

    self.RedirectToAction = function (budget) {
        window.location.href = "/Budget/AllocationDetail?id=" + budget.Id + "&YearId=" + budget.FinancialYearId;
    }

    self.FilterBudgetSearchParameter = function () {
        return ko.toJS(self.AllocationVM());
    }

    self.AutoFitColumnDataBoundEvent = function (e) {
        for (var i = 0; i < this.columns.length; i++) {
            this.autoFitColumn(i);
        }
    }

    self.SearchBudgetAllocations = function () {
        //var dataToSend = self.AllocationVM();
        jQuery("#AllocatedBudged").kendoGrid({
            "dataBound": self.AutoFitColumnDataBoundEvent,
            "columns": [
                { "title": "Id", "headerAttributes": { "data-field": "Id", "data-title": "Id" }, "hidden": true, "field": "Id", "encoded": true },
                { "title": "Department", "headerAttributes": { "data-field": "Department", "data-title": "Department" }, "hidden": true, "field": "Department", "encoded": true },
                { "title": "Division", "headerAttributes": { "data-field": "Division", "data-title": "Division" }, "field": "Division", "encoded": true, width: "150px" },
                { "title": "Budget Type", "headerAttributes": { "data-field": "BudgetType", "data-title": "BudgetType" }, "field": "BudgetType", "encoded": true, width: "170px" },
                { "title": "Work Code", "headerAttributes": { "data-field": "WorkCode", "data-title": "WorkCode" }, "field": "WorkCode", "encoded": true, width: "120px" },
                { "title": "Work Code Description", "headerAttributes": { "data-field": "WorkCodeDescription", "data-title": "WorkCodeDescription" }, "field": "WorkCodeDescription", "encoded": true },
                //{ "title": "Account Code", "headerAttributes": { "data-field": "LegacyAccountCode", "data-title": "LegacyAccountCode" }, "field": "LegacyAccountCode", "encoded": true, width: "150px" },
                { "title": "Approved Budget", "headerAttributes": { "data-field": "ApprovedAmount", "data-title": "ApprovedAmount" }, "field": "ApprovedAmount", "encoded": true, width: "150px", culture: "en-IN", format: "{0:##,###}", "attributes": { "class": "text-right" } },
                { "title": "Budget Amount", "headerAttributes": { "data-field": "BudgetAmount", "data-title": "BudgetAmount" }, "field": "BudgetAmount", "encoded": true, width: "150px", culture: "en-IN", format: "{0:##,###}", "attributes": { "class": "text-right" } },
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
                                //kendo.alert("Budget is not allocated");
                            }
                            else {
                                self.RedirectToAction(data);
                            }
                        }
                    }],
                    width: "120px"
                }
            ],
            "pageable": { "input": true, "buttonCount": 5, pageSizes: [10, 50, 500,1000] }, resizable: true,
            "sortable": true, "filterable": true, "scrollable": { "height": "200px" }, //groupable: true,
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetAllocatedBudgetAsDataSource", "data": self.FilterBudgetSearchParameter } },
                "pageSize": 10, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                //"sort": [{ "field": "Id", "dir": "desc" }],
                "schema": {
                    "data": "Data",
                    "total": "Total",
                    "model": {
                        "fields": {
                            "Id": { "type": "number" },
                            "Department": { "type": "string", "defaultValue": null },
                            "Division": { "type": "string" },
                            "WorkCode": { "type": "string" },
                            "BudgetType": { "type": "string" },
                            "BudgetAmount": { "type": "number" },
                            "WorkCodeTypeId": { "type": "number" },
                            "LegacyAccountCode": { "type": "string" },
                            "WorkCodeDescription": { "type": "string" }
                        }
                    }
                }
            }
        });
    }

}