var PendingChallanPrototype = function () {
    var self = this;
    self.ChallanId = ko.observable();
    self.DepositDate = ko.observable();
    self.ClearanceDate = ko.observable();
    self.TotalAmount = ko.observable();
    self.PaymentMode = ko.observable("Payment Mode"); //from bank
    self.BankReferenceNo = ko.observable();
    self.Applicant = ko.observable();
    self.BankName = ko.observable();
    self.ReceiptDate = ko.observable();
    self.ReceiptRefNo = ko.observable();
    self.Description = ko.observable();
    self.Remarks = ko.observable();
    self.SourceReference = ko.observable();
    self.EntryDate = ko.observable();
    self.StatusId = ko.observable();
    self.IsActive = ko.observable();
    self.Narration = ko.observable();
    self.PayModeId = ko.observable();  //ERP
    self.FinancialYear = ko.observable();
};

var PendingChallanVVM = function () {
    var self = this;
    self.ChallanVM = ko.observable(new PendingChallanPrototype());

    self.PendingChallanList = ko.observableArray([]);
    self.ActivePage = ko.observable();
    //PendingChallan
    self.InitializePendingChallanPage = function () {
        self.ActivePage("PendingChallan");
        self.BindCurrentFinancialYear();
        self.BindFinancialYearDropDownList();
        self.BindPaymentModeDropDownList();
    };
    //Pending
    self.InitializePendingChallanPage = function () {
        self.ActivePage("Pending");
        self.BindCurrentFinancialYear();
        self.BindFinancialYearDropDownList();
        self.BindPendingChallanDropDownList();
        self.BindPaymentModeDropDownList();
    };

    self.BindCurrentFinancialYear = function () {
        $.get("/Common/GetFinancialYearListAsDataSource", function (data, status) {
            var currentFY = data.Data.find(x => x.IsCurrentFinancialYear == true).FYYearCode;
            //var fyIndex = data.Data.findIndex(x => x.IsCurrentFinancialYear == true);
            self.ChallanVM().FinancialYear(currentFY);  
        });
    };

    self.BindFinancialYearDropDownList = function () {
        jQuery("#FinancialYearDropDownList").kendoDropDownList({
            "dataBound": self.FinancialYearDropDownDataBoundEvent,
            //"change": self.SearchReceiptIncomeKendoGrid,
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
            "dataValueField": "FYYearCode",
            "optionLabel": "--select--"
        }); 
    };

    self.FinancialYearDropDownDataBoundEvent = function (e) {
        if (e.sender != undefined) {
            var _FY = e.sender.dataSource._data.find(x => x.IsCurrentFinancialYear == true);
            self.ChallanVM().FinancialYear(_FY.FYYearCode);
            jQuery("#FinancialYearDropDownList").data("kendoDropDownList").value(_FY.FYYearCode);
            //self.SearchReceiptIncomeKendoGrid();
        }
    };

    self.BindPendingChallanDropDownList = function () {
        jQuery("#PendingChallanDropDownList").kendoDropDownList({
            "change": self.PendingChallanDropDownListChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Receipt/GetPendingChallanInfoAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "ChallanId",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "ChallanId",
            "optionLabel": "--select--"
        });
    };

    self.PendingChallanDropDownListChangeEvent = function (e) {
        var _cid = e.sender._cascadedValue;
        var _Challan = jQuery("#PendingChallanDropDownList").data("kendoDropDownList").dataSource.data().find(x => x.ChallanId == _cid);
        ko.mapping.fromJS(_Challan, {}, self.ChallanVM);
    };

    self.BindPaymentModeDropDownList = function () {
        jQuery("#PaymentModeDropDownList").kendoDropDownList({
            "change": self.PaymentModeDropDownListChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": { "url": "/Common/GetFMSConfigurationListAsDataSource", data: {ConfigType: "PAYMENT_MODE"} } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "ConfigValue",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "ConfigId",
            "optionLabel": "--select--"
        });
    };

    self.PaymentModeDropDownListChangeEvent = function (e) {
        var _pmode = e.sender._cascadedValue;
        var _Config = jQuery("#PaymentModeDropDownList").data("kendoDropDownList").dataSource.data().find(x => x.ConfigId == _pmode);
        self.ChallanVM().PaymentMode(_Config.ConfigValue);
    };

    //self.BindTDSHead = function () {
    //    $.ajax({
    //        type: "GET",
    //        dataType: "Json",
    //        url: '/Payment/GetTaxDeductionCodeAsDataSource',
    //        success: function (response) {
    //            ko.mapping.fromJS(response.Data, {}, self.TDSVM);
    //        }
    //    });
    //};

    self.BindPendingChallanInfo = function () {
        Common.Ajax('GET', '/Receipt/GetHeadDetail', {}, 'json', BudgetAnnualVMSuccessHandler);
        function BudgetAnnualVMSuccessHandler(response) {
            //self.HeadSources(response.DepositHead);
            //self.SubHeadSources(response.SubDepositHead);

            //if (response.DepositHead != null) {
            //    ko.mapping.fromJS(response, {
            //        HeadDetailVMs: HeadDetailMapping
            //    }, self);
            //    Common.DisplaySuccess("Data loaded Successfully!");
            //}
            //else {

            //    self.HeadDetailVMs([new ReceiptsOther()]);
            //    Common.DisplaySuccess("No record found!");
            //}

        }
    };

    self.BindChallanKGridRowData = function (_Id) {  
        var _ExChallan = $("#PendingChallanK-Grid").data("kendoGrid").dataSource.data().find(x => x.Id == _Id);
        ko.mapping.fromJS(_ExChallan, {}, self.ChallanVM());
    };

    self.SavePendingChallan = function () {
        if ($("#challan-content").validationEngine('validate', { validateNonVisibleFields: false })) {
            var url = '/Receipt/SavePendingChallanInfo';
            //ko.utils.arrayForEach(self.HeadDetailVMs(), function (item) {
            //    self.AccountChartData().HeadDetailVMs().push(item)
            //});
            var dataToPost = ko.toJSON(self.ChallanVM());
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveReceiptSuccessResponse);
        }
        else {
            $("#AccountChart").validationEngine({});
        }
    };

    self.SaveReceiptSuccessResponse = function (response) {
        //ko.mapping.fromJS(response, {}, self.ChallanVM());
       
        Common.DisplaySuccess('Data saved successfully.');
        self.ChallanVM(new PendingChallanPrototype());
        $("#PendingChallanK-Grid").data("kendoGrid").dataSource.read();
        $("#PaymentModeDropDownList").data("kendoDropDownList").text('');
        //$("#PaymentModeDropDownList").data("kendoDropDownList").text('');
    };

    self.AddPendingChallan = function () { 
        var _rchallan = new PendingChallanPrototype();
        ko.mapping.fromJS(self.ChallanVM(), {}, _rchallan);
        self.PendingChallanList.push(_rchallan);
        self.ChallanVM(new PendingChallanPrototype());
        $("#PaymentModeDropDownList").data("kendoDropDownList").text('');
        $("#PendingChallanDropDownList").data("kendoDropDownList").text('');
        //$("#DepositDate").data("kendoDatePicker").value('');
        //$("#ClearanceDate").data("kendoDatePicker").value('');
        //$("#EntryDate").data("kendoDatePicker").value('');
    };

    self.SaveButtonAction = function () {
        if (self.PendingChallanList().length > 0) {
            var url = '/Receipt/SavePendingChallanReceipt';
            var dataToPost = ko.toJSON(self.PendingChallanList());
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveReceiptSuccessResponse);
        }
        else {
            alertify.error("Please add atleast one challan detail.");
        }
    };
    self.RemoveChallanDetail = function () {
        self.PendingChallanList.remove(this);
    };

    self.CancelButtonAction = function () {
        window.location.href = "/Receipt/Pending";
    };

    self.PrintChallanBody = function () {
        var contents = document.getElementById("challan-print-body").innerHTML;
        var frame1 = document.createElement('iframe');
        frame1.name = "frame1";
        frame1.style.position = "absolute";
        frame1.style.top = "-1000000px";
        document.body.appendChild(frame1);
        var frameDoc = frame1.contentWindow ? frame1.contentWindow : frame1.contentDocument.document ? frame1.contentDocument.document : frame1.contentDocument;
        frameDoc.document.open();
        //frameDoc.document.write('<style>.td-amount {padding-right: 30px;}#divChallanBody {padding: 5px;font-size:10pt;}#authorityChallan {border: 1px solid black;padding: 5px;} .h4-dept{margin-top:0px; margin-bottom:0px;}.h4-noida{margin-bottom:2px;}</style>');
        frameDoc.document.write('<style>.td-amount {padding-right: 30px;}#divChallanBody {padding: 5px;font-size:10pt;}#authorityChallan {border: 1px solid black;padding: 5px;} .v-lbl{font-size:11pt;}.lbl-amount{font-size:9pt;} .h4-noida{margin-bottom:2px;font-size:14pt;}.h5-noida{margin-bottom:2px;}.h6-noida{margin-bottom:1px;}.h4-pmode{margin-bottom:2px;td.w-60{max-width:60%;}td.w-35{max-width:35%;}td.w-10{max-width:10%;}td.w-30{max-width:30%;}tr.tr-top-border{border-top:1px solid black;}</style>');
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
};



