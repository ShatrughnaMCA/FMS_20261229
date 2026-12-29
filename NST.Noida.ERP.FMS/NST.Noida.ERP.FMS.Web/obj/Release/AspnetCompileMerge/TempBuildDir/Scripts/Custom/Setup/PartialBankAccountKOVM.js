var BankPrototype = function () {
    var self = this;
    self.Bank_NameId = ko.observable();
    self.BankName = ko.observable('');
    self.BranchName = ko.observable('');
    self.Branch_NameId = ko.observable();
    self.AccountNum = ko.observable();
    self.IFSCCode = ko.observable();
    self.Bank_BranchCode = ko.observable();
    self.IsActive = ko.observable();
}

var PartialBankAccountVM = function () {
    var self = this;

    self.BankNameCombo = ko.observableArray([]);
    self.BranchNameCombo = ko.observableArray([]);
    self.BankData = ko.observable(new BankPrototype());

    self.GetBankNameData = function () {
        //Bank Name Drop Down
        Common.Ajax('GET', '/Setup/GetBankNameData', {}, 'json', BankNameGetSuccessHandler);
        function BankNameGetSuccessHandler(response) {
            ko.mapping.fromJS(response, {}, self.BankNameCombo);
        }
    }

    self.BankData().Bank_NameId.subscribe(function (item) {
        if (item != "" && item != null && item != undefined && !isNaN(item)) {
            $.each(self.BankNameCombo(), function (index, val) {
                if (val.bankId() == parseInt(item)) {
                    self.BankData().BankName(val.bankName());
                    return false;
                }
            });
            //Branch Name Drop Down
            Common.Ajax('GET', '/Setup/GetBranchNameData', { BankId: item }, 'json', BranchNameGetSuccessHandler);
            function BranchNameGetSuccessHandler(response) {
                ko.mapping.fromJS(response, {}, self.BranchNameCombo);
            }
        }
        else {
            self.BranchNameCombo.removeAll();
            self.BankData().AccountNum('');
            self.BankData().IFSCCode('');
            self.BankData().Branch_NameId('');
            self.BankData().Bank_BranchCode('');
            self.BankData().IsActive();
        }
    });

    self.SetBranchData = function (obj, event) {
        obj.BankData().Branch_NameId.subscribe(function (item) {
            if (item != "" && item != null && item != undefined && !isNaN(item)) {
                var valueExist = false;
                $.each(self.BranchNameCombo(), function (index, val) {
                    if (val.branchId() == parseInt(item)) {
                        self.BankData().AccountNum(val.accountNumber());
                        self.BankData().IFSCCode(val.IFSCcode());
                        self.BankData().BranchName(val.branchName());
                        self.BankData().Bank_BranchCode(val.Bank_BranchCode());
                        self.BankData().IsActive(val.IsActive().toString());
                        valueExist = true;
                    }
                });
                if (!valueExist) {
                    self.BankData().AccountNum('');
                    self.BankData().IFSCCode('');
                    self.BankData().Bank_BranchCode('');
                    self.BankData().IsActive('');
                }
            }
            else {
                self.BankData().AccountNum('');
                self.BankData().IFSCCode('');
                self.BankData().Bank_BranchCode('');
                self.BankData().IsActive('');
            }
        })
    }

    self.ClearData = function () {
        self.BranchNameCombo.removeAll();
        self.BankData().Bank_NameId('');
        self.BankData().Branch_NameId('');
        self.BankData().AccountNum('');
        self.BankData().IFSCCode('');
        self.BankData().Bank_BranchCode('');
        self.BankData().IsActive('');
    }

    self.SaveData = function () {
        if ($("#BankAccountPartial").validationEngine('validate', { validateNonVisibleFields: false })) {
            var url = '/Setup/SaveBankAccountData';
            if (self.BankData().BankName() == null)
                self.BankData().BankName("");
            if (self.BankData().BranchName() == null)
                self.BankData().BranchName("");
            var dataToPost = ko.toJSON(self.BankData());
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', successBankSaveHandler);
        }
        else {
            $("#BankAccountPartial").validationEngine({});
        }
    }

    function successBankSaveHandler(response) {
        if (response) {
            if (response.Status == "5") {
                Common.DisplaySuccess(response.Message);
            } else { Common.DisplayError(response.Message); }
            self.ClearData();
            $('.kendo-popup-window').data("kendoWindow").close();
            $("#gridBank").data("kendoGrid").dataSource.read();
        }
        else
            Common.DisplayError('Something went wrong, please contact admin.');

    }
}