var PendingChallanPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.ChallanId = ko.observable();
    self.PaymentMode = ko.observable();
    self.DemandDraftNo = ko.observable();
    self.ChallanAmount = ko.observable();
    self.DepositeDate = ko.observable();
    self.ClearanceDate = ko.observable();
    self.DDStatus = ko.observable();
    self.IsDDActive = ko.observable();
    self.Reason = ko.observable();
    self.EntryDate = ko.observable();
    self.UpdationDate = ko.observable();
    self.RegistrationId = ko.observable();
    self.Applicant = ko.observable();
    self.DepartmentId = ko.observable();
    self.Department = ko.observable();
    self.DivisionId = ko.observable();
    self.Division = ko.observable();
    self.BankId = ko.observable();
    self.BankName = ko.observable();
    self.ReceiptNo = ko.observable();
    self.ReceiptDate = ko.observable();
    self.IsReceiptActive = ko.observable();
    self.BankCode = ko.observable();
    self.ReceiptMode = ko.observable();
    self.FinancialYearId = ko.observable();
    self.FinancialYear = ko.observable();
    self.StartDate = ko.observable();
    self.EndDate = ko.observable();
};
var DemandDraftVVM = function () {
    var self = this;
    self.ChallanVM = ko.observable(new PendingChallanPrototype());
    self.BankDropDownList = ko.observableArray([]);

    self.InitializeDemandDraftPage = function () {
        self.BindFinancialYearDropDownList();
        self.BindBankDropDownList();
        //self.BindBankAndBranchDropDownList();
    };

    self.BindFinancialYearDropDownList = function () {
        jQuery("#FinancialYearDropDownList").kendoDropDownList({
            "dataBound": self.FinancialYearDataBoundEvent,
            "change": self.SearchDemandDraftKendoGrid,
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
            self.ChallanVM().FinancialYear(FY.FYYearCode);
            jQuery("#FinancialYearDropDownList").data("kendoDropDownList").value(FY.FYYearCode);
        }
    };

    self.BindBankDropDownList = function () {
        jQuery("#BankDropDownList").kendoDropDownList({  
            "change": self.SearchDemandDraftKendoGrid,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetBankListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "BankName",
            "dataValueField": "BankId",
            "filter": "contains",
            "optionLabel": "--select--",
            "height": 290,
            "minLength": 3
        });
    };

    self.BindBankAndBranchDropDownList = function () {
        Common.Ajax('GET', '/Receipt/GetReceiptDetails', {}, 'json', BankBranchListSuccessResponse);
        function BankBranchListSuccessResponse(response) {
            ko.mapping.fromJS(response.BankNameListVM, {}, self.BankDropDownList);
            //ko.mapping.fromJS(response.BankBranchNameListVM, {}, self.BranchMasterDropDownList);
        }
    };

    self.SearchDemandDraftKendoGrid = function () {
        $('#ReceiptKendoGrid').data('kendoGrid').dataSource.read();
    };

    self.CancelButtonAction = function () {
        window.location.href = "/Receipt/Landing";
    };
};