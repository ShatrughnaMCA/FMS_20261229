var ChallanPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.Rid = ko.observable();
    self.Department_Id = ko.observable();
    self.Bank_Id = ko.observable();
    self.Branch_Id = ko.observable();
    self.Sector_Id = ko.observable();
    self.Block_Id = ko.observable();

    self.Challan_Id = ko.observable();
    self.BankName = ko.observable();
    self.BranchName = ko.observable();
    self.Allottee = ko.observable();
    self.Content = ko.observable();
    self.DepartmentName = ko.observable();
    self.Sector = ko.observable();
    self.Block = ko.observable();
    self.Plot_No = ko.observable();
    self.Address = ko.observable();
    self.Mobile_No = ko.observable();
    self.Email = ko.observable();
    self.Account_Number = ko.observable();
    self.PAN = ko.observable();
    self.GST_No = ko.observable();
    self.PropertyNo = ko.observable();
    self.IFSCCode = ko.observable();
    self.ActionType = ko.observable();
    self.ReturnType = ko.observable();
    self.FilterType = ko.observable();
    self.ReferenceType = ko.observable();
    self.ReferenceId = ko.observable();
    self.ApplicantType = ko.observable();
    self.FinancialYear = ko.observable();

    self.ChequeDate = ko.observable();
    self.PayDueDate = ko.observable();
    self.StartDate = ko.observable(new Date());
    //self.StartDate = ko.observable();
    self.EndDate = ko.observable(new Date());

    self.FinancialYearCode = ko.observable();
};

var ChallanInfoVVM = function () {
    var self = this;
    self.ChallanVM = ko.observable(new ChallanPrototype());
    self.FinancialYearList = ko.observableArray([]);

    self.InitiateBindingData = function () {
        self.InitializeKendoPopupWindow();
        self.BindExFinancialYearDropDownList();
        self.BindCurrentFinancialYear();
        self.BindFinancialYearDropDownList();
        self.BindBankDropDownList();
        self.BindDepartmentDropDownList();

        //jQuery("#StartDate").kendoDatePicker({
        //    "format": "d-MMM-yyyy",
        //    "min": new Date(1900, 0, 1, 0, 0, 0, 0),
        //    "max": new Date(2099, 11, 31, 0, 0, 0, 0)
        //});

        //jQuery("#EndDate").kendoDatePicker({
        //    "format": "d-MMM-yyyy",
        //    "min": new Date(1900, 0, 1, 0, 0, 0, 0),
        //    "max": new Date(2099, 11, 31, 0, 0, 0, 0)
        //});

        //$("#ChallanKendoGrid").data("kendoGrid").dataSource.read();
        $(document).ready(function () {
            $("#ChallanKendoGrid").data("kendoGrid").dataSource.read();
        });
    };

    self.InitializeKendoPopupWindow = function () {
        $('.popup-window').kendoWindow({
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

    self.BindCurrentFinancialYear = function () {
        $.get("/Common/GetFinancialYearListAsDataSource", function (data, status) {
            var currentFY = data.Data.find(x => x.IsCurrentFinancialYear == true).FYYearCode;
            var fyIndex = data.Data.findIndex(x => x.IsCurrentFinancialYear == true);
            //self.ChallanVM().FinancialYear(currentFY);
            //self.ChallanVM().FinancialYearCode(currentFY);
            //$('#ExFinancialYearDropDownList').data("kendoDropDownList").value(currentFY);
        });
    };

    self.BindFinancialYearDropDownList = function () {
        jQuery("#FinancialYearDropDownList").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Common/GetFinancialYearListAsDataSource"
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "FYYearCode", "dataValueField": "FYYearCode", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindExFinancialYearDropDownList = function () {
        jQuery("#ExFinancialYearDropDownList").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Authority/GetExChallanFinancialYearListAsDataSource"
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Text", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindDepartmentDropDownList = function () {
        jQuery("#DepartmentId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Common/GetDropDownListByTypeAsDataSource",
                        "data": { "FilterType": "Department", "ReturnType": "All" }
                        //"url": "/Challan/GetDepartmentList",
                        //"data": { FilterType: "All" }
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindBankDropDownList = function () {
        jQuery("#BankId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Common/GetDropDownListByTypeAsDataSource",
                        "data": { "FilterType": "Bank" }
                        //"url": "/Challan/GetDepartmentList",
                        //"data": { FilterType: "All" }
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.ChallanVM().Bank_Id.subscribe(function (item) {
        jQuery("#BranchId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetDropDownListByTypeAsDataSource", "data": { "FilterType": "BankBranch", "TypeId": item } } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
        //$("#BranchId").data("kendoDropDownList").dataSource.read();
    });

    self.SearchChallanData = function () {
        $("#ChallanKendoGrid").data("kendoGrid").dataSource.read();
    };

    self.ResetData = function () {
        self.Challan(new ChallanJSVM());
        $('#ChallanId').val('');
        $('#BankId').data("kendoDropDownList").value('');
        $('#BranchId').data("kendoDropDownList") != undefined ? $('#BranchId').data("kendoDropDownList").value('') : $('#BranchId').val('');
        $('#DepartmentId').data("kendoDropDownList").value('');
        $('#StartDate').data("kendoDatePicker").value('');
        $('#EndDate').data("kendoDatePicker").value('');
    }

    self.CancelData = function () {
        window.location.href = "/Receipt/Landing";
    };

    self.LogoutClickAction = function () {
        window.location.href = "/Home/Logout";
    }

    self.DownloadChallanReceipt = function () {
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

    self.PrintNoidaChallan = function () {
        var contents = document.getElementById("challan-print-content").innerHTML;
        var frame1 = document.createElement('iframe');
        frame1.name = "frame1";
        frame1.style.position = "absolute";
        frame1.style.top = "-1000000px";
        document.body.appendChild(frame1);
        var frameDoc = frame1.contentWindow ? frame1.contentWindow : frame1.contentDocument.document ? frame1.contentDocument.document : frame1.contentDocument;
        frameDoc.document.open();
        //frameDoc.document.write('<style>.td-amount {padding-right: 30px;}#divChallanBody {padding: 5px;font-size:10pt;}#authorityChallan {border: 1px solid black;padding: 5px;} .h4-dept{margin-top:0px; margin-bottom:0px;}.h4-noida{margin-bottom:2px;}</style>');
        frameDoc.document.write('<head><style>#divChallanBody {padding: 5px;font-size:9pt;}#authorityChallan {border: 1px solid black;padding: 5px;}.td-amount {padding-right: 30px;} .v-lbl{font-size:11pt;} .lbl-amount{font-size:9pt;}.h4-noida{margin-bottom:2px;font-size:14pt;}.h5-noida{margin-bottom:2px;} .h6-noida{margin-bottom:1px;}.h4-pmode{margin-bottom:2px;}td.w-40{width:40%;}td.w-35{width:35%;}td.w-5{width:5%;}td.w-20{width:20%;}</style>');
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
