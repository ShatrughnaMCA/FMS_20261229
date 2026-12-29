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
    self.Amount = ko.observable();
    self.CGST = ko.observable(0);
    self.SGST = ko.observable(0);
    self.IGST = ko.observable(0);
    self.ITSection = ko.observable(1);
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
            { Text: "BANK FUND TRANSFER", Value: 38 }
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

        self.BindTDSDropDownList();
        self.BindDeductionDropdownList();
        self.BindRefundTypeDropDownList();

        //self.HideShowGridColumns();
    };

    //self.InitializeEditExpVoucherPage = function (vcode) {
    //    if (vcode != undefined && vcode != null && vcode != "" && vcode > 0) {
    //        self.ActivePage("VIEWVOUCHER");
    //        self.IsApprover(true);
    //        self.BindExpenseVoucherDetailByVoucherCode(vcode);
    //    }
    //    //self.HideShowGridColumns();
    //};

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
        if (item != undefined && item != "" && item != null) {
            item = parseInt(item);
            self.ProjectVM().OrderTypeId(item);
            var cbno = "Contract Bond No";
            var ordname = "Project Name";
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
                cbno = "Order No";
                ordname = "Order Description";
                self.IsContractBond(false);
            }
            $('.lbl-contractor-bond').html(cbno);
            $('.lbl-project-name').html(ordname);
        }
        else {
            $('.lbl-contractor-bond').html("Contract Bond No");
            $('.lbl-project-name').html("Project Name");
            self.IsContractBond(true);
        }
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
        ko.mapping.fromJS(response.ExpenseVoucherDetailList, {}, self.VoucherDetailsList);
        ko.mapping.fromJS(response.ExpenseVoucherOrderDetailList, {}, self.VoucherOrderDetailList);
        ko.mapping.fromJS(response.ExpenseVoucherWorkCodeList, {}, self.VoucherWorkCodeList);
        ko.mapping.fromJS(response.ExpenseVoucherOrderDetailList[0], {}, self.ProjectVM);

        self.VoucherMasterVM().TaxApplicableType("SGST");
        self.GSTTypeRadioButton("SGST");
        self.BindAccountDropDownList(response.ExpenseVoucherWorkCodeList[0].WorkCode);
        //$('#InvoiceDate').data("kendoDatePicker").value('');
        var _invoiceDate = response.ExpenseVoucherMasterVM.InvoiceDate;
        if (_invoiceDate != undefined && _invoiceDate != '' && _invoiceDate != null && typeof (_invoiceDate) == 'string') {
            self.VoucherMasterVM().InvoiceDate(new Date(parseInt(_invoiceDate.replace('/Date(', ''))));
            $('#InvoiceDate').data("kendoDatePicker").value(new Date(parseInt(_invoiceDate.replace('/Date(', ''))));
        }
        //if (response.ExpenseVoucherMasterVM.ProjectOrderTypeId == 7) {
        //    self.EPF(response.ExpenseVoucherDetailList[0].EPF);
        //    self.ESI(response.ExpenseVoucherDetailList[0].ESI);
        //    self.EmployerPercent(response.ExpenseVoucherDetailList[0].EmployerPercent);
        //    self.EmployerCommission(response.ExpenseVoucherDetailList[0].EmployerCommission);
        //}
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
            self.BindAccountDropDownList(self.VoucherWorkCodeList()[0].WorkCode());
        }
    });

    self.IsRefund.subscribe(function (reftype) {
        if (reftype == "YES") {
            $('#RefundTypeDropDownList').data("kendoComboBox").enable(true);
            $("#RefundVM_ReferenceId").prop("disabled", false);
            $("#RefundVM_RefundAmount").prop("disabled", false);
        }
        else {
            $('#RefundTypeDropDownList').data("kendoComboBox").value('');
            $('#RefundTypeDropDownList').data("kendoComboBox").enable(false);
            $("#RefundVM_ReferenceId").prop("disabled", true);
            $("#RefundVM_RefundAmount").prop("disabled", true);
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

    self.TransactionVM().ITSection.subscribe(function (item) {
        $.each(self.TDSDropDownList(), function (index, val) {
            if (val.Id() == item) {        
                _vvm.TransactionVM().TDSPercentage(val.TDSRate());
                var amount = 0;
                /// TDS Rate
                if (self.VoucherMasterVM().TaxApplicableType() == "IGST") {
                    if (!isNaN(_vvm.TransactionVM().PayableAmount()) && _vvm.TransactionVM().PayableAmount() != "" && _vvm.TransactionVM().PayableAmount() != undefined && parseFloat(_vvm.TransactionVM().PayableAmount()) > 0) {
                        amount = parseFloat(_vvm.TransactionVM().PayableAmount()) / (1 + (parseFloat(_vvm.TransactionVM().IGSTPercentage()) / 100));
                    }
                }
                else {
                    if (!isNaN(_vvm.TransactionVM().PayableAmount()) && _vvm.TransactionVM().PayableAmount() != "" && _vvm.TransactionVM().PayableAmount() != undefined && parseFloat(_vvm.TransactionVM().PayableAmount()) > 0) {
                        amount = parseFloat(_vvm.TransactionVM().PayableAmount()) / (1 + (parseFloat(_vvm.TransactionVM().CGSTPercentage()) / 100) + (parseFloat(_vvm.TransactionVM().SGSTPercentage()) / 100) + (parseFloat(_vvm.TransactionVM().TDSPercentage()) / 100));
                    }
                }


                if ((isNaN(_vvm.TransactionVM().Amount()) || _vvm.TransactionVM().Amount() == "" || _vvm.TransactionVM().Amount() == undefined || parseFloat(_vvm.TransactionVM().Amount()) <= 0)
                    && (isNaN(_vvm.TransactionVM().PayableAmount()) || _vvm.TransactionVM().PayableAmount() == "" || _vvm.TransactionVM().PayableAmount() == undefined || parseFloat(_vvm.TransactionVM().PayableAmount()) <= 0)
                ) {
                    _vvm.TransactionVM().Amount(0); _vvm.TransactionVM().TDS(0); _vvm.TransactionVM().TDSPercentage(6);
                    _vvm.TransactionVM().CGST(0); _vvm.TransactionVM().CGSTPercentage(9);
                    _vvm.TransactionVM().SGST(0); _vvm.TransactionVM().SGSTPercentage(9); _vvm.TransactionVM().PayableAmount(0);
                }
                else {
                    var sTDS = 0;
                    if (isNaN(_vvm.TransactionVM().TDSPercentage()) || _vvm.TransactionVM().TDSPercentage() == "" || _vvm.TransactionVM().TDSPercentage() == undefined || parseFloat(_vvm.TransactionVM().TDSPercentage()) <= 0) {
                        _vvm.TransactionVM().TDSPercentage(0);
                    }
                    else {
                        if ((isNaN(_vvm.TransactionVM().Amount()) || _vvm.TransactionVM().Amount() == "" || _vvm.TransactionVM().Amount() == undefined || parseFloat(_vvm.TransactionVM().Amount()) <= 0)) {
                            if ((isNaN(_vvm.TransactionVM().PayableAmount()) || _vvm.TransactionVM().PayableAmount() == "" || _vvm.TransactionVM().PayableAmount() == undefined || parseFloat(_vvm.TransactionVM().PayableAmount()) <= 0)) {
                                sTDS = 0;
                            }
                            else {
                                sTDS = (parseFloat(amount) * parseFloat(_vvm.TransactionVM().TDSPercentage())) / 100;
                            }
                        }
                        else {
                            sTDS = (parseFloat(_vvm.TransactionVM().Amount()) * parseFloat(_vvm.TransactionVM().TDSPercentage())) / 100;
                        }
                    }

                    _vvm.TransactionVM().TDS(sTDS.toFixed(2));
                }

                if (self.VoucherMasterVM().TaxApplicableType() == "IGST") {
                    var CalculatedAmount = parseFloat(_vvm.TransactionVM().Amount()) + parseFloat(_vvm.TransactionVM().IGST()) - parseFloat(_vvm.TransactionVM().TDS());
                    _vvm.TransactionVM().PayableAmount(CalculatedAmount.toFixed(2));
                }
                else {
                    var CalculatedAmount2 = parseFloat(_vvm.TransactionVM().Amount()) + parseFloat(_vvm.TransactionVM().CGST()) + parseFloat(_vvm.TransactionVM().SGST()) - parseFloat(_vvm.TransactionVM().TDS());
                    _vvm.TransactionVM().PayableAmount(CalculatedAmount2.toFixed(2));
                }
                /// TDS RAte

                return false;
            }
        });
    });
    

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


    ////get voucher detail by voucher code for view and approval
    //self.BindExpenseVoucherDetailByVoucherCode = function (VoucherID) {
    //    Common.Ajax('GET', '/Payment/GetExpenseVoucherDetailByVoucherCode', { VoucherCode: VoucherID }, 'json', self.GetVoucherDetailSuccessResponse);
    //};

    //self.GetVoucherDetailSuccessResponse = function (response) {
    //    ko.mapping.fromJS(response.TDSVM, {}, self.TDSDropDownList);

    //    if (response.ExpenseVoucherMasterVM != null) {

    //        _vvm.IsApprover(true);

    //        ko.mapping.fromJS(response, {
    //            ExpenseVoucherMasterVM: self.VoucherMasterVM,
    //            VoucherDetailsList: self.VoucherDetailsList,
    //            ExpenseVoucherWorkDetailsRelationVM: self.VoucherWorkCodeList
    //        }, self);

    //        //ko.mapping.fromJS(response.VendorDetail, {}, self.VendorDetail);
    //        ko.mapping.fromJS(response.ContractBondVM, {}, self.ProjectVM);
    //        self.DisplayProjectOrderType(response.ContractBondVM.OrderTypeId);
    //        //deduction
    //        ko.mapping.fromJS(response.ExpenseDeductionVM, {}, self.VoucherDeductionList);
    //        if (self.VoucherDeductionList().length == 0) {
    //            self.VoucherDeductionList.removeAll();
    //        }

    //        // WorkCode/WithoutWorkCode
    //        if (self.VoucherMasterVM().IsWorkCode() == true) {
    //            _vvm.WorkCodeRadioButton(1);
    //        }
    //        else { _vvm.WorkCodeRadioButton(2); }

    //    }
    //    else {
    //        _vvm.ExpenseVoucherMasterVM().VoucherNumber(_vvm.VoucherMasterVM().VoucherNumber());
    //        self.VoucherDetailsList.removeAll();
    //        self.VoucherDetailsList.push(new VoucherDetailsPrototype());
    //        self.VoucherWorkCodeList.removeAll();
    //        self.VoucherWorkCodeList.push(new VoucherWorkCodePrototype());
    //        self.VoucherDeductionList.removeAll();
    //        self.VoucherDeductionList.push(new DeductionPrototype());
    //    }
    //};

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

    self.CurrentTargetTDS = function (_vvm) {
        if (event.currentTarget.id == "txt-tds-amount") {
            if (isNaN(_vvm.TransactionVM().Amount()) || _vvm.TransactionVM().Amount() == "" || _vvm.TransactionVM().Amount() == undefined || parseFloat(_vvm.TransactionVM().Amount()) <= 0) {
                _vvm.TransactionVM().Amount(0);
                _vvm.TransactionVM().TDS(0); _vvm.TransactionVM().TDSPercentage(6);
                _vvm.TransactionVM().CGST(0); _vvm.TransactionVM().CGSTPercentage(9);
                _vvm.TransactionVM().SGST(0); _vvm.TransactionVM().SGSTPercentage(9);
                _vvm.TransactionVM().IGST(0); _vvm.TransactionVM().IGSTPercentage(18);
                
                _vvm.TransactionVM().EPF(0); _vvm.TransactionVM().ESI(0);
                _vvm.TransactionVM().EmployerPercent(0); _vvm.TransactionVM().EmployerCommission(0);
                _vvm.TransactionVM().Compensation(0); _vvm.TransactionVM().Allowance(0);
                _vvm.TransactionVM().PayableAmount(0); _vvm.TransactionVM().GrossAmount(0);
            }
            else {
                if (isNaN(_vvm.TransactionVM().TDS()) || _vvm.TransactionVM().TDS() == "" || _vvm.TransactionVM().TDS() == undefined || parseFloat(_vvm.TransactionVM().TDS()) <= 0) {
                    _vvm.TransactionVM().TDS(0); _vvm.TransactionVM().TDSPercentage(0);
                }
                else {
                    var sTDSPercentage = 0;
                    if (self.VoucherMasterVM().ProjectOrderTypeId() == 7) {
                        sTDSPercentage = ((parseFloat(_vvm.TransactionVM().TDS()) / (parseFloat(_vvm.TransactionVM().Amount()) + parseFloat(_vvm.TransactionVM().EmployerCommission()))) * 100);
                    }
                    else {
                        sTDSPercentage = ((parseFloat(_vvm.TransactionVM().TDS()) / parseFloat(_vvm.TransactionVM().Amount())) * 100);
                    }
                    _vvm.TransactionVM().TDSPercentage(sTDSPercentage.toFixed(2));
                }
            }
        }
        else if (event.currentTarget.id == "txt-tds-percentage") {
            if (isNaN(_vvm.TransactionVM().Amount()) || _vvm.TransactionVM().Amount() == "" || _vvm.TransactionVM().Amount() == undefined || parseFloat(_vvm.TransactionVM().Amount()) <= 0) {
                _vvm.TransactionVM().Amount(0);
                _vvm.TransactionVM().TDS(0); _vvm.TransactionVM().TDSPercentage(6);
                _vvm.TransactionVM().CGST(0); _vvm.TransactionVM().CGSTPercentage(9);
                _vvm.TransactionVM().SGST(0); _vvm.TransactionVM().SGSTPercentage(9);
                _vvm.TransactionVM().IGST(0); _vvm.TransactionVM().IGSTPercentage(18);
                
                _vvm.TransactionVM().EPF(0); _vvm.TransactionVM().ESI(0);
                _vvm.TransactionVM().EmployerPercent(0); _vvm.TransactionVM().EmployerCommission(0);
                _vvm.TransactionVM().Compensation(0); _vvm.TransactionVM().Allowance(0);
                _vvm.TransactionVM().PayableAmount(0); _vvm.TransactionVM().GrossAmount(0);
            }
            else {
                var sTDS = 0;
                if (isNaN(_vvm.TransactionVM().TDSPercentage()) || _vvm.TransactionVM().TDSPercentage() == "" || _vvm.TransactionVM().TDSPercentage() == undefined || parseFloat(_vvm.TransactionVM().TDSPercentage()) <= 0) {
                    _vvm.TransactionVM().TDSPercentage(0);
                    _vvm.TransactionVM().TDS(0);
                }
                else {
                    if (self.VoucherMasterVM().ProjectOrderTypeId() == 7) {
                        sTDS = Math.round(((parseFloat(_vvm.TransactionVM().Amount()) + parseFloat(self.EmployerCommission())) * parseFloat(_vvm.TransactionVM().TDSPercentage())) / 100);
                    }
                    else {
                        sTDS = Math.round((parseFloat(_vvm.TransactionVM().Amount()) * parseFloat(_vvm.TransactionVM().TDSPercentage())) / 100);
                    }
                }

                _vvm.TransactionVM().TDS(sTDS.toFixed(2));
            }
        }
    };

    self.CurrentTargetGST = function (_vvm) {
        if (event.currentTarget.id == "txt-igst-amount") {
            if (isNaN(_vvm.TransactionVM().Amount()) || _vvm.TransactionVM().Amount() == "" || _vvm.TransactionVM().Amount() == undefined || parseFloat(_vvm.TransactionVM().Amount()) <= 0) {
                _vvm.TransactionVM().Amount(0);
                _vvm.TransactionVM().TDS(0); _vvm.TransactionVM().TDSPercentage(6);
                _vvm.TransactionVM().CGST(0); _vvm.TransactionVM().CGSTPercentage(9);
                _vvm.TransactionVM().SGST(0); _vvm.TransactionVM().SGSTPercentage(9);
                _vvm.TransactionVM().IGST(0); _vvm.TransactionVM().IGSTPercentage(18);
                _vvm.TransactionVM().EPF(0); _vvm.TransactionVM().ESI(0);
                _vvm.TransactionVM().EmployerPercent(0); _vvm.TransactionVM().EmployerCommission(0);
                _vvm.TransactionVM().Compensation(0); _vvm.TransactionVM().Allowance(0);
                _vvm.TransactionVM().PayableAmount(0); _vvm.TransactionVM().GrossAmount(0);
            }
            else {
                if (isNaN(_vvm.TransactionVM().IGST()) || _vvm.TransactionVM().IGST() == "" || _vvm.TransactionVM().IGST() == undefined || parseFloat(_vvm.TransactionVM().IGST()) <= 0) {
                    _vvm.TransactionVM().IGST(0); _vvm.TransactionVM().IGSTPercentage(18);
                    _vvm.TransactionVM().CGST(0); _vvm.TransactionVM().CGSTPercentage(9);
                    _vvm.TransactionVM().SGST(0); _vvm.TransactionVM().SGSTPercentage(9);
                }
                else {
                    var cIGSTPercentage = 0;
                    cIGSTPercentage = (parseFloat(_vvm.TransactionVM().IGST()) / parseFloat(_vvm.TransactionVM().Amount())) * 100;
                    _vvm.TransactionVM().IGSTPercentage(cIGSTPercentage.toFixed(2));
                }
            }
        }
        else if (event.currentTarget.id == "txt-igst-percentage") {
            if (isNaN(_vvm.TransactionVM().Amount()) || _vvm.TransactionVM().Amount() == "" || _vvm.TransactionVM().Amount() == undefined || parseFloat(_vvm.TransactionVM().Amount()) <= 0) {
                _vvm.TransactionVM().Amount(0);
                _vvm.TransactionVM().TDS(0); _vvm.TransactionVM().TDSPercentage(6);
                _vvm.TransactionVM().CGST(0); _vvm.TransactionVM().CGSTPercentage(9);
                _vvm.TransactionVM().SGST(0); _vvm.TransactionVM().SGSTPercentage(9);
                _vvm.TransactionVM().IGST(0); _vvm.TransactionVM().IGSTPercentage(18);   
                _vvm.TransactionVM().EPF(0); _vvm.TransactionVM().ESI(0);
                _vvm.TransactionVM().EmployerPercent(0); _vvm.TransactionVM().EmployerCommission(0);
                _vvm.TransactionVM().Compensation(0); _vvm.TransactionVM().Allowance(0);
                _vvm.TransactionVM().PayableAmount(0); _vvm.TransactionVM().GrossAmount(0);
            }
            else {
                var cIGST = 0;
                if (isNaN(_vvm.TransactionVM().IGSTPercentage()) || _vvm.TransactionVM().IGSTPercentage() == "" || _vvm.TransactionVM().IGSTPercentage() == undefined || parseFloat(_vvm.TransactionVM().IGSTPercentage()) <= 0) {
                    _vvm.TransactionVM().IGSTPercentage(0);
                    _vvm.TransactionVM().CGST(0); _vvm.TransactionVM().CGSTPercentage(9);
                    _vvm.TransactionVM().SGST(0); _vvm.TransactionVM().SGSTPercentage(9);
                }
                else {
                    cIGST = (parseFloat(_vvm.TransactionVM().Amount()) * parseFloat(_vvm.TransactionVM().IGSTPercentage())) / 100;
                }

                _vvm.TransactionVM().IGST(cIGST.toFixed(2));
            }
        }
        else if (event.currentTarget.id == "txt-cgst-amount") {
            if (isNaN(_vvm.TransactionVM().Amount()) || _vvm.TransactionVM().Amount() == "" || _vvm.TransactionVM().Amount() == undefined || parseFloat(_vvm.TransactionVM().Amount()) <= 0) {
                _vvm.TransactionVM().Amount(0);
                _vvm.TransactionVM().TDS(0); _vvm.TransactionVM().TDSPercentage(6);
                _vvm.TransactionVM().CGST(0); _vvm.TransactionVM().CGSTPercentage(9);
                _vvm.TransactionVM().SGST(0); _vvm.TransactionVM().SGSTPercentage(9);
                _vvm.TransactionVM().IGST(0); _vvm.TransactionVM().IGSTPercentage(18);
                
                _vvm.TransactionVM().EPF(0); _vvm.TransactionVM().ESI(0);
                _vvm.TransactionVM().EmployerPercent(0); _vvm.TransactionVM().EmployerCommission(0);
                _vvm.TransactionVM().Compensation(0); _vvm.TransactionVM().Allowance(0);
                _vvm.TransactionVM().PayableAmount(0); _vvm.TransactionVM().GrossAmount(0);
            }
            else {
                if (isNaN(_vvm.TransactionVM().CGST()) || _vvm.TransactionVM().CGST() == "" || _vvm.TransactionVM().CGST() == undefined || parseFloat(_vvm.TransactionVM().CGST()) <= 0) {
                    _vvm.TransactionVM().CGST(0); _vvm.TransactionVM().CGSTPercentage(9);
                }
                else {
                    var cGSTPercentage = 0;
                    if ((isNaN(_vvm.TransactionVM().Amount()) || _vvm.TransactionVM().Amount() == "" || _vvm.TransactionVM().Amount() == undefined || parseFloat(_vvm.TransactionVM().Amount()) <= 0)) {
                        _vvm.TransactionVM().CGSTPercentage(0);
                        _vvm.TransactionVM().CGST(0);
                    }
                    else {
                        cGSTPercentage = ((parseFloat(_vvm.TransactionVM().CGST()) / parseFloat(_vvm.TransactionVM().Amount())) * 100);
                    }

                    _vvm.TransactionVM().CGSTPercentage(cGSTPercentage.toFixed(2));
                }
            }
        }
        else if (event.currentTarget.id == "txt-cgst-percentage") {
            if (isNaN(_vvm.TransactionVM().Amount()) || _vvm.TransactionVM().Amount() == "" || _vvm.TransactionVM().Amount() == undefined || parseFloat(_vvm.TransactionVM().Amount()) <= 0) {
                _vvm.TransactionVM().Amount(0);
                _vvm.TransactionVM().TDS(0); _vvm.TransactionVM().TDSPercentage(6);
                _vvm.TransactionVM().CGST(0); _vvm.TransactionVM().CGSTPercentage(9);
                _vvm.TransactionVM().SGST(0); _vvm.TransactionVM().SGSTPercentage(9);
                _vvm.TransactionVM().IGST(0); _vvm.TransactionVM().IGSTPercentage(18);
                
                _vvm.TransactionVM().EPF(0); _vvm.TransactionVM().ESI(0);
                _vvm.TransactionVM().EmployerPercent(0); _vvm.TransactionVM().EmployerCommission(0);
                _vvm.TransactionVM().Compensation(0); _vvm.TransactionVM().Allowance(0);
                _vvm.TransactionVM().PayableAmount(0); _vvm.TransactionVM().GrossAmount(0);
            }
            else {
                var cGST = 0;
                if (isNaN(_vvm.TransactionVM().CGSTPercentage()) || _vvm.TransactionVM().CGSTPercentage() == "" || _vvm.TransactionVM().CGSTPercentage() == undefined || parseFloat(_vvm.TransactionVM().CGSTPercentage()) <= 0) {
                    _vvm.TransactionVM().CGSTPercentage(0);
                }
                else {
                    cGST = Math.round((parseFloat(_vvm.TransactionVM().Amount()) * parseFloat(_vvm.TransactionVM().CGSTPercentage())) / 100);
                }

                _vvm.TransactionVM().CGST(cGST.toFixed(2));
            }
        }
        else if (event.currentTarget.id == "txt-sgst-amount") {
            if (isNaN(_vvm.TransactionVM().Amount()) || _vvm.TransactionVM().Amount() == "" || _vvm.TransactionVM().Amount() == undefined || parseFloat(_vvm.TransactionVM().Amount()) <= 0) {
                _vvm.TransactionVM().Amount(0);
                _vvm.TransactionVM().TDS(0); _vvm.TransactionVM().TDSPercentage(6);
                _vvm.TransactionVM().CGST(0); _vvm.TransactionVM().CGSTPercentage(9);
                _vvm.TransactionVM().SGST(0); _vvm.TransactionVM().SGSTPercentage(9);
                _vvm.TransactionVM().IGST(0); _vvm.TransactionVM().IGSTPercentage(18);
               
                _vvm.TransactionVM().EPF(0); _vvm.TransactionVM().ESI(0);
                _vvm.TransactionVM().EmployerPercent(0); _vvm.TransactionVM().EmployerCommission(0);
                _vvm.TransactionVM().Compensation(0); _vvm.TransactionVM().Allowance(0);
                _vvm.TransactionVM().PayableAmount(0); _vvm.TransactionVM().GrossAmount(0);
            }
            else {
                if (isNaN(_vvm.TransactionVM().SGST()) || _vvm.TransactionVM().SGST() == "" || _vvm.TransactionVM().SGST() == undefined || parseFloat(_vvm.TransactionVM().SGST()) <= 0) {
                    _vvm.TransactionVM().SGST(0); _vvm.TransactionVM().SGSTPercentage(0);
                }
                else {
                    var sGSTPercentage = 0;
                    sGSTPercentage = ((parseFloat(_vvm.TransactionVM().SGST()) / parseFloat(_vvm.TransactionVM().Amount())) * 100);
                    _vvm.TransactionVM().SGSTPercentage(sGSTPercentage.toFixed(2));
                }
            }
        }
        else if (event.currentTarget.id == "txt-sgst-percentage") {
            if (isNaN(_vvm.TransactionVM().Amount()) || _vvm.TransactionVM().Amount() == "" || _vvm.TransactionVM().Amount() == undefined || parseFloat(_vvm.TransactionVM().Amount()) <= 0) {
                _vvm.TransactionVM().Amount(0);
                _vvm.TransactionVM().TDS(0); _vvm.TransactionVM().TDSPercentage(6);
                _vvm.TransactionVM().CGST(0); _vvm.TransactionVM().CGSTPercentage(9);
                _vvm.TransactionVM().SGST(0); _vvm.TransactionVM().SGSTPercentage(9);
                _vvm.TransactionVM().IGST(0); _vvm.TransactionVM().IGSTPercentage(18);
                _vvm.TransactionVM().EPF(0); _vvm.TransactionVM().ESI(0);
                _vvm.TransactionVM().EmployerPercent(0); _vvm.TransactionVM().EmployerCommission(0);
                _vvm.TransactionVM().Compensation(0); _vvm.TransactionVM().Allowance(0);
                _vvm.TransactionVM().PayableAmount(0); _vvm.TransactionVM().GrossAmount(0);
            }
            else {
                var sGST = 0;
                if (isNaN(_vvm.TransactionVM().SGSTPercentage()) || _vvm.TransactionVM().SGSTPercentage() == "" || _vvm.TransactionVM().SGSTPercentage() == undefined || parseFloat(_vvm.TransactionVM().SGSTPercentage()) <= 0) {
                    _vvm.TransactionVM().SGSTPercentage(0);
                }
                else {
                    sGST = Math.round((parseFloat(_vvm.TransactionVM().Amount()) * parseFloat(_vvm.TransactionVM().SGSTPercentage())) / 100);
                }

                _vvm.TransactionVM().SGST(sGST.toFixed(2));
            }
        }
    };

    self.SaveNetPayable = function (_vvm, e) {
        var _payableAmount = 0;
        var _gross = 0;
        var _compensation = 0;
        var _allowance = 0;
        if (event.currentTarget.id == "txt-taxable-amount") {
            if (isNaN(_vvm.TransactionVM().Amount()) || _vvm.TransactionVM().Amount() == "" || _vvm.TransactionVM().Amount() == undefined || parseFloat(_vvm.TransactionVM().Amount()) <= 0) {
                _vvm.TransactionVM().Amount(0);
                _vvm.TransactionVM().TDS(0); _vvm.TransactionVM().TDSPercentage(6);
                _vvm.TransactionVM().CGST(0); _vvm.TransactionVM().CGSTPercentage(9);
                _vvm.TransactionVM().SGST(0); _vvm.TransactionVM().SGSTPercentage(9);
                _vvm.TransactionVM().IGST(0); _vvm.TransactionVM().IGSTPercentage(18); 
                _vvm.TransactionVM().EPF(0); _vvm.TransactionVM().ESI(0);
                _vvm.TransactionVM().EmployerPercent(0); _vvm.TransactionVM().EmployerCommission(0);
                _vvm.TransactionVM().Compensation(0); _vvm.TransactionVM().Allowance(0);
                _vvm.TransactionVM().PayableAmount(0); _vvm.TransactionVM().GrossAmount(0);
            }
            else {
                var sTDS = Math.round((parseFloat(_vvm.TransactionVM().Amount()) * parseFloat(_vvm.TransactionVM().TDSPercentage())) / 100);
                _vvm.TransactionVM().TDS(sTDS.toFixed(2));

                if (self.VoucherMasterVM().TaxApplicableType() == "IGST") {
                    var iGST = Math.round((parseFloat(_vvm.TransactionVM().Amount()) * parseFloat(_vvm.TransactionVM().IGSTPercentage())) / 100);
                    _vvm.TransactionVM().IGST(iGST.toFixed(2));

                    _vvm.TransactionVM().CGST(0); _vvm.TransactionVM().CGSTPercentage(9);
                    _vvm.TransactionVM().SGST(0); _vvm.TransactionVM().SGSTPercentage(9);
                }
                else {
                    var cGST = Math.round((parseFloat(_vvm.TransactionVM().Amount()) * parseFloat(_vvm.TransactionVM().CGSTPercentage())) / 100);
                    _vvm.TransactionVM().CGST(cGST.toFixed(2));

                    var sGST = Math.round((parseFloat(_vvm.TransactionVM().Amount()) * parseFloat(_vvm.TransactionVM().SGSTPercentage())) / 100);
                    _vvm.TransactionVM().SGST(sGST.toFixed(2));

                    _vvm.TransactionVM().IGST(0); _vvm.TransactionVM().IGSTPercentage(18);
                }
            }
        }
        else if (event.currentTarget.id == "txt-cgst-percentage" || event.currentTarget.id == "txt-cgst-amount" || event.currentTarget.id == "txt-sgst-percentage"
            || event.currentTarget.id == "txt-sgst-amount" || event.currentTarget.id == "txt-igst-percentage" || event.currentTarget.id == "txt-igst-amount") {
            self.CurrentTargetGST(_vvm);
        }
        else if (event.currentTarget.id == "txt-tds-percentage" || event.currentTarget.id == "txt-tds-amount") {
            self.CurrentTargetTDS(_vvm);
        }
        else if (event.currentTarget.id == "txt-compensation" || event.currentTarget.id == "txt-allowance") {
            if (isNaN(_vvm.TransactionVM().Amount()) || _vvm.TransactionVM().Amount() == "" || _vvm.TransactionVM().Amount() == undefined || parseFloat(_vvm.TransactionVM().Amount()) <= 0) {
                _vvm.TransactionVM().Amount(0);
                _vvm.TransactionVM().TDS(0); _vvm.TransactionVM().TDSPercentage(6);
                _vvm.TransactionVM().CGST(0); _vvm.TransactionVM().CGSTPercentage(9);
                _vvm.TransactionVM().SGST(0); _vvm.TransactionVM().SGSTPercentage(9);
                _vvm.TransactionVM().IGST(0); _vvm.TransactionVM().IGSTPercentage(18);
                _vvm.TransactionVM().EPF(0); _vvm.TransactionVM().ESI(0);
                _vvm.TransactionVM().EmployerPercent(0); _vvm.TransactionVM().EmployerCommission(0);
                _vvm.TransactionVM().Compensation(0); _vvm.TransactionVM().Allowance(0);
                _vvm.TransactionVM().PayableAmount(0); _vvm.TransactionVM().GrossAmount(0);
            }
            else {
                if (isNaN(_vvm.TransactionVM().Compensation()) || _vvm.TransactionVM().Compensation() == "" || _vvm.TransactionVM().Compensation() == undefined) {
                    _vvm.TransactionVM().Compensation(0);
                }
                if (isNaN(_vvm.TransactionVM().Allowance()) || _vvm.TransactionVM().Allowance() == "" || _vvm.TransactionVM().Allowance() == undefined) {
                    _vvm.TransactionVM().Allowance(0);
                }

                _compensation = parseFloat(_vvm.TransactionVM().Compensation());
                _allowance = parseFloat(_vvm.TransactionVM().Allowance());
              
                //_payableAmount = parseFloat(_vvm.TransactionVM().Amount()) + parseFloat(_vvm.TransactionVM().CGST()) + parseFloat(_vvm.TransactionVM().SGST()) + parseFloat(_vvm.TransactionVM().IGST()) - parseFloat(_vvm.TransactionVM().TDS()) + parseFloat(_vvm.TransactionVM().Allowance()) - parseFloat(_vvm.TransactionVM().Compensation());
                //_gross = parseFloat(_vvm.TransactionVM().Amount()) + parseFloat(_vvm.TransactionVM().CGST()) + parseFloat(_vvm.TransactionVM().SGST()) + parseFloat(_vvm.TransactionVM().IGST()) + parseFloat(_vvm.TransactionVM().Allowance());
                //_vvm.TransactionVM().PayableAmount(_payableAmount);
                //_vvm.TransactionVM().GrossAmount(_gross);
            } 
        }
         
        if (self.VoucherMasterVM().ProjectOrderTypeId() == 7) {
            var _commision = parseFloat(_vvm.TransactionVM().EPF()) + parseFloat(_vvm.TransactionVM().ESI()) + parseFloat(_vvm.TransactionVM().EmployerCommission());
            _payableAmount = parseFloat(_vvm.TransactionVM().Amount()) + parseFloat(_vvm.TransactionVM().CGST()) + parseFloat(_vvm.TransactionVM().SGST()) + parseFloat(_vvm.TransactionVM().IGST()) + parseFloat(_commision) - parseFloat(_vvm.TransactionVM().TDS()) + parseFloat(_vvm.TransactionVM().Allowance()) - parseFloat(_vvm.TransactionVM().Compensation());
            _gross = parseFloat(_vvm.TransactionVM().Amount()) + parseFloat(_vvm.TransactionVM().CGST()) + parseFloat(_vvm.TransactionVM().SGST()) + parseFloat(_vvm.TransactionVM().IGST()) + parseFloat(_commision) + parseFloat(_vvm.TransactionVM().Allowance());
        }
        else {
            _payableAmount = parseFloat(_vvm.TransactionVM().Amount()) + parseFloat(_vvm.TransactionVM().CGST()) + parseFloat(_vvm.TransactionVM().SGST()) + parseFloat(_vvm.TransactionVM().IGST()) - parseFloat(_vvm.TransactionVM().TDS()) + parseFloat(_vvm.TransactionVM().Allowance()) - parseFloat(_vvm.TransactionVM().Compensation());
            _gross = parseFloat(_vvm.TransactionVM().Amount()) + parseFloat(_vvm.TransactionVM().CGST()) + parseFloat(_vvm.TransactionVM().SGST()) + parseFloat(_vvm.TransactionVM().IGST()) + parseFloat(_vvm.TransactionVM().Allowance());
        }

        _vvm.TransactionVM().PayableAmount(_payableAmount.toFixed(2));
        _vvm.TransactionVM().GrossAmount(_gross.toFixed(2));
    };

    self.EmployerCommissionBlurEvent = function (_vvm, e) {
        if (event.currentTarget.id == "txt-epf" || event.currentTarget.id == "txt-esi") {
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
            else {
                if (isNaN(_vvm.TransactionVM().EPF()) || _vvm.TransactionVM().EPF() == "" || _vvm.TransactionVM().EPF() == undefined || parseFloat(_vvm.TransactionVM().EPF()) <= 0) {
                    _vvm.TransactionVM().EPF(0);
                }
                if (isNaN(_vvm.TransactionVM().ESI()) || _vvm.TransactionVM().ESI() == "" || _vvm.TransactionVM().ESI() == undefined || parseFloat(_vvm.TransactionVM().ESI()) <= 0) {
                    _vvm.TransactionVM().ESI(0);
                }
            }
        }
        else if (event.currentTarget.id == "txt-commission-rate") {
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
            else {
                if (isNaN(_vvm.TransactionVM().EmployerPercent()) || _vvm.TransactionVM().EmployerPercent() == "" || _vvm.TransactionVM().EmployerPercent() == undefined || parseFloat(_vvm.TransactionVM().EmployerPercent()) <= 0) {
                    _vvm.TransactionVM().EmployerPercent(0);
                    _vvm.TransactionVM().EmployerCommission(0);
                }

                var _commission = Math.round((parseFloat(_vvm.TransactionVM().Amount()) * parseFloat(_vvm.TransactionVM().EmployerPercent())) / 100);
                _vvm.TransactionVM().EmployerCommission(_commission.toFixed(2));

            }
        }
        else if (event.currentTarget.id == "txt-employer-commission") {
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
            else {
                if (isNaN(_vvm.TransactionVM().EmployerCommission()) || _vvm.TransactionVM().EmployerCommission() == "" || _vvm.TransactionVM().EmployerCommission() == undefined || parseFloat(_vvm.TransactionVM().EmployerCommission()) <= 0) {
                    _vvm.TransactionVM().EmployerPercent(0);
                    _vvm.TransactionVM().EmployerCommission(0);
                }

                var _commissionRate = ((parseFloat(_vvm.TransactionVM().EmployerCommission()) / parseFloat(_vvm.TransactionVM().Amount())) * 100);
                _vvm.TransactionVM().EmployerPercent(_commissionRate.toFixed(2));
            }
        }

        var _commision = parseFloat(_vvm.TransactionVM().EPF()) + parseFloat(_vvm.TransactionVM().ESI()) + parseFloat(_vvm.TransactionVM().EmployerCommission());
        var _payable = parseFloat(_vvm.TransactionVM().Amount()) + parseFloat(_vvm.TransactionVM().CGST()) + parseFloat(_vvm.TransactionVM().SGST()) + parseFloat(_vvm.TransactionVM().IGST()) + parseFloat(_commision) - parseFloat(_vvm.TransactionVM().TDS());
        var _gross = parseFloat(_vvm.TransactionVM().Amount()) + parseFloat(_vvm.TransactionVM().CGST()) + parseFloat(_vvm.TransactionVM().SGST()) + parseFloat(_vvm.TransactionVM().IGST()) + parseFloat(_commision);
        _vvm.TransactionVM().PayableAmount(_payable.toFixed(2));
        _vvm.TransactionVM().GrossAmount(_gross.toFixed(2));
    };

    self.VoucherMasterTotalAmount = ko.computed(function () {
        var _TaxableAmount = parseFloat(0);
        var _GST = parseFloat(0);
        var _TDS = parseFloat(0);
        var _GrossAmount = parseFloat(0);
        var _Deduction = parseFloat(0);
        var _NetAmount = parseFloat(0);
        var _CompensationCess = parseFloat(0);
        var _Allowance = parseFloat(0);
        var _vdlist = self.VoucherDetailsList();
        var _DeductionList = self.VoucherDeductionList();

        if (!isNaN(self.TransactionVM().Amount()) && _vvm.TransactionVM().Amount() != "" && _vvm.TransactionVM().Amount() != undefined && parseFloat(_vvm.TransactionVM().Amount()) > 0) {
            _NetAmount += parseFloat(self.TransactionVM().Amount());
            _TaxableAmount += parseFloat(self.TransactionVM().Amount());
        }
        if (self.TransactionVM().CGST() != null && self.TransactionVM().CGST() != undefined && self.TransactionVM().CGST() != '') {
            if (!isNaN(self.TransactionVM().CGST())) {
                _NetAmount += parseFloat(self.TransactionVM().CGST());
                _GST += parseFloat(self.TransactionVM().CGST());
            }
        }
        if (self.TransactionVM().SGST() != null && self.TransactionVM().SGST() != undefined && self.TransactionVM().SGST() != '') {
            if (!isNaN(self.TransactionVM().SGST())) {
                _NetAmount += parseFloat(self.TransactionVM().SGST());
                _GST += parseFloat(self.TransactionVM().SGST());
            }
        }
        if (self.TransactionVM().IGST() != null && self.TransactionVM().IGST() != undefined && self.TransactionVM().IGST() != '') {
            if (!isNaN(self.TransactionVM().IGST())) {
                _NetAmount += parseFloat(self.TransactionVM().IGST());
                _GST += parseFloat(self.TransactionVM().IGST());
            }
        }
        if (self.TransactionVM().TDS() != null && self.TransactionVM().TDS() != undefined && self.TransactionVM().TDS() != '') {
            if (!isNaN(self.TransactionVM().TDS())) {
                _NetAmount -= parseFloat(self.TransactionVM().TDS());
                _TDS += parseFloat(self.TransactionVM().TDS());
            }
        }
        

        if (self.TransactionVM().Compensation() != null && self.TransactionVM().Compensation() != undefined && self.TransactionVM().Compensation() != '' && !isNaN(self.TransactionVM().Compensation())) {
            _NetAmount -= parseFloat(self.TransactionVM().Compensation());  
            _CompensationCess = parseFloat(self.TransactionVM().Compensation()); 
        }

        if (self.TransactionVM().Allowance() != null && self.TransactionVM().Allowance() != undefined && self.TransactionVM().Allowance() != '' && !isNaN(self.TransactionVM().Allowance())) {
            _NetAmount += parseFloat(self.TransactionVM().Allowance());
            _Allowance = parseFloat(self.TransactionVM().Allowance());
        }

        if (_DeductionList != null) {
            for (var i = 0; i < _DeductionList.length; i++) {
                if (!isNaN(_DeductionList[i].DeductionAmount())) {
                    _NetAmount -= parseFloat(_DeductionList[i].DeductionAmount());
                    _Deduction += parseFloat(_DeductionList[i].DeductionAmount());
                }
            }
        }

        if (self.VoucherMasterVM().ProjectOrderTypeId() == 7) {
            var _commission = parseFloat(self.TransactionVM().EPF()) + parseFloat(self.TransactionVM().ESI()) + parseFloat(self.TransactionVM().EmployerCommission());
            _GrossAmount = _TaxableAmount + _GST + parseFloat(_commission) + parseFloat(_Allowance);
            _NetAmount = _NetAmount + parseFloat(_commission);
            _GrossAmount = parseFloat(_GrossAmount).toFixed(2);
            _NetAmount = parseFloat(_NetAmount).toFixed(2);
        }
        else {
            _GrossAmount = _TaxableAmount + _GST + parseFloat(_Allowance);
            _NetAmount = parseFloat(_NetAmount).toFixed(2);
        }
        // + parseFloat(_Allowance) - parseFloat(_CompensationCess)

        self.TransactionVM().PayableAmount(_NetAmount);
        self.TransactionVM().GrossAmount(_GrossAmount);

        self.VoucherMasterVM().GrossAmount(_GrossAmount);
        self.VoucherMasterVM().Amount(_TaxableAmount);
        self.VoucherMasterVM().NetPayable(_NetAmount);
        self.VoucherMasterVM().TDSTotal(_TDS);
        self.VoucherMasterVM().TotalGST(_GST);
        self.VoucherMasterVM().OtherDeductionTotal(_Deduction);

        return false;
    });

    self.SaveData = function () {
        if ($("#ExpenseVoucher").validationEngine('validate', { validateNonVisibleFields: false })) {
            var isSave = 0;
            if (self.VoucherDetailsList().length > 0) {
                //var url = '/Payment/CreateExpenseVoucherII';
                var url = '/Payment/SaveExpenseVoucher';
                if (self.VoucherMasterVM().VoucherCode() != undefined && self.VoucherMasterVM().VoucherCode() != null && self.VoucherMasterVM().VoucherCode() != "") {

                    if (new Date((self.VoucherMasterVM().VoucherDate())) == 'Invalid Date' && self.VoucherMasterVM().VoucherDate() != null) {
                        self.VoucherMasterVM().VoucherDate(new Date(parseInt(self.VoucherMasterVM().VoucherDate().replace(/(^.*\()|([+-].*$)/g, ''))));
                    }

                    //var amount = 0; var NetPayableamount = 0;
                    $.each(self.VoucherDetailsList(), function (index, val) {
                        if (new Date(val.CreatedOn()) == 'Invalid Date' && val.CreatedOn() != null) {
                            val.CreatedOn(new Date(parseInt(val.CreatedOn().replace(/(^.*\()|([+-].*$)/g, ''))));
                        }
                    })

                    $.each(self.VoucherWorkCodeList(), function (index, val) {
                        if (val.CreatedOn() != undefined) {
                            if (new Date(val.CreatedOn()) == 'Invalid Date' && val.CreatedOn() != null) {
                                val.CreatedOn(new Date(parseInt(val.CreatedOn().replace(/(^.*\()|([+-].*$)/g, ''))));
                            }
                        }
                    })
                }

                //if (new Date((self.VoucherMasterVM().VoucherDate())) == 'Invalid Date' && self.VoucherMasterVM().VoucherDate() != null) {
                //    self.VoucherMasterVM().VoucherDate(new Date(parseInt(self.VoucherMasterVM().VoucherDate().replace(/(^.*\()|([+-].*$)/g, ''))));
                //}

                var _GrossAmount = 0;
                var isValidate = 1;
                $.each(self.VoucherDetailsList(), function (index, val) {
                    if (parseInt(val.Amount()) <= 0 || parseInt(val.PayableAmount()) <= 0) {
                        Common.DisplayError("Net Payable Amount and Base Amount should be greater than zero.");
                        isValidate = 0;
                        return false;
                    }
                    else {
                        var cgstv = (val.CGST() != "" && val.CGST() != undefined) ? val.CGST() : 0;
                        var sgstv = (val.SGST() != "" && val.SGST() != undefined) ? val.SGST() : 0;
                        var igstv = (val.IGST() != "" && val.IGST() != undefined) ? val.IGST() : 0;
                        var epf = (val.EPF() != "" && val.EPF() != undefined) ? val.EPF() : 0;
                        var esi = (val.ESI() != "" && val.ESI() != undefined) ? val.ESI() : 0;
                        //var rate = (val.EmployerPercent() != "" && val.EmployerPercent() != undefined) ? val.EmployerPercent() : 0;
                        var commission = (val.EmployerCommission() != "" && val.EmployerCommission() != undefined) ? val.EmployerCommission() : 0;
                        if (self.VoucherMasterVM().ProjectOrderTypeId() == 7) {
                            //val.EPF(parseInt(epf));
                            //val.ESI(parseInt(esi));
                            //val.EmployerPercent(parseFloat(rate).toFixed(2));
                            //val.EmployerCommission(parseInt(commission));
                            var _empcomsn = parseFloat(epf).toFixed(2) + parseFloat(esi).toFixed(2) + parseFloat(commission).toFixed(2);
                            var _valgross = parseFloat(val.Amount()) + parseFloat(cgstv) + parseFloat(sgstv) + parseFloat(igstv) + parseFloat(_empcomsn);
                            val.GrossAmount(parseFloat(_valgross).toFixed(2));
                        }
                        else {
                            val.GrossAmount(parseInt(val.Amount()) + parseInt(cgstv) + parseInt(sgstv) + parseInt(igstv));
                        }
                    }
                });

                _GrossAmount = self.VoucherMasterVM().GrossAmount();
                if (self.WorkCodeRadioButton() == "1") {
                    var _WCBudgetBalance = 0;
                    _WCBudgetBalance = _vvm.VoucherWorkCodeList()[0].Balance();

                    if (parseFloat(_WCBudgetBalance) < parseFloat(_GrossAmount)) {
                        Common.DisplayError("Gross Amount shouldn't greater than Balance Amount.");
                        isValidate = 0;
                        return false;
                    }
                    _vvm.VoucherWorkCodeList()[0].ExpenseAmount(_vvm.VoucherMasterVM().NetPayable());
                }

                if (isValidate == 1) {
                    self.VoucherMasterVM().IsActive(true);

                    self.VoucherMasterVM().IsApproved(parseInt(sent_for_approval));

                    if (_vvm.WorkCodeRadioButton() == "2") {
                        self.VoucherMasterVM().IsWorkCode(false);
                        //self.VoucherWorkCodeList(null);
                        self.RefundVM().Description(self.VoucherMasterVM().Description());
                    }
                    else {
                        self.VoucherMasterVM().IsWorkCode(true);
                    }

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
                        ExpenseVoucherDetailList: self.VoucherDetailsList,
                        ExpenseVoucherOrderDetailList: self.VoucherOrderDetailList,
                        ExpenseVoucherWorkCodeList: self.VoucherWorkCodeList,
                        ExpenseVoucherDeductionList: self.VoucherDeductionList,
                        ExpenseVoucherRefundDetailList: self.VoucherRefundList
                    });
                    Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveVoucherSuccessResponse);
                }
            }
            else
                Common.DisplayError("Add an Expense First.");
        }
        else {
            $("#ExpenseVoucher").validationEngine({});
        }
    };

    self.SaveVoucherSuccessResponse = function (response) {
        if (response.ExpenseVoucherMasterVM != null) {
            alertify.alert('Expense Voucher', 'Expense Voucher Number:' + response.ExpenseVoucherMasterVM.VoucherNumber, function () { window.location.reload(true); });
        }
        else {
            alertify.error("Network Error, try again later");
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
            })
            self.VoucherMasterVM().Amount(amount);
            self.VoucherMasterVM().IsActive(true);

            var dataToPost = ko.toJSON({
                ExpenseVoucherMasterVM: self.VoucherMasterVM,
                ExpenseVoucherDetailsVM: self.VoucherDetailsList,
                ExpenseVoucherWorkDetailsRelationVM: self.VoucherWorkCodeList,
                ExpenseDeductionVM: self.VoucherDeductionList,
                ContractBondVM: self.ProjectVM
            });

            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', ExpenseVoucherActionResponse);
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