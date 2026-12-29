var ChallanPrototype = function () {
    self = this;
    self.Id = ko.observable();
    self.ConsumerNo = ko.observable();
    self.ChallanRefNo = ko.observable();
    self.ERPChallanId = ko.observable();
    self.JalChallanNo = ko.observable();
    self.ChallanTypeId = ko.observable("2");
    self.RegistrationId = ko.observable();
    self.DepartmentId = ko.observable(94);
    self.DepartmentName = ko.observable("JAL");
    self.DivisionId = ko.observable();
    self.Division = ko.observable();
    self.SectorId = ko.observable();
    self.SectorName = ko.observable();
    self.BlockId = ko.observable();
    self.BlockName = ko.observable();
    self.PlotFlatNo = ko.observable();

    self.FlatType = ko.observable();
    self.ConnectionType = ko.observable();
    self.ConnectionTypeId = ko.observable();
    self.Category = ko.observable();
    self.CategoryId = ko.observable();

    self.Applicant = ko.observable();
    self.Address = ko.observable();
    self.MobileNo = ko.observable();
    self.Email = ko.observable();
    self.AccountNo = ko.observable();
    self.GSTNo = ko.observable();

    self.PaymentMode = ko.observable("Cheque/DD/Cash");
    self.PaymentModeId = ko.observable(1);
    self.BankId = ko.observable();
    self.BankName = ko.observable();
    self.BankCode = ko.observable();
    self.BranchId = ko.observable();
    self.BranchName = ko.observable();
    self.IFSCCode = ko.observable();
    self.ChequeOrDDNo = ko.observable();
   
    self.ChallanAmount = ko.observable();
    
    self.BillStartDate = ko.observable();
    self.BillEndDate = ko.observable();
    self.BillDueDate = ko.observable();
    self.DepositDate = ko.observable();

    self.IsActive = ko.observable(true);
    self.StatusId = ko.observable(1);
    self.Description = ko.observable();
    self.FinancialYearCode = ko.observable("2022-23");

    self.HtmlContent = ko.observable();
    
    self.JalPayemntMasterTransList = ko.observable([]);
}

var ChallanReceiptPrototype = function () {
    self = this;
    self.Id = ko.observable();
    self.PaymentRefId = ko.observable();
    self.ReceiptHeadId = ko.observable();
    self.ReceiptSubheadId = ko.observable();
    self.ReceiptHead = ko.observable();
    self.ReceiptSubHead = ko.observable();
    self.LedgerId = ko.observable();
    self.Amount = ko.observable();
    self.IsActive = ko.observable(true);
    self.Description = ko.observable();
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

    self.Challan = ko.observable(new ChallanPrototype());
    self.Receipt = ko.observable(new ChallanReceiptPrototype());

    self.ReceiptHeadAmountList = ko.observableArray([]);

    self.ConnectionTypeList = function () {
        return [
            { Id: "1", Text: "INSTITUTIONAL" },
            { Id: "2", Text: "COMMERCIAL" },
            { Id: "3", Text: "RESIDENTIAL" },
            { Id: "4", Text: "INDUSTRIAL" },
            { Id: "5", Text: "HOUSING" },
            { Id: "6", Text: "GROUP HOUSING" },
            { Id: "7", Text: "5% ABADI" }
        ];
    }

    self.CategoryList = function () {
        return [
            { Id: "1", Text: "TEMPRORY" },
            { Id: "2", Text: "PERMANENT" }
        ];
    }

    self.ReceiptHeadList = function () {
        return [
            { Id: "10", Text: "WATER CHARGES" },
            { Id: "148", Text: "GST" }
        ];
    }


    self.BindPrimaryData = function (Id) {
        if (isNaN(Id)) {
            Id = Id();
        }

        //self.BindRidDropDownList(Id);
        self.BindFinancialYearDropDown();
        self.BindDivisionDropDownList();
        self.BindSectorDropDownList("Sector");
        self.BindBlockDropDownList("Block");
        self.BindReceiptHeadDropDownList();
        self.BindReceiptSubHeadDropDownList();

        self.BindBankDropDownList();
        self.BindBankBranchDropDownList();

        self.BindConnectionTypeDropDownList();
        self.BindCategoryTypeDropDownList();
    };

    self.GetJalChallanNo = function (e) {
        let refChallan = self.Challan().ChallanRefNo();
        if (refChallan != undefined && refChallan != "") {
            if (refChallan.search("-") != -1) {
                let chlno = refChallan.split("-");
                self.Challan().JalChallanNo(chlno[1]);
                alert(chlno[1]);
            }
            else {
                self.Challan().JalChallanNo(refChallan);
            }
        }
        else {
            self.Challan().JalChallanNo('');
        }
    }

    self.Challan().ConnectionTypeId.subscribe(function (item) {
        if (item != undefined && item != "") {
            self.Challan().ConnectionType($('#ConnectionType').data("kendoDropDownList").text());
        }
        else {
            self.Challan().ConnectionType('');
        }
    });

    self.Challan().CategoryId.subscribe(function (item) {
        if (item != undefined && item != "") {
            self.Challan().Category($('#CategoryType').data("kendoDropDownList").text());
        }
        else {
            self.Challan().Category('');
        }
    });

    self.BindFinancialYearDropDown = function () {
        jQuery("#FinancialYearDropDown").kendoDropDownList({
            //"change": self.SearchDeductedTaxByType,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetFinancialYearListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "FinancialYearCode",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "FinancialYearCode",
            "optionLabel": "--select--"
        });
    };

    self.BindConnectionTypeDropDownList = function () {
        jQuery("#ConnectionType").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "data": ko.toJS(self.ConnectionTypeList())
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindCategoryTypeDropDownList = function () {
        jQuery("#CategoryType").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "data": ko.toJS(self.CategoryList())
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindRidDropDownList = function (typeId) {
        if (typeId != undefined && typeId != "") {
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
        }
        else {

        }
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
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Common/GetDropDownListByTypeAsDataSource",
                        "data": { "FilterType": "Sector" }
                    }
                },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    }

    self.Challan().SectorId.subscribe(function (item) {
        if (item != undefined && item != "") {
            self.Challan().SectorName($('#SectorId').data("kendoDropDownList").text());
        }
        else {
            self.Challan().SectorName('');
        }
    });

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

    self.Challan().BlockId.subscribe(function (item) {
        if (item != undefined && item != "") {
            self.Challan().BlockName($('#BlockId').data("kendoDropDownList").text());
        }
        else {
            self.Challan().BlockName('');
        }
    });

    self.BindDivisionDropDownList = function () {
        jQuery("#DivisionId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Common/GetDivisionListAsDataSource",
                        "data": { DepartmentId: 94 }
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Division", "dataValueField": "DivisionId", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.Challan().DivisionId.subscribe(function (item) {
        if (item != undefined && item != "") {
            self.Challan().Division($('#DivisionId').data("kendoDropDownList").text());
        }
        else {
            self.Challan().Category('');
        }
    });

    self.BindReceiptHeadDropDownList = function () {
        jQuery("#ReceiptHeadId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "data": ko.toJS(self.ReceiptHeadList())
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

    self.Receipt().ReceiptSubheadId.subscribe(function (item) {
        self.Receipt().ReceiptHead($('#ReceiptHeadId').data("kendoDropDownList").text());
        self.Receipt().ReceiptSubHead($('#ReceiptSubHeadId').data("kendoDropDownList").text());
        var rsh = jQuery("#ReceiptSubHeadId").data("kendoDropDownList").dataSource._data.find(f => f.Id == item);
        self.Receipt().LedgerId(rsh.LedgerId);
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

    self.Challan().BankId.subscribe(function (item) {
        if (item != undefined && item != "") {
            self.Challan().BankName($('#BankId').data("kendoDropDownList").text());
        }
        else {
            self.Challan().BankName('');
        }
    });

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
        self.Challan().BankCode(bdl.BanksBranchCode);
    }

    self.AddReceiptHeadAmount = function () {
        var tchalan = new ChallanReceiptPrototype();
        ko.mapping.fromJS(self.Receipt(), {}, tchalan);
        self.ReceiptHeadAmountList.push(tchalan);
        //
        self.Receipt(new ChallanReceiptPrototype());
        jQuery("#ReceiptHeadId").data("kendoDropDownList").dataSource.value('');
        jQuery("#ReceiptSubHeadId").data("kendoDropDownList").dataSource.value('');
    };

    self.RemoveReceiptHeadAmount = function (e) {
        self.ReceiptHeadAmountList.remove(e);
    }

    self.SaveChallan = function () {
        if ($("#ChallanForm").validationEngine('validate', { validateNonVisibleFields: false })) {
            ko.mapping.fromJS(self.ReceiptHeadAmountList, {}, self.Challan().JalPayemntMasterTransList);
            var request = $.ajax({
                url: '/Receipt/SaveJalChallanPaymentDetail',
                data: ko.toJSON(self.Challan()),
                contentType: 'application/json; charset=utf-8',
                method: 'POST',
                type: 'POST',
                success: function (response) {
                    //alertify.alert("Challan Info", "Challan updated successfully.", function () { window.location.reload(true); });
                    if (response.ReturnType == "SUCCESS") {
                        alertify.alert("Challan Info", "Challan saved successfully. ERP Challan No: " + response.ERPChallanId, function () { window.location.reload(true); });
                    }
                    else {
                        alertify.error("Provider failed to update, try again.");
                    }
                },
                error: function () {
                    alertify.error("Network Error, try again.");
                }
            });
        }
        else {
            $("#ChallanForm").validationEngine({});
        }
        
        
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
}


