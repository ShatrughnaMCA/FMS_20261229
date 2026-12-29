var ChallanPrototype = function () {
    self = this;
    self.Id = ko.observable();
    //self.PropPayUID = ko.observable();
    self.RegistrationId = ko.observable();
    self.DepartmentId = ko.observable();
    self.Department = ko.observable();
    self.BranchId = ko.observable();
    self.BankId = ko.observable();
    self.BankName = ko.observable();
    self.BranchName = ko.observable();
    self.BankCode = ko.observable();
    self.SectorId = ko.observable();
    self.BlockId = ko.observable();
    self.Sector = ko.observable();
    self.Block = ko.observable();

    self.ActionTypeId = ko.observable();
    self.ReturnTypeId = ko.observable();

    self.EmployeeCode = ko.observable();
    self.ChallanTypeId = ko.observable();
    self.TypeId = ko.observable();

    self.Amount = ko.observable();
    self.TotalAmount = ko.observable();
    self.ChallanId = ko.observable();
    self.ChallanNo = ko.observable();

    self.Allottee = ko.observable();
    self.Content = ko.observable();

    self.PlotNo = ko.observable();
    self.Address = ko.observable();
    self.MobileNo = ko.observable();
    self.Email = ko.observable();
    self.AccountNo = ko.observable();
    self.PAN = ko.observable();
    self.GSTNo = ko.observable();
    self.PropertyNo = ko.observable();
    self.IFSCCode = ko.observable();
    self.ActionType = ko.observable("ClearanceDate");
    self.ReturnType = ko.observable();
    self.FilterType = ko.observable();
    self.ReferenceType = ko.observable();
    self.ReferenceId = ko.observable();
    self.ApplicantType = ko.observable();
    self.NonEmployeeRefId = ko.observable();

    self.HtmlContent = ko.observable();
    self.ReferenceNo = ko.observable();
    self.ReceivedBank = ko.observable();
    self.ReceivedOrg = ko.observable();
    self.ChequeNumber = ko.observable();
    //self.EmployeeName = ko.observable();
    self.ConsumerNumber = ko.observable();
    self.BillStartDate = ko.observable();
    self.BillEndDate = ko.observable();

    self.IsVerified = ko.observable();
    self.IsActive = ko.observable();
    self.IsAllotteeGST = ko.observable();
    self.IsGSTNo = ko.observable(false);
    self.IsRegistered = ko.observable(false);
    self.ChequeDate = ko.observable();
    self.PayDueDate = ko.observable();
    self.StartDate = ko.observable();
    self.EndDate = ko.observable();
    self.HeadAmount = ko.observable();

    self.DepositDate = ko.observable();
    self.ClearanceDate = ko.observable();
    self.Applicant = ko.observable();

    self.ChallanTransList = ko.observable([]);
    self.ReceiptTransactionList = ko.observableArray([]);
};

ChallanTransPrototype = function () {
    self = this;
    self.Id = ko.observable();
    self.RegistrationId = ko.observable();
    self.ChallanMasterId = ko.observable();
    self.ChallanId = ko.observable();
    self.ReceiptHeadId = ko.observable();
    self.ReceiptSubHeadId = ko.observable();
    self.ReceiptHead = ko.observable();
    self.ReceiptSubHead = ko.observable();
    self.LedgerId = ko.observable();
    self.Amount = ko.observable();
    self.HeadAmount = ko.observable();
    self.IsActive = ko.observable();
    self.ActionTypeId = ko.observable();
    self.EmployeeCode = ko.observable();
    self.EmployeeName = ko.observable();
    self.ReferenceId = ko.observable();
    self.ActionType = ko.observable();
    self.Remarks = ko.observable();
};

var ChallanType = function () {
    return [
        { Id: "1", Text: "Property" },
        { Id: "2", Text: "Noida Jal" },
        { Id: "3", Text: "General Admin" },
        { Id: "4", Text: "Sallary And Bill" },
        { Id: "5", Text: "Other" }
    ];
};

var ChallanViewModel = function () {
    var self = this;
    self.Challan = ko.observable(new ChallanPrototype());
    self.ChallanTrans = ko.observable(new ChallanTransPrototype());

    self.ReceiptHeadAmountList = ko.observableArray([]);

    self.BindPrimaryData = function (Id) {
        if (isNaN(Id)) {
            Id = Id();
        }
        self.BindChallanDropDownList();
        self.BindChallanNoIIDropDownList();

        self.BindReceiptHeadDropDownList();
        self.BindReceiptSubHeadDropDownList();
        self.BindBankDropDownList();
        self.BindBankBranchDropDownList();

        //jQuery("#DepositDate").kendoDatePicker({
        //    "format": "d-MMM-yyyy",
        //    "min": new Date(1900, 0, 1, 0, 0, 0, 0),
        //    "max": new Date(2099, 11, 31, 0, 0, 0, 0)
        //});

        //jQuery("#ClearanceDate").kendoDatePicker({
        //    "format": "d-MMM-yyyy",
        //    "min": new Date(1900, 0, 1, 0, 0, 0, 0),
        //    "max": new Date(2099, 11, 31, 0, 0, 0, 0)
        //});

        $("#GeneratedReceiptGrid").data("kendoGrid").hideColumn(0);
    };

    self.DisplayReceiptGridColumn = function (ctype) {
        if (ctype == "4") {
            $("#GeneratedReceiptGrid").data("kendoGrid").showColumn(0);
        }
        else {
            $("#GeneratedReceiptGrid").data("kendoGrid").hideColumn(0);
        }
    };

    self.BindChallanDropDownList = function () {
        jQuery("#ChallanNo").kendoDropDownList({
            "change": self.ChallanNoChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Receipt/GetChallanNoDropDownAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "ChallanId", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.ChallanNoChangeEvent = function (e) {
        e.preventDefault();
        var item = e.sender._cascadedValue;

        if (item != undefined && item != '' && item != null) {
            Common.Ajax('GET', '/Receipt/GetPaidChallanDetailToEditById', { ChallanId: item }, 'json', self.ChallanBindingSuccessResponse);
        }
        else {
            //kendo.ui.progress(windowWidget, false);
        }
    };

    self.ChallanBindingSuccessResponse = function (response) {
        ko.mapping.fromJS(response, {}, viewModel.Challan);
        viewModel.Challan().ActionType("ClearanceDate");

        jQuery("#BankId").data("kendoDropDownList").value(response.BankId);
        jQuery("#BranchId").data("kendoDropDownList").value(response.BranchId);
    };

    self.BindChallanNoIIDropDownList = function () {
        jQuery("#ChallanNoII").kendoDropDownList({
            "change": self.ChallanNoIIChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Receipt/GetChallanNoDropDownAsDataSource"
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "ChallanId", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.ChallanNoIIChangeEvent = function (e) {
        e.preventDefault();
        var item = e.sender._cascadedValue;
        self.Challan().ChallanNo(item);
        if (item != undefined && item != '' && item != null) {
            Common.Ajax('GET', '/Receipt/GetPaidChallanDetailToEditById', { ChallanId: item }, 'json', self.BindingChallanReceiptSuccessResponse);
        }
        else {
            //kendo.ui.progress(windowWidget, false);
        }
    };

    self.BindingChallanReceiptSuccessResponse = function (response) {
        ko.mapping.fromJS(response, {}, viewModel.Challan);
        viewModel.Challan().Applicant(response.Allottee);
        var sect = (response.Sector == "" || response.Sector == null) ? "NA" : response.Sector;
        var blok = (response.Block == "" || response.Block == null) ? "NA" : response.Block;
        var plot = (response.PlotNo == "" || response.PlotNo == null) ? "NA" : response.PlotNo;
        viewModel.Challan().PropertyNo(sect + "/" + blok + "/" + plot);
        viewModel.Challan().ActionType("ReceiptHead");
        if (response.ChallanTypeId == 4) {
            $("#GeneratedReceiptGrid").data("kendoGrid").showColumn(0);
        }
        else {
            $("#GeneratedReceiptGrid").data("kendoGrid").hideColumn(0);
        }

        ko.mapping.fromJS(response.ReceiptTransactionList, {}, viewModel.ReceiptHeadAmountList);

        //self.BindReceiptHeadDetail(item);
    };

    //self.BindReceiptHeadDetail = function (item) {
    //    if (item != undefined && item != '' && item != null) {
    //        Common.Ajax('GET', '/Receipt/GetPaidChallanReceiptHeadAsDataSource', { ChallanNo: item }, 'json', ReceiptBindingSuccessHandler);
    //        function ReceiptBindingSuccessHandler(response) {
    //            ko.mapping.fromJS(response.Data, {}, viewModel.ReceiptHeadAmountList);
    //        }
    //    }
    //    else {
    //        viewModel.ReceiptHeadAmountList([]);
    //    }
    //};

    self.BindReceiptHeadDropDownList = function () {
        jQuery("#ReceiptHeadId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Common/GetChallanReceiptHeadAsDataSource",
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindReceiptSubHeadDropDownList = function () {
        jQuery("#ReceiptSubHeadId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetChallanReceiptSubHeadAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---",
            "cascadeFrom": "ReceiptHeadId", "cascadeFromField": "RefId"
        });
    };

    self.ChallanTrans().ReceiptSubHeadId.subscribe(function (item) {
        self.ChallanTrans().ReceiptHead($('#ReceiptHeadId').data("kendoDropDownList").text());
        self.ChallanTrans().ReceiptSubHead($('#ReceiptSubHeadId').data("kendoDropDownList").text());

        var rdl = $('#ReceiptSubHeadId').data("kendoDropDownList").dataSource._data.find(x => x.Id == item);
        self.ChallanTrans().LedgerId(rdl.LedgerId);
    });

    self.BindBankDropDownList = function () {
        jQuery("#BankId").kendoDropDownList({
            "change": self.BankIdChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetBankListAsDataSource", } },
                "pageSize": 500, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "BankName", "dataValueField": "BankId", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindBankBranchDropDownList = function () {
        jQuery("#BranchId").kendoDropDownList({
            "change": self.BranchIdChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetBanksBranchListAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "BranchName", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---",
            "cascadeFrom": "BankId", "cascadeFromField": "BankId"
        });
    };

    self.BankIdChangeEvent = function (e) {
        var item = e.sender._cascadedValue;
        if (item != undefined && item != "") {
            self.Challan().BankId(parseInt(e.sender._cascadedValue));
            var bdl = e.sender.dataSource._data.find(x => x.BankId == item);
            self.Challan().BankName(bdl.BankName);
            self.Challan().AccountNo('');
            self.Challan().IFSCCode('');
            self.Challan().BankCode('');
        }

        jQuery("#BranchId").data("kendoDropDownList").dataSource.read();
        //self.BindBankBranchDropDownList();
    };

    self.BranchIdChangeEvent = function (e) {
        e.preventDefault();
        var item = e.sender._cascadedValue;
        if (item != undefined && item != "") {
            var bdl = e.sender.dataSource._data.find(x => x.BranchId == item);
            self.Challan().AccountNo(bdl.AccountNumber);
            self.Challan().IFSCCode(bdl.IFSCcode);
            self.Challan().BankCode(bdl.BanksBranchCode);
        }
    };

    self.AddReceiptHeadAmount = function () {
        var tchalan = new ChallanTransPrototype();
        ko.mapping.fromJS(self.ChallanTrans(), {}, tchalan);
        tchalan.ActionTypeId(2);
        self.ReceiptHeadAmountList.push(tchalan);
    };

    self.RemoveReceiptHead = function (data) {
        if (data != null && data != undefined) {
            if (self.ReceiptHeadAmountList != null && self.ReceiptHeadAmountList != undefined) {
                if (data.ActionTypeId() == 2) {
                    self.ReceiptHeadAmountList.remove(data);
                }
                else if (data.ActionTypeId() == 1) {
                    data.ActionTypeId(0);
                }
                else if (data.ActionTypeId() == 0) {
                    data.ActionTypeId("1");
                }
            }
        }
    };

    self.UndoReceiptHead = function (data) {
        if (data != null && data != undefined) {
            if (data.IsActive() != null) {
                if (data.ActionTypeId() == 0) {
                    data.ActionTypeId(1);
                }
                else if (data.ActionTypeId() == 1) {
                    data.ActionTypeId(0);
                }
            }
        }
    };

    self.SaveClearanceDateOrBank = function () {
        var _depositDate = self.Challan().DepositDate();
        var _clearanceDate = self.Challan().ClearanceDate();
        if (_depositDate != undefined && _depositDate != '' && _depositDate != null && typeof (_depositDate) == 'string') {
            self.Challan().DepositDate(new Date(parseInt(_depositDate.replace('/Date(', ''))));
        }
        if (_clearanceDate != undefined && _clearanceDate != '' && _clearanceDate != null && typeof (_clearanceDate) == 'string') {
            self.Challan().ClearanceDate(new Date(parseInt(_clearanceDate.replace('/Date(', ''))));
        }

        var request = $.ajax({
            url: '/Receipt/UpdateChallanAndReceiptByChallanNo',
            data: ko.toJSON(self.Challan()),
            contentType: 'application/json; charset=utf-8',
            method: 'POST',
            type: 'POST',
            success: function (response) {
                if (response.ReturnType == "SUCCESS") {
                    alertify.alert("Challan Info", "Challan updated successfully.", function () { window.location.reload(true); });
                }
                else {
                    alertify.error("Challan is not updated, try again.");
                }
            },
            error: function () {
                alertify.error("Network Error, try again.");
            }
        });
    };

    self.SaveChallanReceiptHead = function () {
        self.Challan().ChallanNo(self.Challan().Id());
        self.Challan().ChallanTransList(self.ReceiptHeadAmountList());
        self.Challan().ReceiptTransactionList(self.ReceiptHeadAmountList());
        var request = $.ajax({
            url: '/Receipt/UpdateChallanAndReceiptByChallanNo',
            data: ko.toJSON(self.Challan()),
            contentType: 'application/json; charset=utf-8',
            method: 'POST',
            type: 'POST',
            success: function (response) {
                if (response.ReturnType == "SUCCESS") {
                    alertify.alert("Challan Info", "Challan updated successfully.", function () { window.location.reload(true); });
                }
                else {
                    alertify.error("Challan is not updated, try again.");
                }
            },
            error: function () {
                alertify.error("Network Error, try again.");
            }
        });
    };
};


