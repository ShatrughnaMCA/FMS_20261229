var Dashboard = function () {
    var self = this;

    self.FinancialYear = ko.observable();
    self.FinancialYearList = ko.observableArray([]);
    self.TotalBugdet_ChartOne = ko.observable();
    self.Total_ChartTwo = ko.observable();
    self.Total_ChartThree = ko.observable();
    self.Total_ChartFour = ko.observable();
    self.Total_ReceiptBudget = ko.observable();


    self.InitializeBasicData = function () {
        self.BindFinancialYear();
        self.loadDashboardCharts(5);
        $('#FYDropDownList').data("kendoDropDownList").value(5);
    }

    self.BindFinancialYear = function () {
        //Common.Ajax('GET', '/Setup/GetFinancialYearDropDown', null, 'json', FinancialYearSuccessHandler);
        Common.Ajax('GET', '/Common/GetFinanialYearListAsDataSource', null, 'json', FinancialYearSuccessHandler);

        function FinancialYearSuccessHandler(response) {
            if (response.Total > 0) {
                ko.mapping.fromJS(response.Data, {}, self.FinancialYearList);
                var id = response.Data.filter(x => x.IsCurrentFinancialYear == true)[0].Id;
                self.FinancialYear(id);
                $('#FYDropDownList').data("kendoDropDownList").value(id);
                //
                self.loadDashboardCharts(id);
            }
            else {
                self.FinancialYearList([]);
                Common.DisplayError("No financial year exists.");
            }
        }
    }

    self.FinancialYear.subscribe(function (data) {
        if (data != undefined && data != null) {
            self.loadDashboardCharts(data);
        }
    })

    self.loadDashboardCharts = function (fyId) {
        Common.Ajax('GET', '/Setup/GetDashboardCharts', { FinancialYearId: fyId, FromDate: null, ToDate: null }, 'json', DashboardChartSuccessHandler);
    }

    function DashboardChartSuccessHandler(response) {
        if (response.length > 0) {
            var chart_BudgetType = [];
            var chart_BudgetAllocatedConsumed = [];
            var chart_RevenueCollection = [];
            var chart_ExpenseRealisation = [];
            var chart_RevenueCollectionDepartment = [];
            var chart_DepartmentWiseExpense = [];

            var chart_BudgetRevenueCollection = [];
            var chart_TotalBudget = [];

            var chart_BudgetType_TotalBudget = 0;
            var chart_BudgetAllocated_Total = 0;
            var chart_RevenueCollection_Total = 0;
            var chart_ExpenseRealisation_Total = 0;
            var chart_ReceiptBudget_Total = 0;

            if (response != null && response.length > 0) {
                for (var i = 0; i < response.length; i++) {

                    if (response[i].FilterType == "BudgetType") {
                        if (response[i].slno == 1) chart_BudgetType_TotalBudget = parseFloat(response[i].CountFirst);
                        else
                            chart_BudgetType.push([response[i].Name + " - (" + response[i].CountFirst.toLocaleString('en-IN', { style: 'currency', currency: 'INR' }) + ")", response[i].CountFirst, response[i].Name + response[i].CountFirst.toLocaleString('en-IN', { style: 'currency', currency: 'INR' })]);
                    }

                    if (response[i].FilterType == "BudgetAllocatedType") {
                        if (response[i].slno == 4) chart_BudgetAllocated_Total = parseFloat(response[i].CountFirst);
                        //else
                        chart_BudgetAllocatedConsumed.push([response[i].Name + " - (" + response[i].CountFirst.toLocaleString('en-IN', { style: 'currency', currency: 'INR' }) + ")", response[i].CountFirst, response[i].Name + " " + response[i].CountFirst.toLocaleString('en-IN', { style: 'currency', currency: 'INR' })]);
                    }

                    if (response[i].FilterType == "RevenueCollection") {
                        chart_RevenueCollection_Total = parseFloat(chart_RevenueCollection_Total) + parseFloat(response[i].CountFirst);
                        //if (response[i].slno == 5) chart_RevenueCollection_Total = parseFloat(response[i].CountFirst);
                        //else
                        chart_RevenueCollection.push([response[i].Name + " - (" + response[i].CountFirst.toLocaleString('en-IN', { style: 'currency', currency: 'INR' }) + ")", response[i].CountFirst, response[i].Name + " " + response[i].CountFirst.toLocaleString('en-IN', { style: 'currency', currency: 'INR' })]);
                    }

                    if (response[i].FilterType == "ExpenseRealisation") {
                        if (response[i].slno == 7) chart_ExpenseRealisation_Total = parseFloat(response[i].CountFirst);
                        //else
                        chart_ExpenseRealisation.push([response[i].Name + " - (" + response[i].CountFirst.toLocaleString('en-IN', { style: 'currency', currency: 'INR' }) + ")", response[i].CountFirst, response[i].Name + " " + response[i].CountFirst.toLocaleString('en-IN', { style: 'currency', currency: 'INR' })]);
                    }

                    //if (response[i].FilterType == "RevenueCollectionDepartment") {
                    //    chart_RevenueCollectionDepartment.push([response[i].Name + " - (Rs." + response[i].CountFirst + ")", response[i].CountFirst, response[i].Name + " Rs." + response[i].CountFirst]);
                    //}

                    //if (response[i].FilterType == "DepartmentWiseExpense") {
                    //    chart_DepartmentWiseExpense.push([response[i].Name + " - (Rs." + response[i].CountFirst + ")", response[i].CountFirst, response[i].Name + " Rs." + response[i].CountFirst]);
                    //}
                    if (response[i].FilterType == "BudgetByType") {
                        chart_RevenueCollectionDepartment.push([response[i].Name + " - (" + response[i].CountFirst.toLocaleString('en-IN', { style: 'currency', currency: 'INR' }) + ")", response[i].CountFirst, response[i].Name + " " + response[i].CountFirst.toLocaleString('en-IN', { style: 'currency', currency: 'INR' })]);
                    }

                    if (response[i].FilterType == "ExpenseByBudgetType") {
                        chart_DepartmentWiseExpense.push([response[i].Name + " - (" + response[i].CountFirst.toLocaleString('en-IN', { style: 'currency', currency: 'INR' }) + ")", response[i].CountFirst, response[i].Name + " " + response[i].CountFirst.toLocaleString('en-IN', { style: 'currency', currency: 'INR' })]);
                    }

                    if (response[i].FilterType == "TotalBudget") {
                        chart_TotalBudget.push([response[i].Name + " - (" + response[i].CountFirst.toLocaleString('en-IN', { style: 'currency', currency: 'INR' }) + ")", response[i].CountFirst, response[i].Name + " " + response[i].CountFirst.toLocaleString('en-IN', { style: 'currency', currency: 'INR' })]);
                    }
                    if (response[i].FilterType == "BudgetRevenueCollection") {
                        chart_ReceiptBudget_Total = parseFloat(chart_ReceiptBudget_Total) + parseFloat(response[i].CountFirst);
                        chart_BudgetRevenueCollection.push([response[i].Name + " - (" + response[i].CountFirst.toLocaleString('en-IN', { style: 'currency', currency: 'INR' }) + ")", response[i].CountFirst, response[i].Name + " " + response[i].CountFirst.toLocaleString('en-IN', { style: 'currency', currency: 'INR' })]);
                    }
                }
            }

            self.TotalBugdet_ChartOne(chart_BudgetType_TotalBudget.toLocaleString('en-IN', {style:'currency',currency:'INR'}));
            self.Total_ChartTwo(chart_BudgetAllocated_Total.toLocaleString('en-IN', { style: 'currency', currency: 'INR' }));
            self.Total_ChartThree(chart_RevenueCollection_Total.toLocaleString('en-IN', { style: 'currency', currency: 'INR' }));
            self.Total_ChartFour(chart_ExpenseRealisation_Total.toLocaleString('en-IN', { style: 'currency', currency: 'INR' }));
            self.Total_ReceiptBudget(chart_ReceiptBudget_Total.toLocaleString('en-IN', { style: 'currency', currency: 'INR' }));
            //self.Total_ReceiptBudget(chart_ReceiptBudget_Total);

            //$("#TotalRevenueCollected").digits();
            //$("#TotalBudgetAllocated").digits();
            //$("#TotalBudgetCollected").digits();
            //$("#TotalExpenseCollected").digits();

            drawChartPieChart(chart_BudgetType, 'piechart_BudgetType', 'Budget Type', 'Total');
            drawChartPieChart(chart_BudgetAllocatedConsumed, 'piechart_BudgetAllocatedConsumed', 'Budget Consumed', 'Total');
            drawChartPieChart(chart_RevenueCollection, 'piechart_RevenueCollection', 'Budget Type', 'Total');
            drawChartPieChart(chart_ExpenseRealisation, 'piechart_ExpenseRealisation', 'Budget Type', 'Total');
            drawChartPieChart(chart_RevenueCollectionDepartment, 'piechart_RevenueCollectionDepartment', 'Department', 'Revenue');
            drawChartPieChart(chart_DepartmentWiseExpense, 'piechart_DepartmentWiseExpense', 'Department', 'Expense');

            drawChartPieChart(chart_TotalBudget, 'piechart_TotalBudget', 'Authority', 'Revenue');
            drawChartPieChart(chart_BudgetRevenueCollection, 'piechart_BudgetRevenueCollection', 'Authority', 'Budget');

            $("#NoDashboardData").hide();
            $("#DashboardData").show();
        } else {
            $("#NoDashboardData").show();
            $("#DashboardData").hide();
        }
    }
}