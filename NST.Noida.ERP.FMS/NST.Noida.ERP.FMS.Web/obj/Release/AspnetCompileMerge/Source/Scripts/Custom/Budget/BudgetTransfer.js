var AllocationPrototype = function () {
    var self = this;
    self.PrimaryBudgetId = ko.observable();
    self.FinancialYear = ko.observable();
    self.AccountCategoryId = ko.observable();
    self.AccountHeadId = ko.observable();
    self.WorkCodeId = ko.observable();
    self.WorkCodeId_Source = ko.observable();
    self.BudgetAmount_Source = ko.observable();
    self.BudgetBalance_Source = ko.observable();
    self.WorkCodeId_Destination = ko.observable();
    self.BudgetAmount_Destination = ko.observable();
    self.BudgetBalance_Destination = ko.observable();
    self.BudgetTransferAmount = ko.observable();
    self.TransferNarration = ko.observable();
    

    self.WorkCodeSourceName = function () {
        var WorkCodeSourceName = '';
        $.each(budgetTransfer.WorkCodeDropDown(), function (index, item) {
            if (item.WorkId() == self.WorkCodeId_Source()) {
                WorkCodeSourceName = item.WorkCodeId();
                return false;
            }
        });
        return WorkCodeSourceName;
    };
    self.WorkCodeDestinationName = function () {
        var WorkCodeDestinationName = '';
        $.each(budgetTransfer.WorkCodeDropDown(), function (index, item) {
            if (item.WorkId() == self.WorkCodeId_Destination()) {
                WorkCodeDestinationName = item.WorkCodeId();
                return false;
            }
        });
        return WorkCodeDestinationName;
    };
    self.FYYearCode == function () {
        var FYYearCode = '';
        $.each(budgetTransfer.FinancialYearDropDown(), function (index, item) {
            if (item.FYYearCode() == self.FinancialYear()) {
                FYYearCode = item.FYYearCode();
                return false;
            }
        });
        return FYYearCode;
    };
}

var WorkCodeTransferVM = function () {
    var self = this;
    self.Id = ko.observable();
    self.FYYearId = ko.observable();
    self.WorkCodeIdSource = ko.observable();
    self.WorkCodeBudgetSource = ko.observable();
    self.WorkCodeBudgetBalanceSource = ko.observable();
    self.WorkCodeIdDestination = ko.observable();
    self.WorkCodeBudgetDestination = ko.observable();
    self.WorkCodeBudgetBalanceDestination = ko.observable();
    self.TransferAmount = ko.observable();
    self.TransferDate = ko.observable();
    self.TransferNarration = ko.observable();
    self.CreatedBy = ko.observable();
    self.CreatedOn = ko.observable();

    self.WorkCodeSourceName = ko.observable();
    self.WorkCodeDestinationName = ko.observable();
    self.FYYearCode = ko.observable();
}

var BudgetTransfer = function () {
    var self = this;

    self.budgetAllocationData = ko.observable(new AllocationPrototype());
    self.AccountCategoryCombo = ko.observableArray([]);
    self.AccountHeadCombo = ko.observableArray([]);
    self.WorkCodeDropDown = ko.observableArray([]);
    self.FinancialYearDropDown = ko.observableArray([]);
    self.WorkCodeGrid = ko.observableArray([]);
    self.FilterdWorkCodeDescription = ko.observableArray();
    self.FilterdWorkCodeDescriptionDestination = ko.observableArray();
    //Account Category Drop Down
    Common.Ajax('GET', '/ChartOfAccount/GetAccountCategoryDropDown', {}, 'json', AccountCategorySuccessHandler);
    function AccountCategorySuccessHandler(response) {
        ko.mapping.fromJS(response, {}, self.AccountCategoryCombo);
    }

    //Account Head Drop Down
    self.budgetAllocationData().AccountCategoryId.subscribe(function (newValue) {
        if (isNaN(newValue) == false && newValue != "") {
            Common.Ajax('GET', '/ChartOfAccount/GetAllHeadDropDown', { CategoryId: newValue }, 'json', AccountHeadSuccessHandler);
            function AccountHeadSuccessHandler(response) {
                ko.mapping.fromJS(response, {}, self.AccountHeadCombo);
                self.budgetAllocationData().AccountHeadId('');
            }
        }
        else {
            self.budgetAllocationData().AccountHeadId('');
        }
    });

    self.budgetAllocationData().AccountHeadId.subscribe(function (newValue) {
        
        self.FilterdWorkCodeDescriptionDestination('');
        self.FilterdWorkCodeDescription('');
        self.budgetAllocationData().WorkCodeId_Source('')
            .BudgetAmount_Source('')
            .BudgetBalance_Source('')
            .WorkCodeId_Destination('')
            .BudgetAmount_Destination('')
            .BudgetBalance_Destination('')
            .BudgetTransferAmount('')
            .TransferNarration('');
        if (isNaN(newValue) == false && newValue != "") {
            Common.Ajax('GET', '/Budget/GetAllWorkCodeDropDownByAccountHead', { accountHeadId: newValue }, 'json', AccountHeadWorkCodeSuccessHandler);
            function AccountHeadWorkCodeSuccessHandler(response) {
                ko.mapping.fromJS(response, {}, self.WorkCodeDropDown);
                self.budgetAllocationData().WorkCodeId('');
            }
        }
        else {
            ko.mapping.fromJS([], {}, self.WorkCodeDropDown);
            self.budgetAllocationData()
                .WorkCodeId_Destination('')
                .WorkCodeId_Source('')
                .WorkCodeId('')
                .BudgetAmount_Source('')
                .BudgetAmount_Destination('')
                .BudgetBalance_Source('')
                .BudgetBalance_Destination('')
                .BudgetTransferAmount('')
                .TransferNarration('');
            
        }
    });

    self.budgetAllocationData().WorkCodeId_Source.subscribe(function (newValue) {
        if (isNaN(newValue) == false && newValue != "") {
            //Common.HideError();
            Common.Ajax('GET', '/Budget/GetAllBudgetDetailsByWorkCode', { workcode: parseInt(newValue) }, 'json', WorkCodeSourceSuccessHandler);
            function WorkCodeSourceSuccessHandler(response) {
                budgetTransfer.budgetAllocationData()
                    .BudgetBalance_Source(response.WorkCodeBudgetBalance)
                    .BudgetAmount_Source(response.WorkCodeBudgetAmount)
                    .BudgetTransferAmount(response.WorkCodeBudgetBalance);
            }
         
            var match = ko.utils.arrayFirst(self.WorkCodeDropDown(), function (item) {
                return item.WorkId() == newValue;
            });
            self.FilterdWorkCodeDescription(match.WorkCodeDescription());

        }
        else {
            budgetTransfer.budgetAllocationData()
                .BudgetBalance_Source('')
                .BudgetAmount_Source('')
                .BudgetTransferAmount('');

            self.FilterdWorkCodeDescription('');
        }
    });

    self.budgetAllocationData().WorkCodeId_Destination.subscribe(function (newValue) {
        if (isNaN(newValue) == false && newValue != "") {
            Common.Ajax('GET', '/Budget/GetAllBudgetDetailsByWorkCode', { workcode: parseInt(newValue) }, 'json', WorkCodeDestinationSuccessHandler);
            function WorkCodeDestinationSuccessHandler(response) {
                budgetTransfer.budgetAllocationData()
                    .BudgetBalance_Destination(response.WorkCodeBudgetBalance)
                    .BudgetAmount_Destination(response.WorkCodeBudgetAmount);
            }

            var match = ko.utils.arrayFirst(self.WorkCodeDropDown(), function (item) {
                return item.WorkId() == newValue;
            });
            self.FilterdWorkCodeDescriptionDestination(match.WorkCodeDescription());
        }
        else {
            budgetTransfer.budgetAllocationData()
                .BudgetBalance_Destination('')
                .BudgetAmount_Destination('');
            self.FilterdWorkCodeDescriptionDestination('');
        }
    });

    self.Back = function () {
        window.location.href = '/Budget/Index';
    }

    self.CalculateAmount = ko.computed(function () {
        var sum = 0;
        $.each(self.WorkCodeGrid(), function (index, item) {
            if (item.WorkCodeIdSource() == self.budgetAllocationData().WorkCodeId_Source()) {
                sum += item.TransferAmount();
            }
        });

        if (sum > self.budgetAllocationData().BudgetAmount_Source()) {

            return "erro";
        }

    }, this);

    self.addWorkCodeData = function () {

        if (self.budgetAllocationData().AccountHeadId() != undefined && self.budgetAllocationData().AccountHeadId() != null && self.budgetAllocationData().AccountHeadId() != "") {

            if ($("#BudgetTrasfer").validationEngine('validate', { validateNonVisibleFields: false })) {

                if (self.budgetAllocationData().WorkCodeId_Source() != "" && self.budgetAllocationData().WorkCodeId_Source() != undefined) {

                    if (self.budgetAllocationData().WorkCodeId_Destination() != "" && self.budgetAllocationData().WorkCodeId_Destination() != undefined) {

                        if (self.budgetAllocationData().WorkCodeId_Source() != self.budgetAllocationData().WorkCodeId_Destination()) {

                            if (self.budgetAllocationData().BudgetTransferAmount() != "" && self.budgetAllocationData().BudgetTransferAmount() != undefined) {

                                if (self.budgetAllocationData().BudgetTransferAmount() <= self.budgetAllocationData().BudgetAmount_Source()) {

                                    if (self.budgetAllocationData().BudgetTransferAmount() <= self.budgetAllocationData().BudgetBalance_Source()) {

                                        if (self.budgetAllocationData().BudgetTransferAmount() > 0) {
                                            var flag = false;
                                            var sum = parseFloat(self.budgetAllocationData().BudgetTransferAmount());
                                            if (self.WorkCodeGrid() != undefined && self.WorkCodeGrid() != null) {
                                                $.each(self.WorkCodeGrid(), function (index, item) {
                                                    if (item.WorkCodeIdSource() == self.budgetAllocationData().WorkCodeId_Source() && item.WorkCodeIdDestination() == self.budgetAllocationData().WorkCodeId_Destination()) {
                                                        Common.DisplayError("already added.");
                                                        return flag = true;
                                                    }

                                                    if (item.WorkCodeIdSource() == self.budgetAllocationData().WorkCodeId_Source()) {
                                                        sum += parseFloat(item.TransferAmount());
                                                    }
                                                });

                                                if (sum > self.budgetAllocationData().BudgetAmount_Source()) {
                                                    flag = true;
                                                    return Common.DisplayError("budget for this work code already allocated to another work code.");;
                                                }
                                            }

                                            if (!flag) {


                                                self.WorkCodeGrid.push(new WorkCodeTransferVM()
                                                    .WorkCodeIdSource(self.budgetAllocationData().WorkCodeId_Source())
                                                    .WorkCodeBudgetSource(self.budgetAllocationData().BudgetAmount_Source())
                                                    .WorkCodeBudgetBalanceSource(self.budgetAllocationData().BudgetBalance_Source())
                                                    .WorkCodeIdDestination(self.budgetAllocationData().WorkCodeId_Destination())
                                                    .WorkCodeBudgetDestination(self.budgetAllocationData().BudgetAmount_Destination())
                                                    .WorkCodeBudgetBalanceDestination(self.budgetAllocationData().BudgetBalance_Destination())
                                                    .TransferAmount(self.budgetAllocationData().BudgetTransferAmount())
                                                    .WorkCodeSourceName(self.budgetAllocationData().WorkCodeSourceName())
                                                    .WorkCodeDestinationName(self.budgetAllocationData().WorkCodeDestinationName())
                                                    .FYYearId(parseInt(financialYearId))
                                                    .TransferNarration(self.budgetAllocationData().TransferNarration()));

                                                self.budgetAllocationData().WorkCodeId_Source('')
                                                    .BudgetAmount_Source('')
                                                    .BudgetBalance_Source('')
                                                    .WorkCodeId_Destination('')
                                                    .BudgetAmount_Destination('')
                                                    .BudgetBalance_Destination('')
                                                    .BudgetTransferAmount('')
                                                    .TransferNarration('');


                                            }
                                        } else
                                            Common.DisplayError("budget transfer amount cannot be zero.");

                                    } else
                                        Common.DisplayError("budget transfer amount cannot be greater than the balance.");
                                } else
                                    Common.DisplayError("budget transfer amount cannot be greater than the allocated budget.");

                            } else
                                Common.DisplayError("enter budget transfer amount.");

                        } else
                            Common.DisplayError("source and destination should be different.");

                    } else
                        Common.DisplayError("select work code destination.");

                } else
                    Common.DisplayError("select work code source.");

            } else {
                $("#BudgetTrasfer").validationEngine({});
            }
        }
        else
            Common.DisplayError("select account head.");
    }

    self.removeWorkCode = function (data) {
        self.WorkCodeGrid.remove(function (item) { return (item.WorkCodeIdSource() == data.WorkCodeIdSource() && item.WorkCodeIdDestination() == data.WorkCodeIdDestination()); });
    }

    self.TransferBudget = function () {
        if (self.WorkCodeGrid() != undefined && self.WorkCodeGrid() != null && self.WorkCodeGrid().length > 0) {
            dataToPost = ko.toJSON(self.WorkCodeGrid());
            Common.Ajax('POST', '/Budget/SaveTransferBudgetDetails', dataToPost, 'application/json; charset=utf-8', successBudgetSaveHandler);
            function successBudgetSaveHandler(response) {
                if (response.Status == '5') {
                    Common.DisplaySuccess("budget transferred successfully.");
                    setTimeout(null, 1000);
                    window.location.href = "/Budget/BudgetTransfer";
                } else {
                    Common.DisplayError(response.Message);
                }
            }
        } else {
            Common.DisplayError("no data to transfer.");
        }
    }
}