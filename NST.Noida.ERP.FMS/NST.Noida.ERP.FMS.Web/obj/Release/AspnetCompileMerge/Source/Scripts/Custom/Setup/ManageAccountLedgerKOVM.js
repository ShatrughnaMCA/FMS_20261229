var AccountLedgerPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.LedgerId = ko.observable();
    self.LedgerName = ko.observable();
    self.LedgerCode = ko.observable();
    self.AccountId = ko.observable();
    self.AccountName = ko.observable();
    self.AccountCode = ko.observable();
    self.AccountTypeId = ko.observable();
    self.AccountType = ko.observable();
    self.AccountLedgerCode = ko.observable();
    self.AccountCategoryId = ko.observable();
    self.AccountCategory = ko.observable();
    self.CategoryCode = ko.observable();
    self.AccountHeadId = ko.observable();
    self.AccountHead = ko.observable();
    self.PrimaryAccountId = ko.observable();
    self.PrimaryAccount = ko.observable();
    self.IntermediateAccountId = ko.observable();
    self.IntermediateAccount = ko.observable();
    self.DivisionalAccountId = ko.observable();
    self.DivisionalAccount = ko.observable();
    self.LogicalDigit = ko.observable();
    self.OpeningBalance = ko.observable();
    self.Description = ko.observable();
    self.ReferenceType = ko.observable();
    self.WorkCodeId = ko.observable();
    self.WorkCode = ko.observable();
    self.WorkCodeDescription = ko.observable();
    self.FilterTypeId = ko.observable();
    self.FilterType = ko.observable();

    self.AccountTypeCode = ko.observable();
    self.LedgerCode = ko.observable();
    self.LedgerAccountNo = ko.observable();
    self.ActionTypeId = ko.observable();
    self.ActionType = ko.observable();
    self.Status = ko.observable();
    self.Message = ko.observable();
    self.UserRefId = ko.observable();
};

var AccountLedgerKOVM = function () {
    var self = this;
    self.LedgerVM = ko.observable(new AccountLedgerPrototype());
      
    self.AccountLedgerDescending = ko.observable();
    self.ActivePage = ko.observable();

    self.InitializeBasicData = function () {
        self.ActivePage("ManageAccountLedger");
        self.BindAAccountCategoryComboBox();
        self.BindAccountTypeComboBox();
        self.BindAccountHeadComboBox();
        self.BindPrimaryAccountComboBox();
        self.BindIntermediateAccountComboBox();
        self.BindDivisionalAccountComboBox();
    };

    self.BindAAccountCategoryComboBox = function () {
        jQuery("#AccountCategoryComboBox").kendoComboBox({
            "change": self.ReadAccountLedgerDataSourceKendoGrid,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Setup/GetAccountCategoryAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "AccountCategory",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "AccountCategoryId",
            "placeholder": "--select category--"
        });
    };

    self.BindAccountTypeComboBox = function () {
        jQuery("#AccountTypeComboBox").kendoComboBox({
            "change": self.ReadAccountLedgerDataSourceKendoGrid,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Setup/GetLedgerAccountTypeAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "AccountType",
            "dataValueField": "AccountTypeId",
            "placeholder": "--select type--",
            "filter": "contains",
            "height": 250,
            "minLength": 3
        });
    };

    self.BindAccountHeadComboBox = function () {
        jQuery("#AccountHeadComboBox").kendoComboBox({
            "change": self.ReadAccountLedgerDataSourceKendoGrid,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Setup/GetAccountLedgerByTypeAsDataSource", "data": self.FilterAccountHead } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "LedgerName",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "LedgerId",
            "placeholder": "--select head--"
        });
    };

    self.FilterAccountHead = function () {
        return {
            AccountType: "AccountHead",
            AccountCategoryId: self.LedgerVM().AccountCategoryId()
        };
    };

    self.BindPrimaryAccountComboBox = function () {
        jQuery("#PrimaryAccountComboBox").kendoComboBox({
            "change": self.ReadAccountLedgerDataSourceKendoGrid,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Setup/GetAccountLedgerByTypeAsDataSource", "data": self.FilterPrimaryAccount } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "LedgerName",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "LedgerId",
            "placeholder": "--select primary--"
        });
    };

    self.FilterPrimaryAccount = function () {
        self.LedgerVM().AccountType("PrimaryAccount");
        return ko.toJS(self.LedgerVM());
    };

    self.BindIntermediateAccountComboBox = function () {
        jQuery("#IntermediateAccountComboBox").kendoComboBox({
            "change": self.ReadAccountLedgerDataSourceKendoGrid,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Setup/GetAccountLedgerByTypeAsDataSource", "data": self.FilterIntermediateAccount } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "LedgerName",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "LedgerId",
            "placeholder": "--select intermediate--"
        });
    };

    self.FilterIntermediateAccount = function () {
        self.LedgerVM().AccountType("IntermediateAccount");
        return ko.toJS(self.LedgerVM());
    };

    self.BindDivisionalAccountComboBox = function () {
        jQuery("#DivisionalAccountComboBox").kendoComboBox({
            "change": self.ReadAccountLedgerDataSourceKendoGrid,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Setup/GetAccountLedgerByTypeAsDataSource", "data": { AccountType: "DivisionalAccount" } } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "LedgerName",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "LedgerId",
            "placeholder": "--select divisional--"
        });
    };

    self.BindDropDownAccountLedger = function () {
        jQuery("#LedgerDropDown").kendoComboBox({
            "change": self.AccountLedgerChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Setup/GetAccountLedgerListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "LedgerName",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "LedgerId",
            "placeholder": "--select work code--"
        });
    };

    self.AccountLedgerChangeEvent = function (e, vm) {
        if (e != "" && e != undefined) {
            if (e.sender._cascadedValue != "" && e.sender._cascadedValue != undefined) {
                var wc = e.sender.dataSource._data.find(d => d.LedgerId == e.sender._cascadedValue);
                if (wc != undefined && wc != null) {
                    self.AccountLedgerDescending($.trim(wc.AccountCategory) + "/" + $.trim(wc.AccountHead) + "/" + $.trim(wc.PrimaryAccount) + (wc.IntermediateAccount == null ? '' : "/" + $.trim(wc.IntermediateAccount)));
                }
                else {
                    self.AccountLedgerDescending('');
                }
            }
            else {
                self.AccountLedgerDescending('');
            }
        }
        else {
            self.AccountLedgerDescending('');
        }

        //self.SearchWorkCodeGrid();
    };


    self.ReadAccountLedgerDataSourceKendoGrid = function (e) {
        $("#AccountGrid").data("kendoGrid").dataSource.read();
    };

    self.CancelData = function () {
        window.location.href = "/Setup/Index";
    };

};