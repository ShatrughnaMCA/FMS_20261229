var PrimaryAnnualBudgetVM = function () {
    var self = this;
    self.Id = ko.observable();
    self.FinancialYearId = ko.observable();
    self.FinancialYearCode = ko.observable();
    self.DepartmentId = ko.observable();
    self.DeptConfigId = ko.observable();
    self.DeptConfiguration = ko.observable();
    self.ProposedAmount = ko.observable();
    self.RevisedAmount = ko.observable();
    self.AmountRef = ko.observable();
    self.IsActive = ko.observable();
    self.CreatedDate = ko.observable();
    self.CreatedBy = ko.observable();
    self.ModifiedDate = ko.observable();
    self.ModifiedBy = ko.observable();

    self.Department = ko.observable();
    self.BudgetType = ko.observable();
    self.ReturnTypeId = ko.observable();
}

var FinancialYearVM = function () {
    var self = this;
    self.Id = ko.observable();
    self.FYStartDate = ko.observable();
    self.FYEndDate = ko.observable();
    self.FYYearCode = ko.observable();
    self.IsCurrentFinancialYear = ko.observable();
    self.FinancialYear = ko.computed(function () {
        if (self.FYYearCode() != undefined)
            return self.FYYearCode();
    }, self);
}

var BudgetType = function () {
    return [
        { Name: "Proposed", IsSelected: ko.observable(true) },
        { Name: "Revised", IsSelected: ko.observable(false) }
    ];
}

var PrimaryBudgetVVM = function () {
    var self = this;
    self.PrimaryBudget = ko.observable(new PrimaryAnnualBudgetVM());
    self.DepartmentList = ko.observableArray([]);
    self.SubDepartmentList = ko.observableArray([]);
    self.FinancialYear = ko.observable(new FinancialYearVM());
    self.FinancialYearList = ko.observableArray([]);
    self.BudgetTypeList = ko.observable(new BudgetType());
    self.IsProposedBudget = ko.observable(true);
    self.SelectedBudgetType = ko.observable("Proposed");

    self.DisplayBudget = function (Id, FYYearCode) {
        var fid; var fycode;
        if (isNaN(Id)) {
            fid = Id();
            fycode = FYYearCode();
        }

        self.FinancialYear().Id(fid);
        self.FinancialYear().FYYearCode(fycode);
        self.PrimaryBudget().FinancialYearCode(fycode);
        self.BindingSelectedFinancialYear(fid);
        //self.BindingFinancialYearList(self.FinancialYear().Id());
        //self.BindDepartmentDropDownList(0);
        //self.SearchBudgetAllocations();
    }

    self.BindBasicData = function (id, fyc) {
        if (!isNaN(id)) {
            self.FinancialYear().Id(id);
            self.PrimaryBudget().FinancialYearCode(fyc);
        }
        
        self.BindingFinancialYearList(self.FinancialYear().Id());
        self.BindDepartmentDropDownList(0);
        self.SearchBudgetAllocations();
    }

    //function CheckCurrentFY(flag) {
    //    return flag == true;
    //}

    self.BindingFinancialYearList = function (fyId) {
        Common.Ajax('GET', '/Budget/GetFinancialYearList', { RefId: fyId }, 'json', BindingFinancialYearSuccessHandler);
        function BindingFinancialYearSuccessHandler(response) {
            ko.mapping.fromJS(response, {}, self.FinancialYearList);
            var cfydata = response.filter(function (fy) { return fy.IsCurrentFinancialYear == true; });
            //self.FinancialYear(cfydata[0]);
            self.FinancialYear().Id(cfydata[0].Id);
            self.FinancialYear().FYYearCode(cfydata[0].FYYearCode);
            self.FinancialYear().IsCurrentFinancialYear(cfydata[0].IsCurrentFinancialYear);
        }
    }

    self.BindingSelectedFinancialYear = function (fyId) {
        Common.Ajax('GET', '/Budget/GetFinancialYearDetailById', { Id: fyId }, 'json', BindingSelectedFinancialYearSuccessHandler);
        function BindingSelectedFinancialYearSuccessHandler(response) {
            ko.mapping.fromJS(response, {}, self.FinancialYear);
        }
    }

    self.BindDepartmentDropDownList = function (budgetGridId) {
        Common.Ajax('GET', '/Budget/GetDepartmentListByType', { RefId: budgetGridId }, 'json', BindingDepartmentSuccessHandler);
        function BindingDepartmentSuccessHandler(response) {
            ko.mapping.fromJS(response, {}, self.DepartmentList);
        }
    }

    self.BindSubDepartmentDropDownList = function (budgetGridId) {
        Common.Ajax('GET', '/Budget/GetConfigurationListByType', { RefId: budgetGridId }, 'json', BindingSubDepartmentSuccessHandler);
        function BindingSubDepartmentSuccessHandler(response) {
            ko.mapping.fromJS(response, {}, self.SubDepartmentList);
        }
    }

    self.PrimaryBudget().DepartmentId.subscribe(function (item) {
        if (item != undefined && item != "") {
            self.BindSubDepartmentDropDownList(item);
            self.PrimaryBudget().Department($('#DepartmentId').data("kendoDropDownList").text());
        }
        else {
            self.SubDepartmentList([]);
        }
    });

    self.PrimaryBudget().DeptConfigId.subscribe(function (item) {
        if (item != undefined && item != "") {
            self.PrimaryBudget().DeptConfiguration($('#DeptConfigId').data("kendoDropDownList").text());
        }
        else {
            self.PrimaryBudget().DeptConfiguration("");
        }
    });

    //save primary budget
    self.SaveBudget = function () {
        if ($("#BudgetAllocate").validationEngine('validate', { validateNonVisibleFields: false })) {
            self.PrimaryBudget().BudgetType($('input[type=radio][name=BudgetType]:checked').val());
            self.PrimaryBudget().AmountRef("Lakh");
            var url = '/Budget/SavePrimaryAnnualBudget';

            // in case of budget allocation for project
            //var projectBudgetToAllocate = parseInt(budgetAllocation.budgetAllocationData().BudgetAmount());
            //if (budgetAllocation.budgetAllocationData().BudgetAmount() > 0) {
            //    if (budgetAllocation.budgetAllocationData().BudgetAmount() > self.budgetAllocationData().BudgetBalanceAmountSUM()) {
            //        return Common.DisplayError(budgetAmountMoreThanWorkCodeBalance);
            //    }
            //}

            //self.budgetAllocationData().PrimaryBudgetId(self.primaryBudgetAllocationVM().Id());

            var dataToPost = ko.toJSON(self.PrimaryBudget());
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', SaveBudgetSuccessHandler);
            function SaveBudgetSuccessHandler(response) {
                if (response.ReturnTypeId != null) {
                    if (response.ReturnTypeId == '1') {
                        //window.location.hash = true;
                        jQuery("#AllocatedBudgetGrid").data("kendoGrid").dataSource.read();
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

    self.BackToDashboard = function () {
        window.location.href = "/Budget/Index";
    }

    self.RedirectBudgetById = function (deptId, configId) {
        //alert(deptId + "-" + configId);
        window.location.href = "/Budget/PrimaryBudgetDetail?departmentId=" + deptId + "&configId=" + configId;
    }

    self.SearchBudgetAllocations = function () {
        //var dataToSend = self.budgetAllocationData();
        self.FinancialYear().Id();
        jQuery("#AllocatedBudgetGrid").kendoGrid({
            "columns": [
                { "title": "Id", "headerAttributes": { "data-field": "Id", "data-title": "Id" }, "hidden": true, "field": "Id", "encoded": true },
                { "title": "Department", "headerAttributes": { "data-field": "Department", "data-title": "Department" }, "hidden": true, "field": "Department", "encoded": true },
                { "title": "Department", "headerAttributes": { "data-field": "DeptConfiguration", "data-title": "DeptConfiguration" }, "field": "DeptConfiguration", "encoded": true },
                { "title": "Proposed Amount", "headerAttributes": { "data-field": "ProposedAmount", "data-title": "ProposedAmount" }, "field": "ProposedAmount", "encoded": true },
                //{ "title": "Revised Amount", "headerAttributes": { "data-field": "RevisedAmount", "data-title": "RevisedAmount" }, "field": "RevisedAmount", "encoded": true },
                { "title": "Amount Ref", "headerAttributes": { "data-field": "AmountRef", "data-title": "AmountRef" }, "field": "AmountRef", "encoded": true },
                //{ "title": "Created", "headerAttributes": { "data-field": "CreatedDate", "data-title": "CreatedDate" }, "field": "CreatedDate", "encoded": true, format: "{0: dd-MMM-yyyy}" },
                //{ "title": "Modified", "headerAttributes": { "data-field": "ModifiedDate", "data-title": "ModifiedDate" }, "field": "ModifiedDate", "encoded": true },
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
                            self.RedirectBudgetById(data.DepartmentId, data.DeptConfigId);
                        }
                    }],
                    width: "150px"
                }
            ],
            "pageable": { "input": true, "buttonCount": 5, pageSizes: [10, 50, 100] }, resizable: true,
            "sortable": true, "filterable": true, "scrollable": { "height": "200px" },
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": "aspnetmvc-ajax",
                //"transport": { "read": { "url": "/Budget/GetPrimaryAnnualBudgetListAsDataSource", "data": dataToSend } },
                "transport": { "read": { "url": "/Budget/GetPrimaryAnnualBudgetListAsDataSource" } },
                "pageSize": 10, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "group": [{ "field": "Department" }],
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
        });
    }
}
