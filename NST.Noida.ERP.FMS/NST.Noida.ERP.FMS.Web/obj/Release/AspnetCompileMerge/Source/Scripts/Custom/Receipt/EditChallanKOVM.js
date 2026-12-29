var ChallanPrototype = function () {
    self = this;
    self.Id = ko.observable();
    self.ChallanId = ko.observable();
    self.ChallanNo = ko.observable();
    self.ChallanTypeId = ko.observable();
    self.RegistrationId = ko.observable();
    self.DepartmentId = ko.observable();
    self.Department = ko.observable();
    self.SectorId = ko.observable();
    self.BlockId = ko.observable();
    self.Sector = ko.observable();
    self.Block = ko.observable();
    self.PlotNo = ko.observable();

    self.Allottee = ko.observable();
    self.Applicant = ko.observable();
    self.Address = ko.observable();
    self.MobileNo = ko.observable();
    self.Email = ko.observable();
    self.AccountNo = ko.observable();
    self.PAN = ko.observable();
    self.GSTNo = ko.observable();

    self.BankId = ko.observable();
    self.BankName = ko.observable();
    self.BankCode = ko.observable();
    self.BranchId = ko.observable();
    self.BranchName = ko.observable();
    self.PropertyNo = ko.observable();
    self.IFSCCode = ko.observable();

    self.TotalAmount = ko.observable();
    self.HtmlContent = ko.observable();

    self.EmployeeCode = ko.observable();
    self.EmployeeId = ko.observable();
    self.ReferenceNo = ko.observable();
    self.ReferenceId = ko.observable();
    self.ReceivedBank = ko.observable();
    self.ReceivedOrg = ko.observable();
    self.ChequeNumber = ko.observable();
    self.ChequeDate = ko.observable();
    self.ChequeAmount = ko.observable();
    self.FormNumber = ko.observable();
    self.EmployeeName = ko.observable();
    self.ConsumerNumber = ko.observable();
    self.BillStartDate = ko.observable();
    self.BillEndDate = ko.observable();
    self.PaymentDueDate = ko.observable();
    self.StartDate = ko.observable();
    self.EndDate = ko.observable();
    self.DueDate = ko.observable();
    self.PropertyTypeId = ko.observable();
    self.FinancialYear = ko.observable();
    self.DivisionId = ko.observable();
    self.Division = ko.observable();
    self.ControlNo = ko.observable();
    self.AmountInWords = ko.observable();

    self.ActionType = ko.observable();
    self.ActionTypeId = ko.observable();
    self.ReturnType = ko.observable();
    self.ReturnTypeId = ko.observable();
    self.FilterType = ko.observable();

    self.IsVerified = ko.observable();
    self.IsActive = ko.observable();
    self.IsEditChallan = ko.observable();
    self.IsRegistered = ko.observable(false);

    self.PaymentMode = ko.observable("DD/Cash/Fund Transfer");
    self.ChallanTransList = ko.observable([]);
    self.ReceiptTransactionList = ko.observable([]);
};

var ChallanTransPrototype = function () {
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
    self.IsActive = ko.observable();
    self.ActionType = ko.observable();
    self.ActionTypeId = ko.observable();
    self.EmployeeCode = ko.observable();
    self.EmployeeName = ko.observable();
    self.ReferenceId = ko.observable();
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
}

var ChallanViewModel = function () {
    var self = this;
    self.Challan = ko.observable(new ChallanPrototype());
    self.ChallanTrans = ko.observable(new ChallanTransPrototype());

    self.HeaderText = ko.observable("Applicant Details");
    self.RidLabelText = ko.observable("Registration Id");
    self.ChallanTypeAR = ko.observableArray(new ChallanType());
    self.IsDeclarationChecked = ko.observable(false);
    self.ReceiptHeadAmountList = ko.observableArray([]);

    self.IsChallanExist = ko.observable(false);

    self.ChallanTypeList = ko.observableArray(
        [
            { Id: "1", Text: "PROPERTY" },
            { Id: "2", Text: "NOIDA JAL" },
            { Id: "3", Text: "GENERAL ADMIN" },
            { Id: "4", Text: "SALLARY & BILL" },
            { Id: "5", Text: "OTHER" }
        ]
    );

    self.ConsumerTypeList = ko.observableArray(
        [
            { Id: "INDUSTRIAL", Text: "INDUSTRIAL" },
            { Id: "INSTITUTIONAL", Text: "INSTITUTIONAL" },
            { Id: "COMMERCIAL", Text: "COMMERCIAL" },
            { Id: "RESIDENTIAL", Text: "RESIDENTIAL" },
            { Id: "HOUSING", Text: "HOUSING" },
            { Id: "GROUP HOUSING", Text: "GROUP HOUSING" },
            { Id: "VILLAGE", Text: "VILLAGE" }
        ]
    );

    self.ConnectionTypeList = ko.observableArray(
        [
            { Id: "REGULAR", Text: "REGULAR" },
            { Id: "TEMPORARY", Text: "TEMPORARY" },
            { Id: "RMC CONNECTION", Text: "RMC CONNECTION" },
            { Id: "New CONNECTION", Text: "NEW CONNECTION" }
        ]
    );


    self.IsOtherChallan = ko.computed(function () {
        if (self.Challan().ChallanTypeId() == "5") {
            return false;
        }
        else {
            return true;
        }
    });

    self.IsPropertyChallan = ko.computed(function () {
        return self.Challan().ChallanTypeId() == "4" ? "di-none" : "";
    });

    self.IsSalaryAndBillChallan = ko.computed(function () {
        return self.Challan().ChallanTypeId() != "4" ? "di-none" : "";
    });

    self.IsJalChallan = ko.computed(function () {
        return self.Challan().ChallanTypeId() == "2" ? "" : "di-none";
    });

    self.BindPrimaryData = function (Id) {
        if (isNaN(Id)) {
            Id = Id();
        }
        self.BindChallanDropDownList();
        self.BindDepartmentDropDownList();
        self.BindSectorDropDownList("Sector");
        self.BindBlockDropDownList("Block");
        self.BindReceiptHeadDropDownList();
        self.BindReceiptSubHeadDropDownList();
        self.BindBankDropDownList();
        self.BindBankBranchDropDownList();

        jQuery("#BillStartDate").kendoDatePicker({
            "format": "d-MMM-yyyy",
            "min": new Date(1900, 0, 1, 0, 0, 0, 0),
            "max": new Date(2099, 11, 31, 0, 0, 0, 0)
        });

        jQuery("#BillEndDate").kendoDatePicker({
            "format": "d-MMM-yyyy",
            "min": new Date(1900, 0, 1, 0, 0, 0, 0),
            "max": new Date(2099, 11, 31, 0, 0, 0, 0)
        });
        jQuery("#ChequeDate").kendoDatePicker({
            "format": "d-MMM-yyyy",
            "min": new Date(1900, 0, 1, 0, 0, 0, 0),
            "max": new Date(2099, 11, 31, 0, 0, 0, 0)
        });
    };

    self.DisplayFieldsByType = function (item) {
        if (item == 1) {
            //self.HeaderText("Property Details");
            //self.RidLabelText("Registration Id");
            self.IsJalChallan();
        }
        else if (item == 2) {
            //self.HeaderText("Consumer Details");
            //self.RidLabelText("Consumer Id");
            self.IsJalChallan();
        }
        else if (item == 3) {
            //self.HeaderText("Allocation Details");
            //self.RidLabelText("Allocation Id");
        }
        else if (item == 4) {
            //self.HeaderText("Cheque Details");
            self.RidLabelText("Employee Code");
        }
        else {
            self.HeaderText("Applicant Details");
            //self.RidLabelText("Reference Id");
            //self.IsOtherChallan(false);
        }
    };

    self.DisplayReceiptGridColumn = function (item) {
        if (item == 4) {
            $("#ReceiptKendoGrid").data("kendoGrid").showColumn(0);
        }
        else {
            var kdg = $("#ReceiptKendoGrid").data("kendoGrid");
            if (kdg != undefined) {
                $("#ReceiptKendoGrid").data("kendoGrid").hideColumn(0);
            }
        }
    };

    self.Challan().ChallanTypeId.subscribe(function (item) {
        self.DisplayFieldsByType(item);
        self.DisplayReceiptGridColumn(item);
    });

    self.BindChallanDropDownList = function () {
        jQuery("#ChallanNo").kendoDropDownList({
            "change": self.ChallanNoChangeEvent,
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

    self.ChallanNoChangeEvent = function (e) {
        e.preventDefault();
        var item = e.sender._cascadedValue;
        //var challanTypeId = viewModel.Challan().ChallanTypeId();
        //var actionType = viewModel.Challan().IsRegistered() == false ? "UnRegistered" : "Registered";

        if (item != undefined && item != '' && item != null) {
            Common.Ajax('GET', '/Receipt/GetPaidChallanDetailToEditById', { ChallanId: item }, 'json', self.ChallanNoChangeEventSuccessResponse);
        }
        else {
            self.IsChallanExist(false);
            self.CancelChallanEditing();
        }
    };

    self.ChallanNoChangeEventSuccessResponse = function (response) {
        ko.mapping.fromJS(response, {}, viewModel.Challan);
        $('#SectorId').data("kendoDropDownList").value(response.SectorId);
        $('#BlockId').data("kendoDropDownList").value(response.BlockId);
        $('#DepartmentId').data("kendoDropDownList").value(response.DepartmentId);
        jQuery("#BankId").data("kendoDropDownList").value(response.BankId);
        jQuery("#BranchId").data("kendoDropDownList").value(response.BranchId);

        if (response.DepartmentId == 30) {
            $('#ChequeDate').data("kendoDatePicker").value(response.ChequeDate);
        }
        if (response.DepartmentId == 94) {
            if (response.BillStartDate != null) {
                $('#BillStartDate').data("kendoDatePicker").value(response.BillStartDate);
            }
            if (response.BillEndDate != null) {
                $('#BillEndDate').data("kendoDatePicker").value(response.BillEndDate);
            }
        }

        if (response.HtmlContent != null) {
            self.IsChallanExist(true);
        }

        self.IsDeclarationChecked(true);
        self.DisplayReceiptGridColumn(response.ChallanTypeId);
        self.BindReceiptHeadDetail(item);
    };

    self.BindReceiptHeadDetail = function (item) {
        if (item != undefined && item != '' && item != null) {
            Common.Ajax('GET', '/Receipt/GetPaidChallanReceiptHeadAsDataSource', { ChallanNo: item }, 'json', self.ReceiptBindingSuccessResponse);
        }
        else {
            viewModel.ReceiptHeadAmountList([]);
        }
    };

    self.ReceiptBindingSuccessResponse = function (response) {
        ko.mapping.fromJS(response.Data, {}, viewModel.ReceiptHeadAmountList);
    };

    self.BindSectorDropDownList = function (sector) {
        jQuery("#SectorId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Common/GetDropDownListByTypeAsDataSource",
                        "data": { "FilterType": "Sector" }
                    }
                },
                "pageSize": 900, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindBlockDropDownList = function (block) {
        jQuery("#BlockId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Common/GetDropDownListByTypeAsDataSource",
                        "data": { "FilterType": "Block" }
                    }
                },
                "pageSize": 900, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindDepartmentDropDownList = function () {
        jQuery("#DepartmentId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Common/GetDepartmentListAsDataSource",
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Department", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindReceiptHeadDropDownList = function () {
        jQuery("#ReceiptHeadId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Common/GetChallanReceiptHeadAsDataSource"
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

    self.ChallanTrans().ReceiptSubHeadId.subscribe(function (e) {
        self.ChallanTrans().ReceiptHead($('#ReceiptHeadId').data("kendoDropDownList").text());
        self.ChallanTrans().ReceiptSubHead($('#ReceiptSubHeadId').data("kendoDropDownList").text());
    });

    self.BindBankDropDownList = function () {
        jQuery("#BankId").kendoDropDownList({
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

    self.BranchIdChangeEvent = function (e) {
        e.preventDefault();
        var item = e.sender._cascadedValue;
        if (item != "" && item != undefined) {
            var bdl = e.sender.dataSource._data.find(x => x.BranchId == item);
            self.Challan().AccountNo(bdl.AccountNumber);
            self.Challan().IFSCCode(bdl.IFSCcode);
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

    self.DisplayChallan = function () {
        $("#divChallanBody").html(self.Challan().HtmlContent());
        $('#divPrintChallan').modal('show');
    };

    self.SaveEditedChallan = function () {                                                                   K
        ko.mapping.fromJS(self.ReceiptHeadAmountList, {}, self.Challan().ChallanTransList);
        var request = $.ajax({
            url: '/Receipt/SaveReceiptChallanDetail',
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

    self.CancelChallanEditing = function () {
        self.Challan(new ChallanPrototype());
        self.ChallanTrans(new ChallanTransPrototype());
        //self.HeaderText("Property Details");
        self.RidLabelText("Registration Id");
        self.ChallanTypeAR(new ChallanType());
        self.IsDeclarationChecked(false);
        self.ReceiptHeadAmountList([]);
        self.IsChallanExist(false);
        $('#SectorId').data("kendoDropDownList").value('');
        $('#BlockId').data("kendoDropDownList").value('');
        $('#DepartmentId').data("kendoDropDownList").value('');
        jQuery("#BankId").data("kendoDropDownList").value('');
        jQuery("#BranchId").data("kendoDropDownList").value('');

        $('#ChallanNo').data("kendoDropDownList").value('');
    };

    self.PrintChallan = function () {
        var contents = document.getElementById("divChallanBody").innerHTML;
        var frame1 = document.createElement('iframe');
        frame1.name = "frame1";
        frame1.style.position = "absolute";
        frame1.style.top = "-1000000px";
        document.body.appendChild(frame1);
        var frameDoc = frame1.contentWindow ? frame1.contentWindow : frame1.contentDocument.document ? frame1.contentDocument.document : frame1.contentDocument;
        frameDoc.document.open();
        frameDoc.document.write('<style>.td-amount {padding-right: 30px;}#divChallanBody {padding: 5px;font-size:10pt;}#authorityChallan {border: 1px solid black;padding: 5px;} .h4-dept{margin-top:0px; margin-bottom:0px;}.h4-noida{margin-bottom:2px;}</style>');
        frameDoc.document.write('</head><body style="font-size:10pt;">');
        frameDoc.document.write(contents);
        frameDoc.document.write('</body></html>');
        frameDoc.document.close();
        setTimeout(function () {
            window.frames["frame1"].focus();
            window.frames["frame1"].print();
            document.body.removeChild(frame1);
        }, 500);
        return false;
    };
};
