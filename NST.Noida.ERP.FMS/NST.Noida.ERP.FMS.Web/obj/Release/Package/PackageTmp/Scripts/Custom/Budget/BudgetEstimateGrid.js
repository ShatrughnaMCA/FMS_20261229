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
    self.TypeId = ko.observable();
    self.ProjectTypeName = ko.observable();
}

var WorkCodePrototype = function () {
    var self = this;
    self.WorkCodeId = ko.observable();
    self.WorkAccountCode = ko.observable();
    self.WorkCodeDescription = ko.observable();
    self.WorkDepartmentId = ko.observable();
}

var FinancialYearVM = function () {
    var self = this;
    self.Id = ko.observable();
    self.FYStartDate = ko.observable();
    self.FYEndDate = ko.observable();
    self.FYYearCode = ko.observable();
    self.FinancialYear = ko.computed(function () {
        if (self.FYYearCode() != undefined)
            return self.FYYearCode().substring(2);
    }, self);
}

var BudgetApprovalDataVM = function () {
    var self = this;
    self.BudgetEstimateIds = ko.observableArray();
    self.BudgetEstimates = ko.observableArray();
    self.Status = ko.observable();
    self.Remark = ko.observable();
}

var EstimateRowData = function () {
    var self = this;
    self.Id = ko.observable();
    self.BudgetAmount = ko.observable();
    self.IsPreviousBudgetAdded = ko.observable();
}

var BudgetAllocation = function () {
    var self = this;

    self.budgetAllocationData = ko.observable(new AllocationPrototype());
    self.primaryBudgetAllocationDetailVM = ko.observableArray([]);
    self.WorkCode = ko.observable(new WorkCodePrototype());
    self.DepartmentDropDown = ko.observableArray([]);
    self.WorkCircleDropDown = ko.observableArray([]);
    self.WorkCodeDropDown = ko.observableArray([]);
    self.ProjectTypeDropDown = ko.observableArray([]);

    //object to send data for approval
    self.DataSentForApproval = ko.observableArray([]);

    self.FinancialYear = ko.observable(new FinancialYearVM());
    self.FinancialYears = ko.observableArray();
    self.IsWorkCodeExists = ko.observable(true);

    self.BudgetEstimateStatus = ko.observable(new BudgetApprovalDataVM());
    self.BudgetEstimateRowData = ko.observable(new EstimateRowData());

    self.displayBudget = function (Id, FYYearCode) {
        if (isNaN(Id)) {
            Id = Id();
            FYYearCode = FYYearCode();
        }

        self.FinancialYear().Id(Id);
        self.FinancialYear().FYYearCode(FYYearCode);
        Common.Ajax('GET', '/Budget/GetBudgetEstimationData', { FinancialYearId: self.FinancialYear().Id() }, 'json', BudgetAllocationVMSuccessHandler);
    }

    function BudgetAllocationVMSuccessHandler(response) {
        ko.mapping.fromJS(response.Departments, {}, self.DepartmentDropDown);
        ko.mapping.fromJS(response.FinancialYears, {}, self.FinancialYears);
        ko.mapping.fromJS(response.FinancialYear, {}, self.FinancialYear);
        $('#BudgetGridData').data('kendoGrid').dataSource.read();
        $('#ApproverData').data('kendoGrid').dataSource.read();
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
            $.each(self.FinancialYears(), function (index, val) {
                if (Id == "")
                    Id = 1;
                if (val.Id() == Id)
                    FYYearCode = val.FYYearCode();
            });
            self.FinancialYear().FYYearCode(FYYearCode);
            $('#BudgetGridData').data('kendoGrid').dataSource.read();
            $('#ApproverData').data('kendoGrid').dataSource.read();
        }
    }

    self.Back = function () {
        window.location.href = "/Budget/Index/198";
    }

    self.budgetAllocationData().DepartmentId.subscribe(function (item) {
        if (item != undefined && item != "") {

            var IsWorkCircleExits = ko.utils.arrayFirst(self.DepartmentDropDown(), function (data) {
                if (data.DepartmentId() == parseInt(item))
                    return data.IsWorkCircle() == true;
            });

            self.WorkCircleDropDown([]);
            self.loadProjectTypeList(item, 0);
            budgetAllocation.budgetAllocationData().WorkCodeId('');

            if (IsWorkCircleExits) {
                self.IsWorkCodeExists(true);
                self.loadWork_CirclesByDepartment(item);
            } else {
                self.IsWorkCodeExists(false);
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

    self.editBudgetGrid = function (budget) {
        var YearId = self.FinancialYear().Id();
        window.location.href = "/Budget/EditEstimate?id=" + budget.Id() + "&YearId=" + YearId;
    }

    self.sendForApproval = function () {

        var grid = $("#BudgetGridData").data("kendoGrid");
        for (var i = 0; i < grid.dataSource.total(); i++) {
            var dataRow = grid.dataSource.data()[i];
            if (dataRow.IsVisible == true)
                self.DataSentForApproval.push(dataRow);
        }

        if (self.DataSentForApproval().length == 0) {
            Common.DisplayError("Select a budget to send for Approval");
        }
        else {
            var url = '/Budget/BudgetSentForApproval';
            var dataToPost = ko.toJSON(self.DataSentForApproval());
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', successBudgetSentForApprovalHandler);
        }
    }

    function successBudgetSentForApprovalHandler(response) {
        if (response) {
            Common.DisplaySuccess("Budgets successfully sent for Approval!");
            $('#BudgetGridData').data('kendoGrid').dataSource.read();
            $('#masterCheckBox').prop('checked', false);
            $("#BudgetGridData").data("kendoGrid").tbody.find('tr').removeClass('k-state-selected');
            checkCount = 0;
        }
        else {
            Common.DisplayError("Budget not sent for Approval!");
        }
        self.DataSentForApproval.removeAll();
    }

    self.Approved = function () {
        setBudgetEstimateIdValue();
        if (self.BudgetEstimateStatus().BudgetEstimateIds().length == 0) {
            Common.DisplayError("Select Atleast one Budget data to be Approved!");
        }
        else {
            $('#SetRemarkPopUp').modal('show');
            self.BudgetEstimateStatus().Status(parseInt(approved));
        }
    }

    self.Rejected = function () {
        setBudgetEstimateIdValue();
        if (self.BudgetEstimateStatus().BudgetEstimateIds().length == 0) {
            Common.DisplayError("Select Atleast one Budget data to be Rejected!");
        }
        else {
            $('#SetRemarkPopUp').modal('show');
            self.BudgetEstimateStatus().Status(parseInt(rejected));
        }
    }

    function setBudgetEstimateIdValue() {
        $.each($("#ApproverData").data("kendoGrid").dataSource.data(), function (index, val) {
            var idval = 'div#ApproverCircle_' + val.WorkCircleId + " tr.k-state-selected";
            var allSelected = $(idval);
            //var data = $(idval).data("kendoGrid").dataSource.data();
            $.each(allSelected, function (num, value) {
                //self.BudgetEstimateRowData.push(new EstimateRowData());
                var row = $(this);
                var grid = row.closest(".k-grid").data("kendoGrid");
                var dataItem = grid.dataItem(row);
                self.BudgetEstimateRowData().Id(dataItem.BudgetId);
                self.BudgetEstimateRowData().IsPreviousBudgetAdded(dataItem.IsPreviousBudgetAdded);
                self.BudgetEstimateRowData().BudgetAmount(dataItem.BudgetAmount);
                self.BudgetEstimateStatus().BudgetEstimates.push(self.BudgetEstimateRowData());
                self.BudgetEstimateStatus().BudgetEstimateIds.push(dataItem.BudgetId);
            });
        });
    }

    self.ApprovalRejection = function () {
        var url = '/Budget/SendForNextApproval';
        self.BudgetEstimateStatus().Remark($("#txtRemark").val().toString());
        var dataToPost = ko.toJSON(self.BudgetEstimateStatus());
        Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', successApproveRejectSaveHandler);
        function successApproveRejectSaveHandler(response) {
            if (response) {
                window.location.hash = self.BudgetEstimateStatus().Status();
                window.location.href = "/Budget/BudgetEstimateGrid?yearId=" + self.FinancialYear().Id() + window.location.hash;
            }
        }
    }
}