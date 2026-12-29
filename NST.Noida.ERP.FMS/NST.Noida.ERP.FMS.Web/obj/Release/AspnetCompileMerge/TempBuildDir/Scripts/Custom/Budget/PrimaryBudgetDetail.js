var BudgetHeadAccountVM = function () {
    var self = this;
    self.Id = ko.observable();
    self.FinancialYearCode = ko.observable();
    self.SuperAccountRefId = ko.observable();
    self.HeadAccountId = ko.observable();
    self.DepartmentId = ko.observable();
    self.Department_Config_Id = ko.observable();
    self.AuthorityProject_RefId = ko.observable();
    self.HeadAccount = ko.observable();
    self.HeadAccountCode = ko.observable();
    self.WorkCode = ko.observable();
    self.BudgetAmount = ko.observable();
    self.BudgetProject = ko.observable();
    self.IsActive = ko.observable();
    self.CreatedDate = ko.observable();

    self.Department = ko.observable();
    self.DepartmentConfig = ko.observable();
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

var SecondaryBudgetVVM = function () {
    var self = this;
    self.PrimaryBudget = ko.observable(new BudgetHeadAccountVM());
    self.DepartmentList = ko.observableArray([]);
    self.SubDepartmentList = ko.observableArray([]);
    self.FinancialYear = ko.observable(new FinancialYearVM());
    self.FinancialYearList = ko.observableArray();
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
        self.BindProjectTypeDropDownList(0);
        self.SearchBudgetAllocations();
    }

    self.BindProjectTypeDropDownList = function (typeId) {
        //var filterType = (typeId == 1 ? "RID" : (typeId == 2 ? "Jal" : (typeId == 3 ? "GA" : (typeId == 4 ? "Employee" : "Other"))));
        jQuery("#AuthorityProjectRefId").kendoDropDownList({
            //"change": RegistrationIdChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Budget/GetAuthorityBudgetProjectTypeListAsDataSource",
                        //"data": FilterChallanType
                        "data": { "RefId": typeId }
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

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
            self.BindProjectTypeDropDownList(item);
            self.PrimaryBudget().Department($('#DepartmentId').data("kendoDropDownList").text());
        }
        else {
            self.SubDepartmentList([]);
        }
    });

    self.PrimaryBudget().Department_Config_Id.subscribe(function (item) {
        if (item != undefined && item != "") {
            self.PrimaryBudget().DepartmentConfig($('#DepartmentConfigId').data("kendoDropDownList").text());
        }
        else {
            self.PrimaryBudget().DepartmentConfig("");
        }
    });

    //save primary budget
    self.SaveBudget = function () {
        if ($("#BudgetAllocate").validationEngine('validate', { validateNonVisibleFields: false })) {
            //self.PrimaryBudget().BudgetType($('input[type=radio][name=BudgetType]:checked').val());
            //self.PrimaryBudget().AmountRef("Lakh");
            var url = '/Budget/SaveAuthorityBudgetByProjectType';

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
                    if (response.ReturnTypeId == '5') {
                        jQuery("#AllocatedBudgetGrid").data("kendoGrid").dataSource.read();
                        Common.DisplaySuccess("Budget saved successfully.");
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

    self.SearchBudgetAllocations = function () {
        var dataToSend = { DepartmentId: DEPARTMENT_ID, Department_Config_Id: DEPARTMENT_CONFIG_ID}; //self.PrimaryBudget();
        self.FinancialYear().Id();
        jQuery("#AllocatedBudgetGrid").kendoGrid({
            "columns": [
                { "title": "Id", "headerAttributes": { "data-field": "Id", "data-title": "Id" }, "hidden": true, "field": "Id", "encoded": true },
                { "title": "Project Id", "headerAttributes": { "data-field": "AuthorityProject_RefId", "data-title": "AuthorityProject_RefId" }, "hidden": true, "field": "AuthorityProject_RefId", "encoded": true },
                { "title": "Department", "headerAttributes": { "data-field": "Department", "data-title": "Department" }, "hidden": true, "field": "Department", "encoded": true },
                { "title": "Department", "headerAttributes": { "data-field": "DepartmentConfig", "data-title": "DepartmentConfig" }, "field": "DepartmentConfig", "encoded": true, width: "140px" },
                //{ "title": "Project", "headerAttributes": { "data-field": "BudgetProject", "data-title": "BudgetProject" }, "field": "BudgetProject", "encoded": true },                
                { "title": "Work Code", "headerAttributes": { "data-field": "WorkCode", "data-title": "WorkCode" }, "field": "WorkCode", "encoded": true, width: "140px" },
                { "title": "Work Code Description", "headerAttributes": { "data-field": "HeadAccount", "data-title": "HeadAccount" }, "field": "HeadAccount", "encoded": true },
                { "title": "Account Code", "headerAttributes": { "data-field": "HeadAccountCode", "data-title": "HeadAccountCode" }, "field": "HeadAccountCode", "encoded": true, width: "150px" },
                { "title": "Budget Amount", "headerAttributes": { "data-field": "BudgetAmount", "data-title": "BudgetAmount" }, "field": "BudgetAmount", "encoded": true, width: "150px" },
                { "title": "Amount Ref", "headerAttributes": { "data-field": "AmountRef", "data-title": "AmountRef" }, "field": "AmountRef", "encoded": true, width: "120px" },
                
                //{ "title": "Created", "headerAttributes": { "data-field": "CreatedDate", "data-title": "CreatedDate" }, "field": "CreatedDate", "encoded": true, format: "{0: dd-MMM-yyyy}" },
                //{ "title": "Modified", "headerAttributes": { "data-field": "ModifiedDate", "data-title": "ModifiedDate" }, "field": "ModifiedDate", "encoded": true },
                //{
                //    command: [{
                //        name: "view",
                //        // for click to work when there is template, add class "k-grid-[command.name]" to some element, otherwise the click handler will not be triggered
                //        template: "<a href='' class='lbl-view k-grid-view'><span class='k-icon k-i-preview k-i-eye k-icon-24 k-i-view'></span>View</a>",
                //        click(e) {
                //            //kendo.alert("Settings clicked!");
                //            // prevent page scroll position change
                //            e.preventDefault();
                //            // e.target is the DOM element representing the button
                //            var tr = $(e.target).closest("tr"); // get the current table row (tr)
                //            // get the data bound to the current table row
                //            var data = this.dataItem(tr);
                //            //console.log("Details for: " + data.Id);
                //            budgetAllocation.editBudgetGrid(data);
                //        }
                //    }]
                //}
            ],
            "pageable": { "input": true, "buttonCount": 5, pageSizes: [50,100,500] }, resizable: true,
            "sortable": true, "filterable": true, "scrollable": { "height": "200px" }, //"groupable": true,
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": "aspnetmvc-ajax",
                //"transport": { "read": { "url": "/Budget/GetPrimaryAnnualBudgetListAsDataSource", "data": dataToSend } },
                "transport": { "read": { "url": "/Budget/GetAuthorityBudgetByProjectTypeAsDataSource", "data": dataToSend} },
                "pageSize": 50, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "sort": [{ "field": "AuthorityProject_RefId"}],
                "group": [{ "field": "BudgetProject"}],
                "schema": {
                    "data": "Data",
                    "total": "Total",
                    "model": {
                        "fields": {
                            "Id": { "type": "number" },
                            "AuthorityProject_RefId": { "type": "number" },
                            "Department": { "type": "string", "defaultValue": null },
                            "DepartmentConfig": { "type": "string" },
                            "BudgetProject": { "type": "string" },
                            "HeadAccount": { "type": "string" },
                            "BudgetAmount": { "type": "number", "defaultValue": null },
                            "AmountRef": { "type": "string" },
                            "HeadAccountCode": { "type": "string" },
                            "WorkCode": { "type": "string" },
                            //"ModfiedDate": { "type": "date" },
                        }
                    }
                }
            }
        });
    }
}

//var AllocationPrototype = function () {
//    var self = this;
//    self.Id = ko.observable();
//    self.PrimaryBudgetId = ko.observable();
//    self.DepartmentId = ko.observable();
//    self.WorkCircleId = ko.observable();
//    self.WorkCodeId = ko.observable();
//    self.BudgetAmount = ko.observable();
//    self.IsVisible = ko.observable(false);
//    self.WorkCircle = ko.observable();
//    self.WorkCode = ko.observable();
//    self.DepartmentName = ko.observable();
//    self.IsActive = ko.observable(true);
//    self.TypeId = ko.observable();
//    self.ProjectTypeName = ko.observable();
//    // budget balance and amount
//    self.BudgetBalanceAmountSUM = ko.observable();
//    self.BudgetAmountSUM = ko.observable();
//}

//var WorkCodePrototype = function () {
//    var self = this;
//    self.WorkCodeId = ko.observable();
//    self.WorkAccountCode = ko.observable();
//    self.WorkCodeDescription = ko.observable();
//    self.WorkDepartmentId = ko.observable();
//}

//var PrimaryBudgetAllocation = function () {
//    var self = this;
//    self.Id = ko.observable();
//    self.BudgetCode = ko.observable();
//    self.FinancialYearId = ko.observable();
//    self.OpeningBalance = ko.observable();
//}



//var WorkCodeBugetBalance = function () {
//    var self = this;
//    self.DepartmentId = ko.observable();
//    self.WorkCodeId = ko.observable();
//    self.WorkCode = ko.observable();
//    self.BudgetAmount = ko.observable();
//    self.BudgetConsumed = ko.observable();
//    self.BudgetBalance = ko.observable();
//}

//var BudgetAllocation = function () {
//    var self = this;

//    self.budgetAllocationData = ko.observable(new AllocationPrototype());
//    self.primaryBudgetAllocationVM = ko.observable(new PrimaryBudgetAllocation());
//    self.BudgetDetailVM = ko.observableArray([]);
//    self.WorkCode = ko.observable(new WorkCodePrototype());
//    self.DepartmentDropDown = ko.observableArray([]);
//    self.ProjectTypeDropDown = ko.observableArray([]);
//    self.WorkCircleDropDown = ko.observableArray([]);
//    self.WorkCodeDropDown = ko.observableArray([]);
//    self.FinancialYear = ko.observable(new FinancialYearVM());
//    self.FinancialYears = ko.observableArray();
//    self.TotlaAvailableBudgetForYear = ko.observable();
//    self.IsBudgetDataExist = ko.observable(true);
//    self.Village_Sector = ko.observableArray([]);
//    self.totalAvailableBudgetAmt = ko.observable();
//    self.IsRemainingDropDown = ko.observable(false);
//    self.IsWorkCodeExists = ko.observable(true);
//    self.WorkCodeBugetBalance = ko.observable(new WorkCodeBugetBalance());

//    // Only for bread crumb (Budget amount and balance)
//    self.workCodeName = ko.observable();
//    self.workCodeDescriptionName = ko.observable();

//    self.displayBudget = function (Id, FYYearCode) {
//        if (isNaN(Id)) {
//            Id = Id();
//            FYYearCode = FYYearCode();
//        }

//        self.FinancialYear().Id(Id);
//        self.FinancialYear().FYYearCode(FYYearCode);
//        Common.Ajax('GET', '/Budget/GetBudgetEstimationData', { FinancialYearId: self.FinancialYear().Id() }, 'json', BudgetAllocationVMBeginSuccessHandler);

//        function BudgetAllocationVMBeginSuccessHandler(response) {
//            ko.mapping.fromJS(response.Departments, {}, self.DepartmentDropDown);
//            ko.mapping.fromJS(response.FinancialYears, {}, self.FinancialYears);
//            ko.mapping.fromJS(response.FinancialYear, {}, self.FinancialYear);
//            if (response.PrimaryBudgetAllocationVM != null) {
//                ko.mapping.fromJS(response.PrimaryBudgetAllocationVM, {}, self.primaryBudgetAllocationVM);
//                self.IsBudgetDataExist(true);
//            }
//            else {
//                self.primaryBudgetAllocationVM().OpeningBalance('');
//                self.IsBudgetDataExist(false);
//                Common.DisplayError("No Budget data Exist for this Year. Please Create an Annual Budget For This year.");
//            }
//        }
//    }

//    self.displayBudgetOnEdit = function (Id) {
//        if (Id != '') {
//            Id = parseInt(Id);
//            self.FinancialYear().Id(Id);
//            Common.Ajax('GET', '/Budget/GetBudgetEstimationData', { FinancialYearId: self.FinancialYear().Id() }, 'json', BudgetAllocationVMSuccessHandler);
//        }
//        else
//            Common.Ajax('GET', '/Budget/GetBudgetEstimationData', { FinancialYearId: 0 }, 'json', BudgetAllocationVMSuccessHandler);
//        function BudgetAllocationVMSuccessHandler(response) {
//            ko.mapping.fromJS(response.Departments, {}, self.DepartmentDropDown);
//            ko.mapping.fromJS(response.FinancialYears, {}, self.FinancialYears);
//            ko.mapping.fromJS(response.FinancialYear, {}, self.FinancialYear);
//            if (response.PrimaryBudgetAllocationVM != null) {
//                self.IsBudgetDataExist(true);
//                ko.mapping.fromJS(response.PrimaryBudgetAllocationVM, {}, self.primaryBudgetAllocationVM);
//                var sum = 0;
//                $.each(response.BudgetDetailVM, function (index, val) {
//                    sum += val.TotalBudgetfromSource;
//                });

//                $.each(response.RetainedEarningVMs, function (index, val) {
//                    sum += val.OpeningBalance;
//                });
//                self.totalAvailableBudgetAmt(sum + self.primaryBudgetAllocationVM().OpeningBalance());

//                $.each(response.primaryBudgetById, function (index, val) {
//                    sum -= val.BudgetAmount;
//                });

//                self.TotlaAvailableBudgetForYear(sum + self.primaryBudgetAllocationVM().OpeningBalance());
//            }
//            else {
//                self.IsBudgetDataExist(false);
//                self.primaryBudgetAllocationVM().OpeningBalance('');
//                Common.DisplayError("No Budget data Exist for this Year. Please Create an Annual Budget For This year.");
//            }
//            $.each(self.FinancialYears(), function (index, val) {
//                if (Id == "")
//                    Id = 1;
//                if (val.Id() == Id)
//                    FYYearCode = val.FYYearCode();
//            });
//            self.FinancialYear().FYYearCode(FYYearCode);
//        }
//    }

//    self.budgetAllocationData().DepartmentId.subscribe(function (item) {
//        if (item != undefined && item != "") {

//            var IsWorkCircleExits = ko.utils.arrayFirst(self.DepartmentDropDown(), function (data) {
//                if (data.DepartmentId() == parseInt(item)) {

//                    return data.IsWorkCircle() == true;
//                }
//            });

//            self.WorkCircleDropDown([]);
//            self.loadProjectTypeList(item, 0);

//            if (IsWorkCircleExits) {
//                self.IsWorkCodeExists(true);
//                //self.loadVillSectorDropDownList(item, item);
//                self.loadWork_CirclesByDepartment(item);
//            } else {
//                self.IsWorkCodeExists(false);
//                //self.loadWorkCodeByDepartment(item);
//            }
//        }
//        else {
//            self.WorkCircleDropDown([]);
//        }
//    });

//    self.loadProjectTypeList = function (item, CatId) {
//        if (item != null && item != "") {
//            Common.Ajax('GET', '/Budget/GetProjectTypeDropDown', { ProjectCategory: item }, 'json', TypeSuccessHandler);
//            function TypeSuccessHandler(response) {
//                if (response.length > 0) {
//                    ko.mapping.fromJS(response, {}, self.ProjectTypeDropDown);
//                }
//            }
//        }
//    }

//    self.budgetAllocationData().WorkCircleId.subscribe(function (item) {
//        if (item != undefined && item != "") {
//            Common.Ajax('GET', '/Budget/GetAllWorkCodeDropDownByCircleId', { WorkCircleId: parseInt(item) }, 'json', WorkCodeByCircleSuccessHandler);
//            function WorkCodeByCircleSuccessHandler(response) {
//                ko.mapping.fromJS(response, {}, self.WorkCodeDropDown);
//            }
//        }
//    });

//    self.departmentName = function () {
//        var departmentName = '';
//        $.each(self.DepartmentDropDown(), function (index, item) {
//            if (item.DepartmentId() == budgetAllocation.budgetAllocationData().DepartmentId()) {
//                departmentName = item.DepartmentName();
//                return false;
//            }
//        });
//        return departmentName;
//    }

//    self.workCodeName = function () {
//        var workCodeName = '';
//        self.workCodeDescriptionName('');
//        $.each(self.WorkCodeDropDown(), function (index, item) {
//            if (item.WorkId() == budgetAllocation.budgetAllocationData().WorkCodeId()) {
//                workCodeName = item.WorkCodeId();
//                self.workCodeDescriptionName(item.WorkCodeDescription());
//                return false;
//            }
//        });
//        return workCodeName;
//    }

//    self.loadWorkCodeByDepartment = function (departmentId) {
//        Common.Ajax('GET', '/Budget/GetAllWorkCodeDropDownByDepartmentId', { departmentId: departmentId }, 'json', WorkCodeDepartmentSuccessHandler);

//        function WorkCodeDepartmentSuccessHandler(response) {
//            ko.mapping.fromJS(response, {}, self.WorkCodeDropDown);
//        }
//    }



//    self.budgetAllocationData().WorkCircleId.subscribe(function (item) {
//        if (item != undefined && item != "") {
//            //WorkCode Drop Down
//            Common.Ajax('GET', '/Budget/GetAllWorkCodeDropDownByWorkCircleId', { workCircleId: item }, 'json', WorkCodeGetSuccessHandler);
//            function WorkCodeGetSuccessHandler(response) {
//                ko.mapping.fromJS(response, {}, self.WorkCodeDropDown);
//            }
//        } else {
//            ko.mapping.fromJS([], {}, self.WorkCodeDropDown);
//            budgetAllocation.budgetAllocationData().WorkCodeId('');
//        }
//    })

//    self.loadWork_CirclesByDepartment = function (DepartmentValue) {
//        if (DepartmentValue != "") {
//            Common.Ajax('GET', '/Budget/GetWorkCircleDropDownByDepartment', { DepartmentId: DepartmentValue }, 'json', WorkCircleByDepartmentSuccessHandler);
//            function WorkCircleByDepartmentSuccessHandler(response) {
//                if (response.length > 0) {
//                    ko.mapping.fromJS(response, {}, self.WorkCircleDropDown);
//                }
//                else {
//                    self.WorkCircleDropDown([]);
//                    Common.DisplayError("No Work Circle Exists.");
//                }
//            }
//        }
//    }

//    self.BackToGrid = function () {
//        //window.location.href = '/Budget/AllocationGrid';
//        window.location.href = "/Budget/BudgetEstimateGrid?yearId=" + self.FinancialYear().Id();
//    }

//    self.SaveData = function () {
//        if ($("#BudgetAllocate").validationEngine('validate', { validateNonVisibleFields: false })) {
//            var url = '/Budget/SaveBudgetEstimationData';

//            // in case of budget allocation for project
//            var projectBudgetToAllocate = parseInt(budgetAllocation.budgetAllocationData().BudgetAmount());
//            if (budgetAllocation.budgetAllocationData().BudgetAmount() > 0) {
//                if (budgetAllocation.budgetAllocationData().BudgetAmount() > self.budgetAllocationData().BudgetBalanceAmountSUM()) {
//                    return Common.DisplayError(budgetAmountMoreThanWorkCodeBalance);
//                }
//            }

//            self.budgetAllocationData().PrimaryBudgetId(self.primaryBudgetAllocationVM().Id());
//            var dataToPost = ko.toJSON(self.budgetAllocationData());
//            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', successBudgetAllocationSaveHandler);
//        }
//        else {
//            $("#BudgetAllocate").validationEngine({});
//        }
//    }

    //function successBudgetAllocationSaveHandler(response) {
    //    if (response.Status != null) {
    //        if (response.Status == '5') {
    //            window.location.hash = true;
    //            window.location.href = "/Budget/BudgetEstimateGrid?yearId=" + self.FinancialYear().Id() + window.location.hash;
    //        } else {
    //            Common.DisplayError(response.Message);
    //        }
    //    }
    //    else {
    //        Common.DisplayError('something went wrong');
    //    }
    //}

//    self.editBudgetGrid = function (budget) {
//        var YearId = self.FinancialYear().Id();
//        window.location.href = "/Budget/Edit?id=" + budget.Id() + "&YearId=" + YearId;
//    }

//    self.CancelEditBudgetGrid = function (budget) {
//        budget.IsVisible(!budget.IsVisible());
//    }

//    self.GetBudgetData = function (budgetGridId) {
//        Common.Ajax('GET', '/Budget/GetBudgetEstimateDataById', { BudgetId: budgetGridId }, 'json', BudgetDataByIdGetSuccessHandler);
//        function BudgetDataByIdGetSuccessHandler(response) {
//            ko.mapping.fromJS(response, {}, self.budgetAllocationData);
//        }
//    }
//}