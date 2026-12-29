var AccountDataPrototype = function () {
    var self = this;
    self.CategoryTypeId = ko.observable();
    self.AccountHead = ko.observable();
    self.AccountHeadId = ko.observable();
    self.PrimaryAccount = ko.observable();
    self.PrimaryAccountId = ko.observable();
    self.IntermediateAccount = ko.observable();
    self.IntermediateAccountId = ko.observable();
    self.DivisionalAccount = ko.observable();
    self.DivisionalAccountId = ko.observable();
    self.OpeningBalance = ko.observable();
    self.Description = ko.observable();
}

var chartOfAccounts = function () {
    var self = this;
    self.AccountCategoryDropDown = ko.observableArray([]);
    self.AccountHeadCombo = ko.observableArray([]);
    self.PrimaryAccountCombo = ko.observableArray([]);
    self.IntermediateAccountCombo = ko.observableArray([]);
    self.DivisionalAccountCombo = ko.observableArray([]);

    self.ChartOfAccountData = ko.observableArray([]);

    self.AccountChartData = ko.observable(new AccountDataPrototype());

    //Common.Ajax('GET', '/ChartOfAccount/GetChartOfAccountData', {}, 'json', AccountChartGetSuccessHandler);
    //function AccountChartGetSuccessHandler(response) {
    //    ko.mapping.fromJS(response, {}, self.ChartOfAccountData);
    //}

    //Account Catgory Drop Down
    Common.Ajax('GET', '/ChartOfAccount/GetAccountCategoryDropDown', {}, 'json', AccountCategoryVMSuccessHandler);
    function AccountCategoryVMSuccessHandler(response) {
        ko.mapping.fromJS(response, {}, self.AccountCategoryDropDown);
        self.AccountHeadCombo.removeAll();
        self.PrimaryAccountCombo.removeAll();
        self.IntermediateAccountCombo.removeAll();
        self.DivisionalAccountCombo.removeAll();
    }

    //Account Head Drop Down
    self.AccountChartData().CategoryTypeId.subscribe(function (newValue) {
        if (isNaN(newValue) == false && newValue != "") {
            Common.Ajax('GET', '/ChartOfAccount/GetHeadDropDown', { CategoryId: newValue }, 'json', AccountChartSuccessHandler);
            function AccountChartSuccessHandler(response) {
                self.AccountChartData().AccountHead('');
                self.AccountChartData().PrimaryAccount('');
                self.AccountChartData().IntermediateAccount('');
                self.AccountChartData().DivisionalAccount('');
                self.AccountHeadCombo.removeAll();
                self.PrimaryAccountCombo.removeAll();
                self.IntermediateAccountCombo.removeAll();
                self.DivisionalAccountCombo.removeAll();
                ko.mapping.fromJS(response, {}, self.AccountHeadCombo);
            }
        }
        else {
            self.AccountChartData().AccountHead('');
            self.AccountChartData().PrimaryAccount('');
            self.AccountChartData().IntermediateAccount('');
            self.AccountChartData().DivisionalAccount('');
            self.AccountHeadCombo.removeAll();
            self.PrimaryAccountCombo.removeAll();
            self.IntermediateAccountCombo.removeAll();
            self.DivisionalAccountCombo.removeAll();
        }
    });

    //Primary Account Drop Down
    self.AccountChartData().AccountHead.subscribe(function (newValue) {
        if (isNaN(newValue) == false && newValue != "") {
            Common.Ajax('GET', '/ChartOfAccount/GetPrimaryDropDown', { PrimaryId: newValue }, 'json', AccountChartSuccessHandler);
            function AccountChartSuccessHandler(response) {
                self.AccountChartData().PrimaryAccount('');
                self.AccountChartData().IntermediateAccount('');
                self.AccountChartData().DivisionalAccount('');
                self.PrimaryAccountCombo.removeAll();
                self.IntermediateAccountCombo.removeAll();
                self.DivisionalAccountCombo.removeAll();
                ko.mapping.fromJS(response, {}, self.PrimaryAccountCombo);
            }
        }
        else {
            self.AccountChartData().PrimaryAccount('');
            self.AccountChartData().IntermediateAccount('');
            self.AccountChartData().DivisionalAccount('');
            self.PrimaryAccountCombo.removeAll();
            self.IntermediateAccountCombo.removeAll();
            self.DivisionalAccountCombo.removeAll();
        }
    });

    //Intermediate Account Drop Down
    self.AccountChartData().PrimaryAccount.subscribe(function (newValue) {
        if (isNaN(newValue) == false && newValue != "") {
            Common.Ajax('GET', '/ChartOfAccount/GetIntermediateDropDown', { IntermediateId: newValue }, 'json', AccountChartSuccessHandler);
            function AccountChartSuccessHandler(response) {
                self.AccountChartData().IntermediateAccount('');
                self.AccountChartData().DivisionalAccount('');
                self.IntermediateAccountCombo.removeAll();
                self.DivisionalAccountCombo.removeAll();
                ko.mapping.fromJS(response, {}, self.IntermediateAccountCombo);
            }
        }
        else {
            self.AccountChartData().IntermediateAccount('');
            self.AccountChartData().DivisionalAccount('');
            self.IntermediateAccountCombo.removeAll();
            self.DivisionalAccountCombo.removeAll();
        }
    });

    //Divisional Account Drop Down
    self.AccountChartData().IntermediateAccount.subscribe(function (newValue) {
        if (isNaN(newValue) == false && newValue != "") {
            Common.Ajax('GET', '/ChartOfAccount/GetDivisionalDropDown', { DivisionId: newValue }, 'json', AccountChartSuccessHandler);
            function AccountChartSuccessHandler(response) {
                self.AccountChartData().DivisionalAccount('');
                self.DivisionalAccountCombo.removeAll();
                ko.mapping.fromJS(response, {}, self.DivisionalAccountCombo);
            }
        }
        else {
            self.AccountChartData().DivisionalAccount('');
            self.DivisionalAccountCombo.removeAll();
        }
    });

    self.CancelData = function () {
        window.location.href = "/";
    }

    //Save Chart of Account Data
    self.SaveData = function () {
        if ($("#AccountChart").validationEngine('validate', { validateNonVisibleFields: false })) {
            var url = '/ChartOfAccount/SaveChartOfAccountData';
            var dataToPost = ko.toJSON(self.AccountChartData());
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', successAccountSaveHandler);
        }
        else {
            $("#AccountChart").validationEngine({});
        }
    }

    function successAccountSaveHandler(response) {
        if (response.IsSuccess) {
            Common.DisplaySuccess('Data saved successfully.');
            $("#AccountCategory").data("kendoGrid").dataSource.read();
        }
        else
            Common.DisplayError('Duplicate Data cannot be saved.');
    }
}
