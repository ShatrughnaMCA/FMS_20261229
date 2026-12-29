var VoucherMasterPrototype = function () {
    var self = this;
    self.VoucherCode = ko.observable();
    self.VoucherNumber = ko.observable();
    self.VoucherDate = ko.observable(new Date());
    self.DepartmentId = ko.observable(0);
    self.InvoiceNo = ko.observable();///
    self.InvoiceDate = ko.observable(new Date());///
    self.ContractorVendorCode = ko.observable();
    self.PaymentTerm = ko.observable();///
    self.InvoicePDFPath = ko.observable();
    self.Amount = ko.observable();
    self.NetPayable = ko.observable();
    self.Description = ko.observable();
    self.IsActive = ko.observable(true);
    self.IsApproved = ko.observable();
    self.ApprovedBy = ko.observable();
    self.Remarks = ko.observable();
    self.ReferenceNumber = ko.observable();///
    self.ReferenceVoucherCode = ko.observable();/// to do change data type in db
    self.CreatedOn = ko.observable();
    self.ModifiedOn = ko.observable();

    self.PartyId = ko.observable();
    self.LedgerId = ko.observable(1787);
    self.TypeEntry = ko.observable("N");
    self.TaxApplicableType = ko.observable("SGST");
    self.ProjectType = ko.observable("CB");
    self.Security = ko.observable();
    self.MiscellaneousDeposit = ko.observable();
    self.LabourCess = ko.observable();
    self.OtherDeductionOrRecoveryAmount = ko.observable();
    self.CGSTOutput = ko.observable();
    self.SGSTOutput = ko.observable();
    self.IGSTOutput = ko.observable();
    //self.ProjectID = ko.observable();
    self.EntryType = ko.observable("N");
    self.IsWorkCode = ko.observable(); // WorkCode/WithoutWorkCode
    self.BookingId = ko.observable();
    self.SubDepartmentId = ko.observable(0); //added on 2nd feb 2021
    self.TDSTotal = ko.observable();
    self.OtherDeductionTotal = ko.observable();
    self.VoucherTypeId = ko.observable(1);
    self.ProjectOrderTypeId = ko.observable(1);
    self.FYCode = ko.observable("2023-24");
    self.DivisionRegisterNo = ko.observable();
    self.CentralAccountRegisterNo = ko.observable();
    self.GrossAmount = ko.observable();
    self.TotalGST = ko.observable();
    self.Narration = ko.observable();

    self.SubDepartment = ko.observable();
};

var VoucherDetailsPrototype = function () {
    var self = this;
    self.ID = ko.observable();
    self.VoucherCode = ko.observable();
    self.ServiceCode = ko.observable();
    self.AccountHeadCode = ko.observable();
    self.Amount = ko.observable(0);
    self.CGST = ko.observable(0);
    self.SGST = ko.observable(0);
    self.IGST = ko.observable(0);
    self.ITSection = ko.observable('4');
    self.TDS = ko.observable(0);
    self.PayableAmount = ko.observable(0);
    self.Description = ko.observable();
    self.IsActive = ko.observable(true);

    self.CreatedBy = ko.observable();
    self.CreatedOn = ko.observable();
    self.ModifiedBy = ko.observable();
    self.ModifiedOn = ko.observable();

    self.CGSTPercentage = ko.observable(0);
    self.SGSTPercentage = ko.observable(0);
    self.IGSTPercentage = ko.observable(0);
    self.TDSPercentage = ko.observable(2);
    self.EPF = ko.observable(0);
    self.ESI = ko.observable(0);
    self.EmployerPercent = ko.observable(0);
    self.EmployerCommission = ko.observable(0);
    self.GrossAmount = ko.observable(0);
    self.Variation = ko.observable(0);
    self.Compensation = ko.observable(0);
    self.Allowance = ko.observable(0);
    self.DebitAdjustment = ko.observable(0);
    self.CreditAdjustment = ko.observable(0);

    self.AccountCode = ko.observable();
    self.LedgerName = ko.observable();
    self.ITSectionName = ko.observable();
    self.IsDeleted = ko.observable(false);
    self.Is_Visible = ko.observable(true);
};

var VoucherWorkCodePrototype = function () {
    var self = this;
    self.ID = ko.observable();
    self.VoucherCode = ko.observable();
    self.WorkCode = ko.observable();
    self.WorkCodeId = ko.observable();
    self.WorkCodeDescription = ko.observable();
    self.Balance = ko.observable();
    self.ExpenseAmount = ko.observable();
    self.WorkCodeBudget = ko.observable();
    self.WorkCodeBudgetBalance = ko.observable();
    self.AccountCode = ko.observable();
    self.IsActive = ko.observable(true);
    self.Is_Visible = ko.observable(true);
    self.CreatedOn = ko.observable();
    self.ProjectID = ko.observable();

    self.ProposedBudget = ko.observable();
    self.RevisedBudget = ko.observable();
    self.BudgetExpense = ko.observable();
    self.BudgetBalance = ko.observable();
    self.EstimatedBudgetExpense = ko.observable();
    self.EstimatedBudgetBalance = ko.observable();
};

var DeductionPrototype = function () {
    var self = this;
    self.DeductionMasterId = ko.observable();
    self.DeductionId = ko.observable();
    self.DeductionName = ko.observable();
    self.Reason = ko.observable();
    self.DeductionAmount = ko.observable();
    self.ExpenseVoucherId = ko.observable();
    self.Is_Visible = ko.observable(true);
};

var ProjectPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.VoucherCode = ko.observable();
    self.OrderTypeId = ko.observable();
    self.PartyId = ko.observable();
    self.PartyCode = ko.observable();
    self.ProjectId = ko.observable();
    self.BondNo = ko.observable();
    self.PayAmount = ko.observable();
    self.Description = ko.observable();
    self.IsActive = ko.observable(true);
    self.PartyName = ko.observable();
    self.PartyAddress = ko.observable();
    self.BankName = ko.observable();
    self.BranchAddress = ko.observable();
    self.AccountNo = ko.observable();
    self.IFSC = ko.observable();
    self.MobileNo = ko.observable();
    self.Email = ko.observable();
    self.PAN = ko.observable();
    self.GSTNo = ko.observable();

    self.BondAmount = ko.observable();
    self.ProjectName = ko.observable();
    self.ContractBondNo = ko.observable();
    self.ContractorCode = ko.observable();
    self.WorkCodeId = ko.observable();
};

var RefundPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.VoucherCode = ko.observable();
    self.RefundTypeId = ko.observable();
    self.ReferenceId = ko.observable();
    self.ReferenceNo = ko.observable();
    self.RefundAmount = ko.observable();
    self.Description = ko.observable();
    self.PayAmount = ko.observable();
    self.Description = ko.observable();
    self.UDF1 = ko.observable();
    self.UDF2 = ko.observable();
    self.UDF3 = ko.observable();
    self.UDF4 = ko.observable();
    self.UDF5 = ko.observable();
    self.IsActive = ko.observable(true);

    self.IsPropertyRefund = ko.observable();
    self.RefundType = ko.observable();
};

var ExpenseVoucherVVM = function () {
    var self = this;
    self.VoucherMasterVM = ko.observable(new VoucherMasterPrototype());
    self.TransactionVM = ko.observable(new VoucherDetailsPrototype());
    self.ProjectVM = ko.observable(new ProjectPrototype());
    self.VoucherWorkCodeVM = ko.observable(new VoucherWorkCodePrototype());
    self.RefundVM = ko.observable(new RefundPrototype());

    self.VoucherDetailsList = ko.observableArray([]);
    self.VoucherDetailsList.push(new VoucherDetailsPrototype());

    self.VoucherOrderDetailList = ko.observableArray([]);
    self.VoucherOrderDetailList.push(new ProjectPrototype());

    self.VoucherWorkCodeList = ko.observableArray([]);
    self.VoucherWorkCodeList.push(new VoucherWorkCodePrototype());

    self.VoucherDeductionList = ko.observableArray([]);
    self.VoucherDeductionList.push(new DeductionPrototype());

    self.VoucherRefundList = ko.observableArray([]);
    self.VoucherRefundList.push(new RefundPrototype());

    self.AccountDropDownList = ko.observableArray([]);
    self.TDSDropDownList = ko.observableArray([]);
    self.DeductionDropdownList = ko.observableArray([]);
    self.WorkCodeDropDownList = ko.observableArray([]);

    self.IsContractBond = ko.observable(true);
    self.IsApprover = ko.observable(false);

    //self.EPF = ko.observable();
    //self.ESI = ko.observable();
    //self.EmployerPercent = ko.observable(2.5);
    //self.EmployerCommission = ko.observable(0);
    //self.ExpDetailGrossAmount = ko.observable();

    self.WorkCodeRadioButton = ko.observable("1"); // WorkCode/WithoutWorkCode
    self.GSTTypeRadioButton = ko.observable("SGST"); // SGST/IGST
    self.IsRefund = ko.observable("YES");
    self.IsLabourPayment = ko.observable("NO");
    self.ActivePage = ko.observable("ADDVOUCHER");

    self.VoucherCode = ko.observable();

    self.IsDuplicateData = ko.observable();

    self.TaxApplicableType = ko.observable();

    self.PaymentTypeDropDownList = ko.observableArray(
        [
            { Text: "CONTRACT BOND", Value: 1 },
            { Text: "WORK ORDER", Value: 2 },
            { Text: "SUPPLY ORDER", Value: 3 },
            { Text: "EOI", Value: 4 },
            { Text: "MOU", Value: 5 },
            { Text: "OTHER", Value: 6 },
            { Text: "LABOUR PAYMENT", Value: 7 },
            { Text: "PERSONAL IMPREST", Value: 8 },
            { Text: "ELECTRICITY BILL", Value: 9 },
            { Text: "CNG/PETROL/DIESEL", Value: 10 },
            { Text: "CONSULTANCY", Value: 11 },
            { Text: "COMMUNITY HALL", Value: 12 },
            { Text: "TENDER/ORDER EMD REFUND", Value: 13 },
            { Text: "EMPLOYEE SALARY", Value: 14 },
            { Text: "EMPLOYEE BONUS", Value: 15 },
            { Text: "LEAVE ENCASHMENT", Value: 16 },
            { Text: "GRACE PAYMENT", Value: 17 },
            { Text: "GRATUITY", Value: 18 },
            { Text: "CPF", Value: 19 },
            { Text: "TRAVEL ALLOWANCE", Value: 20 },
            { Text: "MEDICAL EXPENSES", Value: 21 },
            { Text: "TELEPHONE EXPENSES", Value: 22 },
            { Text: "ADVERTISEMENT", Value: 23 },
            { Text: "LEGAL EXPENSES", Value: 24 },
            { Text: "SECURITY EXPENSES", Value: 25 },
            { Text: "MISCELLANEOUS", Value: 26 },
            { Text: "FUND TRANSFER", Value: 27 },
            { Text: "INCOME TAX", Value: 28 },
            { Text: "GST RECEIPT", Value: 29 },
            { Text: "GST TDS", Value: 30 },
            { Text: "LOAN & ADVANCE", Value: 31 },
            { Text: "CASH", Value: 32 },
            { Text: "INSURANCE", Value: 33 },
            { Text: "AMC", Value: 34 },
            { Text: "VEHICLE MAINTENANCE", Value: 35 },
            { Text: "OUTSTANDING SALARY", Value: 36 },
            { Text: "SUPPLIMENTARY SALARY", Value: 37 },
            { Text: "BANK FUND TRANSFER", Value: 38 },
            { Text: "LAND", Value: 39 }
        ]
    );

    self.RefundTypeDropDownList = ko.observableArray(
        [
            { Text: "EMD", Id: 1 },
            { Text: "ALLOTMENT MONEY", Id: 2 },
            { Text: "LEASERENT", Id: 3 },
            { Text: "TRANSFER CHARGES", Id: 4 },
            { Text: "BUILDING CELL REFUND", Id: 5 },
            { Text: "COMMUNITY CENTER BOOKING", Id: 6 },
            { Text: "BARAT GHAR BOOKING", Id: 7 },
            { Text: "PARK BOOKING", Id: 8 },
            { Text: "WRONG TRANSACTION", Id: 9 },
            { Text: "EXCESS PAID REFUND", Id: 10 }
        ]
    );

    self.InitializeExpVoucherPage = function () {
        self.ActivePage("ADDVOUCHER");

        self.BindCurrentFinancialYear();
        self.BindInvoiceDropDownList();
        self.BindIncomeTaxDropDownList();
        //self.BindTDSDropDownList();
        self.BindDeductionDropdownList();
        self.BindRefundTypeDropDownList();

        //self.HideShowGridColumns();
    };

    self.InitializeEditExpVoucherPage = function (vcode) {
        if (vcode != undefined && vcode != null && vcode != "" && vcode > 0) {
            self.ActivePage("VIEWVOUCHER");
            self.IsApprover(true);
            self.BindExpenseVoucherDetailByVoucherCode(vcode);
        }
        //self.HideShowGridColumns();
    };

    self.BindCurrentFinancialYear = function () {
        $.get("/Common/GetFinanialYearListAsDataSource", function (data, status) {
            var currentFY = data.Data.find(x => x.IsCurrentFinancialYear == true).FYYearCode;
            var fyIndex = data.Data.findIndex(x => x.IsCurrentFinancialYear == true);
            self.VoucherMasterVM().FYCode(currentFY);
        });
    };

    self.VoucherMasterVM().ProjectOrderTypeId.subscribe(function (item) {
        item = parseInt(item);
        self.ClearInputFields();
        self.ProjectVM().OrderTypeId(item);
        self.VoucherMasterVM().ProjectOrderTypeId(item);
        self.DisplayProjectOrderType(item);
        jQuery("#InvoiceDropDownList").data("kendoComboBox").dataSource.read();
    });

    self.DisplayProjectOrderType = function (item) {
        var cbno = "Contract Bond No";
        var ordname = "Project Work Name";
        if (item != undefined && item != "" && item != null) {
            item = parseInt(item);
            self.ProjectVM().OrderTypeId(item);
            if (item == 1) {
                cbno = "Contract Bond No";
                ordname = "Project Work Name";
                self.IsContractBond(true);
            }
            else if (item == 2) {
                cbno = "Work Order No";
                ordname = "Work Order Description";
                self.IsContractBond(true);
            }
            else if (item == 3) {
                cbno = "Supply Order No";
                ordname = "Supply Order Description";
                self.IsContractBond(true);
            }
            else if (item == 4) {
                cbno = "EOI Order No";
                ordname = "EOI Description";
                self.IsContractBond(true);
            }
            else if (item == 5) {
                cbno = "MOU Order No";
                ordname = "MOU Description";
                self.IsContractBond(true);
            }
            else if (item == 6 || item == 7 || item == 8 || item == 9 || item == 10 || item == 11) {
                cbno = "Order Reference No";
                ordname = "Order Description";
                self.IsContractBond(false);
            }
            $('.lbl-contractor-bond').html(cbno);
            $('.lbl-project-name').html(ordname);
        }
        else {
            self.IsContractBond(true);
        }
        $('.lbl-contractor-bond').html(cbno);
        $('.lbl-project-name').html(ordname);
    };

    self.BindInvoiceDropDownList = function () {
        jQuery("#InvoiceDropDownList").kendoComboBox({
            "change": self.InvoiceDropDownListChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetInvoiceDropDownListAsDataSource", "data": self.FilterInvoiceType } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "Id",
            "placeholder": "--Select Invoice--"
        });
    };

    self.FilterInvoiceType = function () {
        return {
            FilterType: self.VoucherMasterVM().ProjectOrderTypeId() == 1 ? "PROJECT" : "OTHER",
            TypeId: self.VoucherMasterVM().ProjectOrderTypeId()
        };
    };

    self.InvoiceDropDownListChangeEvent = function (e) {
        var id = e.sender._cascadedValue;
        if (id != "" && id != undefined && id != null) {
            var _invoiceType = self.VoucherMasterVM().ProjectOrderTypeId() == 1 ? "PROJECT" : "OTHER";
            Common.Ajax('GET', '/Payment/GetInvoiceDetailInfoByInvoiceCode', { InvoiceId: id, InvoiceType: _invoiceType }, 'json', self.InvoiceChangeEventSuccessResponse);
        }
        else {
            self.ClearInputFields();
        }
    };

    self.InvoiceChangeEventSuccessResponse = function (response) {
        ko.mapping.fromJS(response.ExpenseVoucherMasterVM, {}, self.VoucherMasterVM);
        ko.mapping.fromJS(response.ExpenseVoucherDetailVM, {}, self.TransactionVM);
        ko.mapping.fromJS(response.ExpenseVoucherWorkCodeVM, {}, self.VoucherWorkCodeVM);
        ko.mapping.fromJS(response.ExpenseVoucherDetailList, {}, self.VoucherDetailsList);
        ko.mapping.fromJS(response.ExpenseVoucherOrderDetailList, {}, self.VoucherOrderDetailList);
        ko.mapping.fromJS(response.ExpenseVoucherWorkCodeList, {}, self.VoucherWorkCodeList);

        ko.mapping.fromJS(response.ExpenseVoucherOrderDetailList[0], {}, self.ProjectVM);

        self.VoucherMasterVM().TaxApplicableType("SGST");
        self.GSTTypeRadioButton("SGST");
        self.BindAccountDropDownList(response.ExpenseVoucherWorkCodeList[0].WorkCode);

        var _invoiceDate = response.ExpenseVoucherMasterVM.InvoiceDate;
        if (_invoiceDate != undefined && _invoiceDate != '' && _invoiceDate != null && typeof (_invoiceDate) == 'string') {
            self.VoucherMasterVM().InvoiceDate(new Date(parseInt(_invoiceDate.replace('/Date(', ''))));
            $('#InvoiceDate').data("kendoDatePicker").value(new Date(parseInt(_invoiceDate.replace('/Date(', ''))));
        }
    };

    self.BindIncomeTaxDropDownList = function () {
        jQuery("#IncomeTaxDropDownList").kendoDropDownList({
            "change": self.IncomeTaxChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetTaxDeductionCodeAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "SectionName",
            "filter": "contains",
            "height": 200,
            "minLength": 3,
            "dataValueField": "Id",
            "optionLabel": "--tds--"
        });
    };

    self.IncomeTaxChangeEvent = function (e) {
        var _taxable = 0;
        if (isNaN(self.TransactionVM().Amount()) || self.TransactionVM().Amount() == "" || self.TransactionVM().Amount() == undefined || parseFloat(self.TransactionVM().Amount()) <= 0) {
            _taxable = 0;
        }
        else {
            _taxable = _vvm.TransactionVM().Amount();
        }

        if (event.currentTarget.id == "txt-tds-amount") {
            var _TDS = event.currentTarget.value;
            if (isNaN(_TDS) || _TDS == "" || _TDS == undefined || parseFloat(_TDS) <= 0) {
                self.TransactionVM().TDS(0);
                self.TransactionVM().TDSPercentage(0);
            }
            else {
                var _TDSPercent = 0;
                var _EmpCommission = self.TransactionVM().EmployerCommission();
                if (self.VoucherMasterVM().ProjectOrderTypeId() == 7) {
                    _TDSPercent = (parseFloat(_TDS) / (parseFloat(_taxable) + parseFloat(_EmpCommission))) * 100;
                }
                else {
                    _TDSPercent = (parseFloat(_TDS) / parseFloat(_taxable)) * 100;
                }

                self.TransactionVM().TDSPercentage(_TDSPercent.toFixed(2));
            }
        }
        else {
            var _id = e.sender._cascadedValue;
            if (_id != "" && _id != undefined && _id != null) {
                var _TDSVM = e.sender.dataSource.data().find(x => x.Id == _id);
                self.TransactionVM().TDSPercentage(_TDSVM.TDSRate);

                var _tdsrate = _TDSVM.TDSRate;
                var _commission = self.TransactionVM().EmployerCommission();
                var _tds = 0;
                if (self.VoucherMasterVM().ProjectOrderTypeId() == 7) {
                    var _lptaxable = parseFloat(_taxable) + parseFloat(_commission);
                    _tds = Math.round(parseFloat(_lptaxable) * parseFloat(_tdsrate) / 100);
                    self.TransactionVM().TDS(_tds.toFixed(2));
                }
                else {
                    _tds = Math.round(parseFloat(_taxable) * parseFloat(_tdsrate) / 100);
                }

                self.TransactionVM().TDS(_tds.toFixed(2));
            }
            else {
                self.TransactionVM().TDSPercentage(0);
                self.TransactionVM().TDS(0);
            }
        }
        //self.CalculateTaxation();
    };

    self.BindRefundTypeDropDownList = function () {
        jQuery("#RefundTypeDropDownList").kendoComboBox({
            "dataSource": self.RefundTypeDropDownList(),
            "dataTextField": "Text",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "Id",
            "placeholder": "--Select--"
        });
    };

    self.BindDeductionDropdownList = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/Payment/GetDeductionTypeListAsDataSource',
            success: function (response) {
                ko.mapping.fromJS(response.Data, {}, self.DeductionDropdownList);
            }
        });
    };

    self.DeductionTypeChangeEvent = function (obj, event) {
        obj.DeductionMasterId.subscribe(function (item) {
            if (item != "" && item != undefined && item != null) {
                var count = 0;
                var ddl = _vvm.DeductionDropdownList().find(f => f.DeductionId() == item);
                $.each(self.VoucherDeductionList(), function (index, val) {
                    var Codeval = 0;
                    if (isNaN(val.DeductionMasterId)) {
                        Codeval = val.DeductionMasterId();
                        var edvm = self.VoucherDeductionList().find(a => a.DeductionMasterId() == item);
                        edvm.DeductionName(ddl.DeductionName());
                        edvm.Reason(ddl.DeductionName());
                    }
                    else
                        Codeval = val.DeductionMasterId;
                    if (parseInt(Codeval) == parseInt(item)) {
                        ++count;
                    }
                    if (count > 1) {
                        Common.DisplayError('Duplicate Deduction Type cannot be selected.');
                        obj.DeductionMasterId('');
                        self.VoucherDeductionList.remove(val);
                        return false;
                    }
                });
            }

        });
    };

    self.WorkCodeRadioButton.subscribe(function (data) {
        if (data == "2") {
            self.BindAccountDropDownList("0");
        }
        else {
            self.BindAccountDropDownList(self.VoucherWorkCodeVM().WorkCode());
        }
    });

    self.IsRefund.subscribe(function (reftype) {
        if (reftype == "YES") {
            $('#RefundTypeDropDownList').data("kendoComboBox").enable(true);
            $("#RefundVM_ReferenceId").prop("disabled", false);
            //$("#RefundVM_RefundAmount").prop("disabled", false);
        }
        else {
            $('#RefundTypeDropDownList').data("kendoComboBox").value('');
            $('#RefundTypeDropDownList').data("kendoComboBox").enable(false);
            $("#RefundVM_ReferenceId").prop("disabled", true);
            //$("#RefundVM_RefundAmount").prop("disabled", true);
            self.RefundVM(new RefundPrototype());
        }
    });

    self.RefundVM().RefundTypeId.subscribe(function (refundTypeId) {
        if (refundTypeId != undefined && refundTypeId != "") {
            self.RefundVM().UDF1(self.RefundTypeDropDownList().find(x => x.Id == refundTypeId).Text);
        }
    });

    self.BindAccountDropDownList = function (workcodeId) {
        if (workcodeId != undefined && workcodeId != "") {
            Common.Ajax('GET', '/Payment/GetAccountCodeDropDown', { WorkCodeId: workcodeId }, 'json', self.BindingAccountCodeSuccessResponse);
        }
        else {
            self.AccountDropDownList.removeAll();
        }
    };

    self.BindingAccountCodeSuccessResponse = function (response) {
        if (response != null) {
            self.AccountDropDownList.removeAll();
            ko.mapping.fromJS(response, {}, self.AccountDropDownList);

            if (self.VoucherDetailsList().length == 0) {
                self.VoucherDetailsList.push(new VoucherDetailsPrototype());
            }
        }
    };

    self.BindTDSDropDownList = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/Payment/GetTaxDeductionCodeAsDataSource',
            success: function (response) {
                ko.mapping.fromJS(response.Data, {}, self.TDSDropDownList);
            }
        });
    };

    self.GSTTypeRadioButton.subscribe(function (item) {
        self.VoucherMasterVM().TaxApplicableType(item);
        //self.HideShowGridColumns(item);
        if (isNaN(_vvm.TransactionVM().Amount()) || _vvm.TransactionVM().Amount() == "" || _vvm.TransactionVM().Amount() == undefined || parseFloat(_vvm.TransactionVM().Amount()) <= 0) {
            _vvm.TransactionVM().Amount(0);
            _vvm.TransactionVM().TDS(0); _vvm.TransactionVM().TDSPercentage(6);
            _vvm.TransactionVM().CGST(0); _vvm.TransactionVM().CGSTPercentage(9);
            _vvm.TransactionVM().SGST(0); _vvm.TransactionVM().SGSTPercentage(9);
            _vvm.TransactionVM().IGST(0); _vvm.TransactionVM().IGSTPercentage(18);
            _vvm.TransactionVM().EPF(0); _vvm.TransactionVM().ESI(0);
            _vvm.TransactionVM().EmployerPercent(0); _vvm.TransactionVM().EmployerCommission(0);
            _vvm.TransactionVM().PayableAmount(0); _vvm.TransactionVM().GrossAmount(0);
        }
        if (item == 'IGST') {
            _vvm.TransactionVM().IGSTPercentage(18);
            _vvm.TransactionVM().CGSTPercentage(9);
            _vvm.TransactionVM().SGSTPercentage(9);
            var cIGST = 0;
            cIGST = (parseFloat(_vvm.TransactionVM().Amount()) * parseFloat(_vvm.TransactionVM().IGSTPercentage())) / 100;
            _vvm.TransactionVM().IGST(cIGST.toFixed(2));
            _vvm.TransactionVM().CGST(0);
            _vvm.TransactionVM().SGST(0);
        }
        else {
            _vvm.TransactionVM().IGSTPercentage(18);
            _vvm.TransactionVM().CGSTPercentage(9);
            _vvm.TransactionVM().SGSTPercentage(9);
            var cCGST = 0;
            cCGST = (parseFloat(_vvm.TransactionVM().Amount()) * parseFloat(_vvm.TransactionVM().CGSTPercentage())) / 100;
            _vvm.TransactionVM().IGST(0);
            _vvm.TransactionVM().CGST(cCGST.toFixed(2));
            _vvm.TransactionVM().SGST(cCGST.toFixed(2));
        }
    });

    self.AddVoucherDeduction = function (item) {
        if (item != undefined && self.VoucherDeductionList().length > 0) {
            if (item.DeductionMasterId() != undefined && item.Reason() != undefined && item.DeductionAmount() != 0 && item.DeductionAmount() > 0 && item.DeductionAmount() != undefined) {
                var data = { DeductionMasterId: null, DeductionAmount: "0", Reason: "", DeductionId: 0 };
                self.VoucherDeductionList.push(new DeductionPrototype(data));
            }
            else {
                return alertify.error("Please fill deduction Detail");
            }
        }
    };

    self.RemoveVoucherDeduction = function () {
        self.VoucherDeductionList.remove(this);
    };

    //get voucher detail by voucher code for view and approval
    self.BindExpenseVoucherDetailByVoucherCode = function (VoucherID) {
        Common.Ajax('GET', '/Payment/GetExpenseVoucherDetailByVoucherCode', { VoucherCode: VoucherID }, 'json', self.GetVoucherDetailSuccessResponse);
    };

    self.GetVoucherDetailSuccessResponse = function (response) {
        ko.mapping.fromJS(response.TDSVM, {}, self.TDSDropDownList);

        if (response.ExpenseVoucherMasterVM != null) {

            _vvm.IsApprover(true);

            ko.mapping.fromJS(response, {
                ExpenseVoucherMasterVM: self.VoucherMasterVM,
                VoucherDetailsList: self.VoucherDetailsList,
                ExpenseVoucherWorkDetailsRelationVM: self.VoucherWorkCodeList
            }, self);

            //ko.mapping.fromJS(response.VendorDetail, {}, self.VendorDetail);
            ko.mapping.fromJS(response.ContractBondVM, {}, self.ProjectVM);
            self.DisplayProjectOrderType(response.ContractBondVM.OrderTypeId);
            //deduction
            ko.mapping.fromJS(response.ExpenseDeductionVM, {}, self.VoucherDeductionList);
            if (self.VoucherDeductionList().length == 0) {
                self.VoucherDeductionList.removeAll();
            }

            // WorkCode/WithoutWorkCode
            if (self.VoucherMasterVM().IsWorkCode() == true) {
                _vvm.WorkCodeRadioButton(1);
            }
            else { _vvm.WorkCodeRadioButton(2); }

        }
        else {
            _vvm.ExpenseVoucherMasterVM().VoucherNumber(_vvm.VoucherMasterVM().VoucherNumber());
            self.VoucherDetailsList.removeAll();
            self.VoucherDetailsList.push(new VoucherDetailsPrototype());
            self.VoucherWorkCodeList.removeAll();
            self.VoucherWorkCodeList.push(new VoucherWorkCodePrototype());
            self.VoucherDeductionList.removeAll();
            self.VoucherDeductionList.push(new DeductionPrototype());
        }
    };

    self.ClearInputFields = function () {
        self.VoucherMasterVM(new VoucherMasterPrototype());
        self.ProjectVM(new ProjectPrototype());
        self.RefundVM(new RefundPrototype());

        self.VoucherDetailsList.removeAll();
        self.VoucherDetailsList.push(new VoucherDetailsPrototype());

        self.VoucherWorkCodeList.removeAll();
        self.VoucherWorkCodeList.push(new VoucherWorkCodePrototype());

        self.VoucherDeductionList.removeAll();
        self.VoucherDeductionList.push(new DeductionPrototype());

        self.VoucherOrderDetailList = ko.observableArray([]);
        self.VoucherOrderDetailList.push(new ProjectPrototype());

        $('#InvoiceDate').data("kendoDatePicker").value('');

        $('#InvoiceDropDownList').data("kendoComboBox").value('');

        self.BindCurrentFinancialYear();

        //self.EPF(0);
        //self.ESI(0);
        //self.EmployerPercent(0);
        //self.EmployerCommission(0);
        //self.ExpDetailGrossAmount(0);
    };

    self.GSTChangeEvent = function (_vvm, e) {
        var _taxable = 0;
        var _gstPercent = 0;
        var _gst = 0;
        if (isNaN(_vvm.TransactionVM().Amount()) || _vvm.TransactionVM().Amount() == "" || _vvm.TransactionVM().Amount() == undefined || parseFloat(_vvm.TransactionVM().Amount()) <= 0) {
            _taxable = 0;
        }
        else {
            _taxable = _vvm.TransactionVM().Amount();
        }
        if (event.currentTarget.id == "txt-igst-percentage") {
            if (isNaN(_vvm.TransactionVM().IGSTPercentage()) || _vvm.TransactionVM().IGSTPercentage() == "" || _vvm.TransactionVM().IGSTPercentage() == undefined || parseFloat(_vvm.TransactionVM().IGSTPercentage()) <= 0) {
                _gstPercent = 0;
                _gst = 0;
            }
            else {
                _gstPercent = _vvm.TransactionVM().IGSTPercentage();
                _gst = parseFloat(_taxable) * parseFloat(_vvm.TransactionVM().IGSTPercentage()) / 100;
            }
        }
        else if (event.currentTarget.id == "txt-igst-amount") {
            if (isNaN(_vvm.TransactionVM().IGST()) || _vvm.TransactionVM().IGST() == "" || _vvm.TransactionVM().IGST() == undefined || parseFloat(_vvm.TransactionVM().IGST()) <= 0) {
                _gstPercent = 0;
                _gst = 0;
            }
            else {
                _gst = _vvm.TransactionVM().IGST();
                _gstPercent = parseFloat(_vvm.TransactionVM().IGST()) / parseFloat(_taxable) * 100;
            }
        }
        else if (event.currentTarget.id == "txt-cgst-percentage" || event.currentTarget.id == "txt-sgst-percentage") {
            var percentval = event.currentTarget.value;
            if (isNaN(percentval) || percentval == "" || percentval == undefined || parseFloat(percentval) <= 0) {
                _gstPercent = 0;
                _gst = 0;
            }
            else {
                _gstPercent = parseFloat(percentval);
                _gst = parseFloat(_taxable) * parseFloat(percentval) / 100;
            }
        }
        else if (event.currentTarget.id == "txt-cgst-amount" || event.currentTarget.id == "txt-sgst-amount") {
            var gstval = event.currentTarget.value;
            if (isNaN(gstval) || gstval == "" || gstval == undefined || parseFloat(gstval) <= 0) {
                _gstPercent = 0;
                _gst = 0;
            }
            else {
                _gst = parseFloat(gstval);
                _gstPercent = parseFloat(gstval) / parseFloat(_taxable) * 100;
            }
        }

        if (_vvm.VoucherMasterVM().TaxApplicableType() == "IGST") {
            _vvm.TransactionVM().IGSTPercentage(parseFloat(_gstPercent).toFixed(2));
            _vvm.TransactionVM().IGST(parseFloat(_gst).toFixed(2));
            _vvm.TransactionVM().CGSTPercentage(0);
            _vvm.TransactionVM().CGST(0);
            _vvm.TransactionVM().SGSTPercentage(0);
            _vvm.TransactionVM().SGST(0);
        }
        else {
            _vvm.TransactionVM().IGSTPercentage(0);
            _vvm.TransactionVM().IGST(0);
            _vvm.TransactionVM().CGSTPercentage(parseFloat(_gstPercent).toFixed(2));
            _vvm.TransactionVM().CGST(parseFloat(_gst).toFixed(2));
            _vvm.TransactionVM().SGSTPercentage(parseFloat(_gstPercent).toFixed(2));
            _vvm.TransactionVM().SGST(parseFloat(_gst).toFixed(2));
        }
        //self.CalculateTaxation();
    };

    self.EmployerCommissionChangeEvent = function (_vvm, e) {
        var _taxable = 0;
        if (isNaN(_vvm.TransactionVM().Amount()) || _vvm.TransactionVM().Amount() == "" || _vvm.TransactionVM().Amount() == undefined || parseFloat(_vvm.TransactionVM().Amount()) <= 0) {
            _taxable = 0;
        }
        else {
            _taxable = _vvm.TransactionVM().Amount();
        }

        if (event.currentTarget.id == "txt-commission-rate") {
            var _commissionRateVal = event.currentTarget.value;
            if (isNaN(_commissionRateVal) || _commissionRateVal == "" || _commissionRateVal == undefined || parseFloat(_commissionRateVal) <= 0) {
                _vvm.TransactionVM().EmployerPercent(0);
                _vvm.TransactionVM().EmployerCommission(0);
            }

            var _commission = Math.round((parseFloat(_taxable) * parseFloat(_commissionRateVal)) / 100);
            _vvm.TransactionVM().EmployerCommission(_commission.toFixed(2));
        }
        if (event.currentTarget.id == "txt-employer-commission") {
            var _cammissionVal = event.currentTarget.value;
            if (isNaN(_cammissionVal) || _cammissionVal == "" || _cammissionVal == undefined || parseFloat(_cammissionVal) <= 0) {
                _vvm.TransactionVM().EmployerPercent(0);
                _vvm.TransactionVM().EmployerCommission(0);
            }

            var _commissionRate = (parseFloat(_cammissionVal) / parseFloat(_taxable) * 100);
            _vvm.TransactionVM().EmployerPercent(_commissionRate.toFixed(2));
        }
        //self.CalculateTaxation();
    };

    self.CalculateTaxation = function () {
        if (isNaN(self.TransactionVM().Amount()) || self.TransactionVM().Amount() == "" || self.TransactionVM().Amount() == undefined || parseFloat(self.TransactionVM().Amount()) <= 0) {
            self.TransactionVM().Amount(0);
            self.TransactionVM().CGSTPercentage(0);
            self.TransactionVM().CGST(0);
            self.TransactionVM().SGSTPercentage(0);
            self.TransactionVM().SGST(0);
            self.TransactionVM().IGSTPercentage(0);
            self.TransactionVM().IGST(0);
            self.TransactionVM().TDSPercentage(0);
            self.TransactionVM().TDS(0);
            self.TransactionVM().EPF(0);
            self.TransactionVM().ESI(0);
            self.TransactionVM().EmployerPercent(0);
            self.TransactionVM().EmployerCommission(0);
            self.TransactionVM().Compensation(0);
            self.TransactionVM().Allowance(0);
            self.TransactionVM().PayableAmount(0);
            self.TransactionVM().GrossAmount(0);
        }
        else {
            var _taxable = self.TransactionVM().Amount();
            var _cgst = self.TransactionVM().CGST();
            var _sgst = self.TransactionVM().SGST();
            var _igst = self.TransactionVM().IGST();
            var _tdsrate = self.TransactionVM().TDSPercentage();
            var _tds = self.TransactionVM().TDS();
            var _epf = self.TransactionVM().EPF();
            var _esi = self.TransactionVM().ESI();
            var _commission = self.TransactionVM().EmployerCommission();
            var _compensation = self.TransactionVM().Compensation();
            var _allowance = self.TransactionVM().Allowance();
            var _payable = self.TransactionVM().PayableAmount();
            var _grossAmount = 0;
            var _commissionRate = 0;
            var _gst = 0;

            //if (self.VoucherMasterVM().TaxApplicableType() == "IGST") {
            //    var _gstPercent = self.TransactionVM().IGSTPercentage();
            //    _igst = parseFloat(_taxable) * parseFloat(_gstPercent) / 100;
            //    _cgst = 0;
            //    _sgst = 0;
            //}
            //else {
            //    var _cgstPercent = self.TransactionVM().CGSTPercentage();
            //    _cgst = Math.round(parseFloat(_taxable) * parseFloat(_cgstPercent) / 100);

            //    var _sgstPercent = self.TransactionVM().SGSTPercentage();
            //    _sgst = Math.round(parseFloat(_taxable) * parseFloat(_sgstPercent) / 100);

            //    _igst = 0;
            //}

            //if (self.VoucherMasterVM().ProjectOrderTypeId() == 7) {
            //    _commissionRate = self.TransactionVM().EmployerPercent();
            //    _commission = Math.round((parseFloat(_taxable) * parseFloat(_commissionRate)) / 100);
            //    var _lptaxable = parseFloat(_taxable) + parseFloat(_commission);
            //    _tds = Math.round(parseFloat(_lptaxable) * parseFloat(_tdsrate) / 100);
            //}
            //else {
            //    _tds = Math.round(parseFloat(_taxable) * parseFloat(_tdsrate) / 100);
            //    _commissionRate = self.TransactionVM().EmployerPercent();
            //    _commission = Math.round((parseFloat(_taxable) * parseFloat(_commissionRate)) / 100);
            //}

            _grossAmount = parseFloat(_taxable) + parseFloat(_cgst) + parseFloat(_sgst) + parseFloat(_igst) + parseFloat(_epf) + parseFloat(_esi) + parseFloat(_commission) + parseFloat(_compensation) + parseFloat(_allowance);
            _payable = parseFloat(_taxable) + parseFloat(_cgst) + parseFloat(_sgst) + parseFloat(_igst) + parseFloat(_epf) + parseFloat(_esi) + parseFloat(_commission) + parseFloat(_compensation) + parseFloat(_allowance) - parseFloat(_tds);

            self.TransactionVM().IGST(_igst.toFixed(2));
            self.TransactionVM().CGST(_cgst.toFixed(2));
            self.TransactionVM().SGST(_sgst.toFixed(2));
            self.TransactionVM().TDS(_tds.toFixed(2));
            self.TransactionVM().EmployerCommission(_commission.toFixed(2));
            self.TransactionVM().PayableAmount(_payable.toFixed(2));
            self.TransactionVM().GrossAmount(_grossAmount.toFixed(2));
        }
    };

    self.CalculateTransaction = ko.computed(function () {
        var _TAXABLE = parseFloat(0);
        var _GST = parseFloat(0);
        var _TDS_RATE = parseFloat(0);
        var _TDS = parseFloat(0);
        var _GROSS = parseFloat(0);
        var _DEDUCTION = parseFloat(0);
        var _PAYABLE = parseFloat(0);
        var _COMPENSATION = parseFloat(0);
        var _ALLOWANCE = parseFloat(0);
        var _VARIATION = parseFloat(0);
        var _COMMISSION_RATE = parseFloat(0);
        var _COMMISSION = parseFloat(0);
        var _EPF = parseFloat(0);
        var _ESI = parseFloat(0);
        var _DEBIT_ADJUSTMENT = parseFloat(0);
        var _CREDIT_ADJUSTMENT = parseFloat(0);

        var _vdlist = self.VoucherDetailsList();
        var _DeductionList = self.VoucherDeductionList();

        if (!isNaN(self.TransactionVM().Amount()) && self.TransactionVM().Amount() != "" && self.TransactionVM().Amount() != undefined && parseFloat(self.TransactionVM().Amount()) > 0) {
            _PAYABLE = parseFloat(self.TransactionVM().Amount());
            _TAXABLE = parseFloat(self.TransactionVM().Amount());
            _GROSS = parseFloat(self.TransactionVM().Amount());
        }

        if (self.TransactionVM().CGST() != null && self.TransactionVM().CGST() != undefined && self.TransactionVM().CGST() != '') {
            if (!isNaN(self.TransactionVM().CGST())) {
                _PAYABLE += parseFloat(self.TransactionVM().CGST());
                _GST += parseFloat(self.TransactionVM().CGST());
            }
        }
        if (self.TransactionVM().SGST() != null && self.TransactionVM().SGST() != undefined && self.TransactionVM().SGST() != '') {
            if (!isNaN(self.TransactionVM().SGST())) {
                _PAYABLE += parseFloat(self.TransactionVM().SGST());
                _GST += parseFloat(self.TransactionVM().SGST());
            }
        }
        if (self.TransactionVM().IGST() != null && self.TransactionVM().IGST() != undefined && self.TransactionVM().IGST() != '') {
            if (!isNaN(self.TransactionVM().IGST())) {
                _PAYABLE += parseFloat(self.TransactionVM().IGST());
                _GST += parseFloat(self.TransactionVM().IGST());
            }
        }

        if (self.TransactionVM().TDS() != null && self.TransactionVM().TDS() != undefined && self.TransactionVM().TDS() != '') {
            if (!isNaN(self.TransactionVM().TDS())) {
                _TDS = parseFloat(self.TransactionVM().TDS()).toFixed(2);
                _COMMISSION = self.TransactionVM().EmployerCommission();
                if (self.VoucherMasterVM().ProjectOrderTypeId() == 7) {
                    _TDS_RATE = (parseFloat(self.TransactionVM().TDS()) / (parseFloat(_TAXABLE) + parseFloat(_COMMISSION))) * 100;
                }
                else {
                    _TDS_RATE = parseFloat(self.TransactionVM().TDS()) / parseFloat(_TAXABLE) * 100;
                    _COMMISSION_RATE = 0;
                    _COMMISSION = 0;
                    _EPF = 0;
                    _ESI = 0;
                }
                self.TransactionVM().TDSPercentage(_TDS_RATE.toFixed(2));

                _PAYABLE += parseFloat(_COMMISSION);
                _PAYABLE -= parseFloat(_TDS);
            }
        }

        if (self.TransactionVM().Compensation() != null && self.TransactionVM().Compensation() != undefined && self.TransactionVM().Compensation() != '' && !isNaN(self.TransactionVM().Compensation())) {
            _PAYABLE += parseFloat(self.TransactionVM().Compensation());
            _COMPENSATION = parseFloat(self.TransactionVM().Compensation());
        }
        if (self.TransactionVM().Allowance() != null && self.TransactionVM().Allowance() != undefined && self.TransactionVM().Allowance() != '' && !isNaN(self.TransactionVM().Allowance())) {
            _PAYABLE += parseFloat(self.TransactionVM().Allowance());
            _ALLOWANCE = parseFloat(self.TransactionVM().Allowance());
        }
        if (self.TransactionVM().Variation() != null && self.TransactionVM().Variation() != undefined && self.TransactionVM().Variation() != '' && !isNaN(self.TransactionVM().Variation())) {
            _PAYABLE += parseFloat(self.TransactionVM().Variation());
            _VARIATION = parseFloat(self.TransactionVM().Variation());
        }
        if (self.TransactionVM().EPF() != null && self.TransactionVM().EPF() != undefined && self.TransactionVM().EPF() != '' && !isNaN(self.TransactionVM().EPF())) {
            _PAYABLE += parseFloat(self.TransactionVM().EPF());
            _EPF = parseFloat(self.TransactionVM().EPF());
        }
        if (self.TransactionVM().ESI() != null && self.TransactionVM().ESI() != undefined && self.TransactionVM().ESI() != '' && !isNaN(self.TransactionVM().ESI())) {
            _PAYABLE += parseFloat(self.TransactionVM().ESI());
            _ESI = parseFloat(self.TransactionVM().ESI());
        }
        if (self.TransactionVM().DebitAdjustment() != null && self.TransactionVM().DebitAdjustment() != undefined && self.TransactionVM().DebitAdjustment() != '' && !isNaN(self.TransactionVM().DebitAdjustment())) {
            _PAYABLE -= parseFloat(self.TransactionVM().DebitAdjustment());
            _DEBIT_ADJUSTMENT = parseFloat(self.TransactionVM().DebitAdjustment());
        }
        if (self.TransactionVM().CreditAdjustment() != null && self.TransactionVM().CreditAdjustment() != undefined && self.TransactionVM().CreditAdjustment() != '' && !isNaN(self.TransactionVM().CreditAdjustment())) {
            _PAYABLE += parseFloat(self.TransactionVM().CreditAdjustment());
            _CREDIT_ADJUSTMENT = parseFloat(self.TransactionVM().CreditAdjustment());
        }

        if (_DeductionList != null) {
            for (var i = 0; i < _DeductionList.length; i++) {
                if (!isNaN(_DeductionList[i].DeductionAmount())) {
                    _PAYABLE -= parseFloat(_DeductionList[i].DeductionAmount());
                    _DEDUCTION += parseFloat(_DeductionList[i].DeductionAmount());
                }
            }
        }

        _PAYABLE = parseFloat(_PAYABLE).toFixed(2);
        _GROSS = parseFloat(_TAXABLE) + parseFloat(_GST) + parseFloat(_COMMISSION) + parseFloat(_EPF) + parseFloat(_ESI) + parseFloat(_COMPENSATION) + parseFloat(_ALLOWANCE) + parseFloat(_VARIATION) + parseFloat(_CREDIT_ADJUSTMENT);

        self.TransactionVM().TDS(parseFloat(_TDS).toFixed(2));
        self.TransactionVM().PayableAmount(parseFloat(_PAYABLE).toFixed(2));
        self.TransactionVM().GrossAmount(parseFloat(_GROSS).toFixed(2));

        if (self.WorkCodeRadioButton() == "1") {
            self.VoucherWorkCodeVM().ExpenseAmount(parseFloat(_PAYABLE).toFixed(2));
        }

        self.VoucherMasterVM().GrossAmount(parseFloat(_GROSS).toFixed(2));
        self.VoucherMasterVM().Amount(parseFloat(_TAXABLE).toFixed(2));
        self.VoucherMasterVM().NetPayable(parseFloat(_PAYABLE).toFixed(2));
        self.VoucherMasterVM().TDSTotal(parseFloat(_TDS).toFixed(2));
        self.VoucherMasterVM().TotalGST(parseFloat(_GST).toFixed(2));
        self.VoucherMasterVM().OtherDeductionTotal(parseFloat(_DEDUCTION).toFixed(2));

        return false;
    });

    //self.SaveData = function () {
    //    if ($("#ExpenseVoucher").validationEngine('validate', { validateNonVisibleFields: false })) {
    //        var isSave = 0;
    //        if (self.VoucherDetailsList().length > 0) {
    //            //var url = '/Payment/CreateExpenseVoucherII';
    //            var url = '/Payment/SaveExpenseVoucher';
    //            if (self.VoucherMasterVM().VoucherCode() != undefined && self.VoucherMasterVM().VoucherCode() != null && self.VoucherMasterVM().VoucherCode() != "") {

    //                if (new Date((self.VoucherMasterVM().VoucherDate())) == 'Invalid Date' && self.VoucherMasterVM().VoucherDate() != null) {
    //                    self.VoucherMasterVM().VoucherDate(new Date(parseInt(self.VoucherMasterVM().VoucherDate().replace(/(^.*\()|([+-].*$)/g, ''))));
    //                }

    //                //var amount = 0; var NetPayableamount = 0;
    //                $.each(self.VoucherDetailsList(), function (index, val) {
    //                    if (new Date(val.CreatedOn()) == 'Invalid Date' && val.CreatedOn() != null) {
    //                        val.CreatedOn(new Date(parseInt(val.CreatedOn().replace(/(^.*\()|([+-].*$)/g, ''))));
    //                    }
    //                });

    //                $.each(self.VoucherWorkCodeList(), function (index, val) {
    //                    if (val.CreatedOn() != undefined) {
    //                        if (new Date(val.CreatedOn()) == 'Invalid Date' && val.CreatedOn() != null) {
    //                            val.CreatedOn(new Date(parseInt(val.CreatedOn().replace(/(^.*\()|([+-].*$)/g, ''))));
    //                        }
    //                    }
    //                });
    //            }

    //            //if (new Date((self.VoucherMasterVM().VoucherDate())) == 'Invalid Date' && self.VoucherMasterVM().VoucherDate() != null) {
    //            //    self.VoucherMasterVM().VoucherDate(new Date(parseInt(self.VoucherMasterVM().VoucherDate().replace(/(^.*\()|([+-].*$)/g, ''))));
    //            //}

    //            var _GrossAmount = 0;
    //            var isValidate = 1;
    //            $.each(self.VoucherDetailsList(), function (index, val) {
    //                if (parseInt(val.Amount()) <= 0 || parseInt(val.PayableAmount()) <= 0) {
    //                    Common.DisplayError("Net Payable Amount and Base Amount should be greater than zero.");
    //                    isValidate = 0;
    //                    return false;
    //                }
    //                else {
    //                    var cgstv = (val.CGST() != "" && val.CGST() != undefined) ? val.CGST() : 0;
    //                    var sgstv = (val.SGST() != "" && val.SGST() != undefined) ? val.SGST() : 0;
    //                    var igstv = (val.IGST() != "" && val.IGST() != undefined) ? val.IGST() : 0;
    //                    var epf = (val.EPF() != "" && val.EPF() != undefined) ? val.EPF() : 0;
    //                    var esi = (val.ESI() != "" && val.ESI() != undefined) ? val.ESI() : 0;
    //                    //var rate = (val.EmployerPercent() != "" && val.EmployerPercent() != undefined) ? val.EmployerPercent() : 0;
    //                    var commission = (val.EmployerCommission() != "" && val.EmployerCommission() != undefined) ? val.EmployerCommission() : 0;
    //                    if (self.VoucherMasterVM().ProjectOrderTypeId() == 7) {
    //                        //val.EPF(parseInt(epf));
    //                        //val.ESI(parseInt(esi));
    //                        //val.EmployerPercent(parseFloat(rate).toFixed(2));
    //                        //val.EmployerCommission(parseInt(commission));
    //                        var _empcomsn = parseFloat(epf).toFixed(2) + parseFloat(esi).toFixed(2) + parseFloat(commission).toFixed(2);
    //                        var _valgross = parseFloat(val.Amount()) + parseFloat(cgstv) + parseFloat(sgstv) + parseFloat(igstv) + parseFloat(_empcomsn);
    //                        val.GrossAmount(parseFloat(_valgross).toFixed(2));
    //                    }
    //                    else {
    //                        val.GrossAmount(parseInt(val.Amount()) + parseInt(cgstv) + parseInt(sgstv) + parseInt(igstv));
    //                    }
    //                }
    //            });

    //            _GrossAmount = self.VoucherMasterVM().GrossAmount();
    //            if (self.WorkCodeRadioButton() == "1") {
    //                var _WCBudgetBalance = 0;
    //                _WCBudgetBalance = _vvm.VoucherWorkCodeList()[0].Balance();

    //                if (parseFloat(_WCBudgetBalance) < parseFloat(_GrossAmount)) {
    //                    Common.DisplayError("Gross Amount shouldn't greater than Balance Amount.");
    //                    isValidate = 0;
    //                    return false;
    //                }
    //                _vvm.VoucherWorkCodeList()[0].ExpenseAmount(_vvm.VoucherMasterVM().NetPayable());
    //            }

    //            if (isValidate == 1) {
    //                self.VoucherMasterVM().IsActive(true);

    //                self.VoucherMasterVM().IsApproved(parseInt(sent_for_approval));

    //                if (_vvm.WorkCodeRadioButton() == "2") {
    //                    self.VoucherMasterVM().IsWorkCode(false);
    //                    //self.VoucherWorkCodeList(null);
    //                    self.RefundVM().Description(self.VoucherMasterVM().Description());
    //                }
    //                else {
    //                    self.VoucherMasterVM().IsWorkCode(true);
    //                }

    //                self.VoucherOrderDetailList.removeAll();
    //                self.VoucherOrderDetailList.push(self.ProjectVM())

    //                self.VoucherRefundList.removeAll();
    //                self.VoucherRefundList.push(self.RefundVM());

    //                //civil-93, salary-80,land-82,cash-85, labour?
    //                var dept = self.VoucherMasterVM().DepartmentId();
    //                var voucherTypeId = dept == 93 ? 1 : (dept == 80 ? 2 : (dept == 82 ? 3 : (dept == 85 ? 5 : 1)));
    //                self.VoucherMasterVM().VoucherTypeId(voucherTypeId);
    //                var dataToPost = ko.toJSON({
    //                    ExpenseVoucherMasterVM: self.VoucherMasterVM,
    //                    ExpenseVoucherDetailVM: self.TransactionVM,
    //                    ExpenseVoucherWorkCodeVM: self.VoucherWorkCodeVM,
    //                    ExpenseVoucherDetailList: self.VoucherDetailsList,
    //                    ExpenseVoucherOrderDetailList: self.VoucherOrderDetailList,
    //                    ExpenseVoucherWorkCodeList: self.VoucherWorkCodeList,
    //                    ExpenseVoucherDeductionList: self.VoucherDeductionList,
    //                    ExpenseVoucherRefundDetailList: self.VoucherRefundList
    //                });
    //                Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveVoucherSuccessResponse);
    //            }
    //        }
    //        else
    //            Common.DisplayError("Add an Expense First.");
    //    }
    //    else {
    //        $("#ExpenseVoucher").validationEngine({});
    //    }
    //};

    self.SaveData = function () {
        if ($("#ExpenseVoucher").validationEngine('validate', { validateNonVisibleFields: false })) {
            //var url = '/Payment/CreateExpenseVoucherII';
            var url = '/Payment/SaveExpenseVoucher';
            var _GrossAmount = 0;
            var isValidate = 1;
            var _taxableAmount = self.TransactionVM().Amount();
            var _payableAmount = self.TransactionVM().PayableAmount();
            if (parseInt(_taxableAmount) <= 0 || parseInt(_payableAmount) <= 0) {
                Common.DisplayError("Net Payable Amount and Base Amount should be greater than zero.");
                isValidate = 0;
                return false;
            }
            else {
                _GrossAmount = self.VoucherMasterVM().GrossAmount();
                if (self.WorkCodeRadioButton() == "1") {
                    var _WCBudgetBalance = self.VoucherWorkCodeVM().EstimatedBudgetBalance();
                    //_WCBudgetBalance = self.VoucherWorkCodeVM().Balance(); 
                    if (parseFloat(_WCBudgetBalance) < parseFloat(_GrossAmount)) {
                        Common.DisplayError("Gross Amount shouldn't greater than Balance Amount.");
                        isValidate = 0;
                        return false;
                    }
                }
                if (_vvm.WorkCodeRadioButton() == "2") {
                    self.VoucherMasterVM().IsWorkCode(false);
                    if (self.IsRefund() == "YES") {
                        if (self.RefundVM().RefundTypeId() == "" || self.RefundVM().RefundTypeId() == undefined) {
                            alertify.error("Please select refund type");
                            isValidate = 0;
                            return false;
                        }
                        else {
                            var _refundType = $('#RefundTypeDropDownList').data("kendoComboBox").text();
                            self.RefundVM().UDF1(_refundType);
                        }
                    }
                    else {
                        var _refundNote = self.RefundVM().Description();
                        if (_refundNote == "" || _refundNote == undefined) {
                            alertify.error("Please enter refund notes");
                            isValidate = 0;
                            return false;
                        }
                    }
                }
                else {
                    self.VoucherMasterVM().IsWorkCode(true);
                }

                if (isValidate == 1) {
                    self.VoucherMasterVM().IsActive(true);
                    self.VoucherMasterVM().IsApproved(parseInt(sent_for_approval));

                    self.VoucherDetailsList.removeAll();
                    self.VoucherDetailsList.push(self.TransactionVM());

                    self.VoucherWorkCodeList.removeAll();
                    self.VoucherWorkCodeVM().ExpenseAmount(self.VoucherMasterVM().NetPayable());
                    self.VoucherWorkCodeList.push(self.VoucherWorkCodeVM());

                    self.VoucherOrderDetailList.removeAll();
                    self.VoucherOrderDetailList.push(self.ProjectVM());

                    self.VoucherRefundList.removeAll();
                    self.VoucherRefundList.push(self.RefundVM());

                    //civil-93, salary-80,land-82,cash-85, labour?
                    var dept = self.VoucherMasterVM().DepartmentId();
                    var voucherTypeId = dept == 93 ? 1 : (dept == 80 ? 2 : (dept == 82 ? 3 : (dept == 85 ? 5 : 1)));
                    self.VoucherMasterVM().VoucherTypeId(voucherTypeId);
                    var dataToPost = ko.toJSON({
                        ExpenseVoucherMasterVM: self.VoucherMasterVM,
                        ExpenseVoucherDetailVM: self.TransactionVM,
                        ExpenseVoucherWorkCodeVM: self.VoucherWorkCodeVM,
                        ExpenseVoucherDetailList: self.VoucherDetailsList,
                        ExpenseVoucherOrderDetailList: self.VoucherOrderDetailList,
                        ExpenseVoucherWorkCodeList: self.VoucherWorkCodeList,
                        ExpenseVoucherDeductionList: self.VoucherDeductionList,
                        ExpenseVoucherRefundDetailList: self.VoucherRefundList
                    });
                    Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveVoucherSuccessResponse);
                }
            }
        }
        else {
            $("#ExpenseVoucher").validationEngine({});
        }
    };

    self.SaveVoucherSuccessResponse = function (response) {
        if (response.ReturnType == "SUCCESS") {
            alertify.alert('Expense Voucher', 'Expense Voucher Number:' + response.ExpenseVoucherMasterVM.VoucherNumber, function () { window.location.reload(true); });
        }
        else {
            if (response.Message != "" && response.message != undefined && response.message != null) {
                alertify.alert('Expense Voucher', response.Message, function () { alertify.message('Verify Invoice No...'); });
            }
            else {
                alertify.error("Network Error, try again later");
            }
        }
    };

    self.CancelData = function (expense) {
        window.location.href = "/Payment/ManageExpenseVoucher";
    };

    self.Approved = function () {
        var _grossAmount = self.VoucherMasterVM().GrossAmount();
        var flag = true;

        if (self.VoucherWorkCodeList().length > 0) {
            var wc = self.VoucherWorkCodeList()[0];
            if (wc != undefined && wc != null) {
                var balanceAmount = wc.Balance();
                if (parseInt(_grossAmount) > parseInt(balanceAmount)) {
                    alertify.error("Gross Amount is greater than Balance Amount, Contact A.O. to Transfer Budget");
                    flag = false;
                    return false;
                }
            }
            else {
                alertify.error("Work Code detail is not updated, Contact Administration");
                flag = false;
                return false;
            }
        }

        if (flag) {
            $('#SetRemarkPopUp').modal('show');
            self.VoucherMasterVM().IsApproved(parseInt(approved));
            self.VoucherMasterVM().ApprovedBy(parseInt(UserId));
        }
    };

    self.Rejected = function () {
        $('#SetRemarkPopUp').modal('show');
        self.VoucherMasterVM().IsApproved(parseInt(rejected));
        self.VoucherMasterVM().ApprovedBy(parseInt(UserId));
    };

    self.ApprovalRejeciton = function () {
        if ($("#ExpenseVoucher").validationEngine('validate', { validateNonVisibleFields: false })) {
            var url = '/Payment/SaveExpenseVoucherStatusAction';
            //self.VoucherMasterVM().Remarks($("#txtRemark").val().toString());
            if (self.VoucherMasterVM().VoucherCode() != undefined && self.VoucherMasterVM().VoucherCode() != null && self.VoucherMasterVM().VoucherCode() != "") {
                if (new Date((self.VoucherMasterVM().VoucherDate())) == 'Invalid Date' && self.VoucherMasterVM().VoucherDate() != null) {
                    self.VoucherMasterVM().VoucherDate(new Date(parseInt(self.VoucherMasterVM().VoucherDate().replace(/(^.*\()|([+-].*$)/g, ''))));
                }
                if (new Date((self.VoucherMasterVM().CreatedOn())) == 'Invalid Date' && self.VoucherMasterVM().CreatedOn() != null) {
                    self.VoucherMasterVM().CreatedOn(new Date(parseInt(self.VoucherMasterVM().CreatedOn().replace(/(^.*\()|([+-].*$)/g, ''))));
                }
            }

            var amount = 0;
            var NetPayableamount = 0;

            $.each(self.VoucherDetailsList(), function (index, val) {
                amount = parseInt(amount) + parseInt(val.Amount());
            });
            self.VoucherMasterVM().Amount(amount);
            self.VoucherMasterVM().IsActive(true);

            var dataToPost = ko.toJSON({
                ExpenseVoucherMasterVM: self.VoucherMasterVM,
                ExpenseVoucherDetailsVM: self.VoucherDetailsList,
                ExpenseVoucherWorkDetailsRelationVM: self.VoucherWorkCodeList,
                ExpenseDeductionVM: self.VoucherDeductionList,
                ContractBondVM: self.ProjectVM
            });

            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.ExpenseVoucherActionResponse);
            var ApprovedReject = self.VoucherMasterVM().IsApproved();

        }
        else {
            $("#ExpenseVoucher").validationEngine({});
        }
    };

    self.ExpenseVoucherActionResponse = function (response) {
        if (response.ExpenseVoucherMasterVM != null) {
            alertify.alert('Expense Voucher', 'Voucher Updated Successfully.', function () { window.location.reload(true); });
            //window.location.href = "/Payment/ManageExpenseVoucher";
        }
        else {
            alertify.error("Network Error, try again later");
        }
    };
};