var ClosurePrototype = function () {
    var self = this;
    self.FinancialYearId = ko.observable();
    self.FinancialYear = ko.observable("2024-25");
    self.IsBudgetClosed = ko.observable(true);
    self.ClosureStatus = ko.observable("ACTIVE");
    self.ClosureDate = ko.observable();
    self.FyReceiptBudget = ko.observable();
    self.TotalReceiptAmount = ko.observable();
    self.OutstandingReceipt = ko.observable();
    self.FyPaymentBudget = ko.observable();
    self.ApprovedBudget = ko.observable();
    self.RevisedBudget = ko.observable();
    self.BudgetExpense = ko.observable();
    self.BudgetBalance = ko.observable();
}

var BudgetClosureVVM = function () {
    var self = this;
    self.ClosureVM = ko.observable(new ClosurePrototype());

    self.InitializeBasicInfo = function () {
        self.BindFinancialYearDropDownList();
        self.BindClosureBudgetReport(self.ClosureVM().FinancialYear());
    }

    self.BindFinancialYearDropDownList = function () {
        jQuery("#FinancialYearDropDownList").kendoDropDownList({
            "change": self.FinancialYearDropDownListChangeEvent,
            "dataBound": self.FinancialYearDropDownListDataBoundEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetFinancialYearListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "FinancialYear",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "FinancialYear",
            "optionLabel": "--select--"
        });
    };

    self.FinancialYearDropDownListDataBoundEvent = function (e) {
        if (e.sender != undefined) {
            var FY = e.sender.dataSource._data.find(x => x.IsCurrentFinancialYear == true);
            self.ClosureVM().FinancialYear(FY.FinancialYear);
            $("#FinancialYearDropDownList").data("kendoDropDownList").value(FY.FinancialYear);
        }
    }

    self.FinancialYearDropDownListChangeEvent = function (e) {
        //alert("FY change event");
        if (e.sender._cascadedValue != "" && e.sender._cascadedValue != undefined) {
            self.BindClosureBudgetReport(e.sender._cascadedValue);
            jQuery("#BudgetGridClosure").data("kendoGrid").dataSource.read();
        }
    }

    self.BindClosureBudgetReport = function (fy) {
        if (fy != undefined && fy != null) {
            $.ajax({
                url: '/Budget/GetBudgetClosureReport',
                data: ko.toJSON({ FinancialYear: fy }),
                contentType: 'application/json; charset=utf-8',
                type: 'POST',
                success: function (response) {
                    ko.mapping.fromJS(response, {}, self.ClosureVM);
                },
                error: function () {
                    // do something
                }
            });
        }
    }


    self.BudgetClosureAction = function () {
        var param = ko.toJSON({ fy: self.ClosureVM().FinancialYear() });
        Common.Ajax('GET', '/Budget/InitiateBudgetClosureProcess', null, 'json', BudgetClosureActionSuccessResponse);
        function BudgetClosureActionSuccessResponse(response) {
            if (response) {
                window.location.href = "/Budget/BudgetClosure/";
            }
            else {
                Common.DisplayError("Budget Could not be Initiated.");
            }
        }
    };

    

    self.BudgetClosureCancel = function () {
        window.location.href = "/Budget/Index/198";
    };

    //self.BudgetClosureAction = function () {
    //    Common.Ajax('GET', '/Budget/CloseBudgetClosureProcess', null, 'json', self.ClosureActionSuccessResponse);
    //}
    //self.ClosureActionSuccessResponse = function (response) {
    //    if (response) {
    //        window.location.href = "/Budget/BudgetClosure/";
    //    }
    //    else {
    //        Common.DisplayError("Budget Could not be Closed.");
    //    }
    //}

}