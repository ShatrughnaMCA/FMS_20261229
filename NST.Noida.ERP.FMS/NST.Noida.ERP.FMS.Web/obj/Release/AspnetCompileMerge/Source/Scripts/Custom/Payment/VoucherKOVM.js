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
}

var VoucherDetailsPrototype = function () {
    var self = this;
    self.ID = ko.observable();
    self.VoucherCode = ko.observable();
    self.ServiceCode = ko.observable();
    self.AccountHeadCode = ko.observable();
    self.CreatedOn = ko.observable();

    self.AccountCode = ko.observable();
    self.LedgerName = ko.observable();

    self.Amount = ko.observable();
    self.CGST = ko.observable();
    self.SGST = ko.observable();
    self.IGST = ko.observable();

    self.CGSTPercentage = ko.observable(9);
    self.SGSTPercentage = ko.observable(9);
    self.IGSTPercentage = ko.observable(18);

    self.TDSPercentage = ko.observable(6);
    self.ITSectionName = ko.observable();
    self.ITSection = ko.observable(1);
    self.TDS = ko.observable();
    self.EPF = ko.observable();
    self.ESI = ko.observable();
    self.EmployerPercent = ko.observable();
    self.EmployerCommission = ko.observable();

    self.PayableAmount = ko.observable();
    self.Description = ko.observable();
    self.IsActive = ko.observable(true);
    self.IsDeleted = ko.observable(false);
    self.Is_Visible = ko.observable(true);

    self.GrossAmount = ko.observable();
}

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
}

var DeductionPrototype = function () {
    var self = this;
    self.DeductionMasterId = ko.observable();
    self.DeductionId = ko.observable();
    self.DeductionName = ko.observable();
    self.Reason = ko.observable();
    self.DeductionAmount = ko.observable();
    self.ExpenseVoucherId = ko.observable();
    self.Is_Visible = ko.observable(true);
}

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
}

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
}

var ExpenseVoucherVVM = function () {
    var self = this;
    self.VoucherMasterVM = ko.observable(new VoucherMasterPrototype());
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

    self.EPF = ko.observable();
    self.ESI = ko.observable();
    self.EmployerPercent = ko.observable(2.5);
    self.EmployerCommission = ko.observable(0);
    self.ExpDetailGrossAmount = ko.observable();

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

        self.HideShowGridColumns();
    }

    self.InitializeEditExpVoucherPage = function (vcode) {
        if (vcode != undefined && vcode != null && vcode != "" && vcode > 0) {
            self.ActivePage("VIEWVOUCHER");
            self.IsApprover(true);
            self.BindExpenseVoucherDetailByVoucherCode(vcode);
        }
        self.HideShowGridColumns();
    }

    self.BindCurrentFinancialYear = function () {
        $.get("/Common/GetFinanialYearListAsDataSource", function (data, status) {
            var currentFY = data.Data.find(x => x.IsCurrentFinancialYear == true).FYYearCode;
            var fyIndex = data.Data.findIndex(x => x.IsCurrentFinancialYear == true);
            self.VoucherMasterVM().FYCode(currentFY);
        });
    }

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
    }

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
    }

    self.InvoiceDropDownListChangeEvent = function (e) {
        var id = e.sender._cascadedValue;
        if (id != "" && id != undefined && id != null) {
            var _invoiceType = self.VoucherMasterVM().ProjectOrderTypeId() == 1 ? "PROJECT" : "OTHER";
            Common.Ajax('GET', '/Payment/GetInvoiceDetailInfoByInvoiceCode', { InvoiceId: id, InvoiceType: _invoiceType }, 'json', InvoiceDetailISuccessResponse);
            function InvoiceDetailISuccessResponse(response) {
                ko.mapping.fromJS(response.ExpenseVoucherMasterVM, {}, self.VoucherMasterVM);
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
                if (response.ExpenseVoucherMasterVM.ProjectOrderTypeId == 7) {
                    self.EPF(response.ExpenseVoucherDetailList[0].EPF);
                    self.ESI(response.ExpenseVoucherDetailList[0].ESI);
                    self.EmployerPercent(response.ExpenseVoucherDetailList[0].EmployerPercent);
                    self.EmployerCommission(response.ExpenseVoucherDetailList[0].EmployerCommission);
                }
            }
        }
        else {
            self.ClearInputFields();
        }
    }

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
    }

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
    }

    self.WorkCodeRadioButton.subscribe(function (data) {
        if (data == "2") {
            self.BindAccountDropDownList("0");
        }
        else {
            self.BindAccountDropDownList(self.VoucherWorkCodeList()[0].WorkCode());
        }
    })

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
            Common.Ajax('GET', '/Payment/GetAccountCodeDropDown', { WorkCodeId: workcodeId }, 'json', BindingAccountCodeSuccessResponse);
            function BindingAccountCodeSuccessResponse(response) {
                if (response != null) {
                    self.AccountDropDownList.removeAll();
                    ko.mapping.fromJS(response, {}, self.AccountDropDownList);

                    if (self.VoucherDetailsList().length == 0) {
                        self.VoucherDetailsList.push(new VoucherDetailsPrototype());
                    }
                }
            }
        }
        else {
            self.AccountDropDownList.removeAll();
        }
    }

    self.AccountCodeChangeEvent = function (obj, event) {
        obj.AccountHeadCode.subscribe(function (item) {
            var count = 0;
            $.each(self.VoucherDetailsList(), function (index, val) {
                var Codeval = 0;
                if (isNaN(val.AccountHeadCode))
                    Codeval = val.AccountHeadCode();
                else
                    Codeval = val.AccountHeadCode;
                if (parseInt(Codeval) == parseInt(item)) {
                    ++count;
                }
                if (count > 1) {
                    Common.DisplayError('Duplicate Account Code cannot be selected.');
                    obj.AccountHeadCode('');
                    self.VoucherDetailsList.remove(val);
                    return false;
                }
            });
        });
    }

    self.BindTDSDropDownList = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/Payment/GetTaxDeductionCodeAsDataSource',
            success: function (response) {
                ko.mapping.fromJS(response.Data, {}, self.TDSDropDownList);
            }
        });
    }
    self.TDSDropDownListChangeEvent = function (obj, value) {
        obj.ITSection.subscribe(function (item) {
            $.each(self.TDSDropDownList(), function (index, val) {
                if (val.Id() == item) {
                    obj.TDSPercentage(val.TDSRate());
                    var amount = 0;
                    /// TDS Rate
                    if (self.VoucherMasterVM().TaxApplicableType() == "IGST") {
                        if (!isNaN(obj.PayableAmount()) && obj.PayableAmount() != "" && obj.PayableAmount() != undefined && parseFloat(obj.PayableAmount()) > 0) {
                            amount = parseFloat(obj.PayableAmount()) / (1 + (parseFloat(obj.IGSTPercentage()) / 100));
                        }
                    }
                    else {
                        if (!isNaN(obj.PayableAmount()) && obj.PayableAmount() != "" && obj.PayableAmount() != undefined && parseFloat(obj.PayableAmount()) > 0) {
                            amount = parseFloat(obj.PayableAmount()) / (1 + (parseFloat(obj.CGSTPercentage()) / 100) + (parseFloat(obj.SGSTPercentage()) / 100) + (parseFloat(obj.TDSPercentage()) / 100));
                        }
                    }


                    if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)
                        && (isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)
                    ) {
                        obj.Amount(0); obj.TDS(0); obj.TDSPercentage(6);
                        obj.CGST(0); obj.CGSTPercentage(9);
                        obj.SGST(0); obj.SGSTPercentage(9); obj.PayableAmount(0);
                    }
                    else {
                        var sTDS = 0;
                        if (isNaN(obj.TDSPercentage()) || obj.TDSPercentage() == "" || obj.TDSPercentage() == undefined || parseFloat(obj.TDSPercentage()) <= 0) {
                            obj.TDSPercentage(0);
                        }
                        else {
                            if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)) {
                                if ((isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)) {
                                    sTDS = 0;
                                }
                                else {
                                    sTDS = (parseFloat(amount) * parseFloat(obj.TDSPercentage())) / 100;
                                }
                            }
                            else {
                                sTDS = (parseFloat(obj.Amount()) * parseFloat(obj.TDSPercentage())) / 100;
                            }
                        }

                        obj.TDS(sTDS.toFixed(2));
                    }

                    if (self.VoucherMasterVM().TaxApplicableType() == "IGST") {
                        var CalculatedAmount = parseFloat(obj.Amount()) + parseFloat(obj.IGST()) - parseFloat(obj.TDS());
                        obj.PayableAmount(CalculatedAmount.toFixed(2));
                    }
                    else {
                        var CalculatedAmount = parseFloat(obj.Amount()) + parseFloat(obj.CGST()) + parseFloat(obj.SGST()) - parseFloat(obj.TDS());
                        obj.PayableAmount(CalculatedAmount.toFixed(2));
                    }
                    /// TDS RAte

                    return false;
                }
            });
        });
    }

    //self.VoucherMasterVM().TaxApplicableType.subscribe(function (item) {
    //    alert("TaxApplicableType: " + item);
    //    self.HideShowGridColumns(item);
    //});

    self.GSTTypeRadioButton.subscribe(function (item) {
        //alert("TaxApplicableType: " + item);
        self.VoucherMasterVM().TaxApplicableType(item);
        self.HideShowGridColumns(item);
    });

    self.HideShowGridColumns = function (taxtype) {
        var _TaxApplicableType = (taxtype == undefined || taxtype == null || taxtype == "") ? "SGST" : taxtype;
        if (_TaxApplicableType == "IGST") {
            $("#ExpenseGrid").data("kendoGrid").hideColumn(4);
            $("#ExpenseGrid").data("kendoGrid").hideColumn(5);
            $("#ExpenseGrid").data("kendoGrid").showColumn(3);
        }
        else {
            $("#ExpenseGrid").data("kendoGrid").hideColumn(3);

            $("#ExpenseGrid").data("kendoGrid").showColumn(4);
            $("#ExpenseGrid").data("kendoGrid").showColumn(5);
        }
    }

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
    }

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
    }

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

        self.EPF(0);
        self.ESI(0);
        self.EmployerPercent(0);
        self.EmployerCommission(0);
        self.ExpDetailGrossAmount(0);
    }

    self.CurrentTargetTDS = function (obj) {
        //self.VoucherMasterVM().ProjectOrderTypeId() == 7 => Labour Payment
        if (event.currentTarget.id == "txtTDSAmount") {
            if (isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0) {
                obj.Amount(0);
                obj.TDS(0); obj.TDSPercentage(6);
                obj.CGST(0); obj.CGSTPercentage(9);
                obj.SGST(0); obj.SGSTPercentage(9);
                obj.IGST(0); obj.IGSTPercentage(18);
                obj.PayableAmount(0);
                self.EPF(0); self.ESI(0); self.EmployerPercent(0); self.EmployerCommission(0);
            }
            else {
                if (isNaN(obj.TDS()) || obj.TDS() == "" || obj.TDS() == undefined || parseFloat(obj.TDS()) <= 0) {
                    obj.TDS(0); obj.TDSPercentage(0);
                }
                else {
                    var sTDSPercentage = 0;
                    if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)) {
                        obj.TDS(0); obj.TDSPercentage(0);
                    }
                    else {
                        if (self.VoucherMasterVM().ProjectOrderTypeId() == 7) {
                            sTDSPercentage = ((parseFloat(obj.TDS()) / (parseFloat(obj.Amount()) + parseFloat(self.EmployerCommission()))) * 100);
                        }
                        else {
                            sTDSPercentage = ((parseFloat(obj.TDS()) / parseFloat(obj.Amount())) * 100);
                        }

                    }

                    obj.TDSPercentage(sTDSPercentage.toFixed(2));
                }
            }
        }
        else if (event.currentTarget.id == "txtTDSPercentage") {
            if (isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0) {
                obj.Amount(0);
                obj.TDS(0); obj.TDSPercentage(6);
                obj.CGST(0); obj.CGSTPercentage(9);
                obj.SGST(0); obj.SGSTPercentage(9);
                obj.IGST(0); obj.IGSTPercentage(18);
                obj.PayableAmount(0);
                self.EPF(0); self.ESI(0); self.EmployerPercent(0); self.EmployerCommission(0);
            }
            else {
                var sTDS = 0;
                if (isNaN(obj.TDSPercentage()) || obj.TDSPercentage() == "" || obj.TDSPercentage() == undefined || parseFloat(obj.TDSPercentage()) <= 0) {
                    obj.TDSPercentage(0);
                    obj.TDS(0);
                }
                else {
                    if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)) {
                        obj.TDSPercentage(0);
                        obj.TDS(0);
                    }
                    else {
                        if (self.self.VoucherMasterVM().ProjectOrderTypeId() == 7) {
                            sTDS = Math.round(((parseFloat(obj.Amount()) + parseFloat(self.EmployerCommission())) * parseFloat(obj.TDSPercentage())) / 100);
                        }
                        else {
                            sTDS = Math.round((parseFloat(obj.Amount()) * parseFloat(obj.TDSPercentage())) / 100);
                        }
                    }
                }

                obj.TDS(sTDS.toFixed(2));
            }
        }
    }

    self.CurrentTargetGST = function (obj) {
        if (event.currentTarget.id == "txtIGSTAmount") {
            if (isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0) {
                obj.Amount(0);
                obj.TDS(0); obj.TDSPercentage(6);
                obj.CGST(0); obj.CGSTPercentage(9);
                obj.SGST(0); obj.SGSTPercentage(9);
                obj.IGST(0); obj.IGSTPercentage(18);
                obj.PayableAmount(0);
                self.EPF(0); self.ESI(0); self.EmployerPercent(0); self.EmployerCommission(0);
            }
            else {
                if (isNaN(obj.IGST()) || obj.IGST() == "" || obj.IGST() == undefined || parseFloat(obj.IGST()) <= 0) {
                    obj.IGST(0); obj.IGSTPercentage(18);
                }
                else {
                    var cIGSTPercentage = 0;
                    if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)) {
                        obj.IGST(0); obj.IGSTPercentage(18);
                    }
                    else {
                        cIGSTPercentage = ((parseFloat(obj.IGST()) / parseFloat(obj.Amount())) * 100);
                    }
                    obj.IGSTPercentage(cIGSTPercentage.toFixed(2));
                }
            }
        }
        else if (event.currentTarget.id == "txtIGSTPercentage") {
            if (isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0) {
                obj.Amount(0);
                obj.TDS(0); obj.TDSPercentage(6);
                obj.CGST(0); obj.CGSTPercentage(9);
                obj.SGST(0); obj.SGSTPercentage(9);
                obj.IGST(0); obj.IGSTPercentage(18);
                obj.PayableAmount(0);
                self.EPF(0); self.ESI(0); self.EmployerPercent(0); self.EmployerCommission(0);
            }
            else {
                var cIGST = 0;
                if (isNaN(obj.IGSTPercentage()) || obj.IGSTPercentage() == "" || obj.IGSTPercentage() == undefined || parseFloat(obj.IGSTPercentage()) <= 0) {
                    obj.IGSTPercentage(0);
                }
                else {
                    if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)) {
                        obj.IGST(0);
                        obj.IGSTPercentage(0);
                    }
                    else {
                        cIGST = (parseFloat(obj.Amount()) * parseFloat(obj.IGSTPercentage())) / 100;
                    }
                }

                obj.IGST(cIGST.toFixed(2));
            }
        }
        else if (event.currentTarget.id == "txtCGSTAmount") {
            if (isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0) {
                obj.Amount(0);
                obj.TDS(0); obj.TDSPercentage(6);
                obj.CGST(0); obj.CGSTPercentage(9);
                obj.SGST(0); obj.SGSTPercentage(9);
                obj.IGST(0); obj.IGSTPercentage(18);
                obj.PayableAmount(0);
                self.EPF(0); self.ESI(0); self.EmployerPercent(0); self.EmployerCommission(0);
            }
            else {
                if (isNaN(obj.CGST()) || obj.CGST() == "" || obj.CGST() == undefined || parseFloat(obj.CGST()) <= 0) {
                    obj.CGST(0); obj.CGSTPercentage(9);
                }
                else {
                    var cGSTPercentage = 0;
                    if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)) {
                        obj.CGSTPercentage(0);
                        obj.CGST(0);
                    }
                    else {
                        cGSTPercentage = ((parseFloat(obj.CGST()) / parseFloat(obj.Amount())) * 100);
                    }

                    obj.CGSTPercentage(cGSTPercentage.toFixed(2));
                }
            }
        }
        else if (event.currentTarget.id == "txtCGSTPercentage") {
            if (isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0) {
                obj.Amount(0);
                obj.TDS(0); obj.TDSPercentage(6);
                obj.CGST(0); obj.CGSTPercentage(9);
                obj.SGST(0); obj.SGSTPercentage(9);
                obj.IGST(0); obj.IGSTPercentage(18);
                obj.PayableAmount(0);
                self.EPF(0); self.ESI(0); self.EmployerPercent(0); self.EmployerCommission(0);
            }
            else {
                var cGST = 0;
                if (isNaN(obj.CGSTPercentage()) || obj.CGSTPercentage() == "" || obj.CGSTPercentage() == undefined || parseFloat(obj.CGSTPercentage()) <= 0) {
                    obj.CGSTPercentage(0);
                }
                else {
                    if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)) {
                        obj.CGST(0);
                        obj.CGSTPercentage(0);
                    }
                    else {
                        cGST = Math.round((parseFloat(obj.Amount()) * parseFloat(obj.CGSTPercentage())) / 100);
                    }
                }

                obj.CGST(cGST.toFixed(2));
            }
        }
        else if (event.currentTarget.id == "txtSGSTAmount") {
            if (isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0) {
                obj.Amount(0);
                obj.TDS(0); obj.TDSPercentage(6);
                obj.CGST(0); obj.CGSTPercentage(9);
                obj.SGST(0); obj.SGSTPercentage(9);
                obj.IGST(0); obj.IGSTPercentage(18);
                obj.PayableAmount(0);
                self.EPF(0); self.ESI(0); self.EmployerPercent(0); self.EmployerCommission(0);
            }
            else {
                if (isNaN(obj.SGST()) || obj.SGST() == "" || obj.SGST() == undefined || parseFloat(obj.SGST()) <= 0) {
                    obj.SGST(0); obj.SGSTPercentage(0);
                }
                else {
                    var sGSTPercentage = 0;
                    if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)) {
                        obj.SGST(0); obj.SGSTPercentage(9);
                    }
                    else {
                        sGSTPercentage = ((parseFloat(obj.SGST()) / parseFloat(obj.Amount())) * 100);
                    }

                    obj.SGSTPercentage(sGSTPercentage.toFixed(2));
                }
            }
        }
        else if (event.currentTarget.id == "txtSGSTPercentage") {
            if (isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0) {
                obj.Amount(0);
                obj.TDS(0); obj.TDSPercentage(6);
                obj.CGST(0); obj.CGSTPercentage(9);
                obj.SGST(0); obj.SGSTPercentage(9);
                obj.IGST(0); obj.IGSTPercentage(18);
                obj.PayableAmount(0);
                self.EPF(0); self.ESI(0); self.EmployerPercent(0); self.EmployerCommission(0);
            }
            else {
                var sGST = 0;
                if (isNaN(obj.SGSTPercentage()) || obj.SGSTPercentage() == "" || obj.SGSTPercentage() == undefined || parseFloat(obj.SGSTPercentage()) <= 0) {
                    obj.SGSTPercentage(0);
                }
                else {
                    if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)) {
                        obj.SGST(0); obj.SGSTPercentage(9);
                    }
                    else {
                        sGST = Math.round((parseFloat(obj.Amount()) * parseFloat(obj.SGSTPercentage())) / 100);
                    }
                }

                obj.SGST(sGST.toFixed(2));
            }
        }
    }

    self.SaveNetPayable = function (obj, e) {
        if (event.currentTarget.id == "txtAmount") {
            if (isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0) {
                obj.Amount(0);
                obj.TDS(0); obj.TDSPercentage(6);
                obj.CGST(0); obj.CGSTPercentage(9);
                obj.SGST(0); obj.SGSTPercentage(9);
                obj.IGST(0); obj.IGSTPercentage(18);
                obj.PayableAmount(0);
            }
            else {
                var sTDS = Math.round((parseFloat(obj.Amount()) * parseFloat(obj.TDSPercentage())) / 100);
                obj.TDS(sTDS.toFixed(2));

                if (self.VoucherMasterVM().TaxApplicableType() == "IGST") {
                    var iGST = Math.round((parseFloat(obj.Amount()) * parseFloat(obj.IGSTPercentage())) / 100);
                    obj.IGST(iGST.toFixed(2));

                    obj.CGST(0); obj.CGSTPercentage(9);
                    obj.SGST(0); obj.SGSTPercentage(9);
                }
                else {
                    var cGST = Math.round((parseFloat(obj.Amount()) * parseFloat(obj.CGSTPercentage())) / 100);
                    obj.CGST(cGST.toFixed(2));

                    var sGST = Math.round((parseFloat(obj.Amount()) * parseFloat(obj.SGSTPercentage())) / 100);
                    obj.SGST(sGST.toFixed(2));

                    obj.IGST(0); obj.IGSTPercentage(18);
                }
            }
        }
        else if (event.currentTarget.id == "txtCGSTAmount" || event.currentTarget.id == "txtCGSTPercentage" || event.currentTarget.id == "txtSGSTAmount"
            || event.currentTarget.id == "txtSGSTPercentage" || event.currentTarget.id == "txtIGSTAmount" || event.currentTarget.id == "txtIGSTPercentage") {
            self.CurrentTargetGST(obj);
        }
        else if (event.currentTarget.id == "txtTDSAmount" || event.currentTarget.id == "txtTDSPercentage") {
            self.CurrentTargetTDS(obj);
        }


        var _payableAmount = 0;
        var _gross = 0;
        if (self.VoucherMasterVM().ProjectOrderTypeId() == 7) {
            var _commision = parseFloat(self.EPF()) + parseFloat(self.ESI()) + parseFloat(self.EmployerCommission());
            _payableAmount = parseFloat(obj.Amount()) + parseFloat(obj.CGST()) + parseFloat(obj.SGST()) + parseFloat(obj.IGST()) + parseFloat(_commision) - parseFloat(obj.TDS());
            _gross = parseFloat(obj.Amount()) + parseFloat(obj.CGST()) + parseFloat(obj.SGST()) + parseFloat(obj.IGST()) + parseFloat(_commision);
        }
        else {
            _payableAmount = parseFloat(obj.Amount()) + parseFloat(obj.CGST()) + parseFloat(obj.SGST()) + parseFloat(obj.IGST()) - parseFloat(obj.TDS());
            _gross = parseFloat(obj.Amount()) + parseFloat(obj.CGST()) + parseFloat(obj.SGST()) + parseFloat(obj.IGST());
        }

        obj.PayableAmount(_payableAmount.toFixed(2));
        self.ExpDetailGrossAmount(_gross.toFixed(2));
    }

    self.EmployerCommissionBlurEvent = function (obj, e) {
        if (obj.VoucherDetailsList().length > 0) {
            var _exp = obj.VoucherDetailsList()[0];
            if (event.currentTarget.id == "txt-epf" || event.currentTarget.id == "txt-esi") {
                if (isNaN(_exp.Amount()) || _exp.Amount() == "" || _exp.Amount() == undefined || parseFloat(_exp.Amount()) <= 0) {
                    _exp.Amount(0);
                    _exp.TDS(0); _exp.TDSPercentage(6);
                    _exp.CGST(0); _exp.CGSTPercentage(9);
                    _exp.SGST(0); _exp.SGSTPercentage(9);
                    _exp.IGST(0); _exp.IGSTPercentage(18);
                    _exp.PayableAmount(0);
                    obj.EPF(0); obj.ESI(0); obj.EmployerPercent(0); obj.EmployerCommission(0);
                }
                else {
                    if (isNaN(obj.EPF()) || obj.EPF() == "" || obj.EPF() == undefined || parseFloat(obj.EPF()) <= 0) {
                        obj.EPF(0);
                    }
                    if (isNaN(obj.ESI()) || obj.ESI() == "" || obj.ESI() == undefined || parseFloat(obj.ESI()) <= 0) {
                        obj.ESI(0);
                    }

                    //var _commision = parseFloat(obj.EPF()) + parseFloat(obj.ESI()) + parseFloat(obj.EmployerCommission());
                    //var _payable = parseFloat(_exp.Amount()) + parseFloat(_exp.CGST()) + parseFloat(_exp.SGST()) + parseFloat(_exp.IGST()) + parseFloat(_commision) - parseFloat(_exp.TDS());
                    //_exp.PayableAmount(_payable.toFixed(2));
                    //obj.ExpDetailGrossAmount(_payable.toFixed(2));
                }
            }
            else if (event.currentTarget.id == "txt-commission-rate") {
                if (isNaN(_exp.Amount()) || _exp.Amount() == "" || _exp.Amount() == undefined || parseFloat(_exp.Amount()) <= 0) {
                    _exp.Amount(0);
                    _exp.TDS(0); _exp.TDSPercentage(6);
                    _exp.CGST(0); _exp.CGSTPercentage(9);
                    _exp.SGST(0); _exp.SGSTPercentage(9);
                    _exp.IGST(0); _exp.IGSTPercentage(18);
                    _exp.PayableAmount(0);
                    obj.EPF(0); obj.ESI(0); obj.EmployerPercent(0); obj.EmployerCommission(0);
                }
                else {
                    if (isNaN(obj.EmployerPercent()) || obj.EmployerPercent() == "" || obj.EmployerPercent() == undefined || parseFloat(obj.EmployerPercent()) <= 0) {
                        obj.EmployerPercent(0); obj.EmployerCommission(0);
                    }

                    var _commission = Math.round((parseFloat(_exp.Amount()) * parseFloat(obj.EmployerPercent())) / 100);
                    obj.EmployerCommission(_commission.toFixed(2));

                    //var _commision = parseFloat(obj.EPF()) + parseFloat(obj.ESI()) + parseFloat(obj.EmployerCommission());
                    //var _payable = parseFloat(_exp.Amount()) + parseFloat(_exp.CGST()) + parseFloat(_exp.SGST()) + parseFloat(_exp.IGST()) + parseFloat(_commision) - parseFloat(_exp.TDS());
                    //_exp.PayableAmount(_payable.toFixed(2));
                    //obj.ExpDetailGrossAmount(_payable.toFixed(2));
                }
            }
            else if (event.currentTarget.id == "txt-employer-commission") {
                if (isNaN(_exp.Amount()) || _exp.Amount() == "" || _exp.Amount() == undefined || parseFloat(_exp.Amount()) <= 0) {
                    _exp.Amount(0);
                    _exp.TDS(0); _exp.TDSPercentage(6);
                    _exp.CGST(0); _exp.CGSTPercentage(9);
                    _exp.SGST(0); _exp.SGSTPercentage(9);
                    _exp.IGST(0); _exp.IGSTPercentage(18);
                    _exp.PayableAmount(0);
                    obj.EPF(0); obj.ESI(0); obj.EmployerPercent(0); obj.EmployerCommission(0);
                }
                else {
                    if (isNaN(obj.EmployerCommission()) || obj.EmployerCommission() == "" || obj.EmployerCommission() == undefined || parseFloat(obj.EmployerCommission()) <= 0) {
                        obj.EmployerPercent(0); obj.EmployerCommission(0);
                    }

                    var _commissionRate = ((parseFloat(obj.EmployerCommission()) / parseFloat(_exp.Amount())) * 100);
                    obj.EmployerPercent(_commissionRate.toFixed(2));

                    //var _payable = (parseFloat(_exp.Amount()) + parseFloat(obj.EPF()) + parseFloat(obj.ESI()) + + parseFloat(obj.EmployerCommission()));
                    //_exp.PayableAmount(_payable.toFixed(2));
                    //obj.ExpDetailGrossAmount(_payable.toFixed(2));
                }
            }

            var _commision = parseFloat(obj.EPF()) + parseFloat(obj.ESI()) + parseFloat(obj.EmployerCommission());
            var _payable = parseFloat(_exp.Amount()) + parseFloat(_exp.CGST()) + parseFloat(_exp.SGST()) + parseFloat(_exp.IGST()) + parseFloat(_commision) - parseFloat(_exp.TDS());
            var _gross = parseFloat(_exp.Amount()) + parseFloat(_exp.CGST()) + parseFloat(_exp.SGST()) + parseFloat(_exp.IGST()) + parseFloat(_commision);
            _exp.PayableAmount(_payable.toFixed(2));
            obj.ExpDetailGrossAmount(_gross.toFixed(2));
        }
    }

    self.VoucherMasterTotalAmount = ko.computed(function () {
        var _TaxableAmount = parseFloat(0);
        var _GST = parseFloat(0);
        var _TDS = parseFloat(0);
        var _GrossAmount = parseFloat(0);
        var _Deduction = parseFloat(0);
        var _NetAmount = parseFloat(0);
        var _vdlist = self.VoucherDetailsList();
        var _DeductionList = self.VoucherDeductionList();

        for (var i = 0; i < _vdlist.length; i++) {

            if (!isNaN(_vdlist[i].Amount())) {
                _NetAmount += parseFloat(_vdlist[i].Amount());
                _TaxableAmount += parseFloat(_vdlist[i].Amount());
            }

            if (_vdlist[i].CGST() != null && _vdlist[i].CGST() != undefined && _vdlist[i].SGST() != null && _vdlist[i].SGST() != undefined) {
                if (_vdlist[i].CGST() != null && _vdlist[i].CGST() != undefined) {
                    if (!isNaN(_vdlist[i].CGST())) {
                        _NetAmount += parseFloat(_vdlist[i].CGST());
                        _GST += parseFloat(_vdlist[i].CGST());
                    }
                }

                if (_vdlist[i].SGST() != null && _vdlist[i].SGST() != undefined) {
                    if (!isNaN(_vdlist[i].SGST())) {
                        _NetAmount += parseFloat(_vdlist[i].SGST());
                        _GST += parseFloat(_vdlist[i].SGST());
                    }
                }
            }

            if (_vdlist[i].IGST() != null && _vdlist[i].IGST() != undefined) {
                if (!isNaN(_vdlist[i].IGST())) {
                    _NetAmount += parseFloat(_vdlist[i].IGST());
                    _GST += parseFloat(_vdlist[i].IGST());
                }
            }

            if (!isNaN(_vdlist[i].TDS())) {
                _NetAmount -= parseFloat(_vdlist[i].TDS());
                _TDS += parseFloat(_vdlist[i].TDS());
            }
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
            var _commission = parseFloat(self.EPF()) + parseFloat(self.ESI()) + parseFloat(self.EmployerCommission());
            _GrossAmount = _TaxableAmount + _GST + parseFloat(_commission);
            _NetAmount = _NetAmount + parseFloat(_commission);
            _GrossAmount = parseFloat(_GrossAmount).toFixed(2);
            _NetAmount = parseFloat(_NetAmount).toFixed(2);
        }
        else {
            _GrossAmount = _TaxableAmount + _GST;
            _NetAmount = parseFloat(_NetAmount).toFixed(2);
        }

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
                        var epf = (self.EPF() != "" && self.EPF() != undefined) ? self.EPF() : 0;
                        var esi = (self.ESI() != "" && self.ESI() != undefined) ? self.ESI() : 0;
                        var rate = (self.EmployerPercent() != "" && self.EmployerPercent() != undefined) ? self.EmployerPercent() : 0;
                        var commission = (self.EmployerCommission() != "" && self.EmployerCommission() != undefined) ? self.EmployerCommission() : 0;
                        if (self.VoucherMasterVM().ProjectOrderTypeId() == 7) {
                            val.EPF(parseInt(epf));
                            val.ESI(parseInt(esi));
                            val.EmployerPercent(parseFloat(rate).toFixed(2));
                            val.EmployerCommission(parseInt(commission));
                            var _empcomsn = parseFloat(epf).toFixed(2) + parseFloat(esi).toFixed(2) + parseFloat(commission).toFixed(2);
                            var _valgross = parseFloat(val.Amount()) + parseFloat(cgstv) + parseFloat(sgstv) + parseFloat(igstv) + parseFloat(_empcomsn);
                            val.GrossAmount(parseFloat(_valgross).toFixed(2));
                        }
                        else {
                            val.GrossAmount(parseInt(val.Amount()) + parseInt(cgstv) + parseInt(sgstv) + parseInt(igstv));
                        }
                    }
                })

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
                    self.VoucherOrderDetailList.push(self.ProjectVM())

                    self.VoucherRefundList.removeAll();
                    self.VoucherRefundList.push(self.RefundVM());

                    //civil-93, salary-80,land-82,cash-85, labour?
                    var dept = self.VoucherMasterVM().DepartmentId();
                    var voucherTypeId = dept == 93 ? 1 : (dept == 80 ? 2 : (dept == 82 ? 3 : (dept == 85 ? 5 : 1)));
                    self.VoucherMasterVM().VoucherTypeId(voucherTypeId);
                    var dataToPost = ko.toJSON({
                        ExpenseVoucherMasterVM: self.VoucherMasterVM,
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
    }

    self.SaveVoucherSuccessResponse = function (response) {
        if (response.ExpenseVoucherMasterVM != null) {
            alertify.alert('Expense Voucher', 'Expense Voucher Number:' + response.ExpenseVoucherMasterVM.VoucherNumber, function () { window.location.reload(true); });
        }
        else {
            alertify.error("Network Error, try again later");
        }
    }

    self.CancelData = function (expense) {
        window.location.href = "/Payment/ManageExpenseVoucher";
    }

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
    }

    self.Rejected = function () {
        $('#SetRemarkPopUp').modal('show');
        self.VoucherMasterVM().IsApproved(parseInt(rejected));
        self.VoucherMasterVM().ApprovedBy(parseInt(UserId));

    }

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
            function ExpenseVoucherActionResponse(response) {
                if (response.ExpenseVoucherMasterVM != null) {
                    alertify.alert('Expense Voucher', 'Voucher Updated Successfully.', function () { window.location.reload(true); });
                    //window.location.href = "/Payment/ManageExpenseVoucher";
                }
                else {
                    alertify.error("Network Error, try again later");
                }

            }
        }
        else {
            $("#ExpenseVoucher").validationEngine({});
        }
    }
}