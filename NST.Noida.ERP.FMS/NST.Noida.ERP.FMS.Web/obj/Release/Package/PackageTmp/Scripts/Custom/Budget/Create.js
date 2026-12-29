var BudgetAnnual = function (data) {
    var self = this;
    self.PrimaryBudgetVM = ko.observable(new PrimaryBudget(null));
    self.BudgetDetailVMs = ko.observableArray([new BudgetDetail(null)]);
    self.RetainedEarningVMs = ko.observableArray([]);
    self.BudgetSources = ko.observableArray();
    self.BudgetFundingCostTypes = ko.observableArray();
    self.FinancialYearVM = ko.observable(new FinancialYear());
    self.FinancialYears = ko.observableArray();
    self.IsTodayInCurrentFinancial = ko.observable();


    self.addBudgetDetail = function () {
        self.BudgetDetailVMs.push(new BudgetDetail());
    };
    var BudgetAnnualVM = {
        PrimaryBudgetVM: self.PrimaryBudgetVM,
        BudgetDetailVMs: self.BudgetDetailVMs
    }
    self.displayBudget = function (Id, FYYearCode) {
        if (isNaN(Id)) {
            Id = Id();
            FYYearCode = FYYearCode();
        }
        self.FinancialYearVM().Id(Id);
        self.FinancialYearVM().FYYearCode(FYYearCode);
        self.GetAnnualBudget(Id)
    }
    self.GetAnnualBudget = function (FinancialYearId) {
        Common.Ajax('GET', '/Budget/GetAnnualBudget', { FinancialYearId: FinancialYearId }, 'json', self.BudgetAnnualVMSuccessHandler);
    }

    self.Back = function () {
        window.location.href = "/Budget/Index/198";
    }

    self.BudgetAnnualVMSuccessHandler = function (response) {

        self.BudgetSources(response.BudgetSources);
        self.BudgetFundingCostTypes(response.BudgetFundingCostTypes);
        self.FinancialYears(response.FinancialYears);
        self.IsTodayInCurrentFinancial(response.IsTodayInCurrentFinancial);
        ko.mapping.fromJS(response.FinancialYear, {}, self.FinancialYearVM);
        ko.mapping.fromJS(response.RetainedEarningVMs, {}, self.RetainedEarningVMs);
        
        if (response.PrimaryBudgetVM != null) {
            ko.mapping.fromJS(response, {
                PrimaryBudgetVM: PrimaryBudgetMapping,
                BudgetDetailVMs: BudgetDetailMapping
            }, self);
            //Common.DisplaySuccess("Data loaded Successfully!");
        }
        else {
            self.PrimaryBudgetVM(new PrimaryBudget(null));
            self.BudgetDetailVMs([new BudgetDetail(null)]);
            //Common.DisplayError("No record found!");
        }

    }
    self.isaddBudgetDetail = function (index) {
        if (self.BudgetDetailVMs().length >= self.BudgetSources().length)
            return false;
        if (self.BudgetDetailVMs().length == 1 || self.BudgetDetailVMs().length == (index + 1))
            return true;
        return false;
    }

    self.deleteBudgetDetail = function () {

    }

    self.TatalAvailableBudget = ko.computed(function () {
        var sum = 0;
        var arr = self.BudgetDetailVMs();
        for (var i = 0; i < arr.length; i++) {
            if (!isNaN(arr[i].TotalBudgetfromSource()))
                sum += parseFloat(arr[i].TotalBudgetfromSource());
        }

        var arr1 = self.RetainedEarningVMs();
        for (var i = 0; i < arr1.length; i++) {
            if (!isNaN(arr1[i].OpeningBalance()))
                sum += parseFloat(arr1[i].OpeningBalance());
        }

        if (self.PrimaryBudgetVM().OpeningBalance() == undefined)
            return sum + 0;
        else
            return sum + parseFloat(self.PrimaryBudgetVM().OpeningBalance());
    });

    self.create = function () {
        self.PrimaryBudgetVM().FinancialYearId(self.FinancialYearVM().Id());
        if ($("#ContentAreaBudget").validationEngine('validate', { validateNonVisibleFields: false })) {
            var url = '/Budget/Annual';
            var dataToPost = ko.toJSON(BudgetAnnualVM);
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', successBudgetCreateHandler);
        }
        else {
            $("#ContentAreaBudget").validationEngine({});
        }
    }

    function successBudgetCreateHandler(response) {
        if (response) {
            ko.mapping.fromJS(response, {
                PrimaryBudgetVM: PrimaryBudgetMapping,
                BudgetDetailVMs: BudgetDetailMapping
            }, self);
            Common.DisplaySuccess('budget details saved successfully.');
        }
    }
    if (data != null) {
        self.BudgetAnnualVMSuccessHandler(data);
    }
}


var PrimaryBudget = function (data) {
    var self = this;
    self.Id = ko.observable();
    self.BudgetCode = ko.observable();
    self.FinancialYearId = ko.observable();
    self.OpeningBalance = ko.observable(0);
    if (data != null)
        ko.mapping.fromJS(data, {}, self);
}
var BudgetDetail = function (data) {
    var self = this;
    self.Id = ko.observable();
    self.PrimaryBudgetId = ko.observable();
    self.SourceId = ko.observable();

    self.SourceName = ko.observable();

    self.FundingAmount = ko.observable();
    self.FundingCostTypeId = ko.observable(6);
    self.FundingCost = ko.observable();
    if (data != null)
        ko.mapping.fromJS(data, {}, self);
    self.TotalBudgetfromSource = ko.computed(function () {
        if (isNaN(self.FundingAmount()) || self.FundingAmount() == "")
            self.FundingAmount(0);
        if (isNaN(self.FundingCost()) || self.FundingCost() == "")
            self.FundingCost(0);
        
        var fundingCost = 0;
        if (self.FundingCostTypeId() == 6)
            fundingCost = self.FundingCost();
        else if (self.FundingCostTypeId() == 5) {
            fundingCost = (self.FundingAmount() * self.FundingCost()) / 100;
        }
        return parseFloat(self.FundingAmount()) - parseFloat(fundingCost);
    }, self);
}
var BudgetDetailMapping = {
    create: function (options) {
        return new BudgetDetail(options.data);
    }
};
var PrimaryBudgetMapping = {
    create: function (options) {
        return new PrimaryBudget(options.data);
    }
};
var FinancialYear = function () {
    var self = this;
    self.Id = ko.observable();
    self.FYStartDate = ko.observable();
    self.FYEndDate = ko.observable();
    self.FYYearCode = ko.observable();
    self.FYYear = ko.computed(function () {
        if (self.FYYearCode() != undefined)
            return self.FYYearCode();
    }, self);
}

