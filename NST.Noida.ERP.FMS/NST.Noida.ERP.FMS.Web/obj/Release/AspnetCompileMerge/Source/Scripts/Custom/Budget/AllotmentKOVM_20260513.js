var AllocationPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.PrimaryBudgetId = ko.observable(34);
    self.DepartmentId = ko.observable();
    self.TypeId = ko.observable();
    self.WorkCircleId = ko.observable();
    self.WorkCodeId = ko.observable();
    self.ProjectId = ko.observable();
    self.ProposedBudget = ko.observable();
    self.BudgetAmount = ko.observable();
    self.RevisedBudget = ko.observable();
    self.CutOffBudget = ko.observable();
    self.IsActive = ko.observable(true);
    self.ProjectTypeId = ko.observable();
    self.ProjectTypeName = ko.observable();
    self.IsChargableAccount = ko.observable(false);
    self.BudgetClosed = ko.observable(false); // Is Budget Closed
    self.ClosureDate = ko.observable();

    self.IsBudgetClosed = ko.observable(false);
    self.FinancialYearId = ko.observable();
    self.FinancialYear = ko.observable("2026-27");
    self.TotalBudgetAmount = ko.observable();
    self.TotalBudgetBalance = ko.observable();
    self.WorkCodeDescription = ko.observable();
    self.BudgetTypeId = ko.observable();
    self.BudgetType = ko.observable();
    self.WorkCode = ko.observable();

    self.ActionType = ko.observable("ADD");
};


var BudgetAllocationVVM = function () {
    var self = this;
    self.AllocationVM = ko.observable(new AllocationPrototype());
    self.BudgetAllocationList = ko.observableArray([]);

    self.IsWorkCodeExists = ko.observable(true);
    self.FinancialYear = ko.observable();
    self.WorkCodeDescription = ko.observable();
    self.AuthorityTotalBudget = ko.observable();
    self.AuthorityBudgetBalance = ko.observable();
    self.FinancialYearList = ko.observableArray([]);

    self.DepartmentDropDown = ko.observableArray([]);
    self.WorkCircleDropDown = ko.observableArray([]);
    self.WorkCodeDropDown = ko.observableArray([]);
    self.BudgetTypeDropDown = ko.observableArray([]);

    self.ProjectTypeDropDown = ko.observableArray([]);
    self.ProjectCodeDropDown = ko.observableArray([]);

    self.InitializeBasicData = function () {
        self.BindFinancialYearDropDownList();
        self.BindFinancialYearList();
        self.BindDepartmentDropDownList();
        //self.BindWorkCodeDropDownList();
        self.BindWorkCodeComboBox();
        self.BindBudgetTypeDropDownList();

        self.BindProjectTypeDropDownList();
        //self.BindProjectDetailDropDownList();

        //self.SearchBudgetAllocations();
    };

    self.BindCurrentFinancialYear = function () {
        $.get("/Common/GetFinancialYearListAsDataSource", function (data, status) {
            var currentFY = data.Data.find(x => x.IsCurrentFinancialYear == true).FYYearCode;
            var fyIndex = data.Data.findIndex(x => x.IsCurrentFinancialYear == true);
            self.FinancialYear(currentFY);
            self.AllocationVM().FinancialYear(currentFY);
        });
    };

    self.BindFinancialYearDropDownList = function () {
        jQuery("#FinancialYearDropDownList").kendoDropDownList({
            "dataBound": self.FinancialYearDropDownListDataBoundEvent,
            //"change": self.FinancialYearDropDownListChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetFinanialYearListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "FYYearCode",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "FYYearCode",
            "optionLabel": "--select--",
            "cascade": self.VoucherDropDownListCascadeEvent
        });
    };

    self.FinancialYearDropDownListDataBoundEvent = function (e) {
        var _FY = e.sender.dataSource.data().find(x => x.IsCurrentFinancialYear == true);
        self.AllocationVM().FinancialYear(_FY.FYYearCode);
        self.AllocationVM().PrimaryBudgetId(_FY.PrimaryBudgetId);
        jQuery("#FinancialYearDropDownList").data("kendoDropDownList").value(_FY.FYYearCode);
    };

    self.BindFinancialYearList = function () {
        Common.Ajax('GET', '/Budget/GetFinancialYearList', {}, 'json', BindingFinancialYearListSuccessHandler);
        function BindingFinancialYearListSuccessHandler(response) {
            ko.mapping.fromJS(response, {}, self.FinancialYearList);
            //$("#DDLFinancialYearList").data("kendoDropDownList").value("2023-24");
        }
    };

    self.AllocationVM().FinancialYear.subscribe(function (item) {
        if (item != "" && item != undefined && item != null) {
            var fy = self.FinancialYearList().find(f => f.FYYearCode() == item);
            if (fy != undefined && fy != null) {
                self.AllocationVM().PrimaryBudgetId(fy.PrimaryBudgetId());
                //self.AuthorityTotalBudget(fy.NoidaBudgetAmount());
            }
            else {
                self.AllocationVM().PrimaryBudgetId(35);
                //self.AuthorityTotalBudget("");
            }
        }
        //self.SearchBudgetAllocations();
    });

    self.BindDepartmentDropDownList = function () {
        Common.Ajax('GET', '/Budget/GetDepartmentListAsDataSource', {}, 'json', BindingDepartmentSuccessHandler);
        function BindingDepartmentSuccessHandler(response) {
            ko.mapping.fromJS(response.Data, {}, self.DepartmentDropDown);
        }
    };

    self.AllocationVM().DepartmentId.subscribe(function (item) {
        if (item != "" && !isNaN(item) && item != null) {
            Common.Ajax('GET', '/Budget/GetDivisionListAsDataSource', { DepartmentId: item }, 'json', WorkCircleDropDownSuccessHandler);
            function WorkCircleDropDownSuccessHandler(response) {
                ko.mapping.fromJS(response.Data, {}, self.WorkCircleDropDown);
            }
        }
        //self.SearchBudgetAllocations();
    });

    self.BindDivisionDropDownList = function () {
        jQuery("#DivisionDropDownList").kendoDropDownList({
            "dataBound": self.DivisionDropDownListDataBoundEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetFinanialYearListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "FYYearCode",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "FYYearCode",
            "optionLabel": "--select--",
            "cascade": self.VoucherDropDownListCascadeEvent
        });
    };

    self.AllocationVM().WorkCircleId.subscribe(function (item) {
        //self.SearchBudgetAllocations();
    });

    self.AllocationVM().TypeId.subscribe(function (item) {
        if (item != "" && !isNaN(item) && item != null) {
            self.AllocationVM().ProjectTypeId(item);
        }
        else {
            self.AllocationVM().ProjectTypeId('');
        }
        //self.SearchBudgetAllocations();
        jQuery("#ComboBoxWorkCode").data("kendoComboBox").dataSource.read();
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
            "placeholder": "--select work code--",
            "cascade": self.WorkCodeCascadeEvent
        });
    };

    self.WorkCodeCascadeEvent = function () {
        var _division = $('#DivisionDropDownList').val();
        var _budgetType = $('#BudgetTypeDropDownList').val();
        var _WC = jQuery("#ComboBoxWorkCode").data("kendoComboBox");
        if (_division && _budgetType) { //check if parents have value
            _WC.enable(true); //enable the widget
            _WC.dataSource.filter([ //filter the dataSource
                { field: "DivisionId", operator: "eq", value: parseInt(_division) },
                { field: "BudgetTypeId", operator: "eq", value: parseInt(_budgetType) }
            ]);
        } else {
            //model.value(""); //clear the value
            _WC.enable(false); //disable the widget
        }
    };

    self.FilterWorkCodeByDepartment = function () {
        return {
            DepartmentId: self.AllocationVM().DepartmentId(),
            DivisionId: self.AllocationVM().WorkCircleId(),
            BudgetTypeId: self.AllocationVM().TypeId()
        };
    };

    self.WorkCodeChangeEvent = function (e) {
        if (e != "" && e != undefined) {

            var wc = e.sender.dataSource._data.find(d => d.Id == e.sender._cascadedValue);
            if (wc != undefined) {
                self.WorkCodeDescription(wc.WorkCodeDescription);
                Common.Ajax('GET', '/Budget/GetAllocatedBudgetDetailById', { PrimaryBudgetId: self.AllocationVM().PrimaryBudgetId(), WorkCodeId: self.AllocationVM().WorkCodeId() }, 'json', WorkCodeEventSuccessHandler);
                function WorkCodeEventSuccessHandler(response) {
                    if (response != null) {
                        self.AllocationVM().ProposedBudget(response.ProposedBudget);
                        self.AllocationVM().BudgetAmount(response.BudgetAmount);
                        self.AllocationVM().RevisedBudget(response.RevisedBudget);
                        self.AllocationVM().CutOffBudget(response.CutOffBudget);
                        self.AllocationVM().WorkCodeDescription(response.WorkCodeDescription);
                    }
                    else {
                        self.AllocationVM().ProposedBudget('');
                        self.AllocationVM().BudgetAmount('');
                        self.AllocationVM().RevisedBudget('');
                        self.AllocationVM().CutOffBudget('');
                        self.AllocationVM().WorkCodeDescription('');
                    }
                }
            }
            else {
                self.WorkCodeDescription('');
                self.AllocationVM().ProposedBudget('');
                self.AllocationVM().BudgetAmount('');
                self.AllocationVM().RevisedBudget('');
                self.AllocationVM().CutOffBudget('');
                self.AllocationVM().WorkCodeDescription('');
            }
        }
        else {
            self.WorkCodeDescription('');
        }
        self.SearchBudgetAllocations();
    };

    self.BindBudgetTypeDropDownList = function () {
        Common.Ajax('GET', '/Budget/GetBudgetTypeMasterAsDataSource', {}, 'json', BindingBudgetTypeSuccessResponse);
        function BindingBudgetTypeSuccessResponse(response) {
            ko.mapping.fromJS(response.Data, {}, self.BudgetTypeDropDown);
        }
    };

    self.BindProjectTypeDropDownList = function () {
        Common.Ajax('GET', '/Budget/GetProjectTypeListAsDataSource', {}, 'json', BindingProjectTypeSuccessHandler);
        function BindingProjectTypeSuccessHandler(response) {
            ko.mapping.fromJS(response.Data, {}, self.ProjectTypeDropDown);
        }
    };

    self.BackToGrid = function () {
        window.location.href = "/Budget/AllocationGrid";
    };

    self.AddWorkCodeBudget = function () {
        var _budgetType = $('#BudgetTypeDropDownList').data("kendoDropDownList").text();
        var _workcode = $('#ComboBoxWorkCode').data("kendoComboBox").text();
        self.AllocationVM().BudgetType(_budgetType);
        self.AllocationVM().WorkCode(_workcode);
        var _budget = new AllocationPrototype();
        ko.mapping.fromJS(self.AllocationVM(), {}, _budget);
        self.BudgetAllocationList.push(_budget);
    };

    self.RemoveWorkCodeBudget = function (budget) {
        self.BudgetAllocationList.remove(budget);
    };

    self.SaveAllocatedBudget = function () {
        //if ($("#BudgetContainer").validationEngine('validate', { validateNonVisibleFields: false })) {
        //    //var url = '/Budget/SaveBudgetAllocationData';
        //    var url = '/Budget/SaveBudgetAllocationByDepartmentOrDivision';
        //    var dataToPost = ko.toJSON(self.AllocationVM());
        //    Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveAllocatedBudgetResponse);
        //}
        //else {
        //    $("#BudgetContainer").validationEngine({});
        //}

        var url = '/Budget/SaveBudgetAllotment';
        var dataToPost = ko.toJSON(self.BudgetAllocationList());
        Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveAllocatedBudgetResponse);
    };

    self.SaveAllocatedBudgetResponse = function (response) {
        if (response != null) {
            if (response.ReturnType == "SUCCESS") {
                Common.DisplaySuccess("Budget saved successfully.");
                //jQuery("#AllocatedBudged").data("kendoGrid").dataSource.read();
            } else {
                Common.DisplayError("Provider failed to save budget, try again.");
            }
        }
        else {
            Common.DisplayError('Network Error!');
        }
    };

    self.DisplayAllocationDetail = function (budget) {
        window.location.href = "/Budget/AllocationDetail?id=" + budget.Id + "&YearId=" + budget.FinancialYearId;
    };

    self.FilterBudgetSearchParameter = function () {
        return ko.toJS(self.AllocationVM());
    };

    self.SearchBudgetAllocations = function () {
        //var dataToSend = self.AllocationVM();
        jQuery("#AllocatedBudged").kendoGrid({
            "dataBound": self.AutoFitColumnDataBoundEvent,
            "columns": [
                { "title": "Id", "field": "Id", "hidden": true, "encoded": true, "headerAttributes": { "data-field": "Id", "data-title": "Id" } },
                { "title": "Department", "field": "DepartmentName", "hidden": true, "encoded": true, "headerAttributes": { "data-field": "DepartmentName", "data-title": "DepartmentName" } },
                { "title": "Department", "field": "WorkCircle", "encoded": true, width: "150px", "headerAttributes": { "data-field": "WorkCircle", "data-title": "WorkCircle" } },
                { "title": "Budget Type", "field": "ProjectType", "encoded": true, width: "170px", "headerAttributes": { "data-field": "ProjectType", "data-title": "ProjectType" } },
                { "title": "Work Code", "field": "WorkCode", "encoded": true, width: "120px", "headerAttributes": { "data-field": "WorkCode", "data-title": "WorkCode" } },
                { "title": "Work Code Description", "field": "WorkCodeDescription", "encoded": true, "headerAttributes": { "data-field": "WorkCodeDescription", "data-title": "WorkCodeDescription" } },
                { "title": "Account Code", "field": "LegacyAccountCode", "encoded": true, width: "150px", "headerAttributes": { "data-field": "LegacyAccountCode", "data-title": "LegacyAccountCode" } },
                { "title": "Proposed Budget", "field": "ProposedBudget", "encoded": true, width: "150px", culture: "en-IN", format: "{0:##,###}", "headerAttributes": { "data-field": "ProposedBudget", "data-title": "ProposedBudget" }, "attributes": { "class": "text-right" } },
                { "title": "Revised Budget", "field": "BudgetAmount", "encoded": true, width: "150px", culture: "en-IN", format: "{0:##,###}", "headerAttributes": { "data-field": "BudgetAmount", "data-title": "BudgetAmount" }, "attributes": { "class": "text-right" } },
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
                                self.DisplayAllocationDetail(data);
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
                //"transport": { "read": { "url": "/Budget/SearchAllocatedBudgetAsDataSource", "data": dataToSend } },
                "transport": { "read": { "url": "/Budget/ReadAllocatedBudgetAsDataSource", "data": self.FilterBudgetSearchParameter } },
                "pageSize": 10, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                //"sort": [{ "field": "Id", "dir": "desc" }],
                "schema": {
                    "data": "Data",
                    "total": "Total",
                    "model": {
                        "fields": {
                            "Id": { "type": "number" },
                            "DepartmentName": { "type": "string", "defaultValue": null },
                            //"AccountHead": { "type": "string" },
                            //"PrimaryAccount": { "type": "string", "defaultValue": null },
                            //"IntermediateAccount": { "type": "string" },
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
    }

    self.AutoFitColumnDataBoundEvent = function (e) {
        for (var i = 0; i < this.columns.length; i++) {
            this.autoFitColumn(i);
        }
    };
};