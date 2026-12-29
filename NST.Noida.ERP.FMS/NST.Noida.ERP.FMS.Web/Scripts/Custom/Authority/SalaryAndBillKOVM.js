var ChallanPrototype = function () {
    self = this;
    self.Id = ko.observable();
    self.Rid = ko.observable();
    self.Challan_Id = ko.observable();
    self.ChallanNo = ko.observable();
    self.RegistrationId = ko.observable();
    self.ChallanTypeId = ko.observable("4");
    self.Department_Id = ko.observable("80");
    self.DepartmentName = ko.observable("SALARY AND BILL");
    self.DivisionId = ko.observable("1061");
    self.Division = ko.observable("SALARY AND BILL");
    self.Sector_Id = ko.observable(6);
    self.Block_Id = ko.observable(5);
    self.Sector = ko.observable("6");
    self.Block = ko.observable("D");
    self.Plot_No = ko.observable("AUTHORITY");
    self.Allottee = ko.observable();
    self.Address = ko.observable();
    self.Mobile_No = ko.observable();
    self.Email = ko.observable();
    self.PAN = ko.observable();
    self.GST_No = ko.observable();
    self.Amount = ko.observable();
    self.TotalAmount = ko.observable();

    self.Bank_Id = ko.observable();
    self.Branch_Id = ko.observable();
    self.BankName = ko.observable();
    self.BranchName = ko.observable();
    self.IFSCCode = ko.observable();
    self.Account_Number = ko.observable();
    //self.AccountNo = ko.observable();
    self.PaymentMode = ko.observable("DD/Cash/Fund Transfer");
    self.Prefix = ko.observable();
    self.FixedAccountNumber = ko.observable();

    self.ReferenceId = ko.observable();
    self.ActionTypeId = ko.observable();
    self.ReturnTypeId = ko.observable();
    self.ActionType = ko.observable();
    self.ReturnType = ko.observable();
    self.FilterType = ko.observable();
    self.IsRegistered = ko.observable("1");

    self.EmployeeId = ko.observable();
    self.EmployeeName = ko.observable();
    self.EmployeeCode = ko.observable();
    self.ReceivedBank = ko.observable();
    self.ReceivedOrg = ko.observable();
    self.ChequeNumber = ko.observable();
    self.ChequeDate = ko.observable();
    self.ChequeAmount = ko.observable();
    self.ConsumerNumber = ko.observable();
    self.BillStartDate = ko.observable();
    self.BillEndDate = ko.observable();

    self.FinancialYear = ko.observable();
    self.StartDate = ko.observable();
    self.EndDate = ko.observable();
    self.DueDate = ko.observable();

    self.IsVerified = ko.observable();
    self.IsActive = ko.observable();
    self.Content = ko.observable();
    self.HtmlContent = ko.observable();

    self.TotalAmountInWords = ko.observable();
    self.DisplayType = ko.observable("ADD");

    self.ChallanTransList = ko.observable([]);
    self.TransactionHeadList = ko.observableArray([]);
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
    self.IsActive = ko.observable();
    self.ActionType = ko.observable();
    self.ActionTypeId = ko.observable();
    self.EmployeeCode = ko.observable();
    self.EmployeeName = ko.observable();
    self.ReferenceId = ko.observable();
    self.Remarks = ko.observable();
};

var ChallanMasterVVM = function () {
    var self = this;
    self.ChallanVM = ko.observable(new ChallanPrototype());
    self.ReceiptVM = ko.observable(new ReceiptPrototype());

    self.ReceiptHeadAmountList = ko.observableArray([]);
    self.IsEmployeeCode = ko.observable(true);
    self.IsEmployeeBased = ko.observable("1");

    self.FinancialYear = ko.observable();

    self.GridColumnWidthAdjustment = ko.computed(function () {
        if (self.IsEmployeeCode() == true) {
            return "td-40";
        }
        else {
            return "td-80";
        }
    });

    self.InitializeBasicInfo = function (Id) {
        if (isNaN(Id)) {
            Id = Id();
        }
        self.BindCurrentFinancialYear();
        self.BindRidDropDownList(4);
        self.BindReceiptHeadDropDownList();
        self.BindReceiptSubHeadDropDownList();
        self.BindBankDropDownList();
        self.BindBankBranchDropDownList();

        self.BindSectorDropDownList("Sector");
        self.BindBlockDropDownList("Block");

        var _dueDate = new Date();
        _dueDate.setDate(_dueDate.getDate() + 15);
        self.ChallanVM().DueDate(_dueDate);
    };

    self.BindCurrentFinancialYear = function () {
        $.get("/Common/GetFinanialYearListAsDataSource", function (data, status) {
            var currentFY = data.Data.find(x => x.IsCurrentFinancialYear == true).FYYearCode;
            var fyIndex = data.Data.findIndex(x => x.IsCurrentFinancialYear == true);
            self.ChallanVM().FinancialYear(currentFY);
            self.FinancialYear(currentFY);
        });
    };

    //self.IsEmployeeBased.subscribe(function (item) {
    //    if (item == "1") {
    //        self.ChallanVM().IsRegistered("1");
    //        //$("#ReceiptKendoGrid").data("kendoGrid").showColumn(0);
    //    }
    //    else {
    //        self.ChallanVM().IsRegistered("0");
    //        //var kdg = $("#ReceiptKendoGrid").data("kendoGrid");
    //        //if (kdg != undefined) {
    //        //    $("#ReceiptKendoGrid").data("kendoGrid").hideColumn(0);
    //        //}
    //    }
    //});

    //self.ChallanVM().IsRegistered.subscribe(function (item) {
    //    if (item == "1") {
    //        self.IsEmployeeCode(true);
    //        //jQuery("#Rid").data("kendoDropDownList").enable(true);
    //    }
    //    else {
    //        self.IsEmployeeCode(false);
    //        //jQuery("#Rid").data("kendoDropDownList").enable(false);
    //    }
    //});

    self.BindRidDropDownList = function (typeId) {
        jQuery("#Rid").kendoDropDownList({
            "change": self.RegistrationIdChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Challan/GetRegistrationIdListAsDataSource",
                        "data": { "TypeId": typeId, FilterType: "Employee" }
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.RegistrationIdChangeEvent = function (e) {
        //e.preventDefault();
        var item = e.sender._cascadedValue;
        var challanTypeId = 4;
        var actionType = self.ChallanVM().IsRegistered() == "0" ? "UnRegistered" : "Registered";

        //if (item != undefined && item != '' && item != null) {
        //    Common.Ajax('GET', '/Common/GetApplicantDetailForChallanById', { ActionType: actionType, ChallanTypeId: challanTypeId, RegistrationId: item }, 'json', PropertyBindingSuccessHandler);
        //    function PropertyBindingSuccessHandler(response) {
        //        ko.mapping.fromJS(response, {}, self.Challan);
        //        self.ChallanVM().PaymentMode("DD/Cash/Fund Transfer");

        //        //kendo.ui.progress(windowWidget, false);
        //    }
        //}
        //else {
        //    //kendo.ui.progress(windowWidget, false);
        //}

        if (actionType == "Registered") {
            $.ajax({
                url: '/Common/GetApplicantDetailForChallanById',
                data: ko.toJSON({ ActionType: actionType, ChallanTypeId: challanTypeId, RegistrationId: item }),
                contentType: 'application/json; charset=utf-8',
                method: 'POST',
                type: 'POST',
                success: function (response) {
                    //ko.mapping.fromJS(response, {}, self.ChallanVM);
                    self.ChallanVM().Department_Id(80);
                    self.ChallanVM().DepartmentName("SALARY AND BILL");
                    self.ChallanVM().DivisionId(1061);
                    self.ChallanVM().Division("SALARY AND BILL");
                    self.ChallanVM().Allottee(response.EmployeeName);
                    self.ChallanVM().Address(response.CorrespondAddress);
                    self.ChallanVM().Mobile_No(response.MobileNo);
                    self.ChallanVM().Email(response.Email);
                    self.ChallanVM().EmployeeCode($('#Rid').val());
                    self.ChallanVM().EmployeeName(response.EmployeeName);
                            
                    self.ChallanVM().PaymentMode("DD/Cash/Fund Transfer");
                    var _dueDate = new Date();
                    _dueDate.setMonth(_dueDate.getMonth() + 3);
                    self.ChallanVM().DueDate(_dueDate);
                },
                error: function () {
                    alertify.error("Network Error, try again.");
                }
            });
        }
        else {
            //to do
        }
    };

    self.BindSectorDropDownList = function (sector) {
        jQuery("#SectorDropDownList").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Challan/GetMasterSearchParameter",
                        "data": { "ActionType": sector }
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindBlockDropDownList = function (block) {
        jQuery("#BlockDropDownList").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Challan/GetMasterSearchParameter",
                        "data": { "ActionType": "Block", "ChallanTypeId": 4 }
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
                "transport": {
                    "read": {
                        "url": "/Challan/GetReceiptHeadListAsDataSource",
                        "data": { Id: 9 }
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
                //"transport": { "read": { "url": "/Challan/GetReceiptSubHeadListAsDataSource" } },
                "transport": { "read": { "url": "/Challan/GetReceiptHeadMasterAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "ReceiptHead", "dataValueField": "ReceiptId", "filter": "contains", "optionLabel": "---select---",
            "cascadeFrom": "ReceiptHeadId", "cascadeFromField": "ReceiptRefId"
        });
    };

    self.ReceiptVM().ReceiptSubHeadId.subscribe(function () {
        self.ReceiptVM().ReceiptHead($('#ReceiptHeadId').data("kendoDropDownList").text());
        self.ReceiptVM().ReceiptSubHead($('#ReceiptSubHeadId').data("kendoDropDownList").text());
    });

    self.BindBankDropDownList = function () {
        jQuery("#BankDropDownList").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                //"transport": { "read": { "url": "/Challan/GetBankListForPayment", } },
                "transport": { "read": { "url": "/Common/GetBankListAsDataSource", } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "BankName", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindBankBranchDropDownList = function () {
        jQuery("#BranchDropDownList").kendoDropDownList({
            "change": self.BranchIdChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetBanksBranchListAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "BranchName", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---",
            "cascadeFrom": "BankDropDownList", "cascadeFromField": "BankId"
        });
    };

    self.BranchIdChangeEvent = function (e) {
        e.preventDefault();
        var item = e.sender._cascadedValue;
        var bdl = e.sender.dataSource._data.find(x => x.BranchId == item);
        //self.ChallanVM().Account_Number(bdl.AccountNumber);
        self.ChallanVM().IFSCCode(bdl.IFSCcode);
        self.ChallanVM().BankName(bdl.BankName);
        self.ChallanVM().BranchName(bdl.BranchName);
        self.ChallanVM().Prefix(bdl.Prefix);
        self.ChallanVM().FixedAccountNumber(bdl.FixedAccountNumber);

        var _aclength = bdl.AccountNumber.length;
        var spoint = _aclength - 4;
        var _endchar = bdl.AccountNumber.substring(spoint, _aclength);
        var newaccount = "";
        for (var i = 0; i <= spoint; i++) {
            newaccount = newaccount + "*";
        }
        newaccount = newaccount + _endchar;
        self.ChallanVM().Account_Number(newaccount);
    };

    self.AddReceiptHeadAmount = function () {
        var _Applcant = self.ChallanVM().Allottee();
        var _TypeId = self.ReceiptVM().ReceiptHeadId();
        var _HeadId = self.ReceiptVM().ReceiptSubHeadId();
        var _amount = self.ReceiptVM().HeadAmount();
        if (_Applcant == undefined || _Applcant == "" || _Applcant == null) {
            alertify.error("Please enter Employee Name");
            return false;
        }
        else if (_TypeId == undefined || _TypeId == "" || _TypeId == null) {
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

                if (self.ChallanVM().ChallanTypeId() == "4") {
                    self.ReceiptVM().ReferenceId(self.ChallanVM().Rid());
                    self.ReceiptVM().EmployeeCode(self.ChallanVM().Rid());
                    self.ReceiptVM().EmployeeName(self.ChallanVM().Allottee());
                }

                var _headAmount = self.ReceiptVM().HeadAmount();
                self.ReceiptVM().HeadAmount(Math.ceil(_headAmount));
                var tchalan = new ReceiptPrototype();
                ko.mapping.fromJS(self.ReceiptVM(), {}, tchalan);
                self.ReceiptHeadAmountList.push(tchalan);
                
                self.ReceiptVM().ReceiptHead('');
                self.ReceiptVM().ReceiptSubHead('');
                self.ReceiptVM().HeadAmount('');
                $('#ReceiptHeadId').data("kendoDropDownList").text('');
                $('#ReceiptSubHeadId').data("kendoDropDownList").text('');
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
            self.ChallanVM().ChequeAmount(_total);
        }
        else {
            self.ChallanVM().TotalAmount(0);
            self.ChallanVM().ChequeAmount(0);
        }
        return false; //parseInt(_total);
    });

    self.TotalAmountInWords = ko.pureComputed(function () {
        if (self.ChallanVM().TotalAmount() == "" || self.ChallanVM().TotalAmount() == undefined || self.ChallanVM().TotalAmount() == null) {
            self.ChallanVM().TotalAmountInWords("");
            return "";
        }
        else {
            self.ChallanVM().TotalAmountInWords(UtilityJS.INRInWords(self.ChallanVM().TotalAmount()));
            return UtilityJS.INRInWords(self.ChallanVM().TotalAmount()) + " Only";
        }
    });

    self.SetChequeDueDate = ko.computed(function () {
        var _dueDate = self.ChallanVM().ChequeDate();
        if (_dueDate == "" || _dueDate == undefined || _dueDate == null) {
            var _today = new Date();
            _today.setMonth(_today.getMonth() + 3);
            self.ChallanVM().DueDate(_today);
        }
        else {
            //_dueDate = new Date();
            _dueDate.setMonth(_dueDate.getMonth() + 3);
            self.ChallanVM().DueDate(_dueDate);
            $('#DueDate').data("kendoDatePicker").value(_dueDate);
        }
        return false;
    });

    self.CancelChallan = function () {
        window.location.reload(true);
    };

    self.GenerateSalaryBillChallan = function () {
        if ($("#challan-form-container").validationEngine('validate', { validateNonVisibleFields: false })) {
            alertify.confirm('NOIDA RECEIPT CHALLAN', 'Are You sure to create a challan?', function () { self.SaveChallan(); }, function () { alertify.error('Canceled'); });
        }
        else {
            $("#challan-form-container").validationEngine({});
        }
    };

    self.SaveChallan = function () {
        if ($("#challan-form-container").validationEngine('validate', { validateNonVisibleFields: false })) {
            var _sectorId = self.ChallanVM().Sector_Id();
            var _blockId = self.ChallanVM().Block_Id();
            var _sectorName = "NA";
            var _blockName = "NA";
            if (_sectorId != undefined && _sectorId != '' && _sectorId != null) {
                _sectorName = jQuery("#SectorDropDownList").data("kendoDropDownList").text();
            }
            if (_blockId != undefined && _blockId != '' && _blockId != null) {
                _blockName = jQuery("#BlockDropDownList").data("kendoDropDownList").text();
            }
            self.ChallanVM().Sector(_sectorName);
            self.ChallanVM().Block(_blockName);
            self.ChallanVM().DisplayType("ADD");
            var _bankName = jQuery("#BankDropDownList").data("kendoDropDownList").text();
            var _branchAddress = jQuery("#BranchDropDownList").data("kendoDropDownList").text();
            self.ChallanVM().BankName(_bankName);
            self.ChallanVM().BranchName(_branchAddress);
            self.ChallanVM().ChallantransList = self.ReceiptHeadAmountList();
            self.ChallanVM().TransactionHeadList = self.ReceiptHeadAmountList();
            //ko.mapping.fromJS(self.ReceiptHeadAmountList(), {}, self.Challan().ChallantransList);
            var request = $.ajax({
                //url: '/Challan/SaveAndGenerateSalaryBillChallan',
                url: '/Challan/SaveAndGenerateChallan',
                data: ko.toJSON(self.ChallanVM()),
                contentType: 'application/json; charset=utf-8',
                method: 'POST',
                type: 'POST',
                success: function (response) {
                    if (response.Message == "SUCCESS") {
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
            $("#challan-form-container").validationEngine({});
        }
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

};

