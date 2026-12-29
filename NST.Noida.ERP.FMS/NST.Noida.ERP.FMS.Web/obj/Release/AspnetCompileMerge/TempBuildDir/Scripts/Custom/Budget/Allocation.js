var AllocationPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.PrimaryBudgetId = ko.observable(30);
    self.DepartmentId = ko.observable();
    self.TypeId = ko.observable();
    self.WorkCircleId = ko.observable();
    self.WorkCodeId = ko.observable();
    self.ProjectId = ko.observable();
    self.BudgetAmount = ko.observable();
    self.IsActive = ko.observable(true);
    self.ProjectTypeId = ko.observable();
    self.ProjectTypeName = ko.observable();
    self.IsChargableAccount = ko.observable(false);
    self.BudgetClosed = ko.observable(false); // Is Budget Closed
    self.ClosureDate = ko.observable();

    self.IsBudgetClosed = ko.observable(false);
    self.FinancialYearId = ko.observable();
    self.FinancialYearCode = ko.observable("2022-23");
    self.TotalBudgetAmount = ko.observable();
    self.TotalBudgetBalance = ko.observable();
    self.Remarks = ko.observable();
}


var BudgetAllocationVVM = function () {
    var self = this;
    self.AllocationVM = ko.observable(new AllocationPrototype());

    self.IsWorkCircleExists = ko.observable(false);
    self.IsWorkCodeExists = ko.observable(true);
    //self.WorkCode = ko.observable();
    //self.WorkCodeBugetBalance = ko.observable(new WorkCodeBugetBalance());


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
        self.BindFinancialYearList();
        self.BindDepartmentDropDownList();
        self.BindWorkCodeComboBox();
        self.BindBudgetTypeDropDownList();
        self.BindProjectTypeDropDownList();
        //self.BindProjectDetailDropDownList();

        self.SearchBudgetAllocations();

        //$('#DDLFinancialYearList').data("kendoDropDownList").value("2020-21");
    }

    self.BindFinancialYearList = function () {
        jQuery("#DDLFinancialYearList").kendoDropDownList({
            "change": self.SearchBudgetAllocations,
            "dataBound": self.FinancialYearDropDownListDataBoundEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetFinancialYearListAsDataSource"} },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "FinancialYear",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "FinancialYear",
            "optionLabel": "--select--"
        });
    }

    self.FinancialYearDropDownListDataBoundEvent = function (e) {
        var FY = e.sender.dataSource.data().find(x => x.IsCurrentFinancialYear == true);
        if (FY != undefined) {
            self.AllocationVM().FinancialYearCode(FY.FinancialYear);
            jQuery("#DDLFinancialYearList").data("kendoDropDownList").value(FY.FinancialYear);
            self.AllocationVM().PrimaryBudgetId(FY.BudgetId);
        }
    }

    self.AllocationVM().FinancialYearCode.subscribe(function (item) {
        if (item != "" && item != undefined && item != null) {
            if ($("#DDLFinancialYearList").data("kendoDropDownList").dataSource.data().length > 0) {
                var fy = $("#DDLFinancialYearList").data("kendoDropDownList").dataSource.data().find(f => f.FYYearCode == item);
                if (fy != undefined && fy != null) {
                    self.AllocationVM().PrimaryBudgetId(fy.BudgetId);
                    self.AuthorityTotalBudget(fy.OpeningBalance);
                }
                else {
                    self.AllocationVM().PrimaryBudgetId(32);
                    self.AuthorityTotalBudget("");
                }
            }
        }
        jQuery("#ComboBoxWorkCode").data("kendoComboBox").dataSource.read();
        self.SearchBudgetAllocations();
    });

    self.BindDepartmentDropDownList = function () {
        Common.Ajax('GET', '/Budget/GetDepartmentListAsDataSource', {}, 'json', BindingDepartmentSuccessHandler);
        function BindingDepartmentSuccessHandler(response) {
            ko.mapping.fromJS(response.Data, {}, self.DepartmentDropDown);
        }
    }

    self.AllocationVM().DepartmentId.subscribe(function (item) {
        var wcflag = false;
        if (item != "" && !isNaN(item) && item != null) {
            var dept = self.DepartmentDropDown().find(f => f.DepartmentId() == item);
            if (dept != undefined) {
                wcflag = dept.IsWorkCircle() == true ? true : false;
                //self.IsWorkCircleExists(wcflag);
            }

            Common.Ajax('GET', '/Budget/GetDivisionListAsDataSource', { DepartmentId: item }, 'json', WorkCircleDropDownSuccessHandler);
            function WorkCircleDropDownSuccessHandler(response) {
                ko.mapping.fromJS(response.Data, {}, self.WorkCircleDropDown);
            }
        }
        self.IsWorkCircleExists(wcflag);
        $("#ComboBoxWorkCode").data("kendoComboBox").dataSource.read();
        self.SearchBudgetAllocations();
    });

    self.AllocationVM().WorkCircleId.subscribe(function (item) {
        $("#ComboBoxWorkCode").data("kendoComboBox").dataSource.read();
        self.SearchBudgetAllocations();
    });

    self.AllocationVM().TypeId.subscribe(function (item) {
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
            "template": "<span style='#if(IsBudgetAllocated){# width:100%;padding:4px; background: lightgreen #}#'>#=WorkCode#</span>",
            "placeholder": "--select work code--"
        });
    }

    self.FilterWorkCodeByDepartment = function () {
        return {
            DepartmentId: self.AllocationVM().DepartmentId(),
            DivisionId: self.AllocationVM().WorkCircleId(),
            FinancialYear: self.AllocationVM().FinancialYearCode(),
            BudgetId: self.AllocationVM().PrimaryBudgetId(),
            BudgetTypeId: self.AllocationVM().TypeId()
        }
    }

    self.WorkCodeChangeEvent = function (e) {
        if (e != "" && e != undefined) {
            // ko.mapping.fromJS(e.sender.dataSource._data.find(d => d.Id == e.sender._cascadedValue), {}, self.WorkCodeDropDown);
            var wc = e.sender.dataSource._data.find(d => d.Id == e.sender._cascadedValue);
            if (wc != undefined) {
                self.WorkCodeDescription(wc.WorkCodeDescription);
                self.AllocationVM().BudgetAmount(wc.WorkCodeBudgetAmount);
            }
            else {
                self.WorkCodeDescription('');
                self.AllocationVM().BudgetAmount(0);
            }
        }
        else {
            self.WorkCodeDescription('');
        }
        self.SearchBudgetAllocations();
    }

    self.BindBudgetTypeDropDownList = function () {
        Common.Ajax('GET', '/Budget/GetBudgetTypeMasterAsDataSource', {}, 'json', BindingBudgetTypeSuccessResponse);
        function BindingBudgetTypeSuccessResponse(response) {
            ko.mapping.fromJS(response.Data, {}, self.BudgetTypeDropDown);
        }
    }
    self.AllocationVM().TypeId.subscribe(function (e) {
        jQuery("#ComboBoxWorkCode").data("kendoComboBox").dataSource.read();
    });

    self.BindProjectTypeDropDownList = function () {
        Common.Ajax('GET', '/Budget/GetProjectTypeListAsDataSource', {}, 'json', BindingProjectTypeSuccessHandler);
        function BindingProjectTypeSuccessHandler(response) {
            ko.mapping.fromJS(response.Data, {}, self.ProjectTypeDropDown);
        }
    }

    self.BindProjectDetailDropDownList = function () {
        Common.Ajax('GET', '/Budget/GetProjectCodeDetailListAsDataSource', {}, 'json', BindingProjectDetailSuccessHandler);
        function BindingProjectDetailSuccessHandler(response) {
            ko.mapping.fromJS(response.Data, {}, self.ProjectCodeDropDown);
        }
    }

    self.BackToGrid = function () {
        //window.location.href = "/Budget/AllocationGrid";
        window.history.back();
    }

    self.SaveAllocatedBudget = function () {
        if ($("#BudgetContainer").validationEngine('validate', { validateNonVisibleFields: false })) {
            //var url = '/Budget/SaveBudgetAllocationData';
            var url = '/Budget/SaveBudgetAllocationByDepartmentOrDivision';
            var dataToPost = ko.toJSON(self.AllocationVM());
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveAllocatedBudgetResponse);
        }
        else {
            $("#BudgetContainer").validationEngine({});
        }
    }
    self.SaveAllocatedBudgetResponse = function (response) {
        if (response != null) {
            if (response.ReturnTypeId == 1) {
                Common.DisplaySuccess("Budget saved successfully.");
                self.SearchBudgetAllocations();
            } else {
                Common.DisplayError("Provider failed to save budget, try again.");
            }
        }
        else {
            Common.DisplayError('Network Error!');
        }
    }

    self.RedirectToAction = function (budget) {
        //alert("view");
        window.location.href = "/Budget/AllocationDetail?id=" + budget.Id + "&YearId=" + budget.FinancialYearId;
    }

    self.SearchBudgetAllocations = function () {
        var dataToSend = self.AllocationVM();
        //self.AllocationVM().PrimaryBudgetId(2);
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
                { "title": "Remarks", "field": "Remarks", "encoded": true, "headerAttributes": { "data-field": "Remarks", "data-title": "Remarks" } },
                { "title": "Budget Amount", "field": "BudgetAmount", "encoded": true, width: "150px", culture: "en-IN", format: "{0:##,###}", "headerAttributes": { "data-field": "BudgetAmount", "data-title": "BudgetAmount" }, "attributes": { "class": "text-right" } },
                //{ "title": "", "headerAttributes": { "data-field": "Id", "data-title": "Id" }, "template": "\u003ca  href=\u0027\\#\u0027 oncontextmenu=\u0027return false;\u0027 onclick=\u0027click:budgetAllocation.editBudgetGrid\u0027\u003eView\u003c/a\u003e", "field": "Id", "encoded": true},
                //{ command: { text: "View Details",  title: " " }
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
                                self.RedirectToAction(data);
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
                "transport": { "read": { "url": "/Budget/ReadAllocatedBudgetAsDataSource", "data": dataToSend } },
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
                            "Remarks": { "type": "string" },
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
        if (e.sender.dataSource.data().length != 0) {
            for (var i = 0; i < this.columns.length; i++) {
                this.autoFitColumn(i);
            }
        }
    }
}