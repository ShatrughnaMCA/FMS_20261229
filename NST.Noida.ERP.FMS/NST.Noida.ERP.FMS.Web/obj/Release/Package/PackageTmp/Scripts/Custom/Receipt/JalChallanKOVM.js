var ChallanPrototype = function () {
    self = this;
    self.Id = ko.observable();
    self.ChallanId = ko.observable();
    self.ChallanNo = ko.observable();
    self.ChallanTypeId = ko.observable("1");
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
    self.EmployeeName = ko.observable();
    self.ConsumerNumber = ko.observable();
    self.BillStartDate = ko.observable();
    self.BillEndDate = ko.observable();

    self.ActionType = ko.observable();
    self.ActionTypeId = ko.observable();
    self.ReturnType = ko.observable();
    self.ReturnTypeId = ko.observable();
    self.FilterType = ko.observable();

    self.IsVerified = ko.observable();
    self.IsActive = ko.observable();
    self.IsRegistered = ko.observable("1");
    self.IsEmployeeChallan = ko.observable("1");

    self.PaymentMode = ko.observable("DD/Cash/Fund Transfer");
    self.ChallanTransList = ko.observable([]);
};

var ChallanReceiptPrototype = function () {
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
}

var RegistrationType = function () {
    return [
        { Name: "Yes", IsSelected: ko.observable(true) },
        { Name: "No", IsSelected: ko.observable(false) }
    ];
}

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
    self.HeaderText = ko.observable("Property Details");
    self.RidLabelText = ko.observable("Registration Id");
    self.PropertyLabelText = ko.observable("Do you have Registration Id?");

    self.Challan = ko.observable(new ChallanPrototype());
    self.Receipt = ko.observable(new ChallanReceiptPrototype());

    self.ChallanTypeAR = ko.observableArray(new ChallanType());
   
    self.ReceiptHeadAmountList = ko.observableArray([]);

    self.IsOtherChallan = ko.computed(function () {
        if (self.Challan().ChallanTypeId() == "5") {
            return true;
        }
        else {
            return false;
        }
    });

    self.IsPropertyChallan = ko.computed(function () {
        return self.Challan().ChallanTypeId() == "4" ? "di-none" : "";
    });

    self.IsSalaryAndBillChallan = ko.computed(function () {
        return self.Challan().ChallanTypeId() != "4" ? "di-none" : "";
    });

    self.IsEmployeeBasedChallan = ko.computed(function () {
        //return (self.Challan().ChallanTypeId() == "4" && self.Challan().IsRegistered() == "0") ? true : false;
        if (self.Challan().ChallanTypeId() == "4") {
            if (self.Challan().IsRegistered() == "1") {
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

    self.IsJalChallan = ko.computed(function () {
        return self.Challan().ChallanTypeId() == "2" ? "" : "di-none";
    });

    self.BindPrimaryData = function (Id) {
        if (isNaN(Id)) {
            Id = Id();
        }

        self.BindRidDropDownList(Id);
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

        $("#ReceiptKendoGrid").data("kendoGrid").hideColumn(0);
    };

    self.DisplayReceiptColumn = function (challanType) {
        if (challanType == "4") {
            $("#ReceiptKendoGrid").data("kendoGrid").showColumn(0);
        }
        else {
            var d = $("#ReceiptKendoGrid").data("kendoGrid");
            if (d != undefined) {
                $("#ReceiptKendoGrid").data("kendoGrid").hideColumn(0);
            }
        }
    }

    self.Challan().IsRegistered.subscribe(function (item) {
        if (self.Challan().ChallanTypeId() == "4") {
            if (item == "1") {
                $('#Rid').data("kendoDropDownList").enable(true);
            }
            else {
                if (item != undefined) {
                    $('#Rid').data("kendoDropDownList").enable(false);
                }
            }
        }
    });

    self.Challan().IsEmployeeChallan.subscribe(function (item) {
        if (self.Challan().ChallanTypeId() == "4") {
            if (item == "1") {
                $('.col-register').css("display", "block");
                $("#ReceiptKendoGrid").data("kendoGrid").showColumn(0);
            }
            else {
                $('.col-register').css("display", "none");
                $("#ReceiptKendoGrid").data("kendoGrid").hideColumn(0);
            }
        }
    });

    self.Challan().ChallanTypeId.subscribe(function (item) {
        if (item == "1") {
            self.HeaderText("Property Details");
            self.RidLabelText("Registration Id");
            self.PropertyLabelText("Do you have Registration Id?");
            self.IsJalChallan();
        }
        else if (item == "2") {
            self.HeaderText("Consumer Details");
            self.RidLabelText("Consumer Id");
            self.PropertyLabelText("Do you have Consumer Id?");
            self.IsJalChallan();
        }
        else if (item == "3") {
            self.HeaderText("Allocation Details");
            self.RidLabelText("Allocation Id");
            self.PropertyLabelText("Do you have Allocation Id?");
        }
        else if (item == "4") {
            self.HeaderText("Cheque Details");
            self.RidLabelText("Employee Code");
            self.PropertyLabelText("Do you have Employee Id?");

            if (self.Challan().IsRegistered() == "1") {              
                $("#ReceiptKendoGrid").data("kendoGrid").showColumn(0);
            }
            else {
                $("#ReceiptKendoGrid").data("kendoGrid").hideColumn(0);
            }

            self.Challan().DepartmentId(80);
            self.Challan().Department("Salary And Bill");
        }
        else {
            self.HeaderText("Property Details");
            self.RidLabelText("Registration Id");
            self.PropertyLabelText("Do you have Registration Id?");
            $("#ReceiptKendoGrid").data("kendoGrid").hideColumn(0);
        }
        self.DisplayReceiptColumn(item);
        self.BindRidDropDownList(item);
    });

    self.BindRidDropDownList = function (typeId) {
        var filterType = (typeId == 1 ? "RID" : (typeId == 2 ? "Jal" : (typeId == 3 ? "GA" : (typeId == 4 ? "Employee" : "Other"))));
        jQuery("#Rid").kendoDropDownList({
            "change": self.RegistrationIdChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Challan/GetRegistrationIdListAsDataSource",
                        //"data": FilterChallanType
                        "data": { "TypeId": typeId, FilterType: filterType }
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.RegistrationIdChangeEvent = function(e) {
        e.preventDefault();
        var item = e.sender._cascadedValue;
        var challanTypeId = viewModel.Challan().ChallanTypeId();
        var actionType = viewModel.Challan().IsRegistered() == false ? "UnRegistered" : "Registered";

        if (item != undefined && item != '' && item != null) {
            Common.Ajax('GET', '/Common/GetApplicantDetailForChallanById', { ActionType: actionType, ChallanTypeId: challanTypeId, RegistrationId: item }, 'json', PropertyBindingSuccessHandler);
            function PropertyBindingSuccessHandler(response) {
                ko.mapping.fromJS(response, {}, viewModel.Challan);
                $('#SectorId').data("kendoDropDownList").value(response.SectorId);
                $('#BlockId').data("kendoDropDownList").value(response.BlockId);
                $('#DepartmentId').data("kendoDropDownList").value(response.DepartmentId);
                viewModel.Challan().IsRegistered("1");
                viewModel.Challan().PaymentMode("DD/Cash/Fund Transfer");
                //kendo.ui.progress(windowWidget, false);
            }
        }
        else {
            //kendo.ui.progress(windowWidget, false);
        }
    }

    self.BindSectorDropDownList = function (sector) {
        jQuery("#SectorId").kendoDropDownList({
            //"change": ChangeRegistrationIdEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Common/GetDropDownListByTypeAsDataSource",
                        //"data": FilterChallanType
                        "data": { "FilterType": "Sector" }
                    }
                },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    }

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
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    }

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

    self.BindReceiptHeadDropDownList = function () {
        jQuery("#ReceiptHeadId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Common/GetChallanReceiptHeadAsDataSource",
                        //"data": FilterChallanType
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    }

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
    }

    self.Receipt().ReceiptSubHeadId.subscribe(function () {
        self.Receipt().ReceiptHead($('#ReceiptHeadId').data("kendoDropDownList").text());
        self.Receipt().ReceiptSubHead($('#ReceiptSubHeadId').data("kendoDropDownList").text());
        //self.Challan().ReceiptHead($('#ReceiptHeadId').data("kendoDropDownList").text());
        //self.Challan().ReceiptSubHead($('#ReceiptSubHeadId').data("kendoDropDownList").text());
    });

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
    }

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
            "cascadeFrom": "BankId","cascadeFromField": "BankId"
        });
    }

    self.BranchIdChangeEvent = function (e) {
        e.preventDefault();
        var item = e.sender._cascadedValue;
        var bdl = e.sender.dataSource._data.find(x => x.BranchId == item);
        self.Challan().AccountNo(bdl.AccountNumber);
        self.Challan().IFSCCode(bdl.IFSCcode);
        //alert(bdl.AccountNumber);
    }

    self.AddReceiptHeadAmount = function () {
        var tchalan = new ChallanReceiptPrototype();
        ko.mapping.fromJS(self.Receipt(), {}, tchalan);
        self.ReceiptHeadAmountList.push(tchalan);

        //var tchalan = new ChallanPrototype();
        //ko.mapping.fromJS(self.Challan(), {}, tchalan);
        //self.ReceiptHeadAmountList.push(tchalan);
    };

    self.RemoveReceiptHeadAmount = function (e) {
        self.ReceiptHeadAmountList.remove(e);
    }

    self.SaveChallan = function () {
        //var dataToPost = ko.toJSON({
        //    PartyMasterVM: self.VendorDetail,
        //    ProjectOrderVM: self.ProjectVM
        //});
        var eflag = self.Challan().IsEmployeeChallan() == "1" ? true : false;
        var rflag = self.Challan().IsRegistered() == "1" ? true : false;
        self.Challan().IsRegistered(rflag);
        self.Challan().IsEmployeeChallan(eflag);
        ko.mapping.fromJS(self.ReceiptHeadAmountList, {}, self.Challan().ChallanTransList);
        var request = $.ajax({
            url: '/Common/SaveAndGenerateChallan',
            data: ko.toJSON(self.Challan()),
            contentType: 'application/json; charset=utf-8',
            method: 'POST',
            type: 'POST',
            success: function (response) {
                if (response.ReturnType == "SUCCESS") {
                    //alertify.alert("Challan Info", "Challan updated successfully.", function () { window.location.reload(true); });
                    $("#divChallanBody").html(response.HtmlContent);
                    $('#divPrintChallan').modal('show');
                }
                else {
                    alertify.error("Challan is not updated, try again.");
                }
            },
            error: function () {
                alertify.error("Network Error, try again.");
            }
        });
    }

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
    }

    self.FilterRegistrationId = function () {
        return { Rid: 0 };
    }

}


