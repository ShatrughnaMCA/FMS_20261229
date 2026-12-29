var ChallanPrototype = function () {
    self = this;
    self.Id = ko.observable();
    self.ChallanId = ko.observable();
    self.ChallanNo = ko.observable();
    self.ChallanTypeId = ko.observable("1");
    self.ChallanType = ko.observable();
    self.RegistrationId = ko.observable();
    self.DepartmentId = ko.observable();
    self.Department = ko.observable();
    self.DivisionId = ko.observable();
    self.Division = ko.observable();
    self.SectorId = ko.observable();
    self.BlockId = ko.observable();
    self.Sector = ko.observable();
    self.Block = ko.observable();
    self.PlotNo = ko.observable();
    self.CategoryType = ko.observable();
    self.CategoryTypeId = ko.observable();
    self.PropertyType = ko.observable();
    self.PropertyTypeId = ko.observable();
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
    self.BankAccountNumber = ko.observable();
    self.VirtualAccountNo = ko.observable();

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
    self.EmployeeName = ko.observable();
    self.ConsumerNumber = ko.observable();
    self.StartDate = ko.observable(new Date());
    self.EndDate = ko.observable(new Date());
    self.DueDate = ko.observable();
    self.FinancialYear = ko.observable();

    self.ConsumerType = ko.observable();
    self.ConnectionType = ko.observable();
    self.PipeSize = ko.observable();
    self.BillPeriod = ko.observable();
    self.JalChallanId = ko.observable();
    self.BillEndDate = ko.observable();
    self.PaymentDueDate = ko.observable();

    self.ActionType = ko.observable("LOCALHOST");
    self.ActionTypeId = ko.observable();
    self.ReturnType = ko.observable();
    self.ReturnTypeId = ko.observable();
    self.FilterType = ko.observable();

    self.IsVerified = ko.observable();
    self.IsActive = ko.observable();
    self.IsRegistered = ko.observable("1");
    self.IsEmployeeChallan = ko.observable("1");

    self.ReceiptRefId = ko.observable();
    self.TransactionId = ko.observable();
    self.Description = ko.observable();
    self.ChallanDate = ko.observable();
    self.ReceiptDate = ko.observable();
    self.DepositDate = ko.observable();
    self.ClearanceDate = ko.observable();

    self.PaymentMode = ko.observable("DD/Cash/Fund Transfer");
    self.ReceiptTransactionList = ko.observable([]);
};

var TransactionPrototype = function () {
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
    self.SGSTAmount = ko.observable();
    self.CGSTAmount = ko.observable();
    self.IGSTAmount = ko.observable();
    self.IsActive = ko.observable();
    self.ActionType = ko.observable();
    self.ActionTypeId = ko.observable();
    self.EmployeeCode = ko.observable();
    self.EmployeeName = ko.observable();
    self.ReferenceId = ko.observable();
    self.Remarks = ko.observable();
};

var ChallanViewModel = function () {
    var self = this;
    self.HeaderText = ko.observable("Property Details");
    self.RidLabelText = ko.observable("Registration Id");
    self.PropertyLabelText = ko.observable("Do you have Registration Id?");

    self.ChallanVM = ko.observable(new ChallanPrototype());
    self.ReceiptVM = ko.observable(new TransactionPrototype());

    self.ReceiptHeadAmountList = ko.observableArray([]);

    self.TotalAmountInWords = ko.observable();

    self.FinancialYear = ko.observable();
    self.ActivePage = ko.observable();

    self.RegistrationTypeList = ko.observable(
        [
            { Name: "YES", IsSelected: ko.observable(true) },
            { Name: "NO", IsSelected: ko.observable(false) }
        ]
    );

    self.ChallanTypeDropDownList = ko.observableArray(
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
        if (self.ChallanVM().ChallanTypeId() == "5") {
            return true;
        }
        else {
            return false;
        }
    });

    //self.IsPropertyChallan = ko.computed(function () {
    //    return self.ChallanVM().ChallanTypeId() == "4" ? "di-none" : "";
    //});

    //self.IsSalaryAndBillChallan = ko.computed(function () {
    //    return self.ChallanVM().ChallanTypeId() != "4" ? "di-none" : "";
    //});

    self.IsEmployeeBasedChallan = ko.computed(function () {
        if (self.ChallanVM().ChallanTypeId() == "4") {
            if (self.ChallanVM().IsRegistered() == "1") {
                return true;
            }
            else {
                return false;
            }
        }
        else {
            return false;
        }
    });

    self.InitializeManageChallanPage = function () {
        self.ActivePage("ManageChallan");
        self.InitializeKendoPopupWindow();
        self.BindCurrentFinancialYear();  
        self.BindFinancialYearDropDownList();
        self.BindDepartmentDropDownList();  
        self.BindBankDropDownList();
        self.BindBankBranchDropDownList();

        //var _dueDate = new Date();
        //_dueDate.setDate(_dueDate.getDate() - 7);
        //self.ChallanVM().EndDate(new Date());
        //self.ChallanVM().StartDate(_dueDate);
    };

    self.InitializeChallanEPage = function (id) {
        self.ActivePage("ChallanE");
        self.BindChallanReceiptDetail(id);
        //self.BindReceiptHeadDetail(id);
    };

    self.InitializeChallanVPage = function (id) {
        self.ActivePage("ChallanV");
        self.BindChallanReceiptDetail(id);
        //self.BindReceiptHeadDetail(id);
    };

    self.BindChallanReceiptDetail = function (id) {
        if (id != undefined && id != '' && id != null) {
            if (self.ActivePage() == "ChallanE") {
                Common.Ajax('GET', '/Receipt/GetReceiptChallanDetialsByChallanId', { ChallanId: id }, 'json', self.BindingChallanReceiptSuccessResponse);
            }
            else {
                Common.Ajax('GET', '/Receipt/GetReceiptChallanDetialsByReceiptIncomeId', { ReceiptId: id }, 'json', self.BindingChallanReceiptSuccessResponse);
            }
           
        }
        else {
            //self.IsChallanExist(false);
            //self.CancelChallanEditing();
            //to do
        }
    };

    self.BindingChallanReceiptSuccessResponse = function (response) {
        ko.mapping.fromJS(response, {}, self.ChallanVM);
        ko.mapping.fromJS(response.ReceiptTransactionList, {}, self.ReceiptHeadAmountList);
        self.DisplayReceiptKendoGridColumn(response.ChallanTypeId);
        self.TotalAmountInWords(UtilityJS.INRInWords(response.TotalAmount) + " Only");

        var _aclength = response.BankAccountNumber.length;

        var spoint = _aclength - 4;
        var _endchar = response.BankAccountNumber.substring(spoint, _aclength);
        var newaccount = "";
        for (var i = 0; i <= spoint; i++) {
            newaccount = newaccount + "*";
        }
        newaccount = newaccount + _endchar;
        self.ChallanVM().AccountNo(newaccount);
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

    self.BindReceiptHeadDetail = function (id) {
        if (id != undefined && id != '' && id != null) {
            Common.Ajax('GET', '/Receipt/GetPaidChallanReceiptHeadAsDataSource', { ChallanNo: id }, 'json', self.BindingReceiptHeadSuccessResponse);
        }
        else {
            self.ReceiptHeadAmountList([]);
        }
    };

    self.BindingReceiptHeadSuccessResponse = function (response) {
        ko.mapping.fromJS(response.Data, {}, self.ReceiptHeadAmountList);
    };

    self.CancelChallanReceipt = function (id) {
        var _rcptId = self.ChallanVM().ReceiptRefId();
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
        window.location.href = '/Report/DownloadChallanReceiptByChallanId?id=' + _receiptId;
    };

    self.ChallanOnBackAction = function () {
        window.location.href = '/Receipt/ManageChallan';
    };

    self.InitializeKendoPopupWindow = function () {
        $('.popup-window').kendoWindow({
            modal: true,
            title: "Noida Authority Challan",
            position: {
                top: 60, // or "100px"
                left: "15%"
            },
            visible: false,
            width: "70%"
        });
    };

    self.SearchButtonAction = function () {
        $('#ChallanKendoGrid').data("kendoGrid").dataSource.read();  
    };

    self.CancelButtonAction = function () {
        return false;
    };

    self.DownloadPaidChallanReport = function () {
        if ($('#DepartmentId').val() == "" || $('#DepartmentId').val() == undefined) {
            alertify.error("Please select Department");
            return false;
        }
        else if ($('#StartDate').val() == "" || $('#StartDate').val() == undefined) {
            alertify.error("Please select Start Date");
            return false;
        }
        else if ($('#EndDate').val() == "" || $('#EndDate').val() == undefined) {
            alertify.error("Please select End Date");
            return false;
        }
        else {
            window.location.href = "/Report/DownloadChallanReceiptReport?fycode=4" + "&departmentid=" + $('#DepartmentId').val() + "&sdate=" + $('#StartDate').val() + "&edate=" + $('#EndDate').val();
        }
    };
       
    self.BindCurrentFinancialYear = function () {
        $.get("/Common/GetFinanialYearListAsDataSource", function (data, status) {
            var currentFY = data.Data.find(x => x.IsCurrentFinancialYear == true).FYYearCode;
            var fyIndex = data.Data.findIndex(x => x.IsCurrentFinancialYear == true);
            self.ChallanVM().FinancialYear(currentFY);
            self.FinancialYear(currentFY);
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
            var FY = e.sender.dataSource._data.find(x => x.IsCurrentFinancialYear == true);
            //self.ChallanVM().FinancialYearId(FY.Id);
            self.ChallanVM().FinancialYear(FY.FYYearCode);
            jQuery("#FinancialYearDropDownList").data("kendoDropDownList").value(FY.FYYearCode);
            //self.SearchReceiptIncomeKendoGrid();
        }
    };
       
    self.BindDepartmentDropDownList = function () {
        jQuery("#DepartmentId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Common/GetDepartmentListAsDataSource"//,
                        //"data": { FilterType: "All" }
                    }
                },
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
                "transport": { "read": { "url": "/Common/GetBankListAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "BankName", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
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
        var bdl = e.sender.dataSource._data.find(x => x.BranchId == item);
        //self.ChallanVM().AccountNo(bdl.AccountNumber);
        //self.ChallanVM().IFSCCode(bdl.IFSCcode);
        //self.ChallanVM().BankName($('#BankId').data("kendoDropDownList").text());
        //self.ChallanVM().BranchName($('#BranchId').data("kendoDropDownList").text());
    };
      
    self.PrintReceiptChallan = function () {
        var contents = document.getElementById("divChallanBody").innerHTML;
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
    
};


