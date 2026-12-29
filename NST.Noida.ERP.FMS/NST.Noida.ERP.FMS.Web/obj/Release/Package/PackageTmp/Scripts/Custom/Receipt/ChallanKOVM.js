var ChallanPrototype = function () {
    self = this;
    self.Id = ko.observable();
    self.ChallanId = ko.observable();
    self.ChallanNo = ko.observable();
    self.ChallanTypeId = ko.observable("1");
    self.ChallanType = ko.observable("PROPERTY");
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
    self.StartDate = ko.observable();
    self.EndDate = ko.observable();
    self.DueDate = ko.observable();
    var _dueDate = new Date();
    _dueDate.setDate(_dueDate.getDate() + 15);
    self.DueDate(_dueDate);

    self.FinancialYear = ko.observable();

    self.ConsumerType = ko.observable();
    self.ConnectionType = ko.observable();
    self.PipeSize = ko.observable();
    self.BillPeriod = ko.observable();
    self.BillStartDate = ko.observable();
    self.BillEndDate = ko.observable();
    self.BillDueDate = ko.observable();

    self.ActionType = ko.observable("LOCALHOST");
    self.ActionTypeId = ko.observable();
    self.ReturnType = ko.observable();
    self.ReturnTypeId = ko.observable();
    self.FilterType = ko.observable();

    self.IsVerified = ko.observable();
    self.IsActive = ko.observable();
    self.IsRegistered = ko.observable("1");
    self.IsEmployeeChallan = ko.observable("1");

    self.AmountInWords = ko.observable();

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
    self.ChallanVM = ko.observable(new ChallanPrototype());
    self.ReceiptVM = ko.observable(new TransactionPrototype());

    self.ReceiptHeadAmountList = ko.observableArray([]);
    self.RegistrationIdLabel = ko.observable("Registration Id");
    //self.RidLabelText = ko.observable("Registration Id");  
    self.FinancialYear = ko.observable();
    self.ActivePage = ko.observable();
      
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
            { Id: "NEW CONNECTION", Text: "NEW CONNECTION" },
            { Id: "SEWER TREATED WATER", Text: "SEWER TREATED WATER" }
        ]
    );
      
    self.InitializeManageChallanPage = function () {
        self.ActivePage("ManageChallan");
        self.BindCurrentFinancialYear();  
        self.BindFinancialYearDropDownList();
        self.BindDepartmentDropDownList();  
        self.BindBankDropDownList();
       
        var _dueDate = new Date();
        _dueDate.setDate(_dueDate.getDate() - 7);
        self.ChallanVM().EndDate(_dueDate);
        self.ChallanVM().StartDate(new Date());
    };
    
    self.BindPrimaryData = function (Id) {
        if (isNaN(Id)) {
            Id = Id();
        }
        self.ActivePage("Challan");
        self.BindCurrentFinancialYear();
        self.BindRidDropDownList(Id);
        self.BindDepartmentDropDownList();
        self.BindDivisionDropDownList();
        self.BindPropertyTypeDropDownList();
        self.BindVendingZoneDropDownList();
        self.BindSectorDropDownList("Sector");
        self.BindBlockDropDownList("Block");
        self.BindReceiptHeadDropDownList();
        self.BindReceiptSubHeadDropDownList();

        self.BindBankDropDownList();
        self.BindBankBranchDropDownList();
          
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
     
    self.ChallanVM().ChallanTypeId.subscribe(function (item) {       
        if (item == "1" || item == "2" || item == "3") { 
            self.RegistrationIdLabel("Registration Id"); 
            //self.ChallanVM(new ChallanPrototype());
            if (item == "2") {
                self.ChallanVM().DepartmentId(94);
                self.ChallanVM().Department("JAL");
                $("#DepartmentId").data("kendoDropDownList").value(94);
            }
            if (item == "3") {
                self.ChallanVM().DepartmentId(90);
                self.ChallanVM().Department("GENERAL ADMIN");
                $("#DepartmentId").data("kendoDropDownList").value(90);
            }
        }
        else if (item == "4") {        
            self.RegistrationIdLabel("Employee Code");
            //self.ChallanVM(new ChallanPrototype());
            self.ChallanVM().DepartmentId(80);
            self.ChallanVM().Department("SALARY AND BILL");
            $("#DepartmentId").data("kendoDropDownList").value(80);
        }
        else if (item == "5"){   
            self.RegistrationIdLabel("Registration Id"); 
            //self.ChallanVM(new ChallanPrototype());
            jQuery("#RegistrationId").data("kendoDropDownList").value('');
            jQuery("#RegistrationId").data("kendoDropDownList").text('');
            jQuery("#RegistrationId").data("kendoDropDownList").enable(false);
        }
        
        self.BindRidDropDownList(item);
    });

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
            self.ChallanVM().FinancialYear(FY.FYYearCode);
            jQuery("#FinancialYearDropDownList").data("kendoDropDownList").value(FY.FYYearCode); 
        }
    };

    self.BindRidDropDownList = function (typeId) {
        var filterType = (typeId == 1 ? "RID" : (typeId == 2 ? "RID" : (typeId == 3 ? "GA" : (typeId == 4 ? "Employee" : "Other"))));
        var _rid = $('#RegistrationId').val();
        jQuery("#RegistrationId").kendoDropDownList({
            "change": self.RegistrationIdChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Common/GetRegistrationIdListAsDataSource",
                        "data": { "TypeId": typeId, FilterType: filterType, Id: _rid }
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });

        if (typeId != 5) {
            jQuery("#RegistrationId").data("kendoDropDownList").enable(true);           
        }
        else {
            jQuery("#RegistrationId").data("kendoDropDownList").value('');
            jQuery("#RegistrationId").data("kendoDropDownList").text('');
            jQuery("#RegistrationId").data("kendoDropDownList").enable(false);
        }
    };

    self.RegistrationIdChangeEvent = function (e) {
        e.preventDefault();
        var item = e.sender._cascadedValue;
        var challanTypeId = _vvm.ChallanVM().ChallanTypeId();
        var actionType = _vvm.ChallanVM().IsRegistered() == false ? "UnRegistered" : "Registered";

        if (item != undefined && item != '' && item != null) {
            Common.Ajax('GET', '/Common/GetApplicantDetailForChallanById', { ActionType: actionType, ChallanTypeId: challanTypeId, RegistrationId: item }, 'json', self.RIdChangeEventSuccessResponse);
        }
        else {
            jQuery("#RegistrationId").data("kendoDropDownList").text('');  
        }
    };

    self.RIdChangeEventSuccessResponse = function (response) {
        ko.mapping.fromJS(response, {}, _vvm.ChallanVM);
        $('#SectorId').data("kendoDropDownList").value(response.SectorId);
        $('#BlockId').data("kendoDropDownList").value(response.BlockId);
        $('#DepartmentId').data("kendoDropDownList").value(response.DepartmentId);
        $('#DivisionId').data("kendoDropDownList").value(response.DivisionId);
        _vvm.ChallanVM().IsRegistered("1");
        _vvm.ChallanVM().PaymentMode("DD/Cash/Fund Transfer");  
        var _dueDate = new Date();
        _dueDate.setDate(_dueDate.getDate() + 15);
        _vvm.ChallanVM().DueDate(_dueDate);
        jQuery("#RegistrationId").data("kendoDropDownList").text(response.RegistrationId);
    };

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
    };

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
    };

    self.BindDepartmentDropDownList = function () {
        jQuery("#DepartmentId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Common/GetDepartmentListAsDataSource"
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Department", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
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
            "dataTextField": "Division",
            "dataValueField": "DivisionId",
            "filter": "contains",
            "optionLabel": "---select---",
            "cascadeFrom": "DepartmentId",
            "cascadeFromField": "DepartmentId"
        });
    };

    self.BindPropertyTypeDropDownList = function () {
        jQuery("#PropertyTypeId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Common/GetPropertyTypeListAsDataSource"
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Type",
            "dataValueField": "TypeId",
            "filter": "contains",
            "optionLabel": "---select---"
        });
    };

    self.BindVendingZoneDropDownList = function () {
        jQuery("#VendingZoneId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetVendingZoneListAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true,
                "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "VendingZone",
            "filter": "contains",
            "dataValueField": "VendingZoneId",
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
        self.ChallanVM().IFSCCode(bdl.IFSCcode);
        self.ChallanVM().BankName($('#BankId').data("kendoDropDownList").text());
        self.ChallanVM().BranchName($('#BranchId').data("kendoDropDownList").text());

        var _aclength = bdl.AccountNumber.length;
        var spoint = _aclength - 4;
        var _endchar = bdl.AccountNumber.substring(spoint, _aclength);
        var newaccount = "";
        for (var i = 0; i <= spoint; i++) {
            newaccount = newaccount + "*";
        }
        newaccount = newaccount + _endchar;
        self.ChallanVM().AccountNo(newaccount);
    };
    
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

                if (self.ChallanVM().ChallanTypeId() == "4") {
                    self.ReceiptVM().ReferenceId(self.ChallanVM().RegistrationId());
                    self.ReceiptVM().EmployeeCode(self.ChallanVM().RegistrationId());
                    self.ReceiptVM().EmployeeName(self.ChallanVM().Applicant());
                }

                var _headAmount = self.ReceiptVM().HeadAmount();
                self.ReceiptVM().HeadAmount(Math.ceil(_headAmount));
                var tchalan = new TransactionPrototype();
                ko.mapping.fromJS(self.ReceiptVM(), {}, tchalan);
                self.ReceiptHeadAmountList.push(tchalan);

                //self.ReceiptVM(new TransactionPrototype());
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

    self.SaveReceiptChallan = function () {
        if ($("#challan-form-content").validationEngine('validate', { validateNonVisibleFields: false })) {
            var _challanType = $("#ChallanTypeId option:selected").text();
            self.ChallanVM().ChallanType(_challanType);
            self.ChallanVM().ActionType("LOCALHOST");
            var eflag = self.ChallanVM().IsEmployeeChallan() == "1" ? true : false;
            var rflag = self.ChallanVM().IsRegistered() == "1" ? true : false;
            self.ChallanVM().IsRegistered(rflag);
            self.ChallanVM().IsEmployeeChallan(eflag);
            self.ChallanVM().FinancialYear(self.FinancialYear());
            self.ChallanVM().Allottee(self.ChallanVM().Applicant()); 
            self.ChallanVM().Division($('#DivisionId').data("kendoDropDownList").text());
            self.ChallanVM().PropertyType($('#PropertyTypeId').data("kendoDropDownList").text());

            if (self.ChallanVM().ChallanTypeId() == '5') {
                self.ChallanVM().Sector($('#SectorId').data("kendoDropDownList").text());
                self.ChallanVM().Block($('#BlockId').data("kendoDropDownList").text());
                self.ChallanVM().Department($('#DepartmentId').data("kendoDropDownList").text());
            }
            
            var _orderDate = self.ChallanVM().DueDate();
            if (_orderDate != undefined && _orderDate != '' && _orderDate != null && typeof (_orderDate) == 'string') {
                self.ChallanVM().DueDate(new Date(parseInt(_orderDate.replace('/Date(', ''))));
            }

            ko.mapping.fromJS(self.ReceiptHeadAmountList, {}, self.ChallanVM().ReceiptTransactionList);
            self.ChallanVM().AmountInWords(self.TotalAmountInWords());
            var _count = self.ReceiptHeadAmountList().length;
            if (_count > 0) {
                alertify.confirm('NOIDA RECEIPT CHALLAN', 'Are You sure to create a challan?', function () { self.GenerateChallan(); }, function () { alertify.error('Canceled'); });
            }
            else {
                alertify.error("Please add Receipt Head and Amount");
            }
        }
        else {
            $("#challan-form-content").validationEngine({});
        }  
    };

    self.GenerateChallan = function () {
        $.ajax({
            url: '/Common/SaveAndGenerateChallan',
            data: ko.toJSON(self.ChallanVM()),
            contentType: 'application/json; charset=utf-8',
            method: 'POST',
            type: 'POST',
            success: function (response) {
                if (response.ReturnType == "SUCCESS") {
                    $("#divChallanBody").html(response.HtmlContent);
                    $('#divPrintChallan').modal('show');

                    self.ChallanVM(new ChallanPrototype());  
                    jQuery("#RegistrationId").data("kendoDropDownList").value('');
                    jQuery("#RegistrationId").data("kendoDropDownList").text('');
                    jQuery("#DivisionId").data("kendoDropDownList").text('');
                    jQuery("#PropertyTypeId").data("kendoDropDownList").text('');

                    self.ReceiptHeadAmountList.removeAll();
                    jQuery("#RegistrationId").data("kendoDropDownList").dataSource.read();
                }
                else {
                    alertify.error("Challan is not updated, try again.");
                }
            },
            error: function (ex) {
                alertify.error("Network Error, try again.");
            }
        });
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
        frameDoc.document.write('<head><style>#divChallanBody {padding: 5px;font-size:9pt;}#authorityChallan {border: 1px solid black;padding: 5px;}.td-amount {padding-right: 30px;} .v-lbl{font-size:11pt;} .lbl-amount{font-size:9pt;}.h4-noida{margin-bottom:2px;font-size:14pt;}.h5-noida{margin-bottom:2px;} .h6-noida{margin-bottom:1px;}.h4-pmode{margin-bottom:2px;}td.w-40{width:40%;}td.w-35{width:35%;}td.w-5{width:5%;}td.w-20{width:20%;}</style>');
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


