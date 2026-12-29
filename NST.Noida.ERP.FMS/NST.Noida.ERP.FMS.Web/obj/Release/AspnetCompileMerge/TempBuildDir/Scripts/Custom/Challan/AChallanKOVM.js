var ChallanPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.Challan_Id = ko.observable();
    self.ChallanTypeId = ko.observable("1");
    self.ChallanType = ko.observable();
    self.Rid = ko.observable();
    self.Department_Id = ko.observable();
    self.DivisionId = ko.observable();
    self.Sector_Id = ko.observable();
    self.Block_Id = ko.observable();
    self.Plot_No = ko.observable();
    self.Sector = ko.observable();
    self.Block = ko.observable();
    self.PropertyNo = ko.observable();  
    self.Bank_Id = ko.observable();
    self.Branch_Id = ko.observable();
    self.DepartmentName = ko.observable();
    self.Division = ko.observable();
    self.Allottee = ko.observable();
    self.Address = ko.observable();
    self.Mobile_No = ko.observable();
    self.Email = ko.observable();
    self.PAN = ko.observable();
    self.GST_No = ko.observable();
    self.BankName = ko.observable();
    self.BranchName = ko.observable();
    self.Account_Number = ko.observable();
    self.IFSCCode = ko.observable();
    self.BankBranchCode = ko.observable();
    self.Prefix = ko.observable();
    self.BankAccountNumber = ko.observable();
    self.FixedAccountNumber = ko.observable();
    self.DebitAccountNo = ko.observable();
    self.CreditAccountNo = ko.observable();
    self.OnlineChallanText = ko.observable();
    self.OfflineChallanText = ko.observable();

    self.ServiceRequestNo = ko.observable();
    self.ReceiptHeadId = ko.observable();
    self.ReceiptSubHeadId = ko.observable();
    self.ActionTypeId = ko.observable();
    self.ReturnTypeId = ko.observable();
    self.PropertyId = ko.observable();
    self.PropertyTypeId = ko.observable();

    self.CategoryTypeId = ko.observable();
    self.CategoryName = ko.observable();
    self.PaymentTypeId = ko.observable();
    self.PaymentType = ko.observable();
    self.PaymentModeId = ko.observable();
    self.PaymentMode = ko.observable('DD/Cash/Fund Transfer');
    self.ReceiptId = ko.observable();
    self.ApprovalStatusId = ko.observable();
    self.FormNumber = ko.observable();
    self.ControlNo = ko.observable();
    self.VendingZoneId = ko.observable();
    self.EventId = ko.observable();
    self.SchemeId = ko.observable();
    self.UserRefId = ko.observable();

    self.Amount = ko.observable();
    self.HeadAmount = ko.observable();
    self.PartialAmount = ko.observable();
    self.TotalAmount = ko.observable();
    self.TotalAmountInWords = ko.observable();

    self.FinancialYear = ko.observable();
    self.StartDate = ko.observable();
    self.EndDate = ko.observable();
    self.DueDate = ko.observable();
    self.Message = ko.observable();
    self.Comment = ko.observable();
    self.Remarks = ko.observable();
    self.Description = ko.observable();
    self.VendingZone = ko.observable();
    self.PropertyType = ko.observable();
    self.CategoryType = ko.observable();
    self.AppUser = ko.observable();
    self.ActionType = ko.observable();
    self.ReturnType = ko.observable();
    self.FilterType = ko.observable();
    self.ReferenceType = ko.observable();
    self.ReferenceId = ko.observable();
    self.DisplayType = ko.observable();
    self.Content = ko.observable();
    self.HtmlContent = ko.observable();

    self.EmployeeCode = ko.observable();
    self.ApplicantType = ko.observable();
    self.NonEmployeeRefId = ko.observable();
    self.ReceivedFrom = ko.observable();
    self.ReferenceNo = ko.observable();
    self.ReceivedBank = ko.observable();
    self.ReceivedOrg = ko.observable();
    self.ReceivedFromOrg = ko.observable();
    self.ChequeNumber = ko.observable();
    self.EmployeeName = ko.observable();
    self.ChequeDate = ko.observable();
    self.ChequeAmount = ko.observable();
    self.DepositedAmount = ko.observable();

    self.ConsumerNumber = ko.observable();
    self.BillStartDate = ko.observable();
    self.BillEndDate = ko.observable();
    self.BillPeriod = ko.observable();
    self.ConnectionType = ko.observable();
    self.ConsumerType = ko.observable();
    self.CustomerType = ko.observable();
    self.JalChallanId = ko.observable();
    self.PipeSize = ko.observable();
    self.PayDueDate = ko.observable();
    self.PaymentDueDate = ko.observable();

    self.TransactionKey = ko.observable();
    self.TransactionId = ko.observable();
    self.ReceiptNumber = ko.observable();
    self.VoucherNo = ko.observable();
    self.ProductInfo = ko.observable();
    self.HtmlPayForm = ko.observable();
    self.OldChallanId = ko.observable();
    self.ReceiptStatus = ko.observable();

    self.UDF01 = ko.observable();
    self.UDF02 = ko.observable();
    self.UDF03 = ko.observable();
    self.UDF04 = ko.observable();
    self.UDF05 = ko.observable();
    self.UDF06 = ko.observable();
    self.UDF07 = ko.observable();
    self.UDF08 = ko.observable();
    self.UDF09 = ko.observable();
    self.UDF10 = ko.observable();

    self.Is_Verified = ko.observable();
    self.Is_Active = ko.observable();
    self.IsOnlinePaid = ko.observable();
    self.IsOfflinePaid = ko.observable();
    self.IsRegistered = ko.observable('1');
    self.IsRegistrationId = ko.observable('1');

    self.IsPartialChallan = ko.observable();
    self.IsGST_Applied = ko.observable();
    self.Is_Edited = ko.observable();

    self.Created_By = ko.observable();
    self.Modified_By = ko.observable();
    self.Generate_Date = ko.observable();
    self.Created_Date = ko.observable();
    self.Modified_Date = ko.observable();

    self.OnlineTransaction = ko.observable();
    self.ChallantransList = ko.observableArray([]);
    self.TransactionHeadList = ko.observableArray([]);
};

var ChallanReceiptPrototype = function () {
    self = this;
    self.Id = ko.observable();
    self.RId = ko.observable();
    self.RegistrationId = ko.observable();
    self.ChallanMasterId = ko.observable();
    //self.ChallanId = ko.observable();
    self.ReceiptHeadId = ko.observable();
    self.ReceiptSubHeadId = ko.observable();
    self.ReceiptHead = ko.observable();
    self.ReceiptSubHead = ko.observable();
    self.LedgerId = ko.observable();
    self.Amount = ko.observable();
    self.HeadAmount = ko.observable();
    self.IsActive = ko.observable();
    self.EmployeeId = ko.observable();
    self.EmployeeCode = ko.observable();
    self.EmployeeName = ko.observable();
    self.ReferenceId = ko.observable();
    self.Remarks = ko.observable();
    self.ActionType = ko.observable();
    self.ActionTypeId = ko.observable();
};

var NoidaChallanVVM = function () {
    var self = this;
    self.ChallanVM = ko.observable(new ChallanPrototype());
    self.ReceiptVM = ko.observable(new ChallanReceiptPrototype());

    self.FinancialYear = ko.observable();

    self.ReceiptHeadAmountList = ko.observableArray([]);

    self.ChallanTypeList = ko.observableArray(
        [
            { Id: "1", Text: "PROPERTY" },
            //{ Id: "2", Text: "NOIDA JAL" },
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
            { Id: "1038", Text: "JAL(OA)" }
        ]
    );

    self.IsEmployeeBasedChallan = ko.computed(function () {
        if (self.ChallanVM().ChallanTypeId() == "4") {
            return true;
        }
        else {
            return false;
        }
    });

    self.BindPrimaryData = function (Id) {
        if (isNaN(Id)) {
            Id = Id();
        }
        self.BindCurrentFinancialYear();
        self.BindRidDropDownList(Id);
        self.BindDepartmentDropDownList();
        self.BindDivisionDropDownList();
        self.BindSectorDropDownList("Sector");
        self.BindBlockDropDownList("Block");
        //self.BindPlotDropDownList();
        self.BindVendingZoneDropDownList();
        self.BindPropertyTypeDropDownList();
        self.BindReceiptHeadDropDownList();
        self.BindReceiptSubHeadDropDownList();

        self.BindBankDropDownList();
        //self.BindBankBranchDropDownList();


        $("#ReceiptKendoGrid").data("kendoGrid").hideColumn(0);
    };

    self.BindCurrentFinancialYear = function () {
        $.get("/Common/GetFinancialYearListAsDataSource", function (data, status) {
            var currentFY = data.Data.find(x => x.IsCurrentFinancialYear == true).FYYearCode;
            var fyIndex = data.Data.findIndex(x => x.IsCurrentFinancialYear == true);
            self.ChallanVM().FinancialYear(currentFY);
            self.FinancialYear(currentFY);
        });
    };

    self.ChallanVM().ChallanTypeId.subscribe(function (item) {
        if (item == "1" || item == "4") {
            self.ChallanVM().IsRegistered("1");
            self.ChallanVM().IsRegistrationId("1");
        }
        else {
            self.ChallanVM().IsRegistered("0");
            self.ChallanVM().IsRegistrationId("0");
        }

        if (item == "1" || item == "2" || item == "3") {
            if (item == "2") {
                self.ChallanVM().Department_Id(94);
                self.ChallanVM().DepartmentName("JAL");
                $("#DepartmentDropDownList").data("kendoDropDownList").value(94);
            }
            if (item == "3") {
                self.ChallanVM().Department_Id(90);
                self.ChallanVM().DepartmentName("GENERAL ADMIN");
                $("#DepartmentDropDownList").data("kendoDropDownList").value(90);
            }
            $('.lbl-rid').text("Registration Id");
            $("#RegistrationIdDropDownList").data("kendoDropDownList").enable(true);
        }
        else if (item == "4") {
            $("#ReceiptKendoGrid").data("kendoGrid").showColumn(0);

            self.ChallanVM().Department_Id(80);
            self.ChallanVM().DepartmentName("SALARY AND BILL");
            $("#DepartmentDropDownList").data("kendoDropDownList").value(80);

            $('.lbl-rid').text("Employee Id");
            $("#RegistrationIdDropDownList").data("kendoDropDownList").enable(true);
        }
        else if (item == "5") {
            $("#ReceiptKendoGrid").data("kendoGrid").hideColumn(0);

            self.ChallanVM().Department_Id(80);
            self.ChallanVM().DepartmentName("SALARY AND BILL");
            $("#RegistrationIdDropDownList").data("kendoDropDownList").value('');
            $("#RegistrationIdDropDownList").data("kendoDropDownList").text('');
            $("#RegistrationIdDropDownList").data("kendoDropDownList").enable(false);

            $('.lbl-rid').text("Registration Id");
        }
        else {
            $("#ReceiptKendoGrid").data("kendoGrid").hideColumn(0);
            $('.lbl-rid').text("Registration Id");
            $("#RegistrationIdDropDownList").data("kendoDropDownList").enable(true);
        }
        self.DisplayReceiptColumn(item);
        self.BindRidDropDownList(item);
    });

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
    };


    self.BindRidDropDownList = function (typeId) {
        var filterType = (typeId == 1 ? "RID" : (typeId == 2 ? "RID" : (typeId == 3 ? "GA" : (typeId == 4 ? "Employee" : "Other"))));
        var _rid = jQuery("#RegistrationIdDropDownList").val();
        jQuery("#RegistrationIdDropDownList").kendoDropDownList({
            "change": self.RIdChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Challan/GetRegistrationIdListAsDataSource",
                        "data": { "TypeId": typeId, FilterType: filterType, Id: _rid }
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.RIdChangeEvent = function (e) {
        e.preventDefault();
        var item = e.sender._cascadedValue;
        var challanTypeId = self.ChallanVM().ChallanTypeId();
        var actionType = "Registered";
                         
        if (item != undefined && item != '' && item != null) {
            //if (challanTypeId == "1" || challanTypeId == "3") {
            //    //Common.Ajax('GET', '/Common/GetApplicantDetailForChallanById', { ActionType: actionType, ChallanTypeId: challanTypeId, RegistrationId: item }, 'json', self.RIdChangeEventSuccessResponse);
            //    Common.Ajax('GET', '/Challan/GetApplicantInfoDetailById', { ActionType: actionType, ChallanTypeId: challanTypeId, RId: item }, 'json', self.RIdChangeEventSuccessResponse);
            //}
            if (challanTypeId != "5") {
                Common.Ajax('GET', '/Challan/GetApplicantInfoDetailById', { ActionType: actionType, ChallanTypeId: challanTypeId, RId: item }, 'json', self.RIdChangeEventSuccessResponse);
            }

        }
        else {
            //kendo.ui.progress(windowWidget, false);
        }
    };

    self.RIdChangeEventSuccessResponse = function (response) {
        ko.mapping.fromJS(response, {}, self.ChallanVM);
        $('#SectorDropDownList').data("kendoDropDownList").value(response.Sector_Id);
        $('#BlockDropDownList').data("kendoDropDownList").value(response.Block_Id);
        $('#DepartmentDropDownList').data("kendoDropDownList").value(response.Department_Id);
        
        self.ChallanVM().PaymentMode("DD/Cash/Fund Transfer");
        if (response.IsRegistered == true) {
            self.ChallanVM().IsRegistered('1');
        }
        else {
            self.ChallanVM().IsRegistered('0');
        }

        if (self.ChallanVM().ChallanTypeId() == 4) {
            var _dueDate = new Date();
            _dueDate.setMonth(_dueDate.getMonth() + 3);
            self.ChallanVM().DueDate(_dueDate);
        }
        else {
            var _dDate = new Date();
            _dDate.setDate(_dDate.getDate() + 15);
            self.ChallanVM().DueDate(_dDate);
        }
    };

    self.BindDepartmentDropDownList = function () {
        jQuery("#DepartmentDropDownList").kendoDropDownList({  
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Challan/GetDepartmentList"
                    }
                },
                "pageSize": 100,
                "page": 0,
                "total": 0,
                "serverPaging": true,
                "serverFiltering": true,
                "filter": [],
                "schema": {
                    "data": "Data",
                    "total": "Total"
                }
            },
            "dataTextField": "Text",
            "filter": "contains",
            "dataValueField": "Id",
            "optionLabel": "---select---"
        });
    };

    self.FilterChallanType = function () {
        var id = $('#select-challan-type').val();
        return {
            FilterType: id == 1 ? "RID" : (id == 2 ? "Jal" : (id == 3 ? "GA" : (id == 4 ? "Employee" : "Other"))),
            TypeId: id
        };
    };

    self.BindSectorDropDownList = function (sector) {
        jQuery("#SectorDropDownList").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Challan/GetMasterSearchParameter",
                        "data": self.FilterSectorParameter
                    }
                },
                "pageSize": 999,
                "page": 0,
                "total": 0,
                "serverPaging": true,
                "serverFiltering": true,
                "filter": [],
                "schema": {
                    "data": "Data",
                    "total": "Total"
                }
            },
            "dataTextField": "Text",
            "filter": "contains",
            "autoBind": false,
            "dataValueField": "Id",
            "optionLabel": "--select--"
        });
    };

    self.FilterSectorParameter = function () {
        var id = self.ChallanVM().ChallanTypeId();
        return {
            ChallanTypeId: id,
            Department_Id: $('#DepartmentDropDownList').val(),
            ActionType: "Sector",
            Sector_Id: $('#SectorDropDownList').val()
        };
    };

    self.BindBlockDropDownList = function (block) {
        jQuery("#BlockDropDownList").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Challan/GetMasterSearchParameter",
                        "data": self.FilterBlockParameter
                    }
                },
                "pageSize": 999,
                "page": 0,
                "total": 0,
                "serverPaging": true,
                "serverFiltering": true,
                "filter": [],
                "schema": {
                    "data": "Data",
                    "total": "Total"
                }
            },
            "dataTextField": "Text",
            "filter": "contains",
            "autoBind": false,
            "dataValueField": "Id",
            "optionLabel": "---select---"
        });
    };

    self.FilterBlockParameter = function () {
        var id = self.ChallanVM().ChallanTypeId();
        return {
            ChallanTypeId: id,
            ActionType: "Block",
            Sector_Id: $('#SectorDropDownList').val()
        };
    };

    //self.BindPlotDropDownList = function () {
    //    jQuery("#PlotDropDownList").kendoDropDownList({
    //        "change": self.PlotDropDownListChangeAction,
    //        "dataSource": {
    //            "type": "aspnetmvc-ajax",
    //            "transport": {
    //                "read": {
    //                    "url": "/Challan/GetMasterSearchParameter",
    //                    "data": self.FilterPlotParameter
    //                }
    //            },
    //            "pageSize": 100,
    //            "page": 0,
    //            "total": 0,
    //            "serverPaging": true,
    //            "serverFiltering": true,
    //            "filter": [],
    //            "schema": {
    //                "data": "Data",
    //                "total": "Total"
    //            }
    //        },
    //        "dataTextField": "Text",
    //        "filter": "contains",
    //        "dataValueField": "Value",
    //        "optionLabel": "---select---"
    //    });
    //};

    //self.PlotDropDownListChangeAction = function (e) {
    //    var action = $('input[name=RegistrationType]:checked', '#div-allottee-type').val();
    //    if (action == 'UnRegistered') {
    //        if (self.ChallanVM().Plot_No() != "") {
    //            GetPropertyDetail(action);
    //            //ChallanGridEvent();
    //        }
    //    }
    //};

    //self.FilterPlotParameter = function () {
    //    var id = self.ChallanVM().ChallanTypeId();
    //    return {
    //        ChallanTypeId: id,
    //        ActionType: self.ChallanVM().ChallanTypeId() == "3" ? "AllocationId" : "Plot",
    //        Sector_Id: $('#SectorDropDownList').val(),
    //        Block_Id: $('#BlockDropDownList').val()
    //    };
    //};

    self.BindDivisionDropDownList = function () {
        jQuery("#DivisionDropDownList").kendoDropDownList({
            "dataSource": {
                "transport": {
                    "read": {
                        "url": "/Challan/GetDivisionListAsDataSource",
                        "data": self.FilterDepartmentParam
                    }
                },
                "pageSize": 100,
                "page": 0,
                "total": 0,
                "serverPaging": true,
                "serverFiltering": true,
                //"filter": [],
                "schema": {
                    "data": "Data",
                    "total": "Total"
                }
            },
            "dataTextField": "Text",
            "filter": "contains",
            "dataValueField": "Id",
            "optionLabel": "---select---",
            "cascadeFrom": "DepartmentDropDownList",
            "cascadeFromField": "RefId"
        });
    };

    self.FilterDepartmentParam = function () {
        return { RefId: self.ChallanVM().Department_Id() };
    };

    self.BindVendingZoneDropDownList = function () {
        jQuery("#VendingZoneDropDownList").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Challan/GetVendingZoneListAsDataSource"
                    }
                },
                "pageSize": 100,
                "page": 0,
                "total": 0,
                "serverPaging": true,
                "serverFiltering": true,
                "filter": [],
                "schema": {
                    "data": "Data",
                    "total": "Total"
                }
            },
            "dataTextField": "Text",
            "filter": "contains",
            "dataValueField": "Id",
            "optionLabel": "---select---"
        });
    };

    self.BindPropertyTypeDropDownList = function () {
        jQuery("#PropertyTypeDropDownList").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Challan/GetPropertyTypeListAsDataSource"
                    }
                },
                "pageSize": 100,
                "page": 0,
                "total": 0,
                "serverPaging": true,
                "serverFiltering": true,
                "filter": [],
                "schema": {
                    "data": "Data",
                    "total": "Total"
                }
            },
            "dataTextField": "Text",
            "filter": "contains",
            "dataValueField": "Id",
            "optionLabel": "---select---"
        });
    };


    self.BindReceiptHeadDropDownList = function () {
        jQuery("#ReceiptTypeDropDownList").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Challan/GetReceiptTypeListAsDataSource",
                        "data": self.FilterReceiptTypeList
                    }
                },
                "pageSize": 100,
                "page": 0,
                "total": 0,
                "serverPaging": true,
                "serverFiltering": true,
                "filter": [],
                "schema": {
                    "data": "Data",
                    "total": "Total"
                }
            },
            "dataTextField": "Text",
            "filter": "contains",
            "autoBind": false,
            "dataValueField": "Id",
            "optionLabel": "---select---"
        });
    };

    self.FilterReceiptTypeList = function () {
        var typeid = $('#select-challan-type').val();
        var _DepartmentId = $('#DepartmentDropDownList').val();
        var id = typeid == 2 ? 7 : (typeid == 3 ? 8 : (typeid == 4 ? 9 : (typeid == 5 ? parseInt(_DepartmentId) : (parseInt(_DepartmentId) == 7 ? 3 : parseInt(_DepartmentId)))));
        var headId = $('#ReceiptTypeDropDownList').val();
        return {
            //FilterType: id == 1 ? "RID" : (id == 2 ? "Jal" : (id == 3 ? "GA" : (id == 4 ? "Employee" : "Other"))),
            FilterType: "ReceiptType",
            Id: id,
            RefId: typeid
        };
    };

    self.BindReceiptSubHeadDropDownList = function () {
        jQuery("#ReceiptHeadDropDownList").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Challan/GetReceiptHeadMasterAsDataSource"
                    }
                },
                "pageSize": 100,
                "page": 0,
                "total": 0,
                "serverFiltering": true,
                "filter": [],
                "schema": {
                    "data": "Data",
                    "total": "Total"
                }
            },
            "dataTextField": "ReceiptHead",
            "filter": "contains",
            "autoBind": true,
            "dataValueField": "ReceiptId",
            "optionLabel": "---select---",
            "cascadeFrom": "ReceiptTypeDropDownList",
            "cascadeFromField": "ReceiptRefId"
        });
    };

    self.ReceiptVM().ReceiptSubHeadId.subscribe(function (rshid) {
        if (rshid != undefined && rshid != "" && rshid != null) {
            self.ReceiptVM().ReceiptHead($('#ReceiptTypeDropDownList').data("kendoDropDownList").text());
            self.ReceiptVM().ReceiptSubHead($('#ReceiptHeadDropDownList').data("kendoDropDownList").text());
        }
    });

    self.BindBankDropDownList = function () {
        jQuery("#BankDropDownList").kendoDropDownList({
            "change": self.BankDropDownChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Challan/GetChallanBankListAsDataSource",
                        "data": self.FilterBankByPaymentType
                    }
                },
                "pageSize": 100,
                "page": 0,
                "total": 0,
                "serverPaging": true,
                "serverFiltering": true,
                "filter": [],
                "schema": {
                    "data": "Data",
                    "total": "Total"
                }
            },
            "dataTextField": "BankName",
            "filter": "contains",
            "autoBind": false,
            "dataValueField": "BankId",
            "optionLabel": "---select---"
        });
    };

    self.FilterBankByPaymentType = function () {
        var rbtnPayType = $('input[name=pay-type]:checked').val();
        //alert(rbtnPayType);
        return {
            PaymentMode: rbtnPayType,
            IsOffline: true,
            IsOnline: true
        };
    };

    self.BankDropDownChangeEvent = function (e) {
        //e.preventDefault();
        var item = e.sender._cascadedValue;
        var bdl = e.sender.dataSource._data.find(x => x.BankId == item);
        self.ChallanVM().BankName(bdl.BankName);
        self.ChallanVM().Branch_Id(bdl.BranchId);
        self.ChallanVM().BranchName(bdl.BranchName);
        self.ChallanVM().IFSCCode(bdl.IFSCcode);
        self.ChallanVM().BankAccountNumber(bdl.AccountNumber);
        self.ChallanVM().BankBranchCode(bdl.BanksBranchCode);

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
        //var tchalan = new ChallanReceiptPrototype();
        //ko.mapping.fromJS(self.ReceiptVM(), {}, tchalan);
        //self.ReceiptHeadAmountList.push(tchalan);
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
                self.ReceiptVM().ReceiptHead($('#ReceiptTypeDropDownList').data("kendoDropDownList").text());
                self.ReceiptVM().ReceiptSubHead($('#ReceiptHeadDropDownList').data("kendoDropDownList").text());

                if (self.ChallanVM().ChallanTypeId() == "4") {
                    self.ReceiptVM().EmployeeId(self.ChallanVM().Rid());
                    self.ReceiptVM().ReferenceId(self.ChallanVM().Rid());
                    self.ReceiptVM().EmployeeCode(self.ChallanVM().Rid());
                    self.ReceiptVM().EmployeeName(self.ChallanVM().Allottee());
                }
                else {
                    self.ReceiptVM().RId(self.ChallanVM().Rid());
                }

                var _headAmount = self.ReceiptVM().HeadAmount();
                self.ReceiptVM().HeadAmount(Math.ceil(_headAmount));
                var tchalan = new ChallanReceiptPrototype();
                ko.mapping.fromJS(self.ReceiptVM(), {}, tchalan);
                self.ReceiptHeadAmountList.push(tchalan);

                //self.ReceiptVM(new TransactionPrototype());
                self.ReceiptVM().ReceiptHead('');
                self.ReceiptVM().ReceiptSubHead('');
                self.ReceiptVM().HeadAmount('');
                $('#ReceiptTypeDropDownList').data("kendoDropDownList").text('');
                $('#ReceiptHeadDropDownList').data("kendoDropDownList").text('');
            }
            else {
                alertify.alert("RECEIPT TRANSACTION", $('#ReceiptHeadDropDownList').data("kendoDropDownList").text() + " already added.");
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
            var amtwords = UtilityJS.INRInWords(self.ChallanVM().TotalAmount()) + " Only";
            self.ChallanVM().TotalAmountInWords(amtwords);
            return UtilityJS.INRInWords(self.ChallanVM().TotalAmount()) + " Only";
        }
    });

    self.GenerateChallan = function () {
        if ($("#challan-form-content").validationEngine('validate', { validateNonVisibleFields: false })) {
            var _challanType = $("#ChallanTypeSelectOption option:selected").text();
            var _division = $('#DivisionDropDownList').data("kendoDropDownList").text();
            var _propertyType = $('#PropertyTypeDropDownList').data("kendoDropDownList").text();
            self.ChallanVM().ChallanType(_challanType);
            var rflag = self.ChallanVM().IsRegistered() == "1" ? true : false;
            self.ChallanVM().IsRegistered(rflag);
            self.ChallanVM().IsRegistrationId(rflag);
            self.ChallanVM().Division(_division);
            self.ChallanVM().PropertyType(_propertyType);
            self.ChallanVM().CategoryTypeId(_division);
            self.ChallanVM().CategoryType(_division);
            ko.mapping.fromJS(self.ReceiptHeadAmountList, {}, self.ChallanVM().ChallanTransList);     //TransactionHeadList
            ko.mapping.fromJS(self.ReceiptHeadAmountList, {}, self.ChallanVM().TransactionHeadList);     //TransactionHeadList
            alertify.confirm('NOIDA RECEIPT CHALLAN', 'Are You sure to create a challan?', function () { self.SaveChallan(); }, function () { alertify.error('Canceled'); });
            
        }
        else {
            $("#challan-form-container").validationEngine({});
        }
    };

    self.SaveChallan = function () {
        $.ajax({
            url: '/Challan/SaveAndGenerateChallan',
            data: ko.toJSON(self.ChallanVM()),
            contentType: 'application/json; charset=utf-8',
            method: 'POST',
            type: 'POST',
            success: function (response) {
                if (response.Message == "SUCCESS") {
                    //alertify.alert("Challan Info", "Challan updated successfully.", function () { window.location.reload(true); });
                    $("#divChallanBody").html(response.HtmlContent);
                    $('#divPrintChallan').modal('show');

                    self.ChallanVM(new ChallanPrototype());
                    self.ReceiptHeadAmountList.removeAll();

                    $('#RegistrationIdDropDownList').data("kendoDropDownList").text('');
                    //$('#DepartmentDropDownList').data("kendoDropDownList").text('');
                    $('#DivisionDropDownList').data("kendoDropDownList").text('');
                    $('#PropertyTypeDropDownList').data("kendoDropDownList").text('');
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

    self.IsPANValidFormat = function () {
        var value = $("#PAN").val().trim();
        var regex1 = /^[A-Z]{5}\d{4}[A-Z]{1}$/;
        if (!regex1.test(value) || value.length != 10) {
            return false;
        }
        return true;
    };

    self.IsGSTNoValidFormat = function () {
        var gstValue = $("#GST_No").val().trim();
        var regex1 = /^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z]{1}[0-9]{1}[A-Z]{1}[0-9]{1}$/;
        if (gstValue == '') {
            $("#GST_No").val('');
        }

        if (!regex1.test(gstValue) || gstValue.length != 15) {
            alertify.error("Invalid GST Number, enter correct format.");
            $("#GST_No").val('');
            return false;
        }
        return true;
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
        frameDoc.document.write('<style>.td-amount {padding-right: 30px;}#divChallanBody {padding: 5px;font-size:10pt;}#authorityChallan {border: 1px solid black;padding: 5px;} .v-lbl{font-size:11pt;}.lbl-amount{font-size:9pt;} .h4-noida{margin-bottom:2px;font-size:14pt;}.h5-noida{margin-bottom:2px;}.h6-noida{margin-bottom:1px;}.h4-pmode{margin-bottom:2px;}</style>');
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
