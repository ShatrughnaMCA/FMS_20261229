var ReceiptPrototype = function () {
    var self = this;
    self.ReceiptIncomeId = ko.observable();
    self.SourceReferenceNo = ko.observable();
    self.VoucherNo = ko.observable();
    self.VoucherDate = ko.observable();
    self.DepositeDate = ko.observable();
    self.BankId = ko.observable();
    self.BankCodeId = ko.observable();  
    self.PaymentReceivedViaTypeId = ko.observable();
    self.Description = ko.observable();
    self.ChallanNo = ko.observable();
    self.ChallanAmount = ko.observable();
    self.DepartmentId = ko.observable();
    self.PartyId = ko.observable();
    self.DepositorName = ko.observable();
    self.RecieptType = ko.observable();
    self.SectorName = ko.observable();
    self.BlockName = ko.observable();
    self.PlotNo = ko.observable();
    self.RegistrationId = ko.observable();
    self.GSTNo = ko.observable();
    self.ApplicantName = ko.observable();
    self.ApplicantAddress = ko.observable();
  
    self.SourceTypeId = ko.observable("2");
    self.SearchResult = ko.observable(false);

    self.FinancialYear = ko.observable();

    self.HeadDetailVMs = ko.observableArray([]);
};

var ReceiptIncomeVVM = function () {
    var self = this;
    self.ReceiptVM = ko.observable(new ReceiptPrototype());

    self.BankDropDownList = ko.observableArray([]);
    self.BranchDropDownList = ko.observableArray([]);

    self.BranchMasterDropDownList = ko.observableArray([]);

    self.InitializeBasicInfo = function () {
        self.BindFinancialYearDropDownList();
        self.BindDepartmentDropDownList();
        self.BindBankAndBranchDropDownList();
    };

    self.BindFinancialYearDropDownList = function () {
        jQuery("#FinancialYearDropDownList").kendoDropDownList({
            "dataBound": self.FinancialYearDataBoundEvent,
            "change": self.FinancialYearDropDownChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetFinancialYearListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "FYYearCode",
            "dataValueField": "FYYearCode",
            "filter": "contains",
            "optionLabel": "--select--",
            "height": 290,
            "minLength": 3
        });
    };

    self.FinancialYearDataBoundEvent = function (e) {
        if (e.sender != undefined) {
            var FY = e.sender.dataSource._data.find(x => x.IsCurrentFinancialYear == true);
            self.ReceiptVM().FinancialYear(FY.FYYearCode);
            jQuery("#FinancialYearDropDownList").data("kendoDropDownList").value(FY.FYYearCode);
        }
    };

    self.FinancialYearDropDownChangeEvent = function (e) {
        $('#ReceiptKendoGrid').data('kendoGrid').dataSource.read();
    };

    self.BindDepartmentDropDownList = function () {
        jQuery("#DepartmentId").kendoDropDownList({
            "change": self.FinancialYearDropDownChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetDepartmentListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Department",
            "dataValueField": "DepartmentId",
            "filter": "contains",
            "optionLabel": "--select--",
            "height": 290,
            "minLength": 3
        });
    }

    self.SearchReceiptIncomeData = function () {
        $('#ReceiptKendoGrid').data('kendoGrid').dataSource.read();
    };

    self.BindBankAndBranchDropDownList = function () {
        Common.Ajax('GET', '/Receipt/GetReceiptDetails', {}, 'json', BankBranchListSuccessResponse);
        function BankBranchListSuccessResponse(response) {
            ko.mapping.fromJS(response.BankNameListVM, {}, self.BankDropDownList);
            ko.mapping.fromJS(response.BankBranchNameListVM, {}, self.BranchMasterDropDownList);
        }
    };

    self.ReceiptVM().BankId.subscribe(function (newValue) {
        if (isNaN(newValue) == false && newValue != "") {
            var filteredBranch = new Array();
            ko.utils.arrayForEach(self.BranchMasterDropDownList(), function (item) {
                if (item.BankId() == newValue) {
                    filteredBranch.push(item)
                }
            });
            ko.mapping.fromJS(filteredBranch, {}, self.BranchDropDownList);
        }
        else {
            ko.mapping.fromJS([], {}, self.BranchDropDownList);
        }
    });

    self.CancelData = function () {
        window.location.href = "/Receipt/Landing";
    };

};