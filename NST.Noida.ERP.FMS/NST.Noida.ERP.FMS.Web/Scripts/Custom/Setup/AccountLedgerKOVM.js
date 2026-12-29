var AccountLedgerPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.LedgerId = ko.observable();
    self.LedgerName = ko.observable();
    //self.LedgerCode = ko.observable();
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
    self.AccountHeadCode = ko.observable();
    self.PrimaryAccountId = ko.observable();
    self.PrimaryAccount = ko.observable();
    self.PrimaryCode = ko.observable();
    self.IntermediateAccountId = ko.observable();
    self.IntermediateAccount = ko.observable();
    self.IntermediateCode = ko.observable();
    self.DivisionalAccountId = ko.observable();
    self.DivisionalAccount = ko.observable();
    self.DivisionalCode = ko.observable();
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
    self.LedgerAccountType = ko.observable();
    self.LedgerAccountCode = ko.observable();
    self.ActivePage = ko.observable();

    self.InitializeBasicData = function () {
        self.ActivePage("ManageAccountLedger");
        self.BindAAccountCategoryComboBox();
        self.BindAccountHeadComboBox();
        self.BindPrimaryAccountComboBox();
        self.BindIntermediateAccountComboBox();
        self.BindDivisionalAccountComboBox();

    };

    self.InitializeAccountLedgerPage = function () {
        self.ActivePage("AccountLedger");
        self.BindAAccountCategoryComboBox();
        self.BindAccountTypeComboBox();
        self.BindAccountHeadComboBox();
        self.BindPrimaryAccountComboBox();
        self.BindIntermediateAccountComboBox();
        //self.BindDivisionalAccountComboBox();

    };

    self.InitializeLedgerPage = function (id) {
        self.ActivePage("Ledger");
        //self.BindDropDownAccountLedger();

        self.BindAAccountCategoryComboBox();
        self.BindAccountTypeComboBox();
        self.BindAccountHeadComboBox();
        self.BindPrimaryAccountComboBox();
        self.BindIntermediateAccountComboBox();
        self.BindDivisionalAccountComboBox();
    };

    self.BindAAccountCategoryComboBox = function () {
        jQuery("#AccountCategoryComboBox").kendoComboBox({
            "change": self.AccountCategoryChangeEvent,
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

    self.AccountCategoryChangeEvent = function () {
        $('#AccountHeadComboBox').data("kendoComboBox").dataSource.read();
        if (self.ActivePage() == "AccountLedger") {
            $("#AccountGrid").data("kendoGrid").dataSource.read();
        }
        else {
            //self.SearchWorkCodeGrid();
        }
        
    };

    self.BindAccountTypeComboBox = function () {
        jQuery("#AccountTypeComboBox").kendoComboBox({
            "change": self.AccountTypeChangeEvent,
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

    self.AccountTypeChangeEvent = function () {
        $('#AccountHeadComboBox').data("kendoComboBox").dataSource.read();
        if (self.ActivePage() == "AccountLedger") {
            $("#AccountGrid").data("kendoGrid").dataSource.read();
        }
        else {
            //self.SearchWorkCodeGrid();
        } 
    };

    self.BindAccountHeadComboBox = function () {
        jQuery("#AccountHeadComboBox").kendoComboBox({
            "change": self.AccountHeadChangeEvent,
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

    self.AccountHeadChangeEvent = function () {
        jQuery("#PrimaryAccountComboBox").data("kendoComboBox").dataSource.read();
        if (self.ActivePage() == "AccountLedger") {
            $("#AccountGrid").data("kendoGrid").dataSource.read();
        }
        else {
            //self.SearchWorkCodeGrid();
        }
    };

    self.BindPrimaryAccountComboBox = function () {
        jQuery("#PrimaryAccountComboBox").kendoComboBox({
            "change": self.PrimaryAccountChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                //"transport": { "read": { "url": "/Setup/GetAccountLedgerByTypeAsDataSource", "data": self.FilterPrimaryAccount } },
                "transport": { "read": { "url": "/Setup/GetPrimaryAccountAsDataSource", "data": self.FilterPrimaryAccount } },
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

    self.PrimaryAccountChangeEvent = function () {
        jQuery("#IntermediateAccountComboBox").data("kendoComboBox").dataSource.read();
        if (self.ActivePage() == "AccountLedger") {
            $("#AccountGrid").data("kendoGrid").dataSource.read();
        }
        else {
            //self.SearchWorkCodeGrid();
        }
    };

    self.BindIntermediateAccountComboBox = function () {
        jQuery("#IntermediateAccountComboBox").kendoComboBox({
            "change": self.IntermediateAccountChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                //"transport": { "read": { "url": "/Setup/GetAccountLedgerByTypeAsDataSource", "data": self.FilterIntermediateAccount } },
                "transport": { "read": { "url": "/Setup/GetIntermediateAccountAsDataSource", "data": self.FilterIntermediateAccount } },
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

    self.IntermediateAccountChangeEvent = function () {
        if (self.ActivePage() == "AccountLedger") {
            $("#AccountGrid").data("kendoGrid").dataSource.read();
        }
        else {
            //self.SearchWorkCodeGrid();
        }
    };

    self.BindDivisionalAccountComboBox = function () {
        jQuery("#DivisionalAccountComboBox").kendoComboBox({
            "change": self.DivisionalAccountChangeEvent,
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

    self.DivisionalAccountChangeEvent = function () {
        if (self.ActivePage() == "AccountLedger") {
            $("#AccountGrid").data("kendoGrid").dataSource.read();
        }
        else {
            //self.SearchWorkCodeGrid();
        }
    };

    self.BindDropDownAccountLedger = function () {
        jQuery("#LedgerComboBoxList").kendoComboBox({
            "change": self.AccountLedgerChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                //"transport": { "read": { "url": "/Setup/GetAccountLedgerListAsDataSource" } },
                "transport": { "read": { "url": "/Setup/GetLedgerAccountDetailAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "LedgerName",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "LedgerId",
            "placeholder": "--select ledger--"
        });
    }; 

    self.AccountLedgerChangeEvent = function (e, vm) {
        if (e != "" && e != undefined) {
            if (e.sender._cascadedValue != "" && e.sender._cascadedValue != undefined) {
                var _lzr = e.sender.dataSource._data.find(d => d.LedgerId == e.sender._cascadedValue);
                self.LedgerAccountType(_lzr.AccountType);
                var _LedgerDescendent = $.trim(_lzr.AccountCategory) + "/" + $.trim(_lzr.AccountHead) + "/" + $.trim(_lzr.PrimaryAccount) +
                    (_lzr.IntermediateAccount == null ? '' : "/" + $.trim(_lzr.IntermediateAccount)) + "/" + $.trim(_lzr.LedgerName);
                self.AccountLedgerDescending(_LedgerDescendent);

                var _ExLedger = new AccountLedgerPrototype();
                ko.mapping.fromJS(_lzr, {}, self.LedgerVM);
                if (_lzr.AccountCategory != "") {
                    $('#AccountCategoryComboBox').data("kendoComboBox").text(_lzr.AccountCategory);
                }
            }
            else {
                self.AccountLedgerDescending('');
            }
        }
        else {
            self.AccountLedgerDescending('');
        } 
    };

    self.SaveLedgerAccount = function () {
        if ($("#AccountLedger").validationEngine('validate', { validateNonVisibleFields: true })) {
            var url = '/Setup/SaveLedgerAccountInformation';
            var dataToPost = ko.toJSON(_vvm.LedgerVM());
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveAccountLedgerSuccessResponse);
        }
    };

    self.SaveAccountLedgerSuccessResponse = function (response) {
        if (response.Status == 'SUCCESS') {
            alertify.success("Ledger Account saved successfully.");
            $("#AccountGrid").data("kendoGrid").dataSource.read();
        }
        else {
            var msg = response.Message != "" ? response.Message : "Provider failed to save ledger info.";
            alertify.error(msg);
        }
    };

    self.EditAccountLedgerById = function (id) {
        if (id != "" && id != undefined) {
            if (self.ActivePage() == "Ledger") {
                $.ajax({
                    type: "GET",
                    dataType: "Json",
                    data: {LedgerId: id},
                    url: '/Setup/GetLedgerAccountDetailByLedgerId',
                    success: function (response) {
                        ko.mapping.fromJS(response, {}, self.LedgerVM);
                        $('#LedgerComboBoxList').data("kendoComboBox").text(response.LedgerName);
                        var _LedgerDescendent = $.trim(response.AccountCategory) + "/" + $.trim(response.AccountHead);
                        var _primary = "";
                        var _intermediate = "";
                        var _divisional = "";
                        if (response.AccountCategory != "") {
                            $('#AccountCategoryComboBox').data("kendoComboBox").text(response.AccountCategory);
                        }
                        if (response.AccountType != "") {
                            $('#AccountTypeComboBox').data("kendoComboBox").text(response.AccountType);
                        }
                        if (response.AccountHead != "") {
                            $('#AccountHeadComboBox').data("kendoComboBox").text(response.AccountHead);
                        }
                        if (response.PrimaryAccount != "") {
                            $('#PrimaryAccountComboBox').data("kendoComboBox").text(response.PrimaryAccount);
                            _primary = $.trim(response.PrimaryAccount);
                        }
                        if (response.IntermediateAccount != "") {
                            $('#IntermediateAccountComboBox').data("kendoComboBox").text(response.IntermediateAccount);
                            _intermediate = $.trim(response.IntermediateAccount);
                        }

                        _LedgerDescendent = _LedgerDescendent + (_primary == '' ? '' : ("/" + _primary)) +
                            (_intermediate == '' ? '' : ("/" + _intermediate)) + "/" + $.trim(response.LedgerName);
                        self.AccountLedgerDescending(_LedgerDescendent);
                    }
                });
            }
            else {
                var _Ledger = $('#AccountGrid').data("kendoGrid").dataSource.data().find(x => x.LedgerId == id);
                ko.mapping.fromJS(_Ledger, {}, self.LedgerVM);
                if (_Ledger.AccountCategory != "") {
                    $('#AccountCategoryComboBox').data("kendoComboBox").text(_Ledger.AccountCategory);
                }
                if (_Ledger.AccountType != "") {
                    $('#AccountTypeComboBox').data("kendoComboBox").text(_Ledger.AccountType);
                }
                if (_Ledger.AccountHead != "") {
                    $('#AccountHeadComboBox').data("kendoComboBox").text(_Ledger.AccountHead);
                }
                if (_Ledger.PrimaryAccount != "") {
                    $('#PrimaryAccountComboBox').data("kendoComboBox").text(_Ledger.PrimaryAccount);
                }
                if (_Ledger.IntermediateAccount != "") {
                    $('#IntermediateAccountComboBox').data("kendoComboBox").text(_Ledger.IntermediateAccount);
                }
            }  
        }
    };

    self.CancelData = function () {                                     
        window.location.href = "/Setup/Index";       
    };

    self.SearchButtonAction = function () {
        $('#AccountGrid').data("kendoGrid").dataSource.read();
    };
   
};