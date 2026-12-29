var InvoicePrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.InvoiceRefId = ko.observable();
    self.InvoiceCode = ko.observable();
    self.BondTypeId = ko.observable();
    self.DivisionId = ko.observable();
    self.PartyId = ko.observable();
    self.PartyCode = ko.observable();
    self.JobNo = ko.observable();
    self.WorkRefCode = ko.observable();
    self.BondReferenceNo = ko.observable();
    self.WorkDescription = ko.observable();
    self.WorkCodeId = ko.observable();
    self.EstimatedAmount = ko.observable();
    self.BondAmount = ko.observable();
    self.VariationAmount = ko.observable();
    self.RevisedAmount = ko.observable();
    self.TaxableAmount = ko.observable(0);
    self.GSTAmount = ko.observable(0);
    self.GrossAmount = ko.observable(0); 
    self.StartDate = ko.observable();
    self.EndDate = ko.observable();
    self.CompletionDate = ko.observable();
    self.ExtensionDate = ko.observable();
    self.InvoiceNo = ko.observable();
    self.BillNo = ko.observable();
    self.DivisionRegisterNo = ko.observable();
    self.OrderNo = ko.observable();
    self.StatusId = ko.observable(1);
    self.IsActive = ko.observable(true);
    self.ProjectId = ko.observable();
    self.OrderId = ko.observable();
    self.FinancialYearCode = ko.observable();
    self.Narration = ko.observable();
    self.CreatedBy = ko.observable();
    self.CreatedDate = ko.observable();
    self.ModifiedBy = ko.observable();
    self.ModifiedDate = ko.observable();
    self.InvoiceDate = ko.observable();
    self.OrderDate = ko.observable();
    self.EMD = ko.observable(0);
    self.EPF = ko.observable(0);
    self.ESI = ko.observable(0);
    self.CommissionRate = ko.observable(0);
    self.EmployerCommision = ko.observable(0);
    self.ApproverId = ko.observable();
    self.BudgetAmount = ko.observable();
    self.BudgetBalance = ko.observable();
    self.EstimatedBalance = ko.observable();
    self.Compensation = ko.observable(0);
    self.Allowance = ko.observable(0);
    self.DebitAdjustment = ko.observable(0);
    self.CreditAdjustment = ko.observable(0);
    self.AdjustmentRemark = ko.observable(0);
    self.TotalPaidAmount = ko.observable(0);
    self.BalanceAmount = ko.observable(0);

    self.VoucherCode = ko.observable();
    self.VoucherRefId = ko.observable();
    self.SanctionOfficer = ko.observable("FAO");
    self.OfficerName = ko.observable();

    self.DepartmentId = ko.observable();
    self.Division = ko.observable();
    self.DivisionCode = ko.observable();
    self.BondType = ko.observable();
    self.Status = ko.observable();
    self.PartyName = ko.observable();
    self.WorkCode = ko.observable();
    self.WorkCodeDescription = ko.observable();
    self.Message = ko.observable();
    self.InvoiceRefCode = ko.observable("EMP-SAL");
    self.Approver = ko.observable();

    self.ApprovedBudget = ko.observable();
    self.RevisedBudget = ko.observable();
          
    self.ActionType = ko.observable();
    self.UserRefId = ko.observable();

    self.InvoicePartyList = ko.observableArray([]);
};

var InvoicePartyPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.InvoiceRefId = ko.observable();
    self.InvoiceCode = ko.observable();
    self.PartyId = ko.observable();
    self.PartyCode = ko.observable();
    self.PartyName = ko.observable();
    self.PartyAddress = ko.observable();
    self.BankName = ko.observable();
    self.BranchAddress = ko.observable();
    self.IFSC = ko.observable();
    self.AccountNo = ko.observable();
    self.MobileNo = ko.observable();
    self.Email = ko.observable();
    self.PAN = ko.observable();
    self.GSTNo = ko.observable();
    self.PayAmount = ko.observable();
    self.Description = ko.observable();
    self.Remarks = ko.observable();
    self.IsActive = ko.observable();
    self.CreatedOn = ko.observable();
    self.CreatedBy = ko.observable();
    self.ModifiedOn = ko.observable();
    self.ModifiedBy = ko.observable();
    self.UserRefId = ko.observable();
};

var InvoiceMasterVVM = function () {
    var self = this;
    self.InvoiceVM = ko.observable(new InvoicePrototype());
    self.PartyVM = ko.observable(new InvoicePartyPrototype());
    self.PartyList = ko.observableArray([]);

    self.TotalAmountInWords = ko.observable();
    self.TotalPartyAmount = ko.observable();

    self.ActivePage = ko.observable("WorkOrder");
    self.HeaderLabelText = ko.observable("Work/Supply Order");
    self.BondLabelText = ko.observable("Contract Bond No");
    self.ActionType = ko.observable();
    self.IsOrderDocumentUploaded = ko.observable();

    self.CBPartyName = ko.observable();
    self.CBPartyCode = ko.observable();
    self.PartyName = ko.observable();
    self.PartyCode = ko.observable();

    self.ContractBondList = ko.observableArray([]);

    self.IsMultipleParty = ko.observable('FALSE');

    self.BondTypeDropDownListPMS = ko.observableArray(
        [
            { Text: "WORK ORDER", Value: 2 },
            { Text: "SUPPLY ORDER", Value: 3 },
            { Text: "LABOUR PAYMENT", Value: 7 },
            { Text: "PERSONAL IMPREST", Value: 8 },
            { Text: "ELECTRICITY BILL", Value: 9 },
            { Text: "CNG/PETROL/DIESEL", Value: 10 },
            { Text: "CONSULTANCY", Value: 11 },
            { Text: "COMMUNITY HALL", Value: 12 },
            { Text: "TENDER/ORDER EMD REFUND", Value: 13 },
            { Text: "INSURANCE", Value: 33 },
            { Text: "VEHICLE MAINTENANCE", Value: 35 },
            { Text: "EOI", Value: 4 },
            { Text: "MOU", Value: 5 },
            { Text: "OTHER", Value: 6 },

        ]
    );

    self.DepartmentDropDownList = ko.observableArray(
        [
            { DivisionId: "1072", Division: "CENTRAL ACCOUNT", DivisionCode: "CENTRAL-ACCOUNT", DepartmentId: 86 },
            { DivisionId: "1061", Division: "SALARY AND BILL", DivisionCode: "S&B", DepartmentId: 80 },
            { DivisionId: "1056", Division: "OUTER AGENCY", DivisionCode: "OA", DepartmentId: 49 },
            { DivisionId: "1062", Division: "LAND", DivisionCode: "LAND", DepartmentId: 82 },
            { DivisionId: "1063", Division: "ADVERTISEMENT", DivisionCode: "ADVERTISEMENT", DepartmentId: 106 },
            { DivisionId: "1067", Division: "COMPUTER CELL", DivisionCode: "COMPUTER-CELL", DepartmentId: 91 },
            { DivisionId: "1073", Division: "INSTITUTIONAL", DivisionCode: "INST", DepartmentId: 1 },
            { DivisionId: "1077", Division: "INDUSTRIAL", DivisionCode: "IND", DepartmentId: 4 },
            { DivisionId: "1076", Division: "COMMERCIAL", DivisionCode: "COMM", DepartmentId: 2 },
            { DivisionId: "1078", Division: "RESIDENTIAL", DivisionCode: "RES", DepartmentId: 3 },
            { DivisionId: "1075", Division: "HOUSING", DivisionCode: "HOUS", DepartmentId: 5 },
            { DivisionId: "1074", Division: "GROUP HOUSING", DivisionCode: "GH", DepartmentId: 6 },
            { DivisionId: "1080", Division: "PLANNING", DivisionCode: "PLANNING", DepartmentId: 92 },
            { DivisionId: "1084", Division: "COMPLETION", DivisionCode: "COMPLETION", DepartmentId: 92 },
            { DivisionId: "1079", Division: "GENERAL ADMIN", DivisionCode: "GA", DepartmentId: 90 },
            { DivisionId: "1090", Division: "STAFF QUARTER", DivisionCode: "STAFF-QUARTER", DepartmentId: 90 },
            { DivisionId: "1068", Division: "CASH", DivisionCode: "CASH", DepartmentId: 85 },
            { DivisionId: "1060", Division: "TEHSILDAR", DivisionCode: "TEHSILDAR", DepartmentId: 108 }
        ]
    );

    self.BondTypeDropDownList = ko.observableArray(
        [
            { Value: "7", Text: "LABOUR PAYMENT", RefCode: "OUTSOURCING" },
            { Value: "13", Text: "REFUND", RefCode: "REFUND" },
            { Value: "14", Text: "EMPLOYEE SALARY", RefCode: "EMP-SAL" },
            { Value: "15", Text: "EMPLOYEE BONUS", RefCode: "BONUS" },
            { Value: "16", Text: "LEAVE ENCASHMENT", RefCode: "LEAVE-ENC" },
            { Value: "17", Text: "GRACE PAYMENT", RefCode: "GRACE-PAY" },
            { Value: "18", Text: "GRATUITY", RefCode: "GRATUITY" },
            { Value: "19", Text: "CPF", RefCode: "CPF" },
            { Value: "20", Text: "TRAVEL ALLOWANCE", RefCode: "TA" },
            { Value: "21", Text: "MEDICAL EXPENSES", RefCode: "MEDICAL" },
            { Value: "22", Text: "TELEPHONE EXPENSES", RefCode: "TEL-EXP" },
            { Value: "23", Text: "ADVERTISEMENT", RefCode: "ADVT" },
            { Value: "24", Text: "LEGAL EXPENSES", RefCode: "LEGAL" },
            { Value: "25", Text: "SECURITY EXPENSES", RefCode: "SECURITY" },
            { Value: "26", Text: "MISCELLANEOUS", RefCode: "MISC" },
            { Value: "27", Text: "FUND TRANSFER", RefCode: "FT" },
            { Value: "28", Text: "INCOME TAX", RefCode: "TDS" },
            { Value: "29", Text: "GST RECEIPT", RefCode: "GST" },
            { Value: "30", Text: "GST TDS", RefCode: "GST-TDS" },
            { Value: "31", Text: "LOAN & ADVANCE", RefCode: "LOAN-ADV" },
            { Value: "32", Text: "CASH", RefCode: "CASH" },
            { Value: "33", Text: "INSURANCE", RefCode: "INSURANCE" },
            { Value: "34", Text: "AMC", RefCode: "AMC" },
            { Value: "36", Text: "OUTSTANDING SALARY", RefCode: "OUT-SAL" },
            { Value: "37", Text: "SUPPLIMENTARY SALARY", RefCode: "SUPP-SAL" },
            { Value: "38", Text: "BANK FUND TRANSFER", RefCode: "BANK-FT" },
            { Value: "6", Text: "OTHER", RefCode: "OTHER" }
        ]
    );

    self.SanctionOfficerDropDownList = ko.observableArray(
        [
            { Text: "FAO", Value: 'FAO' },
            { Text: "SFAO", Value: 'SFAO' },
            { Text: "FC", Value: 'FC' },
            { Text: "CFAO", Value: 'CFAO' },
            { Text: "OSD", Value: 'OSD' },
            { Text: "DCEO", Value: 'DCEO' },
            { Text: "ACEO", Value: 'ACEO' },
            { Text: "CEO", Value: 'CEO' }
        ]
    );


    self.InitializeManageWorkSupplyOrderPage = function () {
        self.ActivePage("ManageWorkSupplyOrder");
        self.InvoiceVM().OrderTypeId(2);
        self.InvoiceVM().OrderType("Work Order");
        self.HeaderLabelText("Work/Supply Order");

        self.BindDivisionComboBox();
        self.BindWorkCodeComboBox();
        self.BindPartyComboBox();
        self.BindComboBoxContractorBond();
    };

    self.InitializeInvoicePage = function (id) {
        self.ActivePage("Invoice");
        self.InvoiceVM().BondTypeId(14);
        self.InvoiceVM().BondType("EMPLOYEE SALARY");
        self.HeaderLabelText("EMPLOYEE SALARY");

        self.BindCurrentFinancialYear();
        self.BindSanctionOfficerDropDownList();
        self.BindDivisionComboBox();
        self.BindWorkCodeComboBox();
        self.BindPartyComboBox();
        self.BindApproverComboBox();

        if (id != undefined && id != "" && id != null && id > 0) {
            self.ActionType("EDIT");
            //self.GetWorkSupplyOrderDetailById(id);
            self.GetVoucherInvoiceDetailById(id);
        }
        else {
            self.ActionType("ADD");
        }
    };

    self.InitializeInvoiceVPage = function (id) {
        self.ActivePage("InvoiceV");
        self.ActionType("VIEW");
        self.BindCurrentFinancialYear();

        self.GetVoucherInvoiceDetailById(id);
    };

    self.BindCurrentFinancialYear = function () {
        $.get("/Common/GetFinanialYearListAsDataSource", function (data, status) {
            var currentFY = data.Data.find(x => x.IsCurrentFinancialYear == true).FYYearCode;
            var fyIndex = data.Data.findIndex(x => x.IsCurrentFinancialYear == true);
            self.InvoiceVM().FinancialYearCode(currentFY);
        });
    };

    self.InvoiceVM().BondTypeId.subscribe(function (item) {
        if (self.ActionType() == "ADD") {
            var _data = self.BondTypeDropDownList().find(x => x.Value == item);
            self.HeaderLabelText(_data.Text);
            self.InvoiceVM().InvoiceRefCode(_data.RefCode);
        }

    });

    self.BindComputedOrderCode = ko.computed(function () {
        if (self.ActionType() == "ADD") {
            var ordno = self.InvoiceVM().OrderNo();
            var sby = self.InvoiceVM().SanctionOfficer();
            var dvzn = self.InvoiceVM().DivisionCode();
            var sancdate = self.InvoiceVM().OrderDate();
            var dt = new Date();

            if (ordno == undefined || ordno == "" || ordno == null) {
                ordno = "";
            }
            if (sby == undefined || sby == "" || sby == null) {
                sby = "";
            }
            if (dvzn == undefined || dvzn == "" || dvzn == null) {
                dvzn = "";
            }
            if (sancdate == undefined || sancdate == "" || sancdate == null) {
                dt = new Date();
            }
            else {
                dt = sancdate;
            }
            //var dtm = dt.getFullYear() + ("0" + (dt.getMonth() + 1)).slice(-2) + ("0" + dt.getDate()).slice(-2) + ("0" + dt.getHours()).slice(-2) + ("0" + dt.getMinutes()).slice(-2);
            var dtm = dt.getFullYear() + ("0" + (dt.getMonth() + 1)).slice(-2) + ("0" + dt.getDate()).slice(-2);
            var ordcode = ordno + "/" + sby + "/" + dvzn + "/" + self.InvoiceVM().InvoiceRefCode() + "/" + dtm;

            self.InvoiceVM().WorkRefCode(ordcode);
            self.InvoiceVM().BondReferenceNo(ordcode);
        }
        else {
            //to do
        }
    });

    self.BindFinancialYearDropDown = function () {
        jQuery("#FinancialYearDropDown").kendoDropDownList({
            //"dataBound": self.FinancialYearDropDownDataBoundEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetFinancialYearAsDataSource" } },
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
        alert("fy bound event");
    };

    self.BindSanctionOfficerDropDownList = function () {
        jQuery("#SanctionOfficerDropDownList").kendoDropDownList({
            "dataSource": {
                "data": self.SanctionOfficerDropDownList()
            },
            "dataTextField": "Text",
            "height": 290,
            "minLength": 3,
            "dataValueField": "Value",
        });
    };

    self.BindPartyComboBox = function () {
        jQuery("#PartyId").kendoComboBox({
            "change": self.PartyComboBoxChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetPartyCodeDetailsAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            //"dataTextField": "PartyName",
            "dataTextField": "PartyWithCode",
            "dataValueField": "PartyId",
            //"template": "<label>#=PartyName# [#=PartyCode#]</label>",
            "filter": "contains",
            "height": 290, "minLength": 3,
            "placeholder": "--Select Party--"
        });
    };

    self.PartyComboBoxChangeEvent = function (e, vm) {
        if (self.InvoiceVM().PartyId() != "" && self.InvoiceVM().PartyId() != undefined) {
            var pm = e.sender.dataSource.data().find(x => x.PartyId == e.sender._old);
            self.InvoiceVM().PartyCode(pm.PartyCode);
            self.InvoiceVM().PartyName(pm.PartyName);
        }
        else {
            self.InvoiceVM().PartyCode('');
            self.InvoiceVM().PartyName('');
        }
    };

    self.BindDivisionComboBox = function () {
        jQuery("#DivisionId").kendoComboBox({
            "change": self.DivisionComboBoxChangeEvent,
            //"dataSource": {
            //    "type": "aspnetmvc-ajax",
            //    "transport": { "read": { "url": "/Common/GetDivisionListAsDataSource" } },
            //    "pageSize": 999, "page": 0, "total": 0,
            //    "serverPaging": true, "serverFiltering": true, "filter": [],
            //    "schema": { "data": "Data", "total": "Total" }
            //},
            "dataSource": {
                "data": self.DepartmentDropDownList()
            },
            "dataTextField": "Division",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "DivisionId",
            "placeholder": "--select division--"
        });
    };

    self.DivisionComboBoxChangeEvent = function (e) {
        //alert("");
        if (e.sender._old != "" && e.sender._old != undefined) {
            var wc = e.sender.dataSource.data().find(f => f.DivisionId == e.sender._old);
            self.InvoiceVM().DepartmentId(wc.DepartmentId);
            self.InvoiceVM().Division(wc.Division);
            self.InvoiceVM().DivisionCode(wc.DivisionCode);
        }
        else {
            self.InvoiceVM().DepartmentId('');
            self.InvoiceVM().Division('');
            self.InvoiceVM().DivisionCode('');
        }
    };

    self.BindWorkCodeComboBox = function () {
        jQuery("#WorkCodeId").kendoComboBox({
            "change": self.WorkCodeChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetWorkcodeListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "WorkCodeId",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "WorkId",
            "placeholder": "--select workcode--",
            "cascadeFrom": "DivisionId",
            "cascadeFromField": "DivisionId"
        });
    };

    self.WorkCodeChangeEvent = function (e) {
        if (e.sender._old != "" && e.sender._old != undefined) {
            var wc = e.sender.dataSource.data().find(f => f.WorkId == e.sender._old);
            self.InvoiceVM().WorkCodeDescription(wc.WorkCodeDescription);
            self.InvoiceVM().WorkCode(wc.WorkCodeId);

            //$.get("/Payment/GetWorkCodeBudgetBalance", { workcodeId: wc.WorkId }, function (data, status) {
            //    self.InvoiceVM().ApprovedBudget(data.ApprovedBudget);
            //    self.InvoiceVM().RevisedBudget(data.RevisedBudget);
            //    self.InvoiceVM().BudgetBalance(data.BudgetBalance);
            //    self.InvoiceVM().EstimatedBalance(data.EstimatedBalance);
            //});

            $.ajax({
                type: "GET",
                dataType: "Json",
                url: '/Payment/GetWorkCodeBudgetBalance',
                data: { workcodeId: wc.WorkId },
                contentType: 'application/json; charset=utf-8',
                success: function (response) {
                    if (response != undefined && response != '' && response != null) {
                        self.InvoiceVM().ApprovedBudget(response.ApprovedBudget);
                        self.InvoiceVM().RevisedBudget(response.RevisedBudget);
                        self.InvoiceVM().BudgetBalance(response.BudgetBalance);
                        self.InvoiceVM().EstimatedBalance(response.EstimatedBalance);
                    }
                    else {
                        self.InvoiceVM().ApprovedBudget('');
                        self.InvoiceVM().RevisedBudget('');
                        self.InvoiceVM().BudgetBalance('');
                        self.InvoiceVM().EstimatedBalance('');
                    }
                },
                error: function (textStatus, errorThrown) {
                    //alertify.error("Network Error, try again later.").dismissOthers();
                    self.InvoiceVM().ApprovedBudget('');
                    self.InvoiceVM().RevisedBudget('');
                    self.InvoiceVM().BudgetBalance('');
                    self.InvoiceVM().EstimatedBalance('');
                }
            });

        }
        else {
            self.InvoiceVM().WorkCodeDescription('');
            self.InvoiceVM().WorkCode('');
            self.InvoiceVM().ApprovedBudget('');
            self.InvoiceVM().RevisedBudget('');
            self.InvoiceVM().BudgetBalance('');
            self.InvoiceVM().EstimatedBalance('');
        }
    };

    self.BindApproverComboBox = function () {
        jQuery("#ApproverId").kendoComboBox({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetApproverListAsDataSource", "data": self.FilterApproverByApplication } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "FullName",
            "dataValueField": "UserRefId",
            "template": "<label>#=FullName# [#=UserName#]</label>",
            "placeholder": "--select approver--",
            "filter": "contains",
            "height": 290,
            "minLength": 3
        });
    };

    self.FilterApproverByApplication = function () {
        return { ApplicationId: 108, IsActive: true };
    };

    self.OrderDocumentChangeEvent = function (vvm, event) {
        //var _file = event.target.files[0];// FileList object
        //if (_file != undefined && _file.size > 0) {
        //    self.IsOrderDocumentUploaded(true);
        //    return true;
        //}
        //else {
        //    self.IsOrderDocumentUploaded('');
        //    alertify.error("Please upload scanned Invoice document.");
        //    return false;
        //}
    };


    self.SaveInvoiceDetail = function () {
        if ($("#order-container").validationEngine('validate', { validateNonVisibleFields: false })) {
            var flag = true;
            if (self.ActionType() == "EDIT") {
                self.InvoiceVM().StatusId(1);
                var _orderDate = self.InvoiceVM().OrderDate();
                var _startdDate = self.InvoiceVM().StartDate();
                var _endDate = self.InvoiceVM().EndDate();
                var _InvoiceDate = self.InvoiceVM().InvoiceDate();
                if (_orderDate != undefined && _orderDate != '' && _orderDate != null && typeof (_orderDate) == 'string') {
                    self.InvoiceVM().OrderDate(new Date(parseInt(_orderDate.replace('/Date(', ''))));
                }
                if (_startdDate != undefined && _startdDate != '' && _startdDate != null && typeof (_startdDate) == 'string') {
                    self.InvoiceVM().StartDate(new Date(parseInt(_startdDate.replace('/Date(', ''))));
                }
                if (_endDate != undefined && _endDate != '' && _endDate != null && typeof (_endDate) == 'string') {
                    self.InvoiceVM().EndDate(new Date(parseInt(_endDate.replace('/Date(', ''))));
                }
                if (_InvoiceDate != undefined && _InvoiceDate != '' && _InvoiceDate != null && typeof (_InvoiceDate) == 'string') {
                    self.InvoiceVM().InvoiceDate(new Date(parseInt(_InvoiceDate.replace('/Date(', ''))));
                }
            }
            var _workcodeId = self.InvoiceVM().WorkCodeId();
            if (_workcodeId != null && _workcodeId != undefined && _workcodeId != "") {
                var _balanceAmount = self.InvoiceVM().EstimatedBalance();
                var _orderAmount = self.InvoiceVM().BondAmount();
                flag = self.ActionType() != "VIEW" ? (parseFloat(_balanceAmount) >= parseFloat(_orderAmount)) : true;
            }

            var _action = self.ActionType() != "VIEW" ? "SAVEINVOICE" : "SAVESTATUS";
            self.InvoiceVM().ActionType(_action);
            //self.InvoiceVM().OrderCode(self.InvoiceVM().SupplyOrderName());//new added
            if (flag) {
                self.InvoiceVM().EstimatedAmount(self.InvoiceVM().BondAmount());
                self.InvoiceVM().RevisedAmount(self.InvoiceVM().BondAmount());
                var formData = new FormData($("#order-container").get(0));
                if (formData != null) {
                    $.ajax({
                        url: '/Payment/SaveVoucherInvoiceMaster',
                        type: "POST",
                        data: formData,
                        contentType: false,
                        enctype: 'multipart/form-data',
                        processData: false,
                        success: function (response) {
                            if (response != null && response != '') {
                                if (response.Status == "FAILED") {
                                    alertify.error(response.Message);
                                }
                                else {
                                    alertify.alert('Voucher Invoice Info', response.Message, function () { window.location.reload(true); });
                                }
                            }
                        }
                    });
                }
            }
            else {
                alertify.error("WorkCode Budget balance is less than Order Amount.");
            }
        }
        else {
            $("#order-container").validationEngine({});
        }
    };

    self.GetVoucherInvoiceDetailById = function (id) {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/Payment/GetVoucherInvoiceMasterById',
            data: { Id: id },
            contentType: 'application/json; charset=utf-8',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.InvoiceVM);
                ko.mapping.fromJS(response.InvoicePartyList, {}, self.PartyList);
                ko.mapping.fromJS(response.InvoicePartyList[0], {}, self.PartyVM);
                if (response.InvoicePartyList.length > 1) {
                    self.IsMultipleParty('TRUE');
                }
                if (self.ActionType() != "ADD") {
                    self.IsOrderDocumentUploaded(true);
                }
            },
            error: function (textStatus, errorThrown) {
                alertify.error("Network Error, try again later.").dismissOthers();
            }
        });
    };

    self.DownloadInvoiceDocument = function () {
        var _id = self.InvoiceVM().Id();
        if (_id != undefined && _id != "" && parseInt(_id) > 0) {
            window.location.href = "/Report/DownloadVoucherInvoiceDetailById?id=" + self.InvoiceVM().Id();
        }
    };

    self.ApproveWorkSupplyOrderDetail = function () {
        self.InvoiceVM().StatusId(2);
        self.InvoiceVM().Remarks("APPROVED");
        self.SaveWorkSupplyOrder();
    };

    self.RejectWorkSupplyOrderDetail = function () {
        self.InvoiceVM().StatusId(3);
        self.InvoiceVM().Remarks("REJECTED");
        self.SaveWorkSupplyOrder();
    };

    self.InvoiceVM().OrderNo.subscribe(function (number) {
        if (self.ActivePage() == "WorkOrder") {
            if (number != undefined && number != "" && parseInt(number) > 0) {
                $.ajax({
                    type: "post",
                    dataType: "Json",
                    url: '/Payment/ValidateWorkSupplyOrder',
                    data: ko.toJSON(self.InvoiceVM()),
                    contentType: 'application/json; charset=utf-8',
                    success: function (response) {
                        if (response.Status == "EXIST") {
                            alertify.success("This Order No is already saved forWork/Supply Order.");
                        }
                    },
                    error: function (textStatus, errorThrown) {
                        alertify.error("Network Error, try again later.").dismissOthers();
                    }
                });
            }
        }
    });

    self.EmployerCommissionBlurEvent = function (vvm, e) {
        var _TAXABLE = parseFloat(0);
        if (isNaN(vvm.InvoiceVM().TaxableAmount()) || vvm.InvoiceVM().TaxableAmount() == "" || vvm.InvoiceVM().TaxableAmount() == undefined || parseFloat(vvm.InvoiceVM().TaxableAmount()) <= 0) {
            vvm.InvoiceVM().TaxableAmount(0);
            _TAXABLE = 0;
        }
        else {
            _TAXABLE = parseFloat(vvm.InvoiceVM().TaxableAmount());
        }

        if (event.currentTarget.id == "EMD" || event.currentTarget.id == "EPF" || event.currentTarget.id == "ESI") {
            if (isNaN(vvm.InvoiceVM().EPF()) || vvm.InvoiceVM().EPF() == "" || vvm.InvoiceVM().EPF() == undefined || parseFloat(vvm.InvoiceVM().EPF()) <= 0) {
                vvm.InvoiceVM().EPF(0);
            }
            if (isNaN(vvm.InvoiceVM().ESI()) || vvm.InvoiceVM().ESI() == "" || vvm.InvoiceVM().ESI() == undefined || parseFloat(vvm.InvoiceVM().ESI()) <= 0) {
                vvm.InvoiceVM().ESI(0);
            }
        }
        else if (event.currentTarget.id == "txt-commission-rate") {
            var _commission_Rate = event.currentTarget.value;
            if (isNaN(_commission_Rate) || _commission_Rate == "" || _commission_Rate == undefined || parseFloat(_commission_Rate) <= 0) {
                vvm.InvoiceVM().CommissionRate(0);
                vvm.InvoiceVM().EmployerCommision(0);
            }

            var _commission = Math.round(parseFloat(_TAXABLE) * parseFloat(_commission_Rate) / 100);
            vvm.InvoiceVM().EmployerCommision(_commission.toFixed(2));
        }
        else if (event.currentTarget.id == "txt-employer-commission") {
            var _commission_value = event.currentTarget.value;
            if (isNaN(_commission_value) || _commission_value == "" || _commission_value == undefined || parseFloat(_commission_value) <= 0) {
                vvm.InvoiceVM().CommissionRate(0);
                vvm.InvoiceVM().EmployerCommision(0);
            }

            var _commissionRate = ((parseFloat(_commission_value) / parseFloat(_TAXABLE)) * 100);
            vvm.InvoiceVM().CommissionRate(_commissionRate.toFixed(2));
        }
    };

    self.ComputedGrossAmount = ko.computed(function () {
        var _TaxableAmount = parseFloat(0);
        var _GST = parseFloat(0);
        var _EMD = parseFloat(0);
        var _EPF = parseFloat(0);
        var _ESI = parseFloat(0);
        var _rate = parseFloat(0);
        var _Commission = parseFloat(0);
        var _GrossAmount = parseFloat(0);

        if (self.InvoiceVM().TaxableAmount() != null && self.InvoiceVM().TaxableAmount() != undefined) {
            if (!isNaN(self.InvoiceVM().TaxableAmount())) {
                _GrossAmount += parseFloat(self.InvoiceVM().TaxableAmount());
            }
        }
        if (self.InvoiceVM().GSTAmount() != null && self.InvoiceVM().GSTAmount() != undefined) {
            if (!isNaN(self.InvoiceVM().GSTAmount())) {
                _GrossAmount += parseFloat(self.InvoiceVM().GSTAmount());
            }
        }
        if (self.InvoiceVM().EMD() != null && self.InvoiceVM().EMD() != undefined) {
            if (!isNaN(self.InvoiceVM().EMD())) {
                _GrossAmount += parseFloat(self.InvoiceVM().EMD());
            }
        }
        if (self.InvoiceVM().EPF() != null && self.InvoiceVM().EPF() != undefined) {
            if (!isNaN(self.InvoiceVM().EPF())) {
                _GrossAmount += parseFloat(self.InvoiceVM().EPF());
            }
        }
        if (self.InvoiceVM().ESI() != null && self.InvoiceVM().ESI() != undefined) {
            if (!isNaN(self.InvoiceVM().ESI())) {
                _GrossAmount += parseFloat(self.InvoiceVM().ESI());
            }
        }
        if (self.InvoiceVM().EmployerCommision() != null && self.InvoiceVM().EmployerCommision() != undefined) {
            if (!isNaN(self.InvoiceVM().EmployerCommision())) {
                _GrossAmount += parseFloat(self.InvoiceVM().EmployerCommision());
            }
        }

        self.InvoiceVM().GrossAmount(_GrossAmount.toFixed(2));

        var _GrossAmountP = parseFloat(0);
        if (self.ActivePage() == "InvoiceV") {
            var _partyList = self.PartyList();
            if (_partyList != null && _partyList.length > 0) {
                for (var i = 0; i < _partyList.length; i++) {
                    if (!isNaN(_partyList[i].PayAmount())) {
                        _GrossAmountP += parseFloat(_partyList[i].PayAmount());
                    }
                }
            }
            self.TotalPartyAmount(parseFloat(_GrossAmountP).toFixed(0));
            self.TotalAmountInWords(UtilityJS.INRInWords(parseFloat(_GrossAmountP).toFixed(0)));
        }

        return false;
    });

    self.RejectButtonClickAction = function () {
        alertify.confirm('VOUCHER INVOICE', 'Are You sure to reject this invoice?', function () { self.RejectVoucherInvoice(); }, function () { alertify.error('Canceled'); });
    };

    self.RejectVoucherInvoice = function () {
        self.InvoiceVM().ActionType("SAVESTATUS");
        self.InvoiceVM().StatusId(3);
        $.ajax({
            url: '/Payment/SaveVoucherInvoiceMaster',
            type: "POST",
            data: ko.toJSON(self.InvoiceVM),
            contentType: 'application/json; charset=utf-8',
            success: function (response) {
                if (response != null && response != '') {
                    if (response.Status == "FAILED") {
                        alertify.error(response.Message);
                    }
                    else {
                        alertify.alert('VOUCHER INVOICE', response.Message, function () { window.location.reload(true); });
                    }
                }
            }
        });
    };
};