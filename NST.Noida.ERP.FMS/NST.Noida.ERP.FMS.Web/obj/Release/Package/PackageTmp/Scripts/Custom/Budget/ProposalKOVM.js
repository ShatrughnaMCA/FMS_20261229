var BudgetMasterPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.FinancialYear = ko.observable();
    self.BudgetId = ko.observable();
    self.BudgetTypeId = ko.observable();
    self.BudgetType = ko.observable();
    self.DepartmentId = ko.observable();
    self.Department = ko.observable();
    self.DivisionId = ko.observable();
    self.Division = ko.observable();
    self.WorkCodeId = ko.observable();
    self.WorkCode = ko.observable();
    self.WorkCodeDescription = ko.observable();
    self.AccountCode = ko.observable();
    self.AccountLedgerId = ko.observable();
    self.AccountLedger = ko.observable();
    self.LedgerId = ko.observable();
    self.LedgerName = ko.observable();    
    
    self.SecondLastYearProposed = ko.observable();
    self.SecondLastYearRevised = ko.observable();
    self.SecondLastYearExpense = ko.observable();
    self.LastYearProposed = ko.observable();
    self.LastYearRevised = ko.observable();
    self.LastYearExpense = ko.observable();
    self.CurrentYearProposed = ko.observable();
    self.CurrentYearRevised = ko.observable();
    self.CurrentYearExpense = ko.observable();
    self.NextYearProposed = ko.observable();

    self.Description = ko.observable();
    self.Remarks = ko.observable();
    self.IsActive = ko.observable();
    self.StatusId = ko.observable();

    self.ReferenceNo = ko.observable();
    self.FinancialYearId = ko.observable();
}

var BudgetMasterVVM = function () {
    var self = this;
    self.BudgetVM = ko.observable(new BudgetMasterPrototype());

    self.ActivePage = ko.observable();
    
    //Initialize data
    self.InitializeBasicData = function () {
        //self.BindDepartmentDropDown();
        self.BindAccountTypeDropDown();
        //self.BindAccountCategoryDropDown();
        self.BindWorkCodeDropDown();
        //self.BindLedgerDropDown();

        $('#AccountHeadDropDown').kendoDropDownList();
        $('#PrimaryAccountDropDown').kendoDropDownList();
        $('#IntermediateAccountDropDown').kendoDropDownList();
        $('#DivisionalAccountDropDown').kendoDropDownList();
        $('#SourceAccountDropDown').kendoDropDownList();

        self.BindAccountHeadDropDown();
        self.BindPrimaryAccountDropDown();
        self.BindIntermediateAccountDropDown();
        self.BindDivisionalAccountDropDown();
        self.BindSourceAccountDropDown();

    }

    self.InitializeManageProposalPage = function () {
        self.ActivePage("ManageProposal");
        self.BindFinancialYearDropDownList();
        self.BindDivisionDropDownList();
        self.BindBudgetTypeDropDownList();
        //self.BindWorkCodeDropDownList();
    }

    self.InitializeProposalPage = function () {
        self.ActivePage("Proposal");
        self.BindFinancialYearDropDownList();
        //self.BindDepartmentDropDownList();
        self.BindDivisionDropDownList();
        self.BindBudgetTypeDropDownList();
        self.BindWorkCodeDropDownList();

    }

    self.BindFinancialYearDropDownList = function () {
        jQuery("#FinancialYearDropDownList").kendoDropDownList({
            "change": self.ReadBudgetMasterKendoGrid,
            "dataBound": self.FinancialYearDropDownListDataBoundEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetFinancialYearListAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "FinancialYear",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "FinancialYear",
            "optionLabel": "--select--"
        });
    }

    self.FinancialYearDropDownListDataBoundEvent = function (e) {
        var FY = e.sender.dataSource.data().find(x => x.IsCurrentFinancialYear == true);
        if (FY != undefined) {
            self.BudgetVM().FinancialYear(FY.FinancialYear);
            jQuery("#FinancialYearDropDownList").data("kendoDropDownList").value(FY.FinancialYear);
            self.BudgetVM().BudgetId(FY.BudgetId);
        }
    }

    self.BindDepartmentDropDownList = function () {
        jQuery("#DepartmentDropDownList").kendoDropDownList({
            //"change": self.SearchBudgetAllocations,
            //"dataBound": self.FinancialYearDropDownListDataBoundEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetDepartmentListAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Department",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "DepartmentId",
            "optionLabel": "--select--"
        });
    }

    self.BindDivisionDropDownList = function () {
        jQuery("#DivisionDropDownList").kendoDropDownList({
            "change": self.ReadBudgetMasterKendoGrid,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetDivisionListAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Division",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "DivisionId",
            "optionLabel": "--select--"
        });
    }

    self.BindBudgetTypeDropDownList = function () {
        jQuery("#BudgetTypeDropDownList").kendoDropDownList({
            "change": self.ReadBudgetMasterKendoGrid,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetBudgetTypeMasterAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "BudgetTypeName",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "BudgetTypeId",
            "optionLabel": "--select--"
        });
    }

    self.BindWorkCodeDropDownList = function () {
        jQuery("#WorkCodeDropDownList").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetWorkCodeListAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "WorkCode",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "WorkCodeId",
            "optionLabel": "--select--"
        });
    }
    
    //self.BudgetVM().FinancialYear.subscribe(function (item) {
    //    $('#BudgetGridData').data("kendoGrid").dataSource.read();
    //});

    self.BindDepartmentDropDown = function () {
        Common.Ajax('GET', '/Payment/GetDepartmentDropDown', {}, 'json', DepartmentBindingSuccessHandler);
        function DepartmentBindingSuccessHandler(response) {
            ko.mapping.fromJS(response, {}, self.DropDownDepartmentList);
        }
    }

    self.BindAccountTypeDropDown = function () {
        jQuery("#AccountTypeDropDown").kendoDropDownList({
            //"select": self.ContractBondSelectEvent,
            //"dataBound": onDataBound,
            //"filtering": OnFiltering,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                //"transport": { "read": { "url": "/Payment/GetDropDownProjectByIdAsDataSource", "data": self.FilterContractBond } },
                "transport": { "read": { "url": "/Budget/GetAccountTypeListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "AccountCategoryDescription",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "AccountCategoryId",
            "optionLabel": "--Select Account--"
        });
    };

    //self.BudgetVM().AccountTypeId.subscribe(function (item) {
    //    //jQuery("#AccountHeadDropDown").data("kendoDropDownList").dataSource.read();
    //    //self.BindAccountHeadDropDown();
    //    $('#BudgetGridData').data("kendoGrid").dataSource.read();
    //});

    self.BindAccountHeadDropDown = function () {
        jQuery("#AccountHeadDropDown").kendoDropDownList({
            "select": self.AccountHeadDropDownSelectEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetBudgetAccountHeadAsDataSource", "data": self.FilterAccountHead } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "AccountHead",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "AccountHeadId",
            "optionLabel": "--Select Account--",
            "cascadeFrom": "AccountTypeDropDown",
            "cascadeFromField": "AccountTypeRefId"
        });
    };

    self.FilterAccountHead = function () {
        return {
            AccountTypeRefId: self.BudgetVM().AccountTypeId()
        }
    }

    self.AccountHeadDropDownSelectEvent = function (e) {
        if (e.dataItem.AccountHeadId != undefined && e.dataItem.AccountHeadId != "" && e.dataItem.AccountHeadId != null) {
            self.BudgetVM().AccountCode(e.dataItem.AccountLedgerCode);
            self.BudgetVM().Description(e.dataItem.Description);
        }
    }

    self.BindPrimaryAccountDropDown = function () {
        jQuery("#PrimaryAccountDropDown").kendoDropDownList({
            "select": self.PrimaryAccountDropDownSelectEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetPrimaryBudgetAccountAsDataSource", "data": self.FilterPrimaryAccount } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "AccountHead",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "AccountHeadId",
            "optionLabel": "--Select Account--",
            "cascadeFrom": "AccountHeadDropDown",
            "cascadeFromField": "PrimaryAccountId"
        });
    };

    self.FilterPrimaryAccount = function () {
        return {
            AccountTypeRefId: self.BudgetVM().AccountTypeId(),
            AccountHeadId: self.BudgetVM().AccountHeadId()
        }
    }

    self.PrimaryAccountDropDownSelectEvent = function (e) {
        if (e.dataItem.AccountHeadId != undefined && e.dataItem.AccountHeadId != "" && e.dataItem.AccountHeadId != null) {
            self.BudgetVM().AccountCode(e.dataItem.AccountLedgerCode);
            self.BudgetVM().Description(e.dataItem.Description);
        }
    }

    self.BindIntermediateAccountDropDown = function () {
        jQuery("#IntermediateAccountDropDown").kendoDropDownList({
            "select": self.IntermediateAccountDropDownSelectEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetIntermediateBudgetAccountAsDataSource", "data": self.FilterIntermediateAccount } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "AccountHead",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "AccountHeadId",
            "optionLabel": "--Select Account--",
            "cascadeFrom": "PrimaryAccountDropDown",
            "cascadeFromField": "IntermediateAccountId"
        });
    };

    self.FilterIntermediateAccount = function () {
        return {
            AccountTypeRefId: self.BudgetVM().AccountTypeId(),
            AccountHeadId: self.BudgetVM().AccountHeadId(),
            PrimaryAccountId: self.BudgetVM().PrimaryAccountId()
        }
    }

    self.IntermediateAccountDropDownSelectEvent = function (e) {
        if (e.dataItem.AccountHeadId != undefined && e.dataItem.AccountHeadId != "" && e.dataItem.AccountHeadId != null) {
            self.BudgetVM().AccountCode(e.dataItem.AccountLedgerCode);
            self.BudgetVM().Description(e.dataItem.Description);
        }
    }

    self.BindDivisionalAccountDropDown = function () {
        jQuery("#DivisionalAccountDropDown").kendoDropDownList({
            "select": self.DivisionalAccountDropDownSelectEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetDivisionalBudgetAccountAsDataSource", "data": self.FilterDivisionalAccount } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "AccountHead",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "AccountHeadId",
            "optionLabel": "--Select Account--",
            "cascadeFrom": "IntermediateAccountDropDown",
            "cascadeFromField": "DivisionalAccountId"
        });
    };

    self.DivisionalAccountDropDownSelectEvent = function (e) {
        if (e.dataItem.AccountHeadId != undefined && e.dataItem.AccountHeadId != "" && e.dataItem.AccountHeadId != null) {
            self.BudgetVM().AccountCode(e.dataItem.AccountLedgerCode);
            self.BudgetVM().Description(e.dataItem.Description);
        }
    }

    self.FilterDivisionalAccount = function () {
        return {
            AccountTypeRefId: self.BudgetVM().AccountTypeId(),
            AccountHeadId: self.BudgetVM().AccountHeadId(),
            PrimaryAccountId: self.BudgetVM().PrimaryAccountId(),
            IntermediateAccountId: self.BudgetVM().IntermediateAccountId()
        }
    }

    self.BindSourceAccountDropDown = function () {
        jQuery("#SourceAccountDropDown").kendoDropDownList({
            "select": self.SourceAccountDropDownSelectEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetSourceBudgetAccountAsDataSource", "data": self.FilterSourceAccount } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "AccountHead",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "AccountHeadId",
            "optionLabel": "--Select Account--",
            "cascadeFrom": "DivisionalAccountDropDown",
            "cascadeFromField": "SourceAccountId"
        });
    };

    self.FilterSourceAccount = function () {
        return {
            AccountTypeRefId: self.BudgetVM().AccountTypeId(),
            AccountHeadId: self.BudgetVM().AccountHeadId(),
            PrimaryAccountId: self.BudgetVM().PrimaryAccountId(),
            IntermediateAccountId: self.BudgetVM().IntermediateAccountId(),
            DivisionalAccountId: self.BudgetVM().DivisionalAccountId()
        }
    }

    self.SourceAccountDropDownSelectEvent = function (e) {
        if (e.dataItem.AccountHeadId != undefined && e.dataItem.AccountHeadId != "" && e.dataItem.AccountHeadId != null) {
            self.BudgetVM().AccountCode(e.dataItem.AccountLedgerCode);
            self.BudgetVM().Description(e.dataItem.Description);
        }
    }

    self.BindWorkCodeDropDown = function () {
        jQuery("#WorkCodeDropDown").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetWorkCodeListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "WorkCode",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "WorkId",
            "optionLabel": "--Select Work Code--"
        });
    };
    

    self.LastYearReceiptChangeEvent = function (e) {
        //alert(e.sender._value);
        self.BudgetVM().LastYearActualReceipt(e.sender._value);
        jQuery("#LastYearActualReceipt").data("kendoNumericTextBox").value(e.sender._value);
    }
    self.LastYearExpenseChangeEvent = function (e) {
        self.BudgetVM().LastYearActualExpense(e.sender._value);
        jQuery("#LastYearActualExpense").data("kendoNumericTextBox").value(e.sender._value);
    }

    self.SaveBudgetMaster = function () {
        if ($("#budget-container").validationEngine('validate', { validateNonVisibleFields: false })) {
            if (self.BudgetVM().FinancialYear() == undefined || self.BudgetVM().FinancialYear() == "" || self.BudgetVM().FinancialYear() == null) {
                alertify.error("Please select Financial Year");
                return false;
            }

            $.ajax({
                url: '/Budget/SaveBudgetMasterData',
                data: ko.toJSON(self.BudgetVM()),
                type: "POST",
                dataType: "json",
                contentType: "application/json; charset=utf-8",
                success: function (result) {
                    if (result.ReturnType == 'SUCCESS') {
                        self.ClearInputFields();
                        //alertify.alert("Proposed Budget", "Data saved successfully.");
                        alertify.success("Data saved successfully.");
                        self.ReadBudgetMasterKendoGrid();
                    }
                },
                error: function (xhr, ajaxOptions, thrownError) {
                    alert(thrownError + 'xhr error -- ' + xhr.status);
                }
            });
        }
        else {
            $("#budget-container").validationEngine({});
        }
    }

    self.ClearInputFields = function () {
        if (self.ActivePage() == "Proposal") {
            self.BudgetVM(new BudgetMasterPrototype());
            jQuery("#FinancialYearDropDownList").data("kendoDropDownList").value('');
            jQuery("#DivisionDropDownList").data("kendoDropDownList").value('');
            jQuery("#BudgetTypeDropDownList").data("kendoDropDownList").value('');
            jQuery("#WorkCodeDropDownList").data("kendoDropDownList").value('');

            self.BindFinancialYearDropDownList();
        }
        

        jQuery("#SecondLastYearProposal").data("kendoNumericTextBox").value("");
        jQuery("#SecondLastYearRevised").data("kendoNumericTextBox").value("");
        jQuery("#SecondLastYearExpense").data("kendoNumericTextBox").value("");
        jQuery("#LastYearProposal").data("kendoNumericTextBox").value("");
        jQuery("#LastYearRevised").data("kendoNumericTextBox").value("");
        jQuery("#LastYearExpense").data("kendoNumericTextBox").value("");
        jQuery("#CurrentYearProposed").data("kendoNumericTextBox").value("");
        jQuery("#CurrentYearRevised").data("kendoNumericTextBox").value("");
        jQuery("#CurrentYearExpense").data("kendoNumericTextBox").value("");
        jQuery("#NextYearProposed").data("kendoNumericTextBox").value("");
    }

    self.ReadBudgetMasterKendoGrid = function () {
        if (self.ActivePage() == "Proposal") {
            $('#BudgetGridData').data("kendoGrid").dataSource.read();
        }
        if (self.ActivePage() == "ManageProposal") {
            $('#BudgetGridData').data("kendoGrid").dataSource.read();
        }
    }

}


