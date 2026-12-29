var ReceiptIncomePrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.ReceiptIncomeId = ko.observable();
    self.SourceReferenceNo = ko.observable();
    self.SourceTypeId = ko.observable(2);
    self.VoucherNo = ko.observable();
    self.VoucherDate = ko.observable(new Date());
    self.BankId = ko.observable();
    self.BankCode = ko.observable();
    self.BankName = ko.observable();
    self.BranchId = ko.observable();
    self.BranchAddress = ko.observable();
    self.IFSC = ko.observable();
    self.BankAccountNo = ko.observable();
    self.AccountNo = ko.observable();
    self.DepositeDate = ko.observable();
    self.ClearanceDate = ko.observable();

    self.Description = ko.observable();
    self.ChallanId = ko.observable();
    self.ChallanNo = ko.observable();
    self.ChallanAmount = ko.observable();
    self.DepartmentId = ko.observable();
    self.Department = ko.observable();
    self.Depositor = ko.observable();
    self.SectorId = ko.observable();
    self.SectorName = ko.observable();
    self.BlockId = ko.observable();
    self.BlockName = ko.observable();
    self.PlotNo = ko.observable();
    self.PropertyNo = ko.observable();
    self.RegistrationId = ko.observable();
    self.GSTNo = ko.observable();
    self.Allottee = ko.observable();
    self.Applicant = ko.observable();
    self.ApplicantAddress = ko.observable();
    self.FinancialYearId = ko.observable();
    self.FinancialYear = ko.observable();
    self.IsYearClosed = ko.observable();
    self.LedgerId = ko.observable();
    self.LedgerName = ko.observable();
    self.OldReceiptId = ko.observable();
    self.CanEditReceipt = ko.observable();
    self.IsReceiptEditable = ko.observable();
    self.PaymentModeId = ko.observable();
    self.PaymentMode = ko.observable();
    self.PaymentReceiveTypeId = ko.observable();
    self.PaymentReceiveType = ko.observable();
    self.SourceType = ko.observable();
    self.HtmlContent = ko.observable();

    self.ChallanTypeId = ko.observable();
    self.ChallanType = ko.observable();
    self.DivisionId = ko.observable();
    self.Division = ko.observable();
    self.VendingZoneId = ko.observable();
    self.VendingZone = ko.observable();
    self.PropertyTypeId = ko.observable();
    self.PropertyType = ko.observable();
    self.FormNumber = ko.observable();
    self.ControlNo = ko.observable();
    self.ChallanDate = ko.observable();
    self.StartDate = ko.observable();
    self.EndDate = ko.observable();
    self.DueDate = ko.observable();

    self.ReceivedFrom = ko.observable();
    self.ChequeIssueBank = ko.observable();
    self.ChequeDate = ko.observable();
    self.ChequeAmount = ko.observable();

    self.JalChallanId = ko.observable();
    self.ConsumerNo = ko.observable();
    self.Connection = ko.observable();
    self.PipeSize = ko.observable();
    self.BillPeriod = ko.observable();
    self.PaymentDueDate = ko.observable();

    self.AmountInWords = ko.observable();
    self.IsActive = ko.observable();
    self.UserRefId = ko.observable();

    self.CreatedOn = ko.observable();
    self.CreatedBy = ko.observable();
    self.ModifiedOn = ko.observable();
    self.ModifiedBy = ko.observable();
    
    self.ReceiptTransactionList = ko.observableArray([]);
};

var TransactionPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.ReceiptIncomeId = ko.observable();
    self.AccountHeadId = ko.observable();
    self.PrimaryAccountId = ko.observable();
    self.TaxableAmount = ko.observable();
    self.HeadAmount = ko.observable();
    self.CGSTAmount = ko.observable();
    self.SGSTAmount = ko.observable();
    self.IGSTAmount = ko.observable();
    self.IsActive = ko.observable();
    self.ReceiptTypeId = ko.observable();
    self.ReceiptHeadId = ko.observable();
    self.LedgerId = ko.observable();
    self.LedgerName = ko.observable();
    self.ReceiptType = ko.observable();
    self.ReceiptHead = ko.observable();
    self.AccountHead = ko.observable();
    self.PrimaryAccount = ko.observable();
    self.Description = ko.observable();
    self.EmployeeName = ko.observable();
    self.EmployeeCode = ko.observable();

    self.ActionTypeId = ko.observable();
    self.ActionType = ko.observable();
};

var ReceiptIncomeVVM = function () {
    var self = this;
    self.ReceiptVM = ko.observable(new ReceiptIncomePrototype());
    self.TransactionVM = ko.observable(new TransactionPrototype());

    //self.AccountCategoryDropDown = ko.observableArray([]);
    //self.AccountHeadCombo = ko.observableArray([]);
    //self.PaymentSourceCombo = ko.observableArray([]);
    //self.DepartmentSourceCombo = ko.observableArray([]);
    //self.DivisionalAccountCombo = ko.observableArray([]);
    //self.DepositorSourceCombo = ko.observableArray([]);
    //self.AccountChartData = ko.observable(new ReceiptPrototype());
    //self.BankBranchMaster = new Array();
    //self.HeadSources = ko.observableArray();
    //self.SubHeadSources = ko.observableArray();

    self.ReceiptHeadAmountList = ko.observableArray([]);
    self.TotalAmountInWords = ko.observable();
    self.ActivePage = ko.observable();

    self.ApproverOptionDropDownList = ko.observableArray(
        [
            { Text: "APPROVED", Value: 1 },
            { Text: "REJECTED", Value: 2 }
        ]
    );

    self.InitializeBasicData = function () {
        self.ActivePage("Manage");
        self.BindFinancialYearDropDownList();
        self.BindDepartmentDropDownList();
        self.BindBankDropDownList();
        self.BindBankBranchDropDownList();
        self.BindPaymentModeDropDown();

        //self.BindReceiptIncomeKendoGrid();
        self.InitializeKendoPopupWindow();
    };

    self.InitializeDetailPage = function (id) {
        self.ActivePage("Detail");
        self.BindChallanReceiptDetail(id);
        //self.BindReceiptHeadDetail(id);
        self.InitializeKendoPopupWindow();
    };

    self.InitializeEditPage = function (id) {
        self.ActivePage("Edit");
        self.BindChallanReceiptDetail(id);
        self.BindReceiptTypeDropDownList();
        self.BindReceiptHeadDropDownList();
        self.InitializeKendoPopupWindow();
    };

    self.DisplayReceiptKendoGridColumn = function (item) {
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

    self.BindChallanReceiptDetail = function (id) {
        if (id != undefined && id != '' && id != null) {
            Common.Ajax('GET', '/Receipt/GetReceiptIncomeDetialsByReceiptIncomeId', { ReceiptIncomeId: id }, 'json', self.BindingChallanReceiptSuccessResponse);
        }
        else {
            //self.IsChallanExist(false);
            //self.CancelChallanEditing();
            //to do
        }
    };

    self.BindingChallanReceiptSuccessResponse = function (response) {
        ko.mapping.fromJS(response, {}, self.ReceiptVM);
        ko.mapping.fromJS(response.ReceiptTransactionList, {}, self.ReceiptHeadAmountList);
        self.DisplayReceiptKendoGridColumn(response.ChallanTypeId);
        self.TotalAmountInWords(UtilityJS.INRInWords(response.ChallanAmount) + " Only");

        var _aclength = response.BankAccountNo.length;

        var spoint = _aclength - 4;
        var _endchar = response.BankAccountNo.substring(spoint, _aclength);
        var newaccount = "";
        for (var i = 0; i <= spoint; i++) {
            newaccount = newaccount + "*";
        }
        newaccount = newaccount + _endchar;
        self.ReceiptVM().AccountNo(newaccount);
    };

    self.InitializeKendoPopupWindow = function () {
        $('.kendo-popup-window').kendoWindow({
            modal: true,
            title: "NOIDA CHALLAN",
            position: {
                top: 60, // or "100px"
                left: "15%"
            },
            visible: false,
            width: "70%"
        });
    };

    self.DisplayOriginalChallan = function () {
        if (self.ActivePage() == "Detail" || self.ActivePage() == "Edit") {
            $("#divChallanBody2").html(self.ReceiptVM().HtmlContent());
            $(".kendo-popup-window").data("kendoWindow").open();
            $(".kendo-popup-window").data("kendoWindow").center();
            $('.kendo-popup-window').animate({ scrollTop: "0px" });
        }
    };

    self.BindFinancialYearDropDownList = function () {
        jQuery("#FinancialYearDropDownList").kendoDropDownList({
            "dataBound": self.FinancialYearDataBoundEvent,
            "change": self.SearchReceiptIncomeKendoGrid,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetFinancialYearListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "FYYearCode",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "Id",
            "optionLabel": "--select--"
        });
    };

    self.FinancialYearDataBoundEvent = function (e) {
        if (e.sender != undefined) {
            var FY = e.sender.dataSource._data.find(x => x.IsCurrentFinancialYear == true);
            self.ReceiptVM().FinancialYearId(FY.Id);
            self.ReceiptVM().FinancialYear(FY.FYYearCode);
            jQuery("#FinancialYearDropDownList").data("kendoDropDownList").value(FY.Id);
            jQuery("#FinancialYearDropDownList").data("kendoDropDownList").text(FY.FYYearCode);
            self.SearchReceiptIncomeKendoGrid();
        }
    };

    self.BindDepartmentDropDownList = function () {
        jQuery("#DepartmentId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetDepartmentListAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Department", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindBankDropDownList = function () {
        jQuery("#BankId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetBankListAsDataSource", } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "BankName", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindBankBranchDropDownList = function () {
        jQuery("#BranchId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetBanksBranchListAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "BranchName", "dataValueField": "BanksBranchCode", "filter": "contains", "optionLabel": "---select---",
            "cascadeFrom": "BankId", "cascadeFromField": "BankId"
        });
    };

    self.BindPaymentModeDropDown = function () {
        jQuery("#PaymentModeDropDownList").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": { "url": "/Common/GetDropDownListByTypeAsDataSource", "data": { "FilterType": "Configuration", "Type": "PAYMENT_MODE" } }
                },
                "pageSize": 80, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text",
            "dataValueField": "Id",
            "optionLabel": "--Select--",
            "filter": "contains",
            "height": 290,
            "minLength": 3
        });
    };

    self.BindReceiptTypeDropDownList = function () {
        jQuery("#ReceiptTypeId").kendoDropDownList({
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

    self.BindReceiptHeadDropDownList = function () {
        jQuery("#ReceiptHeadId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetChallanReceiptSubHeadAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---",
            "cascadeFrom": "ReceiptTypeId", "cascadeFromField": "RefId"
        });
    };

    self.TransactionVM().ReceiptHeadId.subscribe(function () {
        self.TransactionVM().ReceiptType($('#ReceiptTypeId').data("kendoDropDownList").text());
        self.TransactionVM().ReceiptHead($('#ReceiptHeadId').data("kendoDropDownList").text());
    });

    self.AddReceiptHeadAmount = function (e) {
        var _rvm = self.TransactionVM();
        if (_rvm.ReceiptTypeId() == undefined || _rvm.ReceiptTypeId() == "") {
            alertify.error("Please select Receipt Type");
            return false;
        }
        else if (_rvm.ReceiptHeadId() == undefined || _rvm.ReceiptHeadId() == "") {
            alertify.error("Please select Receipt Head");
            return false;
        }
        else if (_rvm.HeadAmount() == undefined || _rvm.HeadAmount() == "") {
            alertify.error("Please Enter Head Amount");
            return false;
        }
        else {
            var _receipt = self.ReceiptHeadAmountList();
            var flag = true;

            if (_receipt != undefined && _receipt.length > 0) {
                $.each(_receipt, function (index) {
                    if (self.TransactionVM().ReceiptHeadId() == _receipt[index].ReceiptHeadId()) {
                        if (_receipt[index].ActionTypeId() == 1 || _receipt[index].ActionTypeId() == 2) {
                            flag = false;
                        }
                    }
                });
            }
            if (flag) {
                self.TransactionVM().ActionTypeId(2);
                self.TransactionVM().ReceiptType($('#ReceiptTypeId').data("kendoDropDownList").text());
                self.TransactionVM().ReceiptHead($('#ReceiptHeadId').data("kendoDropDownList").text());

                var receipt = new TransactionPrototype();
                ko.mapping.fromJS(self.TransactionVM(), {}, receipt);
                self.ReceiptHeadAmountList.push(receipt);
                self.TransactionVM(new TransactionPrototype());
                $('#ReceiptTypeId').data("kendoDropDownList").value('');
                //$('#ReceiptHeadId').data("kendoDropDownList").value('');
            }
            else {
                alertify.alert("RECEIPT TRANSACTION", $('#ReceiptHeadId').data("kendoDropDownList").text() + " already added.");
            }
        }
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

    self.CancelData = function () {
        window.location.href = "/Receipt/Landing";
    };

    self.BackButtonClickAction = function () {
        window.location.href = '/Receipt/Manage';
    };

    self.CancelChallanReceipt = function (id) {
        var _rcptId = self.ReceiptVM().ReceiptIncomeId();
        if (_rcptId != undefined && _rcptId != "") {
            var url = '/Receipt/CancelReceipt';
            var _obj = { Id: _rcptId };
            var dataToPost = ko.toJSON(obj);
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.CancelReceiptSuccessResponse);
        }
    };
    self.CancelReceiptSuccessResponse = function (response) {
        Common.DisplaySuccess('Receipt cancelled successfully. ');
        setTimeout(function () {
            window.location.href = "/Receipt/Search";
        }, 1000);
    };

    self.DownloadChallanReceipt = function () {
        window.location.href = '/Report/DownloadChallanReceiptByChallanId?id=' + self.ReceiptVM().ChallanId();
    };

    self.SearchReceiptIncomeKendoGrid = function () {
        if (self.ActivePage() == 'Manage') {
            $('#ReceiptIncomeKendoGrid').data('kendoGrid').dataSource.read();
        } 
    };

   
    self.SubmitReceiptTransaction = function () {
        if ($("#challan-content-area").validationEngine('validate', { validateNonVisibleFields: false })) {
            var url = '/Challan/UpdateChallanReceiptDetailById';
            //ko.mapping.fromJS(self.ChallanVM().TransactionHeadList, {}, self.ReceiptHeadAmountList);
            self.ReceiptVM().ReceiptTransactionList = self.ReceiptHeadAmountList;
            var dataToPost = ko.toJSON(self.ReceiptVM);
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SubmitTransationSuccessResponse);
        }
        else {
            $("#challan-content-area").validationEngine({});
        }
    };

    self.SubmitTransationSuccessResponse = function (response) {
        if (response != null) {
            alertify.message("Challan updated successfully.");
            //window.location.reload(true);
        }
        else {
            alertify.error("Network Error, try again later");
        }
    };

    //self.ReceiptGridDataBindingEvent = function (e) {
    //    for (var i = 0; i < this.columns.length; i++) {
    //        this.autoFitColumn(i);
    //    }
    //};

    //self.ReceiptGridDataBoundEvent = function (e) {
    //    this.expandRow(this.tbody.find("tr.k-master-row").first());
    //}

    //self.FilterReceiptSearchParameter = function () {
    //    return ko.toJS(self.ReceiptVM());
    //}

    self.PrintReceiptChallan = function () {
        var contents = document.getElementById("divChallanBody2").innerHTML;
        var frame1 = document.createElement('iframe');
        frame1.name = "frame1";
        frame1.style.position = "absolute";
        frame1.style.top = "-1000000px";
        document.body.appendChild(frame1);
        var frameDoc = frame1.contentWindow ? frame1.contentWindow : frame1.contentDocument.document ? frame1.contentDocument.document : frame1.contentDocument;
        frameDoc.document.open();
        frameDoc.document.write('<head><style>#divChallanBody {padding: 5px;font-size:9pt;}#authorityChallan {border: 1px solid black;padding: 5px;}.td-amount {padding-right: 30px;} .v-lbl{font-size:11pt;}.lbl-amount{font-size:9pt;}.h4-noida{margin-bottom:2px;font-size:14pt;}.h5-noida{margin-bottom:2px;}.h6-noida{margin-bottom:1px;}.h4-pmode{margin-bottom:2px;}td.w-40{width:40%;}td.w-35{width:35%;}td.w-5{width:5%;}td.w-20{width:20%;}</style>');
        frameDoc.document.write('</head><body style="">');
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

    //var detailExportPromises = [];

    //self.BindReceiptIncomeKendoGrid = function () {
    //    jQuery("#ReceiptIncomeKendoGrid").kendoGrid({
    //        "dataBinding": self.ReceiptGridDataBindingEvent,
    //        //"dataBound": self.ReceiptGridDataBoundEvent,
    //        "columns": [
    //            { "title": "Receipt Id", "headerAttributes": { "data-field": "ReceiptIncomeId", "data-title": "Receipt Id" }, "hidden": true, "field": "ReceiptIncomeId", "encoded": true },
    //            { "title": "Receipt Voucher No", "headerAttributes": { "data-field": "VoucherNo", "data-title": "Receipt Voucher No" }, "field": "VoucherNo", "encoded": true },
    //            { "title": "Receipt Date", "headerAttributes": { "data-field": "VoucherDate", "data-title": "Receipt Date" }, "field": "VoucherDate", "format": "{0:dd-MMM-yyyy}", "encoded": true },
    //            { "title": "Deposit Date", "headerAttributes": { "data-field": "DepositeDate", "data-title": "Deposit Date" }, "field": "DepositeDate", "format": "{0:dd-MMM-yyyy}", "encoded": true },
    //            { "title": "Clearence Date", "headerAttributes": { "data-field": "ClearanceDate", "data-title": "Clearence Date" }, "field": "ClearanceDate", "format": "{0:dd-MMM-yyyy}", "encoded": true },
    //            { "title": "Challan No", "headerAttributes": { "data-field": "ChallanNo", "data-title": "Challan No" }, "field": "ChallanNo", "encoded": true },
    //            { "title": "Party Name", "headerAttributes": { "data-field": "DepositorName", "data-title": "Party Name" }, "field": "DepositorName", "encoded": true },
    //            { "title": "Amount(₹)", "attributes": { "style": "text-align:right; " }, "headerAttributes": { "data-field": "ChallanAmount", "data-title": "Amount(₹)" }, "field": "ChallanAmount", "format": "{0:n}", "encoded": true },
    //            { "title": "Bank Name", "headerAttributes": { "data-field": "BankName", "data-title": "Bank Name" }, "field": "BankName", "encoded": true },
    //            { "title": "Payment Mode", "headerAttributes": { "data-field": "PaymentReceivedType", "data-title": "Payment Mode" }, "field": "PaymentReceivedType", "encoded": true },
    //            { "title": "Cheque/DD/RTGS No", "headerAttributes": { "data-field": "SourceReferenceNo", "data-title": "Cheque/DD/RTGS No" }, "field": "SourceReferenceNo", "encoded": true },
    //            { "title": "RId", "headerAttributes": { "data-field": "RegId", "data-title": "RId" }, "field": "RegId", "encoded": true },
    //            { "title": "Status", "headerAttributes": { "data-field": "IsEditable", "data-title": "Status" }, "template": "#if(IsEditable){#\u003cspan\u003eActive\u003c/span\u003e#}else{#\u003cspan\u003eCancelled\u003c/span\u003e#}#", "field": "IsEditable", "encoded": true },
    //            { "title": "Action", "headerAttributes": { "data-field": "ReceiptIncomeId", "data-title": "Action" }, "width": "110px", "template": "#if(IsEditable){#\u003ca href=\u0027/Receipt/History/${ReceiptIncomeId}\u0027\u003eView\u003c/a\u003e#}#", "field": "ReceiptIncomeId", "filterable": false, "encoded": true }
    //        ],
    //        "pageable": { "input": true, "refresh": true, "pageSizes": [10, 50, 100, 500], "buttonCount": 5 },
    //        "sortable": true, "filterable": true,
    //        //"excel": { "fileName": "ReceiptList.xlsx", "allPages": true, "filterable": true },
    //        "resizable": true, "scrollable": { "height": "200px" },
    //        //"toolbar": { "command": [{ "name": null, "attr": " type=\"button\"", "buttonType": "ImageAndText", "text": "Export to Excel" }] },
    //        "toolbar": ["excel"],
    //        "messages": { "noRecords": "No records available." },
    //        "dataSource": {
    //            "type": (function () { if (kendo.data.transports['aspnetmvc-ajax']) { return 'aspnetmvc-ajax'; } else { throw new Error('The kendo.aspnetmvc.min.js script is not included.'); } })(),
    //            "transport": { "read": { "url": "/Receipt/GetReceiptIncomeListAsDataSource", "data": self.FilterReceiptSearchParameter }, "prefix": "" },
    //            "pageSize": 10, "page": 1, "total": 0,
    //            "serverPaging": true, "serverSorting": true, "serverFiltering": true, "serverGrouping": true, "serverAggregates": true, "filter": [],
    //            "schema": {
    //                "data": "Data", "total": "Total", "errors": "Errors",
    //                "model": {
    //                    "id": "ReceiptIncomeId",
    //                    "fields": {
    //                        "Id": { "type": "number", "defaultValue": null }, "ReceiptId": { "type": "number", "defaultValue": null },
    //                        "SourceTypeId": { "type": "number", "defaultValue": null }, "ReceiptIncomeId": { "type": "number", "defaultValue": null },
    //                        "BankId": { "type": "number", "defaultValue": null }, "BranchId": { "type": "number", "defaultValue": null },
    //                        "DepartmentId": { "type": "number", "defaultValue": null }, "PaymentReceivedViaTypeId": { "type": "number", "defaultValue": null },
    //                        "SectorId": { "type": "number", "defaultValue": null }, "BlockId": { "type": "number", "defaultValue": null },
    //                        "FinancialYearId": { "type": "number", "defaultValue": null }, "RegId": { "type": "number", "defaultValue": null },
    //                        "PlotNoId": { "type": "number", "defaultValue": null }, "ModifiedBy": { "type": "number", "defaultValue": null },
    //                        "LedgerId": { "type": "number", "defaultValue": null }, "PaymentReceiveTypeId": { "type": "number", "defaultValue": null },
    //                        "CreatedBy": { "type": "number", "defaultValue": null }, "OldReceiptId": { "type": "number", "defaultValue": null },
    //                        "DepositHeadId": { "type": "number", "defaultValue": null }, "SubDepositHeadId": { "type": "number", "defaultValue": null },
    //                        "ItemSlno": { "type": "number", "defaultValue": null }, "ReceiptHeadId": { "type": "number", "defaultValue": null },
    //                        "ReceiptSubheadId": { "type": "number", "defaultValue": null }, "SourceReferenceNo": { "type": "string" },
    //                        "VoucherNo": { "type": "string" }, "BankCode": { "type": "string" }, "BankName": { "type": "string" }, "BranchAddress": { "type": "string" },
    //                        "IFSC": { "type": "string" }, "AccountNo": { "type": "string" }, "Description": { "type": "string" }, "ChallanNo": { "type": "string" },
    //                        "DepartmentName": { "type": "string" }, "DepositorName": { "type": "string" }, "SectorName": { "type": "string" }, "BlockName": { "type": "string" },
    //                        "PlotName": { "type": "string" }, "GSTNo": { "type": "string" }, "ApplicantName": { "type": "string" }, "ApplicantAddress": { "type": "string" },
    //                        "TypeInfo": { "type": "string" }, "TypeDesc": { "type": "string" }, "PIMSReceiptStatus": { "type": "string" }, "FinancialYearCode": { "type": "string" },
    //                        "PaymentReceivedType": { "type": "string" }, "ReceiptHead": { "type": "string" }, "ReceiptSubHead": { "type": "string" }, "PropertyNo": { "type": "string" },
    //                        "LedgerAccountName": { "type": "string" }, "IsYearClosed": { "type": "boolean", "defaultValue": null }, "IsEditable": { "type": "boolean", "defaultValue": null },
    //                        "IsActive": { "type": "boolean", "defaultValue": null }, "ChallanAmount": { "type": "number", "defaultValue": null },
    //                        "TaxableAmount": { "type": "number", "defaultValue": null }, "CGSTPayableAmount": { "type": "number", "defaultValue": null },
    //                        "SGSTPayableAmount": { "type": "number", "defaultValue": null }, "IGSTPayableAmount": { "type": "number", "defaultValue": null },
    //                        "VoucherDate": { "type": "date", "defaultValue": null }, "DepositeDate": { "type": "date", "defaultValue": null },
    //                        "CreatedOn": { "type": "date", "defaultValue": null }, "ModifiedOn": { "type": "date", "defaultValue": null },
    //                        "ClearanceDate": { "type": "date", "defaultValue": null }, "StartDate": { "type": "date", "defaultValue": null },
    //                        "EndDate": { "type": "date", "defaultValue": null }
    //                    }
    //                }
    //            }
    //        },
    //        "detailInit": self.BindReceiptIncomeNestedKendoGrid,
    //        "dataBound": function () {
    //            detailExportPromises = [];
    //        },
    //        excelExport: function (e) {
    //            // prevent saving the file because we will update the workbook
    //            e.preventDefault();

    //            var workbook = e.workbook;

    //            // Export all detail grids
    //            $("#ReceiptIncomeKendoGrid [data-role=grid]").each(function () {
    //                $(this).data("kendoGrid").saveAsExcel();
    //            });

    //            // wait for all detail grids to finish exporting
    //            $.when.apply(null, detailExportPromises).then(function () {
    //                // get the export results
    //                var detailExports = $.makeArray(arguments);

    //                /*
    //                   need to recalculate the master row indexes of each export
    //                   everytime you click expand in the master grid, the master row indexes are recalculated by Kendo
    //                   e.g. you expand row 4 (which will display a grid with 6 rows), then you expand row 1 (which will display a grid with 12 rows)
    //                   when you do this, the index of "row 4" is updated with 4 + 12. So the new index of "row 4" is actually 16
    //                */

    //                // first we need to create a copy of the original values, otherwise every subsequent export will have the already updated rows and it will try to update again
    //                for (var i = 0; i < detailExports.length; i++)
    //                    detailExports[i].newMasterRowIndex = detailExports[i].masterRowIndex;

    //                //commented by skumar
    //                for (var i = 1; i < detailExports.length; i++) {
    //                    if (!detailExports[i].isDetailGrid2) {
    //                        for (var j = 0; j < i; j++) {
    //                            if (detailExports[i].newMasterRowIndex <= detailExports[j].newMasterRowIndex) {
    //                                detailExports[j].newMasterRowIndex = detailExports[j].newMasterRowIndex + detailExports[i].sheet.rows.length - 1; // -1 to discount header
    //                                if (detailExports[i].sheet.rows[detailExports[i].sheet.rows.length - 1].type == "footer")
    //                                    detailExports[j].newMasterRowIndex = detailExports[j].newMasterRowIndex - 1
    //                            }
    //                        }
    //                    }
    //                }

    //                // sort by masterRowIndex
    //                detailExports.sort(function (a, b) {
    //                    return a.newMasterRowIndex - b.newMasterRowIndex;
    //                });

    //                // merge the detail export sheet rows with the master sheet rows
    //                var rowCount = 0;
    //                for (var i = 0; i < detailExports.length; i++) {
    //                    // we need to recalculate the masterRowIndex everytime because the detailGrid2 should be inserted "in the middle" of the detailGrid
    //                    // and not simply after it as you would normally do when you have only two grids
    //                    var masterRowIndex = rowCount + detailExports[i].newMasterRowIndex + 1; // +1 to compensate for the header row

    //                    var sheet = detailExports[i].sheet;

    //                    if (sheet.rows[sheet.rows.length - 1].type == "footer")
    //                        sheet.rows.splice(-1, 1); // don't export the footer

    //                    if (detailExports[i].isDetailGrid2) {
    //                        // prepend two empty cells to each row
    //                        for (var ci = 0; ci < sheet.rows.length; ci++) {
    //                            if (sheet.rows[ci].cells[0].value) {
    //                                sheet.rows[ci].cells.unshift({});
    //                                sheet.rows[ci].cells.unshift({});
    //                            }
    //                            for (var cellIndex = 2; cellIndex < sheet.rows[ci].cells.length; cellIndex++) {
    //                                var colTitle = sheet.rows[ci].cells[cellIndex].value;
    //                                sheet.rows[ci].cells[cellIndex].background = "#C7D4E9";
    //                            }
    //                        }
    //                        rowCount = rowCount + sheet.rows.length;
    //                    }
    //                    else {

    //                        // prepend an empty cell to each row
    //                        for (var ci = 0; ci < sheet.rows.length; ci++) {
    //                            if (sheet.rows[ci].cells[0].value) {
    //                                sheet.rows[ci].cells.unshift({});
    //                            }
    //                            for (var cellIndex = 1; cellIndex < sheet.rows[ci].cells.length; cellIndex++) {
    //                                var colTitle = sheet.rows[ci].cells[cellIndex].value;
    //                                sheet.rows[ci].cells[cellIndex].background = "#CEE3F6";
    //                            }
    //                        }
    //                        rowCount = rowCount + 1;
    //                    }

    //                    // insert the detail sheet rows in the correct place
    //                    [].splice.apply(workbook.sheets[0].rows, [masterRowIndex + 1, 0].concat(sheet.rows));
    //                }

    //                // update the indexes of the rows so they are exported correctly
    //                for (var i = 0; i < workbook.sheets[0].rows.length; i++) {
    //                    workbook.sheets[0].rows[i].index = i;
    //                }

    //                // save the workbook
    //                kendo.saveAs({
    //                    dataURI: new kendo.ooxml.Workbook(workbook).toDataURL(),
    //                    fileName: "ExportR.xlsx"
    //                })
    //            });
    //        }
    //    });
    //}

    //self.BindReceiptIncomeNestedKendoGrid = function (e) {
    //    // initiallize a new jQuery Deferred http://api.jquery.com/jQuery.Deferred/
    //    var deferred = $.Deferred();

    //    // get the index of the master row
    //    var masterRowIndex = e.masterRow.index(".k-master-row");

    //    // add the deferred to the list of promises
    //    detailExportPromises.push(deferred);

    //    $("<div />").appendTo(e.detailCell).kendoGrid({
    //        columns: [
    //            { field: "ReceiptSubHead" },
    //            { field: "TaxableAmount" },
    //            { field: "CGSTPayableAmount" },
    //            { field: "SGSTPayableAmount" },
    //            { field: "IGSTPayableAmount" }
    //        ],
    //        dataSource: {
    //            "transport": { "read": { "url": "/Receipt/GetReceiptIncomeDetailByReceiptIdAsDataSource", "data": { "ReceiptIncomeId": e.data.ReceiptIncomeId } }, "prefix": "" },
    //            serverPaging: true,
    //            serverSorting: true,
    //            serverFiltering: true,
    //            filter: { field: "ReceiptIncomeId", operator: "eq", value: e.data.ReceiptIncomeId },
    //            "schema": {
    //                "data": "Data", "total": "Total", "errors": "Errors",
    //                "model": {
    //                    "id": "ReceiptIncomeId",
    //                    "fields": {
    //                        "Id": { "type": "number", "defaultValue": null }, "ReceiptId": { "type": "number", "defaultValue": null },
    //                        "SourceTypeId": { "type": "number", "defaultValue": null }, "ReceiptIncomeId": { "type": "number", "defaultValue": null },
    //                        "BankId": { "type": "number", "defaultValue": null }, "BranchId": { "type": "number", "defaultValue": null },
    //                        "DepartmentId": { "type": "number", "defaultValue": null }, "PaymentReceivedViaTypeId": { "type": "number", "defaultValue": null },
    //                        "SectorId": { "type": "number", "defaultValue": null }, "BlockId": { "type": "number", "defaultValue": null },
    //                        "FinancialYearId": { "type": "number", "defaultValue": null }, "RegId": { "type": "number", "defaultValue": null },
    //                        "PlotNoId": { "type": "number", "defaultValue": null }, "ModifiedBy": { "type": "number", "defaultValue": null },
    //                        "LedgerId": { "type": "number", "defaultValue": null }, "PaymentReceiveTypeId": { "type": "number", "defaultValue": null },
    //                        "CreatedBy": { "type": "number", "defaultValue": null }, "OldReceiptId": { "type": "number", "defaultValue": null },
    //                        "DepositHeadId": { "type": "number", "defaultValue": null }, "SubDepositHeadId": { "type": "number", "defaultValue": null },
    //                        "ItemSlno": { "type": "number", "defaultValue": null }, "ReceiptHeadId": { "type": "number", "defaultValue": null },
    //                        "ReceiptSubheadId": { "type": "number", "defaultValue": null }, "SourceReferenceNo": { "type": "string" },
    //                        "VoucherNo": { "type": "string" }, "BankCode": { "type": "string" }, "BankName": { "type": "string" }, "BranchAddress": { "type": "string" },
    //                        "IFSC": { "type": "string" }, "AccountNo": { "type": "string" }, "Description": { "type": "string" }, "ChallanNo": { "type": "string" },
    //                        "DepartmentName": { "type": "string" }, "DepositorName": { "type": "string" }, "SectorName": { "type": "string" }, "BlockName": { "type": "string" },
    //                        "PlotName": { "type": "string" }, "GSTNo": { "type": "string" }, "ApplicantName": { "type": "string" }, "ApplicantAddress": { "type": "string" },
    //                        "TypeInfo": { "type": "string" }, "TypeDesc": { "type": "string" }, "PIMSReceiptStatus": { "type": "string" }, "FinancialYearCode": { "type": "string" },
    //                        "PaymentReceivedType": { "type": "string" }, "ReceiptHead": { "type": "string" }, "ReceiptSubHead": { "type": "string" }, "PropertyNo": { "type": "string" },
    //                        "LedgerAccountName": { "type": "string" }, "IsYearClosed": { "type": "boolean", "defaultValue": null }, "IsEditable": { "type": "boolean", "defaultValue": null },
    //                        "IsActive": { "type": "boolean", "defaultValue": null }, "ChallanAmount": { "type": "number", "defaultValue": null },
    //                        "TaxableAmount": { "type": "number", "defaultValue": null }, "CGSTPayableAmount": { "type": "number", "defaultValue": null },
    //                        "SGSTPayableAmount": { "type": "number", "defaultValue": null }, "IGSTPayableAmount": { "type": "number", "defaultValue": null },
    //                        "VoucherDate": { "type": "date", "defaultValue": null }, "DepositeDate": { "type": "date", "defaultValue": null },
    //                        "CreatedOn": { "type": "date", "defaultValue": null }, "ModifiedOn": { "type": "date", "defaultValue": null },
    //                        "ClearanceDate": { "type": "date", "defaultValue": null }, "StartDate": { "type": "date", "defaultValue": null },
    //                        "EndDate": { "type": "date", "defaultValue": null }
    //                    }
    //                }
    //            }
    //        },
    //        excelExport: function (e) {
    //            // prevent saving the file
    //            e.preventDefault();

    //            // resolve the deferred
    //            deferred.resolve({
    //                masterRowIndex: masterRowIndex,
    //                sheet: e.workbook.sheets[0]
    //            });
    //        }
    //    });
    //}
};