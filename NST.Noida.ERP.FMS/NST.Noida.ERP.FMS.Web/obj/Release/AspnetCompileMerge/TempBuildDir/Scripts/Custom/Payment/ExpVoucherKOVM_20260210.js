var VoucherMasterPrototype = function () {
    var self = this;
    self.VoucherCode = ko.observable();
    self.VoucherNumber = ko.observable();
    self.VoucherDate = ko.observable();
    self.DepartmentId = ko.observable();
    self.InvoiceNo = ko.observable();
    self.InvoiceDate = ko.observable();
    self.ContractorVendorCode = ko.observable();
    self.ContractorNameId = ko.observable();//verify
    self.PaymentTerm = ko.observable(0);
    self.InvoicePDFPath = ko.observable();//
    self.Amount = ko.observable();
    self.NetPayable = ko.observable();
    self.Description = ko.observable();
    self.IsActive = ko.observable(true);
    self.IsApproved = ko.observable(2);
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
    self.EntryType = ko.observable();
    self.IsWorkCode = ko.observable(); // WorkCode/WithoutWorkCode
    self.SubDepartmentId = ko.observable(); //added on 2nd feb 2021
    self.TDSTotal = ko.observable();
    self.OtherDeductionTotal = ko.observable();
    self.VoucherTypeId = ko.observable(3);
    self.ProjectOrderTypeId = ko.observable(6);
    self.FYCode = ko.observable("2022-23");
    self.DivisionRegisterNo = ko.observable();
    self.CentralAccountRegisterNo = ko.observable();
    self.GrossAmount = ko.observable();
    self.TotalGST = ko.observable();

    self.WorkOrderName = ko.observable();
    self.PartyCode = ko.observable();
    self.ContractBondNo = ko.observable();
    self.ProjectName = ko.observable();
    self.ActionTypeId = ko.observable(2);

    self.SanctionOfficer = ko.observable("CEO");
    self.DivisionCode = ko.observable();
    self.VoucherType = ko.observable();
    self.SubDepartment = ko.observable();
}

var VoucherDetailsPrototype = function () {
    var self = this;
    self.ID = ko.observable();
    self.VoucherCode = ko.observable();
    self.ServiceCode = ko.observable();
    self.AccountHeadCode = ko.observable();
    self.Amount = ko.observable();
    self.TDSPercentage = ko.observable(6);
    self.TDS = ko.observable();
    self.CGSTPercentage = ko.observable(9);
    self.CGST = ko.observable();
    self.SGSTPercentage = ko.observable(9);
    self.SGST = ko.observable();
    self.IGSTPercentage = ko.observable(18);
    self.IGST = ko.observable();
    self.EPF = ko.observable();
    self.ESI = ko.observable();
    self.WorkCodeId = ko.observable();
    self.PartyId = ko.observable();
    self.PayableAmount = ko.observable();
    self.Description = ko.observable();
    self.IsActive = ko.observable(true);
    self.CreatedOn = ko.observable();
    self.ModifiedOn = ko.observable();
    self.CreatedBy = ko.observable();
    self.ModifiedBy = ko.observable();

    self.AccountCode = ko.observable();
    self.LedgerName = ko.observable();
    self.ITSectionName = ko.observable();
    self.ITSection = ko.observable(1);
    self.IsDeleted = ko.observable(false);
    self.Is_Visible = ko.observable(true);

    self.EmployerPercent = ko.observable(2.5);
    self.EmployerCommission = ko.observable();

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

var ExpenseDeductionPrototype = function () {
    var self = this;
    self.DeductionMasterId = ko.observable();
    self.DeductionId = ko.observable();
    self.DeductionName = ko.observable();
    self.Reason = ko.observable();
    self.DeductionAmount = ko.observable();
    self.ExpenseVoucherId = ko.observable();
    self.Is_Visible = ko.observable(true);   
}

var VoucherOrderDetailPrototype = function () {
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
    self.DivisionId = ko.observable();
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
    self.VoucherDetailVM = ko.observable(new VoucherDetailsPrototype());
    self.VoucherOrderVM = ko.observable(new VoucherOrderDetailPrototype());
    self.VoucherWorkCodeVM = ko.observable(new VoucherWorkCodePrototype());
    self.DeductionVM = ko.observable(new ExpenseDeductionPrototype());

    self.ExpenseVoucherDetailList = ko.observableArray([]);
    self.VoucherWorkCodeList = ko.observableArray([]);
    self.VoucherPartyList = ko.observableArray([]);
    self.ExpenseDeductionList = ko.observableArray([]);

    self.ExpenseVoucherTypeId = ko.observable();// General,Land,Salary,Cash; either for single or multiple workcode
    //self.VoucherTypeId = ko.observable("1");
    self.ProjectOrderTypeId = ko.observable(6);
    self.WorkCodeRadioButton = ko.observable("1");

    self.TaxTypeId = ko.observable("1");
    self.TaxApplicableType = ko.observable();
    self.VoucherCode = ko.observable();
    self.ActionTypeId = ko.observable(2);
    self.ActivePage = ko.observable();

    self.IsMultipleParty = ko.observable(true);
    self.IsMultipleWorkCode = ko.observable(false);
 
    self.AccountHeadDropDownList = ko.observableArray([]);
    self.DeductionDropDownList = ko.observableArray([]);
    self.TDSDropDownList = ko.observableArray([]);
    
    self.ExpenseVoucherTypeList = ko.observableArray(
        [
            { Text: "GENERAL", Value: 1 },
            { Text: "SALARY", Value: 2 },
            { Text: "LAND", Value: 3 },
            { Text: "LABOUR", Value: 4 }
        ]
    );

    self.ProjectOrderTypeList = ko.observableArray(
        [
            { Text: "CONTRACT BOND NO", Value: 1 },
            { Text: "WORK ORDER", Value: 2 },
            { Text: "SUPPLY ORDER", Value: 3 },
            { Text: "EOI", Value: 4 },
            { Text: "MOU", Value: 5 },
            { Text: "OTHER", Value: 6 }//always 6 here to do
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

    //self.ExpenseDetailTotalAmount = ko.observable();

    // Initialization of Basic Data onload page
    self.InitializeBasicData = function () {
        self.ActivePage("ExpVoucher");
        self.BindCurrentFinancialYear();
        //self.BindProjectOrderTypeDropDownList();
        self.BindSanctionOfficerDropDownList();
        //self.BindDepartmentDropDownList();
        self.BindDivisionDropDownList();
        self.BindDeductionDropDownList();

        //self.BindContractBondComboBox();
        self.BindPartyComboBox();
        self.BindWorkCodeComboBox();
        //$("#WorkCodeDetailGrid").data("kendoGrid").hideColumn(4);
        self.TaxTypeClickEvent();
        self.BindIncomeTaxTypeDropDown();
        self.BindAccountHeadDropDownList();

        self.VoucherMasterVM().VoucherDate(new Date());

        self.DisplayKendoGridColumnByOrderTypeId(6);
        //$("#PartyKendoComboBox").data("kendoComboBox").enable(false);
    }

    self.InitializeExpVoucherDetailPage = function (vcode) {
        self.ActivePage("ExpVoucherDetail");
        self.BindExpenseVoucherMaster(vcode);
        self.BindExpenseVoucherDetails(vcode);
        self.BindExpenseVoucherWorkCodeRelation(vcode);
        self.BindExpenseVoucherOrderDetail(vcode);
        self.BindExpenseVoucherDeductions(vcode);
    }

    self.ExpenseDetailTotalAmount = ko.computed(function () {
        var sum = parseFloat(0);
        var totalDeduction = parseFloat(0);
        var taxableAmount = parseFloat(0);
        var taxAmount = parseFloat(0);
        var tdsAmount = parseFloat(0);
        var grossAmount = parseFloat(0);
        var otherDeduction = parseFloat(0);
        var epfAmount = parseFloat(0);
        var esiAmount = parseFloat(0);
        var employerPercent = parseFloat(0);
        var employerCommission = parseFloat(0);

        var arr = self.ExpenseVoucherDetailList();
        var arrDed = self.ExpenseDeductionList();
        for (var i = 0; i < arr.length; i++) {

            if (!isNaN(arr[i].Amount())) {
                sum += parseFloat(arr[i].Amount());
                taxableAmount += parseFloat(arr[i].Amount());
            }

            if (!isNaN(arr[i].TDS())) {
                sum -= parseFloat(arr[i].TDS());
                tdsAmount += parseFloat(arr[i].TDS());
            }

            if (arr[i].CGST() != null && arr[i].CGST() != undefined && arr[i].SGST() != null && arr[i].SGST() != undefined) {
                if (arr[i].CGST() != null && arr[i].CGST() != undefined) {
                    if (!isNaN(arr[i].CGST())) {
                        sum += parseFloat(arr[i].CGST());
                        taxAmount += parseFloat(arr[i].CGST());
                    }
                }

                if (arr[i].SGST() != null && arr[i].SGST() != undefined) {
                    if (!isNaN(arr[i].SGST())) {
                        sum += parseFloat(arr[i].SGST());
                        taxAmount += parseFloat(arr[i].SGST());
                    }
                }
            }

            if (arr[i].IGST() != null && arr[i].IGST() != undefined) {
                if (!isNaN(arr[i].IGST())) {
                    sum += parseFloat(arr[i].IGST());
                    taxAmount += parseFloat(arr[i].IGST());
                }
            }
            if (arr[i].EPF() != null && arr[i].EPF() != undefined) {
                if (!isNaN(arr[i].EPF())) {
                    epfAmount += parseFloat(arr[i].EPF());
                }
            }
            if (arr[i].ESI() != null && arr[i].ESI() != undefined) {
                if (!isNaN(arr[i].ESI())) {
                    esiAmount += parseFloat(arr[i].ESI());
                }
            }
            if (arr[i].EmployerCommission() != null && arr[i].EmployerCommission() != undefined) {
                if (!isNaN(arr[i].EmployerCommission())) {
                    employerCommission += parseFloat(arr[i].EmployerCommission());
                }
            }
        }
        //if (!isNaN(self.OtherDeduction()) && self.OtherDeduction() != '') {
        //    sum -= parseFloat(self.OtherDeduction());

        //}
        if (arrDed != null) {
            for (var i = 0; i < arrDed.length; i++) {
                if (!isNaN(arrDed[i].DeductionAmount())) {
                    sum -= parseFloat(arrDed[i].DeductionAmount());
                    otherDeduction += parseFloat(arrDed[i].DeductionAmount());
                }
            }
        }

        grossAmount = taxableAmount + taxAmount + epfAmount + esiAmount;// + employerCommission;
        totalDeduction = tdsAmount + otherDeduction;
        sum = parseFloat(sum).toFixed(2);

        //ko.mapping.fromJS(sum, {}, self.ExpenseDetailTotalAmount);
        //ko.mapping.fromJS(taxableAmount, {}, self.ExpenseDetailTotalTaxableValue);
        //ko.mapping.fromJS(taxAmount, {}, self.ExpenseDetailTotalGSTValue);
        //ko.mapping.fromJS(tdsAmount, {}, self.ExpenseDetailTotalTDSValue);
        //ko.mapping.fromJS(otherDeduction, {}, self.ExpenseDetailOtherDeductionValue);
        //ko.mapping.fromJS(grossAmount, {}, self.ExpenseDetailGrossValue);
        //ko.mapping.fromJS(totalDeduction, {}, self.TotalDeduction);

        self.VoucherMasterVM().GrossAmount(grossAmount);
        self.VoucherMasterVM().Amount(taxableAmount);
        self.VoucherMasterVM().NetPayable(sum);
        self.VoucherMasterVM().TDSTotal(tdsAmount);
        self.VoucherMasterVM().TotalGST(taxAmount);
        self.VoucherMasterVM().OtherDeductionTotal(otherDeduction);
        return sum;
    }, this);

    self.BindCurrentFinancialYear = function () {
        $.get("/Common/GetFinanialYearListAsDataSource", function (data, status) {
            var currentFY = data.Data.find(x => x.IsCurrentFinancialYear == true).FYYearCode;
            var fyIndex = data.Data.findIndex(x => x.IsCurrentFinancialYear == true);
            self.VoucherMasterVM().FYCode(currentFY);
        });
    }

    self.BindSanctionOfficerDropDownList = function () {
        jQuery("#SanctionOfficerDropDownList").kendoDropDownList({
            "dataSource": self.SanctionOfficerDropDownList(),
            "dataTextField": "Text",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "Value",
            "placeholder": "--select--"
        });
    };

    self.BindComputedOrderCode = ko.computed(function () {
        if (self.ActivePage() == "ExpVoucher") {
            var _fy = self.VoucherMasterVM().FYCode();
            var ordno = self.VoucherMasterVM().DivisionRegisterNo();
            var sby = self.VoucherMasterVM().SanctionOfficer();
            var dvzn = self.VoucherMasterVM().DivisionCode();
            var sancdate = self.VoucherMasterVM().InvoiceDate();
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
            var dtm = dt.getFullYear() + ("0" + (dt.getMonth() + 1)).slice(-2) + ("0" + dt.getDate()).slice(-2);
            var ordcode = ordno + "/" + sby + "/" + dvzn + "/" + _fy + "/" + dtm;
            self.VoucherOrderVM().BondNo(ordcode);
        }
        
    });

    self.DisplayGridColumnByVoucherType = function (item) {
        if (item != undefined && item != "" && item != null) {
            if (item == 2 || item == 3) {
                self.IsMultipleParty(true);
                $("#PartyGrid").data("kendoGrid").showColumn(7);
            }
            else {
                self.IsMultipleParty(false);
                $("#PartyGrid").data("kendoGrid").hideColumn(7);
            }

            //for expense details
            if (item == 4) {
                self.TaxTypeId("3");
                self.VoucherMasterVM().TaxApplicableType('EPF');
                self.TaxApplicableType('EPF');
                self.TaxTypeClickEvent();
            }
            else {
                self.TaxTypeId("1");
                self.VoucherMasterVM().TaxApplicableType('SGST');
                self.TaxApplicableType('SGST');
                self.TaxTypeClickEvent();
            }
        }
        else {
            self.IsMultipleParty(false);
        }
    }

    self.VoucherMasterVM().VoucherTypeId.subscribe(function (item) {
        if (item != undefined && item != "" && item != null) {
            item = parseInt(item);
            self.ExpenseVoucherTypeId(item);
            expense.VoucherMasterVM().VoucherTypeId(item);
            self.DisplayGridColumnByVoucherType(item);
        }
        else {
            self.ClearInputFields();
        }
    });

    self.DisplayKendoGridColumnByOrderTypeId = function (item) {
        if (item != undefined && item != "" && item != null) {
            if (item == 6) {
                $("#PartyGrid").data("kendoGrid").hideColumn(7);
                //$("#PartyGrid").data("kendoGrid").showColumn(8);
                //$("#WorkCodeDetailGrid").data("kendoGrid").hideColumn(4);
            }
            else {
                $("#PartyGrid").data("kendoGrid").hideColumn(7);
                $("#PartyGrid").data("kendoGrid").hideColumn(8);

                $("#WorkCodeDetailGrid").data("kendoGrid").hideColumn(4);
            }
        }
        else {
            //self.IsMultipleParty(false);
        }
    }


    self.BindDivisionDropDownList = function () {
        jQuery("#DivisionDropDownList").kendoDropDownList({
            "change": self.DivisionDropDownListChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetDivisionListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Division",
            "dataValueField": "DivisionId",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "optionLabel": "---select---"
        });
    }

    self.DivisionDropDownListChangeEvent = function (e) {
        if (e.sender._old != "" && e.sender._old != undefined) {
            var wc = e.sender.dataSource.data().find(f => f.DivisionId == e.sender._old);
            self.VoucherMasterVM().DepartmentId(wc.DepartmentId);
            self.VoucherMasterVM().DivisionCode(wc.DivisionCode);
            //self.BindWorkCodeDropDownList(e.sender._old);
        }
        else {
            self.VoucherMasterVM().DepartmentId('');
            self.VoucherMasterVM().DivisionCode('');
            self.WorkCodeDropDownList.removeAll();
        }
        $('#WorkCodeKendoComboBox').data("kendoComboBox").dataSource.read();
    }

    
    self.BindPartyComboBox = function () {
        jQuery("#PartyKendoComboBox").kendoComboBox({
            "change": self.PartyComboBoxChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetPartyDetailsForExpenseVoucherAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "PartyNameWithCode",
            "dataValueField": "PartyId",
            "template": "<label>#=PartyName# [#=PartyCode#]</label>",
            "filter": "contains",
            "height": 290, "minLength": 3,
            "placeholder": "--Select Party--"
        });
    }

    self.PartyComboBoxChangeEvent = function (e, vm) {
        if (self.VoucherOrderVM().PartyId() != "" && self.VoucherOrderVM().PartyId() != undefined) {
            if (isNaN(self.VoucherOrderVM().PartyId())) {
                alertify.error("Please select Party/Contractor");
                jQuery("#PartyKendoComboBox").data("kendoComboBox").text('');
            }
            else {
                var _projectDescription = self.VoucherOrderVM().Description();
                var _bondNo = self.VoucherOrderVM().BondNo();
                //ko.mapping.fromJS(e.sender.dataSource._data.find(d => d.PartyId == e.sender._cascadedValue), {}, self.VoucherOrderVM);

                var _ddlparty = e.sender.dataSource._data.find(d => d.PartyId == e.sender._cascadedValue);
                _ddlparty.BondNo = _bondNo;
                _ddlparty.Description = _projectDescription;
                _ddlparty.OrderTypeId = 6;

                var party = new VoucherOrderDetailPrototype();
                ko.mapping.fromJS(_ddlparty, {}, self.VoucherOrderVM);
               
                expense.VoucherMasterVM().PartyId(e.sender._cascadedValue);
                expense.VoucherMasterVM().ContractorVendorCode(e.sender._cascadedValue);
            }
        }
        else {
            self.VoucherOrderVM(new VoucherOrderDetailPrototype());
            jQuery("#ProjectOrderTypeDropDownList").data("kendoComboBox").text("");
            jQuery("#PartyKendoComboBox").data("kendoComboBox").dataSource.read();
        }
    }

    self.AddMultipleParty = function () {
        var flag = true;
        if (self.VoucherMasterVM().VoucherTypeId() == undefined || self.VoucherMasterVM().VoucherTypeId() == "") {
            flag = false;
            alertify.error("Please select Voucher Type.");
            return false;
        }
        else if (self.VoucherOrderVM().Description() == undefined || self.VoucherOrderVM().Description() == "" || self.VoucherOrderVM().Description() == null) {
            flag = false;
            alertify.error("Please enter order/Description name.");
            return false;
        }
        else if (self.VoucherOrderVM().PartyId() == undefined || self.VoucherOrderVM().PartyId() == "" || self.VoucherOrderVM().PartyId() == null) {
            flag = false;
            alertify.error("Please select Party/Contractor.");
            return false;
        }

        if (flag) {
            var party = new VoucherOrderDetailPrototype();
            ko.mapping.fromJS(self.VoucherOrderVM(), {}, party);
            if (self.VoucherMasterVM().VoucherTypeId() == 2 || self.VoucherMasterVM().VoucherTypeId() == 3) {
                var payamount = self.VoucherOrderVM().PayAmount();
                if (isNaN(payamount) || payamount == "" || payamount == undefined || payamount == null) {
                    flag = false;
                    alertify.error("Please enter valid party pay amount");
                    return false;
                }
                else {
                    if (self.VoucherPartyList().length == 0) {
                        self.VoucherPartyList.push(party);
                        self.VoucherOrderVM(new VoucherOrderDetailPrototype());
                        self.VoucherOrderVM().Description(party.Description());
                        self.VoucherOrderVM().OrderTypeId(party.OrderTypeId());
                        $('#PayAmount').data("kendoNumericTextBox").value('');
                        jQuery("#PartyKendoComboBox").data("kendoComboBox").text('');
                    }
                    else {
                        var dp = self.VoucherPartyList().filter(function (party) {
                            return party.PartyId();
                        });

                        if (dp != undefined) {
                            if (dp[0].PartyId() == party.PartyId()) {
                                alertify.error("This party already added");
                                return false;
                            }
                            else {
                                self.VoucherPartyList.push(party);
                            }
                        }
                        else {
                            self.VoucherPartyList.push(party);
                        }
                        self.VoucherOrderVM(new VoucherOrderDetailPrototype());
                        self.VoucherOrderVM().Description(party.Description());
                        self.VoucherOrderVM().OrderTypeId(party.OrderTypeId());
                        $('#PayAmount').data("kendoNumericTextBox").value('');
                        jQuery("#PartyKendoComboBox").data("kendoComboBox").text('');
                    }
                }
            }
            else {
                if (self.VoucherPartyList().length == 0) {
                    self.VoucherPartyList.push(party);
                    self.VoucherOrderVM(new VoucherOrderDetailPrototype());
                    self.VoucherOrderVM().Description(party.Description());
                    self.VoucherOrderVM().OrderTypeId(party.OrderTypeId());
                    $('#PayAmount').data("kendoNumericTextBox").value('');
                    jQuery("#PartyKendoComboBox").data("kendoComboBox").value('');
                }
                else {
                    alertify.error("Multiple Parties are not allowed in this Voucher Type");
                    self.VoucherOrderVM(new VoucherOrderDetailPrototype());
                    $('#PayAmount').data("kendoNumericTextBox").value('');
                    jQuery("#PartyKendoComboBox").data("kendoComboBox").value('');
                    return false;
                }
            }

            jQuery("#PartyKendoComboBox").data("kendoComboBox").dataSource.read();
            self.DisplayGridColumnByVoucherType(parseInt(self.VoucherMasterVM().VoucherTypeId()));
        }
    }

    self.RemovePartyDetail = function (e) {
        self.VoucherPartyList.remove(this);
    }

    self.BindWorkCodeComboBox = function () {
        jQuery("#WorkCodeKendoComboBox").kendoComboBox({
            "change": self.WorkCodeKendoComboBoxChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetWorkCodeListForExpenseVoucherAsDataSource", "data": self.FilterWorkCodeByDivision } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "WorkCodeId",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "WorkCode",
            "placeholder": "--select work code--",
            "template": "<span><b>#: data.WorkCodeId # </b></span><span style='font-size:10px;'>[#: data.WorkCodeDescription # ]</span>",
        });
    }

    self.FilterWorkCodeByDivision = function () {
        return {
            DivisionId: self.VoucherMasterVM().SubDepartmentId()
        }
    }

    self.WorkCodeKendoComboBoxChangeEvent = function (e) {
        var flag = false;
        var wcid = 0;
        if (e.sender._cascadedValue != "" && e.sender._cascadedValue != undefined) {
            ko.mapping.fromJS(e.sender.dataSource._data.find(d => d.WorkCode == e.sender._cascadedValue), {}, self.VoucherWorkCodeVM);
            wcid = self.VoucherWorkCodeVM().WorkCode();
        }
        else {
            flag = true;
        }

        if (flag) {
            self.VoucherWorkCodeVM(new VoucherWorkCodePrototype());
        }

        //self.BindAccountHeadDropDownList(wcid);
    }

    self.AddWorkCodeDetail = function () {
        var flag = true;
        if (self.VoucherMasterVM().VoucherTypeId() == undefined || self.VoucherMasterVM().VoucherTypeId() == "") {
            flag = false;
            alertify.error("Please select Voucher Type.");
            return false;
        }
        if (self.VoucherPartyList() == null || self.VoucherPartyList() == undefined || self.VoucherPartyList().length == 0) {
            flag = false;
            alertify.error("Please Add Party/Contractor earlier.");
            return false;
        }
        if (self.VoucherWorkCodeVM() == undefined) {
            flag = false;
            alertify.error("Please select Work Code.");
            return false;
        }

        if (flag) {
            if (self.VoucherWorkCodeVM().WorkCode() == undefined || self.VoucherWorkCodeVM().WorkCode() == "") {
                alertify.error("Please select Work Code.");
                return false;
            }
            else {
                var wcdata = new VoucherWorkCodePrototype();
                ko.mapping.fromJS(self.VoucherWorkCodeVM(), {}, wcdata);
                if (self.VoucherWorkCodeList().length == 0) {
                    self.VoucherWorkCodeList.push(wcdata);
                    self.VoucherWorkCodeVM(new VoucherWorkCodePrototype());
                    $('#WorkCodeKendoComboBox').data("kendoComboBox").value('');

                    self.BindAccountHeadDropDownList(wcdata.WorkCode());//account head for payment detail
                }
                else {
                    alertify.error("Expense voucher doesn't allow multiple workcode");
                }
            }
        }
        else {
            alertify.error("Please enter valid amount");
        }
    }

    self.RemoveWorkCodeDetail = function (workCode) {
        self.VoucherWorkCodeList.remove(workCode);
    }
    self.WorkCodeRadioButton.subscribe(function (data) {
        self.VoucherWorkCodeVM(new VoucherWorkCodePrototype());
        $('#WorkCodeKendoComboBox').data("kendoComboBox").value('');
        self.VoucherWorkCodeList.removeAll();
        self.AccountHeadDropDownList.removeAll();
        self.ExpenseVoucherDetailList.removeAll();
        self.BindAccountHeadDropDownList(null);
        
    })

    self.BindIncomeTaxTypeDropDown = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/Payment/GetDropDownIncomeTaxTypeAsList',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.TDSDropDownList);
                self.VoucherDetailVM().ITSection(self.TDSDropDownList()[1].Id());
            }
        });
    }

    self.TaxTypeClickEvent = function (e, obj) {
        if (parseInt(self.TaxTypeId()) == 1) {
            self.VoucherMasterVM().TaxApplicableType('SGST');
            self.TaxApplicableType('SGST');

            $("#ExpenseGrid").data("kendoGrid").hideColumn(3);
            $("#ExpenseGrid").data("kendoGrid").showColumn(4);
            $("#ExpenseGrid").data("kendoGrid").showColumn(5);
            $("#ExpenseGrid").data("kendoGrid").hideColumn(6);
            $("#ExpenseGrid").data("kendoGrid").hideColumn(7);
        }
        else if (parseInt(self.TaxTypeId()) == 2) {
            self.VoucherMasterVM().TaxApplicableType('IGST');
            self.TaxApplicableType('IGST');

            $("#ExpenseGrid").data("kendoGrid").showColumn(3);
            $("#ExpenseGrid").data("kendoGrid").hideColumn(4);
            $("#ExpenseGrid").data("kendoGrid").hideColumn(5);
            $("#ExpenseGrid").data("kendoGrid").hideColumn(6);
            $("#ExpenseGrid").data("kendoGrid").hideColumn(7);
        }
        else if (parseInt(self.TaxTypeId()) == 3) {
            self.VoucherMasterVM().TaxApplicableType('EPF');
            self.TaxApplicableType('EPF');

            $("#ExpenseGrid").data("kendoGrid").hideColumn(3);
            $("#ExpenseGrid").data("kendoGrid").hideColumn(4);
            $("#ExpenseGrid").data("kendoGrid").hideColumn(5);
            $("#ExpenseGrid").data("kendoGrid").showColumn(6);
            $("#ExpenseGrid").data("kendoGrid").showColumn(7);
        }
        return true;
    }

    self.AddExpenseDetail = function () {
        var flag = true;
        if (self.VoucherMasterVM().VoucherTypeId() == undefined || self.VoucherMasterVM().VoucherTypeId() == "") {
            flag = false;
            alertify.error("Please select Voucher Type.");
            return false;
        }
        else if (self.VoucherPartyList() == null || self.VoucherPartyList() == undefined || self.VoucherPartyList().length == 0) {
            flag = false;
            alertify.error("Please Add Contractor/Vendor earlier.");
            return false;
        }
        else if ((parseInt(self.WorkCodeRadioButton()) == 1 || parseInt(self.WorkCodeRadioButton()) == 3) && (self.VoucherWorkCodeList() == null || self.VoucherWorkCodeList() == undefined || self.VoucherWorkCodeList().length == 0)) {
            flag = false;
            alertify.error("Please Add Workcode detais earlier.");
            return false;
        }
        else if (self.VoucherDetailVM().AccountHeadCode() == undefined || self.VoucherDetailVM().AccountHeadCode() == "") {
            alertify.error("Please select Account Head Code");
            flag = false;
            return false;
        }
        else if (self.VoucherDetailVM().Amount() == undefined || self.VoucherDetailVM().Amount() == "") {
            alertify.error("Please enter payable amount");
            flag = false;
            return false;
        }
        else if (self.VoucherDetailVM().ITSection() == undefined || self.VoucherDetailVM().ITSection() == "") {
            alertify.error("Please select IT Section");
            flag = false;
            return false;
        }
        else if (self.TaxTypeId() == "1" && self.VoucherDetailVM().CGSTPercentage() == undefined) {//(self.VoucherDetailVM().CGSTPercentage() == undefined || self.VoucherDetailVM().CGSTPercentage() == "")
            alertify.error("Please Enter GST Percent");
            flag = false;
            return false;
        }
        else if (self.TaxTypeId() == "2" && (self.VoucherDetailVM().IGSTPercentage() == undefined || self.VoucherDetailVM().IGSTPercentage() == null)) {
            alertify.error("Please Enter IGST Percent");
            flag = false;
            return false;
        }
        else if (self.TaxTypeId() == "3" && (self.VoucherDetailVM().EPF() == undefined || self.VoucherDetailVM().EPF() == null)) {
            alertify.error("Please Enter EPF/ESI Amount");
            flag = false;
            return false;
        }

        if (flag) {
            //$.each(self.ExpenseVoucherDetailList(), function (index, val) {
            //    if (parseInt(val.Amount()) <= 0 || parseInt(val.PayableAmount()) <= 0) {
            //        Common.DisplayError("Net Payable Amount and Base Amount should be greater than zero.");
            //        isValidate = 0;
            //        return false;
            //    }
            //    amount = parseInt(amount) + parseInt(val.Amount());
            //    //NetPayableamount = parseInt(NetPayableamount) + parseInt(val.PayableAmount());  come from disbaled field now on 8 may 2019
            //})
            self.VoucherDetailVM().ServiceCode(self.VoucherMasterVM().VoucherTypeId());
            if (self.VoucherMasterVM().VoucherTypeId() != 2 && self.VoucherMasterVM().VoucherTypeId() != 3) {
                self.VoucherDetailVM().PartyId(self.VoucherPartyList()[0].PartyId());
            }
            if (parseInt(self.WorkCodeRadioButton()) != 2 && self.VoucherMasterVM().VoucherTypeId() != 4) {
                self.VoucherDetailVM().WorkCodeId(self.VoucherWorkCodeList()[0].WorkCode());
            }
            var ed = ko.toJS(self.VoucherDetailVM());
            var evd = new VoucherDetailsPrototype();
            ko.mapping.fromJS(ed, {}, evd);
            self.ExpenseVoucherDetailList.push(evd);
            self.VoucherDetailVM(new VoucherDetailsPrototype());

            if (self.AccountHeadDropDownList().length > 0) {
                //self.BindAccountHeadDropDownList(self.AccountHeadDropDownList()[0].WorkCode());
            }
        }
    }

    self.RemoveExpenseDetail = function (expense) {
        self.ExpenseVoucherDetailList.remove(expense);
        if (self.VoucherWorkCodeList().length > 0) {
            self.BindAccountHeadDropDownList(self.VoucherWorkCodeList()[0].WorkCode());
        }
    }

    self.VoucherDetailVM().ITSection.subscribe(function (item) {
        $.each(self.TDSDropDownList(), function (index, val) {
            if (val.Id() == item) {
                self.VoucherDetailVM().TDSPercentage(val.TDSRate());
                var amount = 0;
                /// TDS Rate
                if (self.TaxApplicableType() == "IGST") {
                    if (!isNaN(self.VoucherDetailVM().PayableAmount()) && self.VoucherDetailVM().PayableAmount() != "" && self.PayableAmount() != undefined && parseFloat(self.VoucherDetailVM().PayableAmount()) > 0) {
                        amount = parseFloat(self.VoucherDetailVM().PayableAmount()) / (1 + (parseFloat(self.VoucherDetailVM().IGSTPercentage()) / 100));
                    }
                }
                else {
                    if (!isNaN(self.VoucherDetailVM().PayableAmount()) && self.VoucherDetailVM().PayableAmount() != "" && self.VoucherDetailVM().PayableAmount() != undefined && parseFloat(self.VoucherDetailVM().PayableAmount()) > 0) {
                        amount = parseFloat(self.VoucherDetailVM().PayableAmount()) / (1 + (parseFloat(self.VoucherDetailVM().CGSTPercentage()) / 100) + (parseFloat(self.VoucherDetailVM().SGSTPercentage()) / 100) + (parseFloat(self.VoucherDetailVM().TDSPercentage()) / 100));
                    }
                }


                if ((isNaN(self.VoucherDetailVM().Amount()) || self.VoucherDetailVM().Amount() == "" || self.VoucherDetailVM().Amount() == undefined || parseFloat(self.VoucherDetailVM().Amount()) <= 0)
                    && (isNaN(self.VoucherDetailVM().PayableAmount()) || self.VoucherDetailVM().PayableAmount() == "" || self.VoucherDetailVM().PayableAmount() == undefined || parseFloat(self.VoucherDetailVM().PayableAmount()) <= 0)
                ) {
                    self.VoucherDetailVM().Amount(0); self.VoucherDetailVM().TDS(0); self.VoucherDetailVM().TDSPercentage(6);
                    self.VoucherDetailVM().CGST(0); self.VoucherDetailVM().CGSTPercentage(9);
                    self.VoucherDetailVM().SGST(0); self.VoucherDetailVM().SGSTPercentage(9); self.VoucherDetailVM().PayableAmount(0);
                }
                else {
                    var sTDS = 0;
                    if (isNaN(self.VoucherDetailVM().TDSPercentage()) || self.VoucherDetailVM().TDSPercentage() == "" || self.VoucherDetailVM().TDSPercentage() == undefined || parseFloat(self.VoucherDetailVM().TDSPercentage()) <= 0) {
                        self.VoucherDetailVM().TDSPercentage(0);
                    }
                    else {
                        if ((isNaN(self.VoucherDetailVM().Amount()) || self.VoucherDetailVM().Amount() == "" || self.VoucherDetailVM().Amount() == undefined || parseFloat(self.VoucherDetailVM().Amount()) <= 0)) {
                            if ((isNaN(self.VoucherDetailVM().PayableAmount()) || self.VoucherDetailVM().PayableAmount() == "" || self.VoucherDetailVM().PayableAmount() == undefined || parseFloat(self.VoucherDetailVM().PayableAmount()) <= 0)) {
                                sTDS = 0;
                            }
                            else {
                                sTDS = (parseFloat(amount) * parseFloat(self.VoucherDetailVM().TDSPercentage())) / 100;
                            }
                        }
                        else {
                            sTDS = (parseFloat(self.VoucherDetailVM().Amount()) * parseFloat(self.VoucherDetailVM().TDSPercentage())) / 100;
                        }
                    }

                    self.VoucherDetailVM().TDS(sTDS.toFixed(2));
                }

                if (self.TaxApplicableType() == "IGST") {
                    var CalculatedAmount = parseFloat(self.VoucherDetailVM().Amount()) + parseFloat(self.VoucherDetailVM().IGST()) - parseFloat(self.VoucherDetailVM().TDS());
                    self.PayableAmount(CalculatedAmount.toFixed(2));
                }
                else {
                    var CalculatedAmount = parseFloat(self.VoucherDetailVM().Amount()) + parseFloat(self.VoucherDetailVM().CGST()) + parseFloat(self.VoucherDetailVM().SGST()) - parseFloat(self.VoucherDetailVM().TDS());
                    self.VoucherDetailVM().PayableAmount(CalculatedAmount.toFixed(2));
                }
                /// TDS RAte

                return false;
            }
        });
    });

    self.BindAccountHeadDropDownList = function (wcid) {
        self.AccountHeadDropDownList.removeAll();
        var flag = false;
        if (wcid != undefined && wcid != null && wcid != "" && wcid > 0) {           
            flag = true;
        }
        else {
            var wctype = $('input[name="rbtn-work-code"]:checked').val();  
            if (wctype == 2) {
                flag = false;
            }
            else {
                if (self.VoucherWorkCodeList().length > 0) {
                    wcid = elf.VoucherWorkCodeList()[0].WorkCode();
                    flag = true;
                }
            }
        }

        if (flag) {
            Common.Ajax('GET', '/Payment/GetDropDownAccountHeadAsList', { WorkCodeId: wcid }, 'json', AccountHeadBindingSuccessHandler);
            function AccountHeadBindingSuccessHandler(response) {
                self.AccountHeadDropDownList.removeAll();
                ko.mapping.fromJS(response, {}, self.AccountHeadDropDownList);
            }
        }
        else {
            Common.Ajax('GET', '/Payment/GetDropDownAccountHeadAsListWithoutWC', { WorkCodeId: null }, 'json', WorkCodeAccountHeadSuccessResponse);
            function WorkCodeAccountHeadSuccessResponse(response) {
                if (response != null) {
                    ko.mapping.fromJS(response, {}, self.AccountHeadDropDownList);
                }
            }
        }
    }

    self.VoucherDetailVM().AccountHeadCode.subscribe(function (item) {
        if (item != undefined && item != "") {
            var acd = self.AccountHeadDropDownList().find(e => e.LedgerId() == item);
            var exp = self.ExpenseVoucherDetailList().find(e => e.AccountHeadCode() == item);
            if (exp != null && exp != undefined) {
                Common.DisplayError('Duplicate Account Code cannot be selected.');
                self.VoucherDetailVM().AccountHeadCode('');
            }
            else {
                self.VoucherDetailVM().LedgerName(acd.LedgerName);
            }
        }
    });

    self.BindDeductionDropDownList = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/Payment/GetDeductionTypeListAsDataSource',
            success: function (response) {
                ko.mapping.fromJS(response.Data, {}, self.DeductionDropDownList);
            }
        });
    }

    self.DeductionVM().DeductionId.subscribe(function (item) {
        var dflag = true;
        dflag = (item == undefined || item == "") ? false : true;
        if (self.VoucherMasterVM().VoucherTypeId() == undefined || self.VoucherMasterVM().VoucherTypeId() == "") {
            self.DeductionVM().DeductionId('');
            $("#DeductionKendoDropDownList").data("kendoDropDownList").value("");
            flag = false;
            alertify.error("Please select Voucher Type.");
            return false;
        }
        if (dflag == true) {
            var dd = self.DeductionDropDownList().find(f => f.DeductionId() == item);
            var exddn = self.ExpenseDeductionList().find(t => t.DeductionId() == item);
            if (exddn != undefined) {
                dflag = false;
                Common.DisplayError('Duplicate Deduction Type cannot be selected.');
                //return false;
            }
            else {
                self.DeductionVM().Reason(dd.DeductionName());
                self.DeductionVM().DeductionName(dd.DeductionName());
                self.DeductionVM().DeductionMasterId(item);
            }
        }
        if (dflag == false) {
            //self.DeductionVM().DeductionId('');
            //self.DeductionVM().DeductionName('');
            //self.DeductionVM().Reason('');
            //self.DeductionVM().DeductionAmount('');
            self.DeductionVM(new ExpenseDeductionPrototype());
            $("#DeductionKendoDropDownList").data("kendoDropDownList").value("");
        }
    });

    self.AddExpenseDeduction = function (item) {
        var dflag = true;
        if (self.DeductionVM().DeductionId() == undefined || self.DeductionVM().DeductionId() == "") {
            dflag = false;
            return alertify.error("Please fill deduction Detail");
        }
        else if (self.DeductionVM().DeductionAmount() == undefined || self.DeductionVM().DeductionAmount() == "") {
            dflag = false;
            return alertify.error("Please fill deduction Detail");
        }
        else if (self.DeductionVM().DeductionAmount() > parseInt(self.ExpenseDetailTotalAmount())) {
            dflag = false;
            return alertify.error("Deduction amount can't be greater than Net Payable amount.");
        }
        else if (self.DeductionVM().DeductionAmount() == parseInt(self.ExpenseDetailTotalAmount())) {
            dflag = false;
            return alertify.error("Deduction amount can't be same as Net Payable amount.");
        }

        if (dflag) {
            var exdeduction = self.ExpenseDeductionList().find(d => d.DeductionId() == self.DeductionVM().DeductionId());
            if (exdeduction == undefined) {
                //ko.mapping.fromJS(e.sender.dataSource._data.find(d => d.WorkCodeId == e.sender._cascadedValue), {}, self.WorkCodeVM);
                var ddn = ko.toJS(self.DeductionVM());
                var deduction = new ExpenseDeductionPrototype();
                ko.mapping.fromJS(ddn, {}, deduction);
                self.ExpenseDeductionList.push(deduction);
            }
            else {
                return alertify.error("This deduction type already added");
            }
        }
    };

    self.RemoveOtherDeduction = function () {
        self.ExpenseDeductionList.remove(this);
    };

    self.SaveNetPayable = function (vvm) {
        var amount = 0;
        if (self.TaxApplicableType() == "EPF") {
            if (!isNaN(self.VoucherDetailVM().PayableAmount()) && self.VoucherDetailVM().PayableAmount() != "" && self.VoucherDetailVM().PayableAmount() != undefined && parseFloat(self.VoucherDetailVM().PayableAmount()) > 0) {
                amount = parseFloat(self.VoucherDetailVM().PayableAmount()) / (1 - (parseFloat(self.VoucherDetailVM().TDSPercentage()) / 100));
            }

            if (event.currentTarget.id == "txtAmount") {
                if (isNaN(self.VoucherDetailVM().Amount()) || self.VoucherDetailVM().Amount() == "" || self.VoucherDetailVM().Amount() == undefined || parseFloat(self.VoucherDetailVM().Amount()) <= 0) {
                    self.VoucherDetailVM().Amount(0); self.VoucherDetailVM().TDS(0); self.VoucherDetailVM().TDSPercentage(6); //self.VoucherDetailVM().IGST(0); self.VoucherDetailVM().IGSTPercentage(18);
                }
                else {
                    var sTDS = Math.round((parseFloat(self.VoucherDetailVM().Amount()) * parseFloat(self.VoucherDetailVM().TDSPercentage())) / 100);
                    self.VoucherDetailVM().TDS(sTDS.toFixed(2));

                    var epfAmount = (isNaN(self.VoucherDetailVM().EPF()) || self.VoucherDetailVM().EPF() == "" || self.VoucherDetailVM().EPF() == undefined) ? 0 : parseFloat(self.VoucherDetailVM().EPF());
                    self.VoucherDetailVM().EPF(epfAmount.toFixed(2));

                    var esiAmount = (isNaN(self.VoucherDetailVM().ESI()) || self.VoucherDetailVM().ESI() == "" || self.VoucherDetailVM().ESI() == undefined) ? 0 : parseFloat(self.VoucherDetailVM().ESI());
                    self.VoucherDetailVM().ESI(esiAmount.toFixed(2));

                    if ((isNaN(self.VoucherDetailVM().EmployerPercent()) || self.VoucherDetailVM().EmployerPercent() == "" || self.VoucherDetailVM().EmployerPercent() == undefined || parseFloat(self.VoucherDetailVM().EmployerPercent()) <= 0)) {
                        employerCommission = 0;
                    }
                    else {
                        //employerCommission = Math.round((parseFloat(self.VoucherDetailVM().Amount()) * parseFloat(self.VoucherDetailVM().EmployerPercent())) / 100);
                        //self.VoucherDetailVM().EmployerCommission(employerCommission.toFixed(2));

                        var princial = Math.round((parseFloat(self.VoucherDetailVM().Amount()) * 100) / (parseFloat(parseFloat(self.VoucherDetailVM().EmployerPercent()) + 100)));
                        employerCommission = Math.round((parseFloat(self.VoucherDetailVM().Amount()) - parseFloat(princial)));
                        self.VoucherDetailVM().EmployerCommission(employerCommission.toFixed(2));
                    }
                }

            }
            else if (event.currentTarget.id == "txtTDSPercentage") {
                if (isNaN(self.VoucherDetailVM().Amount()) || self.VoucherDetailVM().Amount() == "" || self.VoucherDetailVM().Amount() == undefined || parseFloat(self.VoucherDetailVM().Amount()) <= 0) {
                    self.VoucherDetailVM().Amount(0); self.VoucherDetailVM().TDS(0); self.VoucherDetailVM().TDSPercentage(6); self.VoucherDetailVM().PayableAmount(0);
                }
                else {
                    var sTDS = 0;
                    if (isNaN(self.VoucherDetailVM().TDSPercentage()) || self.VoucherDetailVM().TDSPercentage() == "" || self.VoucherDetailVM().TDSPercentage() == undefined || parseFloat(self.VoucherDetailVM().TDSPercentage()) <= 0) {
                        self.VoucherDetailVM().TDSPercentage(0);
                    }
                    else {
                        if ((isNaN(self.VoucherDetailVM().Amount()) || self.VoucherDetailVM().Amount() == "" || self.VoucherDetailVM().Amount() == undefined || parseFloat(self.VoucherDetailVM().Amount()) <= 0)) {
                            sTDS = 0;
                        }
                        else {
                            sTDS = Math.round((parseFloat(self.VoucherDetailVM().Amount()) * parseFloat(self.VoucherDetailVM().TDSPercentage())) / 100);
                        }
                    }

                    self.VoucherDetailVM().TDS(sTDS.toFixed(2));
                }
            }
            else if (event.currentTarget.id == "txtTDSAmount") {
                if (isNaN(self.VoucherDetailVM().Amount()) || self.VoucherDetailVM().Amount() == "" || self.VoucherDetailVM().Amount() == undefined || parseFloat(self.VoucherDetailVM().Amount()) <= 0) {
                    self.VoucherDetailVM().Amount(0); self.VoucherDetailVM().TDS(0); self.VoucherDetailVM().TDSPercentage(6); //self.VoucherDetailVM().PayableAmount(0);
                }
                else {
                    if (isNaN(self.VoucherDetailVM().TDS()) || self.VoucherDetailVM().TDS() == "" || self.VoucherDetailVM().TDS() == undefined || parseFloat(self.VoucherDetailVM().TDS()) <= 0) {
                        self.VoucherDetailVM().TDS(0); self.VoucherDetailVM().TDSPercentage(0);
                    }
                    else {
                        var sTDSPercentage = 0;
                        if ((isNaN(self.VoucherDetailVM().Amount()) || self.VoucherDetailVM().Amount() == "" || self.VoucherDetailVM().Amount() == undefined || parseFloat(self.VoucherDetailVM().Amount()) <= 0)) {
                            sTDSPercentage = 0;
                            self.VoucherDetailVM().TDS(0);
                        }
                        else {
                            sTDSPercentage = ((parseFloat(self.VoucherDetailVM().TDS()) / parseFloat(self.VoucherDetailVM().Amount())) * 100);
                        }
                        self.VoucherDetailVM().TDSPercentage(sTDSPercentage.toFixed(2));
                    }
                }
            }
            else if (event.currentTarget.id == "txtEPF") {
                if (isNaN(self.VoucherDetailVM().Amount()) || self.VoucherDetailVM().Amount() == "" || self.VoucherDetailVM().Amount() == undefined || parseFloat(self.VoucherDetailVM().Amount()) <= 0) {
                    self.VoucherDetailVM().Amount(0); self.VoucherDetailVM().TDS(0); self.VoucherDetailVM().TDSPercentage(6); //self.VoucherDetailVM().PayableAmount(0);
                }
                else {
                    if (isNaN(self.VoucherDetailVM().EPF()) || self.VoucherDetailVM().EPF() == "" || self.VoucherDetailVM().EPF() == undefined || parseFloat(self.VoucherDetailVM().EPF()) <= 0) {
                        self.VoucherDetailVM().EPF(0);
                    }
                    else {
                        var epfv = Math.round(parseFloat(self.VoucherDetailVM().EPF()));
                        self.VoucherDetailVM().EPF(epfv.toFixed(2));
                    }
                }
            }
            else if (event.currentTarget.id == "txtESI") {
                if (isNaN(self.VoucherDetailVM().Amount()) || self.VoucherDetailVM().Amount() == "" || self.VoucherDetailVM().Amount() == undefined || parseFloat(self.VoucherDetailVM().Amount()) <= 0) {
                    self.VoucherDetailVM().Amount(0); self.VoucherDetailVM().TDS(0); self.VoucherDetailVM().TDSPercentage(6); self.VoucherDetailVM().ESI(0);
                }
                else {
                    if (isNaN(self.VoucherDetailVM().ESI()) || self.VoucherDetailVM().ESI() == "" || self.VoucherDetailVM().ESI() == undefined || parseFloat(self.VoucherDetailVM().ESI()) <= 0) {
                        self.VoucherDetailVM().ESI(0);
                    }
                    else {
                        var epfv = Math.round(parseFloat(self.VoucherDetailVM().ESI()));
                        self.VoucherDetailVM().ESI(epfv.toFixed(2));
                    }
                }
            }
            else if (event.currentTarget.id == "txtCommissionAmount") {
                if (isNaN(self.VoucherDetailVM().Amount()) || self.VoucherDetailVM().Amount() == "" || self.VoucherDetailVM().Amount() == undefined || parseFloat(self.VoucherDetailVM().Amount()) <= 0) {
                    self.VoucherDetailVM().Amount(0); self.VoucherDetailVM().TDS(0); self.VoucherDetailVM().TDSPercentage(6); self.VoucherDetailVM().ESI(0); self.VoucherDetailVM().EmployerCommission(0);
                }
                else {
                    if (isNaN(self.VoucherDetailVM().EmployerCommission()) || self.VoucherDetailVM().EmployerCommission() == "" || self.VoucherDetailVM().EmployerCommission() == undefined || parseFloat(self.VoucherDetailVM().EmployerCommission()) <= 0) {
                        self.VoucherDetailVM().EmployerCommission(0);
                    }
                    else {
                        //var epfv = Math.round(parseFloat(self.VoucherDetailVM().EmployerCommission()));
                        //self.VoucherDetailVM().EmployerCommission(epfv.toFixed(2));

                        if ((isNaN(self.VoucherDetailVM().EmployerPercent()) || self.VoucherDetailVM().EmployerPercent() == "" || self.VoucherDetailVM().EmployerPercent() == undefined || parseFloat(self.VoucherDetailVM().EmployerPercent()) <= 0)) {
                            employerCommission = 0;
                        }
                        else {
                            //employerCommission = Math.round((parseFloat(self.VoucherDetailVM().Amount()) * parseFloat(self.VoucherDetailVM().EmployerPercent())) / 100);
                            //self.VoucherDetailVM().EmployerCommission(employerCommission.toFixed(2));
                            var princial = Math.round((parseFloat(self.VoucherDetailVM().Amount()) * 100) / (parseFloat(parseFloat(self.VoucherDetailVM().EmployerPercent()) + 100)));
                            employerCommission = Math.round((parseFloat(self.VoucherDetailVM().Amount()) - parseFloat(princial)));
                            self.VoucherDetailVM().EmployerCommission(employerCommission.toFixed(2));
                        }
                    }
                }
            }

            var CalculatedAmount = 0;
            CalculatedAmount = parseFloat(self.VoucherDetailVM().Amount()) - parseFloat(self.VoucherDetailVM().TDS());
            self.VoucherDetailVM().PayableAmount(CalculatedAmount.toFixed(2));
        }
        else if (self.TaxApplicableType() == "IGST") {
            if (!isNaN(self.VoucherDetailVM().PayableAmount()) && self.VoucherDetailVM().PayableAmount() != "" && self.VoucherDetailVM().PayableAmount() != undefined && parseFloat(self.VoucherDetailVM().PayableAmount()) > 0) {
                amount = parseFloat(self.VoucherDetailVM().PayableAmount()) / (1 + (parseFloat(self.VoucherDetailVM().IGSTPercentage()) / 100) - (parseFloat(self.VoucherDetailVM().TDSPercentage()) / 100));
            }
            if (event.currentTarget.id == "txtAmount") {
                if (isNaN(self.VoucherDetailVM().Amount()) || self.VoucherDetailVM().Amount() == "" || self.VoucherDetailVM().Amount() == undefined || parseFloat(self.VoucherDetailVM().Amount()) <= 0) {
                    self.VoucherDetailVM().Amount(0); self.VoucherDetailVM().TDS(0); self.VoucherDetailVM().TDSPercentage(6);
                    self.VoucherDetailVM().IGST(0); self.VoucherDetailVM().IGSTPercentage(18);
                }
                else {
                    var cIGST = (parseFloat(self.VoucherDetailVM().Amount()) * parseFloat(self.VoucherDetailVM().IGSTPercentage())) / 100;
                    self.VoucherDetailVM().IGST(cIGST.toFixed(2));

                    var sTDS = Math.round((parseFloat(self.VoucherDetailVM().Amount()) * parseFloat(self.VoucherDetailVM().TDSPercentage())) / 100);
                    self.VoucherDetailVM().TDS(sTDS.toFixed(2));
                }

            }

            else if (event.currentTarget.id == "txtIGSTAmount") {
                if ((isNaN(self.VoucherDetailVM().Amount()) || self.VoucherDetailVM().Amount() == "" || self.VoucherDetailVM().Amount() == undefined || parseFloat(self.VoucherDetailVM().Amount()) <= 0)
                    && (isNaN(self.VoucherDetailVM().PayableAmount()) || self.VoucherDetailVM().PayableAmount() == "" || self.VoucherDetailVM().PayableAmount() == undefined || parseFloat(self.VoucherDetailVM().PayableAmount()) <= 0)
                ) {
                    self.VoucherDetailVM().Amount(0); self.VoucherDetailVM().TDS(0); self.VoucherDetailVM().TDSPercentage(6);
                    self.VoucherDetailVM().IGST(0); self.VoucherDetailVM().IGSTPercentage(18);
                    self.VoucherDetailVM().PayableAmount(0);
                }
                else {
                    if (isNaN(self.VoucherDetailVM().IGST()) || self.VoucherDetailVM().IGST() == "" || self.VoucherDetailVM().IGST() == undefined || parseFloat(self.VoucherDetailVM().IGST()) <= 0) {
                        self.VoucherDetailVM().IGST(0); self.VoucherDetailVM().IGSTPercentage(0);
                    }
                    else {
                        var cIGSTPercentage = 0;
                        if ((isNaN(self.VoucherDetailVM().Amount()) || self.VoucherDetailVM().Amount() == "" || self.VoucherDetailVM().Amount() == undefined || parseFloat(self.VoucherDetailVM().Amount()) <= 0)) {
                            if ((isNaN(self.VoucherDetailVM().PayableAmount()) || self.VoucherDetailVM().PayableAmount() == "" || self.VoucherDetailVM().PayableAmount() == undefined || parseFloat(self.VoucherDetailVM().PayableAmount()) <= 0)) {
                                cIGSTPercentage = 18;
                                self.VoucherDetailVM().IGST(0);
                            }
                            else {
                                cIGSTPercentage = ((parseFloat(self.VoucherDetailVM().IGST()) / parseFloat(amount)) * 100);
                            }
                        }
                        else {
                            //cGSTPercentage = (parseFloat(self.VoucherDetailVM().Amount()) / parseFloat(self.VoucherDetailVM().CGST()));
                            cIGSTPercentage = ((parseFloat(self.VoucherDetailVM().IGST()) / parseFloat(self.VoucherDetailVM().Amount())) * 100);
                        }


                        self.VoucherDetailVM().IGSTPercentage(cIGSTPercentage.toFixed(2));
                    }
                }
            }

            else if (event.currentTarget.id == "txtIGSTPercentage") {
                if ((isNaN(self.VoucherDetailVM().Amount()) || self.VoucherDetailVM().Amount() == "" || self.VoucherDetailVM().Amount() == undefined || parseFloat(self.VoucherDetailVM().Amount()) <= 0)
                    && (isNaN(self.VoucherDetailVM().PayableAmount()) || self.VoucherDetailVM().PayableAmount() == "" || self.VoucherDetailVM().PayableAmount() == undefined || parseFloat(self.VoucherDetailVM().PayableAmount()) <= 0)
                ) {
                    self.VoucherDetailVM().Amount(0); self.VoucherDetailVM().TDS(0); self.VoucherDetailVM().TDSPercentage(6);
                    self.VoucherDetailVM().IGST(0); self.VoucherDetailVM().IGSTPercentage(18);
                    self.VoucherDetailVM().PayableAmount(0);
                }
                else {
                    var cIGST = 0;
                    if (isNaN(self.VoucherDetailVM().IGSTPercentage()) || self.VoucherDetailVM().IGSTPercentage() == "" || self.VoucherDetailVM().IGSTPercentage() == undefined || parseFloat(self.VoucherDetailVM().IGSTPercentage()) <= 0) {
                        self.VoucherDetailVM().IGSTPercentage(0);
                    }
                    else {
                        if ((isNaN(self.VoucherDetailVM().Amount()) || self.VoucherDetailVM().Amount() == "" || self.VoucherDetailVM().Amount() == undefined || parseFloat(self.VoucherDetailVM().Amount()) <= 0)) {
                            if ((isNaN(self.VoucherDetailVM().PayableAmount()) || self.VoucherDetailVM().PayableAmount() == "" || self.VoucherDetailVM().PayableAmount() == undefined || parseFloat(self.VoucherDetailVM().PayableAmount()) <= 0))
                                cIGST = 0;
                            else
                                cIGST = (parseFloat(amount) * parseFloat(self.VoucherDetailVM().IGSTPercentage())) / 100;
                        }
                        else {
                            cIGST = (parseFloat(self.VoucherDetailVM().Amount()) * parseFloat(self.VoucherDetailVM().IGSTPercentage())) / 100;
                        }
                    }

                    self.VoucherDetailVM().IGST(cIGST.toFixed(2));
                }
            }

            else if (event.currentTarget.id == "txtTDSAmount") {
                if ((isNaN(self.VoucherDetailVM().Amount()) || self.VoucherDetailVM().Amount() == "" || self.VoucherDetailVM().Amount() == undefined || parseFloat(self.VoucherDetailVM().Amount()) <= 0)
                    && (isNaN(self.VoucherDetailVM().PayableAmount()) || self.VoucherDetailVM().PayableAmount() == "" || self.VoucherDetailVM().PayableAmount() == undefined || parseFloat(self.VoucherDetailVM().PayableAmount()) <= 0)
                ) {
                    self.VoucherDetailVM().Amount(0); self.VoucherDetailVM().TDS(0); self.VoucherDetailVM().TDSPercentage(6);
                    self.VoucherDetailVM().IGST(0); self.VoucherDetailVM().IGSTPercentage(18);
                    self.VoucherDetailVM().PayableAmount(0);
                }
                else {
                    if (isNaN(self.VoucherDetailVM().TDS()) || self.VoucherDetailVM().TDS() == "" || self.VoucherDetailVM().TDS() == undefined || parseFloat(self.VoucherDetailVM().TDS()) <= 0) {
                        self.VoucherDetailVM().TDS(0); self.VoucherDetailVM().TDSPercentage(0);
                    }
                    else {
                        var sTDSPercentage = 0;
                        if ((isNaN(self.VoucherDetailVM().Amount()) || self.VoucherDetailVM().Amount() == "" || self.VoucherDetailVM().Amount() == undefined || parseFloat(self.VoucherDetailVM().Amount()) <= 0)) {
                            if ((isNaN(self.VoucherDetailVM().PayableAmount()) || self.VoucherDetailVM().PayableAmount() == "" || self.VoucherDetailVM().PayableAmount() == undefined || parseFloat(self.VoucherDetailVM().PayableAmount()) <= 0)) {
                                //sTDSPercentage = (parseFloat(self.VoucherDetailVM().PayableAmount()) / parseFloat(self.VoucherDetailVM().TDS()));
                                sTDSPercentage = 0;
                                self.VoucherDetailVM().TDS(0);
                            }
                            else {
                                sTDSPercentage = ((parseFloat(self.VoucherDetailVM().TDS()) / parseFloat(amount)) * 100);
                            }
                        }
                        else {
                            sTDSPercentage = ((parseFloat(self.VoucherDetailVM().TDS()) / parseFloat(self.VoucherDetailVM().Amount())) * 100);
                        }


                        self.VoucherDetailVM().TDSPercentage(sTDSPercentage.toFixed(2));
                    }
                }
            }

            else if (event.currentTarget.id == "txtTDSPercentage") {
                if ((isNaN(self.VoucherDetailVM().Amount()) || self.VoucherDetailVM().Amount() == "" || self.VoucherDetailVM().Amount() == undefined || parseFloat(self.VoucherDetailVM().Amount()) <= 0)
                    && (isNaN(self.VoucherDetailVM().PayableAmount()) || self.VoucherDetailVM().PayableAmount() == "" || self.VoucherDetailVM().PayableAmount() == undefined || parseFloat(self.VoucherDetailVM().PayableAmount()) <= 0)
                ) {
                    self.VoucherDetailVM().Amount(0); self.VoucherDetailVM().TDS(0); self.VoucherDetailVM().TDSPercentage(6);
                    self.VoucherDetailVM().IGST(0); self.VoucherDetailVM().IGSTPercentage(18);
                    self.VoucherDetailVM().PayableAmount(0);
                }
                else {
                    var sTDS = 0;
                    if (isNaN(self.VoucherDetailVM().TDSPercentage()) || self.VoucherDetailVM().TDSPercentage() == "" || self.VoucherDetailVM().TDSPercentage() == undefined || parseFloat(self.VoucherDetailVM().TDSPercentage()) <= 0) {
                        self.VoucherDetailVM().TDSPercentage(0);
                    }
                    else {
                        if ((isNaN(self.VoucherDetailVM().Amount()) || self.VoucherDetailVM().Amount() == "" || self.VoucherDetailVM().Amount() == undefined || parseFloat(self.VoucherDetailVM().Amount()) <= 0)) {
                            if ((isNaN(self.VoucherDetailVM().PayableAmount()) || self.VoucherDetailVM().PayableAmount() == "" || self.VoucherDetailVM().PayableAmount() == undefined || parseFloat(self.VoucherDetailVM().PayableAmount()) <= 0)) {
                                sTDS = 0;
                            }
                            else {
                                sTDS = Math.round((parseFloat(amount) * parseFloat(self.VoucherDetailVM().TDSPercentage())) / 100);
                            }
                        }
                        else {
                            sTDS = Math.round((parseFloat(self.VoucherDetailVM().Amount()) * parseFloat(self.VoucherDetailVM().TDSPercentage())) / 100);
                        }
                    }

                    self.VoucherDetailVM().TDS(sTDS.toFixed(2));
                }
            }


            var CalculatedAmount = 0;
            if (event.currentTarget.id == "txtPayableAmount") {
                self.VoucherDetailVM().Amount(amount.toFixed(2));
            }
            else {
                CalculatedAmount = parseFloat(self.VoucherDetailVM().Amount()) + parseFloat(self.VoucherDetailVM().IGST()) - parseFloat(self.VoucherDetailVM().TDS());
                self.VoucherDetailVM().PayableAmount(CalculatedAmount.toFixed(2));
            }

        }
        else if (self.TaxApplicableType() == "SGST") {

            if (event.currentTarget.id == "txtAmount") {
                if (isNaN(self.VoucherDetailVM().Amount()) || self.VoucherDetailVM().Amount() == "" || self.VoucherDetailVM().Amount() == undefined || parseFloat(self.VoucherDetailVM().Amount()) <= 0) {
                    self.VoucherDetailVM().Amount(0); self.VoucherDetailVM().TDS(0); self.VoucherDetailVM().TDSPercentage(6);
                    self.VoucherDetailVM().CGST(0); self.VoucherDetailVM().CGSTPercentage(9);
                    self.VoucherDetailVM().SGST(0); self.VoucherDetailVM().SGSTPercentage(9);
                }
                else {
                    var cGST = Math.round((parseFloat(self.VoucherDetailVM().Amount()) * parseFloat(self.VoucherDetailVM().CGSTPercentage())) / 100);
                    self.VoucherDetailVM().CGST(cGST.toFixed(2));

                    var sGST = Math.round((parseFloat(self.VoucherDetailVM().Amount()) * parseFloat(self.VoucherDetailVM().SGSTPercentage())) / 100);
                    self.VoucherDetailVM().SGST(sGST.toFixed(2));

                    var sTDS = Math.round((parseFloat(self.VoucherDetailVM().Amount()) * parseFloat(self.VoucherDetailVM().TDSPercentage())) / 100);
                    self.VoucherDetailVM().TDS(sTDS.toFixed(2));
                }
            }
            else if (event.currentTarget.id == "txtCGSTAmount") {
                if ((isNaN(self.VoucherDetailVM().Amount()) || self.VoucherDetailVM().Amount() == "" || self.VoucherDetailVM().Amount() == undefined || parseFloat(self.VoucherDetailVM().Amount()) <= 0)
                    && (isNaN(self.VoucherDetailVM().PayableAmount()) || self.VoucherDetailVM().PayableAmount() == "" || self.VoucherDetailVM().PayableAmount() == undefined || parseFloat(self.VoucherDetailVM().PayableAmount()) <= 0)
                ) {
                    self.VoucherDetailVM().Amount(0); self.VoucherDetailVM().TDS(0); self.VoucherDetailVM().TDSPercentage(6);
                    self.VoucherDetailVM().CGST(0); self.VoucherDetailVM().CGSTPercentage(9);
                    self.VoucherDetailVM().SGST(0); self.VoucherDetailVM().SGSTPercentage(9);
                    self.VoucherDetailVM().PayableAmount(0);
                }
                else {
                    if (isNaN(self.VoucherDetailVM().CGST()) || self.VoucherDetailVM().CGST() == "" || self.VoucherDetailVM().CGST() == undefined || parseFloat(self.VoucherDetailVM().CGST()) <= 0) {
                        self.VoucherDetailVM().CGST(0); self.VoucherDetailVM().CGSTPercentage(0);
                    }
                    else {
                        var cGSTPercentage = 0;
                        if ((isNaN(self.VoucherDetailVM().Amount()) || self.VoucherDetailVM().Amount() == "" || self.VoucherDetailVM().Amount() == undefined || parseFloat(self.VoucherDetailVM().Amount()) <= 0)) {
                            if ((isNaN(self.VoucherDetailVM().PayableAmount()) || self.VoucherDetailVM().PayableAmount() == "" || self.VoucherDetailVM().PayableAmount() == undefined || parseFloat(self.VoucherDetailVM().PayableAmount()) <= 0)) {
                                cGSTPercentage = 9;
                                self.VoucherDetailVM().CGST(0);
                            }
                            else {
                                cGSTPercentage = ((parseFloat(self.VoucherDetailVM().CGST()) / parseFloat(amount)) * 100);
                            }
                        }
                        else {
                            //cGSTPercentage = (parseFloat(self.VoucherDetailVM().Amount()) / parseFloat(self.VoucherDetailVM().CGST()));
                            cGSTPercentage = ((parseFloat(self.VoucherDetailVM().CGST()) / parseFloat(self.VoucherDetailVM().Amount())) * 100);
                        }


                        self.VoucherDetailVM().CGSTPercentage(cGSTPercentage.toFixed(2));
                    }
                }
            }
            else if (event.currentTarget.id == "txtCGSTPercentage") {
                if ((isNaN(self.VoucherDetailVM().Amount()) || self.VoucherDetailVM().Amount() == "" || self.VoucherDetailVM().Amount() == undefined || parseFloat(self.VoucherDetailVM().Amount()) <= 0)
                    && (isNaN(self.VoucherDetailVM().PayableAmount()) || self.VoucherDetailVM().PayableAmount() == "" || self.VoucherDetailVM().PayableAmount() == undefined || parseFloat(self.VoucherDetailVM().PayableAmount()) <= 0)
                ) {
                    self.VoucherDetailVM().Amount(0); self.VoucherDetailVM().TDS(0); self.VoucherDetailVM().TDSPercentage(6);
                    self.VoucherDetailVM().CGST(0); self.VoucherDetailVM().CGSTPercentage(9);
                    self.VoucherDetailVM().SGST(0); self.VoucherDetailVM().SGSTPercentage(9); self.VoucherDetailVM().PayableAmount(0);
                }
                else {
                    var cGST = 0;
                    if (isNaN(self.VoucherDetailVM().CGSTPercentage()) || self.VoucherDetailVM().CGSTPercentage() == "" || self.VoucherDetailVM().CGSTPercentage() == undefined || parseFloat(self.VoucherDetailVM().CGSTPercentage()) <= 0) {
                        self.VoucherDetailVM().CGSTPercentage(0);
                    }
                    else {
                        if ((isNaN(self.VoucherDetailVM().Amount()) || self.VoucherDetailVM().Amount() == "" || self.VoucherDetailVM().Amount() == undefined || parseFloat(self.VoucherDetailVM().Amount()) <= 0)) {
                            if ((isNaN(self.VoucherDetailVM().PayableAmount()) || self.VoucherDetailVM().PayableAmount() == "" || self.VoucherDetailVM().PayableAmount() == undefined || parseFloat(self.VoucherDetailVM().PayableAmount()) <= 0))
                                cGST = 0;
                            else
                                cGST = Math.round((parseFloat(amount) * parseFloat(self.VoucherDetailVM().CGSTPercentage())) / 100);
                        }
                        else {
                            cGST = Math.round((parseFloat(self.VoucherDetailVM().Amount()) * parseFloat(self.VoucherDetailVM().CGSTPercentage())) / 100);
                        }
                    }

                    self.VoucherDetailVM().CGST(cGST.toFixed(2));
                }
            }
            else if (event.currentTarget.id == "txtSGSTAmount") {
                if ((isNaN(self.VoucherDetailVM().Amount()) || self.VoucherDetailVM().Amount() == "" || self.VoucherDetailVM().Amount() == undefined || parseFloat(self.VoucherDetailVM().Amount()) <= 0)
                    && (isNaN(self.VoucherDetailVM().PayableAmount()) || self.VoucherDetailVM().PayableAmount() == "" || self.VoucherDetailVM().PayableAmount() == undefined || parseFloat(self.VoucherDetailVM().PayableAmount()) <= 0)
                ) {
                    self.VoucherDetailVM().Amount(0); self.VoucherDetailVM().TDS(0); self.VoucherDetailVM().TDSPercentage(6);
                    self.VoucherDetailVM().CGST(0); self.VoucherDetailVM().CGSTPercentage(9);
                    self.VoucherDetailVM().SGST(0); self.VoucherDetailVM().SGSTPercentage(9);
                    self.VoucherDetailVM().PayableAmount(0);
                }
                else {
                    if (isNaN(self.VoucherDetailVM().SGST()) || self.VoucherDetailVM().SGST() == "" || self.VoucherDetailVM().SGST() == undefined || parseFloat(self.VoucherDetailVM().SGST()) <= 0) {
                        self.VoucherDetailVM().SGST(0); self.VoucherDetailVM().SGSTPercentage(0);
                    }
                    else {
                        var sGSTPercentage = 0;
                        if ((isNaN(self.VoucherDetailVM().Amount()) || self.VoucherDetailVM().Amount() == "" || self.VoucherDetailVM().Amount() == undefined || parseFloat(self.VoucherDetailVM().Amount()) <= 0)) {
                            if ((isNaN(self.VoucherDetailVM().PayableAmount()) || self.VoucherDetailVM().PayableAmount() == "" || self.VoucherDetailVM().PayableAmount() == undefined || parseFloat(self.VoucherDetailVM().PayableAmount()) <= 0)) {
                                // sGSTPercentage = (parseFloat(self.VoucherDetailVM().PayableAmount()) / parseFloat(self.VoucherDetailVM().SGST()));
                                sGSTPercentage = 9;
                                self.VoucherDetailVM().SGST(0);
                            }
                            else {
                                sGSTPercentage = ((parseFloat(self.VoucherDetailVM().SGST()) / parseFloat(amount)) * 100);
                            }
                        }
                        else {
                            sGSTPercentage = ((parseFloat(self.VoucherDetailVM().SGST()) / parseFloat(self.VoucherDetailVM().Amount())) * 100);
                        }


                        self.VoucherDetailVM().SGSTPercentage(sGSTPercentage.toFixed(2));
                    }
                }
            }
            else if (event.currentTarget.id == "txtSGSTPercentage") {
                if ((isNaN(self.VoucherDetailVM().Amount()) || self.VoucherDetailVM().Amount() == "" || self.VoucherDetailVM().Amount() == undefined || parseFloat(self.VoucherDetailVM().Amount()) <= 0)
                    && (isNaN(self.VoucherDetailVM().PayableAmount()) || self.VoucherDetailVM().PayableAmount() == "" || self.VoucherDetailVM().PayableAmount() == undefined || parseFloat(self.VoucherDetailVM().PayableAmount()) <= 0)
                ) {
                    self.VoucherDetailVM().Amount(0); self.VoucherDetailVM().TDS(0); self.VoucherDetailVM().TDSPercentage(6);
                    self.VoucherDetailVM().CGST(0); self.VoucherDetailVM().CGSTPercentage(9);
                    self.VoucherDetailVM().SGST(0); self.VoucherDetailVM().SGSTPercentage(9); self.VoucherDetailVM().PayableAmount(0);
                }
                else {
                    var sGST = 0;
                    if (isNaN(self.VoucherDetailVM().SGSTPercentage()) || self.VoucherDetailVM().SGSTPercentage() == "" || self.VoucherDetailVM().SGSTPercentage() == undefined || parseFloat(self.VoucherDetailVM().SGSTPercentage()) <= 0) {
                        self.VoucherDetailVM().SGSTPercentage(0);
                    }
                    else {
                        if ((isNaN(self.VoucherDetailVM().Amount()) || self.VoucherDetailVM().Amount() == "" || self.VoucherDetailVM().Amount() == undefined || parseFloat(self.VoucherDetailVM().Amount()) <= 0)) {
                            if ((isNaN(self.VoucherDetailVM().PayableAmount()) || self.VoucherDetailVM().PayableAmount() == "" || self.VoucherDetailVM().PayableAmount() == undefined || parseFloat(self.VoucherDetailVM().PayableAmount()) <= 0)) {
                                sGST = 0;
                            }
                            else {
                                sGST = Math.round((parseFloat(amount) * parseFloat(self.VoucherDetailVM().SGSTPercentage())) / 100);
                            }
                        }
                        else {
                            sGST = Math.round((parseFloat(self.VoucherDetailVM().Amount()) * parseFloat(self.VoucherDetailVM().SGSTPercentage())) / 100);
                        }
                    }

                    self.VoucherDetailVM().SGST(sGST.toFixed(2));
                }
            }
            ////
            else if (event.currentTarget.id == "txtTDSAmount") {
                if ((isNaN(self.VoucherDetailVM().Amount()) || self.VoucherDetailVM().Amount() == "" || self.VoucherDetailVM().Amount() == undefined || parseFloat(self.VoucherDetailVM().Amount()) <= 0)
                    && (isNaN(self.VoucherDetailVM().PayableAmount()) || self.VoucherDetailVM().PayableAmount() == "" || self.VoucherDetailVM().PayableAmount() == undefined || parseFloat(self.VoucherDetailVM().PayableAmount()) <= 0)
                ) {
                    self.VoucherDetailVM().Amount(0); self.VoucherDetailVM().TDS(0); self.VoucherDetailVM().TDSPercentage(6);
                    self.VoucherDetailVM().CGST(0); self.VoucherDetailVM().CGSTPercentage(9);
                    self.VoucherDetailVM().SGST(0); self.VoucherDetailVM().SGSTPercentage(9);
                    self.VoucherDetailVM().PayableAmount(0);
                }
                else {
                    if (isNaN(self.VoucherDetailVM().TDS()) || self.VoucherDetailVM().TDS() == "" || self.VoucherDetailVM().TDS() == undefined || parseFloat(self.VoucherDetailVM().TDS()) <= 0) {
                        self.VoucherDetailVM().TDS(0); self.VoucherDetailVM().TDSPercentage(0);
                    }
                    else {
                        var sTDSPercentage = 0;
                        if ((isNaN(self.VoucherDetailVM().Amount()) || self.VoucherDetailVM().Amount() == "" || self.VoucherDetailVM().Amount() == undefined || parseFloat(self.VoucherDetailVM().Amount()) <= 0)) {
                            if ((isNaN(self.VoucherDetailVM().PayableAmount()) || self.VoucherDetailVM().PayableAmount() == "" || self.VoucherDetailVM().PayableAmount() == undefined || parseFloat(self.VoucherDetailVM().PayableAmount()) <= 0)) {
                                //sTDSPercentage = (parseFloat(self.VoucherDetailVM().PayableAmount()) / parseFloat(self.VoucherDetailVM().TDS()));
                                sTDSPercentage = 0;
                                self.VoucherDetailVM().TDS(0);
                            }
                            else {
                                sTDSPercentage = ((parseFloat(self.VoucherDetailVM().TDS()) / parseFloat(amount)) * 100);
                            }
                        }
                        else {
                            sTDSPercentage = ((parseFloat(self.VoucherDetailVM().TDS()) / parseFloat(self.VoucherDetailVM().Amount())) * 100);
                        }


                        self.VoucherDetailVM().TDSPercentage(sTDSPercentage.toFixed(2));
                    }
                }
            }
            else if (event.currentTarget.id == "txtTDSPercentage") {
                if ((isNaN(self.VoucherDetailVM().Amount()) || self.VoucherDetailVM().Amount() == "" || self.VoucherDetailVM().Amount() == undefined || parseFloat(self.VoucherDetailVM().Amount()) <= 0)
                    && (isNaN(self.VoucherDetailVM().PayableAmount()) || self.VoucherDetailVM().PayableAmount() == "" || self.VoucherDetailVM().PayableAmount() == undefined || parseFloat(self.VoucherDetailVM().PayableAmount()) <= 0)
                ) {
                    self.VoucherDetailVM().Amount(0); self.VoucherDetailVM().TDS(0); self.VoucherDetailVM().TDSPercentage(6);
                    self.VoucherDetailVM().CGST(0); self.VoucherDetailVM().CGSTPercentage(9);
                    self.VoucherDetailVM().SGST(0); self.VoucherDetailVM().SGSTPercentage(9); self.VoucherDetailVM().PayableAmount(0);
                }
                else {
                    var sTDS = 0;
                    if (isNaN(self.VoucherDetailVM().TDSPercentage()) || self.VoucherDetailVM().TDSPercentage() == "" || self.VoucherDetailVM().TDSPercentage() == undefined || parseFloat(self.VoucherDetailVM().TDSPercentage()) <= 0) {
                        self.VoucherDetailVM().TDSPercentage(0);
                    }
                    else {
                        if ((isNaN(self.VoucherDetailVM().Amount()) || self.VoucherDetailVM().Amount() == "" || self.VoucherDetailVM().Amount() == undefined || parseFloat(self.VoucherDetailVM().Amount()) <= 0)) {
                            if ((isNaN(self.VoucherDetailVM().PayableAmount()) || self.VoucherDetailVM().PayableAmount() == "" || self.VoucherDetailVM().PayableAmount() == undefined || parseFloat(self.VoucherDetailVM().PayableAmount()) <= 0)) {
                                sTDS = 0;
                            }
                            else {
                                sTDS = Math.round((parseFloat(amount) * parseFloat(self.VoucherDetailVM().TDSPercentage())) / 100);
                            }
                        }
                        else {
                            sTDS = Math.round((parseFloat(self.VoucherDetailVM().Amount()) * parseFloat(self.VoucherDetailVM().TDSPercentage())) / 100);
                        }
                    }

                    self.VoucherDetailVM().TDS(sTDS.toFixed(2));
                }
            }

            ////
            var CalculatedAmount = 0;
            if (event.currentTarget.id == "txtPayableAmount") {
                self.VoucherDetailVM().Amount(amount.toFixed(2));
            }
            else {
                CalculatedAmount = parseFloat(self.VoucherDetailVM().Amount()) + parseFloat(self.VoucherDetailVM().CGST()) + parseFloat(self.VoucherDetailVM().SGST()) - parseFloat(self.VoucherDetailVM().TDS());
                self.VoucherDetailVM().PayableAmount(CalculatedAmount.toFixed(2));
            }
        }
    }

    self.SaveExpenseVoucher = function () {
        if ($("#ExpenseVoucher").validationEngine('validate', { validateNonVisibleFields: false })) {
            var isSave = 0;
            if (self.ExpenseVoucherDetailList().length > 0) {
                //self.VoucherWorkCodePrototypeVM.push.apply(self.ExpenseVoucherWorkDetailsRelationVM, self.RemovedExpenseVoucherWorkDetailsRelationVM());
                var url = '/Payment/SaveExpenseVoucher';

                if (new Date((self.VoucherMasterVM().VoucherDate())) == 'Invalid Date' && self.VoucherMasterVM().VoucherDate() != null) {
                    self.VoucherMasterVM().VoucherDate(new Date(parseInt(self.VoucherMasterVM().VoucherDate().replace(/(^.*\()|([+-].*$)/g, ''))));
                }

                var amount = 0;
                var NetPayableamount = 0;
                var isValidate = 1;
                $.each(self.ExpenseVoucherDetailList(), function (index, val) {
                    if (parseInt(val.Amount()) <= 0 || parseInt(val.PayableAmount()) <= 0) {
                        Common.DisplayError("Taxable and Payable Amount should be greater than zero.");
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
                if (parseInt(self.VoucherMasterVM().NetPayable()) <= 0) {
                    Common.DisplayError("Net Payable Amount should be greater than zero.");
                    isValidate = 0;
                    return false;
                }

                NetPayableamount = self.VoucherMasterVM().NetPayable();
                var _payAmount = 0;
                if (self.VoucherMasterVM().VoucherTypeId() == 2 || self.VoucherMasterVM().VoucherTypeId() == 3) {
                    $.each(self.VoucherPartyList(), function (index, val) {
                        if (parseInt(val.PayAmount()) <= 0) {
                            Common.DisplayError("Party Pay Amount should be greater than zero.");
                            isValidate = 0;
                            return false;
                        }
                        else {
                            _payAmount = parseInt(_payAmount) + parseInt(val.PayAmount());
                        }
                    })

                    if (parseFloat(_payAmount) < parseFloat(NetPayableamount)) {
                        Common.DisplayError("Party Pay Amount is less than Net Payable Amount.");
                        isValidate = 0;
                        return false;
                    }
                    if (parseFloat(_payAmount) > parseFloat(NetPayableamount)) {
                        Common.DisplayError("Party Pay Amount is greater than Net Payable Amount.");
                        isValidate = 0;
                        return false;
                    }
                }
                else {
                    self.VoucherPartyList()[0].PayAmount(NetPayableamount);
                }
                ////VoucherWorkCodeList
                //var _WorkCodeBudget = self.VoucherWorkCodeVM().WorkCodeBudgetBalance();
                //if (parseFloat(_WorkCodeBudget) < parseFloat(self.VoucherMasterVM().GrossAmount())) {
                //    Common.DisplayError("Gross Amount shouldn't greater than Balance Amount.");
                //    isValidate = 0;
                //    return false;
                //}
                // work code validation
                if (expense.WorkCodeRadioButton() == "1") {
                    var _balance = 0;
                    var _grossAmount = self.VoucherMasterVM().GrossAmount();
                    $.each(self.VoucherWorkCodeList(), function (index, val) {
                        _balance = parseInt(_balance) + parseInt(val.Balance());
                    });

                    if (parseInt(_balance) < parseInt(_grossAmount)) {
                        Common.DisplayError("Workcode Budget Balance Amount is less than Gross Amount.");
                        isValidate = 0;
                        return false;
                    }

                }


                if (isValidate == 1) {
                    if (expense.WorkCodeRadioButton() == "2") {
                        self.VoucherMasterVM().IsWorkCode(false);
                        self.VoucherWorkCodeList(null);
                    }
                    else {
                        self.VoucherMasterVM().IsWorkCode(true);
                        self.VoucherWorkCodeList()[0].ExpenseAmount(NetPayableamount);
                    }
                    ////skumar
                    //if (self.VoucherMasterVM().VoucherTypeId() != 4) {
                    //    self.VoucherWorkCodeList()[0].ExpenseAmount(NetPayableamount);
                    //    //self.VendorDetail().PayAmount(NetPayableamount);
                    //}

                    //if (self.VoucherMasterVM().VoucherTypeId() != 2) {
                    //    if (self.VoucherMasterVM().VoucherTypeId() != 3) {
                    //        self.VoucherPartyList()[0].PayAmount(NetPayableamount);
                    //    }
                    //}

                    var dataToPost = ko.toJSON({
                        ActionTypeId: 1,
                        ExpenseVoucherMasterVM: self.VoucherMasterVM,
                        ExpenseVoucherDetailList: self.ExpenseVoucherDetailList,
                        ExpenseVoucherWorkCodeList: self.VoucherWorkCodeList,
                        ExpenseVoucherDeductionList: self.ExpenseDeductionList,
                        ExpenseVoucherOrderDetailList: self.VoucherPartyList
                    });
                    Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveExpenseVoucherSuccessHandler);
                }
            }
            else {
                Common.DisplayError("Add an Expense First.");
            }
        }
        else {
            $("#ExpenseVoucher").validationEngine({});
        }
    }

    self.SaveExpenseVoucherSuccessHandler = function (response) {
        if (response.ReturnType == "SUCCESS") {
            alertify.alert("Expense Voucher", "Voucher saved successfully. Voucher No.[" + response.ExpenseVoucherMasterVM.VoucherNumber + "]", function () { window.location.reload(true); });
            //window.location.reload(true);
        }
        else {
            alertify.error("Provider failed to save data, try again.");
        }
    }

    self.CancelData = function (expense) {
        window.location.href = "/Payment/ManageExVouchers";
    }

    self.ClearInputFields = function () {
        self.VoucherMasterVM(new VoucherMasterPrototype());
        self.VoucherMasterVM().EntryType('CA');
        self.VoucherMasterVM().ProjectType('SL');
        $('#InvoiceDate').data("kendoDatePicker").value('');
        jQuery("#PartyKendoComboBox").data("kendoComboBox").value('');

        self.VoucherPartyList.removeAll();
        self.VoucherOrderVM(new VoucherOrderDetailPrototype());

        self.VoucherWorkCodeList.removeAll();
        self.VoucherWorkCodeVM(new VoucherDetailsPrototype());

        self.VoucherDetailVM(new VoucherDetailsPrototype());
        self.ExpenseVoucherDetailList.removeAll();
        //self.ExpenseVoucherDetailList.push(new VoucherDetailsPrototype());

        self.AccountHeadDropDownList.removeAll();

        self.DeductionVM(new ExpenseDeductionPrototype());
        self.ExpenseDeductionList.removeAll();
        //self.ExpenseDeductionList.push(new ExpenseDeductionPrototype());

        //$('.cb-detail').show();
    }

    //Expense Voucher Master
    self.BindExpenseVoucherMaster = function (VoucherID) {
        Common.Ajax('GET', '/Payment/GetExpenseVoucherMasterByVoucherCode', { VoucherCode: VoucherID }, 'json', self.ExpenseVoucherMasterSuccessResponse);
    }
    self.ExpenseVoucherMasterSuccessResponse = function (response) {
        ko.mapping.fromJS(response, {}, self.VoucherMasterVM);

        if (response.VoucherTypeId != 4) {
            if (response.TaxApplicableType == "IGST") {
                $("#ExpenseGrid").data("kendoGrid").hideColumn(4);
                $("#ExpenseGrid").data("kendoGrid").hideColumn(5);
                $("#ExpenseGrid").data("kendoGrid").hideColumn(6);
                $("#ExpenseGrid").data("kendoGrid").hideColumn(7);
            }
            else if (response.TaxApplicableType == "SGST") {
                $("#ExpenseGrid").data("kendoGrid").hideColumn(3);
                $("#ExpenseGrid").data("kendoGrid").hideColumn(6);
                $("#ExpenseGrid").data("kendoGrid").hideColumn(7);
            }
        }
        else {
            if (response.TaxApplicableType == "IGST") {
                $("#ExpenseGrid").data("kendoGrid").hideColumn(4);
                $("#ExpenseGrid").data("kendoGrid").hideColumn(5);
                //$("#ExpenseGrid").data("kendoGrid").showColumn(6);
                //$("#ExpenseGrid").data("kendoGrid").showColumn(7);
            }
            else if (response.TaxApplicableType == "SGST") {
                $("#ExpenseGrid").data("kendoGrid").hideColumn(3);
                //$("#ExpenseGrid").data("kendoGrid").showColumn(4);
                //$("#ExpenseGrid").data("kendoGrid").showColumn(5);
            }
        }

        //self.DisplayProjectOrderTypeById(response.ProjectOrderTypeId);
    }
    //Expense Voucher Details
    self.BindExpenseVoucherDetails = function (VoucherID) {
        Common.Ajax('GET', '/Payment/GetExpenseVoucherMasterDetailByVoucherCode', { VoucherCode: VoucherID }, 'json', self.ExpenseVoucherDetailsSuccessResponse);
    }
    self.ExpenseVoucherDetailsSuccessResponse = function (response) {
        ko.mapping.fromJS(response, {}, self.ExpenseVoucherDetailList);
    }
    //Expense Voucher WorkCode Relation
    self.BindExpenseVoucherWorkCodeRelation = function (VoucherID) {
        Common.Ajax('GET', '/Payment/GetExpenseVoucherWorkCodeDetailRelationByVoucherCode', { VoucherCode: VoucherID }, 'json', self.ExpenseVoucherWorkCodeRelationSuccessResponse);
    }
    self.ExpenseVoucherWorkCodeRelationSuccessResponse = function (response) {
        ko.mapping.fromJS(response, {}, self.VoucherWorkCodeList);
    }
    //Expense Voucher Order Detail
    self.BindExpenseVoucherOrderDetail = function (VoucherID) {
        Common.Ajax('GET', '/Payment/GetExpenseVoucherOrderDetailByVoucherCode', { VoucherCode: VoucherID }, 'json', self.ExpenseVoucherOrderDetailSuccessResponse);
    }
    self.ExpenseVoucherOrderDetailSuccessResponse = function (response) {
        ko.mapping.fromJS(response, {}, self.VoucherPartyList);
        ko.mapping.fromJS(response[0], {}, self.VoucherOrderVM);
    }
    //Expense Voucher Deduction
    self.BindExpenseVoucherDeductions = function (VoucherID) {
        Common.Ajax('GET', '/Payment/GetExpenseVoucherDeductionsByVoucherCode', { VoucherCode: VoucherID }, 'json', self.ExpenseVoucherDeductionSuccessResponse);
    }
    self.ExpenseVoucherDeductionSuccessResponse = function (response) {
        ko.mapping.fromJS(response, {}, self.ExpenseDeductionList);
    }

    self.Approved = function () {
        $('#SetRemarkPopUp').modal('show');
        self.VoucherMasterVM().IsApproved(parseInt(approved));
        self.VoucherMasterVM().ApprovedBy(parseInt(UserId));
    }

    self.Rejected = function () {
        $('#SetRemarkPopUp').modal('show');
        self.VoucherMasterVM().IsApproved(parseInt(rejected));
        self.VoucherMasterVM().ApprovedBy(parseInt(UserId));
    }

    //approve or reject voucher
    self.SaveVoucherStatus = function () {
        //return false;
        var totalpayAmount = 0;
        var balanceAmount = 0;
        $.each(self.ExpenseVoucherDetailList(), function (index, val) {
            totalpayAmount = parseInt(totalpayAmount) + parseInt(val.PayableAmount());
        })
        if (self.VoucherWorkCodeList() != undefined && self.VoucherWorkCodeList().length > 0) {
            $.each(self.VoucherWorkCodeList(), function (index, val) {
                balanceAmount = parseInt(balanceAmount) + parseInt(val.Balance());
            })
        }

        if (balanceAmount > 0 && parseInt(totalpayAmount) > parseInt(balanceAmount)) {
            alertify.error("Payable Amount is greater than Balance Amount, Contact Administration");
            return false;
        }
        else if ($("#ExpenseVoucher").validationEngine('validate', { validateNonVisibleFields: false })) {
            var url = '/Payment/SaveExpenseVoucherStatus';

            if (self.ExpenseVoucherMasterVM().VoucherCode() != undefined && self.ExpenseVoucherMasterVM().VoucherCode() != null && self.ExpenseVoucherMasterVM().VoucherCode() != "") {
                var dataToPost = ko.toJSON({
                    ExpenseVoucherMasterVM: self.ExpenseVoucherMasterVM,
                    ExpenseVoucherDetailsVM: self.ExpenseVoucherDetailList,
                    ExpenseOrderDetailVM: self.VoucherPartyList,
                    ExpenseVoucherWorkDetailsRelationVM: self.VoucherWorkCodeList,
                    ExpenseDeductionVM: self.ExpenseDeductionList
                });
                Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', VoucherApprovalSuccessResponse);

                function VoucherApprovalSuccessResponse(response) {
                    if (response.ReturnType == "SUCCESS") {
                        alertify.alert('EXPENSE VOUCHER', 'Voucher status updated successfully!', function () { window.location.href = "/Payment/ManageExVouchers"; });
                    }
                    else
                        Common.DisplayError('Provider failed to update. Please Contact Admin.');
                }
            }
            else {

            }
        }
        else {
            $("#ExpenseVoucher").validationEngine({});
        }
    }
}
