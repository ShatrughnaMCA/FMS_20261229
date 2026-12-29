var PropertyPrototype = function (){
    var self = this;
    self.Id = ko.observable();
    self.RegistrationId = ko.observable();
    self.PropertyId = ko.observable();
    self.DepartmentId = ko.observable();
    self.Department = ko.observable();
    self.DivisionId = ko.observable();
    self.Division = ko.observable();
    self.VendingZoneId = ko.observable();
    self.VendingZone = ko.observable();
    self.FormNo = ko.observable();
    self.ControlNo = ko.observable();
    self.SectorId = ko.observable();
    self.Sector = ko.observable();
    self.BlockId = ko.observable();
    self.Block = ko.observable();
    self.PlotNo = ko.observable();
    self.Unit = ko.observable();
    self.StructureId = ko.observable();
    self.Structure = ko.observable();
    self.Location = ko.observable();
    self.CategoryId = ko.observable();
    self.Category = ko.observable();
    self.PropertyTypeId = ko.observable();
    self.PropertyType = ko.observable();
    self.TotalArea = ko.observable();
    self.StatusId = ko.observable();
    self.Status = ko.observable();

    self.PartyName = ko.observable();
    self.PartyCode = ko.observable();
    self.Gender = ko.observable();
    self.PartyType = ko.observable();
    self.AddressI = ko.observable();
    self.AddressII = ko.observable();
    self.MobileNo = ko.observable();
    self.EmailId = ko.observable();
    self.PAN = ko.observable();
    self.GSTNo = ko.observable();
    self.AllotmentDate = ko.observable();
    self.LeaseDeedDate = ko.observable();
    self.LeaseStartDate = ko.observable();
    self.LeaseEndDate = ko.observable();
    self.PossessionDate = ko.observable();
    self.FunctionalDate = ko.observable();

}

var PropertyVVM = function () {
    var self = this;
    self.PropertyVM = ko.observable(new PropertyPrototype());

    self.PropertyList = ko.observableArray([]);

    self.PropertyTypeDropDownList = ko.observable(
        [
            { Value: "PIMS", Text: "PROPERTY" },
            { Value: "GENERALADMIN", Text: "GENERAL ADMIN" }
        ]
    );

    self.ActivePage = ko.observable();
    self.InitializePropertyPage = function (){
        self.ActivePage("PROPERTY");
        self.BindSectorDropDownList("PIMS");
        self.BindBlockDropDownList("PIMS");
    }

    self.BindSectorDropDownList = function (type) {
        jQuery("#SectorDropDownList").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Challan/GetSectorListAsDataSource",
                        "data": { "FilterType": type }
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    }

    self.BindBlockDropDownList = function (type) {
        jQuery("#BlockDropDownList").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Challan/GetBlockListAsDataSource",
                        "data": { "FilterType": type }
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    }

    self.SearchPropertyDetail = function () {
        var _param = ko.toJSON(self.PropertyVM);

        if (item != undefined && item != '' && item != null) {
            Common.Ajax('GET', '/Challan/GetPropertyInfoByPropertyNo', _param, 'json', PropertyBindingSuccessHandler);
            function PropertyBindingSuccessHandler(response) {
                ko.mapping.fromJS(response, {}, _vvm.PropertyVM);
            }
        }
        else {
           
        }
    }


}

var ChallanPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.Rid = ko.observable();
    self.Department_Id = ko.observable();
    self.Challan_Id = ko.observable();
    self.Sector_Id = ko.observable();
    self.Block_Id = ko.observable();
    self.Plot_No = ko.observable();
    self.Allottee = ko.observable();
    self.Address = ko.observable();
    self.Mobile_No = ko.observable();
    self.Email = ko.observable();
    self.Content = ko.observable();
    self.Generate_Date = ko.observable();
    self.Bank_Id = ko.observable();
    self.Branch_Id = ko.observable();
    self.Account_Number = ko.observable();
    self.PAN = ko.observable();
    self.GST_No = ko.observable();
    self.Is_Verified = ko.observable();
    self.Is_Active = ko.observable();
    self.Created_By = ko.observable();
    self.Created_Date = ko.observable();
    self.Modified_By = ko.observable();
    self.Modified_Date = ko.observable();
    self.ServiceRequestNo = ko.observable();
    self.ChallanTypeId = ko.observable();
    self.IFSCCode = ko.observable();
    self.Sector_Name = ko.observable();
    self.Block_Name = ko.observable();
    self.Comment = ko.observable();
    self.ReceivedFrom = ko.observable();

    self.ReceivedFromOrg = ko.observable();
    self.ChequeNumber = ko.observable();
    self.ChequeDate = ko.observable();
    self.TotalAmount = ko.observable();
    self.CategoryTypeId = ko.observable();
    self.PaymentMode = ko.observable();
    self.OldChallanId = ko.observable();
    self.BankAccountNumber = ko.observable();
    self.TransactionId = ko.observable();
    self.ReceiptNumber = ko.observable();
    self.IsEditChallan = ko.observable();
    self.FormNumber = ko.observable();
    self.CreatedUser = ko.observable();
    self.ChequeAmount = ko.observable();

    self.DivisionId = ko.observable();
    self.VendingZoneId = ko.observable();
    self.EventId = ko.observable();
    self.SchemeId = ko.observable();
    self.ControlNo = ko.observable();
    self.JalChallanId = ko.observable();
    self.ConsumerNo = ko.observable();
    self.Connection = ko.observable();
    self.BillPeriod = ko.observable();
    self.PipeSize = ko.observable();
    self.PropertyType = ko.observable();
    self.Description = ko.observable();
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

    self.TransactionHeadList = ko.observableArray([]);

    self.UserRefId = ko.observable();

    self.Declaration = ko.observable("We hereby declare that all the above informations are correct to the best of our knowledge. In case of false or misleading information, we would be liable for it.");
}

var ChallanTransPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.Rid = ko.observable();
    self.Challan_Master_Id = ko.observable();
    self.Head_Id = ko.observable();
    self.Subhead_Id = ko.observable();
    self.Amount = ko.observable();
    self.Is_Active = ko.observable();
    self.Created_By = ko.observable();
    self.Created_Date = ko.observable();
    self.Modified_By = ko.observable();
    self.Modified_Date = ko.observable();
    self.EmployeeCode = ko.observable();
    self.EmployeeName = ko.observable();
    self.ReferenceId = ko.observable();
    self.Remarks = ko.observable();
    self.TDS = ko.observable();
    self.CGST = ko.observable();
    self.SGST = ko.observable();
    self.IGST = ko.observable();

    self.ReceiptHead = ko.observable();
    self.ReceiptSubHead = ko.observable();
}

var ChallanTransactionPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.RId = ko.observable();
    self.ChallanMasterId = ko.observable();
    self.ReceiptHeadId = ko.observable();
    self.ReceiptSubHeadId = ko.observable();
    self.HeadAmount = ko.observable();
    self.TDS = ko.observable();
    self.CGST = ko.observable();
    self.SGST = ko.observable();
    self.IGST = ko.observable();
    self.EmployeeCode = ko.observable();
    self.EmployeeName = ko.observable();
    self.ReferenceId = ko.observable();
    self.Remarks = ko.observable();
    self.IsActive = ko.observable();
    self.CreatedBy = ko.observable();
    self.CreatedDate = ko.observable();
    self.ModifiedBy = ko.observable();
    self.ModifiedDate = ko.observable();

    self.ReceiptHead = ko.observable();
    self.ReceiptSubHead = ko.observable();
}

var FinancialYearPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.FYStartDate = ko.observable();
    self.FYEndDate = ko.observable();
    self.FYYearCode = ko.observable();
    self.FinancialYear = ko.computed(function () {
        if (self.FYYearCode() != undefined)
            return self.FYYearCode();
    }, self);
}

var RegistrationType = function () {
    return [
        { Name: "Yes", IsSelected: ko.observable(true) },
        { Name: "No", IsSelected: ko.observable(false) }
    ];
}

var GSTStatus = function () {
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

var ChallanMasterVVM = function () {
    var self = this;
    self.HeaderText = ko.observable("Property Details");
    self.RidLabelText = ko.observable("Registration Id");

    self.ChallanVM = ko.observable(new ChallanPrototype());
    self.ChallanTransVM = ko.observable(new ChallanTransPrototype());

    //self.Challan = ko.observable(new ChallanVVM());
    //self.ChallanTypeAR = ko.observableArray(new ChallanType());
    self.RegistrationAR = ko.observableArray([]);
    self.RegistrationTypeAR = ko.observableArray(new RegistrationType());
    self.GSTAR = ko.observable(new GSTStatus());
    self.ReceiptHeadAmountList = ko.observableArray([]);

    self.ChallanTypeDropDownList = ko.observable(
        [
            { Id: "1", Text: "Property" },
            //{ Id: "2", Text: "Noida Jal" },
            { Id: "3", Text: "General Admin" },
            { Id: "4", Text: "Sallary And Bill" },
            { Id: "5", Text: "Other" }
        ]
    );

    self.GSTTypeList = ko.observableArray([
        { TypeName: "CGST/SGST", TypeValue: "CGST/SGST" }//,
        //{ TypeName: "IGST", TypeValue: "IGST" }
    ]);

    self.IsOtherChallan = ko.computed(function () {
        if (self.ChallanVM().ChallanTypeId() == "5") {
            return false;
        }
        else {
            return true;
        }
    });

    self.IsPropertyChallan = ko.computed(function () {
        return self.ChallanVM().ChallanTypeId() == "4" ? "di-none" : "";
    });

    self.IsSalaryAndBillChallan = ko.computed(function () {
        return self.ChallanVM().ChallanTypeId() != "4" ? "di-none" : "";
    });

    self.IsGeneralAdminChallan = ko.computed(function () {
        return self.ChallanVM().ChallanTypeId() != "3" ? "di-none" : "";
    });

    self.IsPropertyRegistered = ko.observable(true);
    self.IsGSTNoAvailable = ko.observable(true);
    self.GSTTypeCheckedAction = ko.observable("CGST/SGST");

    //self.IsReceiptSelected = ko.observable(false);
    self.IsReceiptSelected = ko.pureComputed(function () {
        if (self.ChallanTransVM().Subhead_Id() != undefined && self.ChallanTransVM().Subhead_Id() != "" && self.ChallanTransVM().Subhead_Id() != null) {
            return true;
        }
        else {
            return false;
        }
    });

    self.IsReceiptHeadAmountAdded = ko.pureComputed(function () {
        var _receiptList = self.ReceiptHeadAmountList();
        if (_receiptList != undefined && _receiptList != null && _receiptList.length > 0) {
            return true;
        }
        else {
            return false;
        }
    });

    self.IsReadyToGenerateChallan = ko.pureComputed(function () {
        var _bankId = self.ChallanVM().Bank_Id();
        if (_bankId != undefined && _bankId != "" && _bankId != null) {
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

        self.BindRidDropDownList(Id);
        self.BindDepartmentDropDownList();
        self.BindSectorDropDownList("Sector");
        self.BindBlockDropDownList("Block");
        self.BindReceiptHeadDropDownList();
        self.BindReceiptSubHeadDropDownList();
        self.BindBankDropDownList();
        self.BindBankBranchDropDownList();

        self.BindDivisionDropDownList();
        self.BindVendingZoneDropDownList();

        $('#IGST').attr("readonly", true);
    };

    self.TotalChallanAmount = ko.computed(function () {
        var _receipt = self.ReceiptHeadAmountList();
        var _total = 0;
        var _cgst = 0;
        var _sgst = 0;
        var _igst = 0;
        if (_receipt != undefined && _receipt.length > 0) {
            $.each(_receipt, function (index) {
                _total = parseInt(_total) + parseInt(_receipt[index].Amount());
                var cgst = _receipt[index].CGST();
                var sgst = _receipt[index].SGST();
                var igst = _receipt[index].IGST();
                cgst = isNaN(Number(cgst)) ? 0 : Number(_receipt[index].CGST());
                sgst = isNaN(Number(sgst)) ? 0 : Number(_receipt[index].SGST());
                igst = isNaN(Number(igst)) ? 0 : Number(_receipt[index].IGST());
                _cgst = parseInt(_cgst) + parseInt(cgst);
                _sgst = parseInt(_sgst) + parseInt(sgst);
                _igst = parseInt(_igst) + parseInt(igst);
            });
        }

        return parseInt(_total) + parseInt(_cgst) + parseInt(_sgst) + parseInt(_igst);
    });

    self.TotalAmountInWords = ko.pureComputed(function () {
        return UtilityJS.INRInWords(self.TotalChallanAmount());
    });

    self.ChallanVM().ChallanTypeId.subscribe(function (item) {
        if (item == "1" || item == "3") {
            self.HeaderText("Property Details");
            self.RidLabelText("Registration Id");
            //self.IsJalChallan();
        }
        else if (item == "4") {
            self.HeaderText("Employee/Cheque Details");
            self.RidLabelText("Employee Code");
        }
        else {
            self.HeaderText("Property/Other Details");
            self.RidLabelText("Registration Id");
            //self.IsOtherChallan(false);
        }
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

    self.RegistrationIdChangeEvent = function (e) {
        e.preventDefault();
        var item = e.sender._cascadedValue;
        var challanTypeId = _vvm.ChallanVM().ChallanTypeId();
        var actionType = _vvm.IsPropertyRegistered() == false ? "UnRegistered" : "Registered";

        if (item != undefined && item != '' && item != null) {
            Common.Ajax('GET', '/Challan/GetApplicantDetailForChallanById', { ActionType: actionType, ChallanTypeId: challanTypeId, Rid: item }, 'json', PropertyBindingSuccessHandler);
            function PropertyBindingSuccessHandler(response) {
                ko.mapping.fromJS(response, {}, _vvm.ChallanVM);
                $('#SectorId').data("kendoDropDownList").value(response.Sector_Id);
                $('#BlockId').data("kendoDropDownList").value(response.Block_Id);
                $('#DepartmentId').data("kendoDropDownList").value(response.Department_Id);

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
                        "url": "/Challan/GetMasterSearchParameter",
                        //"data": FilterChallanType
                        "data": { "ActionType": sector }
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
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
                        "url": "/Challan/GetMasterSearchParameter",
                        //"data": FilterChallanType
                        "data": { "ActionType": "Block" }
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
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
                        //"url": "/Common/GetDropDownListByTypeAsDataSource",
                        //"data": FilterChallanType
                        //"data": { "FilterType": "Department", "ReturnType": "All" }
                        "url": "/Challan/GetDepartmentList",
                        "data": { FilterType: "All" }
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindDivisionDropDownList = function () {
        jQuery("#DivisionId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Common/GetDivisionListAsDataSource"
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Division", "dataValueField": "DivisionId", "filter": "contains", "optionLabel": "---select---",
            "cascadeFrom": "DepartmentId", "cascadeFromField": "DepartmentId"
        });
    };

    self.BindVendingZoneDropDownList = function () {
        jQuery("#VendingZoneId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Common/GetVendingZoneListAsDataSource"
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "VendingZone", "dataValueField": "VendingZoneId", "filter": "contains", "optionLabel": "---select---"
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
            "cascadeFrom": "BankId", "cascadeFromField": "BankId"
        });
    }

    self.BranchIdChangeEvent = function (e) {
        e.preventDefault();
        var item = e.sender._cascadedValue;
        if (item != "" && item != undefined) {
            var bdl = e.sender.dataSource._data.find(x => x.BranchId == item);
            self.ChallanVM().BankAccountNumber(bdl.AccountNumber);
            self.ChallanVM().IFSCCode(bdl.IFSCcode);
        }
        else {
            self.ChallanVM().BankAccountNumber('');
            self.ChallanVM().IFSCCode('');
        }
    }

    self.AddReceiptHeadAmount = function (e) {
        var _CTVM = self.ChallanTransVM();
        if (_CTVM.Head_Id() == undefined || _CTVM.Head_Id() == "") {
            alertify.error("Please select Receipt Type");
            return false;
        }
        else if (_CTVM.Subhead_Id() == undefined || _CTVM.Subhead_Id() == "") {
            alertify.error("Please select Receipt Head");
            return false;
        }
        else if (_CTVM.Amount() == undefined || _CTVM.Amount() == "") {
            alertify.error("Please Enter Head Amount");
            return false;
        }
        else {
            var _receipt = self.ReceiptHeadAmountList();
            var flag = true;
            if (_receipt != undefined && _receipt.length > 0) {
                $.each(_receipt, function (index) {
                    if (self.ChallanTransVM().Subhead_Id() == _receipt[index].Subhead_Id()) {
                        flag = false;
                    }
                });
            }
            if (flag) {
                var rflag = true;
                var _departmentId = self.ChallanVM().Department_Id();
                var _receiptHeadId = self.ChallanTransVM().Subhead_Id();
                var _gstNo = self.ChallanVM().GST_No();
                if (parseInt(_receiptHeadId) == 4 || parseInt(_receiptHeadId) == 11) {
                    if (parseInt(_departmentId) == 1 || parseInt(_departmentId) == 2 || parseInt(_departmentId) == 4) {
                        if (_gstNo == undefined || _gstNo == '' || _gstNo == null) {
                            rflag = false;
                        }
                    }
                }
                if (rflag) {
                    self.ChallanTransVM().ReceiptHead($('#ReceiptHeadId').data("kendoDropDownList").text());
                    self.ChallanTransVM().ReceiptSubHead($('#ReceiptSubHeadId').data("kendoDropDownList").text());

                    var receipt = new ChallanTransPrototype();
                    ko.mapping.fromJS(self.ChallanTransVM(), {}, receipt);
                    self.ReceiptHeadAmountList.push(receipt);
                    self.ChallanTransVM(new ChallanTransPrototype());
                    $('#ReceiptHeadId').data("kendoDropDownList").value('');
                    $('#ReceiptSubHeadId').data("kendoDropDownList").value('');
                }
                else {
                    alertify.alert("GST Info", "Please contact Noida Authority Main Administrative Building and update GST No.");
                }
            }
            else {
                alertify.alert("Receipt Head/Subhead", $('#ReceiptSubHeadId').data("kendoDropDownList").text() + " already added.");
            }
        }
    }
    self.RemoveReceiptHeadAmount = function (e) {
        self.ReceiptHeadAmountList.remove(e);
    }

    self.ReceiptHeadAmountBlurEvent = function (e) {
        var _headAmount = self.ChallanTransVM().Amount();
        const num = Number(_headAmount);
        if (isNaN(num)) {
            self.ChallanTransVM().CGST('');
            self.ChallanTransVM().SGST('');
            self.ChallanTransVM().IGST('');
        }
        else {
            self.CalculateReceiptHeadGST();
        }
    }

    self.GSTTypeCheckedAction.subscribe(function (type) {
        if (type == 'IGST') {
            self.ChallanTransVM().CGST('');
            self.ChallanTransVM().SGST('');
            $('#CGST').attr("readonly", true);
            $('#SGST').attr("readonly", true);
            $('#IGST').attr("readonly", false);
        }
        else {
            self.ChallanTransVM().IGST('');
            $('#IGST').attr("readonly", true);
            $('#CGST').attr("readonly", false);
            $('#SGST').attr("readonly", false);
        }
        self.CalculateReceiptHeadGST();
    });

    self.CalculateReceiptHeadGST = function () {
        var _receipt = self.ChallanTransVM();
        if (_receipt != undefined && _receipt != null) {
            var _departmentId = self.ChallanVM().Department_Id();
            if (parseInt(_departmentId) == 1 || parseInt(_departmentId) == 2 || parseInt(_departmentId) == 4) {
                var _receiptId = _receipt.Subhead_Id();
                if (parseInt(_receiptId) == 4 || parseInt(_receiptId) == 11) {
                    var rbtn = $('input[name=GST_Type]:checked').val();
                    //alert(rbtn);
                    if (rbtn == 'IGST') {
                        var _HeadAmount = self.ChallanTransVM().Amount();
                        var igst = (parseInt(_HeadAmount) * 18) / 100;
                        self.ChallanTransVM().IGST(igst);
                        self.ChallanTransVM().CGST('');
                        self.ChallanTransVM().SGST('');
                    }
                    else {
                        var _HeadAmount = self.ChallanTransVM().Amount();
                        var cgst = (parseInt(_HeadAmount) * 9) / 100;
                        self.ChallanTransVM().CGST(cgst);
                        self.ChallanTransVM().SGST(cgst);
                        self.ChallanTransVM().IGST('');
                    }
                }
            }
        }
    }

    self.SaveAndGenerateChallan = function () {
        if ($("#challan-form-area").validationEngine('validate', { validateNonVisibleFields: false })) {
            var url = '/Challan/SaveAndGenerateChallan';
            //var dataToPost = ko.toJSON({
            //    ExpenseVoucherMasterVM: self.ExpenseVoucherMasterVM,
            //});
            self.ChallanVM().TransactionHeadList = self.ReceiptHeadAmountList;
            var dataToPost = ko.toJSON(self.ChallanVM);
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveChallanSuccessResponse);
        }
        else {
            $("#challan-form-area").validationEngine({});
        }
    }

    self.SaveChallanSuccessResponse = function (response) {
        if (response != null) {
            alertify.alert('Noida Payment Challan', 'Challan Number:' + response.Id, function () { window.location.reload(true); });
            //window.location.reload(true);
        }
        else {
            alertify.error("Network Error, try again later");
        }
    }

    self.CancelData = function () {
        window.location.href = "/Challan/DownloadAuthorityChallan?challanId=800437949"
    }

    self.DeclarationText = ko.observable("We hereby declare that all the above informations are correct to the best of our knowledge. In case of false or misleading information, we would be liable for it.");
}



//jQuery(function () {
//    jQuery("#BillStartDate").kendoDatePicker({
//        "format": "d-MMM-yyyy",
//        "min": new Date(1900, 0, 1, 0, 0, 0, 0),
//        "max": new Date(2099, 11, 31, 0, 0, 0, 0)
//    });

//    jQuery("#BillEndDate").kendoDatePicker({
//        "format": "d-MMM-yyyy",
//        "min": new Date(1900, 0, 1, 0, 0, 0, 0),
//        "max": new Date(2099, 11, 31, 0, 0, 0, 0)
//    });
//    jQuery("#ChequeDate").kendoDatePicker({
//        "format": "d-MMM-yyyy",
//        "min": new Date(1900, 0, 1, 0, 0, 0, 0),
//        "max": new Date(2099, 11, 31, 0, 0, 0, 0)
//    });
//});

