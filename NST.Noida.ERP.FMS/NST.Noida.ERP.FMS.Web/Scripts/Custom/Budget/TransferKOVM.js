var BudgetTransferPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.DivisionId = ko.observable();
    self.WorkCode = ko.observable();
    self.WorkCodeId = ko.observable();
    self.WorkCodeDescription = ko.observable();
    self.BudgetAmount = ko.observable();
    self.BalanceAmount = ko.observable();
    self.DebitAmount = ko.observable();
    self.CreditAmount = ko.observable();
    self.RevisedBudget = ko.observable();
    self.TransferDate = ko.observable();
    self.Narration = ko.observable();
    self.StatusId = ko.observable();
    self.IsActive = ko.observable();
    self.RequestorId = ko.observable();
    self.RequestDate = ko.observable();//
    self.RequestorNotes = ko.observable();
    self.Approver = ko.observable();
    self.ApproverId = ko.observable();
    self.ApprovalDate = ko.observable();//
    self.ApproverNotes = ko.observable();
    self.ReferenceNo = ko.observable();
    self.VoucherNumber = ko.observable();
    self.CreatedBy = ko.observable();
    self.CreatedOn = ko.observable();
    self.ModifiedBy = ko.observable();
    self.ModifiedDate = ko.observable();
    self.FinancialYearCode = ko.observable();

    self.TransferType = ko.observable("Debit");
    self.PrimaryBudgetId = ko.observable();
    self.FinancialYearId = ko.observable();
    self.Division = ko.observable();
};

var BudgetTransfer = function () {
    var self = this;
    self.WorkCodeBudget = ko.observable(new BudgetTransferPrototype());

    self.WorkCodeGrid = ko.observableArray([]);

    self.TransferAmount = ko.observable();

    self.CurrentFinancialYear = ko.observable();
    self.IsCurrentFinancialYear = ko.observable(true);

    self.ActivePage = ko.observable("Transfer");

    self.BudgetTransferApproverList = ko.observableArray(
        [
            { Approver: "AO", ApproverCode: "AO" },
            { Approver: "CFAO", ApproverCode: "CFAO" },
            { Approver: "FC", ApproverCode: "FC" },
            { Approver: "ACEO", ApproverCode: "ACEO" },
            { Approver: "CEO", ApproverCode: "CEO" }
        ]
    );

    self.InitializeBasicData = function () {
        self.ActivePage("Transfer2");
        self.BindFinancialYearList();
        self.BindSouceWorkCodeComboBox();
        self.BindDivisionDropDownList();

        //self.SearchTransferedBudget();

        //jQuery("#RequestDate").kendoDatePicker({
        //    "format": "d-MMM-yyyy",
        //    "min": new Date(1900, 0, 1, 0, 0, 0, 0),
        //    "max": new Date(2099, 11, 31, 0, 0, 0, 0)
        //});
        //jQuery("#ApprovalDate").kendoDatePicker({
        //    "format": "d-MMM-yyyy",
        //    "min": new Date(1900, 0, 1, 0, 0, 0, 0),
        //    "max": new Date(2099, 11, 31, 0, 0, 0, 0)
        //});
    };

    self.InitializeManageTransferPage = function () {
        self.ActivePage("ManageTransfer");
        self.BindFinancialYearList();
        self.BindSouceWorkCodeComboBox();
        self.BindDivisionDropDownList();
        self.BindReferenceNoComboBox();
        //self.SearchTransferedBudget();
    };

    self.InitializeTransferPage = function () {
        self.ActivePage("Transfer");
        //self.BindFinancialYearList();
        self.BindCurrentFinancialYear();
        self.BindDivisionDropDownList();
        self.BindSouceWorkCodeComboBox();
    };

    self.BindCurrentFinancialYear = function () {
        $.get("/Common/GetFinancialYearListAsDataSource", function (data, status) {
            var _FY = data.Data.find(x => x.IsCurrentFinancialYear == true);
            //var currentFY = data.Data.find(x => x.IsCurrentFinancialYear == true).FYYearCode;
            //var fyIndex = data.Data.findIndex(x => x.IsCurrentFinancialYear == true);
            self.CurrentFinancialYear(_FY.FYYearCode);
            self.WorkCodeBudget().FinancialYearCode(_FY.FYYearCode);
            self.WorkCodeBudget().PrimaryBudgetId(_FY.PrimaryBudgetId);
            //self.IsCurrentFinancialYear(_FY.IsCurrentFinancialYear);
        });
    };

    self.BindFinancialYearList = function () {
        jQuery("#DDLFinancialYearList").kendoDropDownList({
            "change": self.FinancialYearChangeEvent,
            "dataBound": self.FinancialYearDataBoundEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetFinanialYearListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "FYYearCode",
            "dataValueField": "FYYearCode",
            "filter": "contains",
            "optionLabel": "--select--",
            "height": 290,
            "minLength": 3,
            "index": 3
        });
    };

    self.FinancialYearDataBoundEvent = function (e) {
        var fy = e.sender.dataSource.data().find(x => x.IsCurrentFinancialYear == true);
        if (fy != null && fy != undefined) {
            self.WorkCodeBudget().FinancialYearId(fy.FinancialYearId);
            self.WorkCodeBudget().FinancialYearCode(fy.FYYearCode);
            self.WorkCodeBudget().PrimaryBudgetId(fy.PrimaryBudgetId);
            self.IsCurrentFinancialYear(fy.IsCurrentFinancialYear);
            $("#DDLFinancialYearList").data("kendoDropDownList").value(fy.FYYearCode);
            //$("#DDLFinancialYearList").data("kendoDropDownList").text(FY.FYYearCode);
        }
        if (self.ActivePage() == "ManageTransfer") {
            self.SearchTransferedBudget();
        }
    };

    self.FinancialYearChangeEvent = function (e) {
        var fy = e.sender.dataSource.data().find(x => x.FYYearCode == e.sender._cascadedValue);
        self.WorkCodeBudget().FinancialYearId(fy.Id);
        self.WorkCodeBudget().FinancialYearCode(fy.FYYearCode);
        self.WorkCodeBudget().PrimaryBudgetId(fy.PrimaryBudgetId);
        self.IsCurrentFinancialYear(fy.IsCurrentFinancialYear);

        jQuery("#WorkCodeDropDownList").data("kendoComboBox").dataSource.read();

        if (self.ActivePage() == "ManageTransfer") {
            self.SearchTransferedBudget();
        }
    };

    

    self.BindDivisionDropDownList = function () {
        jQuery("#DivisionDropDownList").kendoDropDownList({
            //"select": self.SearchTransferedBudget,
            "change": self.DivisionDropDownListChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Report/GetDepartmentsDivisionAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Division",
            "dataValueField": "DivisionId",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "optionLabel": "--select--"
        });
    };

    self.DivisionDropDownListChangeEvent = function (e) {
        //if (self.ActivePage() == "Transfer") {
        //    var _divisionId = e.sender._cascadedValue;
        //    self.WorkCodeBudget().DivisionId(_divisionId);
        //    self.BindSouceWorkCodeComboBox();
        //}

        var _WCDDL = jQuery("#WorkCodeDropDownList").data("kendoDropDownList");
        const _FinancialYear = self.WorkCodeBudget().FinancialYearCode();
        const _BudgetId = self.WorkCodeBudget().PrimaryBudgetId();
        const _DivisionId = self.WorkCodeBudget().DivisionId();
        if (_DivisionId && _FinancialYear) {
            _WCDDL.enable(true);
            _WCDDL.value("");
            _WCDDL.dataSource.filter({
                logic: "and",
                filters: [
                    { field: "DivisionId", operator: "eq", value: Number(_DivisionId) },
                    { field: "FinancialYear", operator: "eq", value: _FinancialYear }
                ]
            });
        } else {
            _WCDDL.value("");
            _WCDDL.enable(false);
            _WCDDL.dataSource.filter([]);
        }

         if (self.ActivePage() == "ManageTransfer") {
            //var _divisionId = e.sender._cascadedValue;
            //self.WorkCodeBudget().DivisionId(_divisionId);
             self.SearchTransferedBudget();
        }
    };

    self.FilterPrimaryBudgetId = function () {
        return {
            FinancialYear: self.WorkCodeBudget().FinancialYearCode(),
            BudgetId: self.WorkCodeBudget().PrimaryBudgetId(),
            DivisionId: self.WorkCodeBudget().DivisionId()
        };
    };

    self.BindSouceWorkCodeComboBox = function () {
        jQuery("#WorkCodeDropDownList").kendoDropDownList({
            "change": self.WorkCodeChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                //"transport": { "read": { "url": "/Budget/GetBudgetAllocatedWorkCodeListAsDataSource", "data": self.FilterPrimaryBudgetId } },
                "transport": { "read": { "url": "/Budget/GetBudgetAllocatedWorkCodeListAsDataSource"} },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "WorkCode",
            "dataValueField": "Id",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "optionLabel": "--select--"//,
            //"cascadeFrom": self.WorkCodeCascadeEvent
            //"cascadeFrom": "DivisionDropDownList",
            //"cascadeFromField": "BudgetId"
        });
    };

    self.WorkCodeChangeEvent = function (e) {
        const _workcodeId = e.sender._cascadedValue;
        if (_workcodeId != "" && _workcodeId != undefined != _workcodeId != null) {
            Common.Ajax('GET', '/Budget/GetWorkCodeBudgetInformationById', { workcode: parseInt(_workcodeId) }, 'json', self.WorkCodeBudgetSuccessResponse);
        }
        else {
            //to do
        }
    };

    self.WorkCodeCascadeEvent = function (e) {
        var _WCDDL = jQuery("#WorkCodeDropDownList").data("kendoDropDownList");

        const FinancialYear = self.WorkCodeBudget().FinancialYearCode();
        const BudgetId = self.WorkCodeBudget().PrimaryBudgetId();
        const DivisionId = self.WorkCodeBudget().DivisionId();

        const regionVal = DivisionId.value();
        const categoryVal = FinancialYear.value();

        if (regionVal && categoryVal) {
            _WCDDL.enable(true);
            _WCDDL.value("");
            _WCDDL.dataSource.filter({
                logic: "and",
                filters: [
                    { field: "DivisionId", operator: "eq", value: Number(regionVal) },
                    { field: "FinancialYear", operator: "eq", value: Number(categoryVal) }
                ]
            });
        } else {
            _WCDDL.value("");
            _WCDDL.enable(false);
            _WCDDL.dataSource.filter([]);
        }
    };

    self.BindReferenceNoComboBox = function () {
        jQuery("#ReferenceNoComboBox").kendoComboBox({
            "change": self.ReadTransferedBudget,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetTransferedBudgetReferenceNoAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text",
            //"filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "Value",
            "placeholder": "--select Ref No--"
        });
    };


    //self.WorkCodeBudget().WorkCodeId.subscribe(function (newValue) {
    //    //e.preventDefault();
    //    if (isNaN(newValue) == false && newValue != "") {
    //        var swc = $("#WorkCodeComboBoxList").data("kendoComboBox").dataSource._data.find(x => x.Id == newValue);

    //        //self.WorkCodeBudget().WorkCode(swc.WorkCode);
    //        //self.WorkCodeBudget().WorkCodeDescription(swc.WorkCodeDescription);
    //        Common.Ajax('GET', '/Budget/GetWorkCodeBudgetInformationById', { workcode: parseInt(newValue) }, 'json', self.WorkCodeBudgetSuccessResponse);
    //        //Common.Ajax('GET', '/Budget/GetAllBudgetDetailsByWorkCode', { workcode: parseInt(newValue) }, 'json', WorkCodeSourceSuccessHandler);
    //        //function WorkCodeSourceSuccessHandler(response) {
    //        //    _transfer.WorkCodeBudget()
    //        //        .BalanceAmount(response.WorkCodeBudgetBalance)
    //        //        .BudgetAmount(response.WorkCodeBudgetAmount);
    //        //}
    //    }
    //    else {
    //        _transfer.WorkCodeBudget()
    //            .BudgetAmount('')
    //            .BalanceAmount('')
    //            .WorkCode('')
    //            .WorkCodeDescription('');

    //        _transfer.TransferAmount('');
    //    }
    //});

    self.WorkCodeBudgetSuccessResponse = function (response) {
        _transfer.WorkCodeBudget()
            .BalanceAmount(response.EstimatedBudgetBalance)
            .BudgetAmount(response.RevisedBudget)
            .WorkCode(response.WorkCode)
            .WorkCodeDescription(response.WorkCodeDescription);
    };

    self.Back = function () {
        window.location.href = '/Budget/Index';
    };

    self.WorkCodeBudget().Narration = ko.computed(function () {
        var narration = "";
        var sum = self.TransferAmount();
        var approver = self.WorkCodeBudget().Approver();
        var approvaldate = self.WorkCodeBudget().ApprovalDate();
        var refno = self.WorkCodeBudget().ReferenceNo();
        if (sum != undefined && sum != "") {
            narration = "Transfer of Rs. " + sum + "(Lakhs)";
        }
        if (approver != undefined && approver != "") {
            narration = narration + " approved by " + approver;
        }
        if (approvaldate != undefined && approvaldate != "") {
            narration = narration + " on " + approvaldate;
        }
        if (refno != undefined && refno != "") {
            narration = narration + " with reference/letter no." + refno;
        }
        return narration;
    }, this);

    self.AddWorkCodeTranferedBudget = function () {
        var flag = true;
        if ($("#BudgetTrasfer").validationEngine('validate', { validateNonVisibleFields: false })) {
            if (self.WorkCodeBudget().DivisionId() == "" || self.WorkCodeBudget().DivisionId() == undefined) {
                alertify.error("Please select Division");
                return flag = false;
            }
            else if (self.WorkCodeBudget().WorkCodeId() == "" || self.WorkCodeBudget().WorkCodeId() == undefined) {
                alertify.error("Please select Source Work Code");
                return flag = false;
            }
            else if (self.TransferAmount() == "" || self.TransferAmount() == undefined) {
                alertify.error("Please enter transferable amount");
                return flag = false;
            }
            //else if (self.TransferAmount() > self.WorkCodeBudget().BalanceAmount()) {
            //    alertify.error("Transferable amount is greater than Balance amount");
            //    return flag = false;
            //}

            //var sum;
            if (self.TransferAmount() > 0) {
                var sum = parseFloat(self.TransferAmount());
                if (self.WorkCodeBudget().TransferType() == "Debit") {
                    if (parseFloat(self.WorkCodeBudget().BalanceAmount()) < parseFloat(self.TransferAmount()) * 100000) {
                        flag = false;
                        return alertify.alert('Budget Warning!', 'Debit Amount is greater than Budget Balance!');
                        //return Common.DisplayError("Amount can't be transfered greater than Source Budget Amount.");
                    }
                }
                
                if (self.WorkCodeGrid() != undefined && self.WorkCodeGrid() != null) {
                    $.each(self.WorkCodeGrid(), function (index, item) {
                        if (item.WorkCodeId() == self.WorkCodeBudget().WorkCodeId()) {
                            Common.DisplayError("This WorkCode already added.");
                            return flag = false;
                        }
                    });
                }
            }

            if (flag) {

                var wcdata = new BudgetTransferPrototype();
                ko.mapping.fromJS(self.WorkCodeBudget(), {}, wcdata);

                if (wcdata.TransferType() == "Debit") {
                    wcdata.DebitAmount(self.TransferAmount());
                }
                else {
                    wcdata.CreditAmount(self.TransferAmount());
                }

                self.WorkCodeGrid.push(wcdata);

                self.WorkCodeBudget().WorkCodeId('')
                    .BudgetAmount('')
                    .BalanceAmount('')
                    .DebitAmount('')
                    .CreditAmount('')
                    .ApproverNotes('')
                    .WorkCode('')
                    .WorkCodeDescription('')
                    .ReferenceNo('');
                $('#RequestDate').data("kendoDatePicker").value('');
                $('#ApprovalDate').data("kendoDatePicker").value('');
                $('#BudgetApprover').data("kendoComboBox").value('');
                self.WorkCodeBudget().ApprovalDate('');
                self.WorkCodeBudget().Approver('');

                $('#WorkCodeDropDownList').data("kendoDropDownList").value('');
                $('#WorkCodeDropDownList').data("kendoDropDownList").text('');
                self.TransferAmount('');
            }
        }

    };

    self.RemoveWorkCode = function (data) {
        self.WorkCodeGrid.remove(function (item) { return (item.WorkCodeId() == data.WorkCodeId()); });
    };

    self.SaveTransferedBudget = function () {
        if (self.WorkCodeGrid() != undefined && self.WorkCodeGrid() != null && self.WorkCodeGrid().length > 0) {
            dataToPost = ko.toJSON(self.WorkCodeGrid());
            Common.Ajax('POST', '/Budget/SaveTransferBudgetDetails', dataToPost, 'application/json; charset=utf-8', self.BudgetTransferSuccessResponse);
            //function BudgetTransferSuccessResponse(response) {
            //    if (response.Status == 'SUCCESS') {
            //        Common.DisplaySuccess("Budget transferred successfully.");
            //        setTimeout(null, 1000);
            //        window.location.href = "/Budget/Transfer";
            //    }
            //    else {
            //        Common.DisplayError(response.Message);
            //    }
            //}
        } else {
            Common.DisplayError("Please add workcode budget to transfer.");
        }
    };

    self.BudgetTransferSuccessResponse = function (response) {
        if (response.Status == 'SUCCESS') {
            Common.DisplaySuccess("Budget transferred successfully.");
            //setTimeout(null, 1000);
            window.location.href = "/Budget/Transfer";
        }
        else {
            Common.DisplayError(response.Message);
        }
    };

    self.ReadTransferedBudget = function () {
        jQuery("#TransferedBudget").data("kendoGrid").dataSource.read();
    };

    self.FilterSearchParameter = function () {
        return ko.toJS(self.WorkCodeBudget);
    };

    self.SearchTransferedBudget = function () {
        //var dataToSend = self.WorkCodeBudget();
        jQuery("#TransferedBudget").kendoGrid({
            //"dataBound": self.AutoFitColumnDataBoundEvent,
            "columns": [
                { "title": "Id", "field": "Id", "hidden": true, "encoded": true, "headerAttributes": { "data-field": "Id", "data-title": "Id" } },
                { "title": "Workcode", "field": "WorkCodeName", "encoded": true, width: "110px", "headerAttributes": { "data-field": "WorkCodeName", "data-title": "Source" } },
                { "title": "Description", "field": "WorkCodeDescription", "encoded": true, width: "400px", "headerAttributes": { "data-field": "WorkCodeDescription", "data-title": "Source" } },
                { "title": "Transfer Date", "field": "TransferDate", "encoded": true, width: "120px", "headerAttributes": { "data-field": "TransferDate", "data-title": "TransferDate" }, "format": "{0: dd-MMM-yyyy}" },
                { "title": "Debit", "field": "DebitAmount", "encoded": true, width: "100px", culture: "en-IN", format: "{0:##,###}", "headerAttributes": { "data-field": "DebitAmount", "data-title": "TransferAmount" }, "attributes": { "class": "text-right" } },
                { "title": "Credit", "field": "CreditAmount", "encoded": true, width: "100px", culture: "en-IN", format: "{0:##,###}", "headerAttributes": { "data-field": "CreditAmount", "data-title": "TransferAmount" }, "attributes": { "class": "text-right" } },
                { "title": "Financial Year", "field": "FinancialYearCode", "encoded": true, width: "110px", "headerAttributes": { "data-field": "FinancialYearCode", "data-title": "FYYearCode" } },
                { "title": "Ref No", "field": "ReferenceNo", "encoded": true, width: "80px", "attributes": { "class": "text-right" } }
            ],
            "pageable": { "input": true, "buttonCount": 5, pageSizes: [10, 50, 100] }, resizable: true,
            "sortable": true, "filterable": true, "scrollable": true, //groupable: true,
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetTransferedBudgetAsDataSource", "data": self.FilterSearchParameter } },
                "pageSize": 10, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                //"sort": [{ "field": "Id", "dir": "desc" }],
                "schema": {
                    "data": "Data",
                    "total": "Total",
                    "model": {
                        "fields": {
                            "Id": { "type": "number" },
                            "WorkCodeName": { "type": "string", "defaultValue": null },
                            "WorkCodeDescription": { "type": "string", "defaultValue": null },
                            "BudgetAmount": { "type": "number" },
                            "BalanceAmount": { "type": "number" },
                            "DebitAmount": { "type": "number" },
                            "CreditAmount": { "type": "number" },
                            "RevisedBudget": { "type": "number" },
                            "FinancialYearCode": { "type": "string" },
                            "TransferDate": { "type": "date" }
                        }
                    }
                }
            }
        });
    };
}