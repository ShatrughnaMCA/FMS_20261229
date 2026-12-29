var AllocationPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.BudgetId = ko.observable(35);
    self.FinancialYear = ko.observable("2024-25");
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
}


var BudgetAllocationVVM = function () {
    var self = this;
    self.BudgetVM = ko.observable(new AllocationPrototype());
    
    self.BudgetTypeDropDownList = ko.observableArray([]);
    
    self.ActivePage = ko.observable();

    self.DisplayBasicData = function () {
        self.BindFinancialYearList();
        self.BindDivisionDropDownList();
        self.BindWorkCodeComboBox();
        //self.BindProjectTypeDropDownList();
        self.BindBudgetTypeDropDownList();
        //self.BindProjectDetailDropDownList();

        self.SearchBudgetAllocations();
    }

    self.BindCurrentFinancialYear = function () {
        Common.Ajax('GET', '/Budget/GetFinancialYearList', {}, 'json', FinancialYearSuccessResponse);
        function FinancialYearSuccessResponse(response) {
            var fy = response.find(x => x.IsCurrentFinancialYear == true);

            self.BudgetVM().FinancialYear(fy.FYYearCode);
            self.BudgetVM().FinancialYearId(fy.Id);
            self.BudgetVM().BudgetId(fy.PrimaryBudgetId);
        }
    }

    self.BindFinancialYearList = function () {
        jQuery("#FinancialYearDropDownList").kendoDropDownList({
            "dataBound": self.FinancialYearDropDownDataBoundEvent,
            "change": self.SearchBudgetAllocations,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetFinanialYearListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "FYYearCode",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "FYYearCode",
            "optionLabel": "--select fy--"
        });
    }

    self.FinancialYearDropDownDataBoundEvent = function (e) {
        var _fy = e.sender.dataSource.data().find(x => x.IsCurrentFinancialYear == true);
        self.BudgetVM().FinancialYear(_fy.FYYearCode);
        self.BudgetVM().FinancialYearId(_fy.Id);
        self.BudgetVM().BudgetId(_fy.PrimaryBudgetId);
        //jQuery("#FinancialYearDropDownList").data("kendoDropDownList").dataSource.value(_fy.Id);
        //jQuery("#FinancialYearDropDownList").data("kendoDropDownList").dataSource.text(_fy.FYYearCode);
    }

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
    }
    
    self.BindWorkCodeComboBox = function () {
        jQuery("#WorkCodeComboBox").kendoComboBox({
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
            "placeholder": "--select work code--",
            "cascadeFrom": "DivisionDropDownList",
            "cascadeFromField" : "DivisionId"
        });
    }
    
    self.WorkCodeChangeEvent = function (e) {
        //if (e != "" && e != undefined) {
        //    // ko.mapping.fromJS(e.sender.dataSource._data.find(d => d.Id == e.sender._cascadedValue), {}, self.WorkCodeDropDown);
        //    var wc = e.sender.dataSource._data.find(d => d.Id == e.sender._cascadedValue);
        //    if (wc != undefined) {
        //        self.WorkCodeDescription(wc.WorkCodeDescription);
        //    }
        //    else {
        //        self.WorkCodeDescription('');
        //    }
        //}
        //else {
        //    self.WorkCodeDescription('');
        //}
        self.SearchBudgetAllocations();
    }

    self.BindBudgetTypeDropDownList = function () {
        Common.Ajax('GET', '/Budget/GetBudgetTypeMasterAsDataSource', {}, 'json', BindingBudgetTypeSuccessResponse);
        function BindingBudgetTypeSuccessResponse(response) {
            ko.mapping.fromJS(response.Data, {}, self.BudgetTypeDropDownList);
        }
    }
    

    self.Back = function () {
        window.location.href = "/Budget/Index/198";
    }

    self.RedirectToAction = function (budget) {
        if (budget.BudgetAmount == 0) {
            kendo.alert("Budget is not allocated!").element.getKendoAlert().title("Budget Allocation").center();
        }
        else {
            window.location.href = "/Budget/AllocationDetail?id=" + budget.Id + "&YearId=" + budget.FinancialYearId;
        }
    }
   
    self.SearchBudgetAllocations = function () {
        var dataToSend = self.BudgetVM();
        //self.BudgetVM().PrimaryBudgetId(self.FinancialYear().Id());
        jQuery("#AllocatedBudged").kendoGrid({
            "dataBound": self.AutoFitColumnDataBoundEvent,
            "toolbar": ["excel", "<a class='k-button text-uppercase' href='/Budget/Allocation' target='_blank' style='float:right;border-radius:0;'>Add Budget Allocation</a>"],
            "excel": { "fileName": "NoidaAllocatedBudget.xlsx", "proxyURL": "localhost", "filterable": true, "allPages": true },
            "columns": [
                { "title": "Id", "field": "Id", "encoded": true, "hidden": true, "headerAttributes": { "data-field": "Id", "data-title": "Id" } },
                { "title": "F-Year", "field": "FinancialYear", "encoded": true, "headerAttributes": { "data-field": "FinancialYear", "data-title": "FinancialYear" } },
                { "title": "Division", "field": "Division", "encoded": true, width: "130px", "headerAttributes": { "data-field": "Division", "data-title": "Division" }},
                { "title": "Budget Type", "field": "BudgetType", "encoded": true, width: "250px", "headerAttributes": { "data-field": "BudgetType", "data-title": "BudgetType" }},
                { "title": "Work Code", "field": "WorkCode", "encoded": true, width: "120px", "headerAttributes": { "data-field": "WorkCode", "data-title": "WorkCode" } },
                { "title": "Work Code Description", "field": "WorkCodeDescription", "encoded": true, width: "500px", "headerAttributes": { "data-field": "WorkCodeDescription", "data-title": "WorkCodeDescription" }},
                { "title": "Account Code", "field": "LegacyAccountCode", "encoded": true, width: "120px", "headerAttributes": { "data-field": "LegacyAccountCode", "data-title": "LegacyAccountCode" }},
                { "title": "Budget Amount", "field": "BudgetAmount", "encoded": true, width: "120px", culture: "en-IN", format: "{0:##,###}", "headerAttributes": { "data-field": "BudgetAmount", "data-title": "BudgetAmount" }, "attributes": { "class": "text-right" } },
                { "title": "Budget Balance", "field": "BudgetBalance", "encoded": true, width: "120px", culture: "en-IN", format: "{0:##,###}", "headerAttributes": { "data-field": "BudgetBalance", "data-title": "BudgetBalance" }, "attributes": { "class": "text-right" } },
                { "title": "Ledger Type", "field": "BudgetType", "encoded": true, width: "120px", "headerAttributes": { "data-field": "BudgetType", "data-title": "BudgetType" } },
                { "title": "Ledger Id", "field": "LedgerId", "encoded": true, width: "100px", culture: "en-IN", "headerAttributes": { "data-field": "LedgerId", "data-title": "LedgerId" }, "attributes": { "class": "text-right" } },
                { "title": "Ledger Name", "field": "LedgerName", "encoded": true, width: "250px", "headerAttributes": { "data-field": "LedgerName", "data-title": "LedgerName" }},
                //{ "title": " ", "field": "Id", "headerAttributes": { "data-field": "Id", "data-title": "Id" }, "template": "<a href='' class='lbl-view k-grid-view'>Action</a>"  },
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
                            //if (data.BudgetAmount == 0) {
                            //    kendo.alert("Budget is not allocated");
                            //}
                            //else {
                            //    _vvm.RedirectToAction(data);
                            //}
                            _vvm.RedirectToAction(data);
                        }
                    }],
                    width: "120px"
                }
            ],
            "groupable": true,
            "pageable": { "input": true, "buttonCount": 5, pageSizes: [10, 50, 100,200,500,1000] }, resizable: true,
            "sortable": true, "filterable": true, "scrollable": { "height": "200px" }, //groupable: true,
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/SearchAllocatedBudgetAsDataSource", "data": dataToSend } },
                "pageSize": 10, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [], 
                //"sort": [{ "field": "Id", "dir": "desc" }],
                "schema": {
                    "data": "Data",
                    "total": "Total",
                    "model": {
                        "fields": {
                            "Id": { "type": "number" },
                            "FinancialYear": { "type": "string", "defaultValue": null },
                            "Division": { "type": "string" },
                            "WorkCode": { "type": "string" },
                            "ProjectType": { "type": "string" },
                            "BudgetAmount": { "type": "number" },
                            "WorkCodeTypeId": { "type": "number" },
                            "LegacyAccountCode": { "type": "string" },
                            "WorkCodeDescription": { "type": "string" },
                            "BudgetBalance": { "type": "number" },
                            "LedgerId": { "type": "number" },
                            "LedgerName": { "type": "string" },
                            "BudgetType": { "type": "string" }
                        }
                    }
                }
            }
        });
    }

    self.AutoFitColumnDataBoundEvent = function (e) {
        for (var i = 0; i < this.columns.length; i++) {
            this.autoFitColumn(i);
        }
    }

}