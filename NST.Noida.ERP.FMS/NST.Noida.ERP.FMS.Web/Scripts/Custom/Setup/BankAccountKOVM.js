var AccountPrototype = function () {
    var self = this;
    self.BankId = ko.observable();
    self.BranchId = ko.observable();
    self.BankName = ko.observable();
    self.BranchAddress = ko.observable();
    self.AccountNo = ko.observable();
    self.IFSC = ko.observable();
    self.IsBankActive = ko.observable('TRUE');
    self.IsBranchActive = ko.observable('TRUE');
    self.BankAccountCode = ko.observable();
    self.BranchLedgerId = ko.observable();
    self.BankType = ko.observable();
    self.BranchType = ko.observable();
    self.Prefix = ko.observable();
    self.FixedAccountNo = ko.observable();
    self.ActiveInactiveStatus = ko.observable();
    self.OnlineChallanText = ko.observable();
    self.OfflineChallanText = ko.observable();
    self.IsNGTAccount = ko.observable();
    self.IsChallanAccount = ko.observable();
    self.IsDebitAccount = ko.observable();
    self.IsCreditAccount = ko.observable();
    self.IsAccountOffline = ko.observable();
    self.IsAccountOnline = ko.observable();

    self.StatusId = ko.observable();
    self.Status = ko.observable();
    self.Message = ko.observable();
    self.ActionType = ko.observable();
    self.UserRefId = ko.observable();
};

var BankAccountVVM = function () {
    var self = this;
    self.AccountVM = ko.observable(new AccountPrototype());

    self.ActivePage = ko.observable();

    self.InitializeManageBankAccountPage = function () {
        self.ActivePage("ManageBankAccount");
        //self.BindBankNameComboBoxList();
        //self.BindBranchAddressComboBoxList();
    };

    self.InitializeBankAccountPage = function (id) {
        self.ActivePage("BankAccount");
        self.BindBankNameComboBoxList();
        //self.BindBranchAddressComboBoxList();
    };

    self.BindBankNameComboBoxList = function () {
        jQuery("#BankNameComboBoxList").kendoComboBox({
            "change": self.BankAccountChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Setup/GetBankListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "BankName",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "BankId",
            "placeholder": "--select bank--"
        });
    };

    self.BindBranchAddressComboBoxList = function () {
        jQuery("#BranchAddressComboBoxList").kendoComboBox({
            //"change": self.BankAccountChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Setup/GetBankAccountListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "BranchAddress",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "BranchId",
            "placeholder": "--select branch--",
            "cascadeFrom": "BankNameComboBoxList",
            "cascadeFromField": "BankId"
        });
    };

    self.BankAccountChangeEvent = function (e) {
        //alert(e.sender._cascadedValue);
        $("#BankAccountKendoGrid").data("kendoGrid").dataSource.read();
    };

    self.EditBankInfo = function (id) {
        var _bk = $("#Bank-k-Grid").data("kendoGrid").dataSource.data().find(x => x.BankId == id);
        self.AccountVM().BankId(id);
        self.AccountVM().BankName(_bk.BankName);
        if (_bk.IsBankActive == true) {
            self.AccountVM().IsBankActive('TRUE');
        }
        else {
            self.AccountVM().IsBankActive('FALSE');
        }
    };
    
                                                 
    self.BindBankAccountDetail = function (id) {
        var _Account = new AccountPrototype();
        _Account.BranchId(id);
        var url = '/Setup/GetBankAccountListAsDataSource';
        var dataToPost = ko.toJSON(_Account); 
        Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.BankAccountInfoSuccessResponse);
    };

    self.BankAccountInfoSuccessResponse = function (response) {
        var _Branch = response.Data[0];
        ko.mapping.fromJS(response.Data[0], {}, self.AccountVM);
        $('#BankNameComboBoxList').data("kendoComboBox").text(_Branch.BankName);
        if (_Branch.IsBranchActive == true) {
            self.AccountVM().IsBranchActive('TRUE');
        }
        else {
            self.AccountVM().IsBranchActive('FALSE');
        }
    };

    self.SaveBankAccount = function () {
        var _Action = self.ActivePage() == "BankAccount" ? "ACCOUNT" : "BANK";
        self.AccountVM().ActionType(_Action);
        var url = '/Setup/SaveBankAccountInformation';
        var dataToPost = ko.toJSON(self.AccountVM);
        Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveBankAccountSuccessResponse);
    };

    self.SaveBankAccountSuccessResponse = function (response) {
        if (response.Status == "SUCCESS") {
            alertify.success("Bank Info saved successfully.");
            window.location.reload(true);
        }
        else {
            alertify.error(response.Message);
        }
    };

    self.ClearAccountInfo = function () {
        //self.AccountVM(new AccountPrototype);
        window.location.reload(true);
    };
};