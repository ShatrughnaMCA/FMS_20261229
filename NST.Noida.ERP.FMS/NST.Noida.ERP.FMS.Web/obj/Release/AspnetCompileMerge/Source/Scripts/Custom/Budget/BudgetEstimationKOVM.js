var EstimationPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.BudgetId = ko.observable();
    self.FinancialYear = ko.observable();
    self.DepartmentId = ko.observable();
    self.DivisionId = ko.observable();
    self.BudgetTypeId = ko.observable();
    self.WorkCodeId = ko.observable();
    self.LyProposedAmount = ko.observable();
    self.LyRevisedAmount = ko.observable();
    self.ProposedAmount = ko.observable();
    self.RevisedAmount = ko.observable();
    self.ApprovedAmount = ko.observable();
    self.IsActive = ko.observable(true);
    self.StatusId = ko.observable();
    self.ApproverId = ko.observable();
    self.ApprovalLevelId = ko.observable();
    self.ApprovalDate = ko.observable();
    self.IsBudgetClosed = ko.observable();
    self.ClosureDate = ko.observable();
    self.Description = ko.observable();
    self.Remarks = ko.observable();

    self.FinancialYearId = ko.observable();
    self.ExFinancialYear = ko.observable();
    self.WorkCode = ko.observable();
    self.WorkCodeDescription = ko.observable();
    self.Department = ko.observable();
    self.Division = ko.observable();
    self.BudgetType = ko.observable();
    self.Approver = ko.observable();
    self.ApprovalLevel = ko.observable();

    // budget balance and amount
    self.BudgetBalanceAmountSUM = ko.observable();
    self.BudgetAmountSUM = ko.observable();  
}

var WorkCodePrototype = function () {
    var self = this;
    self.WorkCodeId = ko.observable();
    self.WorkAccountCode = ko.observable();
    self.WorkCodeDescription = ko.observable();
    self.WorkDepartmentId = ko.observable();
}

var PrimaryBudgetAllocation = function () {
    var self = this;
    self.Id = ko.observable();
    self.BudgetCode = ko.observable();
    self.FinancialYearId = ko.observable();
    self.OpeningBalance = ko.observable();
}

var FinancialYearVM = function () {
    var self = this;
    self.Id = ko.observable();
    self.FYStartDate = ko.observable();
    self.FYEndDate = ko.observable();
    self.FYYearCode = ko.observable();
    self.FinancialYear = ko.computed(function () {
        if (self.FYYearCode() != undefined)
            return self.FYYearCode();
    }, self);
}

var WorkCodeBugetBalance = function () {
    var self = this;
    self.DepartmentId = ko.observable();
    self.WorkCodeId = ko.observable();
    self.WorkCode = ko.observable();
    self.BudgetAmount = ko.observable();
    self.BudgetConsumed = ko.observable();
    self.BudgetBalance = ko.observable();
}

var BudgetEstimationVVM = function () {
    var self = this;
    self.BudgetVM = ko.observable(new EstimationPrototype());

    self.BudgetEstimationList = ko.observableArray([]);

    self.ActivePage = ko.observable();

    self.InitializeManageEstimationPage = function () {
        self.ActivePage("ManageEstimation");
        self.BindFinancialYearDropDownList();
        self.BindDivisionDropDownList();
        self.BindBudgetTypeDropDownList();
        self.BindWorkCodeDropDownList();
    }

    self.InitializeEstimationPage = function () {
        self.ActivePage("Estimation");
        //self.BindFinancialYearDropDownList();
        self.BindCurrentFinancialYear();
        self.BindDivisionDropDownList();
        self.BindBudgetTypeDropDownList();
        self.BindWorkCodeDropDownList();
    }

    self.BindCurrentFinancialYear = function () {
        Common.Ajax('GET', '/Budget/GetFinancialYearList', {}, 'json', FinancialYearSuccessResponse);
        function FinancialYearSuccessResponse(response) {
            var fy = response.find(x => x.IsCurrentFinancialYear == true);

            self.BudgetVM().FinancialYear(fy.FYYearCode);
            self.BudgetVM().FinancialYearId(fy.Id);
            self.BudgetVM().BudgetId(fy.PrimaryBudgetId);
        }
    }

    self.FinancialYearDropDownListDataBoundEvent = function (e) {
        if (e.sender != undefined) {
            var FY = e.sender.dataSource._data.find(x => x.IsCurrentFinancialYear == true);

            self.BudgetVM().FinancialYear(FY.FinancialYear);
            $("#FinancialYearDropDownList").data("kendoDropDownList").value(FY.FinancialYear);
            
            if (self.ActivePage() == "ManageEstimation") {
                self.SearchBudgetEstimationDetail();
            }
        }
    }

    self.BindFinancialYearDropDownList = function () {
        jQuery("#FinancialYearDropDownList").kendoDropDownList({
            "change": self.FinancialYearDropDownListChangeEvent,
            "dataBound": self.FinancialYearDropDownListDataBoundEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetFinancialYearListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "FinancialYear",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "FinancialYear",
            "optionLabel": "--select--"
        });
    };

    self.FinancialYearDropDownListChangeEvent = function (e) {
        if (self.ActivePage() == "ManageEstimation") {
            self.SearchBudgetEstimationDetail();
        }
    };

    self.BindDivisionDropDownList = function () {
        jQuery("#DivisionDropDownList").kendoDropDownList({
            //"change": self.SearchCashVoucherMasterData,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetDivisionListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Division",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "DivisionId",
            "optionLabel": "--select--"//,
            //"cascade": self.WorkCodeCascadeEvent
        });
    };
    self.BindWorkCodeDropDownList = function () {
        jQuery("#WorkCodeDropDownList").kendoDropDownList({
            "change": self.WorkCodeDropDownListChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetWorkcodeListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "WorkCode",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "WorkCodeId",
            "optionLabel": "--select--",
            "cascadeFrom": "DivisionDropDownList",
            "cascadeFromField": "DivisionId",
        });
    };

    self.WorkCodeCascadeEvent = function (e) {
        jQuery("#WorkCodeDropDownList").data("kendoDropDownList").value('');
        jQuery("#WorkCodeDropDownList").data("kendoDropDownList").text('');
        self.BudgetVM().WorkCodeId("");
        self.BudgetVM().WorkCode("");
        self.BudgetVM().WorkCodeDescription("");
        var WC = jQuery("#WorkCodeDropDownList").data("kendoDropDownList");
        var _division = jQuery("#DivisionDropDownList").data("kendoDropDownList");
        var _budgettype = jQuery("#BudgetTypeDropDownList").data("kendoDropDownList");
        
        if (_division.value() && _budgettype.value()) { //check if parents have value
            WC.enable(true); //enable the widget
            WC.dataSource.filter([ //filter the dataSource
                { field: "WorkDepartmentId", operator: "eq", value: parseInt(_division.value()) },
                { field: "WorkCodeTypeId", operator: "eq", value: parseInt(_budgettype.value()) }
            ]);
        } else {
            self.BudgetVM().WorkCodeId("");
            self.BudgetVM().WorkCode("");
            self.BudgetVM().WorkCodeDescription("");
            WC.value(''); //clear the value
            WC.text(''); 
            WC.enable(false); //disable the widget
        }
    }

    self.WorkCodeDropDownListChangeEvent = function (e) {
        var id = e.sender._cascadedValue;
        var WC = e.sender.dataSource.data().find(x => x.WorkCodeId == id);
        if (WC != undefined) {
            self.BudgetVM().WorkCode(WC.WorkCodeId);
            self.BudgetVM().WorkCodeDescription(WC.WorkCodeDescription);
            self.BudgetVM().BudgetTypeId(WC.BudgetTypeId);
            self.BudgetVM().BudgetType(WC.BudgetType);
            self.BudgetVM().ExFinancialYear(WC.ExFinancialYear);
            self.BudgetVM().LyProposedAmount(WC.LastYearProposed);
            self.BudgetVM().LyRevisedAmount(WC.LastYearRevised);
        }
        else {
            self.BudgetVM().WorkCode('');
            self.BudgetVM().WorkCodeDescription('');
            self.BudgetVM().BudgetTypeId('');
            self.BudgetVM().BudgetType('');
            self.BudgetVM().ExFinancialYear('');
            self.BudgetVM().LyProposedAmount('');
            self.BudgetVM().LyRevisedAmount('');
        }
    }

    self.BindBudgetTypeDropDownList = function () {
        jQuery("#BudgetTypeDropDownList").kendoDropDownList({
            //"change": self.SearchCashVoucherMasterData,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetBudgetTypeMasterAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "BudgetTypeName",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "BudgetTypeId",
            "optionLabel": "--select--"//,
            //"cascade": self.WorkCodeCascadeEvent
        });
    };

    self.AddBudgetEstimationDetail = function () {
        if ($("#budget-container").validationEngine('validate', { validateNonVisibleFields: false })) {
            var _division = $("#DivisionDropDownList").data("kendoDropDownList").text();
            var _workcode = $("#WorkCodeDropDownList").data("kendoDropDownList").text();
            self.BudgetVM().Division(_division);
            self.BudgetVM().WorkCode(_workcode);

            var budget = new EstimationPrototype();
            ko.mapping.fromJS(self.BudgetVM(), {}, budget);

            self.BudgetEstimationList.push(budget);

            self.BudgetVM(new EstimationPrototype());
            $("#DivisionDropDownList").data("kendoDropDownList").text('');
            $("#WorkCodeDropDownList").data("kendoDropDownList").text('');
            self.BindCurrentFinancialYear();
        }
        
    }

    self.RemoveBudgetEstimationDetail = function (data) {
        self.BudgetEstimationList.remove(data);
    }


    self.SearchBudgetEstimationDetail = function () {
        if (self.ActivePage() == "ManageEstimation") {
            $('#BudgetEstimationKendoGrid').data('kendoGrid').dataSource.read();
        }
    }

    self.BackToManageEstimationPage = function () {
        window.location.href = "/Budget/ManageEstimation";
    }

    self.SaveBudgetEstimation = function () {
        if (self.VoucherDetailsList().length > 0) {
            var url = '/Budget/SaveBudgetEstimationDetail';
           
            var dataToPost = ko.toJSON(self.BudgetEstimationList);

            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveBudgetEstimationSuccessResponse);
        }
        else
            Common.DisplayError("Add an Budget Estimation First.");
    }

    self.SaveBudgetEstimationSuccessResponse = function (response) {
        if (response.StatusId == 1) {
            alertify.success("Data saved successfully.");
        }
        else {
            alertify.message("Provider failed to save data. try again.");
        }
    }
    
}