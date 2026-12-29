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
    self.StatusId = ko.observable(1);
    self.ApproverId = ko.observable(1241);
    self.ApproverLevelId = ko.observable(4);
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
    self.BudgetVM = ko.observable(new AllocationPrototype());

    self.BudgetTypeList = ko.observableArray([]);
    self.BudgetAllocationList = ko.observableArray([]);

    self.ActivePage = ko.observable();

    self.InitializeAllocationPage = function () {
        self.ActivePage("Allocation");
        self.BindCurrentFinancialYear();
        self.BindDepartmentDropDownList();
        self.BindDivisionDropDownList();
        self.BindBudgetTypeDropDownList();
        self.BindWorkCodeComboBox();
    };

    self.InitializeAllocationDetailPage = function (_budget) {
        self.ActivePage("AllocationDetail");
        if (_budget != undefined) {
            self.BindBudgetAllocationDetail(_budget);
        }

    };

    self.InitializeWorkCodeExpenseDetailPage = function (_vvm) {
        self.ActivePage("WorkCodeExpenseDetail");
        self.BindCurrentFinancialYear();
        self.BindFinancialYearDropDownList();
                     
        //if (_budget != undefined) {
        //    self.BindBudgetAllocationDetail(_budget);
        //}

    };

    self.BindCurrentFinancialYear = function () {
        Common.Ajax('GET', '/Budget/GetFinancialYearList', {}, 'json', FinancialYearSuccessResponse);
        function FinancialYearSuccessResponse(response) {
            var fy = response.find(x => x.IsCurrentFinancialYear == true);

            self.BudgetVM().FinancialYear(fy.FYYearCode);
            self.BudgetVM().FinancialYearId(fy.Id);
            self.BudgetVM().BudgetId(fy.PrimaryBudgetId);
        }
    };

    self.BindFinancialYearDropDownList = function () {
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
        self.BudgetVM().FinancialYear(_fy.FinancialYear);
        self.BudgetVM().FinancialYearId(_fy.FinancialYearId);
        self.BudgetVM().BudgetId(_fy.PrimaryBudgetId);
        if (self.ActivePage() == "WorkCodeExpenseDetail") {
            jQuery("#FinancialYearDropDownList").data("kendoDropDownList").value(_fy.FinancialYearId);
            jQuery("#FinancialYearDropDownList").data("kendoDropDownList").text(_fy.FinancialYear);
            //self.BudgetVM().WorkCodeId(workid);
            //self.BudgetVM().FinancialYear(_fy.FinancialYear);
            //self.BindBudgetAllocationDetail(self.BudgetVM());
            jQuery("#Expense-K-Grid").data("kendoGrid").dataSource.read();
        }
    };

    self.FinancialYearDropDownChangeEvent = function (e) {
        if (self.ActivePage() == "WorkCodeExpenseDetail") {
            jQuery("#Expense-K-Grid").data("kendoGrid").dataSource.read();
        }
    };

    self.BindDepartmentDropDownList = function () {
        jQuery("#DepartmentDropDownList").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetDepartmentListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Department",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "DepartmentId",
            "optionLabel": "--select department--"
        });
    };

    self.BindDivisionDropDownList = function () {
        jQuery("#DivisionDropDownList").kendoDropDownList({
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
            "optionLabel": "--select division--",
            "cascadeFrom": "DepartmentDropDownList",
            "cascadeFromField": "DepartmentId"
        });
    };

    self.BindWorkCodeComboBox = function () {
        jQuery("#WorkCodeComboBox").kendoComboBox({
            "change": self.WorkCodeComboBoxChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetWorkCodeListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "WorkCode",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "Id",
            "placeholder": "--select workcode--",
            "cascadeFrom": "DivisionDropDownList",
            "cascadeFromField": "DivisionId"
        });
    };

    self.WorkCodeComboBoxChangeEvent = function (e) {
        var _wcid = e.sender._cascadedValue;
        var _WC = e.sender.dataSource.data().find(x => x.Id == _wcid);
        if (_WC != undefined) {
            self.BudgetVM().WorkCode(_WC.WorkCode);
            self.BudgetVM().BudgetTypeId(_WC.BudgetTypeId);
            self.BudgetVM().WorkCodeDescription(_WC.WorkCodeDescription);
            self.BudgetVM().BudgetType(_WC.BudgetType);
            self.BudgetVM().Remarks(_WC.WorkCodeDescription);
        }
        else {
            self.BudgetVM().WorkCode('');
            self.BudgetVM().BudgetTypeId('');
            self.BudgetVM().WorkCodeDescription('');
            self.BudgetVM().Remarks('');
        }
    };

    self.BindBudgetTypeDropDownList = function () {
        Common.Ajax('GET', '/Budget/GetBudgetTypeMasterAsDataSource', {}, 'json', BindingBudgetTypeSuccessResponse);
        function BindingBudgetTypeSuccessResponse(response) {
            ko.mapping.fromJS(response.Data, {}, self.BudgetTypeList);
        }
    };

    self.BindBudgetAllocationDetail = function (_budget) {
        if (_budget != undefined) {
            $.ajax({
                url: '/Budget/GetBudgetDetailsById',
                data: JSON.stringify({ model: _budget }),
                contentType: 'application/json; charset=utf-8',
                type: 'POST',
                success: function (response) {
                    ko.mapping.fromJS(response, {}, self.BudgetVM);
                },
                error: function () {
                    // do something
                }
            });
        }
    };

    self.AllocateWorkCodeBudget = function () {
        if ($("#BudgetContainer").validationEngine('validate', { validateNonVisibleFields: false })) {
            var _wcbudget = new AllocationPrototype();
            ko.mapping.fromJS(self.BudgetVM(), {}, _wcbudget);
            self.BudgetAllocationList.push(_wcbudget);
        }
    };

    self.RemoveWorkCodeBudget = function (data) {
        if (data != null && data != undefined) {
            if (self.BudgetAllocationList != null && self.BudgetAllocationList != undefined) {
                self.BudgetAllocationList.remove(data);
            }
        }
    };

    self.SaveAllocatedBudget = function () {
        if (self.BudgetAllocationList().length > 0) {
            var url = '/Budget/SaveBudgetAllocationDetail';
            var dataToPost = ko.toJSON(self.BudgetAllocationList());
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveAllocatedBudgetResponse);
        }
    };
    self.SaveAllocatedBudgetResponse = function (response) {
        if (response != null) {
            if (response.Status == "SUCCESS") {
                Common.DisplaySuccess("Budget saved successfully.");
                self.BudgetAllocationList.removeAll();
            } else {
                Common.DisplayError("Provider failed to save budget, try again.");
            }
        }
        else {
            Common.DisplayError('Network Error!');
        }
    };

    self.AmountFormatted = function (amount) {
        if (amount != undefined && amount != null && amount > 0) {
            return amount.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ',');
        }
        else {
            return 0;
        }
    };

    self.DisplayWorkCodeExpenseDetail = function () {
        window.location.href = '/Budget/WorkCodeExpenseDetail?workcodeid=' + _vvm.BudgetVM().WorkCodeId() + '&workcode=' + _vvm.BudgetVM().WorkCode();
    };

    self.AutoFitColumnDataBoundEvent = function (e) {
        for (var i = 0; i < this.columns.length; i++) {
            this.autoFitColumn(i);
        }
    };

    self.FilterSearchParameterForBudget = function () {
        //self.BudgetVM().FinancialYearId(self.FinancialYear().Id());
        return ko.toJS(self.BudgetVM());
    };

    self.SearchBudgetAllocations = function () {
        //var dataToSend = self.budgetAllocationData();
        jQuery("#AllocatedBudged").kendoGrid({
            "dataBound": self.AutoFitColumnDataBoundEvent,
            "columns": [
                { "title": "Id", "headerAttributes": { "data-field": "Id", "data-title": "Id" }, "hidden": true, "field": "Id", "encoded": true },
                { "title": "Department", "headerAttributes": { "data-field": "DepartmentName", "data-title": "DepartmentName" }, "hidden": true, "field": "DepartmentName", "encoded": true },
                { "title": "Ac Head", "headerAttributes": { "data-field": "AccountHead", "data-title": "AccountHead" }, "hidden": true, "field": "AccountHead", "encoded": true },
                { "title": "Pr Account", "headerAttributes": { "data-field": "PrimaryAccount", "data-title": "PrimaryAccount" }, "hidden": true, "field": "PrimaryAccount", "encoded": true },
                { "title": "Sec Account", "headerAttributes": { "data-field": "IntermediateAccount", "data-title": "IntermediateAccount" }, "hidden": true, "field": "IntermediateAccount", "encoded": true },
                { "title": "Division", "headerAttributes": { "data-field": "WorkCircle", "data-title": "WorkCircle" }, "field": "WorkCircle", "encoded": true, width: "150px" },
                { "title": "Budget Type", "headerAttributes": { "data-field": "ProjectType", "data-title": "ProjectType" }, "field": "ProjectType", "encoded": true, width: "170px" },
                { "title": "Work Code", "headerAttributes": { "data-field": "WorkCode", "data-title": "WorkCode" }, "field": "WorkCode", "encoded": true, width: "120px" },
                { "title": "Work Code Description", "headerAttributes": { "data-field": "WorkCodeDescription", "data-title": "WorkCodeDescription" }, "field": "WorkCodeDescription", "encoded": true },
                //{ "title": "Proposed Budget", "headerAttributes": { "data-field": "ProposedBudget", "data-title": "ProposedBudget" }, "field": "ProposedBudget", "encoded": true, width: "150px"},
                { "title": "Proposed Budget", "headerAttributes": { "data-field": "ProposedBudget", "data-title": "ProposedBudget" }, "field": "ProposedBudget", "encoded": true, width: "150px", culture: "en-IN", format: "{0:##,###}", "attributes": { "class": "text-right" } },
                { "title": "Revised Budget", "headerAttributes": { "data-field": "BudgetAmount", "data-title": "BudgetAmount" }, "field": "BudgetAmount", "encoded": true, width: "150px", culture: "en-IN", format: "{0:##,###}", "attributes": { "class": "text-right" } },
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
                "transport": { "read": { "url": "/Budget/SearchAllocatedBudgetAsDataSource", "data": self.FilterSearchParameterForBudget } },
                "pageSize": 10, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                //"sort": [{ "field": "Id", "dir": "desc" }],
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
                            "ProjectType": { "type": "string" },
                            "BudgetAmount": { "type": "number" },
                            "WorkCodeTypeId": { "type": "number" },
                            "LegacyAccountCode": { "type": "string" },
                            "WorkCodeDescription": { "type": "string" }
                        }
                    }
                }
            }
        });
    };

};