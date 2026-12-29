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
    self.IsVillage = ko.observable();
    self.WorkCircleId = ko.observable();
    self.WorkCodeId = ko.observable();
    self.ProjectId = ko.observable();
    self.BudgetAmount = ko.observable();
    self.IsVisible = ko.observable(false);
    self.AccountHead = ko.observable();
    self.PrimaryAccount = ko.observable();
    self.IntermediateAccount = ko.observable();
    self.WorkCircle = ko.observable();
    self.WorkCode = ko.observable();
    self.Project = ko.observable();
    self.AccountCategory = ko.observable();
    self.Sector_VillageName = ko.observable();
    self.DepartmentName = ko.observable();
    self.ProjectTypeName = ko.observable();

    // budget balance and amount
    self.BudgetBalanceAmountSUM = ko.observable();
    self.BudgetAmountSUM = ko.observable();
    self.IsChargableAccount = ko.observable(false);

    self.WorkCodeTypeId = ko.observable();
    self.FinancialYearTypeId = ko.observable();
    self.WorkCodeDescription = ko.observable();
    self.ProjectType = ko.observable();
    self.LegacyAccountCode = ko.observable();
    self.FinancialYearId = ko.observable();
    self.FinancialYearCode = ko.observable();
    self.BudgetType = ko.observable();
    self.BudgetTypeId = ko.observable();
    self.FYBudgetAmount = ko.observable();
    self.WorkCodeProposedBudget = ko.observable();
    self.WorkCodeBudgetAmount = ko.observable();
    self.WorkCodeBudgetExpense = ko.observable();
    self.WorkCodeBudgetBalance = ko.observable();
    self.WorkCodeEstimatedBudgetExpense = ko.observable();
    self.WorkCodeEstimatedBudgetBalance = ko.observable();
}

var BudgetAllocationVVM = function () {
    var self = this;
    self.BudgetAllocationVM = ko.observable(new AllocationPrototype());

    self.ActivePage = ko.observable();
    self.InitializeAllocationDetailPage = function (_budget) {
        self.ActivePage("AllocationDetail");
        if (_budget != undefined) {
            $.ajax({
                url: '/Budget/GetBudgetDetailsById',
                data: JSON.stringify({ model: _budget }),
                contentType: 'application/json; charset=utf-8',
                type: 'POST',
                success: function (response) {
                    ko.mapping.fromJS(response, {}, self.BudgetAllocationVM);
                },
                error: function () {
                    // do something
                }
            });
        }
        
    }

    self.AmountFormatted = function (amount) {
        if (amount != undefined && amount != null && amount > 0) {
            return amount.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ',');
        }
        else {
            return 0;
        }
    };

    

    self.displayBudgetOnEdit = function (Id, fyid) {
        if (Id != '' && fyid != '') {
            Id = parseInt(Id);
            self.BudgetAllocationVM().Id(Id);
            self.BudgetAllocationVM().FinancialYearId(fyid);
           
            var challan = { Id: self.BudgetAllocationVM().Id(), FinancialYearId: self.BudgetAllocationVM().FinancialYearId() };
            $.ajax({
                url: '/Budget/GetBudgetDetailsById',
                //data: { Id: self.BudgetAllocationVM().Id(), FinancialYearId: self.FinancialYear().Id() },
                data: JSON.stringify({ model: challan }),
                contentType: 'application/json; charset=utf-8',
                type: 'POST',
                success: function (response) {
                    ko.mapping.fromJS(response, {}, self.BudgetAllocationVM);
                },
                error: function () {
                    // do something
                }
            });
        }
    }

    self.DisplayWorkCodeExpenseDetail = function () {
        window.location.href = '/Budget/WorkCodeExpenseDetail?workcodeid=' + _vvm.BudgetAllocationVM().WorkCodeId() + '&workcode=' + _vvm.BudgetAllocationVM().WorkCode();
    }
}