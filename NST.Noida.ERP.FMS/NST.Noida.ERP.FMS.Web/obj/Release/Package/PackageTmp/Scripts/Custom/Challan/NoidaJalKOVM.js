var ChallanPrototype = function () {
    self = this;
    self.Id = ko.observable();
    self.ChallanId = ko.observable();
    self.ChallanNo = ko.observable();
    self.ChallanTypeId = ko.observable("2");
    self.RegistrationId = ko.observable();
    self.DepartmentId = ko.observable(94);
    self.Department = ko.observable("JAL");
    self.DivisionId = ko.observable(94);
    self.Division = ko.observable("JAL");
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

    self.StartDate = ko.observable();
    self.EndDate = ko.observable();
    self.DueDate = ko.observable();

    self.TotalAmount = ko.observable();
    self.HtmlContent = ko.observable();

    self.CategoryTypeId = ko.observable();
    self.ChallanType = ko.observable();
    self.ConsumerNumber = ko.observable();
    self.ConsumerType = ko.observable();
    self.PropertyType = ko.observable();
    self.ConnectionType = ko.observable();
    self.BillPeriod = ko.observable();
    self.PipeSize = ko.observable();
    self.BillStartDate = ko.observable();
    self.BillEndDate = ko.observable();
    self.BillDueDate = ko.observable();
    self.OldChallanId = ko.observable();
    self.FinancialYear = ko.observable();

    self.ActionType = ko.observable("NoidaJal");
    self.ActionTypeId = ko.observable();
    self.ReturnType = ko.observable();
    self.ReturnTypeId = ko.observable();
    self.FilterType = ko.observable();

    self.IsVerified = ko.observable();
    self.IsActive = ko.observable();
    self.IsRegistered = ko.observable("1");
    self.IsEmployeeChallan = ko.observable("1");

    self.PaymentMode = ko.observable("DD/Cash/Fund Transfer");
    self.ReceiptTransactionList = ko.observable([]);
};

var ReceiptPrototype = function () {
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
    self.ChallanVM = ko.observable(new ChallanPrototype());
    self.ReceiptVM = ko.observable(new ReceiptPrototype());

    self.FinancialYear = ko.observable();

    self.ReceiptHeadAmountList = ko.observableArray([]);

    self.ChallanTypeList = ko.observableArray(
        [
            { Id: "1", Text: "PROPERTY" },
            { Id: "2", Text: "NOIDA JAL" },
            { Id: "3", Text: "GENERAL ADMIN" },
            { Id: "4", Text: "SALLARY & BILL" },
            { Id: "5", Text: "OTHER" }
        ]
    );

    self.JalDivisionList = ko.observableArray(
        [
            { Id: "1034", Text: "JAL-1" },
            { Id: "1035", Text: "JAL-2" },
            { Id: "1039", Text: "JAL-3" },
            //{ Id: "1037", Text: "GANGAJAL" },
            { Id: "1038", Text: "JAL(OA)" }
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
            { Id: "New CONNECTION", Text: "NEW CONNECTION" },
            { Id: "SEWER TREATED WATER", Text: "SEWER TREATED WATER" }
        ]
    );
                                                                       
    self.BindPrimaryData = function (Id) {
        if (isNaN(Id)) {
            Id = Id();
        }

        self.BindRidDropDownList(Id);
        self.BindDepartmentDropDownList();
        self.BindJalDivisionDropDownList();
        self.BindSectorDropDownList("Sector");
        self.BindBlockDropDownList("Block");
        self.BindReceiptHeadDropDownList();
        self.BindReceiptSubHeadDropDownList();

        self.BindBankDropDownList();
        //self.BindBankBranchDropDownList();

        self.BindConsumerTypeDropDownList();
        self.BindConnectionTypeDropDownList();

        //jQuery("#BillDueDate").kendoDatePicker({
        //    "format": "d-MMM-yyyy",
        //    "min": new Date(1900, 0, 1, 0, 0, 0, 0),
        //    "max": new Date(2099, 11, 31, 0, 0, 0, 0)
        //});
    };

    self.BindCurrentFinancialYear = function () {
        $.get("/Common/GetFinancialYearListAsDataSource", function (data, status) {
            var currentFY = data.Data.find(x => x.IsCurrentFinancialYear == true).FYYearCode;
            var fyIndex = data.Data.findIndex(x => x.IsCurrentFinancialYear == true);
            self.ChallanVM().FinancialYear(currentFY);
            self.FinancialYear(currentFY);
        });
    };

    self.BindRidDropDownList = function (typeId) {
        var filterType = "RID";
        jQuery("#RegistrationId").kendoDropDownList({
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

    self.RegistrationIdChangeEvent = function (e) {
        e.preventDefault();
        var item = e.sender._cascadedValue;
        var challanTypeId = 1;
        var actionType = _vvm.ChallanVM().IsRegistered() == false ? "UnRegistered" : "Registered";

        if (item != undefined && item != '' && item != null) {
            Common.Ajax('GET', '/Common/GetApplicantDetailForChallanById', { ActionType: actionType, ChallanTypeId: challanTypeId, RegistrationId: item }, 'json', self.RegistrationIdChangeEventResponse);
        }
        else {
            //kendo.ui.progress(windowWidget, false);
        }
    };
    self.RegistrationIdChangeEventResponse = function (response) {
        ko.mapping.fromJS(response, {}, _vvm.ChallanVM);
        $('#SectorId').data("kendoDropDownList").value(response.SectorId);
        $('#BlockId').data("kendoDropDownList").value(response.BlockId);
        self.ChallanVM().DepartmentId(94);
        self.ChallanVM().Department('JAL');
        self.ChallanVM().ChallanTypeId(2);
        self.ChallanVM().ChallanType('JAL');
        _vvm.ChallanVM().IsRegistered("1");
        _vvm.ChallanVM().PaymentMode("DD/Cash/Fund Transfer");
        _vvm.ChallanVM().ActionType("NoidaJal");

        var _dueDate = new Date();
        _dueDate.setDate(_dueDate.getDate() + 15);
        _vvm.ChallanVM().DueDate(_dueDate);
    };

    self.ChallanVM().IsRegistered.subscribe(function (id) {    
        if (id == "0") {      
            jQuery("#RegistrationId").data("kendoDropDownList").text("");
            jQuery("#RegistrationId").data("kendoDropDownList").value("");
            jQuery("#RegistrationId").data("kendoDropDownList").enable(false);
        }
        else {       
            jQuery("#RegistrationId").data("kendoDropDownList").enable(true);
        }
        self.BindSectorDropDownList();
        self.BindBlockDropDownList();
    });


    self.BindSectorDropDownList = function (sector) {
        var flag = self.ChallanVM().IsRegistered() == '1' ? true : false;
        jQuery("#SectorId").kendoDropDownList({
            //"change": ChangeRegistrationIdEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Common/GetSectorListAsDataSource",
                        "data": { "FilterType": "Sector", IsRegistrationId: flag }
                    }
                },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindBlockDropDownList = function (block) {
        var flag = self.ChallanVM().IsRegistered() == '1' ? true : false;
        jQuery("#BlockId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        //"url": "/Common/GetDropDownListByTypeAsDataSource",
                        "url": "/Common/GetBlockListAsDataSource",
                        "data": { "FilterType": "Block", IsRegistrationId: flag }
                    }
                },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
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

    self.BindJalDivisionDropDownList = function () {
        jQuery("#DivisionId").kendoDropDownList({
            "dataSource": self.JalDivisionList(),
            "dataTextField": "Text",
            "dataValueField": "Id",
            "filter": "contains",
            "optionLabel": "---select---"
        });
    };

    self.BindConnectionTypeDropDownList = function () {
        jQuery("#ConnectionTypeDropDownList").kendoDropDownList({
            "dataSource": self.ConnectionTypeList(),
            "dataTextField": "Text",
            "dataValueField": "Id",
            "filter": "contains",
            "optionLabel": "---select---"
        });
    };

    self.BindConsumerTypeDropDownList = function () {
        jQuery("#ConsumerTypeDropDownList").kendoDropDownList({
            "dataSource": self.ConsumerTypeList(),
            "dataTextField": "Text",
            "dataValueField": "Id",
            "filter": "contains",
            "optionLabel": "---select---"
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

    self.ReceiptVM().ReceiptSubHeadId.subscribe(function () {
        self.ReceiptVM().ReceiptHead($('#ReceiptHeadId').data("kendoDropDownList").text());
        self.ReceiptVM().ReceiptSubHead($('#ReceiptSubHeadId').data("kendoDropDownList").text());
    });

    self.BindBankDropDownList = function () {
        jQuery("#BankId").kendoDropDownList({
            "change": self.BankDropDownListChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                //"transport": { "read": { "url": "/Common/GetBankListAsDataSource", } },
                "transport": { "read": { "url": "/Challan/GetBankListForChallanAsDataSource", } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "BankName", "dataValueField": "BankId", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BankDropDownListChangeEvent = function (e) {
        e.preventDefault();
        var item = e.sender._cascadedValue;
        var bdl = e.sender.dataSource._data.find(x => x.BankId == item);
        self.ChallanVM().BankName(bdl.BankName);
        self.ChallanVM().BranchId(bdl.BranchId);
        self.ChallanVM().BranchName(bdl.BranchName);
        self.ChallanVM().AccountNo(bdl.AccountNumber);
        self.ChallanVM().IFSCCode(bdl.IFSCcode);
    };

    //self.BindBankBranchDropDownList = function () {
    //    jQuery("#BranchId").kendoDropDownList({
    //        "change": self.BranchIdChangeEvent,
    //        "dataSource": {
    //            "type": "aspnetmvc-ajax",
    //            "transport": { "read": { "url": "/Common/GetBanksBranchListAsDataSource" } },
    //            "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
    //            "schema": { "data": "Data", "total": "Total" }
    //        },
    //        "dataTextField": "BranchName", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---",
    //        "cascadeFrom": "BankId", "cascadeFromField": "BankId"
    //    });
    //}

    //self.BranchIdChangeEvent = function (e) {
    //    e.preventDefault();
    //    var item = e.sender._cascadedValue;
    //    var bdl = e.sender.dataSource._data.find(x => x.BranchId == item);
    //    self.ChallanVM().AccountNo(bdl.AccountNumber);
    //    self.ChallanVM().IFSCCode(bdl.IFSCcode);
    //    //alert(bdl.AccountNumber);
    //}

    self.AddReceiptHeadAmount = function () {
        var _TypeId = self.ReceiptVM().ReceiptHeadId();
        var _HeadId = self.ReceiptVM().ReceiptSubHeadId();
        var _amount = self.ReceiptVM().HeadAmount();
        if (_TypeId == undefined || _TypeId == "" || _TypeId == null) {
            alertify.error("Please select Receipt Type");
            return false;
        }
        else if (_HeadId == undefined || _HeadId == "" || _HeadId == null) {
            alertify.error("Please select Receipt Head");
            return false;
        }
        else if (_amount == undefined || _amount == "" || _amount == null) {
            alertify.error("Please enter Head Amount");
            return false;
        }
        else {
            var _receipt = self.ReceiptHeadAmountList();
            var flag = true;
            if (_receipt != undefined && _receipt.length > 0) {
                $.each(_receipt, function (index) {
                    if (self.ReceiptVM().ReceiptSubHeadId() == _receipt[index].ReceiptSubHeadId()) {
                        flag = false;
                    }
                });
            }
            if (flag) {
                self.ReceiptVM().ReceiptHead($('#ReceiptHeadId').data("kendoDropDownList").text());
                self.ReceiptVM().ReceiptSubHead($('#ReceiptSubHeadId').data("kendoDropDownList").text());

                //if (self.ChallanVM().ChallanTypeId() == "4") {
                //    self.ReceiptVM().ReferenceId(self.ChallanVM().RegistrationId());
                //    self.ReceiptVM().EmployeeCode(self.ChallanVM().RegistrationId());
                //    self.ReceiptVM().EmployeeName(self.ChallanVM().Applicant());
                //}

                var _headAmount = self.ReceiptVM().HeadAmount();
                self.ReceiptVM().HeadAmount(Math.ceil(_headAmount));
                var tchalan = new ReceiptPrototype();
                ko.mapping.fromJS(self.ReceiptVM(), {}, tchalan);
                self.ReceiptHeadAmountList.push(tchalan);

                //self.ReceiptVM(new ReceiptPrototype());
                self.ReceiptVM().ReceiptHead('');
                self.ReceiptVM().ReceiptSubHead('');
                self.ReceiptVM().HeadAmount('');
                //$('#ReceiptHeadId').data("kendoDropDownList").text('');
                //$('#ReceiptSubHeadId').data("kendoDropDownList").text('');
            }
            else {
                alertify.alert("RECEIPT TRANSACTION", $('#ReceiptSubHeadId').data("kendoDropDownList").text() + " already added.");
            }
        }  
    };

    self.RemoveReceiptHeadAmount = function (e) {
        self.ReceiptHeadAmountList.remove(e);
    };

    self.TotalChallanAmount = ko.computed(function () {
        var _receipt = self.ReceiptHeadAmountList();
        var _total = 0;
        if (_receipt != undefined && _receipt.length > 0) {
            $.each(_receipt, function (index) {
                var _headAmount = _receipt[index].HeadAmount();
                var _subheadId = _receipt[index].ReceiptSubHeadId();
                if (_subheadId == 622 || _subheadId == 633 || _subheadId == 635 || _subheadId == 649) {
                    _headAmount = _headAmount * (-1);
                }
                _total = parseInt(_total) + parseInt(_headAmount);
            });
            self.ChallanVM().TotalAmount(_total);
        }
        else {
            self.ChallanVM().TotalAmount(0);
        }
        return false; //parseInt(_total);
    });

    self.TotalAmountInWords = ko.pureComputed(function () {
        if (self.ChallanVM().TotalAmount() == "" || self.ChallanVM().TotalAmount() == undefined || self.ChallanVM().TotalAmount() == null) {
            return "";
        }
        else {
            return UtilityJS.INRInWords(self.ChallanVM().TotalAmount()) + " Only";
        }
    });

    self.CreateJalChallan = function () {
        if ($("#jal-challan-container").validationEngine('validate', { validateNonVisibleFields: false })) {
            var _bankId = self.ChallanVM().BankId();
            //if (parseInt(_bankId) != 23) {
            //    alertify.confirm('Noida Jal Challan', 'Are you sure to create challan?', function () { self.SaveChallan(); }, function () { alertify.error('Cancelled'); });
            //}
            //else {
            //    alertify.error("Please contact Central Account for this Bank");
            //}
            alertify.confirm('Noida Jal Challan', 'Are you sure to create challan?', function () { self.SaveChallan(); }, function () { alertify.error('Cancelled'); });
        }
        else {
            $("#jal-challan-container").validationEngine({});
        }
    };

    
    self.SaveChallan = function () {
        if ($("#jal-challan-container").validationEngine('validate', { validateNonVisibleFields: false })) {
            var rflag = self.ChallanVM().IsRegistered() == "1" ? true : false;
            self.ChallanVM().IsRegistered(rflag);
            self.ChallanVM().FinancialYear(self.FinancialYear());
            self.ChallanVM().Sector($('#SectorId').data("kendoDropDownList").text());
            self.ChallanVM().Block($('#BlockId').data("kendoDropDownList").text());   
            self.ChallanVM().Division($('#DivisionId').data("kendoDropDownList").text());
            
            var _orderDate = self.ChallanVM().DueDate();
            if (_orderDate != undefined && _orderDate != '' && _orderDate != null && typeof (_orderDate) == 'string') {
                self.ChallanVM().DueDate(new Date(parseInt(_orderDate.replace('/Date(', ''))));
            }
            ko.mapping.fromJS(self.ReceiptHeadAmountList, {}, self.ChallanVM().ReceiptTransactionList);
            var request = $.ajax({
                url: '/Common/SaveAndGenerateChallan',
                data: ko.toJSON(self.ChallanVM()),
                contentType: 'application/json; charset=utf-8',
                method: 'POST',
                type: 'POST',
                success: function (response) {
                    if (response.ReturnType == "SUCCESS") {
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
        else {
            $("#jal-challan-container").validationEngine({});
        }
    };

    self.ClearInputFields = function () {
        var _id = self.ChallanVM().IsRegistered();

        //var _challan = new ChallanPrototype();
        //ko.mapping.fromJS(_challan, {}, _vvm.ChallanVM);
        self.ChallanVM(new ChallanPrototype());
        $('#SectorId').data("kendoDropDownList").value('');
        $('#BlockId').data("kendoDropDownList").value('');
        self.ChallanVM().DepartmentId(94);
        self.ChallanVM().Department('JAL');
        self.ChallanVM().ChallanTypeId(2);
        self.ChallanVM().ChallanType('JAL');
        _vvm.ChallanVM().IsRegistered(_id);
        _vvm.ChallanVM().PaymentMode("DD/Cash/Fund Transfer");
        _vvm.ChallanVM().ActionType("NoidaJal");

        var _dueDate = new Date();
        _dueDate.setDate(_dueDate.getDate() + 15);
        _vvm.ChallanVM().DueDate(_dueDate);

        self.ReceiptHeadAmountList.removeAll();
        self.ReceiptHeadAmountList.push(new ReceiptPrototype());

        ////self.ReceiptVM(new ReceiptPrototype());
        //self.ReceiptVM().ReceiptHead('');
        //self.ReceiptVM().ReceiptSubHead('');
        //self.ReceiptVM().HeadAmount('');
        ////$('#ReceiptHeadId').data("kendoDropDownList").text('');
        ////$('#ReceiptSubHeadId').data("kendoDropDownList").text('');

        //var tchalan = new ReceiptPrototype();
        //ko.mapping.fromJS(self.ReceiptVM(), {}, tchalan);
        //self.ReceiptHeadAmountList.push(tchalan);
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
        //frameDoc.document.write('<style>.td-amount {padding-right: 30px;}#divChallanBody {padding: 5px;font-size:10pt;}#authorityChallan {border: 1px solid black;padding: 5px;} .h4-dept{margin-top:0px; margin-bottom:0px;}.h4-noida{margin-bottom:2px;}</style>');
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

    self.FilterRegistrationId = function () {
        return { Rid: 0 };
    };

};


