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
    self.BudgetVM = ko.observable(new BudgetTransferPrototype());

    self.WorkCodeBudgetList = ko.observableArray([]);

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
    
    self.InitializeTransferPage = function () {
        self.ActivePage("Transfer");
        self.BindCurrentFinancialYear();
        self.BindFinancialYearDropDownList();
        self.BindDivisionDropDownList();
        self.BindSouceWorkCodeComboBox();
    };

    self.BindCurrentFinancialYear = function () {
        $.get("/Common/GetFinancialYearListAsDataSource", function (data, status) {
            var _FY = data.Data.find(x => x.IsCurrentFinancialYear == true);
            //var currentFY = data.Data.find(x => x.IsCurrentFinancialYear == true).FYYearCode;
            //var fyIndex = data.Data.findIndex(x => x.IsCurrentFinancialYear == true);
            self.CurrentFinancialYear(_FY.FYYearCode);
            self.BudgetVM().FinancialYearCode(_FY.FYYearCode);
            self.BudgetVM().PrimaryBudgetId(_FY.PrimaryBudgetId);
            self.IsCurrentFinancialYear(_FY.IsCurrentFinancialYear);
            $("#FinancialYearDropDownList").data("kendoDropDownList").value(_FY.FYYearCode);
        });
    };

    self.BindFinancialYearDropDownList = function () {
        jQuery("#FinancialYearDropDownList").kendoDropDownList({
            "change": self.FinancialYearChangeEvent,
            //"dataBound": self.FinancialYearDataBoundEvent,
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
            self.BudgetVM().FinancialYearId(fy.FinancialYearId);
            self.BudgetVM().FinancialYearCode(fy.FYYearCode);
            self.BudgetVM().PrimaryBudgetId(fy.PrimaryBudgetId);
            self.IsCurrentFinancialYear(fy.IsCurrentFinancialYear);
            $("#FinancialYearDropDownList").data("kendoDropDownList").value(fy.FYYearCode);
            //$("#FinancialYearDropDownList").data("kendoDropDownList").text(FY.FYYearCode);
        }
    };

    self.FinancialYearChangeEvent = function (e) {
        var fy = e.sender.dataSource.data().find(x => x.FYYearCode == e.sender._cascadedValue);
        self.BudgetVM().FinancialYearId(fy.Id);
        self.BudgetVM().FinancialYearCode(fy.FYYearCode);
        self.BudgetVM().PrimaryBudgetId(fy.PrimaryBudgetId);
        self.IsCurrentFinancialYear(fy.IsCurrentFinancialYear);

        jQuery("#WorkCodeDropDownList").data("kendoDropDownList").dataSource.read();
    };



    self.BindDivisionDropDownList = function () {
        jQuery("#DivisionDropDownList").kendoDropDownList({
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
        //    self.BudgetVM().DivisionId(_divisionId);
        //    self.BindSouceWorkCodeComboBox();
        //}

        var _WCDDL = jQuery("#WorkCodeDropDownList").data("kendoDropDownList");
        const _FinancialYear = self.BudgetVM().FinancialYearCode();
        const _BudgetId = self.BudgetVM().PrimaryBudgetId();
        const _DivisionId = self.BudgetVM().DivisionId();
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
    };

    self.FilterPrimaryBudgetId = function () {
        return {
            FinancialYear: self.BudgetVM().FinancialYearCode(),
            BudgetId: self.BudgetVM().PrimaryBudgetId(),
            DivisionId: self.BudgetVM().DivisionId()
        };
    };

    self.BindSouceWorkCodeComboBox = function () {
        jQuery("#WorkCodeDropDownList").kendoDropDownList({
            "change": self.WorkCodeChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                //"transport": { "read": { "url": "/Budget/GetBudgetAllocatedWorkCodeListAsDataSource", "data": self.FilterPrimaryBudgetId } },
                "transport": { "read": { "url": "/Budget/GetBudgetAllocatedWorkCodeListAsDataSource" } },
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

    self.WorkCodeBudgetSuccessResponse = function (response) {
        _vvm.BudgetVM()
            .BalanceAmount(response.EstimatedBudgetBalance)
            .BudgetAmount(response.RevisedBudget)
            .WorkCode(response.WorkCode)
            .WorkCodeDescription(response.WorkCodeDescription);
    };

    self.WorkCodeCascadeEvent = function (e) {
        var _WCDDL = jQuery("#WorkCodeDropDownList").data("kendoDropDownList");

        const FinancialYear = self.BudgetVM().FinancialYearCode();
        const BudgetId = self.BudgetVM().PrimaryBudgetId();
        const DivisionId = self.BudgetVM().DivisionId();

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
            //"change": self.ReadTransferedBudget,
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
    
    self.Back = function () {
        window.location.href = '/Budget/Index';
    };

    self.BudgetVM().Narration = ko.computed(function () {
        var narration = "";
        var sum = self.TransferAmount();
        var approver = self.BudgetVM().Approver();
        var approvaldate = self.BudgetVM().ApprovalDate();
        var refno = self.BudgetVM().ReferenceNo();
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
            if (self.BudgetVM().DivisionId() == "" || self.BudgetVM().DivisionId() == undefined) {
                alertify.error("Please select Division");
                return flag = false;
            }
            else if (self.BudgetVM().WorkCodeId() == "" || self.BudgetVM().WorkCodeId() == undefined) {
                alertify.error("Please select Source Work Code");
                return flag = false;
            }
            else if (self.TransferAmount() == "" || self.TransferAmount() == undefined) {
                alertify.error("Please enter transferable amount");
                return flag = false;
            }
            
            if (self.TransferAmount() > 0) {
                var sum = parseFloat(self.TransferAmount());
                if (self.BudgetVM().TransferType() == "Debit") {
                    if (parseFloat(self.BudgetVM().BalanceAmount()) < parseFloat(self.TransferAmount()) * 100000) {
                        flag = false;
                        return alertify.alert('Budget Warning!', 'Debit Amount is greater than Budget Balance!');
                        //return Common.DisplayError("Amount can't be transfered greater than Source Budget Amount.");
                    }
                }

                if (self.WorkCodeBudgetList() != undefined && self.WorkCodeBudgetList() != null) {
                    $.each(self.WorkCodeBudgetList(), function (index, item) {
                        if (item.WorkCodeId() == self.BudgetVM().WorkCodeId()) {
                            Common.DisplayError("This WorkCode already added.");
                            return flag = false;
                        }
                    });
                }
            }

            if (flag) {
                var wcdata = new BudgetTransferPrototype();
                ko.mapping.fromJS(self.BudgetVM(), {}, wcdata);

                if (wcdata.TransferType() == "Debit") {
                    wcdata.DebitAmount(self.TransferAmount());
                }
                else {
                    wcdata.CreditAmount(self.TransferAmount());
                }

                self.WorkCodeBudgetList.push(wcdata);

                self.BudgetVM().WorkCodeId('')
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
                self.BudgetVM().ApprovalDate('');
                self.BudgetVM().Approver('');

                $('#WorkCodeDropDownList').data("kendoDropDownList").value('');
                $('#WorkCodeDropDownList').data("kendoDropDownList").text('');
                self.TransferAmount('');
            }
        }

    };

    self.RemoveWorkCode = function (data) {
        self.WorkCodeBudgetList.remove(function (item) { return (item.WorkCodeId() == data.WorkCodeId()); });
    };

    self.SaveTransferedBudget = function () {
        if (self.WorkCodeBudgetList() != undefined && self.WorkCodeBudgetList() != null && self.WorkCodeBudgetList().length > 0) {
            dataToPost = ko.toJSON(self.WorkCodeBudgetList());
            Common.Ajax('POST', '/Budget/SaveTransferBudgetDetails', dataToPost, 'application/json; charset=utf-8', self.BudgetTransferSuccessResponse);            
        } else {
            Common.DisplayError("Please add workcode budget to transfer.");
        }
    };

    self.BudgetTransferSuccessResponse = function (response) {
        if (response.Status == 'SUCCESS') {
            Common.DisplaySuccess("Budget transferred successfully.");
            window.location.href = "/Budget/Transfer";
        }
        else {
            Common.DisplayError(response.Message);
        }
    };
    
};