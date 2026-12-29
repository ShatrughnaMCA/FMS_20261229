var AccountDataPrototype = function () {
    var self = this;
    self.BankId = ko.observable();
    self.BankCodeId = ko.observable();
    self.SourceReferenceNo = ko.observable();
    self.VoucherNo = ko.observable();
    self.VoucherDate = ko.observable();
    self.DepositeDate = ko.observable();
    self.PaymentReceivedViaTypeId = ko.observable();
    self.Description = ko.observable();
    self.ChallanNo = ko.observable();
    self.ChallanAmount = ko.observable();
    self.DepartmentId = ko.observable();
    self.PartyId = ko.observable();
    self.DepositorName = ko.observable();
    self.RecieptType = ko.observable();
    self.Sector = ko.observable();
    self.Block = ko.observable();
    self.PlotNo = ko.observable();
    self.RegistrationId = ko.observable();
    self.GSTNo = ko.observable();
    self.ApplicantName = ko.observable();
    self.Address = ko.observable();
    self.HeadDetailVMs = ko.observableArray([]);
    self.SourceTypeId = ko.observable("2");
    self.SearchResult = ko.observable(false);
}

var receiptVM = function () {
    var self = this;

    self.AccountCategoryDropDown = ko.observableArray([]);
    self.AccountHeadCombo = ko.observableArray([]);
    self.PaymentSourceCombo = ko.observableArray([]);
    self.DepartmentSourceCombo = ko.observableArray([]);
    self.DivisionalAccountCombo = ko.observableArray([]);
    self.DepositorSourceCombo = ko.observableArray([]);
    self.AccountChartData = ko.observable(new AccountDataPrototype());
    self.BankBranchMaster = new Array();    
    self.HeadSources = ko.observableArray();
    self.SubHeadSources = ko.observableArray();

    //Account Catgory Drop Down
    Common.Ajax('GET', '/Receipt/GetReceiptDetails', {}, 'json', AccountCategoryVMSuccessHandler);
    function AccountCategoryVMSuccessHandler(response) {
        ko.mapping.fromJS(response.BankNameListVM, {}, self.AccountCategoryDropDown);
        ko.mapping.fromJS(response.PaymentSourceListVM, {}, self.PaymentSourceCombo);
        ko.mapping.fromJS(response.DepartmentListVM, {}, self.DepartmentSourceCombo);
        ko.mapping.fromJS(response.DepositorListVM, {}, self.DepositorSourceCombo);
        self.BankBranchMaster = response.BankBranchNameListVM;
    }
    //Account Head Drop Down
    self.AccountChartData().BankId.subscribe(function (newValue) {
        if (isNaN(newValue) == false && newValue != "") {
            var filteredBranch = new Array();
            ko.utils.arrayForEach(self.BankBranchMaster, function (item) {
                if (item.BankId == newValue) {
                    filteredBranch.push(item)
                }
            });
            ko.mapping.fromJS(filteredBranch, {}, self.AccountHeadCombo);
        }
        else {
            ko.mapping.fromJS([], {}, self.AccountHeadCombo);
        }
    });

    self.CancelData = function () {
        window.location.href = "/Receipt/Landing";
    }

    self.ResetData = function () {
        window.location.href = "/Receipt/SearchDue";
    }

    //Save Chart of Account Data
    // 
    //self.SearchData = function () {
    //    if ($("#ReceiptForm").validationEngine('validate', { validateNonVisibleFields: false })) {
    //        var url = '/Receipt/SearchReceiptDueData';
            
    //        var dataToPost = ko.toJSON(self.AccountChartData());
    //        Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', successAccountSaveHandler);
    //    }
    //    else {
    //        $("#AccountChart").validationEngine({});
    //    }
    //}

    //self.SearchData = function () {
    //    if ($("#ReceiptForm").validationEngine('validate', { validateNonVisibleFields: false })) {
    //        var url = '/Receipt/SearchChallanData';

    //        var dataToPost = ko.toJSON(self.AccountChartData());
    //        Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', successAccountSaveHandler);
    //    }
    //    else {
    //        $("#AccountChart").validationEngine({});
    //    }
    //}


    //function successAccountSaveHandler(response) {
    //    if (true) {
    //       // Common.DisplaySuccess('Data saved successfully.');
    //        //  $("#AccountCategory").data("kendoGrid").dataSource.read();
    //        var dataSource = new kendo.data.DataSource({
    //            data: response
    //        });
    //        var grid = $('#AccountCategory').data("kendoGrid");  
    //        grid.setDataSource(dataSource);
    //        grid.dataSource.pageSize(10);
    //        grid.refresh();
    //        self.AccountChartData().SearchResult(true);
    //    }
    //    //else
    //    //    Common.DisplayError('Duplicate Data cannot be saved.');
    //}
}