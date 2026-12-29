var VoucherViewModelPrototype = function () {
    var self = this;
    self.ID = ko.observable();
    self.VoucherCode = ko.observable();
    self.VoucherNumber = ko.observable();
    self.VoucherDate = ko.observable();
    self.DivisionId = ko.observable();
    self.Description = ko.observable();
    self.RefVoucherCode = ko.observable();
    self.AccountCategoryCode = ko.observable();
    self.AccountHeadCode = ko.observable();
    self.AccountCode = ko.observable();
    self.WorkCodeId = ko.observable();
    self.VendorCode = ko.observable();
    self.Debit = ko.observable();
    self.Credit = ko.observable();
    self.Status = ko.observable();
    self.IsActive = ko.observable();
    self.CreatedBy = ko.observable();
    self.CreatedOn = ko.observable();
    self.ModifiedBy = ko.observable();
    self.ModifiedOn = ko.observable();
    self.ApprovedBy = ko.observable();
    self.Remarks = ko.observable();
    self.EntryDate = ko.observable(new Date());
    self.FinancialYearCode = ko.observable();
    self.RegisterNo = ko.observable();
    self.OpeningBalance = ko.observable();
    self.ClosingBalance = ko.observable();

    self.Division = ko.observable();
    self.AccountCategory = ko.observable();
    self.AccountHead = ko.observable();
    self.WorkCode = ko.observable();
    self.WorkCodeDescription = ko.observable();
    self.VendorName = ko.observable();
    self.ApproverName = ko.observable();
    self.StartDate = ko.observable();
    self.EndDate = ko.observable();
    self.IsActiveM = ko.observable();
    self.IsActiveD = ko.observable();
    self.UserRefId = ko.observable();
    self.ActionType = ko.observable();
    self.Message = ko.observable();
};

var CashVoucherPrototype = function () {
    var self = this;
    self.VoucherCode = ko.observable();
    self.VoucherNumber = ko.observable();
    self.VoucherDate = ko.observable();
    self.DivisionId = ko.observable();
    self.Description = ko.observable();
    self.RefVoucherCode = ko.observable();
    self.Status = ko.observable(1);
    self.IsActive = ko.observable(true);
    self.ApprovedBy = ko.observable();
    self.Remarks = ko.observable();
    self.EntryDate = ko.observable(new Date());

    self.CreatedOn = ko.observable();
    self.VendorCode = ko.observable();
    self.VendorName = ko.observable();

    self.FinancialYearCode = ko.observable("2023-24");
    self.RegisterNo = ko.observable();
    self.CashVoucherDetails = ko.observableArray([]);

    self.IsApproved = ko.observable();
    self.StartDate = ko.observable();
    self.EndDate = ko.observable();
    self.ActionType = ko.observable();
};

var CashTransactionPrototype = function () {
    var self = this;
    self.ID = ko.observable();
    self.VoucherCode = ko.observable();
    self.AccountCategoryCode = ko.observable(5);
    self.AccountCategoryName = ko.observable();
    self.AccountHeadCode = ko.observable(5264);
    self.AccountHeadName = ko.observable();
    self.AccountCode = ko.observable();
    self.AccountName = ko.observable();
    self.WorkCode = ko.observable();
    self.WorkCodeId = ko.observable();
    self.WorkCodeDescription = ko.observable();
    self.VendorCode = ko.observable();
    self.VendorName = ko.observable();
    self.Debit = ko.observable();
    self.Credit = ko.observable();
    self.Description = ko.observable();
    self.IsActive = ko.observable(true);

    self.IsDeleted = ko.observable(false);
    self.Is_Visible = ko.observable(true);
    self.CanBeDeleted = ko.observable(true);
    self.CreatedOn = ko.observable();
};


var CashVoucherVVM = function () {
    var self = this;
    self.VoucherVM = ko.observable(new VoucherViewModelPrototype());
    self.VoucherMasterVM = ko.observable(new CashVoucherPrototype());
    self.VoucherTransactionVM = ko.observable(new CashTransactionPrototype());

    self.VoucherDetailsList = ko.observableArray([]);

    self.PrimaryBudgetId = ko.observable();
    self.AdjustmentType = ko.observable("Debit");
    self.ActivePage = ko.observable();

    self.AccountHeadDropDown = ko.observableArray([]);
    self.AccountCategoryDropDown = ko.observableArray([]);

    self.InitializeBasicInfo = function () {

        self.ActivePage("CashVoucherEntry");
        self.BindFinancialYearDropDownList();
        self.BindDivisionDropDown();
        self.BindSouceWorkCodeComboBox();
        self.BindPartyDropDownList();
        self.BindAccountCategoryDropDownList();
        self.BindAccountHeadDropDownList(1);

        self.BindApproverDropDownList();
    };

    self.InitilizeManageCashVoucher = function () {
        self.ActivePage("ManageCashVoucher");
        self.BindFinancialYearDropDownList();
        self.BindDivisionComboBox();
        self.BindSouceWorkCodeComboBox();
        self.BindPartyDropDownList();
        self.BindCashPaymentKendoGrid();
    };

    self.InitializeCashVoucherPage = function () {

        self.ActivePage("CashVoucher");
        self.BindFinancialYearDropDownList();
        self.BindDivisionDropDown();
        self.BindSouceWorkCodeComboBox();
        self.BindPartyDropDownList();
        self.BindAccountCategoryDropDownList();
        self.BindAccountHeadDropDownList(1);

        self.BindApproverDropDownList();
    };

    self.InitilizeManageCashPage = function () {
        self.ActivePage("ManageCash");
        self.BindFinancialYearDropDownList();
        self.BindPartyDropDownList();
    };

    self.InitilizeManageCashVPage = function (id) {
        self.ActivePage("CashV");
        self.BindFinancialYearDropDownList();
        self.BindDivisionComboBox();
        self.BindSouceWorkCodeComboBox();
        self.BindPartyDropDownList();
    };

    self.InitilizeManageCashInfoPage = function (id) {
        self.ActivePage("CashInfo");
        self.BindFinancialYearDropDownList();
        self.BindVoucherDropDownList();
        self.BindSouceWorkCodeComboBox();
        self.BindPartyDropDownList();
        self.BindAccountCategoryDropDownList();
        self.BindAccountHeadDropDownList(1);
        self.BindApproverDropDownList();
    };

    self.AdjustmentType.subscribe(function (item) {
        if (self.AdjustmentType() == "Debit") {
            self.VoucherTransactionVM().Credit('');
        }
        if (self.AdjustmentType() == "Credit") {
            self.VoucherTransactionVM().Debit('');
        }
    });

    self.FinancialYearDropDownListDataBoundEvent = function (e) {
        if (e.sender != undefined) {
            var FY = e.sender.dataSource._data.find(x => x.IsCurrentFinancialYear == true);
            self.VoucherVM().FinancialYearCode(FY.FinancialYearCode);
            self.VoucherMasterVM().FinancialYearCode(FY.FinancialYearCode);
            self.PrimaryBudgetId(FY.PrimaryBudgetId);
            if (self.ActivePage() == "CashVoucher" || self.ActivePage() == "CashV" || self.ActivePage() == "CashInfo") {
                $("#FinancialYearDropDownList").data("kendoDropDownList").value(FY.FinancialYearCode);
                jQuery("#SourceWorkCodeComboBox").data("kendoComboBox").dataSource.read();
            }
            if (self.ActivePage() == "ManageCashVoucher" || self.ActivePage() == "ManageCash") {
                $("#FinancialYearDropDownList").data("kendoDropDownList").value(FY.FinancialYearCode);
            }
        }
    };

    self.BindFinancialYearDropDownList = function () {
        jQuery("#FinancialYearDropDownList").kendoDropDownList({
            "change": self.SearchCashVoucherMasterData,
            "dataBound": self.FinancialYearDropDownListDataBoundEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetFinancialYearListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "FinancialYearCode",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "FinancialYearCode",
            "optionLabel": "--select--",
            "index": 3
        });
    };

    self.BindDivisionComboBox = function () {
        jQuery("#DivisionComboBox").kendoComboBox({
            "change": self.SearchCashVoucherMasterData,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Report/GetDepartmentsDivisionAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Division",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "DivisionId",
            "placeholder": "--select--"
        });
    };

    self.BindDivisionDropDown = function () {
        jQuery("#DivisionDropDown").kendoDropDownList({
            "change": self.SearchCashVoucherMasterData,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Report/GetDepartmentsDivisionAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Division",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "DivisionId",
            "optionLabel": "--select--"
        });
    };

    self.FilterPrimaryBudgetId = function () {
        return {
            //PrimaryBudgetId: 34
            BudgetId: self.PrimaryBudgetId()
        };
    };

    self.BindSouceWorkCodeComboBox = function () {
        jQuery("#SourceWorkCodeComboBox").kendoComboBox({
            "change": self.SearchCashVoucherMasterData,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetBudgetAllocatedWorkCodeListAsDataSource", "data": self.FilterPrimaryBudgetId } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "WorkCode",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "Id",
            "placeholder": "--select work code--"
        });
    };

    self.VoucherTransactionVM().WorkCodeId.subscribe(function (newValue) {
        if (isNaN(newValue) == false && newValue != "") {
            var swc = $("#SourceWorkCodeComboBox").data("kendoComboBox").dataSource._data.find(x => x.Id == newValue);

            self.VoucherTransactionVM().WorkCode(swc.WorkCode);
            self.VoucherTransactionVM().WorkCodeDescription(swc.WorkCodeDescription);
            self.VoucherTransactionVM().Description(swc.WorkCodeDescription);
        }
        else {
            self.VoucherTransactionVM().WorkCode('');
            self.VoucherTransactionVM().WorkCodeDescription('');
            self.VoucherTransactionVM().Description('');
        }
    });

    self.BindPartyDropDownList = function () {
        jQuery("#PartyNameList").kendoComboBox({
            "change": self.SearchCashVoucherMasterData,
            "select": self.PartyDropDownSelectEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Setup/GetPartyListAsDataSource" } },
                //"transport": { "read": { "url": "/Common/GetPartyDetailsAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "PartyWithCode",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            //"template": "<label>#= PartyName #  [#=PartyCode#]</label>",
            "dataValueField": "PartyId",
            "placeholder": "Select Party"
        });
    };

    self.PartyDropDownSelectEvent = function (e) {

        //alert("select event");
    };

    self.BindApproverDropDownList = function () {
        jQuery("#ApproverDropDown").kendoComboBox({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetAccountsOfficerListAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "FullName",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "template": "<label>#=FullName#  <b>[#=UserName#]</b></label>",
            "dataValueField": "UserRefId",
            "placeholder": "---select---"
        });
    };

    self.BindVoucherDropDownList = function () {
        jQuery("#VoucherDropDownList").kendoComboBox({
            "change": self.VoucherDropDownListChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetCashPaymentDetailAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "VoucherNumber",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "VoucherCode",
            "placeholder": "---select---",
            "cascadeFrom": "FinancialYearDropDownList",
            "cascadeFromField": "FinancialYearCode"
        });
    };

    self.VoucherDropDownListChangeEvent = function (e) {
        //alert("cash info");
        if (e.sender != undefined && e.sender._old != "") {
            var _voucher = e.sender.dataSource.data().find(x => x.VoucherCode == e.sender._old);
            ko.mapping.fromJS(_voucher, {}, self.VoucherVM);
            jQuery("#PartyNameList").data("kendoComboBox").text(_voucher.VendorName);
            jQuery("#SourceWorkCodeComboBox").data("kendoComboBox").text(_voucher.WorkCode);
            jQuery("#ApproverDropDown").data("kendoComboBox").text(_voucher.ApproverName);
            if (_voucher.Credit != null) {
                self.AdjustmentType("Credit");
            }
            else {
                self.AdjustmentType("Debit");
            }
        }
        else {
            self.VoucherVM(new VoucherViewModelPrototype());
            jQuery("#PartyNameList").data("kendoComboBox").text('');
            jQuery("#SourceWorkCodeComboBox").data("kendoComboBox").text('');
            jQuery("#ApproverDropDown").data("kendoComboBox").text('');
            //$('#VoucherDate').data("kendoDatePicker").value('');
        }
    };


    self.BindAccountCategoryDropDownList = function () {
        Common.Ajax('GET', '/ChartOfAccount/GetAccountCategoryDropDown', {}, 'json', AccountCategorySuccessResponse);
        function AccountCategorySuccessResponse(response) {
            ko.mapping.fromJS(response, {}, self.AccountCategoryDropDown);
        }
    };

    self.BindAccountHeadDropDownList = function (item) {
        if (item != "" && item != null && item != undefined) {
            Common.Ajax('GET', '/Payment/GetAccountSubHead', { ServiceCode: item }, 'json', AccountHeadSuccessResponse);
        }
        else {
            Common.Ajax('GET', '/Payment/GetAccountSubHead', { ServiceCode: 1 }, 'json', AccountHeadSuccessResponse);
        }
        function AccountHeadSuccessResponse(response) {
            ko.mapping.fromJS(response, {}, self.AccountHeadDropDown);
        }
    };

    self.VoucherVM().AccountCategoryCode.subscribe(function (item) {
        if (item != undefined && item != "") {
            self.BindAccountHeadDropDownList(item);
        }
    });

    self.VoucherTransactionVM().AccountHeadCode.subscribe(function (item) {
        var head = self.AccountHeadDropDown().find(x => x.LedgerId() == item);
        self.VoucherTransactionVM().AccountHeadName(head.LedgerName());
        self.VoucherTransactionVM().Description(head.LedgerName());
    });

    self.AddCashVoucherDetail = function () {
        var _partyId = $('#PartyNameList').val();
        if (_partyId != undefined && _partyId != null && _partyId != "") {
            var vdetail = new CashTransactionPrototype();
            ko.mapping.fromJS(self.VoucherTransactionVM(), {}, vdetail);

            self.VoucherDetailsList.push(vdetail);
        }
        else {
            alertify.error("Please select vendor/party.");
        }

    };

    self.RemoveCashVoucherDetail = function (data) {
        self.VoucherDetailsList.remove(data);
    };

    self.CancelData = function (data) {
        window.location.href = "/Payment/ManageCashVoucher";
    };

    self.VoucherTransactionVM().VendorCode.subscribe(function (data) {
        if (data == undefined || data == null || data == "") {
            jv.VoucherTransactionVM().VendorCode('');
            jv.VoucherTransactionVM().VendorName('');
        }
        else {
            var party = $('#PartyNameList').data("kendoComboBox").dataSource._data.find(p => p.PartyId == data);
            jv.VoucherTransactionVM().VendorName(party.PartyName);
        }
    });

    self.VoucherTransactionVM().AccountCategoryCode.subscribe(function (item) {
        if (item != "" && item != null && item != undefined) {
            Common.Ajax('GET', '/Payment/GetAccountSubHead', { ServiceCode: item }, 'json', AccountSubHeadSuccessResponse);
        }
        function AccountSubHeadSuccessResponse(response) {
            ko.mapping.fromJS(response, {}, self.AccountHeadDropDown);
        }
    });

    self.SaveVoucherDetail = function () {
        if ($("#voucher-content-area").validationEngine('validate', { validateNonVisibleFields: false })) {
            if (self.VoucherDetailsList().length > 0) {
                var url = '/Payment/SaveCashVoucher';
                //if (self.VoucherMasterVM().VoucherCode() != undefined && self.VoucherMasterVM().VoucherCode() != null && self.VoucherMasterVM().VoucherCode() != "") {
                //    self.VoucherMasterVM().VoucherDate(new Date(parseInt(self.VoucherMasterVM().VoucherDate().replace(/(^.*\()|([+-].*$)/g, ''))));
                //}
                var totalDebit = 0;
                var totalCredit = 0; var rows = 1;
                $.each(self.VoucherDetailsList(), function (index, val) {
                    if (val.AccountHeadCode() == null || val.AccountHeadCode() == 0 || val.AccountHeadCode() == '' || val.AccountHeadCode() == undefined) {
                        self.VoucherTransactionVM.remove(val);
                    }
                    else {
                        if (val.IsActive() == true) {
                            var debit = 0;
                            var credit = 0;
                            if (isNaN(val.Debit()) || val.Debit() == '' || val.Debit() == null) {
                                debit = 0;
                            }
                            else {
                                debit = val.Debit();
                            }

                            if (isNaN(val.Credit()) || val.Credit() == '' || val.Credit() == null) {
                                credit = 0;
                            }
                            else {
                                credit = val.Credit();
                            }

                            totalDebit = parseFloat(totalDebit) + parseFloat(debit);
                            totalCredit = parseFloat(totalCredit) + parseFloat(credit);

                            if (credit == 0 && debit == 0) {
                                var i = index + 1;

                                Common.DisplayError("At row " + i + ", either debit or credit should be greater then zero.");
                                rows = 0;
                                return false;
                            }
                        }
                    }
                });

                if (rows == 0) { return; }
                //var dataToPost = ko.toJSON({
                //    VoucherTransactionVM: self.VoucherDetailsList,
                //    VoucherMasterVM: self.VoucherMasterVM
                //});
                self.VoucherMasterVM().CashVoucherDetails = self.VoucherDetailsList;
                //ko.mapping.fromJS(self.VoucherDetailsList, {}, self.VoucherMasterVM().CashVoucherDetail);
                var dataToPost = ko.toJSON(self.VoucherMasterVM);

                Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveCashVoucherSuccessResponse);
            }
            else
                Common.DisplayError("Add an Account Head First.");
        }
        else {
            $("#JournalVoucher").validationEngine({});
        }
    };

    self.SaveCashVoucherSuccessResponse = function (response) {
        if (response != null && response.VoucherNumber != null) {
            alertify.alert('Cash Voucher Info', 'Cash Voucher saved successfully! Voucher No: ' + response.VoucherNumber, function () { window.location.reload(true); });
        }
        else {
            alertify.error('Provider failed to create voucher!');
        }
    };

      
    self.DisplayCashVoucher = function (data) {
        window.location.href = "/Report/DownloadCashVoucher?vouchercode=" + data.VoucherCode;
    };

    self.ExportJournalVoucherReport = function () {
        window.location.href = "/Report/ExportJournalVoucherAsPDF?jvcode=" + self.JVMVoucherCode();
    };

    self.SearchCashVoucherMasterData = function (e) {
        if (self.ActivePage() == "ManageCashVoucher" || self.ActivePage() == "ManageCash") {
            $('#CashVoucherKendoGrid').data('kendoGrid').dataSource.read();
        }
        else {
            if (event.currentTarget.id == 'FinancialYearDropDownList_listbox') {
                var _fycode = self.VoucherMasterVM().FinancialYearCode();
                var _primaryBudgetId = e.sender.dataSource.data().filter(x => x.FinancialYearCode == _fycode).PrimaryBudgetId;
                self.PrimaryBudgetId(_primaryBudgetId);
                jQuery("#SourceWorkCodeComboBox").data("kendoComboBox").dataSource.read();
            }
        }
    };

    self.UpdateCashPaymentAndBalance = function () {
        var url = '/Payment/UpdateCashPaymentAndBalance';
        self.VoucherMasterVM().ActionType("UPDATE_BALANCE");
        var dataToPost = ko.toJSON(self.VoucherMasterVM);

        Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.UpdateCashPaymentSuccessResponse);
    };

    self.UpdateCashVoucherDetail = function () {
        var url = '/Payment/UpdateCashPaymentAndBalance';
        self.VoucherVM().ActionType("CASH_INFO");
        var _voucherDate = self.VoucherVM().VoucherDate();
        var _entryDate = self.VoucherVM().EntryDate();
        if (_voucherDate != undefined && _voucherDate != '' && _voucherDate != null && typeof (_voucherDate) == 'string') {
            self.VoucherVM().VoucherDate(new Date(parseInt(_voucherDate.replace('/Date(', ''))));
        }
        if (_entryDate != undefined && _entryDate != '' && _entryDate != null && typeof (_entryDate) == 'string') {
            self.VoucherVM().EntryDate(new Date(parseInt(_entryDate.replace('/Date(', ''))));
        }
        var dataToPost = ko.toJSON(self.VoucherVM);
        Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.UpdateCashPaymentSuccessResponse);
    };

    self.UpdateCashPaymentSuccessResponse = function (response) {
        if (response != null) {
            alertify.success("Cash payment updated successfully.");
        }
    };

    self.UpdateCashPaymentStatus = function (voucherCode) {
        if (voucherCode != null && voucherCode != undefined && voucherCode != "") {
            var url = '/Payment/UpdateCashPaymentAndBalance';
            self.VoucherMasterVM().ActionType("STATUS");
            self.VoucherMasterVM().VoucherCode(voucherCode);
            var dataToPost = ko.toJSON(self.VoucherMasterVM);

            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.UpdateCashPaymentSuccessResponse);
        }
        else {
            alertify.error("Voucher not selected properly. try again");
        }
    };

    self.SearchCashPaymentDetail = function () {
        $('#CashVoucherKendoGrid').data("kendoGrid").dataSource.read();
    };

    self.FilterGridSearchParameter = function () {
        var _startDate = self.VoucherMasterVM().StartDate();
        var _endDate = self.VoucherMasterVM().EndDate();
        //if (_startDate != undefined && _startDate != '' && _startDate != null && typeof (_startDate) == 'string') {
        //    self.VoucherMasterVM().StartDate(new Date(parseInt(_startDate.replace('/Date(', ''))));
        //}
        //if (_endDate != undefined && _endDate != '' && _endDate != null && typeof (_endDate) == 'string') {
        //    self.VoucherMasterVM().EndDate(new Date(parseInt(_endDate.replace('/Date(', ''))));
        //}


        return ko.toJS(self.VoucherMasterVM());
    };

    self.BindCashPaymentKendoGrid = function () {
        jQuery("#CashVoucherKendoGrid").kendoGrid({
            "columns": [
                { "title": "Voucher Code", "hidden": true, "field": "VoucherCode", "encoded": true },
                { "title": "Voucher No", "headerAttributes": { "data-field": "VoucherNumber", "data-title": "Voucher No" }, "width": "160px", "field": "VoucherNumber", "encoded": true },
                { "title": "Division", "headerAttributes": { "data-field": "Division", "data-title": "Division" }, "hidden": true, "width": "120px", "field": "Division", "encoded": true },
                { "title": "WorkCode", "headerAttributes": { "data-field": "WorkCode", "data-title": "WorkCode" }, "width": "120px", "field": "WorkCode", "encoded": true },
                { "title": "Pay Date", "headerAttributes": { "data-field": "VoucherDate", "data-title": "Date" }, "width": "110px", "field": "VoucherDate", "format": "{0:dd-MMM-yyyy}", "encoded": true },
                { "title": "Reg No", "headerAttributes": { "data-field": "RegisterNo", "data-title": "RegisterNo" }, "field": "RegisterNo", "width": "100px", "encoded": true },
                { "title": "Vendor/Party", "headerAttributes": { "data-field": "VendorName", "data-title": "VendorName" }, "field": "VendorName", "width": "200px", "encoded": true },
                { "title": "Description", "headerAttributes": { "data-field": "Description", "data-title": "Description" }, "field": "Description", "width": "200px", "encoded": true },
                { "title": "Entry Date", "headerAttributes": { "data-field": "EntryDate", "data-title": "EntryDate" }, "width": "110px", "field": "EntryDate", "format": "{0:dd-MMM-yyyy}", "encoded": true },
                { "title": "Debit", "headerAttributes": { "data-field": "Debit", "data-title": "Debit" }, "width": "110px", "field": "Debit", "format": "{0:n}", "encoded": true, attributes: { style: "text-align: right;" } },
                { "title": "Credit", "headerAttributes": { "data-field": "Credit", "data-title": "TotalCredit" }, "width": "110px", "field": "Credit", "format": "{0:n}", "encoded": true, attributes: { style: "text-align: right;" } },
                { "title": "Balance", "headerAttributes": { "data-field": "ClosingBalance", "data-title": "Balance" }, "width": "140px", "field": "ClosingBalance", "filterable": false, "encoded": true },
                {
                    command: [{
                        name: "view",
                        // for click to work when there is template, add class "k-grid-[command.name]" to some element, otherwise the click handler will not be triggered
                        template: "<a href='' class='lbl-view k-grid-view'><span class='k-icon k-i-preview k-i-eye k-icon-24 k-i-view'></span>View</a>",
                        click(e) {
                            //kendo.alert("kendo alert!");
                            // prevent page scroll position change
                            e.preventDefault();
                            // e.target is the DOM element representing the button
                            var tr = $(e.target).closest("tr"); // get the current table row (tr)
                            // get the data bound to the current table row
                            var data = this.dataItem(tr);
                            self.DisplayCashVoucher(data);
                        }
                    }],
                    width: "100px"
                }
            ],
            "pageable": { "input": true, "refresh": true, "pageSizes": [10, 20, 50, 100], "buttonCount": 5 },
            "filterable": true,
            "toolbar": ["excel", "pdf"],
            "excel": { "fileName": "CashVoucherList.xlsx", "allPages": true, "filterable": true },
            "excelExport": self.ExportTaxGridWithTemplatesContent,
            "pdf": {
                "allPages": true,
                "avoidLinks": true,
                "fileName": "CashVoucherList.pdf",
                "paperSize": "Letter",
                "landscape": true,
                "margin": { "top": "2.5cm", "right": "1cm", "bottom": "1cm", "left": "1cm" },
                "template": jQuery('#page-template').html(),
                "repeatHeaders": true,
                "scale": 0.6
            },
            "scrollable": { "height": "200px" },
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": (function () { if (kendo.data.transports['aspnetmvc-ajax']) { return 'aspnetmvc-ajax'; } else { throw new Error('The kendo.aspnetmvc.min.js script is not included.'); } })(),
                "transport": { "read": { "url": "/Payment/GetCashVoucherDetailAsDataSource", "data": self.FilterGridSearchParameter }, "prefix": "" },
                "pageSize": 10, "page": 1, "total": 0,
                "serverPaging": true, "serverSorting": true, "serverFiltering": true, "serverGrouping": true, "serverAggregates": true,
                "sort": [{ "field": "VoucherCode", "dir": "desc" }],
                //"group": [{ "field": "VoucherNumber", "dir": "asc" }],
                "filter": [],
                "schema": {
                    "data": "Data", "total": "Total", "errors": "Errors",
                    "model": {
                        "id": "VoucherCode",
                        "fields": {
                            "VoucherCode": { "type": "number" },
                            "VendorId": { "type": "number", "defaultValue": null },
                            "DivisionId": { "type": "number", "defaultValue": null },
                            "Status": { "type": "number", "defaultValue": null },
                            "LedgerId": { "type": "number", "defaultValue": null },
                            "WorkCodeId": { "type": "number", "defaultValue": null },
                            "BankId": { "type": "number", "defaultValue": null },
                            "BranchId": { "type": "number", "defaultValue": null },
                            "ModeOfPaymentCode": { "type": "number", "defaultValue": null },
                            "ReferenceVoucherCode": { "type": "number", "defaultValue": null },
                            "IsApproved": { "type": "number", "defaultValue": null },
                            "ApprovedBy": { "type": "number", "defaultValue": null },
                            "IsChildCreated": { "type": "number", "defaultValue": null },
                            "RegisterNo": { "type": "number", "defaultValue": null },
                            "VoucherNumber": { "type": "string" },
                            "Division": { "type": "string" },
                            "WorkCode": { "type": "string" },
                            "LedgerName": { "type": "string" },
                            "VendorCode": { "type": "string" },
                            "VendorName": { "type": "string" },
                            "Description": { "type": "string" },
                            "JVMasterDescription": { "type": "string" },
                            "JVDetailDescription": { "type": "string" },
                            "BankName": { "type": "string" },
                            "BranchName": { "type": "string" },
                            "ModeOfPayment": { "type": "string" },
                            "TypeEntry": { "type": "string" },
                            "Remarks": { "type": "string" },
                            "EntryType": { "type": "string" },
                            "FinancialYearCode": { "type": "string" },
                            "ModeOfPaymentDetail": { "type": "string" },
                            "IsActive": { "type": "boolean", "defaultValue": null },
                            "VoucherDate": { "type": "date", "defaultValue": null },
                            "EntryDate": { "type": "date", "defaultValue": null },
                            "CreatedOn": { "type": "date", "defaultValue": null },
                            "ModifiedOn": { "type": "date", "defaultValue": null },
                            "Debit": { "type": "number", "defaultValue": null },
                            "Credit": { "type": "number", "defaultValue": null },
                            "OpeningBalance": { "type": "number", "defaultValue": null },
                            "ClosingBalance": { "type": "number", "defaultValue": null }
                        }
                    }
                }
            }
        });
    }

    self.ExportTaxGridWithTemplatesContent = function (e) {
        var ttn = "Cash Payment Voucher"; //self.TaxReport().TaxTypeName();
        var hname = "Cash Payment Voucher";
        var hnameSubstring = "JV"; //" [ From " + $('#StartDate').val() + " To " + $('#EndDate').val() + " ]";
        var tcolnanme = "Particulars";


        var data = e.data;
        var gridColumns = e.sender.columns;
        var sheet = e.workbook.sheets[0];

        var sheet = e.workbook.sheets[0];
        sheet.frozenRows = 2;
        sheet.mergedCells = ["A1:G1"];
        sheet.name = "Cash Payment";

        var myHeaders = [{
            value: hname.toUpperCase(),
            textAlign: "center",
            background: "#7a7a7a",
            color: "#ffffff",
            font: "bold",
            fontSize: 16,
            border: 1,
            borderColor: "#000"
        }];

        //sheet.rows.splice(0, 0, { cells: myHeaders, type: "header", height: 20 });
        sheet.rows.splice(0, 0, { cells: myHeaders, type: "header", height: 30 });

        var visibleGridColumns = [];
        var columnTemplates = [];
        var dataItem;
        // Create element to generate templates in.
        var elem = document.createElement('div');

        // Get a list of visible columns
        for (var i = 0; i < gridColumns.length; i++) {
            //if (!gridColumns[i].hidden) {
            //    visibleGridColumns.push(gridColumns[i]);
            //}
            if (!gridColumns[i].hidden) {
                if (i != 1 && i != 2 && i != 3) {
                    visibleGridColumns.push(gridColumns[i]);
                }
            }
        }

        // Create a collection of the column templates, together with the current column index
        for (var i = 0; i < visibleGridColumns.length; i++) {
            if (i != 1 && i != 2 && i != 3) {
                if (visibleGridColumns[i].template) {
                    columnTemplates.push({ cellIndex: i, template: kendo.template(visibleGridColumns[i].template) });
                }
            }
            //if (visibleGridColumns[i].template) {
            //    columnTemplates.push({ cellIndex: i, template: kendo.template(visibleGridColumns[i].template) });
            //}
        }

        var dcount = 0;
        // Traverse all exported rows.
        for (var i = 1; i < sheet.rows.length; i++) {
            var row = sheet.rows[i];
            //if (row.type == "header") {
            //    ////row.cells[0].colSpan = 3;
            //    row[i].mergedCells = ["B2:D2"];
            //    //row.cells[4].value = tcolnanme;
            //}
            //else {

            //}

            if (row.type == "group-header") {
                var rws = e.data[dcount];
                if (rws != undefined) {
                    row.cells[0].value = rws.items[0].VoucherNumber + ":" + rws.items[0].VendorName.toUpperCase();
                    row.cells[0].textAlign = "center";
                }
                dcount++;
            }
            else {
                ////row.cells.colSpan = 3;
                //if (row.cells.length > 0) {
                //    for (var z = 0; z < row.cells.length; z++) {
                //        row.cells[z].colSpan = 3;
                //    }
                //}
            }

            // Traverse the column templates and apply them for each row at the stored column position.

            // Get the data item corresponding to the current row.
            var dataItem = data[i - 1];
            for (var j = 0; j < columnTemplates.length; j++) {
                var columnTemplate = columnTemplates[j];
                // Generate the template content for the current cell.
                elem.innerHTML = columnTemplate.template(dataItem);
                if (row.cells[columnTemplate.cellIndex] != undefined)
                    // Output the text content of the templated cell into the exported cell.
                    row.cells[columnTemplate.cellIndex].value = elem.textContent || elem.innerText || "";
            }
        }
    }

}

