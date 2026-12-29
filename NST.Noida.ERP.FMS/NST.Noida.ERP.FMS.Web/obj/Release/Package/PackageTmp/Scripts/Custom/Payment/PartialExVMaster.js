var ExpenseVoucherMaster = function (data) {
    var self = this;
    self.VoucherCode = ko.observable();
    self.VoucherNumber = ko.observable();
    self.VoucherDate = ko.observable();
    self.DepartmentId = ko.observable(0);
    self.InvoiceNo = ko.observable();
    self.InvoiceDate = ko.observable();
    self.ContractorVendorCode = ko.observable();
    self.ContractorNameId = ko.observable();
    self.PaymentTerm = ko.observable();
    self.InvoicePDFPath = ko.observable();
    self.Amount = ko.observable();
    self.NetPayable = ko.observable();
    self.Description = ko.observable();
    self.IsActive = ko.observable(true);
    self.IsApproved = ko.observable();
    self.ApprovedBy = ko.observable();
    self.Remarks = ko.observable();
    self.ReferenceNumber = ko.observable();
    self.CreatedOn = ko.observable();
    self.ModifiedOn = ko.observable();
    self.ReferenceVoucherCode = ko.observable();
    self.PartyId = ko.observable();
    self.LedgerId = ko.observable();
    self.TypeEntry = ko.observable();
    self.TaxApplicableType = ko.observable();

    self.ProjectType = ko.observable();
    self.Security = ko.observable();
    self.MiscellaneousDeposit = ko.observable();
    self.LabourCess = ko.observable();
    self.OtherDeductionOrRecoveryAmount = ko.observable();
    self.CGSTOutput = ko.observable();
    self.SGSTOutput = ko.observable();
    self.IGSTOutput = ko.observable();
    self.ProjectID = ko.observable();
    self.EntryType = ko.observable();
    self.IsWorkCode = ko.observable(); // WorkCode/WithoutWorkCode
    self.SubDepartmentId = ko.observable(0); //added on 2nd feb 2021
    self.TDSTotal = ko.observable();
    self.OtherDeductionTotal = ko.observable();
    if (data != null)
        ko.mapping.fromJS(data, {}, self);
}
var ExpenseVoucherHistory = function (data) {
    var self = this;
    self.ID = ko.observable();
    self.RoleID = ko.observable();
    self.VoucherCode = ko.observable();
    self.VoucherType = ko.observable('EV');
    self.Status = ko.observable();
    self.Remark = ko.observable();
    self.EntryType = ko.observable();
    self.CreatedOn = ko.observable();
    self.CreatedBy = ko.observable();
    self.ModifiedOn = ko.observable();
    self.ModifiedBy = ko.observable();
}
var ExpenseVoucherDetails = function (data) {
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
    self.PayableAmount = ko.observable();
    self.Description = ko.observable();
    self.IsActive = ko.observable(true);
    self.IsDeleted = ko.observable(false);
    self.Is_Visible = ko.observable(true);


    if (data != null)
        ko.mapping.fromJS(data, {}, self);
}

var ExpenseVoucherMasterMapping = {
    create: function (options) {
        return new ExpenseVoucherMaster(options.data);
    }
};

var ExpenseVoucherDetailsMapping = {
    create: function (options) {
        return new ExpenseVoucherDetails(options.data);
    }
};
var ExpenseVoucherHistoryMapping = {
    create: function (options) {
        return new ExpenseVoucherHistory(options.data);
    }
};

var WorkCodeVVM = function () {
    var self = this;
    self.WorkCodeId = ko.observable();
    self.WorkCodeDescription = ko.observable();
    self.WorkAccountCode = ko.observable();
    self.WorkCodeBudget = ko.observable();
    //self.ProjectID = ko.observable();
    self.ProjectName = ko.observable();
}

var ProjectInfoVVM = function () {
    var self = this;
    self.WorkCodeId = ko.observable();
    self.ProjectDescription = ko.observable();
    self.ProjectCode = ko.observable();
    self.ProjectBudget = ko.observable();
    self.ProjectId = ko.observable();
    self.ProjectName = ko.observable();
}

var ExpenseVoucherWorkDetailsRelation = function (data) {
    var self = this;
    self.ID = ko.observable();
    self.VoucherCode = ko.observable();
    self.WorkCode = ko.observable();
    self.Balance = ko.observable();
    self.AccountCode = ko.observable();
    self.IsActive = ko.observable(true);
    self.Is_Visible = ko.observable(true);
    self.CreatedOn = ko.observable();
    self.ProjectID = ko.observable();

    self.WorkCodeDataVal = ko.observable(new WorkCodeVVM());
    if (data != null)
        ko.mapping.fromJS(data, {}, self);
}

var ExpenseVoucherWorkDetailsRelationMapping = {
    create: function (options) {
        return new ExpenseVoucherWorkDetailsRelation(options.data);
    }
};

var TDSDetails = function () {
    var self = this;
    self.SectionName = ko.observable();
    self.NatureOfPayment = ko.observable();
    self.TDSRate = ko.observable();
    self.Id = ko.observable();
}

var VendorDetails = function () {
    var self = this;
    self.BankName = ko.observable();
    self.PartyAcno = ko.observable();
    self.IFSCode = ko.observable();
    self.GSTNo = ko.observable();
    self.PanNo = ko.observable();
    self.PartyAddress = ko.observable();
    self.PartyName = ko.observable();


    self.PartyId = ko.observable();
    self.LedgerId = ko.observable();

}

var ExpenseDeduction = function (data) {
    var self = this;
    self.DeductionMasterId = ko.observable();
    self.DeductionId = ko.observable();
    self.DeductionName = ko.observable();
    self.Reason = ko.observable();
    self.DeductionAmount = ko.observable();
    self.ExpenseVoucherId = ko.observable();
    self.Is_Visible = ko.observable(true);
    if (data != null)
        ko.mapping.fromJS(data, {}, self);
}

var ExpenseVoucher = function (data) {
    var self = this;
    self.IsDuplicateData = ko.observable();
    self.IsProject = ko.observable(true);
    self.IsWorkCode = ko.observable("1"); // WorkCode/WithoutWorkCode
    self.CheckTaxType = ko.observable();
    self.CheckProjectType = ko.observable();
    self.CheckTaxType1 = ko.observable();
    self.TaxApplicableType = ko.observable();
    self.ProjectType = ko.observable();
    self.VoucherCode = ko.observable();
    self.IsView = ko.observable(false);
    self.EntryType = ko.observable();
    self.ReEntryType = ko.observable();
    self.SelectedRadionButton = ko.observable();

    

    self.dateVal = ko.observable();
    self.Product = ko.observableArray([]);
    self.AccountHead = ko.observableArray([]);
    self.BankBranch = ko.observableArray([]);
    self.ContractorCodeDropDown = ko.observableArray([]);
    self.PaymentTermDropDown = ko.observableArray([]);
    self.WorkCodeDropDown = ko.observableArray([]);

    self.DepartmentDropDown = ko.observableArray([]);
    self.SubDepartmentDropDown = ko.observableArray([]); //added on 2nd feb 2021
    self.AccountCodeDropDown = ko.observableArray([]);
    self.ProjectDropDown = ko.observableArray([]);

    self.ExpenseVoucherMasterVM = ko.observable(new ExpenseVoucherMaster());
    self.ExpenseVoucherHistoryVM = ko.observable(new ExpenseVoucherHistory());
    self.ExpenseVoucherHistoryArrayVM = ko.observableArray([]);


    self.ExpenseVoucherDetailsVM = ko.observableArray([]);
    self.ExpenseVoucherDetailsVM.push(new ExpenseVoucherDetails());

    self.ExpenseDeductionVM = ko.observableArray([]);
    //self.ExpenseDeductionVM.push(new ExpenseDeduction());

    self.ExpenseVoucherWorkDetailsRelationVM = ko.observableArray([]);
    self.ExpenseVoucherWorkDetailsRelationVM.push(new ExpenseVoucherWorkDetailsRelation());

    self.RemovedExpenseVoucherDetailsVM = ko.observableArray([]);
    self.RemovedExpenseVoucherWorkDetailsRelationVM = ko.observableArray([]);


    self.PaymentAccountTransactionVM = ko.observableArray([]);
    self.PaymentAccountTransactionRevVM = ko.observableArray([]);
    self.PaymentAccountTransactionOriginalVM = ko.observableArray([]);

    self.VoucherNumCombo = ko.observableArray([]);
    self.IsWorkDeleteVisible = ko.observable(false);

    self.VendorDetailsForSearch = ko.observableArray([]);
    self.ContractorVendorSearchId = ko.observable();

    self.ExpenseDetailTotalAmount = ko.observable();
    self.ExpenseDetailTotalTaxableValue = ko.observable();
    self.ExpenseDetailTotalGSTValue = ko.observable();
    self.ExpenseDetailTotalTDSValue = ko.observable();
    self.ExpenseDetailGrossValue = ko.observable();
    self.ExpenseDetailOtherDeductionValue = ko.observable();



    self.Security = ko.observable();
    self.MiscellaneousDeposit = ko.observable();
    self.LabourCess = ko.observable();
    self.OtherDeductionOrRecoveryAmount = ko.observable();

    self.TDSVM = ko.observableArray([]);
    self.DeductionDropdown = ko.observableArray([]);

     //added by skumar
    self.IsGSTTaxType = ko.observable(1);
    self.IsDivisionExist = ko.observable(false);
    self.ProjectInfoVM = ko.observable(new ProjectInfoVVM());
    self.VendorDetail = ko.observable(new VendorDetails());
    self.WorkCodeVM = ko.observable(new WorkCodeVVM());
    self.ExVoucherDetailVM = ko.observable(new ExpenseVoucherDetails());
    self.ExDeductionVM = ko.observable(new ExpenseDeduction());
    // added by skumar
    self.InitializeBasicData = function () {
        self.BindDropDownDepartment();
        self.BindDropDownDivision();
        self.BindComboBoxPartyName();
        self.BindDropDownWorkCode();
        self.BindDropDownProject();
        self.BindDropDownAccountCode();
        self.BindDropDownTDS();
        self.BindDropDownDeduction();
        self.IsGSTTaxType(1);
    };

    //self.OtherDeduction = ko.computed(function () {
    //    var security = 0; var miscellenous = 0; var labourcss = 0; var otherdeduction = 0;
    //    var cgstOutput = 0; var sgstOutput = 0; var igstOutput = 0;

    //    if (isNaN(self.ExpenseVoucherMasterVM().CGSTOutput()) || self.ExpenseVoucherMasterVM().CGSTOutput() == null || self.ExpenseVoucherMasterVM().CGSTOutput() == undefined) {
    //        cgstOutput = 0;
    //    }
    //    else {
    //        cgstOutput = self.ExpenseVoucherMasterVM().CGSTOutput();
    //    }


    //    if (isNaN(self.ExpenseVoucherMasterVM().SGSTOutput()) || self.ExpenseVoucherMasterVM().SGSTOutput() == null || self.ExpenseVoucherMasterVM().SGSTOutput() == undefined) {
    //        sgstOutput = 0;
    //    } else {
    //        sgstOutput = self.ExpenseVoucherMasterVM().SGSTOutput();
    //    }
    //    if (isNaN(self.ExpenseVoucherMasterVM().IGSTOutput()) || self.ExpenseVoucherMasterVM().IGSTOutput() == null || self.ExpenseVoucherMasterVM().IGSTOutput() == undefined) { igstOutput = 0; }
    //    else {
    //        igstOutput = self.ExpenseVoucherMasterVM().IGSTOutput();
    //    }
    //    var sum = parseFloat(0);
    //    if (!isNaN(self.ExpenseVoucherMasterVM().Security())) { security = self.ExpenseVoucherMasterVM().Security(); }
    //    if (!isNaN(self.ExpenseVoucherMasterVM().LabourCess())) { labourcss = self.ExpenseVoucherMasterVM().LabourCess(); }
    //    if (!isNaN(self.ExpenseVoucherMasterVM().MiscellaneousDeposit())) { miscellenous = self.ExpenseVoucherMasterVM().MiscellaneousDeposit(); }
    //    if (!isNaN(self.ExpenseVoucherMasterVM().OtherDeductionOrRecoveryAmount())) { otherdeduction = self.ExpenseVoucherMasterVM().OtherDeductionOrRecoveryAmount(); }
    //    sum = parseFloat(security) + parseFloat(miscellenous) + parseFloat(labourcss) + parseFloat(otherdeduction);

    //    if (!isNaN(sgstOutput)) { sgstOutput = sgstOutput; }
    //    if (!isNaN(cgstOutput)) { cgstOutput = cgstOutput; }
    //    if (!isNaN(igstOutput)) { igstOutput = igstOutput; }
    //    sum += parseFloat(cgstOutput) + parseFloat(sgstOutput) + parseFloat(igstOutput);


    //    //if (!isNaN(self.ExpenseVoucherMasterVM().CGSTOutput()) && self.ExpenseVoucherMasterVM().CGSTOutput() != null && !isNaN(self.ExpenseVoucherMasterVM().SGSTOutput()) && self.ExpenseVoucherMasterVM().SGSTOutput() != null && !isNaN(self.ExpenseVoucherMasterVM().IGSTOutput()) && self.ExpenseVoucherMasterVM().IGSTOutput() != null)
    //    //    sum += parseFloat(self.ExpenseVoucherMasterVM().CGSTOutput()) + parseFloat(self.ExpenseVoucherMasterVM().SGSTOutput()) + parseFloat(self.ExpenseVoucherMasterVM().IGSTOutput());


    //    if (isNaN(sum)) { sum = ''; }

    //    return sum;
    //});

    //self.ExpenseDetailTotalAmount = ko.computed(function () {
    //    var sum = parseFloat(0);
    //    var Otherdeduction = parseFloat(0);
    //    var valueT = parseFloat(0);
    //    var valueTax = parseFloat(0);
    //    var valueTDS = parseFloat(0);
    //    var valueGross = parseFloat(0);
    //    var valueOtherDed = parseFloat(0);
    //    var arr = self.ExpenseVoucherDetailsVM();
    //    var arrDed = self.ExpenseDeductionVM();
    //    for (var i = 0; i < arr.length; i++) {

    //        if (!isNaN(arr[i].Amount())) {
    //            sum += parseFloat(arr[i].Amount());
    //            valueT += parseFloat(arr[i].Amount());
    //        }

    //        if (arr[i].CGST() != null && arr[i].CGST() != undefined && arr[i].SGST() != null && arr[i].SGST() != undefined) {
    //            if (arr[i].CGST() != null && arr[i].CGST() != undefined) {
    //                if (!isNaN(arr[i].CGST())) {
    //                    sum += parseFloat(arr[i].CGST());
    //                    valueTax += parseFloat(arr[i].CGST());
    //                }
    //            }

    //            if (arr[i].SGST() != null && arr[i].SGST() != undefined) {
    //                if (!isNaN(arr[i].SGST())) {
    //                    sum += parseFloat(arr[i].SGST());
    //                    valueTax += parseFloat(arr[i].SGST());
    //                }
    //            }
    //        }

    //        if (arr[i].IGST() != null && arr[i].IGST() != undefined) {
    //            if (!isNaN(arr[i].IGST())) {
    //                sum += parseFloat(arr[i].IGST());
    //                valueTax += parseFloat(arr[i].IGST());
    //            }
    //        }

    //        if (!isNaN(arr[i].TDS())) {
    //            sum -= parseFloat(arr[i].TDS());
    //            valueTDS += parseFloat(arr[i].TDS());
    //        }
    //    }
    //    if (!isNaN(self.OtherDeduction()) && self.OtherDeduction() != '') {
    //        sum -= parseFloat(self.OtherDeduction());

    //    }
    //    if (arrDed != null) {
    //        for (var i = 0; i < arrDed.length; i++) {
    //            if (!isNaN(arrDed[i].DeductionAmount())) {
    //                sum -= parseFloat(arrDed[i].DeductionAmount());
    //                valueOtherDed += parseFloat(arrDed[i].DeductionAmount());
    //            }
    //        }
    //    }
    //    valueGross = valueT + valueTax;

    //    //else { self.OtherDeduction(Otherdeduction); }
    //    sum = parseFloat(sum).toFixed(2);
    //    ko.mapping.fromJS(sum, {}, self.ExpenseDetailTotalAmount);
    //    ko.mapping.fromJS(valueT, {}, self.ExpenseDetailTotalTaxableValue);
    //    ko.mapping.fromJS(valueTax, {}, self.ExpenseDetailTotalGSTValue);
    //    ko.mapping.fromJS(valueTDS, {}, self.ExpenseDetailTotalTDSValue);
    //    ko.mapping.fromJS(valueOtherDed, {}, self.ExpenseDetailOtherDeductionValue);
    //    ko.mapping.fromJS(valueGross, {}, self.ExpenseDetailGrossValue);
    //    return sum;
    //}, this);

    //if (data != null)
    //    ko.mapping.fromJS(data, {
    //        ExpenseVoucherMasterVM: ExpenseVoucherMasterMapping,
    //        ExpenseVoucherDetailsVM: ExpenseVoucherDetailsMapping,
    //        ExpenseVoucherWorkDetailsRelationVM: ExpenseVoucherWorkDetailsRelationMapping
    //    }, self);

    //self.ITSectionDropDown = ko.observableArray(
    //    [
    //        { Text: "IT-1", Value: 17 },
    //        { Text: "IT-2", Value: 18 },
    //        { Text: "IT-3", Value: 19 }
    //    ]
    //);

    //self.BindDeductionDropDown = function () {
    //    $.ajax({
    //        type: "GET",
    //        dataType: "Json",
    //        url: '/Payment/GetOtherDeductionTypeList',
    //        success: function (response) {
    //            ko.mapping.fromJS(response, {}, self.DeductionDropdown);
    //        }
    //    });
    //}

    //self.BindDeductionDropDown();

    

    //self.addNewExpense = function () {

    //    self.ExpenseVoucherDetailsVM.push(new ExpenseVoucherDetails());

    //}

    //self.TDSGetRate = function (obj, value) {
    //    obj.ITSection.subscribe(function (item) {
    //        $.each(self.TDSVM(), function (index, val) {
    //            if (val.Id() == item) {
    //                obj.TDSPercentage(val.TDSRate());
    //                var amount = 0;
    //                /// TDS Rate
    //                if (self.TaxApplicableType() == "IGST") {
    //                    if (!isNaN(obj.PayableAmount()) && obj.PayableAmount() != "" && obj.PayableAmount() != undefined && parseFloat(obj.PayableAmount()) > 0) {
    //                        amount = parseFloat(obj.PayableAmount()) / (1 + (parseFloat(obj.IGSTPercentage()) / 100));
    //                    }
    //                }
    //                else {
    //                    if (!isNaN(obj.PayableAmount()) && obj.PayableAmount() != "" && obj.PayableAmount() != undefined && parseFloat(obj.PayableAmount()) > 0) {
    //                        amount = parseFloat(obj.PayableAmount()) / (1 + (parseFloat(obj.CGSTPercentage()) / 100) + (parseFloat(obj.SGSTPercentage()) / 100) + (parseFloat(obj.TDSPercentage()) / 100));
    //                    }
    //                }


    //                if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)
    //                    && (isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)
    //                ) {
    //                    obj.Amount(0); obj.TDS(0); obj.TDSPercentage(6);
    //                    obj.CGST(0); obj.CGSTPercentage(9);
    //                    obj.SGST(0); obj.SGSTPercentage(9); obj.PayableAmount(0);
    //                }
    //                else {
    //                    var sTDS = 0;
    //                    if (isNaN(obj.TDSPercentage()) || obj.TDSPercentage() == "" || obj.TDSPercentage() == undefined || parseFloat(obj.TDSPercentage()) <= 0) {
    //                        obj.TDSPercentage(0);
    //                    }
    //                    else {
    //                        if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)) {
    //                            if ((isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)) {
    //                                sTDS = 0;
    //                            }
    //                            else {
    //                                sTDS = (parseFloat(amount) * parseFloat(obj.TDSPercentage())) / 100;
    //                            }
    //                        }
    //                        else {
    //                            sTDS = (parseFloat(obj.Amount()) * parseFloat(obj.TDSPercentage())) / 100;
    //                        }
    //                    }

    //                    obj.TDS(sTDS.toFixed(2));
    //                }

    //                if (self.TaxApplicableType() == "IGST") {
    //                    var CalculatedAmount = parseFloat(obj.Amount()) + parseFloat(obj.IGST()) - parseFloat(obj.TDS());
    //                    obj.PayableAmount(CalculatedAmount.toFixed(2));
    //                }
    //                else {
    //                    var CalculatedAmount = parseFloat(obj.Amount()) + parseFloat(obj.CGST()) + parseFloat(obj.SGST()) - parseFloat(obj.TDS());
    //                    obj.PayableAmount(CalculatedAmount.toFixed(2));
    //                }
    //                /// TDS RAte

    //                return false;
    //            }
    //        });
    //    });
    //}

    ////Department Drop Down
    //Common.Ajax('GET', '/Payment/GetDepartmentDropDown', {}, 'json', DepartmentGetSuccessHandler);
    //function DepartmentGetSuccessHandler(response) {
    //    ko.mapping.fromJS(response, {}, self.DepartmentDropDown);
    //}
    //self.GetAllExpenseVoucherData = function (VoucherID) {
    //    Common.Ajax('GET', '/Payment/GetExpenseVoucher', { VoucherCode: VoucherID }, 'json', AccountCategoryVMSuccessHandler);
    //}
    //function AccountCategoryVMSuccessHandler(response) {
    //    //ko.mapping.fromJS(response.ContractorVM, {}, self.ContractorCodeDropDown);
    //    ko.mapping.fromJS(response.TDSVM, {}, self.TDSVM);

    //    if (response.ExpenseVoucherMasterVM != null) {
    //        var _ProjectType = response.ExpenseVoucherMasterVM.ProjectType;
    //        expense.ProjectType(_ProjectType);
    //        if (_ProjectType == "P") {
    //            expense.CheckProjectType(1); expense.IsProject(true);
    //        }
    //        else if (_ProjectType == "NP") { expense.CheckProjectType(2); expense.IsProject(false); }


    //        ko.mapping.fromJS(response, {
    //            ExpenseVoucherMasterVM: ExpenseVoucherMasterMapping,
    //            ExpenseVoucherDetailsVM: ExpenseVoucherDetailsMapping,
    //            ExpenseVoucherWorkDetailsRelationVM: ExpenseVoucherWorkDetailsRelationMapping
    //        }, self);

    //        //deduction
    //        ko.mapping.fromJS(response.ExpenseDeductionVM, {}, self.ExpenseDeductionVM);
    //        if (self.ExpenseDeductionVM().length == 0 && self.EntryType() == 'E') {
    //            self.ExpenseDeductionVM.removeAll();
    //        }

    //        $("#PartyNameList").data("kendoComboBox").value(response.ExpenseVoucherMasterVM.ContractorVendorCode);
    //        $("#PartyNameList1").data("kendoComboBox").value(response.ExpenseVoucherMasterVM.ContractorVendorCode);

    //        self.ExpenseVoucherMasterVM().SubDepartmentId(response.ExpenseVoucherMasterVM.SubDepartmentId);

    //        //if (response.ExpenseVoucherWorkDetailsRelationVM != null && response.ExpenseVoucherWorkDetailsRelationVM != undefined)

    //        if (response.ExpenseVoucherWorkDetailsRelationVM.length > 0) // WorkCode/WithoutWorkCode
    //            ko.mapping.fromJS(response.ExpenseVoucherWorkDetailsRelationVM[0].WorkCodeDataVal, {}, self.ExpenseVoucherWorkDetailsRelationVM()[0].WorkCodeDataVal)

    //        ko.mapping.fromJS(response.WorkCodeVM, {}, self.WorkCodeDropDown);

    //        ko.mapping.fromJS(response.AccountCodeDropDownVM, {}, self.AccountCodeDropDown);

    //        ko.mapping.fromJS(response.VendorDetail, {}, self.VendorDetail);

    //        ko.mapping.fromJS(response.PaymentAccountTransactionVM, {}, self.PaymentAccountTransactionVM);
    //        ko.mapping.fromJS(response.PaymentAccountTransactionVM, {}, self.PaymentAccountTransactionRevVM);
    //        self.PaymentAccountTransactionRevVM.reverse();
    //        if (self.ExpenseVoucherMasterVM().Description() == "" || self.ExpenseVoucherMasterVM().Description() == undefined
    //            || self.ExpenseVoucherMasterVM().Description() == null)
    //            self.ExpenseVoucherMasterVM().Description('-');

    //        self.PaymentAccountTransactionRevVM.sort(function (l, r) {
    //            return l.ModifiedDebit() == null ? 1 : 0;
    //        });

    //        self.VoucherCode(expense.ExpenseVoucherMasterVM().VoucherCode());
    //        if (self.EntryType() != 'V' && self.EntryType() != 'E') {
    //            if (self.EntryType() == 'R' || self.EntryType() == 'A')
    //                self.ReEntryType("1");
    //        }
    //        if (self.ExpenseVoucherMasterVM().TaxApplicableType() == "IGST") {
    //            expense.CheckTaxType(2);
    //        }
    //        else if (self.TaxApplicableType() == "SGST") {
    //            expense.CheckTaxType(1);
    //        }

    //        if (self.ExpenseVoucherMasterVM().IsWorkCode() == true) {
    //            expense.IsWorkCode(1);
    //        }
    //        else { expense.IsWorkCode(2); }  // WorkCode/WithoutWorkCode

    //        //if (self.ExpenseVoucherMasterVM().ProjectType() == "P") {
    //        //    expense.CheckProjectType(1);
    //        //}
    //        //else if (self.ExpenseVoucherMasterVM().ProjectType() == "NP") { expense.CheckProjectType(2); }

    //        EnableDisableGSTs(); EnabledGridColumnsWorkCode();
    //        //self.Security(self.ExpenseVoucherDetailsVM()[0].Security());
    //        //self.MiscellaneousDeposit(self.ExpenseVoucherDetailsVM()[0].MiscellaneousDeposit());
    //        //self.LabourCess(self.ExpenseVoucherDetailsVM()[0].LabourCess());
    //        //self.OtherDeductionOrRecoveryAmount(self.ExpenseVoucherDetailsVM()[0].OtherDeductionOrRecoveryAmount());

    //        $.each(self.ExpenseVoucherDetailsVM(), function (index, val) {
    //            $.each(self.AccountCodeDropDown(), function (index1, val1) {
    //                if (val1.ConfigurationId() == val.AccountHeadCode()) {
    //                    val.LedgerName(val1.ConfigText());
    //                    return false;
    //                }
    //            });
    //        });

    //        $.each(self.ExpenseVoucherDetailsVM(), function (index, val) {
    //            $.each(self.TDSVM(), function (index1, val1) {
    //                if (val1.Id() == val.ITSection()) {
    //                    val.ITSectionName(val1.SectionName());
    //                    return false;
    //                }
    //            });
    //        });
    //    }
    //    else {
    //        expense.ExpenseVoucherMasterVM().VoucherNumber(expense.ExpenseVoucherMasterVM().VoucherNumber());
    //        self.ExpenseVoucherDetailsVM.removeAll();
    //        self.ExpenseVoucherDetailsVM.push(new ExpenseVoucherDetails());
    //        self.ExpenseVoucherWorkDetailsRelationVM.removeAll();
    //        self.ExpenseVoucherWorkDetailsRelationVM.push(new ExpenseVoucherWorkDetailsRelation());

    //        self.ExpenseVoucherMasterVM().Security('');
    //        self.ExpenseVoucherMasterVM().MiscellaneousDeposit('');
    //        self.ExpenseVoucherMasterVM().LabourCess('');
    //        self.ExpenseVoucherMasterVM().OtherDeductionOrRecoveryAmount('');
    //        self.ExpenseDeductionVM.removeAll();
    //        self.ExpenseDeductionVM.push(new ExpenseDeduction());
    //    }
    //}


    //self.addNewWorkDetail = function () {
    //    self.ExpenseVoucherWorkDetailsRelationVM.push(new ExpenseVoucherWorkDetailsRelation());
    //    if (expense.ExpenseVoucherWorkDetailsRelationVM().length > 1)
    //        self.IsWorkDeleteVisible(true);
    //    else
    //        self.IsWorkDeleteVisible(false);
    //}

    //self.WorkCodeSelectEvent = function (obj, event) {
    //    alert("workcode select event");
    //    if (obj.WorkCode() != undefined) {
    //        //Common.Ajax('GET', '/Payment/GetAccountCodeDropDown', { WorkCodeId: obj.WorkCode() }, 'json', AccountCodeGetSuccessHandler);
    //        //function AccountCodeGetSuccessHandler(response) {
    //        //    if (response != null) {
    //        //        $.each(response, function (index, val) {
    //        //            self.AccountCodeDropDown.remove(function (account) {
    //        //                var configId = 0;
    //        //                if (isNaN(account.ConfigurationId))
    //        //                    configId = account.ConfigurationId();
    //        //                else
    //        //                    configId = account.ConfigurationId;
    //        //                return configId === val.ConfigurationId
    //        //            });
    //        //        });
    //        //        $.each(response, function (index, val) {
    //        //            self.ExpenseVoucherDetailsVM.remove(function (account) {
    //        //                var configId = 0;
    //        //                if (isNaN(account.AccountHeadCode))
    //        //                    configId = parseInt(account.AccountHeadCode());
    //        //                else
    //        //                    configId = parseInt(account.AccountHeadCode);
    //        //                return configId === val.ConfigurationId
    //        //            });
    //        //        });
    //        //        if (self.ExpenseVoucherDetailsVM().length == 0) {
    //        //            self.ExpenseVoucherDetailsVM.push(new ExpenseVoucherDetails());
    //        //        }
    //        //        else {
    //        //            //self.ExpenseVoucherDetailsVM.push(new ExpenseVoucherDetails());
    //        //        }
    //        //    }
    //        //}
    //        Common.Ajax('GET', '/Payment/GetProject', { WorkCode: parseInt(obj.WorkCode()) }, 'json', ProjectGetSuccessHandler);
    //        function ProjectGetSuccessHandler(response) {
    //            var responseRes = jQuery.parseJSON(response);
    //            if (responseRes.length > 0) {
    //                ko.mapping.fromJS(responseRes, {}, self.ProjectDropDown);
    //            }
    //            else {
    //                self.ProjectDropDown.removeAll();
    //                //$("#projectIdVal").val(''); $("#projectIdVal").text('');
    //            }
    //        }

    //        Common.Ajax('GET', '/Payment/GetProjectBalance', { WorkCode: parseInt(obj.WorkCode()), ProjectId: parseInt(0), DepartId: parseInt(self.ExpenseVoucherMasterVM().DepartmentId()) }, 'json', ProjectBugGetSuccessHandler);
    //        function ProjectBugGetSuccessHandler(response) {
    //            ko.mapping.fromJS(response, {}, obj.WorkCodeDataVal().WorkCodeBudget);
    //        }
    //    }
    //    else {

    //    }
    //    EnableDisableGSTs();
    //}

    //self.OnBlurEvent = function (obj, event) {
    //    var item = obj.WorkCode();

    //    if (item != undefined && item != null && item != "") {
    //        Common.Ajax('GET', '/Payment/GetAccountCodeDropDown', { WorkCodeId: item }, 'json', AccountCodeGetSuccessHandler);
    //        function AccountCodeGetSuccessHandler(response) {
    //            if (response != null) {
    //                if (self.AccountCodeDropDown().length >= 0) {
    //                    $.each(response, function (index, val) {
    //                        self.AccountCodeDropDown.remove(function (account) {
    //                            var configId = 0;
    //                            if (isNaN(account.ConfigurationId))
    //                                configId = account.ConfigurationId();
    //                            else
    //                                configId = account.ConfigurationId;
    //                            return configId === val.ConfigurationId
    //                        });
    //                    });
    //                    self.AccountCodeDropDown.push.apply(self.AccountCodeDropDown, response);
    //                }
    //                else {
    //                    ko.mapping.fromJS(response, {}, self.AccountCodeDropDown);
    //                }
    //            }
    //        }

    //        Common.Ajax('GET', '/Payment/GetProject', { WorkCode: parseInt(obj.WorkCode()) }, 'json', ProjectGetSuccessHandler);
    //        function ProjectGetSuccessHandler(response) {
    //            var responseRes = jQuery.parseJSON(response);
    //            if (responseRes.length > 0) {
    //                ko.mapping.fromJS(responseRes, {}, self.ProjectDropDown);
    //            }
    //            else {
    //                self.ProjectDropDown.removeAll();
    //                //$("#projectIdVal").val(''); $("#projectIdVal").text('');
    //            }
    //        }

    //        Common.Ajax('GET', '/Payment/GetProjectBalance', { WorkCode: parseInt(obj.WorkCode()), ProjectId: parseInt(0), DepartId: parseInt(self.ExpenseVoucherMasterVM().DepartmentId()) }, 'json', ProjectBugGetSuccessHandler);
    //        function ProjectBugGetSuccessHandler(response) {
    //            //ko.mapping.fromJS(response, {}, obj.WorkCodeDataVal().WorkCodeBudget);
    //        }
    //    }
    //}

    //self.WorkDetailChanged = function (obj, event) {

    //    obj.WorkCode.subscribe(function (item) {

    //        obj.Balance(''); obj.ProjectID('');
    //        var count = 0;
    //        $.each(self.ExpenseVoucherWorkDetailsRelationVM(), function (index, val) {
    //            var workCodeval = 0;
    //            if (isNaN(val.WorkCode))
    //                workCodeval = val.WorkCode();
    //            else
    //                workCodeval = val.WorkCode;
    //            if (parseInt(workCodeval) == parseInt(item)) {
    //                ++count;
    //            }
    //            if (count > 1) {
    //                Common.DisplayError('Duplicate Work Code cannot be selected.');
    //                obj.WorkCode('');
    //                self.ExpenseVoucherWorkDetailsRelationVM.remove(val);
    //                return false;
    //            }
    //        });
    //        if (item != undefined && item != "") {
    //            Common.Ajax('GET', '/Payment/GetWorkCodeBudgetBalance', { workcodeId: obj.WorkCode }, 'json', ProjectBugGetBalanceSuccessHandler);
    //            function ProjectBugGetBalanceSuccessHandler(response) {
    //                ko.mapping.fromJS(response.WorkCodeBudget, {}, obj.WorkCodeDataVal().WorkCodeBudget);
    //                ko.mapping.fromJS(response.WorkCodeId, {}, obj.WorkCodeDataVal().WorkCodeId);
    //                ko.mapping.fromJS(response.WorkCodeDescription, {}, obj.WorkCodeDataVal().WorkCodeDescription);
    //                ko.mapping.fromJS(response.WorkAccountCode, {}, obj.WorkCodeDataVal().WorkAccountCode);
    //            }
    //            //$.each(self.WorkCodeDropDown(), function (index, val) {
    //            //    if (val.WorkId() == parseInt(item)) {
    //            //        obj.WorkCodeDataVal().WorkCodeId(val.WorkCodeId());
    //            //        obj.WorkCodeDataVal().WorkCodeDescription(val.WorkCodeDescription());
    //            //        obj.WorkCodeDataVal().WorkAccountCode(val.WorkAccountCode());
    //            //        obj.WorkCodeDataVal().WorkCodeBudget(val.WorkCodeBudget());
    //            //    }
    //            //});
    //        }
    //        else {
    //            obj.WorkCodeDataVal().WorkCodeId('');
    //            obj.WorkCodeDataVal().WorkCodeDescription('');
    //            obj.WorkCodeDataVal().WorkAccountCode('');
    //            obj.WorkCodeDataVal().WorkCodeBudget('');
    //        }
    //    });
    //    if (obj.WorkCode() != undefined) {
    //        Common.Ajax('GET', '/Payment/GetAccountCodeDropDown', { WorkCodeId: obj.WorkCode() }, 'json', AccountCodeGetSuccessHandler);
    //        function AccountCodeGetSuccessHandler(response) {
    //            if (response != null) {
    //                $.each(response, function (index, val) {
    //                    self.AccountCodeDropDown.remove(function (account) {
    //                        var configId = 0;
    //                        if (isNaN(account.ConfigurationId))
    //                            configId = account.ConfigurationId();
    //                        else
    //                            configId = account.ConfigurationId;
    //                        return configId === val.ConfigurationId
    //                    });
    //                });
    //                $.each(response, function (index, val) {
    //                    self.ExpenseVoucherDetailsVM.remove(function (account) {
    //                        var configId = 0;
    //                        if (isNaN(account.AccountHeadCode))
    //                            configId = parseInt(account.AccountHeadCode());
    //                        else
    //                            configId = parseInt(account.AccountHeadCode);
    //                        return configId === val.ConfigurationId
    //                    });
    //                });
    //                if (self.ExpenseVoucherDetailsVM().length == 0) {
    //                    self.ExpenseVoucherDetailsVM.push(new ExpenseVoucherDetails());
    //                }
    //                else {
    //                    //self.ExpenseVoucherDetailsVM.push(new ExpenseVoucherDetails());
    //                }
    //            }
    //        }
    //    }

    //    EnableDisableGSTs();
    //    //if (parseInt(expense.CheckTaxType()) == 2) {
    //    //    expense.ExpenseVoucherMasterVM().TaxApplicableType('IGST');
    //    //    expense.TaxApplicableType('IGST');
    //    //    $("#ExpenseGrid").data("kendoGrid").hideColumn(3);
    //    //    $("#ExpenseGrid").data("kendoGrid").hideColumn(4);
    //    //    $("#ExpenseGrid").data("kendoGrid").showColumn(2);
    //    //}
    //    //else {
    //    //    expense.ExpenseVoucherMasterVM().TaxApplicableType('SGST'); expense.TaxApplicableType('SGST');
    //    //    $("#ExpenseGrid").data("kendoGrid").hideColumn(2);

    //    //    $("#ExpenseGrid").data("kendoGrid").showColumn(3);
    //    //    $("#ExpenseGrid").data("kendoGrid").showColumn(4);
    //    //    //$("#ExpenseGrid").data("kendoGrid").hideColumn("SGST");
    //    //}
    //}

    //self.ProjectDropDownChanged = function (obj, event) {
    //    var depart = self.ExpenseVoucherMasterVM().DepartmentId();
    //    var ProjectID = event.currentTarget.value;
    //    //  obj.WorkCodeDataVal().WorkCodeBudget(12);
    //    Common.Ajax('GET', '/Payment/GetProjectBalance', { WorkCode: parseInt(obj.WorkCode()), ProjectId: parseInt(ProjectID), DepartId: parseInt(depart) }, 'json', ProjectBugGetSuccessHandler);
    //    function ProjectBugGetSuccessHandler(response) {
    //        ko.mapping.fromJS(response, {}, obj.WorkCodeDataVal().WorkCodeBudget);
    //    };
    //}

    //self.AccountCodeChanged = function (obj, event) {
    //    obj.AccountHeadCode.subscribe(function (item) {
    //        var count = 0;
    //        $.each(self.ExpenseVoucherDetailsVM(), function (index, val) {
    //            var Codeval = 0;
    //            if (isNaN(val.AccountHeadCode))
    //                Codeval = val.AccountHeadCode();
    //            else
    //                Codeval = val.AccountHeadCode;
    //            if (parseInt(Codeval) == parseInt(item)) {
    //                ++count;
    //            }
    //            if (count > 1) {
    //                Common.DisplayError('Duplicate Account Code cannot be selected.');
    //                obj.AccountHeadCode('');
    //                self.ExpenseVoucherDetailsVM.remove(val);
    //                return false;
    //            }
    //        });
    //    });
    //}

    //self.DeductionTypeChange = function (obj, event) {
    //    obj.DeductionMasterId.subscribe(function (item) {
    //        var count = 0;
    //        $.each(self.ExpenseDeductionVM(), function (index, val) {
    //            var Codeval = 0;
    //            if (isNaN(val.DeductionMasterId))
    //                Codeval = val.DeductionMasterId();
    //            else
    //                Codeval = val.DeductionMasterId;
    //            if (parseInt(Codeval) == parseInt(item)) {
    //                ++count;
    //            }
    //            if (count > 1) {
    //                Common.DisplayError('Duplicate Deduction Type cannot be selected.');
    //                obj.DeductionMasterId('');
    //                self.ExpenseDeductionVM.remove(val);
    //                return false;
    //            }
    //        });
    //    });
    //}

    //self.fileSelectGrid = function (elemet, event) {
    //    var files = event.target.files;// FileList object
    //    for (var i = 0, f; f = files[i]; i++) {

    //        var reader = new FileReader();

    //        reader.onload = (function (theFile) {
    //            var file_name = decodeURIComponent(theFile.name);
    //            var extension = file_name.replace(/^.*\./, '');

    //            if (extension == file_name) {
    //                extension = '';
    //            } else {
    //                extension = extension.toLowerCase();
    //            }

    //            switch (extension) {
    //                case 'pdf':
    //                    break;

    //                default:
    //                    event.preventDefault();
    //                    alertify.error("only pdf allowed");
    //                    return false;
    //            }

    //            elemet.ExpenseVoucherMasterVM().InvoicePDFPath(decodeURIComponent(theFile.name));
    //            return function (e) {
    //            };
    //        })(f);

    //    }
    //};

    //self.ExpenseVoucherMasterVM().ReferenceNumber.subscribe(function (item) {
    //    if (item != undefined && item.trim() != "") {
    //        var invoiceflag = true;
    //        Common.Ajax('GET', '/Payment/GetByReferenceNumberFMS', { ReferenceNumber: item }, 'json', ReferenceNumberDuplicateGetSuccessHandler);

    //        function ReferenceNumberDuplicateGetSuccessHandler(response) {
    //            if (!response) {
    //                self.IsDuplicateData(true);
    //                if (self.EntryType() == 'N' || (self.EntryType() == 'E' && self.ProjectType() == 'P')) {
    //                    if (expense.ExpenseVoucherMasterVM().IsApproved() != 2) {

    //                        Common.DisplayError("Reference Number already exists.");
    //                        invoiceflag = false;
    //                    }
    //                    else {
    //                        self.IsDuplicateData(false);
    //                        invoiceflag == true;
    //                    }
    //                }
    //            }
    //            else {
    //                self.IsDuplicateData(false)
    //                invoiceflag == true;
    //            }
    //        }

    //        if (invoiceflag == true && item.trim() != "") { //(self.ExpenseVoucherMasterVM().IsApproved() == null || self.ExpenseVoucherMasterVM().IsApproved() == 0 || self.ExpenseVoucherMasterVM().IsApproved() == undefined)
    //            if (item != "" && self.IsProject() == true && self.IsDuplicateData() != true && (self.ExpenseVoucherMasterVM().IsApproved() == null || self.ExpenseVoucherMasterVM().IsApproved() == 0 || self.ExpenseVoucherMasterVM().IsApproved() == undefined)) {
    //                Common.Ajax('GET', '/Payment/GetExpenseVoucherByReferenceNumber', { ReferenceNumber: item }, 'json', ProjectAccountCategoryVMSuccessHandler);
    //            }
    //            else {
    //                //expense.ExpenseVoucherMasterVM().VoucherNumber(expense.ExpenseVoucherMasterVM().VoucherNumber());
    //                //self.ExpenseVoucherDetailsVM.removeAll();
    //                //self.ExpenseVoucherDetailsVM.push(new ExpenseVoucherDetails());
    //                //self.ExpenseVoucherWorkDetailsRelationVM.removeAll();
    //                //self.ExpenseVoucherWorkDetailsRelationVM.push(new ExpenseVoucherWorkDetailsRelation());
    //                //expense.ExpenseVoucherMasterVM().ContractorVendorCode(null);
    //                //expense.ExpenseVoucherMasterVM().DepartmentId('');

    //                //expense.VendorDetails(null);
    //                //self.ExpenseVoucherMasterVM().Security('');
    //                //self.ExpenseVoucherMasterVM().MiscellaneousDeposit('');
    //                //self.ExpenseVoucherMasterVM().LabourCess('');
    //                //self.ExpenseVoucherMasterVM().OtherDeductionOrRecoveryAmount('');   
    //            }
    //        }
    //    }
    //    else {

    //    }
    //});

    //function ProjectAccountCategoryVMSuccessHandler(response) {
    //    //ko.mapping.fromJS(response.ContractorVM, {}, self.ContractorCodeDropDown);
    //    ko.mapping.fromJS(response.TDSVM, {}, self.TDSVM);

    //    if (response.ExpenseVoucherMasterVM != null && response.IsInvoiceExist == true) {
    //        if (response.IsVoucherGenerated == false) {
    //            expense.CheckProjectType(1);
    //            expense.ProjectType('P');
    //            ko.mapping.fromJS(response, {
    //                ExpenseVoucherMasterVM: ExpenseVoucherMasterMapping,
    //                ExpenseVoucherDetailsVM: ExpenseVoucherDetailsMapping,
    //                ExpenseVoucherWorkDetailsRelationVM: ExpenseVoucherWorkDetailsRelationMapping
    //            }, self);

    //            //deduction
    //            ko.mapping.fromJS(response.ExpenseDeductionVM, {}, self.ExpenseDeductionVM);

    //            if (self.ExpenseDeductionVM().length == 0 && self.EntryType() == 'E') {
    //                self.ExpenseDeductionVM.removeAll();
    //            }

    //            $('#vendorComboId').val(response.ExpenseVoucherMasterVM.ContractorVendorCode);
    //            $("#PartyNameList").data("kendoComboBox").value(response.ExpenseVoucherMasterVM.ContractorVendorCode);
    //            $("#PartyNameList1").data("kendoComboBox").value(response.ExpenseVoucherMasterVM.ContractorVendorCode);
    //            expense.ExpenseVoucherMasterVM().ContractorVendorCode(response.ExpenseVoucherMasterVM.ContractorVendorCode.toString());
    //            expense.ExpenseVoucherMasterVM().DepartmentId(response.ExpenseVoucherMasterVM.DepartmentId.toString());
    //            expense.ExpenseVoucherMasterVM().SubDepartmentId(response.ExpenseVoucherMasterVM.SubDepartmentId);

    //            ko.mapping.fromJS(response.WorkCodeVM, {}, self.WorkCodeDropDown);
    //            ko.mapping.fromJS(response.AccountCodeDropDownVM, {}, self.AccountCodeDropDown);

    //            ko.mapping.fromJS(response.VendorDetail, {}, self.VendorDetail);
    //            ko.mapping.fromJS(response.PaymentAccountTransactionVM, {}, self.PaymentAccountTransactionVM);
    //            if (self.ExpenseVoucherMasterVM().Description() == "" || self.ExpenseVoucherMasterVM().Description() == undefined
    //                || self.ExpenseVoucherMasterVM().Description() == null)
    //                self.ExpenseVoucherMasterVM().Description('-');
    //            self.VoucherCode(expense.ExpenseVoucherMasterVM().VoucherCode());
    //            if (self.EntryType() != 'V' && self.EntryType() != 'E') {
    //                if (self.EntryType() == 'R' || self.EntryType() == 'A')
    //                    self.ReEntryType("1");
    //            }
    //            if (self.ExpenseVoucherMasterVM().TaxApplicableType() == "IGST") {
    //                expense.CheckTaxType(2);
    //            }
    //            else if (self.TaxApplicableType() == "SGST") {
    //                expense.CheckTaxType(1);
    //            }
    //            EnableDisableGSTs(); EnabledGridColumnsWorkCode();
    //            $.each(self.ExpenseVoucherDetailsVM(), function (index, val) {
    //                $.each(self.AccountCodeDropDown(), function (index1, val1) {
    //                    if (val1.ConfigurationId() == val.AccountHeadCode()) {
    //                        val.LedgerName(val1.ConfigText());
    //                        return false;
    //                    }
    //                });
    //            });

    //            $.each(self.ExpenseVoucherDetailsVM(), function (index, val) {
    //                $.each(self.TDSVM(), function (index1, val1) {
    //                    if (val1.Id() == val.ITSection()) {
    //                        val.ITSectionName(val1.SectionName());
    //                        return false;
    //                    }
    //                });
    //            });

    //            self.ExpenseVoucherMasterVM().IsApproved(0);
    //            self.ExpenseVoucherMasterVM().VoucherNumber('-');

    //            ///self.EntryType('E');

    //            self.EntryType('E');
    //            self.ExpenseVoucherMasterVM().EntryType('E');

    //            BindPartyComboBox();
    //        }
    //        else {
    //            //expense.ExpenseVoucherMasterVM().VoucherNumber(expense.ExpenseVoucherMasterVM().VoucherNumber());
    //            //self.ExpenseVoucherDetailsVM.removeAll();
    //            //self.ExpenseVoucherDetailsVM.push(new ExpenseVoucherDetails());
    //            //self.ExpenseVoucherWorkDetailsRelationVM.removeAll();
    //            //self.ExpenseVoucherWorkDetailsRelationVM.push(new ExpenseVoucherWorkDetailsRelation());
    //            //expense.ExpenseVoucherMasterVM().ContractorVendorCode(null);
    //            //expense.ExpenseVoucherMasterVM().DepartmentId('');

    //            //$('#voucherDate').data("kendoDatePicker").value('');
    //            //$('#PartyNameList').data("kendoComboBox").value('');
    //            //$('#PartyNameList1').data("kendoComboBox").value('');
    //            //self.VendorDetail(new VendorDetails());

    //            //self.ExpenseVoucherMasterVM().Security('');
    //            //self.ExpenseVoucherMasterVM().MiscellaneousDeposit('');
    //            //self.ExpenseVoucherMasterVM().LabourCess('');
    //            //self.ExpenseVoucherMasterVM().OtherDeductionOrRecoveryAmount('');

    //            //self.CheckProjectType(2);
    //            //self.ExpenseVoucherMasterVM().EntryType('N');
    //            //expense.ProjectType('NP');
    //            //self.EntryType('N');

    //            self.IsDuplicateData(false);

    //            Common.DisplaySuccess("Voucher already generated.");

    //            Common.DisplayError("Invoice already generated.");
    //            self.ClearInputFields();
    //        }
    //    }
    //    else {
    //        //expense.ExpenseVoucherMasterVM().VoucherNumber(expense.ExpenseVoucherMasterVM().VoucherNumber());
    //        //self.ExpenseVoucherDetailsVM.removeAll();
    //        //self.ExpenseVoucherDetailsVM.push(new ExpenseVoucherDetails());
    //        //self.ExpenseVoucherWorkDetailsRelationVM.removeAll();
    //        //self.ExpenseVoucherWorkDetailsRelationVM.push(new ExpenseVoucherWorkDetailsRelation());
    //        //expense.ExpenseVoucherMasterVM().ContractorVendorCode(null);
    //        //expense.ExpenseVoucherMasterVM().DepartmentId('');

    //        //$('#voucherDate').data("kendoDatePicker").value('');
    //        //$('#PartyNameList').data("kendoComboBox").value('');
    //        //$('#PartyNameList1').data("kendoComboBox").value('');
    //        //self.VendorDetail(new VendorDetails());

    //        //self.ExpenseVoucherMasterVM().Security('');
    //        //self.ExpenseVoucherMasterVM().MiscellaneousDeposit('');
    //        //self.ExpenseVoucherMasterVM().LabourCess('');
    //        //self.ExpenseVoucherMasterVM().OtherDeductionOrRecoveryAmount('');

    //        //self.CheckProjectType(2);
    //        //self.ExpenseVoucherMasterVM().EntryType('N');
    //        //expense.ProjectType('NP');
    //        //self.EntryType('N');

    //        Common.DisplayError("Invoice doesn't exist.");

    //        self.ClearInputFields();
    //    }
    //}

    //self.ClearInputFields = function () {
    //    expense.ExpenseVoucherMasterVM().VoucherNumber(expense.ExpenseVoucherMasterVM().VoucherNumber());
    //    self.ExpenseVoucherDetailsVM.removeAll();
    //    self.ExpenseVoucherDetailsVM.push(new ExpenseVoucherDetails());
    //    self.ExpenseVoucherWorkDetailsRelationVM.removeAll();
    //    self.ExpenseVoucherWorkDetailsRelationVM.push(new ExpenseVoucherWorkDetailsRelation());
    //    expense.ExpenseVoucherMasterVM().ContractorVendorCode(null);
    //    expense.ExpenseVoucherMasterVM().DepartmentId('');

    //    $('#voucherDate').data("kendoDatePicker").value('');
    //    $('#PartyNameList').data("kendoComboBox").value('');
    //    $('#PartyNameList1').data("kendoComboBox").value('');
    //    self.VendorDetail(new VendorDetails());

    //    self.ExpenseVoucherMasterVM().Security('');
    //    self.ExpenseVoucherMasterVM().MiscellaneousDeposit('');
    //    self.ExpenseVoucherMasterVM().LabourCess('');
    //    self.ExpenseVoucherMasterVM().OtherDeductionOrRecoveryAmount('');

    //    self.CheckProjectType(2);
    //    self.ExpenseVoucherMasterVM().EntryType('N');
    //    expense.ProjectType('NP');
    //    self.EntryType('N');

    //    self.ExpenseDeductionVM.removeAll();
    //    self.ExpenseDeductionVM.push(new ExpenseDeduction());
    //}

    //self.ExpenseVoucherMasterVM().DepartmentId.subscribe(function (item) {
    //    var _IsProject = true;
    //    if (item != "" && !isNaN(item) && item != null) {
    //        Common.Ajax('GET', '/Payment/GetSubDepartmentListByDept', { DepartmentId: item }, 'json', SubDepartmentGetSuccessHandler);
    //        function SubDepartmentGetSuccessHandler(response) {
    //            ko.mapping.fromJS(response, {}, self.SubDepartmentDropDown);
    //        }
    //        //if (self.ExpenseVoucherMasterVM().VoucherCode() > 0) {
    //        //    self.ExpenseVoucherMasterVM().SubDepartmentId(1024);
    //        //}
    //    }
    //    //temporary
    //    if (expense.ProjectType() == "NP") {
    //        _IsProject = false;
    //        if (item != "" && !isNaN(item) && item != null) {
    //            Common.Ajax('GET', '/Payment/GetWorCodeDropDown', { DepartmentId: item, IsProject: _IsProject }, 'json', DepartmentGetSuccessHandler);
    //            function DepartmentGetSuccessHandler(response) {
    //                ko.mapping.fromJS(response, {}, self.WorkCodeDropDown);
    //            }
    //        }
    //        ////Clear All the pre Filled details of Work and Expense grid on change of Department
    //        self.ExpenseVoucherDetailsVM.removeAll();
    //        self.ExpenseVoucherDetailsVM.push(new ExpenseVoucherDetails());
    //        self.ExpenseVoucherWorkDetailsRelationVM.removeAll();
    //        self.ExpenseVoucherWorkDetailsRelationVM.push(new ExpenseVoucherWorkDetailsRelation());
    //        self.AccountCodeDropDown.removeAll();
    //        self.WorkCodeDropDown.removeAll();
    //    }

    //    //if (item == "80" && self.IsWorkCode()=="1") {
    //    //    Common.Ajax('GET', '/Payment/GetAccountCodeDropDownWithoutWorkCode', {}, 'json', BindAccountGetSuccessHandler);
    //    //    function BindAccountGetSuccessHandler(response) {
    //    //        if (response != null) {
    //    //            if (self.AccountCodeDropDown().length > 0) {
    //    //                $.each(response, function (index, val) {
    //    //                    self.AccountCodeDropDown.remove(function (account) {
    //    //                        var configId = 0;
    //    //                        if (isNaN(account.ConfigurationId))
    //    //                            configId = account.ConfigurationId();
    //    //                        else
    //    //                            configId = account.ConfigurationId;
    //    //                        return configId === val.ConfigurationId
    //    //                    });
    //    //                });
    //    //                self.AccountCodeDropDown.push.apply(self.AccountCodeDropDown, response);
    //    //            }
    //    //            else {
    //    //                ko.mapping.fromJS(response, {}, self.AccountCodeDropDown);
    //    //            }
    //    //        }
    //    //    }
    //    //}
    //});
    //self.ExpenseVoucherMasterVM().SubDepartmentId.subscribe(function (item) {
    //    var _IsProject = true;
    //    //temporary
    //    //if (expense.ProjectType() == "NP") {
    //    //    _IsProject = false;
    //    //    if (item != "" && !isNaN(item) && item != null) {
    //    //        Common.Ajax('GET', '/Payment/GetWorCodeDropDownBySubDept', { workCircleId: item, IsProject: _IsProject }, 'json', DepartmentGetSuccessHandler);
    //    //        function DepartmentGetSuccessHandler(response) {
    //    //            ko.mapping.fromJS(response, {}, self.WorkCodeDropDown);
    //    //        }
    //    //    }
    //    //    ////Clear All the pre Filled details of Work and Expense grid on change of Department
    //    //    self.ExpenseVoucherDetailsVM.removeAll();
    //    //    self.ExpenseVoucherDetailsVM.push(new ExpenseVoucherDetails());
    //    //    self.ExpenseVoucherWorkDetailsRelationVM.removeAll();
    //    //    self.ExpenseVoucherWorkDetailsRelationVM.push(new ExpenseVoucherWorkDetailsRelation());
    //    //    self.AccountCodeDropDown.removeAll();
    //    //    self.WorkCodeDropDown.removeAll();
    //    //}

    //});

    //self.CalculateAmt = function (Amount, CGST, SGST, TDS) {
    //    if (isNaN(parseFloat(Amount)))
    //        Amount = 0;
    //    if (isNaN(parseFloat(CGST)))
    //        CGST = 0;
    //    if (isNaN(parseFloat(SGST)))
    //        SGST = 0;
    //    if (isNaN(parseFloat(TDS)))
    //        TDS = 0;
    //    var CalculatedAmount = Math.round(parseFloat(Amount)) - Math.round(parseFloat(CGST)) - Math.round(parseFloat(SGST)) - Math.round(parseFloat(TDS));
    //    if (isNaN(CalculatedAmount)) { CalculatedAmount = 0; }
    //    return CalculatedAmount.toFixed(2);
    //}

    //self.SaveNetPayable = function (obj) {
    //    var amount = 0;

    //    if (self.TaxApplicableType() == "IGST") {
    //        if (!isNaN(obj.PayableAmount()) && obj.PayableAmount() != "" && obj.PayableAmount() != undefined && parseFloat(obj.PayableAmount()) > 0) {
    //            amount = parseFloat(obj.PayableAmount()) / (1 + (parseFloat(obj.IGSTPercentage()) / 100) - (parseFloat(obj.TDSPercentage()) / 100));
    //        }
    //        if (event.currentTarget.id == "txtPayableAmount") {
    //            if (isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0) {
    //                obj.PayableAmount(0); obj.TDS(0); obj.TDSPercentage(6); obj.Amount(0);
    //                obj.IGST(0); obj.IGSTPercentage(18);

    //            }
    //            else {
    //                var cIGST = (parseFloat(amount) * parseFloat(obj.IGSTPercentage())) / 100;
    //                obj.IGST(cIGST.toFixed(2));

    //                var sTDS = Math.round((parseFloat(amount) * parseFloat(obj.TDSPercentage())) / 100);
    //                obj.TDS(sTDS.toFixed(2));
    //                obj.Amount(0);
    //            }
    //        }
    //        else if (event.currentTarget.id == "txtAmount") {
    //            if (isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0) {
    //                obj.Amount(0); obj.TDS(0); obj.TDSPercentage(6);
    //                obj.IGST(0); obj.IGSTPercentage(18);
    //            }
    //            else {
    //                var cIGST = (parseFloat(obj.Amount()) * parseFloat(obj.IGSTPercentage())) / 100;
    //                obj.IGST(cIGST.toFixed(2));

    //                var sTDS = Math.round((parseFloat(obj.Amount()) * parseFloat(obj.TDSPercentage())) / 100);
    //                obj.TDS(sTDS.toFixed(2));
    //            }

    //        }

    //        else if (event.currentTarget.id == "txtIGSTAmount") {
    //            if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)
    //                && (isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)
    //            ) {
    //                obj.Amount(0); obj.TDS(0); obj.TDSPercentage(6);
    //                obj.IGST(0); obj.IGSTPercentage(18);
    //                obj.PayableAmount(0);
    //            }
    //            else {
    //                if (isNaN(obj.IGST()) || obj.IGST() == "" || obj.IGST() == undefined || parseFloat(obj.IGST()) <= 0) {
    //                    obj.IGST(0); obj.IGSTPercentage(0);
    //                }
    //                else {
    //                    var cIGSTPercentage = 0;
    //                    if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)) {
    //                        if ((isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)) {
    //                            cIGSTPercentage = 18;
    //                            obj.IGST(0);
    //                        }
    //                        else {
    //                            cIGSTPercentage = ((parseFloat(obj.IGST()) / parseFloat(amount)) * 100);
    //                        }
    //                    }
    //                    else {
    //                        //cGSTPercentage = (parseFloat(obj.Amount()) / parseFloat(obj.CGST()));
    //                        cIGSTPercentage = ((parseFloat(obj.IGST()) / parseFloat(obj.Amount())) * 100);
    //                    }


    //                    obj.IGSTPercentage(cIGSTPercentage.toFixed(2));
    //                }
    //            }
    //        }

    //        else if (event.currentTarget.id == "txtIGSTPercentage") {
    //            if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)
    //                && (isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)
    //            ) {
    //                obj.Amount(0); obj.TDS(0); obj.TDSPercentage(6);
    //                obj.IGST(0); obj.IGSTPercentage(18);
    //                obj.PayableAmount(0);
    //            }
    //            else {
    //                var cIGST = 0;
    //                if (isNaN(obj.IGSTPercentage()) || obj.IGSTPercentage() == "" || obj.IGSTPercentage() == undefined || parseFloat(obj.IGSTPercentage()) <= 0) {
    //                    obj.IGSTPercentage(0);
    //                }
    //                else {
    //                    if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)) {
    //                        if ((isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0))
    //                            cIGST = 0;
    //                        else
    //                            cIGST = (parseFloat(amount) * parseFloat(obj.IGSTPercentage())) / 100;
    //                    }
    //                    else {
    //                        cIGST = (parseFloat(obj.Amount()) * parseFloat(obj.IGSTPercentage())) / 100;
    //                    }
    //                }

    //                obj.IGST(cIGST.toFixed(2));
    //            }
    //        }

    //        else if (event.currentTarget.id == "txtTDSAmount") {
    //            if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)
    //                && (isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)
    //            ) {
    //                obj.Amount(0); obj.TDS(0); obj.TDSPercentage(6);
    //                obj.IGST(0); obj.IGSTPercentage(18);
    //                obj.PayableAmount(0);
    //            }
    //            else {
    //                if (isNaN(obj.TDS()) || obj.TDS() == "" || obj.TDS() == undefined || parseFloat(obj.TDS()) <= 0) {
    //                    obj.TDS(0); obj.TDSPercentage(0);
    //                }
    //                else {
    //                    var sTDSPercentage = 0;
    //                    if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)) {
    //                        if ((isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)) {
    //                            //sTDSPercentage = (parseFloat(obj.PayableAmount()) / parseFloat(obj.TDS()));
    //                            sTDSPercentage = 0;
    //                            obj.TDS(0);
    //                        }
    //                        else {
    //                            sTDSPercentage = ((parseFloat(obj.TDS()) / parseFloat(amount)) * 100);
    //                        }
    //                    }
    //                    else {
    //                        sTDSPercentage = ((parseFloat(obj.TDS()) / parseFloat(obj.Amount())) * 100);
    //                    }


    //                    obj.TDSPercentage(sTDSPercentage.toFixed(2));
    //                }
    //            }
    //        }

    //        else if (event.currentTarget.id == "txtTDSPercentage") {
    //            if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)
    //                && (isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)
    //            ) {
    //                obj.Amount(0); obj.TDS(0); obj.TDSPercentage(6);
    //                obj.IGST(0); obj.IGSTPercentage(18);
    //                obj.PayableAmount(0);
    //            }
    //            else {
    //                var sTDS = 0;
    //                if (isNaN(obj.TDSPercentage()) || obj.TDSPercentage() == "" || obj.TDSPercentage() == undefined || parseFloat(obj.TDSPercentage()) <= 0) {
    //                    obj.TDSPercentage(0);
    //                }
    //                else {
    //                    if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)) {
    //                        if ((isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)) {
    //                            sTDS = 0;
    //                        }
    //                        else {
    //                            sTDS = Math.round((parseFloat(amount) * parseFloat(obj.TDSPercentage())) / 100);
    //                        }
    //                    }
    //                    else {
    //                        sTDS = Math.round((parseFloat(obj.Amount()) * parseFloat(obj.TDSPercentage())) / 100);
    //                    }
    //                }

    //                obj.TDS(sTDS.toFixed(2));
    //            }
    //        }


    //        var CalculatedAmount = 0;
    //        if (event.currentTarget.id == "txtPayableAmount") {
    //            obj.Amount(amount.toFixed(2));
    //        }
    //        else {
    //            CalculatedAmount = parseFloat(obj.Amount()) + parseFloat(obj.IGST()) - parseFloat(obj.TDS());
    //            obj.PayableAmount(CalculatedAmount.toFixed(2));
    //        }

    //    }
    //    else {
    //        if (!isNaN(obj.PayableAmount()) && obj.PayableAmount() != "" && obj.PayableAmount() != undefined && parseFloat(obj.PayableAmount()) > 0) {
    //            amount = parseFloat(obj.PayableAmount()) / (1 + (parseFloat(obj.CGSTPercentage()) / 100) + (parseFloat(obj.SGSTPercentage()) / 100) - (parseFloat(obj.TDSPercentage()) / 100));
    //        }

    //        if (event.currentTarget.id == "txtPayableAmount") {
    //            if (isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0) {
    //                obj.PayableAmount(0); obj.TDS(0); obj.TDSPercentage(6); obj.Amount(0);
    //                obj.CGST(0); obj.CGSTPercentage(9);
    //                obj.SGST(0); obj.SGSTPercentage(9);
    //            }
    //            else {
    //                var cGST = Math.round((parseFloat(amount) * parseFloat(obj.CGSTPercentage())) / 100);
    //                obj.CGST(cGST.toFixed(2));

    //                var sGST = Math.round((parseFloat(amount) * parseFloat(obj.SGSTPercentage())) / 100);
    //                obj.SGST(sGST.toFixed(2));

    //                var sTDS = Math.round((parseFloat(amount) * parseFloat(obj.TDSPercentage())) / 100);
    //                obj.TDS(sTDS.toFixed(2));
    //                obj.Amount(0);
    //            }
    //        }
    //        else if (event.currentTarget.id == "txtAmount") {
    //            if (isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0) {
    //                obj.Amount(0); obj.TDS(0); obj.TDSPercentage(6);
    //                obj.CGST(0); obj.CGSTPercentage(9);
    //                obj.SGST(0); obj.SGSTPercentage(9);
    //            }
    //            else {
    //                var cGST = Math.round((parseFloat(obj.Amount()) * parseFloat(obj.CGSTPercentage())) / 100);
    //                obj.CGST(cGST.toFixed(2));

    //                var sGST = Math.round((parseFloat(obj.Amount()) * parseFloat(obj.SGSTPercentage())) / 100);
    //                obj.SGST(sGST.toFixed(2));

    //                var sTDS = Math.round((parseFloat(obj.Amount()) * parseFloat(obj.TDSPercentage())) / 100);
    //                obj.TDS(sTDS.toFixed(2));
    //            }
    //        }
    //        else if (event.currentTarget.id == "txtCGSTAmount") {
    //            if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)
    //                && (isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)
    //            ) {
    //                obj.Amount(0); obj.TDS(0); obj.TDSPercentage(6);
    //                obj.CGST(0); obj.CGSTPercentage(9);
    //                obj.SGST(0); obj.SGSTPercentage(9);
    //                obj.PayableAmount(0);
    //            }
    //            else {
    //                if (isNaN(obj.CGST()) || obj.CGST() == "" || obj.CGST() == undefined || parseFloat(obj.CGST()) <= 0) {
    //                    obj.CGST(0); obj.CGSTPercentage(0);
    //                }
    //                else {
    //                    var cGSTPercentage = 0;
    //                    if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)) {
    //                        if ((isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)) {
    //                            cGSTPercentage = 9;
    //                            obj.CGST(0);
    //                        }
    //                        else {
    //                            cGSTPercentage = ((parseFloat(obj.CGST()) / parseFloat(amount)) * 100);
    //                        }
    //                    }
    //                    else {
    //                        //cGSTPercentage = (parseFloat(obj.Amount()) / parseFloat(obj.CGST()));
    //                        cGSTPercentage = ((parseFloat(obj.CGST()) / parseFloat(obj.Amount())) * 100);
    //                    }


    //                    obj.CGSTPercentage(cGSTPercentage.toFixed(2));
    //                }
    //            }
    //        }
    //        else if (event.currentTarget.id == "txtCGSTPercentage") {
    //            if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)
    //                && (isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)
    //            ) {
    //                obj.Amount(0); obj.TDS(0); obj.TDSPercentage(6);
    //                obj.CGST(0); obj.CGSTPercentage(9);
    //                obj.SGST(0); obj.SGSTPercentage(9); obj.PayableAmount(0);
    //            }
    //            else {
    //                var cGST = 0;
    //                if (isNaN(obj.CGSTPercentage()) || obj.CGSTPercentage() == "" || obj.CGSTPercentage() == undefined || parseFloat(obj.CGSTPercentage()) <= 0) {
    //                    obj.CGSTPercentage(0);
    //                }
    //                else {
    //                    if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)) {
    //                        if ((isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0))
    //                            cGST = 0;
    //                        else
    //                            cGST = Math.round((parseFloat(amount) * parseFloat(obj.CGSTPercentage())) / 100);
    //                    }
    //                    else {
    //                        cGST = Math.round((parseFloat(obj.Amount()) * parseFloat(obj.CGSTPercentage())) / 100);
    //                    }
    //                }

    //                obj.CGST(cGST.toFixed(2));
    //            }
    //        }
    //        else if (event.currentTarget.id == "txtSGSTAmount") {
    //            if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)
    //                && (isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)
    //            ) {
    //                obj.Amount(0); obj.TDS(0); obj.TDSPercentage(6);
    //                obj.CGST(0); obj.CGSTPercentage(9);
    //                obj.SGST(0); obj.SGSTPercentage(9);
    //                obj.PayableAmount(0);
    //            }
    //            else {
    //                if (isNaN(obj.SGST()) || obj.SGST() == "" || obj.SGST() == undefined || parseFloat(obj.SGST()) <= 0) {
    //                    obj.SGST(0); obj.SGSTPercentage(0);
    //                }
    //                else {
    //                    var sGSTPercentage = 0;
    //                    if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)) {
    //                        if ((isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)) {
    //                            // sGSTPercentage = (parseFloat(obj.PayableAmount()) / parseFloat(obj.SGST()));
    //                            sGSTPercentage = 9;
    //                            obj.SGST(0);
    //                        }
    //                        else {
    //                            sGSTPercentage = ((parseFloat(obj.SGST()) / parseFloat(amount)) * 100);
    //                        }
    //                    }
    //                    else {
    //                        sGSTPercentage = ((parseFloat(obj.SGST()) / parseFloat(obj.Amount())) * 100);
    //                    }


    //                    obj.SGSTPercentage(sGSTPercentage.toFixed(2));
    //                }
    //            }
    //        }
    //        else if (event.currentTarget.id == "txtSGSTPercentage") {
    //            if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)
    //                && (isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)
    //            ) {
    //                obj.Amount(0); obj.TDS(0); obj.TDSPercentage(6);
    //                obj.CGST(0); obj.CGSTPercentage(9);
    //                obj.SGST(0); obj.SGSTPercentage(9); obj.PayableAmount(0);
    //            }
    //            else {
    //                var sGST = 0;
    //                if (isNaN(obj.SGSTPercentage()) || obj.SGSTPercentage() == "" || obj.SGSTPercentage() == undefined || parseFloat(obj.SGSTPercentage()) <= 0) {
    //                    obj.SGSTPercentage(0);
    //                }
    //                else {
    //                    if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)) {
    //                        if ((isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)) {
    //                            sGST = 0;
    //                        }
    //                        else {
    //                            sGST = Math.round((parseFloat(amount) * parseFloat(obj.SGSTPercentage())) / 100);
    //                        }
    //                    }
    //                    else {
    //                        sGST = Math.round((parseFloat(obj.Amount()) * parseFloat(obj.SGSTPercentage())) / 100);
    //                    }
    //                }

    //                obj.SGST(sGST.toFixed(2));
    //            }
    //        }
    //        ////
    //        else if (event.currentTarget.id == "txtTDSAmount") {
    //            if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)
    //                && (isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)
    //            ) {
    //                obj.Amount(0); obj.TDS(0); obj.TDSPercentage(6);
    //                obj.CGST(0); obj.CGSTPercentage(9);
    //                obj.SGST(0); obj.SGSTPercentage(9);
    //                obj.PayableAmount(0);
    //            }
    //            else {
    //                if (isNaN(obj.TDS()) || obj.TDS() == "" || obj.TDS() == undefined || parseFloat(obj.TDS()) <= 0) {
    //                    obj.TDS(0); obj.TDSPercentage(0);
    //                }
    //                else {
    //                    var sTDSPercentage = 0;
    //                    if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)) {
    //                        if ((isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)) {
    //                            //sTDSPercentage = (parseFloat(obj.PayableAmount()) / parseFloat(obj.TDS()));
    //                            sTDSPercentage = 0;
    //                            obj.TDS(0);
    //                        }
    //                        else {
    //                            sTDSPercentage = ((parseFloat(obj.TDS()) / parseFloat(amount)) * 100);
    //                        }
    //                    }
    //                    else {
    //                        sTDSPercentage = ((parseFloat(obj.TDS()) / parseFloat(obj.Amount())) * 100);
    //                    }


    //                    obj.TDSPercentage(sTDSPercentage.toFixed(2));
    //                }
    //            }
    //        }
    //        else if (event.currentTarget.id == "txtTDSPercentage") {
    //            if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)
    //                && (isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)
    //            ) {
    //                obj.Amount(0); obj.TDS(0); obj.TDSPercentage(6);
    //                obj.CGST(0); obj.CGSTPercentage(9);
    //                obj.SGST(0); obj.SGSTPercentage(9); obj.PayableAmount(0);
    //            }
    //            else {
    //                var sTDS = 0;
    //                if (isNaN(obj.TDSPercentage()) || obj.TDSPercentage() == "" || obj.TDSPercentage() == undefined || parseFloat(obj.TDSPercentage()) <= 0) {
    //                    obj.TDSPercentage(0);
    //                }
    //                else {
    //                    if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)) {
    //                        if ((isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)) {
    //                            sTDS = 0;
    //                        }
    //                        else {
    //                            sTDS = Math.round((parseFloat(amount) * parseFloat(obj.TDSPercentage())) / 100);
    //                        }
    //                    }
    //                    else {
    //                        sTDS = Math.round((parseFloat(obj.Amount()) * parseFloat(obj.TDSPercentage())) / 100);
    //                    }
    //                }

    //                obj.TDS(sTDS.toFixed(2));
    //            }
    //        }

    //        ////
    //        var CalculatedAmount = 0;
    //        if (event.currentTarget.id == "txtPayableAmount") {
    //            obj.Amount(amount.toFixed(2));
    //        }
    //        else {
    //            CalculatedAmount = parseFloat(obj.Amount()) + parseFloat(obj.CGST()) + parseFloat(obj.SGST()) - parseFloat(obj.TDS());
    //            obj.PayableAmount(CalculatedAmount.toFixed(2));
    //        }
    //    }
    //}




    //self.SaveData = function () {
    //    if ($("#ExpenseVoucher").validationEngine('validate', { validateNonVisibleFields: false })) {
    //        var isSave = 0;
    //        if (self.EntryType() == 'N' || (self.EntryType() == 'E' && self.ProjectType() == 'P')) {

    //        }
    //        else {
    //            self.IsDuplicateData(false);
    //        }
    //        if (self.IsDuplicateData() == true) {
    //            isSave = 3;
    //            window.location.hash = true + "$" + "0" + "$" + isSave;
    //            window.location.href = "/Payment/ManageExpenseVoucher" + window.location.hash;

    //            return false;
    //        }
    //        else {
    //            if (self.ExpenseVoucherDetailsVM().length > 0) {
    //                self.ExpenseVoucherWorkDetailsRelationVM.push.apply(self.ExpenseVoucherWorkDetailsRelationVM, self.RemovedExpenseVoucherWorkDetailsRelationVM());
    //                var url = '/Payment/CreateExpenseVoucher';
    //                if (self.ExpenseVoucherMasterVM().VoucherCode() != undefined && self.ExpenseVoucherMasterVM().VoucherCode() != null && self.ExpenseVoucherMasterVM().VoucherCode() != "") {

    //                    if (new Date((self.ExpenseVoucherMasterVM().VoucherDate())) == 'Invalid Date' && self.ExpenseVoucherMasterVM().VoucherDate() != null) {
    //                        self.ExpenseVoucherMasterVM().VoucherDate(new Date(parseInt(self.ExpenseVoucherMasterVM().VoucherDate().replace(/(^.*\()|([+-].*$)/g, ''))));
    //                    }
    //                    if (new Date((self.ExpenseVoucherMasterVM().CreatedOn())) == 'Invalid Date' && self.ExpenseVoucherMasterVM().CreatedOn() != null) {
    //                        self.ExpenseVoucherMasterVM().CreatedOn(new Date(parseInt(self.ExpenseVoucherMasterVM().CreatedOn().replace(/(^.*\()|([+-].*$)/g, ''))));
    //                    }

    //                    if (new Date((self.ExpenseVoucherMasterVM().ModifiedOn())) == 'Invalid Date' && self.ExpenseVoucherMasterVM().ModifiedOn() != null) {
    //                        self.ExpenseVoucherMasterVM().ModifiedOn(new Date(parseInt(self.ExpenseVoucherMasterVM().ModifiedOn().replace(/(^.*\()|([+-].*$)/g, ''))));
    //                    }

    //                    var amount = 0; var NetPayableamount = 0;
    //                    $.each(self.ExpenseVoucherDetailsVM(), function (index, val) {
    //                        if (new Date(val.CreatedOn()) == 'Invalid Date' && val.CreatedOn() != null) {
    //                            val.CreatedOn(new Date(parseInt(val.CreatedOn().replace(/(^.*\()|([+-].*$)/g, ''))));
    //                        }
    //                    })

    //                    $.each(self.ExpenseVoucherWorkDetailsRelationVM(), function (index, val) {
    //                        if (val.CreatedOn() != undefined) {
    //                            if (new Date(val.CreatedOn()) == 'Invalid Date' && val.CreatedOn() != null) {
    //                                val.CreatedOn(new Date(parseInt(val.CreatedOn().replace(/(^.*\()|([+-].*$)/g, ''))));
    //                            }
    //                        }
    //                    })
    //                }

    //                if (new Date((self.ExpenseVoucherMasterVM().VoucherDate())) == 'Invalid Date' && self.ExpenseVoucherMasterVM().VoucherDate() != null) {
    //                    self.ExpenseVoucherMasterVM().VoucherDate(new Date(parseInt(self.ExpenseVoucherMasterVM().VoucherDate().replace(/(^.*\()|([+-].*$)/g, ''))));
    //                }

    //                self.ExpenseVoucherMasterVM().ProjectType(self.ProjectType());
    //                if (self.ExpenseVoucherMasterVM().ProjectType() == 'P') {
    //                    self.ExpenseVoucherMasterVM().TypeEntry('N');
    //                }
    //                self.ExpenseVoucherMasterVM().TypeEntry(expense.EntryType());

    //                var amount = 0; var NetPayableamount = 0;
    //                var isValidate = 1;
    //                $.each(self.ExpenseVoucherDetailsVM(), function (index, val) {
    //                    if (parseInt(val.Amount()) <= 0 || parseInt(val.PayableAmount()) <= 0) {
    //                        Common.DisplayError("Net Payable Amount and Base Amount should be greater than zero.");
    //                        isValidate = 0;
    //                        return false;
    //                    }
    //                    amount = parseInt(amount) + parseInt(val.Amount());
    //                    //NetPayableamount = parseInt(NetPayableamount) + parseInt(val.PayableAmount());  come from disbaled field now on 8 may 2019
    //                })
    //                self.ExpenseVoucherMasterVM().NetPayable(self.ExpenseDetailTotalAmount());
    //                //added on 9th Feb 2021
    //                self.ExpenseVoucherMasterVM().TDSTotal(self.ExpenseDetailTotalTDSValue());
    //                self.ExpenseVoucherMasterVM().OtherDeductionTotal(self.ExpenseDetailOtherDeductionValue());
    //                NetPayableamount = self.ExpenseDetailTotalAmount();

    //                var WorkCodeAmount = 0;
    //                // $.each(self.ExpenseVoucherWorkDetailsRelationVM(), function (index, val) {
    //                WorkCodeAmount = expense.ExpenseVoucherWorkDetailsRelationVM()[0].WorkCodeDataVal().WorkCodeBudget(); //parseFloat(val.WorkCodeAmount);
    //                //})

    //                if (parseFloat(WorkCodeAmount) < parseFloat(NetPayableamount)) {
    //                    Common.DisplayError("Net Payable Amount shouldn't greater than Balance Amount.");
    //                    isValidate = 0;
    //                    return false;
    //                }

    //                if (isValidate == 1) {
    //                    self.ExpenseVoucherMasterVM().NetPayable(NetPayableamount);
    //                    self.ExpenseVoucherMasterVM().Amount(amount);
    //                    self.ExpenseVoucherMasterVM().IsActive(true);

    //                    self.ExpenseVoucherMasterVM().IsApproved(parseInt(sent_for_approval));
    //                    self.ExpenseVoucherMasterVM().TypeEntry(expense.ExpenseVoucherMasterVM().EntryType());

    //                    if (expense.IsWorkCode() == "2") {
    //                        self.ExpenseVoucherMasterVM().IsWorkCode(false);
    //                        self.ExpenseVoucherWorkDetailsRelationVM(null);
    //                    }
    //                    else {
    //                        self.ExpenseVoucherMasterVM().IsWorkCode(true);
    //                    }


    //                    var dataToPost = ko.toJSON({
    //                        ExpenseVoucherDetailsVM: self.ExpenseVoucherDetailsVM,
    //                        ExpenseVoucherMasterVM: self.ExpenseVoucherMasterVM,
    //                        ExpenseVoucherWorkDetailsRelationVM: self.ExpenseVoucherWorkDetailsRelationVM,
    //                        ExpenseDeductionVM: self.ExpenseDeductionVM
    //                    });
    //                    Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', successAccountSaveHandler);
    //                }
    //            }
    //            else
    //                Common.DisplayError("Add an Expense First.");
    //        }
    //    }
    //    else {
    //        $("#ExpenseVoucher").validationEngine({});
    //    }
    //}

    //function successAccountSaveHandler(response) {
    //    var isSave = 0;
    //    if (response.ExpenseVoucherMasterVM != null) {
    //        isSave = 2;
    //        $("#ParentID").val(response.ExpenseVoucherMasterVM.VoucherCode);
    //        $("#ExpenseVoucher").submit();
    //        $("#ExpenseGrid").data("kendoGrid").dataSource.read();
    //    }
    //    if (isSave == 2) {
    //        window.location.hash = true + "$" + response.ExpenseVoucherMasterVM.VoucherNumber + "$" + isSave;
    //        window.location.href = "/Payment/ManageExpenseVoucher" + window.location.hash;
    //    }
    //}

    //self.CancelData = function () {
    //    window.location.href = "/";
    //}

    //function checkValidation() {
    //    for (var i = 0; i < self.ExpenseVoucherDetailsVM().length; i++) {
    //        var details = self.ExpenseVoucherDetailsVM()[i];
    //        if (details.ServiceCode() == undefined || details.AccountHeadCode() == undefined || details.Amount() == undefined) {
    //            var gridR = $("#grid").data("kendoGrid");
    //            var dataSource = gridR.dataSource;
    //            var items = dataSource.data().length;
    //            var pageSize = dataSource.pageSize();
    //            var pageNum = parseInt((i + 1) / pageSize) + 1;
    //            dataSource.page(pageNum);
    //            return true;
    //        }
    //    }
    //    return false;
    //}

    //self.EditExpense = function (expense) {
    //    expense.Is_Visible(true);
    //}

    //self.CancelExpense = function (expense) {
    //    expense.Is_Visible(false);
    //}

    //self.DeleteExpense = function (expense) {
    //    if (expense.AccountCode() != undefined || expense.AccountCode() != null || expense.AccountCode() != "") {
    //        expense.IsActive(false);
    //        self.RemovedExpenseVoucherDetailsVM.push(expense);
    //        self.ExpenseVoucherDetailsVM.remove(expense);
    //    }
    //    else {
    //        self.ExpenseVoucherDetailsVM.remove(expense);
    //    }
    //}

    //self.CancelData = function (expense) {
    //    window.location.href = "/Payment/ManageExpenseVoucher";
    //}
    //self.ResetData = function (expense) {
    //    window.location.href = "/Payment/ManageExpenseVoucher";
    //}

    //self.EditWorkCode = function (workCode) {
    //    workCode.Is_Visible(true);
    //}

    //self.CancelWorkCode = function (workCode) {
    //    workCode.Is_Visible(false);
    //}

    //self.DeleteWorkCode = function (workCode) {
    //    if (workCode.WorkCode() != undefined && workCode.WorkCode() != null && workCode.WorkCode() != "") {
    //        Common.Ajax('GET', '/Payment/GetAccountCodeDropDown', { WorkCodeId: workCode.WorkCode() }, 'json', AccountCodeGetSuccessHandler);
    //        function AccountCodeGetSuccessHandler(response) {
    //            var IsExist = false;
    //            ko.utils.arrayForEach(response, function (item) {
    //                $.each(self.ExpenseVoucherDetailsVM(), function (num, value) {
    //                    if (value.AccountCode() == item.ConfigText) {
    //                        IsExist = true;
    //                        return false;
    //                    }
    //                });
    //            });

    //            if (!IsExist) {
    //                workCode.IsActive(false);
    //                self.RemovedExpenseVoucherWorkDetailsRelationVM.push(workCode);
    //                self.ExpenseVoucherWorkDetailsRelationVM.remove(workCode);
    //                $.each(response, function (index, val) {
    //                    self.AccountCodeDropDown.remove(function (account) {
    //                        var configId = 0;
    //                        if (isNaN(account.ConfigurationId))
    //                            configId = account.ConfigurationId();
    //                        else
    //                            configId = account.ConfigurationId;
    //                        return configId === val.ConfigurationId
    //                    });
    //                });
    //            }
    //            else {
    //                Common.DisplayError('Delete All the related Expenses First.');
    //            }
    //        }
    //    }
    //    else {
    //        self.ExpenseVoucherWorkDetailsRelationVM.remove(workCode);
    //    }
    //}

    //self.Approved = function () {
    //    $('#SetRemarkPopUp').modal('show');
    //    self.ExpenseVoucherMasterVM().IsApproved(parseInt(approved));
    //    self.ExpenseVoucherMasterVM().EntryType(self.EntryType());
    //    self.ExpenseVoucherMasterVM().ApprovedBy(parseInt(UserId));
    //}

    //self.Rejected = function () {
    //    $('#SetRemarkPopUp').modal('show');
    //    self.ExpenseVoucherMasterVM().IsApproved(parseInt(rejected));
    //    self.ExpenseVoucherMasterVM().ApprovedBy(parseInt(UserId));

    //}

    //self.ApprovalRejeciton = function () {
    //    if ($("#ExpenseVoucher").validationEngine('validate', { validateNonVisibleFields: false })) {
    //        var url = '/Payment/CreateExpenseVoucher';
    //        self.ExpenseVoucherMasterVM().Remarks($("#txtRemark").val().toString());
    //        if (self.ExpenseVoucherMasterVM().VoucherCode() != undefined && self.ExpenseVoucherMasterVM().VoucherCode() != null && self.ExpenseVoucherMasterVM().VoucherCode() != "") {
    //            if (new Date((self.ExpenseVoucherMasterVM().VoucherDate())) == 'Invalid Date' && self.ExpenseVoucherMasterVM().VoucherDate() != null) {
    //                self.ExpenseVoucherMasterVM().VoucherDate(new Date(parseInt(self.ExpenseVoucherMasterVM().VoucherDate().replace(/(^.*\()|([+-].*$)/g, ''))));
    //            }
    //            if (new Date((self.ExpenseVoucherMasterVM().CreatedOn())) == 'Invalid Date' && self.ExpenseVoucherMasterVM().CreatedOn() != null) {
    //                self.ExpenseVoucherMasterVM().CreatedOn(new Date(parseInt(self.ExpenseVoucherMasterVM().CreatedOn().replace(/(^.*\()|([+-].*$)/g, ''))));
    //                // self.VoucherApprovalHistoryVM().CreatedOn(new Date(parseInt(self.ExpenseVoucherMasterVM().CreatedOn().replace(/(^.*\()|([+-].*$)/g, ''))));

    //            }
    //            var amount = 0; var NetPayableamount = 0;
    //            $.each(self.ExpenseVoucherDetailsVM(), function (index, val) {
    //                if (new Date(val.CreatedOn()) == 'Invalid Date' && val.CreatedOn() != null) {
    //                    val.CreatedOn(new Date(parseInt(val.CreatedOn().replace(/(^.*\()|([+-].*$)/g, ''))));
    //                }
    //            })
    //        }

    //        var amount = 0; var NetPayableamount = 0;

    //        $.each(self.ExpenseVoucherDetailsVM(), function (index, val) {
    //            amount = parseInt(amount) + parseInt(val.Amount());
    //        })
    //        self.ExpenseVoucherMasterVM().Amount(amount);
    //        self.ExpenseVoucherMasterVM().IsActive(true);


    //        // History
    //        //self.VoucherApprovalHistoryVM().VoucherCode(self.ExpenseVoucherMasterVM().VoucherCode());
    //        //self.VoucherApprovalHistoryVM().EntryType(expense.ExpenseVoucherMasterVM().EntryType());
    //        //self.VoucherApprovalHistoryVM().Remark(expense.ExpenseVoucherMasterVM().Remarks());
    //        //self.VoucherApprovalHistoryVM().Status(parseInt(self.ExpenseVoucherMasterVM().IsApproved()));
    //        // History

    //        var dataToPost = ko.toJSON({
    //            ExpenseVoucherDetailsVM: self.ExpenseVoucherDetailsVM,
    //            ExpenseVoucherMasterVM: self.ExpenseVoucherMasterVM,
    //            ExpenseVoucherWorkDetailsRelationVM: self.ExpenseVoucherWorkDetailsRelationVM,
    //            ExpenseDeductionVM: self.ExpenseDeductionVM

    //        });
    //        Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', successApproveRejectSaveHandler);
    //        var ApprovedReject = self.ExpenseVoucherMasterVM().IsApproved();
    //        function successApproveRejectSaveHandler(response) {
    //            if (response.ExpenseVoucherMasterVM != null) {
    //                $("#ExpenseGrid").data("kendoGrid").dataSource.read();
    //                window.location.hash = true + "$" + response.ExpenseVoucherMasterVM.VoucherNumber + "$" + ApprovedReject;
    //                window.location.href = "/Payment/ManageExpenseVoucher" + window.location.hash;
    //            }
    //            else
    //                Common.DisplayError('Error Occured. Please Contact Admin.');
    //        }
    //    }
    //    else {
    //        $("#ExpenseVoucher").validationEngine({});
    //    }
    //}

    //self.ReEntryTypeSave = function () {
    //    if (self.SelectedRadionButton() == null
    //        || self.SelectedRadionButton == undefined
    //        || self.SelectedRadionButton == '') {
    //        Common.DisplayError('Select Reverse or Adjust Entry.');
    //        return;
    //    }


    //    if (self.ExpenseVoucherMasterVM().VoucherCode() == '0') {
    //        self.SaveData();
    //    }
    //}

    ////self.CheckTaxType.subscribe(function (data) {
    ////    if (data == 2) {
    ////        self.ExpenseVoucherMasterVM().IGSTOrSGST('IGST');
    ////        self.IGSTOrSGST('IGST');
    ////        $("#ExpenseGrid").data("kendoGrid").hideColumn("CGST");
    ////        $("#ExpenseGrid").data("kendoGrid").hideColumn("SGST");

    ////    }
    ////    else {
    ////        self.ExpenseVoucherMasterVM().IGSTOrSGST('SGST'); self.IGSTOrSGST('SGST');
    ////        $("#ExpenseGrid").data("kendoGrid").hideColumn("IGST");
    ////        $("#ExpenseGrid").data("kendoGrid").hideColumn("SGST");
    ////    }
    ////})

    //self.CheckProjectType.subscribe(function (data) {
    //    var _IsProject = true;
    //    if (data == 2) {
    //        _IsProject = false;
    //    }

    //    var DepartmentID = expense.ExpenseVoucherMasterVM().DepartmentId();

    //    if (DepartmentID != null && DepartmentID != undefined && DepartmentID != '') {
    //        //if (SubDepartmentID != "" && !isNaN(SubDepartmentID)) {
    //        //    Common.Ajax('GET', '/Payment/GetWorCodeDropDownBySubDept', { workCircleId: item, IsProject: _IsProject }, 'json', DepartmentGetSuccessHandler);
    //        //    function DepartmentGetSuccessHandler(response) {
    //        //        ko.mapping.fromJS(response, {}, self.WorkCodeDropDown);
    //        //    }
    //        //}
    //        //else {
    //        //    Common.Ajax('GET', '/Payment/GetWorCodeDropDown', { DepartmentId: DepartmentID, IsProject: _IsProject }, 'json', DepartmentGetSuccessHandler);
    //        //    function DepartmentGetSuccessHandler(response) {
    //        //        ko.mapping.fromJS(response, {}, self.WorkCodeDropDown);
    //        //    }
    //        //}
    //        Common.Ajax('GET', '/Payment/GetWorCodeDropDown', { DepartmentId: DepartmentID, IsProject: _IsProject }, 'json', DepartmentGetSuccessHandler);
    //        function DepartmentGetSuccessHandler(response) {
    //            ko.mapping.fromJS(response, {}, self.WorkCodeDropDown);
    //        }
    //    }
    //    else {
    //        self.ExpenseVoucherDetailsVM.removeAll();
    //        self.ExpenseVoucherDetailsVM.push(new ExpenseVoucherDetails());
    //        self.ExpenseVoucherWorkDetailsRelationVM.removeAll();
    //        self.ExpenseVoucherWorkDetailsRelationVM.push(new ExpenseVoucherWorkDetailsRelation());
    //        self.AccountCodeDropDown.removeAll();
    //        self.WorkCodeDropDown.removeAll();

    //        if (_IsProject = false) {
    //            Common.DisplayError("Select Department First.");
    //        }
    //    }

    //})

    //self.IsWorkCode.subscribe(function (data) {

    //    if (expense.EntryType() == 'N') {
    //        self.AccountCodeDropDown.removeAll();
    //        self.ExpenseVoucherDetailsVM.removeAll();
    //        self.ExpenseVoucherDetailsVM.push(new ExpenseVoucherDetails());
    //        self.ExpenseVoucherWorkDetailsRelationVM.removeAll();
    //        self.ExpenseVoucherWorkDetailsRelationVM.push(new ExpenseVoucherWorkDetailsRelation());
    //    }

    //    if (data == 2) {
    //        Common.Ajax('GET', '/Payment/GetAccountCodeDropDownWithoutWorkCode', {}, 'json', AccountGetSuccessHandler);
    //        function AccountGetSuccessHandler(response) {
    //            if (response != null) {
    //                if (self.AccountCodeDropDown().length > 0) {
    //                    $.each(response, function (index, val) {
    //                        self.AccountCodeDropDown.remove(function (account) {
    //                            var configId = 0;
    //                            if (isNaN(account.ConfigurationId))
    //                                configId = account.ConfigurationId();
    //                            else
    //                                configId = account.ConfigurationId;
    //                            return configId === val.ConfigurationId
    //                        });
    //                    });
    //                    self.AccountCodeDropDown.push.apply(self.AccountCodeDropDown, response);
    //                }
    //                else {
    //                    ko.mapping.fromJS(response, {}, self.AccountCodeDropDown);
    //                }
    //            }
    //        }

    //    }
    //})


    //self.ReEntryType.subscribe(function (data) {
    //    self.ExpenseVoucherMasterVM().InvoicePDFPath('');
    //    if (data == 2) {
    //        self.SelectedRadionButton(2);
    //        self.IsView(true); self.EntryType('A');
    //        self.ExpenseVoucherMasterVM().EntryType('A');
    //        $.each(self.ExpenseVoucherDetailsVM(), function (index, val) {
    //            self.ExpenseVoucherDetailsVM()[index].ID(0);
    //            self.ExpenseVoucherDetailsVM()[index].VoucherCode(0);
    //            self.ExpenseVoucherDetailsVM()[index].CreatedBy('');
    //            self.ExpenseVoucherDetailsVM()[index].CreatedOn('');
    //            self.ExpenseVoucherDetailsVM()[index].Description('Adjust Entry for Expense Voucher Number :' + self.ExpenseVoucherMasterVM().VoucherNumber());
    //        });

    //        self.ExpenseVoucherMasterVM().VoucherDate(new Date());
    //        self.ExpenseVoucherMasterVM().CreatedOn(new Date());
    //        self.ExpenseVoucherMasterVM().Description("Adjustment Entry for Expense Voucher Number :" + self.ExpenseVoucherMasterVM().VoucherNumber());
    //        self.ExpenseVoucherMasterVM().ReferenceVoucherCode(self.VoucherCode());
    //        self.ExpenseVoucherMasterVM().VoucherCode(0);
    //        self.ExpenseVoucherMasterVM().IsApproved('');
    //        self.ExpenseVoucherMasterVM().ApprovedBy(null);
    //    }
    //    else {
    //        self.SelectedRadionButton(1);
    //        self.IsView(true); self.EntryType('R');
    //        self.ExpenseVoucherMasterVM().EntryType('R');

    //        $.each(self.ExpenseVoucherDetailsVM(), function (index, val) {
    //            credit = 0;
    //            self.ExpenseVoucherDetailsVM()[index].ID(0);
    //            self.ExpenseVoucherDetailsVM()[index].VoucherCode(0);

    //            self.ExpenseVoucherDetailsVM()[index].CreatedBy('');
    //            self.ExpenseVoucherDetailsVM()[index].CreatedOn('');
    //            self.ExpenseVoucherDetailsVM()[index].Description('Reverse Entry for Expense Voucher Number :' + self.ExpenseVoucherMasterVM().VoucherNumber());
    //        });
    //        self.ExpenseVoucherMasterVM().VoucherDate(new Date());
    //        self.ExpenseVoucherMasterVM().CreatedOn(new Date());
    //        self.ExpenseVoucherMasterVM().Description("Reverse Entry for voucher Number :" + self.ExpenseVoucherMasterVM().VoucherNumber());
    //        self.ExpenseVoucherMasterVM().ReferenceVoucherCode(self.VoucherCode());
    //        self.ExpenseVoucherMasterVM().VoucherCode(0);
    //        self.ExpenseVoucherMasterVM().IsApproved('');
    //        self.ExpenseVoucherMasterVM().ApprovedBy(null);
    //    }

    //})

    //self.GetExpDeductionDetails = function (expId) {
    //    $.ajax({
    //        type: "POST",
    //        dataType: "Json",
    //        url: '/Payment/GetExpenseDeductionList',
    //        data: JSON.stringify({ ExpId: expId }),
    //        contentType: 'application/json; charset=utf-8',
    //        success: function (response) {
    //            ko.mapping.fromJS(response, {}, self.ExpenseDeductionVM);
    //            if (self.ExpenseDeductionVM != null) {
    //                if (self.ExpenseDeductionVM().length == 0 && (self.VoucherCode() == undefined || self.VoucherCode() == 0)) {
    //                    self.ExpenseDeductionVM.removeAll();
    //                    if (self.EntryType() == 'N') {
    //                        self.ExpenseDeductionVM.push(new ExpenseDeduction());
    //                    }
    //                }
    //            }

    //        }
    //    });
    //}
    ////self.GetExpDeductionDetails(self.VoucherCode());
    //self.addDeduction = function (item) {
    //    if (item != undefined && self.ExpenseDeductionVM().length > 0) {
    //        if (item.DeductionMasterId() != undefined && item.Reason() != undefined && item.DeductionAmount() != 0 && item.DeductionAmount() > 0 && item.DeductionAmount() != undefined) {
    //            var data = { DeductionMasterId: null, DeductionAmount: "0", Reason: "", DeductionId: 0 };
    //            self.ExpenseDeductionVM.push(new ExpenseDeduction(data));
    //        }
    //        else {
    //            return alertify.error("Please fill deduction Detail");
    //        }
    //    }
    //    //else {
    //    //    self.OtherDeductionList.push(new OtherDeduction());
    //    //}
    //};

    //self.removeDeduction = function () {
    //    self.ExpenseDeductionVM.remove(this);
    //};

    //self.isaddDeduction = function (index) {
    //    if (self.ExpenseDeductionVM().length == 1 || self.ExpenseDeductionVM().length == (index + 1))
    //        return true;
    //    return false;
    //}

    //self.isremoveDeduction = function (index) {
    //    if (self.ExpenseDeductionVM().length == 1)
    //        return false;
    //    else
    //        return true;
    //}

    //added by skumar
    self.BindDropDownDepartment = function () {
        jQuery("#ddlDepartment").kendoDropDownList({
            "select": DepartmentSelectEvent,
            //"change": DepartmentChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetDropDownDepartmentListAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true,
                "filter": [], "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text",
            "filter": "contains",
            "dataValueField": "Id",
            "optionLabel": "--select--"
        });
    }

    function DepartmentSelectEvent(e) {
        var flag = e.dataItem.IsDivisionExist;
        //alert(flag);
        if (flag != undefined && flag == true) {
            self.IsDivisionExist(true);
        }
        else {
            self.IsDivisionExist(false);
        }
        //self.BindComboBoxWorkCode();
    }

    function DepartmentChangeEvent(e) {
        e.preventDefault();
        alert("DepartmentChangeEvent");
        //var item = e.sender._cascadedValue;
        //var challanTypeId = viewModel.Challan().ChallanTypeId();
        //var actionType = viewModel.Challan().IsRegistered() == false ? "UnRegistered" : "Registered";

        //if (item != undefined && item != '' && item != null) {
        //    Common.Ajax('GET', '/Challan/GetApplicantDetailForChallanById', { ActionType: actionType, ChallanTypeId: challanTypeId, Rid: item }, 'json', PropertyBindingSuccessHandler);
        //    function PropertyBindingSuccessHandler(response) {
        //        ko.mapping.fromJS(response, {}, viewModel.Challan);
        //        $('#SectorId').data("kendoDropDownList").value(response.Sector_Id);
        //        $('#BlockId').data("kendoDropDownList").value(response.Block_Id);
        //        $('#DepartmentId').data("kendoDropDownList").value(response.Department_Id);
        //        //jQuery("#ReceiptHeadAmountKendoGrid").data("kendoGrid").dataSource.read();//read temp challan data
        //        //self.BindReceiptHeadDropDownList(); //bind receipt head

        //        //kendo.ui.progress(windowWidget, false);
        //    }
        //}
        //else {
        //    //kendo.ui.progress(windowWidget, false);
        //}
    };

    self.BindDropDownDivision = function () {
        jQuery("#ddlDivision").kendoDropDownList({
            //"change": DivisionChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetDropDownDivisionListAsDataSource", "data": FilterDivisionByDepartmentId } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true,
                "filter": [], "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text",
            "filter": "contains",
            "dataValueField": "Id",
            "optionLabel": "--select--",
            "cascadeFrom": "ddlDepartment",
            "cascadeFromField": "TypeId"
        });
    };

    function FilterDivisionByDepartmentId() {
        if (self.IsDivisionExist() == true) {
            return { RefId: expense.ExpenseVoucherMasterVM().DepartmentId() }
        }
        else {
            return { RefId: 0 }
        }
    }

    self.BindDropDownWorkCode = function () {
        jQuery("#ddl-work-code").kendoDropDownList({
            "select": WorkCodeSelectEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetDropDownWorkCodeListAsDataSource"} },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true,
                "filter": [], "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "WorkCodeId",
            "filter": "contains",
            "dataValueField": "WorkId",
            "optionLabel": "--select--",
            //"cascadeFrom": "ddlDepartment",
            //"cascadeFromField": "TypeId"
        });
    };

    //self.WorkCodeSelectEvent = function (e) {
    //    alert("select dropdown");
    //};

    function WorkCodeSelectEvent(e) {
        //alert("select dropdown");
        self.WorkCodeVM().WorkCodeDescription(e.dataItem.WorkCodeDescription);
        self.WorkCodeVM().WorkCodeBudget(e.dataItem.WorkCodeBudget);
    }

    self.WorkCodeVM().WorkCodeId.subscribe(function (e) {
        self.BindDropDownProject();
    });

    self.BindDropDownProject = function () {
        jQuery("#ddl-project").kendoDropDownList({
            "select": ProjectSelectEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetProjectInfoDetailAsDataSource" }, },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true,
                "filter": [], "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "ProjectJobCode",
            "filter": "contains",
            "dataValueField": "ProjectId",
            "optionLabel": "--select--",
            //"cascadeFrom": "ddl-work-code",
            //"cascadeFromField": "WorkCodeId"
        });
    };

    function ProjectSelectEvent(e) {
        self.ProjectInfoVM().ProjectName(e.dataItem.ProjectName);
        self.ProjectInfoVM().ProjectBudget(e.dataItem.ProjectBudget);
    }

    function FilterProjectType() {
        return {
            WorkCodeId: $("#ddl-work-code").val()
        }
    }

    self.BindDropDownAccountCode = function () {
        jQuery("#ddl-account").kendoDropDownList({
            //"change": DivisionChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetAccountCodeDetailAsDataSource" }, },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true,
                "filter": [], "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "LedgerName",
            "filter": "contains",
            "dataValueField": "LedgerId",
            "optionLabel": "--select--",
            //"cascadeFrom": "ddl-work-code",
            //"cascadeFromField": "WorkCodeId"
        });
    };

    self.BindDropDownTDS = function () {
        jQuery("#ddl-it-section").kendoDropDownList({
            //"change": DivisionChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetTaxDeductionCodeAsDataSource" }, },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true,
                "filter": [], "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "SectionCode",
            "filter": "contains",
            "dataValueField": "Id",
            "optionLabel": "--select--",
            //"cascadeFrom": "ddl-work-code",
            //"cascadeFromField": "WorkCodeId"
        });
    };

    self.BindDropDownDeduction = function () {
        jQuery("#ddl-deduction").kendoDropDownList({
            "select": DeductionSelectEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetDeductionDetailAsDataSource" }, },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true,
                "filter": [], "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "DeductionName",
            "filter": "contains",
            "dataValueField": "DeductionId",
            "optionLabel": "--select--",
            //"cascadeFrom": "ddl-work-code",
            //"cascadeFromField": "WorkCodeId"
        });
    };

    function DeductionSelectEvent(e) {
        self.ExDeductionVM().DeductionName(e.dataItem.DeductionName);
    }

    self.BindComboBoxPartyName = function () {
        jQuery("#comboPartyName").kendoComboBox({
            "select": PartyNameSelectEvent,
            //"dataBound": onDataBound,
            //"filtering": OnFiltering,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetExpensePartyDetailsAsDataSource", "data": FilterVendorId } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "PartyWithCode",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "PartyId",
            "placeholder": "--Select Party--"
        });
    };

    function PartyNameSelectEvent(e) {
        if (this.dataItem(e.item) != undefined) {
            expense.ExpenseVoucherMasterVM().ContractorVendorCode(this.dataItem(e.item).PartyId);
            expense.VendorDetail().BankName(this.dataItem(e.item).BankName == "" || this.dataItem(e.item).BankName == null || this.dataItem(e.item).BankName == undefined ? '-' : this.dataItem(e.item).BankName);
            expense.VendorDetail().PartyAcno(this.dataItem(e.item).PartyAcno == null ? '-' : this.dataItem(e.item).PartyAcno);
            expense.VendorDetail().IFSCode(this.dataItem(e.item).IFSCode == null ? '-' : this.dataItem(e.item).IFSCode);
            expense.VendorDetail().GSTNo(this.dataItem(e.item).GSTNo == null ? '-' : this.dataItem(e.item).GSTNo);
            expense.VendorDetail().PanNo(this.dataItem(e.item).PanNo == null ? '-' : this.dataItem(e.item).PanNo);
            expense.VendorDetail().PartyName(this.dataItem(e.item).PartyName == null ? '-' : this.dataItem(e.item).PartyName);
            expense.VendorDetail().PartyAddress(this.dataItem(e.item).CorrespondenceAddress == null ? '-' : this.dataItem(e.item).CorrespondenceAddress);

            expense.VendorDetail().PartyId(this.dataItem(e.item).PartyId == null ? '-' : this.dataItem(e.item).PartyId);

            expense.ExpenseVoucherMasterVM().PartyId(expense.VendorDetail().PartyId());

            //BindPartyComboBox();
        }
        else {
            expense.ExpenseVoucherMasterVM().ContractorVendorCode("");
            expense.VendorDetail().BankName("");
            expense.VendorDetail().PartyAcno("");
            expense.VendorDetail().IFSCode("");
            expense.VendorDetail().GSTNo("");
            expense.VendorDetail().PanNo("");
            expense.VendorDetail().PartyName("");
            expense.VendorDetail().PartyAddress("");

            expense.VendorDetail().PartyId("");

            expense.ExpenseVoucherMasterVM().PartyId(expense.VendorDetail().PartyId());
            ////$("#PartyNameList").data("kendoComboBox").value("");
        }
    }

    //self.BindComboBoxWorkCode = function () {
    //    jQuery("#k-combobox-workcode").kendoComboBox({
    //        "select": WorkCodeSelectEvent,
    //        //"dataBound": onDataBound,
    //        //"filtering": OnFiltering,
    //        "dataSource": {
    //            "type": "aspnetmvc-ajax",
    //            "transport": { "read": { "url": "/Payment/GetDropDownWorkCodeListAsDataSource", "data": FilterWorkCodeById } },
    //            "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
    //            "schema": { "data": "Data", "total": "Total" }
    //        },
    //        "dataTextField": "WorkCodeId",
    //        "dataValueField": "WorkCodeId",
    //        "filter": "contains",
    //        "height": 290,
    //        "minLength": 3,
    //        "placeholder": "Select Work Code"
    //    });
    //};

    //function WorkCodeSelectEvent(e) {
    //    self.ExpenseVoucherWorkDetailsRelationVM.removeAll();
    //    self.ExpenseVoucherWorkDetailsRelationVM.push(e.dataItem);
    //    self.ExpenseVoucherWorkDetailsRelationVM()[0].WorkCodeDataVal(e.dataItem);
    //    //self.WorkCodeDataVal(e.dataItem);
    //}

    function FilterWorkCodeById() {
        return {
            RefId: expense.ExpenseVoucherMasterVM().DepartmentId
        }
    }
}

