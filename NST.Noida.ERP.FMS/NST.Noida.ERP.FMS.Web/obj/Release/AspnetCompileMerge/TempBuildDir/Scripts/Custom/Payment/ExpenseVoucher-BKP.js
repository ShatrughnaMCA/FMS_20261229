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
    self.TypeEntry = ko.observable("N");
    self.TaxApplicableType = ko.observable();

    self.ProjectType = ko.observable("NP");
    self.Security = ko.observable();
    self.MiscellaneousDeposit = ko.observable();
    self.LabourCess = ko.observable();
    self.OtherDeductionOrRecoveryAmount = ko.observable();
    self.CGSTOutput = ko.observable();
    self.SGSTOutput = ko.observable();
    self.IGSTOutput = ko.observable();
    self.ProjectID = ko.observable();
    self.EntryType = ko.observable("N");
    self.IsWorkCode = ko.observable(); // WorkCode/WithoutWorkCode
    self.SubDepartmentId = ko.observable(0); //added on 2nd feb 2021
    self.TDSTotal = ko.observable();
    self.OtherDeductionTotal = ko.observable();
    self.VoucherTypeId = ko.observable(1);
    self.ProjectOrderTypeId = ko.observable(6);
    self.FYCode = ko.observable("2022-23");
    self.DivisionRegisterNo = ko.observable();
    self.CentralAccountRegisterNo = ko.observable();

    self.GrossAmount = ko.observable();
    self.TotalGST = ko.observable();
    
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

    self.GrossAmount = ko.observable();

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

var WorkCodeDetails = function () {
    var self = this;
    self.WorkCodeId = ko.observable();
    self.WorkCodeDescription = ko.observable();
    self.WorkAccountCode = ko.observable();
    self.WorkCodeBudget = ko.observable();
    self.ExpenseAmount = ko.observable();
    //self.ProjectID = ko.observable();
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

    self.WorkCodeDataVal = ko.observable(new WorkCodeDetails());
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
    self.ExpenseVoucherMasterVM = ko.observable(new ExpenseVoucherMaster());
    self.ExpenseVoucherHistoryVM = ko.observable(new ExpenseVoucherHistory());

    self.VendorDetail = ko.observable(new VendorDetails());
    self.WorkCodeDetail = ko.observable(new WorkCodeDetails());

    self.ExpenseVoucherDetailsVM = ko.observableArray([]);
    self.ExpenseVoucherDetailsVM.push(new ExpenseVoucherDetails());

    self.ExpenseDeductionVM = ko.observableArray([]);
    self.ExpenseDeductionVM.push(new ExpenseDeduction());

    self.ExpenseVoucherWorkDetailsRelationVM = ko.observableArray([]);
    self.ExpenseVoucherWorkDetailsRelationVM.push(new ExpenseVoucherWorkDetailsRelation());

    self.TDSVM = ko.observableArray([]);
    self.DeductionDropdown = ko.observableArray([]);

    self.IsApprover = ko.observable(false);
    self.CheckTaxType = ko.observable("1");

    self.VoucherCode = ko.observable();

    self.IsDuplicateData = ko.observable();
    self.IsWorkCode = ko.observable("1"); // WorkCode/WithoutWorkCode
    self.TaxApplicableType = ko.observable();
    
    self.WorkCodeDropDown = ko.observableArray([]);

    self.DepartmentDropDown = ko.observableArray([]);
    self.SubDepartmentDropDown = ko.observableArray([]); //added on 2nd feb 2021
    self.AccountCodeDropDown = ko.observableArray([]);
    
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

    self.InitializeBasicInfo = function (vcode) {
        if (vcode != undefined && vcode != null && vcode != "" && vcode > 0) {
            self.IsApprover(true);
            self.GetExpenseVoucherDetailByVoucherCode(vcode);
        }
        else {
            self.IsApprover(false);
            self.BindDepartmentDropDown();
            self.BindPartyComboBox();
            self.BindTDSHead();
            self.BindDeductionDropDown();
        }
        self.HideShowGridColumns();
    }

    //Department Drop Down
    self.BindDepartmentDropDown = function () {
        Common.Ajax('GET', '/Payment/GetDepartmentDropDown', {}, 'json', DepartmentGetSuccessHandler);
        function DepartmentGetSuccessHandler(response) {
            ko.mapping.fromJS(response, {}, self.DepartmentDropDown);
        }
    }

    self.BindDeductionDropDown = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/Payment/GetOtherDeductionTypeList',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.DeductionDropdown);
            }
        });
    }

    self.ExpenseVoucherMasterVM().DepartmentId.subscribe(function (item) {
        var _IsProject = true;
        if (item != "" && !isNaN(item) && item != null) {
            Common.Ajax('GET', '/Payment/GetSubDepartmentListByDept', { DepartmentId: item }, 'json', SubDepartmentGetSuccessHandler);
            function SubDepartmentGetSuccessHandler(response) {
                ko.mapping.fromJS(response, {}, self.SubDepartmentDropDown);
            }
        }
        else {
            self.SubDepartmentDropDown.removeAll();
        }
        //temporary
        if (item != "" && !isNaN(item) && item != null) {
            Common.Ajax('GET', '/Payment/GetWorCodeDropDown', { DepartmentId: item, IsProject: false }, 'json', DepartmentGetSuccessHandler);
            function DepartmentGetSuccessHandler(response) {
                ko.mapping.fromJS(response, {}, self.WorkCodeDropDown);
            }
        }
        ////Clear All the pre Filled details of Work and Expense grid on change of Department
        self.ExpenseVoucherDetailsVM.removeAll();
        self.ExpenseVoucherDetailsVM.push(new ExpenseVoucherDetails());
        self.ExpenseVoucherWorkDetailsRelationVM.removeAll();
        self.ExpenseVoucherWorkDetailsRelationVM.push(new ExpenseVoucherWorkDetailsRelation());
        self.AccountCodeDropDown.removeAll();
        self.WorkCodeDropDown.removeAll();
    });

    self.BindPartyComboBox = function () {
        jQuery("#PartyNameList").kendoComboBox({
            //"select": self.PartyNameSelectEvent,
            "change": self.PartyNameChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetExpensePartyDetailsAsDataSource", "data": FilterVendorId } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "PartyWithCode",
            "dataValueField": "PartyId",
            //"template": "<label>#=PartyName# [#=PartyCode#]</label>",
            "filter": "contains",
            "height": 290, "minLength": 3,
            "placeholder": "--Select Party--"
        });
    }

    self.FilterVoucherCode = function () {
        return { PartyId: expense.ExpenseVoucherMasterVM().PartyId() };
    }

    self.PartyNameChangeEvent = function (e, vm) {
        if (self.ExpenseVoucherMasterVM().ContractorVendorCode() != "" && self.ExpenseVoucherMasterVM().ContractorVendorCode() != undefined) {
            ko.mapping.fromJS(e.sender.dataSource._data.find(d => d.PartyId == e.sender._cascadedValue), {}, self.VendorDetail);
            expense.ExpenseVoucherMasterVM().PartyId(e.sender._cascadedValue);
        }
        else {
            self.VendorDetail().BankName("");
            self.VendorDetail().PartyAcno("");
            self.VendorDetail().IFSCode("");
            self.VendorDetail().GSTNo("");
            self.VendorDetail().PanNo("");
            self.VendorDetail().PartyAddress("");
            self.VendorDetail().PartyName("");
            self.VendorDetail().PartyId("");
            self.VendorDetail().LedgerId("");
            self.VendorDetail().PayAmount("");
            self.ExpenseVoucherMasterVM().PartyId('');
            self.ExpenseVoucherMasterVM().ContractorVendorCode('');
            jQuery("#PartyNameList").data("kendoComboBox").dataSource.read();
        }
    }

    self.IsWorkCode.subscribe(function (data) {
        if (data == 2) {
            self.WorkCodeDropDown.removeAll();
            self.ExpenseVoucherWorkDetailsRelationVM.removeAll();
            self.ExpenseVoucherWorkDetailsRelationVM.push(new ExpenseVoucherWorkDetailsRelation());
            //bind account head by workcode id
            Common.Ajax('GET', '/Payment/GetAccountCodeDropDown', { WorkCodeId: 0 }, 'json', AccountCodeGetSuccessHandler);
            function AccountCodeGetSuccessHandler(response) {
                if (response != null) {
                    self.AccountCodeDropDown.removeAll();
                    ko.mapping.fromJS(response, {}, self.AccountCodeDropDown);
                }
            }
        }
        else {
            var item = self.ExpenseVoucherMasterVM().DepartmentId();
            Common.Ajax('GET', '/Payment/GetWorCodeDropDown', { DepartmentId: item, IsProject: false }, 'json', DepartmentGetSuccessHandler);
            function DepartmentGetSuccessHandler(response) {
                ko.mapping.fromJS(response, {}, self.WorkCodeDropDown);
            }
        }
    })

    self.WorkCodeChangeEvent = function (obj, event) {
        obj.WorkCode.subscribe(function (item) {
            if (item != undefined && item != "") {

                // bind budget and balance by workcode id
                Common.Ajax('GET', '/Payment/GetWorkCodeBudgetBalance', { workcodeId: item }, 'json', ProjectBugGetBalanceSuccessHandler);
                function ProjectBugGetBalanceSuccessHandler(response) {
                    ko.mapping.fromJS(response.WorkCodeBudget, {}, obj.WorkCodeDataVal().WorkCodeBudget);
                    ko.mapping.fromJS(response.WorkCodeId, {}, obj.WorkCodeDataVal().WorkCodeId);
                    ko.mapping.fromJS(response.WorkCodeDescription, {}, obj.WorkCodeDataVal().WorkCodeDescription);
                    ko.mapping.fromJS(response.WorkAccountCode, {}, obj.WorkCodeDataVal().WorkAccountCode);
                    ko.mapping.fromJS(response.ExpenseAmount, {}, obj.WorkCodeDataVal().ExpenseAmount);
                }

                //bind account head by workcode id
                Common.Ajax('GET', '/Payment/GetAccountCodeDropDown', { WorkCodeId: item }, 'json', AccountCodeGetSuccessHandler);
                function AccountCodeGetSuccessHandler(response) {
                    if (response != null) {
                        self.AccountCodeDropDown.removeAll();
                        ko.mapping.fromJS(response, {}, self.AccountCodeDropDown);

                        if (self.ExpenseVoucherDetailsVM().length == 0) {
                            self.ExpenseVoucherDetailsVM.push(new ExpenseVoucherDetails());
                        }
                    }
                }
            }
            else {
                obj.WorkCodeDataVal().WorkCodeId('');
                obj.WorkCodeDataVal().WorkCodeDescription('');
                obj.WorkCodeDataVal().WorkAccountCode('');
                obj.WorkCodeDataVal().WorkCodeBudget('');
                obj.WorkCodeDataVal().ExpenseAmount('');
            }
        });
    }

    self.BindTDSHead = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/Payment/GetTaxDeductionCodeAsDataSource',
            success: function (response) {
                ko.mapping.fromJS(response.Data, {}, self.TDSVM);
            }
        });
    }
    self.TDSChangeEvent = function (obj, value) {
        obj.ITSection.subscribe(function (item) {
            $.each(self.TDSVM(), function (index, val) {
                if (val.Id() == item) {
                    obj.TDSPercentage(val.TDSRate());
                    var amount = 0;
                    /// TDS Rate
                    if (self.TaxApplicableType() == "IGST") {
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

                    if (self.TaxApplicableType() == "IGST") {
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

    self.CheckTaxType.subscribe(function (item) {      
        self.HideShowGridColumns(item);
    });

    self.HideShowGridColumns = function (taxtype) {
        var item = (taxtype == undefined || taxtype == null || taxtype == "") ? 1 : taxtype;
        if (parseInt(self.CheckTaxType()) == 2) {
            expense.ExpenseVoucherMasterVM().TaxApplicableType('IGST');
            expense.TaxApplicableType('IGST');

            $("#ExpenseGrid").data("kendoGrid").hideColumn(4);
            $("#ExpenseGrid").data("kendoGrid").hideColumn(5);
            $("#ExpenseGrid").data("kendoGrid").showColumn(3);
        }
        else {
            expense.ExpenseVoucherMasterVM().TaxApplicableType('SGST');
            expense.TaxApplicableType('SGST');
            $("#ExpenseGrid").data("kendoGrid").hideColumn(3);

            $("#ExpenseGrid").data("kendoGrid").showColumn(4);
            $("#ExpenseGrid").data("kendoGrid").showColumn(5);
        }

        if (expense.IsApprover()) {
            $("#ExpenseGrid").data("kendoGrid").hideColumn(7);
            $("#DeductionGrid").data("kendoGrid").hideColumn(3);
        }
        else {
            $("#ExpenseGrid").data("kendoGrid").showColumn(7);
            $("#DeductionGrid").data("kendoGrid").showColumn(3);
        }
    }

    self.OtherDeduction = ko.computed(function () {
        var security = 0; var miscellenous = 0; var labourcss = 0; var otherdeduction = 0;
        var cgstOutput = 0; var sgstOutput = 0; var igstOutput = 0;

        if (isNaN(self.ExpenseVoucherMasterVM().CGSTOutput()) || self.ExpenseVoucherMasterVM().CGSTOutput() == null || self.ExpenseVoucherMasterVM().CGSTOutput() == undefined) {
            cgstOutput = 0;
        }
        else {
            cgstOutput = self.ExpenseVoucherMasterVM().CGSTOutput();
        }


        if (isNaN(self.ExpenseVoucherMasterVM().SGSTOutput()) || self.ExpenseVoucherMasterVM().SGSTOutput() == null || self.ExpenseVoucherMasterVM().SGSTOutput() == undefined) {
            sgstOutput = 0;
        } else {
            sgstOutput = self.ExpenseVoucherMasterVM().SGSTOutput();
        }
        if (isNaN(self.ExpenseVoucherMasterVM().IGSTOutput()) || self.ExpenseVoucherMasterVM().IGSTOutput() == null || self.ExpenseVoucherMasterVM().IGSTOutput() == undefined) { igstOutput = 0; }
        else {
            igstOutput = self.ExpenseVoucherMasterVM().IGSTOutput();
        }
        var sum = parseFloat(0);
        if (!isNaN(self.ExpenseVoucherMasterVM().Security())) { security = self.ExpenseVoucherMasterVM().Security(); }
        if (!isNaN(self.ExpenseVoucherMasterVM().LabourCess())) { labourcss = self.ExpenseVoucherMasterVM().LabourCess(); }
        if (!isNaN(self.ExpenseVoucherMasterVM().MiscellaneousDeposit())) { miscellenous = self.ExpenseVoucherMasterVM().MiscellaneousDeposit(); }
        if (!isNaN(self.ExpenseVoucherMasterVM().OtherDeductionOrRecoveryAmount())) { otherdeduction = self.ExpenseVoucherMasterVM().OtherDeductionOrRecoveryAmount(); }
        sum = parseFloat(security) + parseFloat(miscellenous) + parseFloat(labourcss) + parseFloat(otherdeduction);

        if (!isNaN(sgstOutput)) { sgstOutput = sgstOutput; }
        if (!isNaN(cgstOutput)) { cgstOutput = cgstOutput; }
        if (!isNaN(igstOutput)) { igstOutput = igstOutput; }
        sum += parseFloat(cgstOutput) + parseFloat(sgstOutput) + parseFloat(igstOutput);


        //if (!isNaN(self.ExpenseVoucherMasterVM().CGSTOutput()) && self.ExpenseVoucherMasterVM().CGSTOutput() != null && !isNaN(self.ExpenseVoucherMasterVM().SGSTOutput()) && self.ExpenseVoucherMasterVM().SGSTOutput() != null && !isNaN(self.ExpenseVoucherMasterVM().IGSTOutput()) && self.ExpenseVoucherMasterVM().IGSTOutput() != null)
        //    sum += parseFloat(self.ExpenseVoucherMasterVM().CGSTOutput()) + parseFloat(self.ExpenseVoucherMasterVM().SGSTOutput()) + parseFloat(self.ExpenseVoucherMasterVM().IGSTOutput());


        if (isNaN(sum)) { sum = ''; }

        return sum;
    });
    self.ExpenseDetailTotalAmount = ko.computed(function () {
        var sum = parseFloat(0);
        var Otherdeduction = parseFloat(0);
        var valueT = parseFloat(0);
        var valueTax = parseFloat(0);
        var valueTDS = parseFloat(0);
        var valueGross = parseFloat(0);
        var valueOtherDed = parseFloat(0);
        var arr = self.ExpenseVoucherDetailsVM();
        var arrDed = self.ExpenseDeductionVM();
        for (var i = 0; i < arr.length; i++) {

            if (!isNaN(arr[i].Amount())) {
                sum += parseFloat(arr[i].Amount());
                valueT += parseFloat(arr[i].Amount());
            }

            if (arr[i].CGST() != null && arr[i].CGST() != undefined && arr[i].SGST() != null && arr[i].SGST() != undefined) {
                if (arr[i].CGST() != null && arr[i].CGST() != undefined) {
                    if (!isNaN(arr[i].CGST())) {
                        sum += parseFloat(arr[i].CGST());
                        valueTax += parseFloat(arr[i].CGST());
                    }
                }

                if (arr[i].SGST() != null && arr[i].SGST() != undefined) {
                    if (!isNaN(arr[i].SGST())) {
                        sum += parseFloat(arr[i].SGST());
                        valueTax += parseFloat(arr[i].SGST());
                    }
                }
            }

            if (arr[i].IGST() != null && arr[i].IGST() != undefined) {
                if (!isNaN(arr[i].IGST())) {
                    sum += parseFloat(arr[i].IGST());
                    valueTax += parseFloat(arr[i].IGST());
                }
            }

            if (!isNaN(arr[i].TDS())) {
                sum -= parseFloat(arr[i].TDS());
                valueTDS += parseFloat(arr[i].TDS());
            }
        }
        if (!isNaN(self.OtherDeduction()) && self.OtherDeduction() != '') {
            sum -= parseFloat(self.OtherDeduction());

        }
        if (arrDed != null) {
            for (var i = 0; i < arrDed.length; i++) {
                if (!isNaN(arrDed[i].DeductionAmount())) {
                    sum -= parseFloat(arrDed[i].DeductionAmount());
                    valueOtherDed += parseFloat(arrDed[i].DeductionAmount());
                }
            }
        }
        valueGross = valueT + valueTax;

        //else { self.OtherDeduction(Otherdeduction); }
        sum = parseFloat(sum).toFixed(2);
        ko.mapping.fromJS(sum, {}, self.ExpenseDetailTotalAmount);
        ko.mapping.fromJS(valueT, {}, self.ExpenseDetailTotalTaxableValue);
        ko.mapping.fromJS(valueTax, {}, self.ExpenseDetailTotalGSTValue);
        ko.mapping.fromJS(valueTDS, {}, self.ExpenseDetailTotalTDSValue);
        ko.mapping.fromJS(valueOtherDed, {}, self.ExpenseDetailOtherDeductionValue);
        ko.mapping.fromJS(valueGross, {}, self.ExpenseDetailGrossValue);

        self.ExpenseVoucherMasterVM().GrossAmount(valueGross);
        self.ExpenseVoucherMasterVM().Amount(valueT);
        self.ExpenseVoucherMasterVM().NetPayable(sum);
        self.ExpenseVoucherMasterVM().TDSTotal(valueTDS);
        self.ExpenseVoucherMasterVM().TotalGST(valueTax);
        self.ExpenseVoucherMasterVM().OtherDeductionTotal(valueOtherDed);
       
        return sum;
    }, this);

    self.addNewExpense = function () {
        self.ExpenseVoucherDetailsVM.push(new ExpenseVoucherDetails());
    }

    //get voucher detail by voucher code for view and approval
    self.GetExpenseVoucherDetailByVoucherCode = function (VoucherID) {
        Common.Ajax('GET', '/Payment/GetExpenseVoucher', { VoucherCode: VoucherID }, 'json', self.GetVoucherDetailSuccessResponse);
    }

    self.GetVoucherDetailSuccessResponse = function(response) {
        ko.mapping.fromJS(response.TDSVM, {}, self.TDSVM);

        if (response.ExpenseVoucherMasterVM != null) {
            
            expense.IsApprover(true);

            ko.mapping.fromJS(response, {
                ExpenseVoucherMasterVM: ExpenseVoucherMasterMapping,
                ExpenseVoucherDetailsVM: ExpenseVoucherDetailsMapping,
                ExpenseVoucherWorkDetailsRelationVM: ExpenseVoucherWorkDetailsRelationMapping
            }, self);

            //deduction
            ko.mapping.fromJS(response.ExpenseDeductionVM, {}, self.ExpenseDeductionVM);
            if (self.ExpenseDeductionVM().length == 0) {
                self.ExpenseDeductionVM.removeAll();
            }

            $("#PartyNameList").data("kendoComboBox").value(response.ExpenseVoucherMasterVM.ContractorVendorCode);
            
            self.ExpenseVoucherMasterVM().SubDepartmentId(response.ExpenseVoucherMasterVM.SubDepartmentId);

            //if (response.ExpenseVoucherWorkDetailsRelationVM != null && response.ExpenseVoucherWorkDetailsRelationVM != undefined)

            if (response.ExpenseVoucherWorkDetailsRelationVM.length > 0) // WorkCode/WithoutWorkCode
                ko.mapping.fromJS(response.ExpenseVoucherWorkDetailsRelationVM[0].WorkCodeDataVal, {}, self.ExpenseVoucherWorkDetailsRelationVM()[0].WorkCodeDataVal)

            ko.mapping.fromJS(response.WorkCodeVM, {}, self.WorkCodeDropDown);

            ko.mapping.fromJS(response.AccountCodeDropDownVM, {}, self.AccountCodeDropDown);

            ko.mapping.fromJS(response.VendorDetail, {}, self.VendorDetail);

            if (self.ExpenseVoucherMasterVM().Description() == "" || self.ExpenseVoucherMasterVM().Description() == undefined || self.ExpenseVoucherMasterVM().Description() == null)
                self.ExpenseVoucherMasterVM().Description('-');

            self.PaymentAccountTransactionRevVM.sort(function (l, r) {
                return l.ModifiedDebit() == null ? 1 : 0;
            });

            self.VoucherCode(expense.ExpenseVoucherMasterVM().VoucherCode());
           
            if (self.ExpenseVoucherMasterVM().TaxApplicableType() == "IGST") {
                expense.CheckTaxType(2);
            }
            else if (self.TaxApplicableType() == "SGST") {
                expense.CheckTaxType(1);
            }
            
            if (self.ExpenseVoucherMasterVM().IsWorkCode() == true) {
                expense.IsWorkCode(1);
            }
            else { expense.IsWorkCode(2); }  // WorkCode/WithoutWorkCode

            $.each(self.ExpenseVoucherDetailsVM(), function (index, val) {
                $.each(self.AccountCodeDropDown(), function (index1, val1) {
                    if (val1.ConfigurationId() == val.AccountHeadCode()) {
                        val.LedgerName(val1.ConfigText());
                        return false;
                    }
                });
            });

            $.each(self.ExpenseVoucherDetailsVM(), function (index, val) {
                $.each(self.TDSVM(), function (index1, val1) {
                    if (val1.Id() == val.ITSection()) {
                        val.ITSectionName(val1.SectionName());
                        return false;
                    }
                });
            });
        }
        else {
            expense.ExpenseVoucherMasterVM().VoucherNumber(expense.ExpenseVoucherMasterVM().VoucherNumber());
            self.ExpenseVoucherDetailsVM.removeAll();
            self.ExpenseVoucherDetailsVM.push(new ExpenseVoucherDetails());
            self.ExpenseVoucherWorkDetailsRelationVM.removeAll();
            self.ExpenseVoucherWorkDetailsRelationVM.push(new ExpenseVoucherWorkDetailsRelation());

            self.ExpenseVoucherMasterVM().Security('');
            self.ExpenseVoucherMasterVM().MiscellaneousDeposit('');
            self.ExpenseVoucherMasterVM().LabourCess('');
            self.ExpenseVoucherMasterVM().OtherDeductionOrRecoveryAmount('');
            self.ExpenseDeductionVM.removeAll();
            self.ExpenseDeductionVM.push(new ExpenseDeduction());
        }
    }

    self.AccountCodeChangeEvent = function (obj, event) {
        obj.AccountHeadCode.subscribe(function (item) {
            var count = 0;
            $.each(self.ExpenseVoucherDetailsVM(), function (index, val) {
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
                    self.ExpenseVoucherDetailsVM.remove(val);
                    return false;
                }
            });
        });
    }

    self.DeductionTypeChangeEvent = function (obj, event) {
        obj.DeductionMasterId.subscribe(function (item) {
            if (item != "" && item != undefined && item != null) {
                var count = 0;
                var ddl = expense.DeductionDropdown().find(f => f.ConfigurationId() == item);
                $.each(self.ExpenseDeductionVM(), function (index, val) {
                    var Codeval = 0;
                    if (isNaN(val.DeductionMasterId)) {
                        Codeval = val.DeductionMasterId();
                        var edvm = self.ExpenseDeductionVM().find(a => a.DeductionMasterId() == item);
                        edvm.DeductionName(ddl.ConfigText());
                        edvm.Reason(ddl.ConfigText());
                    }
                    else
                        Codeval = val.DeductionMasterId;
                    if (parseInt(Codeval) == parseInt(item)) {
                        ++count;
                    }
                    if (count > 1) {
                        Common.DisplayError('Duplicate Deduction Type cannot be selected.');
                        obj.DeductionMasterId('');
                        self.ExpenseDeductionVM.remove(val);
                        return false;
                    }
                });
            }
            
        });
    }

    self.ClearInputFields = function () {
        expense.ExpenseVoucherMasterVM().VoucherNumber(expense.ExpenseVoucherMasterVM().VoucherNumber());
        self.ExpenseVoucherDetailsVM.removeAll();
        self.ExpenseVoucherDetailsVM.push(new ExpenseVoucherDetails());
        self.ExpenseVoucherWorkDetailsRelationVM.removeAll();
        self.ExpenseVoucherWorkDetailsRelationVM.push(new ExpenseVoucherWorkDetailsRelation());
        expense.ExpenseVoucherMasterVM().ContractorVendorCode(null);
        expense.ExpenseVoucherMasterVM().DepartmentId('');

        $('#voucherDate').data("kendoDatePicker").value('');
        $('#PartyNameList').data("kendoComboBox").value('');
        $('#PartyNameList1').data("kendoComboBox").value('');
        self.VendorDetail(new VendorDetails());

        self.ExpenseVoucherMasterVM().Security('');
        self.ExpenseVoucherMasterVM().MiscellaneousDeposit('');
        self.ExpenseVoucherMasterVM().LabourCess('');
        self.ExpenseVoucherMasterVM().OtherDeductionOrRecoveryAmount('');

        //self.CheckProjectType(2);
        //self.ExpenseVoucherMasterVM().EntryType('N');
        //expense.ProjectType('NP');
        //self.EntryType('N');

        self.ExpenseDeductionVM.removeAll();
        self.ExpenseDeductionVM.push(new ExpenseDeduction());
    }

    self.CalculateAmt = function (Amount, CGST, SGST, TDS) {
        if (isNaN(parseFloat(Amount)))
            Amount = 0;
        if (isNaN(parseFloat(CGST)))
            CGST = 0;
        if (isNaN(parseFloat(SGST)))
            SGST = 0;
        if (isNaN(parseFloat(TDS)))
            TDS = 0;
        var CalculatedAmount = Math.round(parseFloat(Amount)) - Math.round(parseFloat(CGST)) - Math.round(parseFloat(SGST)) - Math.round(parseFloat(TDS));
        if (isNaN(CalculatedAmount)) { CalculatedAmount = 0; }
        return CalculatedAmount.toFixed(2);
    }

    self.SaveNetPayable = function (obj) {
        var amount = 0;

        if (self.TaxApplicableType() == "IGST") {
            if (!isNaN(obj.PayableAmount()) && obj.PayableAmount() != "" && obj.PayableAmount() != undefined && parseFloat(obj.PayableAmount()) > 0) {
                amount = parseFloat(obj.PayableAmount()) / (1 + (parseFloat(obj.IGSTPercentage()) / 100) - (parseFloat(obj.TDSPercentage()) / 100));
            }
            if (event.currentTarget.id == "txtPayableAmount") {
                if (isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0) {
                    obj.PayableAmount(0); obj.TDS(0); obj.TDSPercentage(6); obj.Amount(0);
                    obj.IGST(0); obj.IGSTPercentage(18);

                }
                else {
                    var cIGST = (parseFloat(amount) * parseFloat(obj.IGSTPercentage())) / 100;
                    obj.IGST(cIGST.toFixed(2));

                    var sTDS = Math.round((parseFloat(amount) * parseFloat(obj.TDSPercentage())) / 100);
                    obj.TDS(sTDS.toFixed(2));
                    obj.Amount(0);
                }
            }
            else if (event.currentTarget.id == "txtAmount") {
                if (isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0) {
                    obj.Amount(0); obj.TDS(0); obj.TDSPercentage(6);
                    obj.IGST(0); obj.IGSTPercentage(18);
                }
                else {
                    var cIGST = (parseFloat(obj.Amount()) * parseFloat(obj.IGSTPercentage())) / 100;
                    obj.IGST(cIGST.toFixed(2));

                    var sTDS = Math.round((parseFloat(obj.Amount()) * parseFloat(obj.TDSPercentage())) / 100);
                    obj.TDS(sTDS.toFixed(2));
                }

            }

            else if (event.currentTarget.id == "txtIGSTAmount") {
                if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)
                    && (isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)
                ) {
                    obj.Amount(0); obj.TDS(0); obj.TDSPercentage(6);
                    obj.IGST(0); obj.IGSTPercentage(18);
                    obj.PayableAmount(0);
                }
                else {
                    if (isNaN(obj.IGST()) || obj.IGST() == "" || obj.IGST() == undefined || parseFloat(obj.IGST()) <= 0) {
                        obj.IGST(0); obj.IGSTPercentage(0);
                    }
                    else {
                        var cIGSTPercentage = 0;
                        if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)) {
                            if ((isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)) {
                                cIGSTPercentage = 18;
                                obj.IGST(0);
                            }
                            else {
                                cIGSTPercentage = ((parseFloat(obj.IGST()) / parseFloat(amount)) * 100);
                            }
                        }
                        else {
                            //cGSTPercentage = (parseFloat(obj.Amount()) / parseFloat(obj.CGST()));
                            cIGSTPercentage = ((parseFloat(obj.IGST()) / parseFloat(obj.Amount())) * 100);
                        }


                        obj.IGSTPercentage(cIGSTPercentage.toFixed(2));
                    }
                }
            }

            else if (event.currentTarget.id == "txtIGSTPercentage") {
                if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)
                    && (isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)
                ) {
                    obj.Amount(0); obj.TDS(0); obj.TDSPercentage(6);
                    obj.IGST(0); obj.IGSTPercentage(18);
                    obj.PayableAmount(0);
                }
                else {
                    var cIGST = 0;
                    if (isNaN(obj.IGSTPercentage()) || obj.IGSTPercentage() == "" || obj.IGSTPercentage() == undefined || parseFloat(obj.IGSTPercentage()) <= 0) {
                        obj.IGSTPercentage(0);
                    }
                    else {
                        if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)) {
                            if ((isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0))
                                cIGST = 0;
                            else
                                cIGST = (parseFloat(amount) * parseFloat(obj.IGSTPercentage())) / 100;
                        }
                        else {
                            cIGST = (parseFloat(obj.Amount()) * parseFloat(obj.IGSTPercentage())) / 100;
                        }
                    }

                    obj.IGST(cIGST.toFixed(2));
                }
            }

            else if (event.currentTarget.id == "txtTDSAmount") {
                if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)
                    && (isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)
                ) {
                    obj.Amount(0); obj.TDS(0); obj.TDSPercentage(6);
                    obj.IGST(0); obj.IGSTPercentage(18);
                    obj.PayableAmount(0);
                }
                else {
                    if (isNaN(obj.TDS()) || obj.TDS() == "" || obj.TDS() == undefined || parseFloat(obj.TDS()) <= 0) {
                        obj.TDS(0); obj.TDSPercentage(0);
                    }
                    else {
                        var sTDSPercentage = 0;
                        if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)) {
                            if ((isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)) {
                                //sTDSPercentage = (parseFloat(obj.PayableAmount()) / parseFloat(obj.TDS()));
                                sTDSPercentage = 0;
                                obj.TDS(0);
                            }
                            else {
                                sTDSPercentage = ((parseFloat(obj.TDS()) / parseFloat(amount)) * 100);
                            }
                        }
                        else {
                            sTDSPercentage = ((parseFloat(obj.TDS()) / parseFloat(obj.Amount())) * 100);
                        }


                        obj.TDSPercentage(sTDSPercentage.toFixed(2));
                    }
                }
            }

            else if (event.currentTarget.id == "txtTDSPercentage") {
                if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)
                    && (isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)
                ) {
                    obj.Amount(0); obj.TDS(0); obj.TDSPercentage(6);
                    obj.IGST(0); obj.IGSTPercentage(18);
                    obj.PayableAmount(0);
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
                                sTDS = Math.round((parseFloat(amount) * parseFloat(obj.TDSPercentage())) / 100);
                            }
                        }
                        else {
                            sTDS = Math.round((parseFloat(obj.Amount()) * parseFloat(obj.TDSPercentage())) / 100);
                        }
                    }
                    
                    obj.TDS(sTDS.toFixed(2));
                }
            }


            var CalculatedAmount = 0;
            if (event.currentTarget.id == "txtPayableAmount") {
                obj.Amount(amount.toFixed(2));
            }
            else {
                CalculatedAmount = parseFloat(obj.Amount()) + parseFloat(obj.IGST()) - parseFloat(obj.TDS());
                obj.PayableAmount(CalculatedAmount.toFixed(2));
            }

        }
        else {
            if (!isNaN(obj.PayableAmount()) && obj.PayableAmount() != "" && obj.PayableAmount() != undefined && parseFloat(obj.PayableAmount()) > 0) {
                amount = parseFloat(obj.PayableAmount()) / (1 + (parseFloat(obj.CGSTPercentage()) / 100) + (parseFloat(obj.SGSTPercentage()) / 100) - (parseFloat(obj.TDSPercentage()) / 100));
            }

            if (event.currentTarget.id == "txtPayableAmount") {
                if (isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0) {
                    obj.PayableAmount(0); obj.TDS(0); obj.TDSPercentage(6); obj.Amount(0);
                    obj.CGST(0); obj.CGSTPercentage(9);
                    obj.SGST(0); obj.SGSTPercentage(9);
                }
                else {
                    var cGST = Math.round((parseFloat(amount) * parseFloat(obj.CGSTPercentage())) / 100);
                    obj.CGST(cGST.toFixed(2));

                    var sGST = Math.round((parseFloat(amount) * parseFloat(obj.SGSTPercentage())) / 100);
                    obj.SGST(sGST.toFixed(2));

                    var sTDS = Math.round((parseFloat(amount) * parseFloat(obj.TDSPercentage())) / 100);
                    obj.TDS(sTDS.toFixed(2));
                    obj.Amount(0);
                }
            }
            else if (event.currentTarget.id == "txtAmount") {
                if (isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0) {
                    obj.Amount(0); obj.TDS(0); obj.TDSPercentage(6);
                    obj.CGST(0); obj.CGSTPercentage(9);
                    obj.SGST(0); obj.SGSTPercentage(9);
                }
                else {
                    var cGST = Math.round((parseFloat(obj.Amount()) * parseFloat(obj.CGSTPercentage())) / 100);
                    obj.CGST(cGST.toFixed(2));

                    var sGST = Math.round((parseFloat(obj.Amount()) * parseFloat(obj.SGSTPercentage())) / 100);
                    obj.SGST(sGST.toFixed(2));

                    var sTDS = Math.round((parseFloat(obj.Amount()) * parseFloat(obj.TDSPercentage())) / 100);
                    obj.TDS(sTDS.toFixed(2));
                }
            }
            else if (event.currentTarget.id == "txtCGSTAmount") {
                if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)
                    && (isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)
                ) {
                    obj.Amount(0); obj.TDS(0); obj.TDSPercentage(6);
                    obj.CGST(0); obj.CGSTPercentage(9);
                    obj.SGST(0); obj.SGSTPercentage(9);
                    obj.PayableAmount(0);
                }
                else {
                    if (isNaN(obj.CGST()) || obj.CGST() == "" || obj.CGST() == undefined || parseFloat(obj.CGST()) <= 0) {
                        obj.CGST(0); obj.CGSTPercentage(0);
                    }
                    else {
                        var cGSTPercentage = 0;
                        if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)) {
                            if ((isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)) {
                                cGSTPercentage = 9;
                                obj.CGST(0);
                            }
                            else {
                                cGSTPercentage = ((parseFloat(obj.CGST()) / parseFloat(amount)) * 100);
                            }
                        }
                        else {
                            //cGSTPercentage = (parseFloat(obj.Amount()) / parseFloat(obj.CGST()));
                            cGSTPercentage = ((parseFloat(obj.CGST()) / parseFloat(obj.Amount())) * 100);
                        }


                        obj.CGSTPercentage(cGSTPercentage.toFixed(2));
                    }
                }
            }
            else if (event.currentTarget.id == "txtCGSTPercentage") {
                if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)
                    && (isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)
                ) {
                    obj.Amount(0); obj.TDS(0); obj.TDSPercentage(6);
                    obj.CGST(0); obj.CGSTPercentage(9);
                    obj.SGST(0); obj.SGSTPercentage(9); obj.PayableAmount(0);
                }
                else {
                    var cGST = 0;
                    if (isNaN(obj.CGSTPercentage()) || obj.CGSTPercentage() == "" || obj.CGSTPercentage() == undefined || parseFloat(obj.CGSTPercentage()) <= 0) {
                        obj.CGSTPercentage(0);
                    }
                    else {
                        if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)) {
                            if ((isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0))
                                cGST = 0;
                            else
                                cGST = Math.round((parseFloat(amount) * parseFloat(obj.CGSTPercentage())) / 100);
                        }
                        else {
                            cGST = Math.round((parseFloat(obj.Amount()) * parseFloat(obj.CGSTPercentage())) / 100);
                        }
                    }

                    obj.CGST(cGST.toFixed(2));
                }
            }
            else if (event.currentTarget.id == "txtSGSTAmount") {
                if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)
                    && (isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)
                ) {
                    obj.Amount(0); obj.TDS(0); obj.TDSPercentage(6);
                    obj.CGST(0); obj.CGSTPercentage(9);
                    obj.SGST(0); obj.SGSTPercentage(9);
                    obj.PayableAmount(0);
                }
                else {
                    if (isNaN(obj.SGST()) || obj.SGST() == "" || obj.SGST() == undefined || parseFloat(obj.SGST()) <= 0) {
                        obj.SGST(0); obj.SGSTPercentage(0);
                    }
                    else {
                        var sGSTPercentage = 0;
                        if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)) {
                            if ((isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)) {
                                // sGSTPercentage = (parseFloat(obj.PayableAmount()) / parseFloat(obj.SGST()));
                                sGSTPercentage = 9;
                                obj.SGST(0);
                            }
                            else {
                                sGSTPercentage = ((parseFloat(obj.SGST()) / parseFloat(amount)) * 100);
                            }
                        }
                        else {
                            sGSTPercentage = ((parseFloat(obj.SGST()) / parseFloat(obj.Amount())) * 100);
                        }


                        obj.SGSTPercentage(sGSTPercentage.toFixed(2));
                    }
                }
            }
            else if (event.currentTarget.id == "txtSGSTPercentage") {
                if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)
                    && (isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)
                ) {
                    obj.Amount(0); obj.TDS(0); obj.TDSPercentage(6);
                    obj.CGST(0); obj.CGSTPercentage(9);
                    obj.SGST(0); obj.SGSTPercentage(9); obj.PayableAmount(0);
                }
                else {
                    var sGST = 0;
                    if (isNaN(obj.SGSTPercentage()) || obj.SGSTPercentage() == "" || obj.SGSTPercentage() == undefined || parseFloat(obj.SGSTPercentage()) <= 0) {
                        obj.SGSTPercentage(0);
                    }
                    else {
                        if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)) {
                            if ((isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)) {
                                sGST = 0;
                            }
                            else {
                                sGST = Math.round((parseFloat(amount) * parseFloat(obj.SGSTPercentage())) / 100);
                            }
                        }
                        else {
                            sGST = Math.round((parseFloat(obj.Amount()) * parseFloat(obj.SGSTPercentage())) / 100);
                        }
                    }

                    obj.SGST(sGST.toFixed(2));
                }
            }
            ////
            else if (event.currentTarget.id == "txtTDSAmount") {
                if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)
                    && (isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)
                ) {
                    obj.Amount(0); obj.TDS(0); obj.TDSPercentage(6);
                    obj.CGST(0); obj.CGSTPercentage(9);
                    obj.SGST(0); obj.SGSTPercentage(9);
                    obj.PayableAmount(0);
                }
                else {
                    if (isNaN(obj.TDS()) || obj.TDS() == "" || obj.TDS() == undefined || parseFloat(obj.TDS()) <= 0) {
                        obj.TDS(0); obj.TDSPercentage(0);
                    }
                    else {
                        var sTDSPercentage = 0;
                        if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)) {
                            if ((isNaN(obj.PayableAmount()) || obj.PayableAmount() == "" || obj.PayableAmount() == undefined || parseFloat(obj.PayableAmount()) <= 0)) {
                                //sTDSPercentage = (parseFloat(obj.PayableAmount()) / parseFloat(obj.TDS()));
                                sTDSPercentage = 0;
                                obj.TDS(0);
                            }
                            else {
                                sTDSPercentage = ((parseFloat(obj.TDS()) / parseFloat(amount)) * 100);
                            }
                        }
                        else {
                            sTDSPercentage = ((parseFloat(obj.TDS()) / parseFloat(obj.Amount())) * 100);
                        }


                        obj.TDSPercentage(sTDSPercentage.toFixed(2));
                    }
                }
            }
            else if (event.currentTarget.id == "txtTDSPercentage") {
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
                                sTDS = Math.round((parseFloat(amount) * parseFloat(obj.TDSPercentage())) / 100);
                            }
                        }
                        else {
                            sTDS = Math.round((parseFloat(obj.Amount()) * parseFloat(obj.TDSPercentage())) / 100);
                        }
                    }

                    obj.TDS(sTDS.toFixed(2));
                }
            }

            ////
            var CalculatedAmount = 0;
            if (event.currentTarget.id == "txtPayableAmount") {
                obj.Amount(amount.toFixed(2));
            }
            else {
                CalculatedAmount = parseFloat(obj.Amount()) + parseFloat(obj.CGST()) + parseFloat(obj.SGST()) - parseFloat(obj.TDS());
                obj.PayableAmount(CalculatedAmount.toFixed(2));
            }
        }
    }

    self.SaveData = function () {
        if ($("#ExpenseVoucher").validationEngine('validate', { validateNonVisibleFields: false })) {
            var isSave = 0;
            if (self.ExpenseVoucherDetailsVM().length > 0) {
                //self.ExpenseVoucherWorkDetailsRelationVM.push.apply(self.ExpenseVoucherWorkDetailsRelationVM, self.RemovedExpenseVoucherWorkDetailsRelationVM());
                var url = '/Payment/CreateExpenseVoucher';
                if (self.ExpenseVoucherMasterVM().VoucherCode() != undefined && self.ExpenseVoucherMasterVM().VoucherCode() != null && self.ExpenseVoucherMasterVM().VoucherCode() != "") {

                    if (new Date((self.ExpenseVoucherMasterVM().VoucherDate())) == 'Invalid Date' && self.ExpenseVoucherMasterVM().VoucherDate() != null) {
                        self.ExpenseVoucherMasterVM().VoucherDate(new Date(parseInt(self.ExpenseVoucherMasterVM().VoucherDate().replace(/(^.*\()|([+-].*$)/g, ''))));
                    }
                    if (new Date((self.ExpenseVoucherMasterVM().CreatedOn())) == 'Invalid Date' && self.ExpenseVoucherMasterVM().CreatedOn() != null) {
                        self.ExpenseVoucherMasterVM().CreatedOn(new Date(parseInt(self.ExpenseVoucherMasterVM().CreatedOn().replace(/(^.*\()|([+-].*$)/g, ''))));
                    }

                    if (new Date((self.ExpenseVoucherMasterVM().ModifiedOn())) == 'Invalid Date' && self.ExpenseVoucherMasterVM().ModifiedOn() != null) {
                        self.ExpenseVoucherMasterVM().ModifiedOn(new Date(parseInt(self.ExpenseVoucherMasterVM().ModifiedOn().replace(/(^.*\()|([+-].*$)/g, ''))));
                    }

                    var amount = 0; var NetPayableamount = 0;
                    $.each(self.ExpenseVoucherDetailsVM(), function (index, val) {
                        if (new Date(val.CreatedOn()) == 'Invalid Date' && val.CreatedOn() != null) {
                            val.CreatedOn(new Date(parseInt(val.CreatedOn().replace(/(^.*\()|([+-].*$)/g, ''))));
                        }
                    })

                    $.each(self.ExpenseVoucherWorkDetailsRelationVM(), function (index, val) {
                        if (val.CreatedOn() != undefined) {
                            if (new Date(val.CreatedOn()) == 'Invalid Date' && val.CreatedOn() != null) {
                                val.CreatedOn(new Date(parseInt(val.CreatedOn().replace(/(^.*\()|([+-].*$)/g, ''))));
                            }
                        }
                    })
                }

                if (new Date((self.ExpenseVoucherMasterVM().VoucherDate())) == 'Invalid Date' && self.ExpenseVoucherMasterVM().VoucherDate() != null) {
                    self.ExpenseVoucherMasterVM().VoucherDate(new Date(parseInt(self.ExpenseVoucherMasterVM().VoucherDate().replace(/(^.*\()|([+-].*$)/g, ''))));
                }

                //self.ExpenseVoucherMasterVM().ProjectType(self.ProjectType());
                //if (self.ExpenseVoucherMasterVM().ProjectType() == 'P') {
                //    self.ExpenseVoucherMasterVM().TypeEntry('N');
                //}
                //self.ExpenseVoucherMasterVM().TypeEntry(expense.EntryType());

                var amount = 0; var NetPayableamount = 0;
                var isValidate = 1;
                $.each(self.ExpenseVoucherDetailsVM(), function (index, val) {
                    if (parseInt(val.Amount()) <= 0 || parseInt(val.PayableAmount()) <= 0) {
                        Common.DisplayError("Net Payable Amount and Base Amount should be greater than zero.");
                        isValidate = 0;
                        return false;
                    }
                    else {
                        var cgstv = (val.CGST() != "" && val.CGST() != undefined) ? val.CGST() : 0;
                        var sgstv = (val.SGST() != "" && val.SGST() != undefined) ? val.SGST() : 0;
                        var igstv = (val.IGST() != "" && val.IGST() != undefined) ? val.IGST() : 0;
                        val.GrossAmount(parseInt(val.Amount()) + parseInt(cgstv) + parseInt(sgstv) + parseInt(igstv));
                    }
                    amount = parseInt(amount) + parseInt(val.Amount());
                    //NetPayableamount = parseInt(NetPayableamount) + parseInt(val.PayableAmount());  come from disbaled field now on 8 may 2019
                })

                //self.ExpenseVoucherMasterVM().NetPayable(self.ExpenseDetailTotalAmount());
                ////added on 9th Feb 2021
                //self.ExpenseVoucherMasterVM().TDSTotal(self.ExpenseDetailTotalTDSValue());
                //self.ExpenseVoucherMasterVM().OtherDeductionTotal(self.ExpenseDetailOtherDeductionValue());

                //NetPayableamount = self.ExpenseDetailTotalAmount();
                NetPayableamount = self.ExpenseDetailGrossValue();

                var WorkCodeAmount = 0;
                //// $.each(self.ExpenseVoucherWorkDetailsRelationVM(), function (index, val) {
                //WorkCodeAmount = expense.ExpenseVoucherWorkDetailsRelationVM()[0].WorkCodeDataVal().WorkCodeBudget(); //parseFloat(val.WorkCodeAmount);
                ////})
                WorkCodeAmount = expense.ExpenseVoucherWorkDetailsRelationVM()[0].WorkCodeDataVal().ExpenseAmount();

                if (parseFloat(WorkCodeAmount) < parseFloat(NetPayableamount)) {
                    //Common.DisplayError("Net Payable Amount shouldn't greater than Balance Amount.");
                    Common.DisplayError("Gross Amount shouldn't greater than Balance Amount.");
                    isValidate = 0;
                    return false;
                }

                if (isValidate == 1) {
                    //self.ExpenseVoucherMasterVM().NetPayable(NetPayableamount);
                    //self.ExpenseVoucherMasterVM().Amount(amount);
                    self.ExpenseVoucherMasterVM().IsActive(true);

                    self.ExpenseVoucherMasterVM().IsApproved(parseInt(sent_for_approval));
                    //self.ExpenseVoucherMasterVM().TypeEntry(expense.ExpenseVoucherMasterVM().EntryType());

                    if (expense.IsWorkCode() == "2") {
                        self.ExpenseVoucherMasterVM().IsWorkCode(false);
                        self.ExpenseVoucherWorkDetailsRelationVM(null);
                    }
                    else {
                        self.ExpenseVoucherMasterVM().IsWorkCode(true);
                    }
                    //civil-93, salary-80,land-82,cash-85, labour?
                    var dept = self.ExpenseVoucherMasterVM().DepartmentId();
                    var voucherTypeId = dept == 93 ? 1 : (dept == 80 ? 2 : (dept == 82 ? 3 : (dept == 85 ? 5 : 1)));
                    self.ExpenseVoucherMasterVM().VoucherTypeId(voucherTypeId);
                    var dataToPost = ko.toJSON({
                        ExpenseVoucherDetailsVM: self.ExpenseVoucherDetailsVM,
                        ExpenseVoucherMasterVM: self.ExpenseVoucherMasterVM,
                        ExpenseVoucherWorkDetailsRelationVM: self.ExpenseVoucherWorkDetailsRelationVM,
                        ExpenseDeductionVM: self.ExpenseDeductionVM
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
            //window.location.reload(true);
        }
        else {
            alertify.error("Network Error, try again later");
            //    window.location.hash = true + "$" + response.ExpenseVoucherMasterVM.VoucherNumber + "$" + isSave;
            //    window.location.href = "/Payment/ManageExpenseVoucher" + window.location.hash;
        }
    }

    self.DeleteExpense = function (expense) {
        if (expense.AccountCode() != undefined || expense.AccountCode() != null || expense.AccountCode() != "") {
            //expense.IsActive(false);
            //self.RemovedExpenseVoucherDetailsVM.push(expense);
            self.ExpenseVoucherDetailsVM.remove(expense);
        }
        else {
            self.ExpenseVoucherDetailsVM.remove(expense);
        }
    }

    self.CancelData = function (expense) {
        window.location.href = "/Payment/ManageExpenseVoucher";
    }
    //self.CancelData = function (selector) {
    //    kendo.drawing.drawDOM($(selector)).then(function (group) {
    //        kendo.drawing.pdf.saveAs(group, "JournalVoucher.pdf");
    //    });
    //}
   
    self.Approved = function () {
        var totalpayAmount = 0;
        var flag = true;
        $.each(self.ExpenseVoucherDetailsVM(), function (index, val) {
            totalpayAmount = parseInt(totalpayAmount) + parseInt(val.PayableAmount());
        })
        if (self.ExpenseVoucherWorkDetailsRelationVM().length > 0) {
            var wc = self.ExpenseVoucherWorkDetailsRelationVM()[0].WorkCodeDataVal();
            if (wc != undefined && wc != null) {
                var balanceAmount = wc.ExpenseAmount();
                //if (parseInt(totalpayAmount) > parseInt(balanceAmount)) {
                //    alertify.error("Payable Amount is greater than Balance Amount, Contact Administration");
                //    flag = false;
                //    return false;
                //}
            }
            else {
                alertify.error("Work Code detail is not updated, Contact Administration");
                flag = false;
                return false;
            }
        }
        
        if (flag) {
            $('#SetRemarkPopUp').modal('show');
            self.ExpenseVoucherMasterVM().IsApproved(parseInt(approved));
            //self.ExpenseVoucherMasterVM().EntryType(self.EntryType());
            self.ExpenseVoucherMasterVM().ApprovedBy(parseInt(UserId));
        }
    }

    self.Rejected = function () {
        $('#SetRemarkPopUp').modal('show');
        self.ExpenseVoucherMasterVM().IsApproved(parseInt(rejected));
        self.ExpenseVoucherMasterVM().ApprovedBy(parseInt(UserId));

    }

    self.ApprovalRejeciton = function () {
        if ($("#ExpenseVoucher").validationEngine('validate', { validateNonVisibleFields: false })) {
            var url = '/Payment/CreateExpenseVoucher';
            self.ExpenseVoucherMasterVM().Remarks($("#txtRemark").val().toString());
            if (self.ExpenseVoucherMasterVM().VoucherCode() != undefined && self.ExpenseVoucherMasterVM().VoucherCode() != null && self.ExpenseVoucherMasterVM().VoucherCode() != "") {
                if (new Date((self.ExpenseVoucherMasterVM().VoucherDate())) == 'Invalid Date' && self.ExpenseVoucherMasterVM().VoucherDate() != null) {
                    self.ExpenseVoucherMasterVM().VoucherDate(new Date(parseInt(self.ExpenseVoucherMasterVM().VoucherDate().replace(/(^.*\()|([+-].*$)/g, ''))));
                }
                if (new Date((self.ExpenseVoucherMasterVM().CreatedOn())) == 'Invalid Date' && self.ExpenseVoucherMasterVM().CreatedOn() != null) {
                    self.ExpenseVoucherMasterVM().CreatedOn(new Date(parseInt(self.ExpenseVoucherMasterVM().CreatedOn().replace(/(^.*\()|([+-].*$)/g, ''))));
                    // self.VoucherApprovalHistoryVM().CreatedOn(new Date(parseInt(self.ExpenseVoucherMasterVM().CreatedOn().replace(/(^.*\()|([+-].*$)/g, ''))));

                }
                var amount = 0; var NetPayableamount = 0;
                $.each(self.ExpenseVoucherDetailsVM(), function (index, val) {
                    if (new Date(val.CreatedOn()) == 'Invalid Date' && val.CreatedOn() != null) {
                        val.CreatedOn(new Date(parseInt(val.CreatedOn().replace(/(^.*\()|([+-].*$)/g, ''))));
                    }
                })
            }

            var amount = 0; var NetPayableamount = 0;

            $.each(self.ExpenseVoucherDetailsVM(), function (index, val) {
                amount = parseInt(amount) + parseInt(val.Amount());
            })
            self.ExpenseVoucherMasterVM().Amount(amount);
            self.ExpenseVoucherMasterVM().IsActive(true);


            // History
            //self.VoucherApprovalHistoryVM().VoucherCode(self.ExpenseVoucherMasterVM().VoucherCode());
            //self.VoucherApprovalHistoryVM().EntryType(expense.ExpenseVoucherMasterVM().EntryType());
            //self.VoucherApprovalHistoryVM().Remark(expense.ExpenseVoucherMasterVM().Remarks());
            //self.VoucherApprovalHistoryVM().Status(parseInt(self.ExpenseVoucherMasterVM().IsApproved()));
            // History

            var dataToPost = ko.toJSON({
                ExpenseVoucherDetailsVM: self.ExpenseVoucherDetailsVM,
                ExpenseVoucherMasterVM: self.ExpenseVoucherMasterVM,
                ExpenseVoucherWorkDetailsRelationVM: self.ExpenseVoucherWorkDetailsRelationVM,
                ExpenseDeductionVM: self.ExpenseDeductionVM

            });
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', successApproveRejectSaveHandler);
            var ApprovedReject = self.ExpenseVoucherMasterVM().IsApproved();
            function successApproveRejectSaveHandler(response) {
                if (response.ExpenseVoucherMasterVM != null) {
                    $("#ExpenseGrid").data("kendoGrid").dataSource.read();
                    window.location.hash = true + "$" + response.ExpenseVoucherMasterVM.VoucherNumber + "$" + ApprovedReject;
                    window.location.href = "/Payment/ManageExpenseVoucher" + window.location.hash;
                }
                else
                    Common.DisplayError('Error Occured. Please Contact Admin.');
            }
        }
        else {
            $("#ExpenseVoucher").validationEngine({});
        }
    }

    self.AddDeduction = function (item) {
        if (item != undefined && self.ExpenseDeductionVM().length > 0) {
            if (item.DeductionMasterId() != undefined && item.Reason() != undefined && item.DeductionAmount() != 0 && item.DeductionAmount() > 0 && item.DeductionAmount() != undefined) {
                var data = { DeductionMasterId: null, DeductionAmount: "0", Reason: "", DeductionId: 0 };
                self.ExpenseDeductionVM.push(new ExpenseDeduction(data));
            }
            else {
                return alertify.error("Please fill deduction Detail");
            }
        }
    };

    self.RemoveDeduction = function () {
        self.ExpenseDeductionVM.remove(this);
    };

}