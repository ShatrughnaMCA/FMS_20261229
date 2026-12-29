var AllocationPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.PrimaryBudgetId = ko.observable();
    self.DepartmentId = ko.observable();
    self.WorkCircleId = ko.observable();
    self.WorkCodeId = ko.observable();
    self.BudgetAmount = ko.observable();
    self.IsVisible = ko.observable(false);
    self.WorkCircle = ko.observable();
    self.WorkCode = ko.observable();
    self.DepartmentName = ko.observable();
    self.IsActive = ko.observable(true);
    self.TypeId = ko.observable();
    self.ProjectTypeName = ko.observable();
    // budget balance and amount
    self.BudgetBalanceAmountSUM = ko.observable();
    self.BudgetAmountSUM = ko.observable();
}

var WorkCodePrototype = function () {
    var self = this;
    self.WorkCodeId = ko.observable();
    self.WorkAccountCode = ko.observable();
    self.WorkCodeDescription = ko.observable();
    self.WorkDepartmentId = ko.observable();
}

var PrimaryBudgetAllocation = function () {
    var self = this;
    self.Id = ko.observable();
    self.BudgetCode = ko.observable();
    self.FinancialYearId = ko.observable();
    self.OpeningBalance = ko.observable();
}

var FinancialYearVM = function () {
    var self = this;
    self.Id = ko.observable();
    self.FYStartDate = ko.observable();
    self.FYEndDate = ko.observable();
    self.FYYearCode = ko.observable();
    self.FinancialYear = ko.computed(function () {
        if (self.FYYearCode() != undefined)
            return self.FYYearCode();
    }, self);
}

var WorkCodeBugetBalance = function () {
    var self = this;
    self.DepartmentId = ko.observable();
    self.WorkCodeId = ko.observable();
    self.WorkCode = ko.observable();
    self.BudgetAmount = ko.observable();
    self.BudgetConsumed = ko.observable();
    self.BudgetBalance = ko.observable();
}

var BudgetAllocation = function () {
    var self = this;

    self.budgetAllocationData = ko.observable(new AllocationPrototype());
    self.primaryBudgetAllocationVM = ko.observable(new PrimaryBudgetAllocation());
    self.BudgetDetailVM = ko.observableArray([]);
    self.WorkCode = ko.observable(new WorkCodePrototype());
    self.DepartmentDropDown = ko.observableArray([]);
    self.ProjectTypeDropDown = ko.observableArray([]);
    self.WorkCircleDropDown = ko.observableArray([]);
    self.WorkCodeDropDown = ko.observableArray([]);
    self.FinancialYear = ko.observable(new FinancialYearVM());
    self.FinancialYears = ko.observableArray();
    self.TotlaAvailableBudgetForYear = ko.observable();
    self.IsBudgetDataExist = ko.observable(true);
    self.Village_Sector = ko.observableArray([]);
    self.totalAvailableBudgetAmt = ko.observable();
    self.IsRemainingDropDown = ko.observable(false);
    self.IsWorkCodeExists = ko.observable(true);
    self.WorkCodeBugetBalance = ko.observable(new WorkCodeBugetBalance());

    // Only for bread crumb (Budget amount and balance)
    self.workCodeName = ko.observable();
    self.workCodeDescriptionName = ko.observable();

    self.displayBudget = function (Id, FYYearCode) {
        if (isNaN(Id)) {
            Id = Id();
            FYYearCode = FYYearCode();
        }

        self.FinancialYear().Id(Id);
        self.FinancialYear().FYYearCode(FYYearCode);
        Common.Ajax('GET', '/Budget/GetBudgetEstimationData', { FinancialYearId: self.FinancialYear().Id() }, 'json', BudgetAllocationVMBeginSuccessHandler);
    }

    self.displayBudgetOnEdit = function (Id) {
        if (Id != '') {
            Id = parseInt(Id);
            self.FinancialYear().Id(Id);
            Common.Ajax('GET', '/Budget/GetBudgetEstimationData', { FinancialYearId: self.FinancialYear().Id() }, 'json', BudgetAllocationVMSuccessHandler);
        }
        else
            Common.Ajax('GET', '/Budget/GetBudgetEstimationData', { FinancialYearId: 0 }, 'json', BudgetAllocationVMSuccessHandler);
        function BudgetAllocationVMSuccessHandler(response) {
            ko.mapping.fromJS(response.Departments, {}, self.DepartmentDropDown);
            ko.mapping.fromJS(response.FinancialYears, {}, self.FinancialYears);
            ko.mapping.fromJS(response.FinancialYear, {}, self.FinancialYear);
            if (response.PrimaryBudgetAllocationVM != null) {
                self.IsBudgetDataExist(true);
                ko.mapping.fromJS(response.PrimaryBudgetAllocationVM, {}, self.primaryBudgetAllocationVM);
                var sum = 0;
                $.each(response.BudgetDetailVM, function (index, val) {
                    sum += val.TotalBudgetfromSource;
                });

                $.each(response.RetainedEarningVMs, function (index, val) {
                    sum += val.OpeningBalance;
                });
                self.totalAvailableBudgetAmt(sum + self.primaryBudgetAllocationVM().OpeningBalance());

                $.each(response.primaryBudgetById, function (index, val) {
                    sum -= val.BudgetAmount;
                });

                self.TotlaAvailableBudgetForYear(sum + self.primaryBudgetAllocationVM().OpeningBalance());
            }
            else {
                self.IsBudgetDataExist(false);
                self.primaryBudgetAllocationVM().OpeningBalance('');
                Common.DisplayError("No Budget data Exist for this Year. Please Create an Annual Budget For This year.");
            }
            $.each(self.FinancialYears(), function (index, val) {
                if (Id == "")
                    Id = 1;
                if (val.Id() == Id)
                    FYYearCode = val.FYYearCode();
            });
            self.FinancialYear().FYYearCode(FYYearCode);
        }
    }

    function BudgetAllocationVMBeginSuccessHandler(response) {
        ko.mapping.fromJS(response.Departments, {}, self.DepartmentDropDown);
        ko.mapping.fromJS(response.FinancialYears, {}, self.FinancialYears);
        ko.mapping.fromJS(response.FinancialYear, {}, self.FinancialYear);
        if (response.PrimaryBudgetAllocationVM != null) {
            ko.mapping.fromJS(response.PrimaryBudgetAllocationVM, {}, self.primaryBudgetAllocationVM);
            self.IsBudgetDataExist(true);
        }
        else {
            self.primaryBudgetAllocationVM().OpeningBalance('');
            self.IsBudgetDataExist(false);
            Common.DisplayError("No Budget data Exist for this Year. Please Create an Annual Budget For This year.");
        }
    }

    self.budgetAllocationData().DepartmentId.subscribe(function (item) {
        if (item != undefined && item != "") {

            var IsWorkCircleExits = ko.utils.arrayFirst(self.DepartmentDropDown(), function (data) {
                if (data.DepartmentId() == parseInt(item)) {

                    return data.IsWorkCircle() == true;
                }
            });

            self.WorkCircleDropDown([]);
            self.loadProjectTypeList(item, 0);

            if (IsWorkCircleExits) {
                self.IsWorkCodeExists(true);
                //self.loadVillSectorDropDownList(item, item);
                self.loadWork_CirclesByDepartment(item);
            } else {
                self.IsWorkCodeExists(false);
                //self.loadWorkCodeByDepartment(item);
            }
        }
        else {
            self.WorkCircleDropDown([]);
        }
    });

    self.loadProjectTypeList = function (item, CatId) {
        if (item != null && item != "") {
            Common.Ajax('GET', '/Budget/GetProjectTypeDropDown', { ProjectCategory: item }, 'json', TypeSuccessHandler);
            function TypeSuccessHandler(response) {
                if (response.length > 0) {
                    ko.mapping.fromJS(response, {}, self.ProjectTypeDropDown);
                }
            }
        }
    }

    self.budgetAllocationData().WorkCircleId.subscribe(function (item) {
        if (item != undefined && item != "") {
            Common.Ajax('GET', '/Budget/GetAllWorkCodeDropDownByCircleId', { WorkCircleId: parseInt(item) }, 'json', WorkCodeByCircleSuccessHandler);
            function WorkCodeByCircleSuccessHandler(response) {
                ko.mapping.fromJS(response, {}, self.WorkCodeDropDown);
            }
        }
    });

    self.departmentName = function () {
        var departmentName = '';
        $.each(self.DepartmentDropDown(), function (index, item) {
            if (item.DepartmentId() == budgetAllocation.budgetAllocationData().DepartmentId()) {
                departmentName = item.DepartmentName();
                return false;
            }
        });
        return departmentName;
    }

    self.workCodeName = function () {
        var workCodeName = '';
        self.workCodeDescriptionName('');
        $.each(self.WorkCodeDropDown(), function (index, item) {
            if (item.WorkId() == budgetAllocation.budgetAllocationData().WorkCodeId()) {
                workCodeName = item.WorkCodeId();
                self.workCodeDescriptionName(item.WorkCodeDescription());
                return false;
            }
        });
        return workCodeName;
    }

    self.loadWorkCodeByDepartment = function (departmentId) {
        Common.Ajax('GET', '/Budget/GetAllWorkCodeDropDownByDepartmentId', { departmentId: departmentId }, 'json', WorkCodeDepartmentSuccessHandler);
    }

    function WorkCodeDepartmentSuccessHandler(response) {
        ko.mapping.fromJS(response, {}, self.WorkCodeDropDown);
    }

    self.budgetAllocationData().WorkCircleId.subscribe(function (item) {
        if (item != undefined && item != "") {
            //WorkCode Drop Down
            Common.Ajax('GET', '/Budget/GetAllWorkCodeDropDownByWorkCircleId', { workCircleId: item }, 'json', WorkCodeGetSuccessHandler);
            function WorkCodeGetSuccessHandler(response) {
                ko.mapping.fromJS(response, {}, self.WorkCodeDropDown);
            }
        } else {
            ko.mapping.fromJS([], {}, self.WorkCodeDropDown);
            budgetAllocation.budgetAllocationData().WorkCodeId('');
        }
    })

    self.loadWork_CirclesByDepartment = function (DepartmentValue) {
        if (DepartmentValue != "") {
            Common.Ajax('GET', '/Budget/GetWorkCircleDropDownByDepartment', { DepartmentId: DepartmentValue }, 'json', WorkCircleByDepartmentSuccessHandler);
            function WorkCircleByDepartmentSuccessHandler(response) {
                if (response.length > 0) {
                    ko.mapping.fromJS(response, {}, self.WorkCircleDropDown);
                }
                else {
                    self.WorkCircleDropDown([]);
                    Common.DisplayError("No Work Circle Exists.");
                }
            }
        }
    }

    self.BackToGrid = function () {
        //window.location.href = '/Budget/AllocationGrid';
        window.location.href = "/Budget/BudgetEstimateGrid?yearId=" + self.FinancialYear().Id();
    }

    self.SaveData = function () {
        if ($("#BudgetAllocate").validationEngine('validate', { validateNonVisibleFields: false })) {
            var url = '/Budget/SaveBudgetEstimationData';

            // in case of budget allocation for project
            var projectBudgetToAllocate = parseInt(budgetAllocation.budgetAllocationData().BudgetAmount());
            if (budgetAllocation.budgetAllocationData().BudgetAmount() > 0) {
                if (budgetAllocation.budgetAllocationData().BudgetAmount() > self.budgetAllocationData().BudgetBalanceAmountSUM()) {
                    return Common.DisplayError(budgetAmountMoreThanWorkCodeBalance);
                }
            }

            self.budgetAllocationData().PrimaryBudgetId(self.primaryBudgetAllocationVM().Id());
            var dataToPost = ko.toJSON(self.budgetAllocationData());
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', successBudgetAllocationSaveHandler);
        }
        else {
            $("#BudgetAllocate").validationEngine({});
        }
    }

    function successBudgetAllocationSaveHandler(response) {
        if (response.Status != null) {
            if (response.Status == '5') {
                window.location.hash = true;
                window.location.href = "/Budget/BudgetEstimateGrid?yearId=" + self.FinancialYear().Id() + window.location.hash;
            } else {
                Common.DisplayError(response.Message);
            }
        }
        else {
            Common.DisplayError('something went wrong');
        }
    }

    self.editBudgetGrid = function (budget) {
        var YearId = self.FinancialYear().Id();
        window.location.href = "/Budget/Edit?id=" + budget.Id() + "&YearId=" + YearId;
    }

    self.CancelEditBudgetGrid = function (budget) {
        budget.IsVisible(!budget.IsVisible());
    }

    self.GetBudgetData = function (budgetGridId) {
        Common.Ajax('GET', '/Budget/GetBudgetEstimateDataById', { BudgetId: budgetGridId }, 'json', BudgetDataByIdGetSuccessHandler);
        function BudgetDataByIdGetSuccessHandler(response) {
            ko.mapping.fromJS(response, {}, self.budgetAllocationData);
        }
    }
}