var BudgetAccountDataPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.ActionAccountId = ko.observable();
    self.AccountTypeId = ko.observable();
    self.AccountTypeRefId = ko.observable();
    self.AccountHead = ko.observable();
    self.AccountHeadId = ko.observable();
    self.PrimaryAccount = ko.observable();
    self.PrimaryAccountId = ko.observable();
    self.IntermediateAccount = ko.observable();
    self.IntermediateAccountId = ko.observable();
    self.DivisionalAccount = ko.observable();
    self.DivisionalAccountId = ko.observable();
    self.SourceAccount = ko.observable();
    self.SourceAccountId = ko.observable();
    self.Description = ko.observable();
    self.LogicalDigit = ko.observable();
    self.ActionTypeId = ko.observable("1");
    self.ActionType = ko.observable("INSERT");
}

var BudgetAccountDetailVVM = function () {
    var self = this;
    self.AccountTypeDropDown = ko.observableArray([]);
    self.AccountHeadComboBox = ko.observableArray([]);
    self.PrimaryAccountComboBox = ko.observableArray([]);
    self.IntermediateAccountComboBox = ko.observableArray([]);
    self.DivisionalAccountComboBox = ko.observableArray([]);
    self.SourceAccountComboBox = ko.observableArray([]);

    self.ActionAccountDropDown = ko.observableArray([
        { Text: "Account Head", Id: 1 },
        { Text: "Primary Account", Id: 2 },
        { Text: "Intermediate Account", Id: 3 },
        { Text: "Divisional Account", Id: 4 },
        { Text: "Source Account", Id: 5 }
    ]);

    self.RadioButtonActionTypeList = ko.observableArray([
        { Text: "New Account", Id: 1 },
        { Text: "Update Account", Id: 2 }
    ]);

    self.BudgetAccountVM = ko.observable(new BudgetAccountDataPrototype());
    self.ActionTypeId = ko.observable("1");

    //Common.Ajax('GET', '/ChartOfAccount/GetChartOfAccountData', {}, 'json', AccountChartGetSuccessHandler);
    //function AccountChartGetSuccessHandler(response) {
    //    ko.mapping.fromJS(response, {}, self.ChartOfAccountData);
    //}

    self.InitializeBasicData = function () {
        self.BindAccountTypeDropDown();
    }

    //Account Catgory Drop Down
    self.BindAccountTypeDropDown = function () {
        Common.Ajax('GET', '/Budget/GetBudgetAccountTypeAsDataSource', {}, 'json', AccountCategoryVMSuccessHandler);
        function AccountCategoryVMSuccessHandler(response) {
            ko.mapping.fromJS(response.Data, {}, self.AccountTypeDropDown);
            self.AccountHeadComboBox.removeAll();
            self.PrimaryAccountComboBox.removeAll();
            self.IntermediateAccountComboBox.removeAll();
            self.DivisionalAccountComboBox.removeAll();
        }
    }

    self.RadioButtonActionTypeClickEvent = function (vm, evt) {
        //alert("click event");
        var action = vm.ActionTypeId() == "2" ? "UPDATE" : "INSERT";
        self.BudgetAccountVM().ActionTypeId(vm.ActionTypeId());
        self.BudgetAccountVM().ActionType(action);
        return true;
    }

    //Account Head Drop Down
    self.BudgetAccountVM().AccountTypeId.subscribe(function (newValue) {
        if (isNaN(newValue) == false && newValue != "") {
            self.BudgetAccountVM().AccountTypeRefId(newValue);
            Common.Ajax('GET', '/Budget/GetBudgetAccountHeadAsDataSource', { AccountTypeRefId: newValue }, 'json', AccountChartSuccessHandler);
            function AccountChartSuccessHandler(response) {
                self.BudgetAccountVM().AccountHeadId('');
                self.BudgetAccountVM().PrimaryAccountId('');
                self.BudgetAccountVM().IntermediateAccountId('');
                self.BudgetAccountVM().DivisionalAccountId('');
                self.BudgetAccountVM().SourceAccountId('');
                self.AccountHeadComboBox.removeAll();
                self.PrimaryAccountComboBox.removeAll();
                self.IntermediateAccountComboBox.removeAll();
                self.DivisionalAccountComboBox.removeAll();
                self.SourceAccountComboBox.removeAll();
                ko.mapping.fromJS(response.Data, {}, self.AccountHeadComboBox);
            }
        }
        else {
            self.BudgetAccountVM().AccountHeadId('');
            self.BudgetAccountVM().PrimaryAccountId('');
            self.BudgetAccountVM().IntermediateAccountId('');
            self.BudgetAccountVM().DivisionalAccountId('');
            self.BudgetAccountVM().SourceAccountId('');
            self.AccountHeadComboBox.removeAll();
            self.PrimaryAccountComboBox.removeAll();
            self.IntermediateAccountComboBox.removeAll();
            self.DivisionalAccountComboBox.removeAll();
            self.SourceAccountComboBox.removeAll();
        }
    });

    //Primary Account Drop Down
    self.BudgetAccountVM().AccountHeadId.subscribe(function (newValue) {
        if (isNaN(newValue) == false && newValue != "") {
            var acHead = self.AccountHeadComboBox().find(x => x.Id() == newValue);
            self.BudgetAccountVM().LogicalDigit(acHead.LogicalDigit());
            self.BudgetAccountVM().AccountHead(acHead.AccountHead());
            self.BudgetAccountVM().Description(acHead.AccountHead());
            var dataToPost = ko.toJSON(self.BudgetAccountVM());
            //Common.Ajax('GET', '/Budget/GetPrimaryBudgetAccountAsDataSource', dataToPost, 'json', AccountChartSuccessHandler);
            Common.Ajax('GET', '/Budget/GetPrimaryBudgetAccountAsDataSource', { AccountTypeRefId: self.BudgetAccountVM().AccountTypeRefId(), AccountHeadId: self.BudgetAccountVM().AccountHeadId() }, 'json', AccountChartSuccessHandler);
            function AccountChartSuccessHandler(response) {
                self.BudgetAccountVM().PrimaryAccountId('');
                self.BudgetAccountVM().IntermediateAccountId('');
                self.BudgetAccountVM().DivisionalAccountId('');
                self.BudgetAccountVM().SourceAccountId('');
                self.PrimaryAccountComboBox.removeAll();
                self.IntermediateAccountComboBox.removeAll();
                self.DivisionalAccountComboBox.removeAll();
                self.SourceAccountComboBox.removeAll();
                ko.mapping.fromJS(response.Data, {}, self.PrimaryAccountComboBox);
            }
        }
        else {
            self.BudgetAccountVM().PrimaryAccountId('');
            self.BudgetAccountVM().IntermediateAccountId('');
            self.BudgetAccountVM().DivisionalAccountId('');
            self.BudgetAccountVM().SourceAccountId('');
            self.PrimaryAccountComboBox.removeAll();
            self.IntermediateAccountComboBox.removeAll();
            self.DivisionalAccountComboBox.removeAll();
            self.SourceAccountComboBox.removeAll();
        }
    });

    //Intermediate Account Drop Down
    self.BudgetAccountVM().PrimaryAccountId.subscribe(function (newValue) {
        if (isNaN(newValue) == false && newValue != "") {
            var acHead = self.PrimaryAccountComboBox().find(x => x.Id() == newValue);
            self.BudgetAccountVM().LogicalDigit(acHead.LogicalDigit());
            self.BudgetAccountVM().AccountHead(acHead.AccountHead());
            self.BudgetAccountVM().Description(acHead.AccountHead());
            Common.Ajax('GET', '/Budget/GetIntermediateBudgetAccountAsDataSource', { AccountTypeRefId: self.BudgetAccountVM().AccountTypeRefId(), AccountHeadId: self.BudgetAccountVM().AccountHeadId(), PrimaryAccountId: newValue }, 'json', AccountChartSuccessHandler);
            function AccountChartSuccessHandler(response) {
                self.BudgetAccountVM().IntermediateAccountId('');
                self.BudgetAccountVM().DivisionalAccountId('');
                self.BudgetAccountVM().SourceAccountId('');
                self.IntermediateAccountComboBox.removeAll();
                self.DivisionalAccountComboBox.removeAll();
                self.SourceAccountComboBox.removeAll();
                ko.mapping.fromJS(response.Data, {}, self.IntermediateAccountComboBox);
            }
        }
        else {
            self.BudgetAccountVM().IntermediateAccountId('');
            self.BudgetAccountVM().DivisionalAccountId('');
            self.BudgetAccountVM().SourceAccountId('');
            self.IntermediateAccountComboBox.removeAll();
            self.DivisionalAccountComboBox.removeAll();
            self.SourceAccountComboBox.removeAll();
        }
    });

    //Divisional Account Drop Down
    self.BudgetAccountVM().IntermediateAccountId.subscribe(function (newValue) {
        if (isNaN(newValue) == false && newValue != "") {
            var acHead = self.IntermediateAccountComboBox().find(x => x.Id() == newValue);
            self.BudgetAccountVM().LogicalDigit(acHead.LogicalDigit());
            self.BudgetAccountVM().AccountHead(acHead.AccountHead());
            self.BudgetAccountVM().Description(acHead.AccountHead());
            var param = { AccountTypeRefId: self.BudgetAccountVM().AccountTypeRefId(), AccountHeadId: self.BudgetAccountVM().AccountHeadId(), PrimaryAccountId: self.BudgetAccountVM().PrimaryAccountId(), IntermediateAccountId: newValue };
            Common.Ajax('GET', '/Budget/GetDivisionalBudgetAccountAsDataSource', param, 'json', AccountChartSuccessHandler);
            function AccountChartSuccessHandler(response) {
                self.BudgetAccountVM().DivisionalAccountId('');
                self.BudgetAccountVM().SourceAccountId('');
                self.DivisionalAccountComboBox.removeAll();
                self.SourceAccountComboBox.removeAll();
                ko.mapping.fromJS(response.Data, {}, self.DivisionalAccountComboBox);
            }
        }
        else {
            self.BudgetAccountVM().DivisionalAccountId('');
            self.BudgetAccountVM().SourceAccountId('');
            self.DivisionalAccountComboBox.removeAll();
            self.SourceAccountComboBox.removeAll();
        }
    });

    //fill Source Account Drop Down
    self.BudgetAccountVM().DivisionalAccountId.subscribe(function (newValue) {
        if (isNaN(newValue) == false && newValue != "") {
            var acHead = self.DivisionalAccountComboBox().find(x => x.Id() == newValue);
            self.BudgetAccountVM().LogicalDigit(acHead.LogicalDigit());
            self.BudgetAccountVM().AccountHead(acHead.AccountHead());
            self.BudgetAccountVM().Description(acHead.AccountHead());
            var param = { AccountTypeRefId: self.BudgetAccountVM().AccountTypeRefId(), AccountHeadId: self.BudgetAccountVM().AccountHeadId(), PrimaryAccountId: self.BudgetAccountVM().PrimaryAccountId(), IntermediateAccountId: self.BudgetAccountVM().IntermediateAccountId(), DivisionalAccountId: newValue };
            Common.Ajax('GET', '/Budget/GetSourceBudgetAccountAsDataSource', param, 'json', AccountChartSuccessHandler);
            function AccountChartSuccessHandler(response) {
                self.BudgetAccountVM().SourceAccountId('');
                self.SourceAccountComboBox.removeAll();
                ko.mapping.fromJS(response.Data, {}, self.SourceAccountComboBox);
            }
        }
        else {
            self.BudgetAccountVM().SourceAccountId('');
            self.SourceAccountComboBox.removeAll();
        }
    });

    //Source Account Drop Down
    self.BudgetAccountVM().SourceAccountId.subscribe(function (newValue) {
        if (isNaN(newValue) == false && newValue != "") {
            var acHead = self.SourceAccountComboBox().find(x => x.Id() == newValue);
            self.BudgetAccountVM().LogicalDigit(acHead.LogicalDigit());
            self.BudgetAccountVM().AccountHead(acHead.AccountHead());
            self.BudgetAccountVM().Description(acHead.AccountHead());
            //var param = { AccountTypeRefId: self.BudgetAccountVM().AccountTypeRefId(), AccountHeadId: self.BudgetAccountVM().AccountHeadId(), PrimaryAccountId: self.BudgetAccountVM().PrimaryAccountId(), IntermediateAccountId: self.BudgetAccountVM().IntermediateAccountId(), DivisionalAccountId: newValue };
            //Common.Ajax('GET', '/Budget/GetSourceBudgetAccountAsDataSource', param, 'json', AccountChartSuccessHandler);
            //function AccountChartSuccessHandler(response) {
            //    self.BudgetAccountVM().SourceAccountId('');
            //    self.SourceAccountComboBox.removeAll();
            //    ko.mapping.fromJS(response.Data, {}, self.SourceAccountComboBox);
            //}
        }
        else {
            alert(self.BudgetAccountVM().DivisionalAccountId());
            var divisionid = self.BudgetAccountVM().DivisionalAccountId();
            if (divisionid != undefined && divisionid != "") {
                var acHead = self.DivisionalAccountComboBox().find(x => x.Id() == self.BudgetAccountVM().DivisionalAccountId());
                self.BudgetAccountVM().LogicalDigit(acHead.LogicalDigit());
                self.BudgetAccountVM().AccountHead(acHead.AccountHead());
                self.BudgetAccountVM().Description(acHead.AccountHead());
            }
            
            //self.BudgetAccountVM().SourceAccountId('');
            //self.SourceAccountComboBox.removeAll();
        }
    });

    self.ClearInputFields = function () {
        self.BudgetAccountVM().AccountHeadId('');
        self.BudgetAccountVM().PrimaryAccountId('');
        self.BudgetAccountVM().IntermediateAccountId('');
        self.BudgetAccountVM().DivisionalAccountId('');
        self.BudgetAccountVM().SourceAccountId('');
        self.BudgetAccountVM().LogicalDigit('');
        self.BudgetAccountVM().AccountHead('');
        self.BudgetAccountVM().Description('');

        self.PrimaryAccountComboBox.removeAll();
        self.IntermediateAccountComboBox.removeAll();
        self.DivisionalAccountComboBox.removeAll();
        self.SourceAccountComboBox.removeAll();
    }

    //Save Chart of Account Data
    self.SaveAccountDetail = function () {
        if ($("#AccountChart").validationEngine('validate', { validateNonVisibleFields: false })) {
            var flag = true;
            if (self.BudgetAccountVM().ActionAccountId() == undefined || self.BudgetAccountVM().ActionAccountId() == "" || self.BudgetAccountVM().ActionAccountId() == null) {
                flag = false;
                alertify.alert("Budget Account", "Please select Action Account Type");
                return false;
            }
            else if (self.BudgetAccountVM().AccountHead() == undefined || self.BudgetAccountVM().AccountHead() == "" || self.BudgetAccountVM().AccountHead() == null) {
                flag = false;
                alertify.alert("Budget Account", "Account Name can't be blank.");
                return false;
            }

            if (flag) {
                //var ah = self.BudgetAccountVM().ActionAccountId() == 1 ? self.BudgetAccountVM().AccountHeadId() : (self.BudgetAccountVM().ActionAccountId() == 2 ? self.BudgetAccountVM().PrimaryAccountId() : (self.BudgetAccountVM().ActionAccountId() == 3 ? self.BudgetAccountVM().IntermediateAccountId() : (self.BudgetAccountVM().ActionAccountId() == 4 ? self.BudgetAccountVM().DivisionalAccountId() : self.BudgetAccountVM().SourceAccountId())));
                //self.BudgetAccountVM().AccountHead(ah);

                var url = '/Budget/SaveBudgetAccountDetails';
                var dataToPost = ko.toJSON(self.BudgetAccountVM());
                Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', successAccountSaveHandler);
                function successAccountSaveHandler(response) {
                    if (response.ReturnType == 'SUCCESS') {
                        Common.DisplaySuccess('Data saved successfully.');
                        self.ClearInputFields();
                        $("#AccountCategory").data("kendoGrid").dataSource.read();
                    }
                    else
                        Common.DisplayError('Duplicate Data cannot be saved.');
                }
            }
        }
        else {
            $("#AccountChart").validationEngine({});
        }
    }

}
