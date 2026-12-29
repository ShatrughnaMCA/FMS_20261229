var PrimaryBudgetPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.BudgetCode = ko.observable();
    self.FinancialYearId = ko.observable();
    self.OpeningBalance = ko.observable(0);
    self.IsActive = ko.observable();
    self.BudgetClosed = ko.observable();
    self.ClosureDate = ko.observable();
}
var PrimaryBudgetDetailPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.PrimaryBudgetId = ko.observable();
    self.FinancialYearId = ko.observable();
    self.Description = ko.observable();
    self.OpeningBalance = ko.observable();
    self.IsActive = ko.observable();
}

var FinancialYearPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.FYStartDate = ko.observable();
    self.FYEndDate = ko.observable();
    self.FYYearCode = ko.observable();
    self.IsActive = ko.observable();
    self.IsCurrentFinancialYear = ko.observable();
}

var AnnualBudgetVVM = function () {
    var self = this;
    self.PrimaryBudgetVM = ko.observable(new PrimaryBudgetPrototype());
    self.BudgetDetailVM = ko.observable(new PrimaryBudgetDetailPrototype());
    self.FinancialYearVM = ko.observable(new FinancialYearPrototype());

    self.BudgetDetailList = ko.observableArray([]);

    self.FinancialYearCode = ko.observable(4);
    self.ActivePage = ko.observable();

    self.InitializeAnnualPage = function () {
        self.ActivePage("Annual");
        self.BindFinancialYearDropDownList();
        self.BindAnnualBudgetByFinancialYear(self.FinancialYearCode());
    };

    self.BindFinancialYearDropDownList = function () {
        jQuery("#FinancialYearDropDownList").kendoDropDownList({
            "dataBound": self.FinancialYearDropDownListDataBoundEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetFinancialYearListAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "FinancialYear",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "FinancialYearId",
            "optionLabel": "--select--",
            "index": 3
        });
    };

    self.FinancialYearDropDownListDataBoundEvent = function (e) {
        var FY = e.sender.dataSource.data().find(x => x.IsCurrentFinancialYear == true);
        if (FY != undefined) {
            self.FinancialYearCode(FY.FinancialYearId);
            jQuery("#FinancialYearDropDownList").data("kendoDropDownList").value(FY.FinancialYearId);
        }
    };

    self.FinancialYearCode.subscribe(function (item) {
        if (item != undefined && item != "") {
            self.BindAnnualBudgetByFinancialYear(item);
        }
        else {
            self.BindAnnualBudgetByFinancialYear(self.FinancialYearCode());
        }
    });

    self.BindAnnualBudgetByFinancialYear = function (FYId) {
        if (FYId != undefined && FYId != "") {
            Common.Ajax('GET', '/Budget/GetAnnualBudget', { FinancialYearId: FYId }, 'json', self.BindAnnualBudgetSuccessResponse);
        }
    };

    self.BindAnnualBudgetSuccessResponse = function (response) {
        ko.mapping.fromJS(response.BudgetDetailList, {}, self.BudgetDetailList);
    };

    self.Back = function () {
        window.location.href = "/Budget/Index/198";
    };

    self.deleteBudgetDetail = function () {

    };

    self.TatalAvailableBudget = ko.computed(function () {
        var sum = 0;
        var arr = self.BudgetDetailList();

        if (arr.length > 0) {
            var revenue = arr.find(x => x.Description() == "RECEIPT");
            var expense = arr.find(x => x.Description() == "EXPENSE");
            sum = parseFloat(revenue.OpeningBalance()) - parseFloat(expense.OpeningBalance())
        }

        return sum;
    });

    self.create = function () {
        self.PrimaryBudgetVM().FinancialYearId(self.FinancialYearVM().Id());
        if ($("#ContentAreaBudget").validationEngine('validate', { validateNonVisibleFields: false })) {
            var url = '/Budget/Annual';
            var dataToPost = ko.toJSON(BudgetAnnualVM);
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveBudgetSuccessResponse);
        }
        else {
            $("#ContentAreaBudget").validationEngine({});
        }
    };

    self.SaveBudgetSuccessResponse = function (response) {
        if (response) {
            ko.mapping.fromJS(response, {
                PrimaryBudgetVM: PrimaryBudgetMapping,
                BudgetDetailVMs: BudgetDetailMapping
            }, self);
            Common.DisplaySuccess('budget details saved successfully.');
        }
    };

};




