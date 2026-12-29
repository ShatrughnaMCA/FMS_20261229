var ExpenseVoucherMasterPrototype = function (data) {
    var self = this;
    self.VoucherCode = ko.observable();
    self.VoucherNumber = ko.observable();
    self.VoucherDate = ko.observable();
    self.DepartmentId = ko.observable();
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

    self.WorkOrderName = ko.observable();
    self.ProjectOrderTypeId = ko.observable(1);
    self.PartyCode = ko.observable();
    self.VoucherTypeId = ko.observable(1);
    self.ContractBondNo = ko.observable();
    self.ProjectName = ko.observable();
    self.FYCode = ko.observable("2023-24");
    self.ActionTypeId = ko.observable(2);

    self.DivisionRegisterNo = ko.observable();
    self.CentralAccountRegisterNo = ko.observable();

    self.GrossAmount = ko.observable();
    self.TotalGST = ko.observable();
}

var ExpenseVoucherDetailsPrototype = function (data) {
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

    if (data != null)
        ko.mapping.fromJS(data, {}, self);
}

var ExpenseVoucherWorkDetailsRelation = function (data) {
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

    if (data != null)
        ko.mapping.fromJS(data, {}, self);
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

var ExpenseDeductionPrototype = function (data) {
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

var ExpenseVoucher = function (data) {
    var self = this;
    self.ExpenseVoucherTypeId = ko.observable();// General,Land,Salary,Cash; either for single or multiple workcode
    //self.VoucherTypeId = ko.observable("1");
    self.ProjectOrderTypeId = ko.observable(6);
    self.IsWorkCode = ko.observable("1");

    self.TaxTypeId = ko.observable("1");
    self.TaxApplicableType = ko.observable();
    self.VoucherCode = ko.observable();
    self.ActionTypeId = ko.observable(2);

    self.IsMultipleParty = ko.observable(false);
    self.IsMultipleWorkCode = ko.observable(false);

    self.ExpenseVoucherMasterVM = ko.observable(new ExpenseVoucherMasterPrototype());
    self.ExpenseDetailVM = ko.observable(new ExpenseVoucherDetailsPrototype());
    self.ProjectVM = ko.observable(new ProjectPrototype());
    self.VoucherWorkCodeVM = ko.observable(new ExpenseVoucherWorkDetailsRelation());
    self.DeductionVM = ko.observable(new ExpenseDeductionPrototype());

    //self.DepartmentDropDownList = ko.observableArray([]);
    //self.DivisionDropDownList = ko.observableArray([]); 
    self.AccountHeadDropDownList = ko.observableArray([]);
    self.VoucherPartyList = ko.observableArray([]);
    self.ExpenseVoucherWorkCodeList = ko.observableArray([]);
    self.ExpenseVoucherDetailList = ko.observableArray([]);
    self.ExpenseDeductionList = ko.observableArray([]);
    self.TDSDropDownList = ko.observableArray([]);
    self.DeductionDropDownList = ko.observableArray([]);

    self.ExpenseVoucherTypeList = ko.observableArray(
        [
            { Text: "GENERAL", Value: 1 },
            { Text: "SALARY", Value: 2 },
            { Text: "LAND", Value: 3 },
            { Text: "LABOUR", Value: 4 }//,
            //{ Text: "CASH", Value: 5 }
        ]
    );

    self.ProjectOrderTypeList = ko.observableArray(
        [
            { Text: "CONTRACT BOND NO", Value: 1 },
            { Text: "WORK ORDER", Value: 2 },
            { Text: "SUPPLY ORDER", Value: 3 },
            { Text: "EOI", Value: 4 },
            { Text: "MOU", Value: 5 },
            { Text: "OTHER", Value: 6 }
        ]
    );

    self.ExpenseDetailTotalAmount = ko.observable();
    //self.ExpenseDetailTotalTaxableValue = ko.observable();
    //self.ExpenseDetailTotalGSTValue = ko.observable();
    //self.ExpenseDetailTotalTDSValue = ko.observable();
    //self.ExpenseDetailGrossValue = ko.observable();
    //self.ExpenseDetailOtherDeductionValue = ko.observable();

    //self.Security = ko.observable();
    //self.MiscellaneousDeposit = ko.observable();
    //self.LabourCess = ko.observable();
    //self.OtherDeductionOrRecoveryAmount = ko.observable();

    //self.TotalDeduction = ko.observable();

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

        ko.mapping.fromJS(sum, {}, self.ExpenseDetailTotalAmount);
        //ko.mapping.fromJS(taxableAmount, {}, self.ExpenseDetailTotalTaxableValue);
        //ko.mapping.fromJS(taxAmount, {}, self.ExpenseDetailTotalGSTValue);
        //ko.mapping.fromJS(tdsAmount, {}, self.ExpenseDetailTotalTDSValue);
        //ko.mapping.fromJS(otherDeduction, {}, self.ExpenseDetailOtherDeductionValue);
        //ko.mapping.fromJS(grossAmount, {}, self.ExpenseDetailGrossValue);
        //ko.mapping.fromJS(totalDeduction, {}, self.TotalDeduction);

        self.ExpenseVoucherMasterVM().GrossAmount(grossAmount);
        self.ExpenseVoucherMasterVM().Amount(taxableAmount);
        self.ExpenseVoucherMasterVM().NetPayable(sum);
        self.ExpenseVoucherMasterVM().TDSTotal(tdsAmount);
        self.ExpenseVoucherMasterVM().TotalGST(taxAmount);
        self.ExpenseVoucherMasterVM().OtherDeductionTotal(otherDeduction);
        return sum;
    }, this);

    self.InitializeExpenseVoucherDetail = function (voucherCode) {
        //self.BindProjectOrderTypeDropDownList();
        //self.BindDepartmentDropDownList();
        //self.BindDivisionDropDownList();
        //self.BindDeductionDropDownList();

        //self.BindComboBoxContractorBond();
        //self.BindComboBoxContractorName();
        //self.BindDropDownWorkCode();
        //self.TaxTypeClickEvent();
        //self.BindIncomeTaxTypeDropDown();
        //self.BindAccountHeadDropDownList();

        self.GetExpenseVoucherDetail(voucherCode);
    }

    // get data by voucher code
    self.GetExpenseVoucherDetail = function (vcode) {
        
        Common.Ajax('GET', '/Payment/GetExpenseVoucherDataByVoucherCode', { VoucherCode: vcode }, 'json', ExpenseVoucherDataSuccessHandler);
        function ExpenseVoucherDataSuccessHandler(response) {
            ko.mapping.fromJS(response.ExpenseVoucherMasterVM, {}, self.ExpenseVoucherMasterVM);
            ko.mapping.fromJS(response.ExpenseVoucherDetailList, {}, self.ExpenseVoucherDetailList);
            ko.mapping.fromJS(response.ExpenseVoucherWorkCodeList, {}, self.ExpenseVoucherWorkCodeList);
            //ko.mapping.fromJS(response.ExVoucherWorkCodeVM, {}, self.ExVoucherWorkCodeVM);
            
            ko.mapping.fromJS(response.ExpenseVoucherDeductionList, {}, self.ExpenseDeductionList);
            ko.mapping.fromJS(response.ExpenseVoucherOrderDetailList, {}, self.VoucherPartyList);
            
            self.BindProjectOrderTypeDropDownList();
            self.BindDepartmentDropDownList();
            self.BindDivisionDropDownList();
            self.BindDeductionDropDownList();

            self.BindComboBoxContractorBond();
            self.BindComboBoxContractorName();
            self.BindDropDownWorkCode();
            self.TaxTypeClickEvent();
            self.BindIncomeTaxTypeDropDown();
            self.BindAccountHeadDropDownList();

            if (response.ExpenseVoucherWorkCodeList.length > 0) {
                self.IsWorkCode("1");
            }
            else {
                self.IsWorkCode("2");
            }

            if (response.ExpenseVoucherMasterVM.VoucherTypeId == 4) {
                self.IsWorkCode("3");
                self.IsMultipleWorkCode(true);
            }
            if (response.ExpenseVoucherMasterVM.VoucherTypeId == 2 || response.ExpenseVoucherMasterVM.VoucherTypeId == 3) {
                self.IsMultipleParty(true);
            }

            //if (response.ExpenseVoucherMasterVM.ProjectOrderTypeId != 1) {
            //    self.ProjectVM().ContractBondNo(response.ProjectOrderVM.BondNo);
            //}

            //self.BindSubDepartmentDropDownByDepartmentId(self.ExpenseVoucherMasterVM().DepartmentId());
            //self.DisplayDataByVoucherTypeId(response.ExpenseVoucherMasterVM.VoucherTypeId);
            //self.DisplayProjectOrderTypeById(response.ExpenseVoucherMasterVM.ProjectOrderTypeId);

            //$('#DDLVoucherType').data("kendoDropDownList").enable(false);
            //$('#ddlProjectOrderType').data("kendoDropDownList").enable(false);


            //$("#ComboBoxContractBondNo").data("kendoComboBox").dataSource.read();
            //$("#ComboBoxContractBondNo").data("kendoComboBox").value(self.ProjectVM().ProjectId());
            //$("#ComboBoxContractBondNo").data("kendoComboBox").text(self.ProjectVM().BondNo());

            //$("#PartyNameList").data("kendoComboBox").dataSource.read();
            //$("#PartyNameList").data("kendoComboBox").text(self.VendorDetail().PartyName());
            
        }
    }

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

            var deptId = item == 1 ? 93 : (item == 2 ? 80 : (item == 3 ? 82 : (item == 4 ? 0 : (item == 5 ? 85 : 0))));
            self.ExpenseVoucherMasterVM().DepartmentId(deptId);
            //$('#DepartmentDropDownList').data("kendoDropDownList").dataSource.value(deptId);


            //for expense details
            if (item == 4) {
                self.TaxTypeId("3");
                self.ExpenseVoucherMasterVM().TaxApplicableType('EPF');
                self.TaxApplicableType('EPF');
                self.TaxTypeClickEvent();
            }
            else {
                self.TaxTypeId("1");
                self.ExpenseVoucherMasterVM().TaxApplicableType('SGST');
                self.TaxApplicableType('SGST');
                self.TaxTypeClickEvent();
            }
        }
        else {
            self.IsMultipleParty(false);
        }
    }

    self.ExpenseVoucherMasterVM().VoucherTypeId.subscribe(function (item) {
        if (item != undefined && item != "" && item != null) {
            item = parseInt(item);
            self.ExpenseVoucherTypeId(item);
            expense.ExpenseVoucherMasterVM().VoucherTypeId(item);
            self.DisplayGridColumnByVoucherType(item);
        }
        else {
            self.ClearInputFields();
        }
    });

    self.DisplayProjectOrderTypeLabel = function (item) {
        if (item != undefined && item != "" && item != null) {
            item = parseInt(item);
            var ordno = "Work Order No and Date";
            var ordname = "Project Name";
            if (item == 1) {
                ordno = "Contrat Bond No and Date";
                ordname = "Project Name";
            }
            else if (item == 2) {
                ordno = "Work Order No and Date";
                ordname = "Work Order Name";
            }
            else if (item == 3) {
                ordno = "Supply Order No and Date";
                ordname = "Supply Order Name";
            }
            else if (item == 4) {
                ordno = "EOI Order No and Date";
                ordname = "EOI Order Name";
            }
            else if (item == 5) {
                ordno = "MOU Order No and Date";
                ordname = "MOU Order Name";
            }
            else if (item == 6) {
                ordno = "Order No and Date";
                ordname = "Order Name";
            }
            $('.lbl-project-order-no').html(ordno);
            $('.lbl-project-order-name').html(ordname);

        }
        else {
            $('.lbl-project-order-no').html("Work Order No and Date");
            $('.lbl-project-order-name').html("Work Order Name");
        }
    }

    self.ExpenseVoucherMasterVM().ProjectOrderTypeId.subscribe(function (item) {
        if (item != undefined && item != "" && item != null) {
            item = parseInt(item);
            self.ProjectOrderTypeId(item);
            self.ProjectVM().OrderTypeId(item);
            self.DisplayProjectOrderTypeLabel(item);
            if (item == 6) {
                //$("#ComboBoxContractBondNo").data("kendoComboBox").dataSource.read();
                var ordercb = $("#PartyKendoComboBox").data("kendoComboBox");
                ordercb.enable(true);
            }
            else {
                $("#PartyKendoComboBox").data("kendoComboBox").enable(false);
            }
        }
        else {
            self.ProjectVM(new ProjectPrototype());
            //self.ProjectOrderTypeId(6);
            //self.ProjectVM().OrderTypeId(6);
            //self.DisplayProjectOrderTypeLabel(6);
        }

        self.DisplayKendoGridColumnByOrderTypeId(item);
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

    //Department Drop Down
    self.BindDepartmentDropDownList = function () {
        jQuery("#DepartmentDropDownList").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetDepartmentListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Department",
            "dataValueField": "DepartmentId",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "optionLabel": "--Select Department--"
        });
    }

    self.BindDivisionDropDownList = function () {
        jQuery("#DivisionDropDownList").kendoDropDownList({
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
            "optionLabel": "--Select Division--",
            "cascadeFrom": "DepartmentDropDownList",
            "cascadeFromField": "DepartmentId"
        });
    }

    self.ExpenseVoucherMasterVM().DepartmentId.subscribe(function (item) {
        if (item != "" && !isNaN(item) && item != null) {

        }
        else {

        }
    });

    self.ExpenseVoucherMasterVM().SubDepartmentId.subscribe(function (item) {
        ////jQuery("#ComboBoxContractBondNo").data("kendoComboBox").dataSource.read();
        //$('#WorkCodeKendoComboBox').data("kendoComboBox").dataSource.read();
        self.BindAccountHeadDropDownList();
    });

    self.BindProjectOrderTypeDropDownList = function () {
        jQuery("#ProjectOrderTypeDropDownList").kendoComboBox({
            "dataSource": self.ProjectOrderTypeList(),
            "dataTextField": "Text",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "Value",
            "placeholder": "--select type--"
        });
    };

    self.BindComboBoxContractorBond = function () {
        jQuery("#ComboBoxContractBondNo").kendoComboBox({
            "change": self.ContractBondChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetProjectPartyDetailAsDataSource", "data": self.FilterContractBond } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "BondNo",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "ProjectId",
            "placeholder": "--Select Bond--",
            "cascadeFrom": "ProjectOrderTypeDropDownList",
            "cascadeFromField": "OrderTypeId"
        });
    };

    self.FilterContractBond = function () {
        return {
            DivisionId: self.ExpenseVoucherMasterVM().SubDepartmentId(),
            OrderTypeId: self.ExpenseVoucherMasterVM().ProjectOrderTypeId()
        }
    }

    self.ContractBondChangeEvent = function (e, vm) {
        if (self.ProjectVM().ProjectId() != "" && self.ProjectVM().ProjectId() != undefined) {
            if (isNaN(self.ProjectVM().ProjectId())) {
                var _othercb = self.ProjectVM().ProjectId();
                self.ProjectVM().ProjectId(6);
                self.ProjectVM().BondNo(_othercb);
            }
            else {
                ko.mapping.fromJS(e.sender.dataSource._data.find(d => d.ProjectId == e.sender._cascadedValue), {}, self.ProjectVM);
                self.ExpenseVoucherMasterVM().ContractorVendorCode(self.ProjectVM().PartyId());

                self.BindProjectWorkCodeDetail(self.ProjectVM().DivisionId(), self.ProjectVM().WorkCodeId());
                var party = new ProjectPrototype();
                ko.mapping.fromJS(self.ProjectVM(), {}, party);
                self.VoucherPartyList.push(party);
                $('.cb-detail').css("display", "none");
                self.DisplayGridColumnByVoucherType(self.ExpenseVoucherMasterVM().VoucherTypeId());
            }
        }
        else {
            self.ProjectVM(new ProjectPrototype());
            self.ExpenseVoucherMasterVM().ContractorVendorCode('');
            self.VoucherPartyList.removeAll();
            self.ExpenseVoucherWorkCodeList.removeAll();
            $('.cb-detail').show();
        }
        self.IsWorkCode("1");
        if (self.ExpenseVoucherMasterVM().ProjectOrderTypeId() != 1) {
            //jQuery("#PartyKendoComboBox").data("kendoComboBox").dataSource.read();
        }
    }

    self.BindProjectWorkCodeDetail = function (divisionId, workCodeId) {
        $.ajax({
            type: "GET",
            dataType: "Json",
            data: { DivisionId: self.ProjectVM().DivisionId(), WorkCode: self.ProjectVM().WorkCodeId() },
            url: '/Payment/GetWorkCodeListForExpenseVoucherAsDataSource',
            success: function (response) {
                ko.mapping.fromJS(response.Data[0], {}, self.VoucherWorkCodeVM);
                var wcdata = new ExpenseVoucherWorkDetailsRelation();
                ko.mapping.fromJS(self.VoucherWorkCodeVM(), {}, wcdata);
                if (self.ExpenseVoucherWorkCodeList().length == 0) {
                    self.ExpenseVoucherWorkCodeList.push(wcdata);
                }
                self.BindAccountHeadDropDownList(self.ProjectVM().WorkCodeId());
            }
        });
    }

    self.BindComboBoxContractorName = function () {
        jQuery("#PartyKendoComboBox").kendoComboBox({
            "change": self.PartyNameChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetPartyDetailsForExpenseVoucherAsDataSource", "data": self.FilterVendorId } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "PartyName",
            "dataValueField": "PartyId",
            "template": "<label>#=PartyName# [#=PartyCode#]</label>",
            "filter": "contains",
            "height": 290, "minLength": 3,
            "placeholder": "--Select Party--"
        });
    }

    self.FilterVendorId = function () {
        var pid = $('#vendorComboId').val();
        pid = (pid == "" || pid == undefined) ? 0 : pid
        return { PartyId: pid }
    }
    self.PartyNameChangeEvent = function (e, vm) {
        if (self.ExpenseVoucherMasterVM().ContractorVendorCode() != "" && self.ExpenseVoucherMasterVM().ContractorVendorCode() != undefined) {
            //ko.mapping.fromJS(e.sender.dataSource._data.find(d => d.PartyId == e.sender._cascadedValue), {}, self.VendorDetail);
            //expense.ExpenseVoucherMasterVM().PartyId(e.sender._cascadedValue);
            //expense.ProjectVM().PartyId(e.sender._cascadedValue);
            ko.mapping.fromJS(e.sender.dataSource._data.find(d => d.PartyId == e.sender._cascadedValue), {}, self.ProjectVM);
            expense.ExpenseVoucherMasterVM().PartyId(e.sender._cascadedValue);
        }
        else {
            //self.VendorDetail(new PartyPrototype());
            //expense.ProjectVM().PartyId('');
            self.ProjectVM(new ProjectPrototype());
            self.ExpenseVoucherMasterVM().PartyId('');
            self.ExpenseVoucherMasterVM().ContractorVendorCode('');
            jQuery("#PartyKendoComboBox").data("kendoComboBox").dataSource.read();
        }
    }

    self.AddMultipleParty = function () {
        var flag = true;
        if (self.ExpenseVoucherMasterVM().VoucherTypeId() == undefined || self.ExpenseVoucherMasterVM().VoucherTypeId() == "") {
            flag = false;
            alertify.error("Please select Voucher Type.");
            return false;
        }
        else if (self.ExpenseVoucherMasterVM().ProjectOrderTypeId() == 6) {
            if (self.ProjectVM().ProjectId() == undefined || self.ProjectVM().ProjectId() == "" || self.ProjectVM().ProjectId() == null) {
                flag = false;
                alertify.error("Please enter order number.");
                return false;
            }
            else {
                var _othercb = self.ProjectVM().ProjectId();
                self.ProjectVM().ProjectId(6);
                self.ProjectVM().BondNo(_othercb);
            }

            if (self.ProjectVM().ProjectName() == undefined || self.ProjectVM().ProjectName() == "" || self.ProjectVM().ProjectName() == null) {
                flag = false;
                alertify.error("Please enter order name.");
                return false;
            }
        }
        else if (self.ExpenseVoucherMasterVM().ProjectOrderTypeId() != 6) {
            if (self.ProjectVM().ProjectId() == undefined || self.ProjectVM().ProjectId() == "" || self.ProjectVM().ProjectId() == null) {
                flag = false;
                alertify.error("Please select project order type and bond/work/supply number.");
                return false;
            }
        }
        else if (self.ExpenseVoucherMasterVM().ContractorVendorCode() == undefined || self.ExpenseVoucherMasterVM().ContractorVendorCode() == "") {
            flag = false;
            alertify.error("Please select Party/Contractor.");
            return false;
        }

        if (flag) {
            var party = new ProjectPrototype();
            ko.mapping.fromJS(self.ProjectVM(), {}, party);
            if (self.ExpenseVoucherMasterVM().VoucherTypeId() == 2 || self.ExpenseVoucherMasterVM().VoucherTypeId() == 3) {
                var payamount = self.ProjectVM().PayAmount();
                if (isNaN(payamount) || payamount == "" || payamount == undefined || payamount == null) {
                    flag = false;
                    alertify.error("Please enter valid party pay amount");
                    return false;
                }
                else {
                    if (self.VoucherPartyList().length == 0) {
                        self.VoucherPartyList.push(party);
                        self.ProjectVM(new ProjectPrototype());
                        $('#PayAmount').data("kendoNumericTextBox").value('');
                        jQuery("#PartyKendoComboBox").data("kendoComboBox").value('');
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
                        self.ProjectVM(new ProjectPrototype());
                        $('#PayAmount').data("kendoNumericTextBox").value('');
                        jQuery("#PartyKendoComboBox").data("kendoComboBox").value('');
                    }
                }
            }
            else {
                if (self.VoucherPartyList().length == 0) {
                    self.VoucherPartyList.push(party);
                    self.ProjectVM(new ProjectPrototype());
                    $('#PayAmount').data("kendoNumericTextBox").value('');
                    jQuery("#PartyKendoComboBox").data("kendoComboBox").value('');
                }
                else {
                    alertify.error("Multiple Parties are not allowed in this Voucher Type");
                    self.ProjectVM(new ProjectPrototype());
                    $('#PayAmount').data("kendoNumericTextBox").value('');
                    jQuery("#PartyKendoComboBox").data("kendoComboBox").value('');
                    return false;
                }
            }

            jQuery("#PartyKendoComboBox").data("kendoComboBox").dataSource.read();
            self.DisplayGridColumnByVoucherType(parseInt(self.ExpenseVoucherMasterVM().VoucherTypeId()));
        }
    }

    self.RemovePartyDetail = function (e) {
        self.VoucherPartyList.remove(this);
    }

    self.BindDropDownWorkCode = function () {
        jQuery("#WorkCodeKendoComboBox").kendoComboBox({
            "change": self.WorkCodeChangeEvent,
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
            DivisionId: self.ExpenseVoucherMasterVM().SubDepartmentId()
        }
    }

    self.WorkCodeChangeEvent = function (e) {
        var flag = false;
        var wcid = 0;
        if (e != "" && e != undefined) {
            if (e.sender._cascadedValue != "" && e.sender._cascadedValue != undefined) {
                ko.mapping.fromJS(e.sender.dataSource._data.find(d => d.WorkCode == e.sender._cascadedValue), {}, self.VoucherWorkCodeVM);
                wcid = self.VoucherWorkCodeVM().WorkCode();
            }
            else {
                flag = true;
            }
        }
        else {
            flag = true;
        }
        if (flag) {
            self.VoucherWorkCodeVM(new ExpenseVoucherWorkDetailsRelation());
        }

        //self.BindAccountHeadDropDownList(wcid);
    }

    self.AddWorkCodeDetail = function () {
        var flag = true;
        if (self.ExpenseVoucherMasterVM().VoucherTypeId() == undefined || self.ExpenseVoucherMasterVM().VoucherTypeId() == "") {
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
            if (self.VoucherWorkCodeVM() != undefined) {
                if (self.VoucherWorkCodeVM().WorkCode() == undefined || self.VoucherWorkCodeVM().WorkCode() == "") {
                    alertify.error("Please select Work Code.");
                    return false;
                }
                var wcdata = new ExpenseVoucherWorkDetailsRelation();
                ko.mapping.fromJS(self.VoucherWorkCodeVM(), {}, wcdata);
                if (self.ExpenseVoucherWorkCodeList().length == 0) {
                    self.ExpenseVoucherWorkCodeList.push(wcdata);
                    self.BindAccountHeadDropDownList(wcdata.WorkCode);//account head for payment detail
                }
                else {
                    alertify.error("Expense voucher doesn't allow multiple workcode");
                    
                }
                self.VoucherWorkCodeVM(new ExpenseVoucherWorkDetailsRelation());
                $('#WorkCodeKendoComboBox').data("kendoComboBox").value('');
            }
            else {

            }
        }
        else {
            alertify.error("Please enter valid amount");
        }
    }

    self.RemoveWorkCodeDetail = function (workCode) {
        self.ExpenseVoucherWorkCodeList.remove(workCode);
    }
    self.IsWorkCode.subscribe(function (data) {
        self.VoucherWorkCodeVM(new ExpenseVoucherWorkDetailsRelation());
        $('#WorkCodeKendoComboBox').data("kendoComboBox").value('');
        self.ExpenseVoucherWorkCodeList.removeAll();
        self.AccountHeadDropDownList.removeAll();
        self.ExpenseVoucherDetailList.removeAll();

        if (data == 2) {
            Common.Ajax('GET', '/Payment/GetDropDownAccountHeadAsListWithoutWC', { WorkCodeId: null }, 'json', AccountGetSuccessHandler);
            function AccountGetSuccessHandler(response) {
                if (response != null) {
                    ko.mapping.fromJS(response, {}, self.AccountHeadDropDownList);
                }
            }
        }
        else {
            jQuery("#WorkCodeKendoComboBox").data("kendoComboBox").dataSource.read();
        }
    })

    self.BindIncomeTaxTypeDropDown = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/Payment/GetDropDownIncomeTaxTypeAsList',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.TDSDropDownList);
                self.ExpenseDetailVM().ITSection(self.TDSDropDownList()[1].Id());
            }
        });
    }

    self.TaxTypeClickEvent = function (e, obj) {
        if (parseInt(self.TaxTypeId()) == 1) {
            self.ExpenseVoucherMasterVM().TaxApplicableType('SGST');
            self.TaxApplicableType('SGST');

            $("#ExpenseGrid").data("kendoGrid").hideColumn(3);
            $("#ExpenseGrid").data("kendoGrid").showColumn(4);
            $("#ExpenseGrid").data("kendoGrid").showColumn(5);
            $("#ExpenseGrid").data("kendoGrid").hideColumn(6);
            $("#ExpenseGrid").data("kendoGrid").hideColumn(7);
        }
        else if (parseInt(self.TaxTypeId()) == 2) {
            self.ExpenseVoucherMasterVM().TaxApplicableType('IGST');
            self.TaxApplicableType('IGST');

            $("#ExpenseGrid").data("kendoGrid").showColumn(3);
            $("#ExpenseGrid").data("kendoGrid").hideColumn(4);
            $("#ExpenseGrid").data("kendoGrid").hideColumn(5);
            $("#ExpenseGrid").data("kendoGrid").hideColumn(6);
            $("#ExpenseGrid").data("kendoGrid").hideColumn(7);
        }
        else if (parseInt(self.TaxTypeId()) == 3) {
            self.ExpenseVoucherMasterVM().TaxApplicableType('EPF');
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
        if (self.ExpenseVoucherMasterVM().VoucherTypeId() == undefined || self.ExpenseVoucherMasterVM().VoucherTypeId() == "") {
            flag = false;
            alertify.error("Please select Voucher Type.");
            return false;
        }
        else if (self.VoucherPartyList() == null || self.VoucherPartyList() == undefined || self.VoucherPartyList().length == 0) {
            flag = false;
            alertify.error("Please Add Contractor/Vendor earlier.");
            return false;
        }
        else if ((parseInt(self.IsWorkCode()) == 1 || parseInt(self.IsWorkCode()) == 3) && (self.ExpenseVoucherWorkCodeList() == null || self.ExpenseVoucherWorkCodeList() == undefined || self.ExpenseVoucherWorkCodeList().length == 0)) {
            flag = false;
            alertify.error("Please Add Workcode detais earlier.");
            return false;
        }
        else if (self.ExpenseDetailVM().AccountHeadCode() == undefined || self.ExpenseDetailVM().AccountHeadCode() == "") {
            alertify.error("Please select Account Head Code");
            flag = false;
            return false;
        }
        else if (self.ExpenseDetailVM().Amount() == undefined || self.ExpenseDetailVM().Amount() == "") {
            alertify.error("Please enter payable amount");
            flag = false;
            return false;
        }
        else if (self.ExpenseDetailVM().ITSection() == undefined || self.ExpenseDetailVM().ITSection() == "") {
            alertify.error("Please select IT Section");
            flag = false;
            return false;
        }
        else if (self.TaxTypeId() == "1" && self.ExpenseDetailVM().CGSTPercentage() == undefined) {//(self.ExpenseDetailVM().CGSTPercentage() == undefined || self.ExpenseDetailVM().CGSTPercentage() == "")
            alertify.error("Please Enter GST Percent");
            flag = false;
            return false;
        }
        else if (self.TaxTypeId() == "2" && (self.ExpenseDetailVM().IGSTPercentage() == undefined || self.ExpenseDetailVM().IGSTPercentage() == null)) {
            alertify.error("Please Enter IGST Percent");
            flag = false;
            return false;
        }
        else if (self.TaxTypeId() == "3" && (self.ExpenseDetailVM().EPF() == undefined || self.ExpenseDetailVM().EPF() == null)) {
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
            self.ExpenseDetailVM().ServiceCode(self.ExpenseVoucherMasterVM().VoucherTypeId());
            if (self.ExpenseVoucherMasterVM().VoucherTypeId() != 2 && self.ExpenseVoucherMasterVM().VoucherTypeId() != 3) {
                self.ExpenseDetailVM().PartyId(self.VoucherPartyList()[0].PartyId());
            }
            if (parseInt(self.IsWorkCode()) != 2 && self.ExpenseVoucherMasterVM().VoucherTypeId() != 4) {
                self.ExpenseDetailVM().WorkCodeId(self.ExpenseVoucherWorkCodeList()[0].WorkCode());
            }
            var ed = ko.toJS(self.ExpenseDetailVM());
            var evd = new ExpenseVoucherDetailsPrototype();
            ko.mapping.fromJS(ed, {}, evd);
            self.ExpenseVoucherDetailList.push(evd);
        }
    }

    self.RemoveExpenseDetail = function (expense) {
        self.ExpenseVoucherDetailList.remove(expense);
    }

    self.ExpenseDetailVM().ITSection.subscribe(function (item) {
        $.each(self.TDSDropDownList(), function (index, val) {
            if (val.Id() == item) {
                self.ExpenseDetailVM().TDSPercentage(val.TDSRate());
                var amount = 0;
                /// TDS Rate
                if (self.TaxApplicableType() == "IGST") {
                    if (!isNaN(self.ExpenseDetailVM().PayableAmount()) && self.ExpenseDetailVM().PayableAmount() != "" && self.PayableAmount() != undefined && parseFloat(self.ExpenseDetailVM().PayableAmount()) > 0) {
                        amount = parseFloat(self.ExpenseDetailVM().PayableAmount()) / (1 + (parseFloat(self.ExpenseDetailVM().IGSTPercentage()) / 100));
                    }
                }
                else {
                    if (!isNaN(self.ExpenseDetailVM().PayableAmount()) && self.ExpenseDetailVM().PayableAmount() != "" && self.ExpenseDetailVM().PayableAmount() != undefined && parseFloat(self.ExpenseDetailVM().PayableAmount()) > 0) {
                        amount = parseFloat(self.ExpenseDetailVM().PayableAmount()) / (1 + (parseFloat(self.ExpenseDetailVM().CGSTPercentage()) / 100) + (parseFloat(self.ExpenseDetailVM().SGSTPercentage()) / 100) + (parseFloat(self.ExpenseDetailVM().TDSPercentage()) / 100));
                    }
                }


                if ((isNaN(self.ExpenseDetailVM().Amount()) || self.ExpenseDetailVM().Amount() == "" || self.ExpenseDetailVM().Amount() == undefined || parseFloat(self.ExpenseDetailVM().Amount()) <= 0)
                    && (isNaN(self.ExpenseDetailVM().PayableAmount()) || self.ExpenseDetailVM().PayableAmount() == "" || self.ExpenseDetailVM().PayableAmount() == undefined || parseFloat(self.ExpenseDetailVM().PayableAmount()) <= 0)
                ) {
                    self.ExpenseDetailVM().Amount(0); self.ExpenseDetailVM().TDS(0); self.ExpenseDetailVM().TDSPercentage(6);
                    self.ExpenseDetailVM().CGST(0); self.ExpenseDetailVM().CGSTPercentage(9);
                    self.ExpenseDetailVM().SGST(0); self.ExpenseDetailVM().SGSTPercentage(9); self.ExpenseDetailVM().PayableAmount(0);
                }
                else {
                    var sTDS = 0;
                    if (isNaN(self.ExpenseDetailVM().TDSPercentage()) || self.ExpenseDetailVM().TDSPercentage() == "" || self.ExpenseDetailVM().TDSPercentage() == undefined || parseFloat(self.ExpenseDetailVM().TDSPercentage()) <= 0) {
                        self.ExpenseDetailVM().TDSPercentage(0);
                    }
                    else {
                        if ((isNaN(self.ExpenseDetailVM().Amount()) || self.ExpenseDetailVM().Amount() == "" || self.ExpenseDetailVM().Amount() == undefined || parseFloat(self.ExpenseDetailVM().Amount()) <= 0)) {
                            if ((isNaN(self.ExpenseDetailVM().PayableAmount()) || self.ExpenseDetailVM().PayableAmount() == "" || self.ExpenseDetailVM().PayableAmount() == undefined || parseFloat(self.ExpenseDetailVM().PayableAmount()) <= 0)) {
                                sTDS = 0;
                            }
                            else {
                                sTDS = (parseFloat(amount) * parseFloat(self.ExpenseDetailVM().TDSPercentage())) / 100;
                            }
                        }
                        else {
                            sTDS = (parseFloat(self.ExpenseDetailVM().Amount()) * parseFloat(self.ExpenseDetailVM().TDSPercentage())) / 100;
                        }
                    }

                    self.ExpenseDetailVM().TDS(sTDS.toFixed(2));
                }

                if (self.TaxApplicableType() == "IGST") {
                    var CalculatedAmount = parseFloat(self.ExpenseDetailVM().Amount()) + parseFloat(self.ExpenseDetailVM().IGST()) - parseFloat(self.ExpenseDetailVM().TDS());
                    self.PayableAmount(CalculatedAmount.toFixed(2));
                }
                else {
                    var CalculatedAmount = parseFloat(self.ExpenseDetailVM().Amount()) + parseFloat(self.ExpenseDetailVM().CGST()) + parseFloat(self.ExpenseDetailVM().SGST()) - parseFloat(self.ExpenseDetailVM().TDS());
                    self.ExpenseDetailVM().PayableAmount(CalculatedAmount.toFixed(2));
                }
                /// TDS RAte

                return false;
            }
        });
    });

    self.BindAccountHeadDropDownList = function (wcid) {
        if (wcid != undefined && wcid != null && wcid != "" && wcid > 0) {
            Common.Ajax('GET', '/Payment/GetDropDownAccountHeadAsList', { WorkCodeId: wcid }, 'json', AccountHeadBindingSuccessHandler);
            function AccountHeadBindingSuccessHandler(response) {
                ko.mapping.fromJS(response, {}, self.AccountHeadDropDownList);
            }
        }
        else if (self.ExpenseVoucherMasterVM().DepartmentId() != undefined && self.ExpenseVoucherMasterVM().DepartmentId() != "") {
            self.AccountHeadDropDownList.removeAll();
            var acdata = {
                DepartmentId: self.ExpenseVoucherMasterVM().DepartmentId(),
                DivisionId: self.ExpenseVoucherMasterVM().SubDepartmentId(),
                //WorkCodeId: self.ExpenseVoucherTypeId() != 3 ? self.ExpenseVoucherWorkDetailsRelationVM()[0].WorkCode() : null,
                WorkCodeId: null,
                //LedgerId: self.ExpenseVoucherDetailList()[0].AccountHeadCode()
                LedgerId: null
            };

            Common.Ajax('GET', '/Payment/GetDropDownAccountHeadAsList', acdata, 'json', AccountHeadBindingSuccessHandler);
            function AccountHeadBindingSuccessHandler(response) {
                ko.mapping.fromJS(response, {}, self.AccountHeadDropDownList);
            }
        }
        else {
            self.AccountHeadDropDownList.removeAll();
        }
    }

    self.ExpenseDetailVM().AccountHeadCode.subscribe(function (item) {
        if (item != undefined && item != "") {
            var acd = self.AccountHeadDropDownList().find(e => e.LedgerId() == item);
            var exp = self.ExpenseVoucherDetailList().find(e => e.AccountHeadCode() == item);
            if (exp != null && exp != undefined) {
                Common.DisplayError('Duplicate Account Code cannot be selected.');
                self.ExpenseDetailVM().AccountHeadCode('');
            }
            else {
                self.ExpenseDetailVM().LedgerName(acd.LedgerName);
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
        if (self.ExpenseVoucherMasterVM().VoucherTypeId() == undefined || self.ExpenseVoucherMasterVM().VoucherTypeId() == "") {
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

    self.ClearInputFields = function () {
        self.ExpenseVoucherMasterVM(new ExpenseVoucherMasterPrototype());
        self.ExpenseVoucherMasterVM().EntryType('N');
        self.ExpenseVoucherMasterVM().ProjectType('NP');
        $('#voucherDate').data("kendoDatePicker").value('');
        jQuery("#PartyKendoComboBox").data("kendoComboBox").value('');

        self.VoucherPartyList.removeAll();
        self.ProjectVM(new ProjectPrototype());

        self.ExpenseVoucherWorkCodeList.removeAll();
        self.VoucherWorkCodeVM(new ExpenseVoucherDetailsPrototype());

        self.ExpenseDetailVM(new ExpenseVoucherDetailsPrototype());
        self.ExpenseVoucherDetailList.removeAll();
        //self.ExpenseVoucherDetailList.push(new ExpenseVoucherDetailsPrototype());

        self.AccountHeadDropDownList.removeAll();

        self.DeductionVM(new ExpenseDeductionPrototype());
        self.ExpenseDeductionList.removeAll();
        //self.ExpenseDeductionList.push(new ExpenseDeductionPrototype());

        $('.cb-detail').show();
    }

    self.SaveNetPayable = function (vvm) {
        var amount = 0;
        if (self.TaxApplicableType() == "EPF") {
            if (!isNaN(self.ExpenseDetailVM().PayableAmount()) && self.ExpenseDetailVM().PayableAmount() != "" && self.ExpenseDetailVM().PayableAmount() != undefined && parseFloat(self.ExpenseDetailVM().PayableAmount()) > 0) {
                amount = parseFloat(self.ExpenseDetailVM().PayableAmount()) / (1 - (parseFloat(self.ExpenseDetailVM().TDSPercentage()) / 100));
            }

            if (event.currentTarget.id == "txtAmount") {
                if (isNaN(self.ExpenseDetailVM().Amount()) || self.ExpenseDetailVM().Amount() == "" || self.ExpenseDetailVM().Amount() == undefined || parseFloat(self.ExpenseDetailVM().Amount()) <= 0) {
                    self.ExpenseDetailVM().Amount(0); self.ExpenseDetailVM().TDS(0); self.ExpenseDetailVM().TDSPercentage(6); //self.ExpenseDetailVM().IGST(0); self.ExpenseDetailVM().IGSTPercentage(18);
                }
                else {
                    var sTDS = Math.round((parseFloat(self.ExpenseDetailVM().Amount()) * parseFloat(self.ExpenseDetailVM().TDSPercentage())) / 100);
                    self.ExpenseDetailVM().TDS(sTDS.toFixed(2));

                    var epfAmount = (isNaN(self.ExpenseDetailVM().EPF()) || self.ExpenseDetailVM().EPF() == "" || self.ExpenseDetailVM().EPF() == undefined) ? 0 : parseFloat(self.ExpenseDetailVM().EPF());
                    self.ExpenseDetailVM().EPF(epfAmount.toFixed(2));

                    var esiAmount = (isNaN(self.ExpenseDetailVM().ESI()) || self.ExpenseDetailVM().ESI() == "" || self.ExpenseDetailVM().ESI() == undefined) ? 0 : parseFloat(self.ExpenseDetailVM().ESI());
                    self.ExpenseDetailVM().ESI(esiAmount.toFixed(2));

                    if ((isNaN(self.ExpenseDetailVM().EmployerPercent()) || self.ExpenseDetailVM().EmployerPercent() == "" || self.ExpenseDetailVM().EmployerPercent() == undefined || parseFloat(self.ExpenseDetailVM().EmployerPercent()) <= 0)) {
                        employerCommission = 0;
                    }
                    else {
                        //employerCommission = Math.round((parseFloat(self.ExpenseDetailVM().Amount()) * parseFloat(self.ExpenseDetailVM().EmployerPercent())) / 100);
                        //self.ExpenseDetailVM().EmployerCommission(employerCommission.toFixed(2));

                        var princial = Math.round((parseFloat(self.ExpenseDetailVM().Amount()) * 100) / (parseFloat(parseFloat(self.ExpenseDetailVM().EmployerPercent()) + 100)));
                        employerCommission = Math.round((parseFloat(self.ExpenseDetailVM().Amount()) - parseFloat(princial)));
                        self.ExpenseDetailVM().EmployerCommission(employerCommission.toFixed(2));
                    }
                }

            }
            else if (event.currentTarget.id == "txtTDSPercentage") {
                if (isNaN(self.ExpenseDetailVM().Amount()) || self.ExpenseDetailVM().Amount() == "" || self.ExpenseDetailVM().Amount() == undefined || parseFloat(self.ExpenseDetailVM().Amount()) <= 0) {
                    self.ExpenseDetailVM().Amount(0); self.ExpenseDetailVM().TDS(0); self.ExpenseDetailVM().TDSPercentage(6); self.ExpenseDetailVM().PayableAmount(0);
                }
                else {
                    var sTDS = 0;
                    if (isNaN(self.ExpenseDetailVM().TDSPercentage()) || self.ExpenseDetailVM().TDSPercentage() == "" || self.ExpenseDetailVM().TDSPercentage() == undefined || parseFloat(self.ExpenseDetailVM().TDSPercentage()) <= 0) {
                        self.ExpenseDetailVM().TDSPercentage(0);
                    }
                    else {
                        if ((isNaN(self.ExpenseDetailVM().Amount()) || self.ExpenseDetailVM().Amount() == "" || self.ExpenseDetailVM().Amount() == undefined || parseFloat(self.ExpenseDetailVM().Amount()) <= 0)) {
                            sTDS = 0;
                        }
                        else {
                            sTDS = Math.round((parseFloat(self.ExpenseDetailVM().Amount()) * parseFloat(self.ExpenseDetailVM().TDSPercentage())) / 100);
                        }
                    }

                    self.ExpenseDetailVM().TDS(sTDS.toFixed(2));
                }
            }
            else if (event.currentTarget.id == "txtTDSAmount") {
                if (isNaN(self.ExpenseDetailVM().Amount()) || self.ExpenseDetailVM().Amount() == "" || self.ExpenseDetailVM().Amount() == undefined || parseFloat(self.ExpenseDetailVM().Amount()) <= 0) {
                    self.ExpenseDetailVM().Amount(0); self.ExpenseDetailVM().TDS(0); self.ExpenseDetailVM().TDSPercentage(6); //self.ExpenseDetailVM().PayableAmount(0);
                }
                else {
                    if (isNaN(self.ExpenseDetailVM().TDS()) || self.ExpenseDetailVM().TDS() == "" || self.ExpenseDetailVM().TDS() == undefined || parseFloat(self.ExpenseDetailVM().TDS()) <= 0) {
                        self.ExpenseDetailVM().TDS(0); self.ExpenseDetailVM().TDSPercentage(0);
                    }
                    else {
                        var sTDSPercentage = 0;
                        if ((isNaN(self.ExpenseDetailVM().Amount()) || self.ExpenseDetailVM().Amount() == "" || self.ExpenseDetailVM().Amount() == undefined || parseFloat(self.ExpenseDetailVM().Amount()) <= 0)) {
                            sTDSPercentage = 0;
                            self.ExpenseDetailVM().TDS(0);
                        }
                        else {
                            sTDSPercentage = ((parseFloat(self.ExpenseDetailVM().TDS()) / parseFloat(self.ExpenseDetailVM().Amount())) * 100);
                        }
                        self.ExpenseDetailVM().TDSPercentage(sTDSPercentage.toFixed(2));
                    }
                }
            }
            else if (event.currentTarget.id == "txtEPF") {
                if (isNaN(self.ExpenseDetailVM().Amount()) || self.ExpenseDetailVM().Amount() == "" || self.ExpenseDetailVM().Amount() == undefined || parseFloat(self.ExpenseDetailVM().Amount()) <= 0) {
                    self.ExpenseDetailVM().Amount(0); self.ExpenseDetailVM().TDS(0); self.ExpenseDetailVM().TDSPercentage(6); //self.ExpenseDetailVM().PayableAmount(0);
                }
                else {
                    if (isNaN(self.ExpenseDetailVM().EPF()) || self.ExpenseDetailVM().EPF() == "" || self.ExpenseDetailVM().EPF() == undefined || parseFloat(self.ExpenseDetailVM().EPF()) <= 0) {
                        self.ExpenseDetailVM().EPF(0);
                    }
                    else {
                        var epfv = Math.round(parseFloat(self.ExpenseDetailVM().EPF()));
                        self.ExpenseDetailVM().EPF(epfv.toFixed(2));
                    }
                }
            }
            else if (event.currentTarget.id == "txtESI") {
                if (isNaN(self.ExpenseDetailVM().Amount()) || self.ExpenseDetailVM().Amount() == "" || self.ExpenseDetailVM().Amount() == undefined || parseFloat(self.ExpenseDetailVM().Amount()) <= 0) {
                    self.ExpenseDetailVM().Amount(0); self.ExpenseDetailVM().TDS(0); self.ExpenseDetailVM().TDSPercentage(6); self.ExpenseDetailVM().ESI(0);
                }
                else {
                    if (isNaN(self.ExpenseDetailVM().ESI()) || self.ExpenseDetailVM().ESI() == "" || self.ExpenseDetailVM().ESI() == undefined || parseFloat(self.ExpenseDetailVM().ESI()) <= 0) {
                        self.ExpenseDetailVM().ESI(0);
                    }
                    else {
                        var epfv = Math.round(parseFloat(self.ExpenseDetailVM().ESI()));
                        self.ExpenseDetailVM().ESI(epfv.toFixed(2));
                    }
                }
            }
            else if (event.currentTarget.id == "txtCommissionAmount") {
                if (isNaN(self.ExpenseDetailVM().Amount()) || self.ExpenseDetailVM().Amount() == "" || self.ExpenseDetailVM().Amount() == undefined || parseFloat(self.ExpenseDetailVM().Amount()) <= 0) {
                    self.ExpenseDetailVM().Amount(0); self.ExpenseDetailVM().TDS(0); self.ExpenseDetailVM().TDSPercentage(6); self.ExpenseDetailVM().ESI(0); self.ExpenseDetailVM().EmployerCommission(0);
                }
                else {
                    if (isNaN(self.ExpenseDetailVM().EmployerCommission()) || self.ExpenseDetailVM().EmployerCommission() == "" || self.ExpenseDetailVM().EmployerCommission() == undefined || parseFloat(self.ExpenseDetailVM().EmployerCommission()) <= 0) {
                        self.ExpenseDetailVM().EmployerCommission(0);
                    }
                    else {
                        //var epfv = Math.round(parseFloat(self.ExpenseDetailVM().EmployerCommission()));
                        //self.ExpenseDetailVM().EmployerCommission(epfv.toFixed(2));

                        if ((isNaN(self.ExpenseDetailVM().EmployerPercent()) || self.ExpenseDetailVM().EmployerPercent() == "" || self.ExpenseDetailVM().EmployerPercent() == undefined || parseFloat(self.ExpenseDetailVM().EmployerPercent()) <= 0)) {
                            employerCommission = 0;
                        }
                        else {
                            //employerCommission = Math.round((parseFloat(self.ExpenseDetailVM().Amount()) * parseFloat(self.ExpenseDetailVM().EmployerPercent())) / 100);
                            //self.ExpenseDetailVM().EmployerCommission(employerCommission.toFixed(2));
                            var princial = Math.round((parseFloat(self.ExpenseDetailVM().Amount()) * 100) / (parseFloat(parseFloat(self.ExpenseDetailVM().EmployerPercent()) + 100)));
                            employerCommission = Math.round((parseFloat(self.ExpenseDetailVM().Amount()) - parseFloat(princial)));
                            self.ExpenseDetailVM().EmployerCommission(employerCommission.toFixed(2));
                        }
                    }
                }
            }

            var CalculatedAmount = 0;
            CalculatedAmount = parseFloat(self.ExpenseDetailVM().Amount()) - parseFloat(self.ExpenseDetailVM().TDS());
            self.ExpenseDetailVM().PayableAmount(CalculatedAmount.toFixed(2));
        }
        else if (self.TaxApplicableType() == "IGST") {
            if (!isNaN(self.ExpenseDetailVM().PayableAmount()) && self.ExpenseDetailVM().PayableAmount() != "" && self.ExpenseDetailVM().PayableAmount() != undefined && parseFloat(self.ExpenseDetailVM().PayableAmount()) > 0) {
                amount = parseFloat(self.ExpenseDetailVM().PayableAmount()) / (1 + (parseFloat(self.ExpenseDetailVM().IGSTPercentage()) / 100) - (parseFloat(self.ExpenseDetailVM().TDSPercentage()) / 100));
            }
            if (event.currentTarget.id == "txtAmount") {
                if (isNaN(self.ExpenseDetailVM().Amount()) || self.ExpenseDetailVM().Amount() == "" || self.ExpenseDetailVM().Amount() == undefined || parseFloat(self.ExpenseDetailVM().Amount()) <= 0) {
                    self.ExpenseDetailVM().Amount(0); self.ExpenseDetailVM().TDS(0); self.ExpenseDetailVM().TDSPercentage(6);
                    self.ExpenseDetailVM().IGST(0); self.ExpenseDetailVM().IGSTPercentage(18);
                }
                else {
                    var cIGST = (parseFloat(self.ExpenseDetailVM().Amount()) * parseFloat(self.ExpenseDetailVM().IGSTPercentage())) / 100;
                    self.ExpenseDetailVM().IGST(cIGST.toFixed(2));

                    var sTDS = Math.round((parseFloat(self.ExpenseDetailVM().Amount()) * parseFloat(self.ExpenseDetailVM().TDSPercentage())) / 100);
                    self.ExpenseDetailVM().TDS(sTDS.toFixed(2));
                }

            }

            else if (event.currentTarget.id == "txtIGSTAmount") {
                if ((isNaN(self.ExpenseDetailVM().Amount()) || self.ExpenseDetailVM().Amount() == "" || self.ExpenseDetailVM().Amount() == undefined || parseFloat(self.ExpenseDetailVM().Amount()) <= 0)
                    && (isNaN(self.ExpenseDetailVM().PayableAmount()) || self.ExpenseDetailVM().PayableAmount() == "" || self.ExpenseDetailVM().PayableAmount() == undefined || parseFloat(self.ExpenseDetailVM().PayableAmount()) <= 0)
                ) {
                    self.ExpenseDetailVM().Amount(0); self.ExpenseDetailVM().TDS(0); self.ExpenseDetailVM().TDSPercentage(6);
                    self.ExpenseDetailVM().IGST(0); self.ExpenseDetailVM().IGSTPercentage(18);
                    self.ExpenseDetailVM().PayableAmount(0);
                }
                else {
                    if (isNaN(self.ExpenseDetailVM().IGST()) || self.ExpenseDetailVM().IGST() == "" || self.ExpenseDetailVM().IGST() == undefined || parseFloat(self.ExpenseDetailVM().IGST()) <= 0) {
                        self.ExpenseDetailVM().IGST(0); self.ExpenseDetailVM().IGSTPercentage(0);
                    }
                    else {
                        var cIGSTPercentage = 0;
                        if ((isNaN(self.ExpenseDetailVM().Amount()) || self.ExpenseDetailVM().Amount() == "" || self.ExpenseDetailVM().Amount() == undefined || parseFloat(self.ExpenseDetailVM().Amount()) <= 0)) {
                            if ((isNaN(self.ExpenseDetailVM().PayableAmount()) || self.ExpenseDetailVM().PayableAmount() == "" || self.ExpenseDetailVM().PayableAmount() == undefined || parseFloat(self.ExpenseDetailVM().PayableAmount()) <= 0)) {
                                cIGSTPercentage = 18;
                                self.ExpenseDetailVM().IGST(0);
                            }
                            else {
                                cIGSTPercentage = ((parseFloat(self.ExpenseDetailVM().IGST()) / parseFloat(amount)) * 100);
                            }
                        }
                        else {
                            //cGSTPercentage = (parseFloat(self.ExpenseDetailVM().Amount()) / parseFloat(self.ExpenseDetailVM().CGST()));
                            cIGSTPercentage = ((parseFloat(self.ExpenseDetailVM().IGST()) / parseFloat(self.ExpenseDetailVM().Amount())) * 100);
                        }


                        self.ExpenseDetailVM().IGSTPercentage(cIGSTPercentage.toFixed(2));
                    }
                }
            }

            else if (event.currentTarget.id == "txtIGSTPercentage") {
                if ((isNaN(self.ExpenseDetailVM().Amount()) || self.ExpenseDetailVM().Amount() == "" || self.ExpenseDetailVM().Amount() == undefined || parseFloat(self.ExpenseDetailVM().Amount()) <= 0)
                    && (isNaN(self.ExpenseDetailVM().PayableAmount()) || self.ExpenseDetailVM().PayableAmount() == "" || self.ExpenseDetailVM().PayableAmount() == undefined || parseFloat(self.ExpenseDetailVM().PayableAmount()) <= 0)
                ) {
                    self.ExpenseDetailVM().Amount(0); self.ExpenseDetailVM().TDS(0); self.ExpenseDetailVM().TDSPercentage(6);
                    self.ExpenseDetailVM().IGST(0); self.ExpenseDetailVM().IGSTPercentage(18);
                    self.ExpenseDetailVM().PayableAmount(0);
                }
                else {
                    var cIGST = 0;
                    if (isNaN(self.ExpenseDetailVM().IGSTPercentage()) || self.ExpenseDetailVM().IGSTPercentage() == "" || self.ExpenseDetailVM().IGSTPercentage() == undefined || parseFloat(self.ExpenseDetailVM().IGSTPercentage()) <= 0) {
                        self.ExpenseDetailVM().IGSTPercentage(0);
                    }
                    else {
                        if ((isNaN(self.ExpenseDetailVM().Amount()) || self.ExpenseDetailVM().Amount() == "" || self.ExpenseDetailVM().Amount() == undefined || parseFloat(self.ExpenseDetailVM().Amount()) <= 0)) {
                            if ((isNaN(self.ExpenseDetailVM().PayableAmount()) || self.ExpenseDetailVM().PayableAmount() == "" || self.ExpenseDetailVM().PayableAmount() == undefined || parseFloat(self.ExpenseDetailVM().PayableAmount()) <= 0))
                                cIGST = 0;
                            else
                                cIGST = (parseFloat(amount) * parseFloat(self.ExpenseDetailVM().IGSTPercentage())) / 100;
                        }
                        else {
                            cIGST = (parseFloat(self.ExpenseDetailVM().Amount()) * parseFloat(self.ExpenseDetailVM().IGSTPercentage())) / 100;
                        }
                    }

                    self.ExpenseDetailVM().IGST(cIGST.toFixed(2));
                }
            }

            else if (event.currentTarget.id == "txtTDSAmount") {
                if ((isNaN(self.ExpenseDetailVM().Amount()) || self.ExpenseDetailVM().Amount() == "" || self.ExpenseDetailVM().Amount() == undefined || parseFloat(self.ExpenseDetailVM().Amount()) <= 0)
                    && (isNaN(self.ExpenseDetailVM().PayableAmount()) || self.ExpenseDetailVM().PayableAmount() == "" || self.ExpenseDetailVM().PayableAmount() == undefined || parseFloat(self.ExpenseDetailVM().PayableAmount()) <= 0)
                ) {
                    self.ExpenseDetailVM().Amount(0); self.ExpenseDetailVM().TDS(0); self.ExpenseDetailVM().TDSPercentage(6);
                    self.ExpenseDetailVM().IGST(0); self.ExpenseDetailVM().IGSTPercentage(18);
                    self.ExpenseDetailVM().PayableAmount(0);
                }
                else {
                    if (isNaN(self.ExpenseDetailVM().TDS()) || self.ExpenseDetailVM().TDS() == "" || self.ExpenseDetailVM().TDS() == undefined || parseFloat(self.ExpenseDetailVM().TDS()) <= 0) {
                        self.ExpenseDetailVM().TDS(0); self.ExpenseDetailVM().TDSPercentage(0);
                    }
                    else {
                        var sTDSPercentage = 0;
                        if ((isNaN(self.ExpenseDetailVM().Amount()) || self.ExpenseDetailVM().Amount() == "" || self.ExpenseDetailVM().Amount() == undefined || parseFloat(self.ExpenseDetailVM().Amount()) <= 0)) {
                            if ((isNaN(self.ExpenseDetailVM().PayableAmount()) || self.ExpenseDetailVM().PayableAmount() == "" || self.ExpenseDetailVM().PayableAmount() == undefined || parseFloat(self.ExpenseDetailVM().PayableAmount()) <= 0)) {
                                //sTDSPercentage = (parseFloat(self.ExpenseDetailVM().PayableAmount()) / parseFloat(self.ExpenseDetailVM().TDS()));
                                sTDSPercentage = 0;
                                self.ExpenseDetailVM().TDS(0);
                            }
                            else {
                                sTDSPercentage = ((parseFloat(self.ExpenseDetailVM().TDS()) / parseFloat(amount)) * 100);
                            }
                        }
                        else {
                            sTDSPercentage = ((parseFloat(self.ExpenseDetailVM().TDS()) / parseFloat(self.ExpenseDetailVM().Amount())) * 100);
                        }


                        self.ExpenseDetailVM().TDSPercentage(sTDSPercentage.toFixed(2));
                    }
                }
            }

            else if (event.currentTarget.id == "txtTDSPercentage") {
                if ((isNaN(self.ExpenseDetailVM().Amount()) || self.ExpenseDetailVM().Amount() == "" || self.ExpenseDetailVM().Amount() == undefined || parseFloat(self.ExpenseDetailVM().Amount()) <= 0)
                    && (isNaN(self.ExpenseDetailVM().PayableAmount()) || self.ExpenseDetailVM().PayableAmount() == "" || self.ExpenseDetailVM().PayableAmount() == undefined || parseFloat(self.ExpenseDetailVM().PayableAmount()) <= 0)
                ) {
                    self.ExpenseDetailVM().Amount(0); self.ExpenseDetailVM().TDS(0); self.ExpenseDetailVM().TDSPercentage(6);
                    self.ExpenseDetailVM().IGST(0); self.ExpenseDetailVM().IGSTPercentage(18);
                    self.ExpenseDetailVM().PayableAmount(0);
                }
                else {
                    var sTDS = 0;
                    if (isNaN(self.ExpenseDetailVM().TDSPercentage()) || self.ExpenseDetailVM().TDSPercentage() == "" || self.ExpenseDetailVM().TDSPercentage() == undefined || parseFloat(self.ExpenseDetailVM().TDSPercentage()) <= 0) {
                        self.ExpenseDetailVM().TDSPercentage(0);
                    }
                    else {
                        if ((isNaN(self.ExpenseDetailVM().Amount()) || self.ExpenseDetailVM().Amount() == "" || self.ExpenseDetailVM().Amount() == undefined || parseFloat(self.ExpenseDetailVM().Amount()) <= 0)) {
                            if ((isNaN(self.ExpenseDetailVM().PayableAmount()) || self.ExpenseDetailVM().PayableAmount() == "" || self.ExpenseDetailVM().PayableAmount() == undefined || parseFloat(self.ExpenseDetailVM().PayableAmount()) <= 0)) {
                                sTDS = 0;
                            }
                            else {
                                sTDS = Math.round((parseFloat(amount) * parseFloat(self.ExpenseDetailVM().TDSPercentage())) / 100);
                            }
                        }
                        else {
                            sTDS = Math.round((parseFloat(self.ExpenseDetailVM().Amount()) * parseFloat(self.ExpenseDetailVM().TDSPercentage())) / 100);
                        }
                    }

                    self.ExpenseDetailVM().TDS(sTDS.toFixed(2));
                }
            }


            var CalculatedAmount = 0;
            if (event.currentTarget.id == "txtPayableAmount") {
                self.ExpenseDetailVM().Amount(amount.toFixed(2));
            }
            else {
                CalculatedAmount = parseFloat(self.ExpenseDetailVM().Amount()) + parseFloat(self.ExpenseDetailVM().IGST()) - parseFloat(self.ExpenseDetailVM().TDS());
                self.ExpenseDetailVM().PayableAmount(CalculatedAmount.toFixed(2));
            }

        }
        else if (self.TaxApplicableType() == "SGST") {

            if (event.currentTarget.id == "txtAmount") {
                if (isNaN(self.ExpenseDetailVM().Amount()) || self.ExpenseDetailVM().Amount() == "" || self.ExpenseDetailVM().Amount() == undefined || parseFloat(self.ExpenseDetailVM().Amount()) <= 0) {
                    self.ExpenseDetailVM().Amount(0); self.ExpenseDetailVM().TDS(0); self.ExpenseDetailVM().TDSPercentage(6);
                    self.ExpenseDetailVM().CGST(0); self.ExpenseDetailVM().CGSTPercentage(9);
                    self.ExpenseDetailVM().SGST(0); self.ExpenseDetailVM().SGSTPercentage(9);
                }
                else {
                    var cGST = Math.round((parseFloat(self.ExpenseDetailVM().Amount()) * parseFloat(self.ExpenseDetailVM().CGSTPercentage())) / 100);
                    self.ExpenseDetailVM().CGST(cGST.toFixed(2));

                    var sGST = Math.round((parseFloat(self.ExpenseDetailVM().Amount()) * parseFloat(self.ExpenseDetailVM().SGSTPercentage())) / 100);
                    self.ExpenseDetailVM().SGST(sGST.toFixed(2));

                    var sTDS = Math.round((parseFloat(self.ExpenseDetailVM().Amount()) * parseFloat(self.ExpenseDetailVM().TDSPercentage())) / 100);
                    self.ExpenseDetailVM().TDS(sTDS.toFixed(2));
                }
            }
            else if (event.currentTarget.id == "txtCGSTAmount") {
                if ((isNaN(self.ExpenseDetailVM().Amount()) || self.ExpenseDetailVM().Amount() == "" || self.ExpenseDetailVM().Amount() == undefined || parseFloat(self.ExpenseDetailVM().Amount()) <= 0)
                    && (isNaN(self.ExpenseDetailVM().PayableAmount()) || self.ExpenseDetailVM().PayableAmount() == "" || self.ExpenseDetailVM().PayableAmount() == undefined || parseFloat(self.ExpenseDetailVM().PayableAmount()) <= 0)
                ) {
                    self.ExpenseDetailVM().Amount(0); self.ExpenseDetailVM().TDS(0); self.ExpenseDetailVM().TDSPercentage(6);
                    self.ExpenseDetailVM().CGST(0); self.ExpenseDetailVM().CGSTPercentage(9);
                    self.ExpenseDetailVM().SGST(0); self.ExpenseDetailVM().SGSTPercentage(9);
                    self.ExpenseDetailVM().PayableAmount(0);
                }
                else {
                    if (isNaN(self.ExpenseDetailVM().CGST()) || self.ExpenseDetailVM().CGST() == "" || self.ExpenseDetailVM().CGST() == undefined || parseFloat(self.ExpenseDetailVM().CGST()) <= 0) {
                        self.ExpenseDetailVM().CGST(0); self.ExpenseDetailVM().CGSTPercentage(0);
                    }
                    else {
                        var cGSTPercentage = 0;
                        if ((isNaN(self.ExpenseDetailVM().Amount()) || self.ExpenseDetailVM().Amount() == "" || self.ExpenseDetailVM().Amount() == undefined || parseFloat(self.ExpenseDetailVM().Amount()) <= 0)) {
                            if ((isNaN(self.ExpenseDetailVM().PayableAmount()) || self.ExpenseDetailVM().PayableAmount() == "" || self.ExpenseDetailVM().PayableAmount() == undefined || parseFloat(self.ExpenseDetailVM().PayableAmount()) <= 0)) {
                                cGSTPercentage = 9;
                                self.ExpenseDetailVM().CGST(0);
                            }
                            else {
                                cGSTPercentage = ((parseFloat(self.ExpenseDetailVM().CGST()) / parseFloat(amount)) * 100);
                            }
                        }
                        else {
                            //cGSTPercentage = (parseFloat(self.ExpenseDetailVM().Amount()) / parseFloat(self.ExpenseDetailVM().CGST()));
                            cGSTPercentage = ((parseFloat(self.ExpenseDetailVM().CGST()) / parseFloat(self.ExpenseDetailVM().Amount())) * 100);
                        }


                        self.ExpenseDetailVM().CGSTPercentage(cGSTPercentage.toFixed(2));
                    }
                }
            }
            else if (event.currentTarget.id == "txtCGSTPercentage") {
                if ((isNaN(self.ExpenseDetailVM().Amount()) || self.ExpenseDetailVM().Amount() == "" || self.ExpenseDetailVM().Amount() == undefined || parseFloat(self.ExpenseDetailVM().Amount()) <= 0)
                    && (isNaN(self.ExpenseDetailVM().PayableAmount()) || self.ExpenseDetailVM().PayableAmount() == "" || self.ExpenseDetailVM().PayableAmount() == undefined || parseFloat(self.ExpenseDetailVM().PayableAmount()) <= 0)
                ) {
                    self.ExpenseDetailVM().Amount(0); self.ExpenseDetailVM().TDS(0); self.ExpenseDetailVM().TDSPercentage(6);
                    self.ExpenseDetailVM().CGST(0); self.ExpenseDetailVM().CGSTPercentage(9);
                    self.ExpenseDetailVM().SGST(0); self.ExpenseDetailVM().SGSTPercentage(9); self.ExpenseDetailVM().PayableAmount(0);
                }
                else {
                    var cGST = 0;
                    if (isNaN(self.ExpenseDetailVM().CGSTPercentage()) || self.ExpenseDetailVM().CGSTPercentage() == "" || self.ExpenseDetailVM().CGSTPercentage() == undefined || parseFloat(self.ExpenseDetailVM().CGSTPercentage()) <= 0) {
                        self.ExpenseDetailVM().CGSTPercentage(0);
                    }
                    else {
                        if ((isNaN(self.ExpenseDetailVM().Amount()) || self.ExpenseDetailVM().Amount() == "" || self.ExpenseDetailVM().Amount() == undefined || parseFloat(self.ExpenseDetailVM().Amount()) <= 0)) {
                            if ((isNaN(self.ExpenseDetailVM().PayableAmount()) || self.ExpenseDetailVM().PayableAmount() == "" || self.ExpenseDetailVM().PayableAmount() == undefined || parseFloat(self.ExpenseDetailVM().PayableAmount()) <= 0))
                                cGST = 0;
                            else
                                cGST = Math.round((parseFloat(amount) * parseFloat(self.ExpenseDetailVM().CGSTPercentage())) / 100);
                        }
                        else {
                            cGST = Math.round((parseFloat(self.ExpenseDetailVM().Amount()) * parseFloat(self.ExpenseDetailVM().CGSTPercentage())) / 100);
                        }
                    }

                    self.ExpenseDetailVM().CGST(cGST.toFixed(2));
                }
            }
            else if (event.currentTarget.id == "txtSGSTAmount") {
                if ((isNaN(self.ExpenseDetailVM().Amount()) || self.ExpenseDetailVM().Amount() == "" || self.ExpenseDetailVM().Amount() == undefined || parseFloat(self.ExpenseDetailVM().Amount()) <= 0)
                    && (isNaN(self.ExpenseDetailVM().PayableAmount()) || self.ExpenseDetailVM().PayableAmount() == "" || self.ExpenseDetailVM().PayableAmount() == undefined || parseFloat(self.ExpenseDetailVM().PayableAmount()) <= 0)
                ) {
                    self.ExpenseDetailVM().Amount(0); self.ExpenseDetailVM().TDS(0); self.ExpenseDetailVM().TDSPercentage(6);
                    self.ExpenseDetailVM().CGST(0); self.ExpenseDetailVM().CGSTPercentage(9);
                    self.ExpenseDetailVM().SGST(0); self.ExpenseDetailVM().SGSTPercentage(9);
                    self.ExpenseDetailVM().PayableAmount(0);
                }
                else {
                    if (isNaN(self.ExpenseDetailVM().SGST()) || self.ExpenseDetailVM().SGST() == "" || self.ExpenseDetailVM().SGST() == undefined || parseFloat(self.ExpenseDetailVM().SGST()) <= 0) {
                        self.ExpenseDetailVM().SGST(0); self.ExpenseDetailVM().SGSTPercentage(0);
                    }
                    else {
                        var sGSTPercentage = 0;
                        if ((isNaN(self.ExpenseDetailVM().Amount()) || self.ExpenseDetailVM().Amount() == "" || self.ExpenseDetailVM().Amount() == undefined || parseFloat(self.ExpenseDetailVM().Amount()) <= 0)) {
                            if ((isNaN(self.ExpenseDetailVM().PayableAmount()) || self.ExpenseDetailVM().PayableAmount() == "" || self.ExpenseDetailVM().PayableAmount() == undefined || parseFloat(self.ExpenseDetailVM().PayableAmount()) <= 0)) {
                                // sGSTPercentage = (parseFloat(self.ExpenseDetailVM().PayableAmount()) / parseFloat(self.ExpenseDetailVM().SGST()));
                                sGSTPercentage = 9;
                                self.ExpenseDetailVM().SGST(0);
                            }
                            else {
                                sGSTPercentage = ((parseFloat(self.ExpenseDetailVM().SGST()) / parseFloat(amount)) * 100);
                            }
                        }
                        else {
                            sGSTPercentage = ((parseFloat(self.ExpenseDetailVM().SGST()) / parseFloat(self.ExpenseDetailVM().Amount())) * 100);
                        }


                        self.ExpenseDetailVM().SGSTPercentage(sGSTPercentage.toFixed(2));
                    }
                }
            }
            else if (event.currentTarget.id == "txtSGSTPercentage") {
                if ((isNaN(self.ExpenseDetailVM().Amount()) || self.ExpenseDetailVM().Amount() == "" || self.ExpenseDetailVM().Amount() == undefined || parseFloat(self.ExpenseDetailVM().Amount()) <= 0)
                    && (isNaN(self.ExpenseDetailVM().PayableAmount()) || self.ExpenseDetailVM().PayableAmount() == "" || self.ExpenseDetailVM().PayableAmount() == undefined || parseFloat(self.ExpenseDetailVM().PayableAmount()) <= 0)
                ) {
                    self.ExpenseDetailVM().Amount(0); self.ExpenseDetailVM().TDS(0); self.ExpenseDetailVM().TDSPercentage(6);
                    self.ExpenseDetailVM().CGST(0); self.ExpenseDetailVM().CGSTPercentage(9);
                    self.ExpenseDetailVM().SGST(0); self.ExpenseDetailVM().SGSTPercentage(9); self.ExpenseDetailVM().PayableAmount(0);
                }
                else {
                    var sGST = 0;
                    if (isNaN(self.ExpenseDetailVM().SGSTPercentage()) || self.ExpenseDetailVM().SGSTPercentage() == "" || self.ExpenseDetailVM().SGSTPercentage() == undefined || parseFloat(self.ExpenseDetailVM().SGSTPercentage()) <= 0) {
                        self.ExpenseDetailVM().SGSTPercentage(0);
                    }
                    else {
                        if ((isNaN(self.ExpenseDetailVM().Amount()) || self.ExpenseDetailVM().Amount() == "" || self.ExpenseDetailVM().Amount() == undefined || parseFloat(self.ExpenseDetailVM().Amount()) <= 0)) {
                            if ((isNaN(self.ExpenseDetailVM().PayableAmount()) || self.ExpenseDetailVM().PayableAmount() == "" || self.ExpenseDetailVM().PayableAmount() == undefined || parseFloat(self.ExpenseDetailVM().PayableAmount()) <= 0)) {
                                sGST = 0;
                            }
                            else {
                                sGST = Math.round((parseFloat(amount) * parseFloat(self.ExpenseDetailVM().SGSTPercentage())) / 100);
                            }
                        }
                        else {
                            sGST = Math.round((parseFloat(self.ExpenseDetailVM().Amount()) * parseFloat(self.ExpenseDetailVM().SGSTPercentage())) / 100);
                        }
                    }

                    self.ExpenseDetailVM().SGST(sGST.toFixed(2));
                }
            }
            ////
            else if (event.currentTarget.id == "txtTDSAmount") {
                if ((isNaN(self.ExpenseDetailVM().Amount()) || self.ExpenseDetailVM().Amount() == "" || self.ExpenseDetailVM().Amount() == undefined || parseFloat(self.ExpenseDetailVM().Amount()) <= 0)
                    && (isNaN(self.ExpenseDetailVM().PayableAmount()) || self.ExpenseDetailVM().PayableAmount() == "" || self.ExpenseDetailVM().PayableAmount() == undefined || parseFloat(self.ExpenseDetailVM().PayableAmount()) <= 0)
                ) {
                    self.ExpenseDetailVM().Amount(0); self.ExpenseDetailVM().TDS(0); self.ExpenseDetailVM().TDSPercentage(6);
                    self.ExpenseDetailVM().CGST(0); self.ExpenseDetailVM().CGSTPercentage(9);
                    self.ExpenseDetailVM().SGST(0); self.ExpenseDetailVM().SGSTPercentage(9);
                    self.ExpenseDetailVM().PayableAmount(0);
                }
                else {
                    if (isNaN(self.ExpenseDetailVM().TDS()) || self.ExpenseDetailVM().TDS() == "" || self.ExpenseDetailVM().TDS() == undefined || parseFloat(self.ExpenseDetailVM().TDS()) <= 0) {
                        self.ExpenseDetailVM().TDS(0); self.ExpenseDetailVM().TDSPercentage(0);
                    }
                    else {
                        var sTDSPercentage = 0;
                        if ((isNaN(self.ExpenseDetailVM().Amount()) || self.ExpenseDetailVM().Amount() == "" || self.ExpenseDetailVM().Amount() == undefined || parseFloat(self.ExpenseDetailVM().Amount()) <= 0)) {
                            if ((isNaN(self.ExpenseDetailVM().PayableAmount()) || self.ExpenseDetailVM().PayableAmount() == "" || self.ExpenseDetailVM().PayableAmount() == undefined || parseFloat(self.ExpenseDetailVM().PayableAmount()) <= 0)) {
                                //sTDSPercentage = (parseFloat(self.ExpenseDetailVM().PayableAmount()) / parseFloat(self.ExpenseDetailVM().TDS()));
                                sTDSPercentage = 0;
                                self.ExpenseDetailVM().TDS(0);
                            }
                            else {
                                sTDSPercentage = ((parseFloat(self.ExpenseDetailVM().TDS()) / parseFloat(amount)) * 100);
                            }
                        }
                        else {
                            sTDSPercentage = ((parseFloat(self.ExpenseDetailVM().TDS()) / parseFloat(self.ExpenseDetailVM().Amount())) * 100);
                        }


                        self.ExpenseDetailVM().TDSPercentage(sTDSPercentage.toFixed(2));
                    }
                }
            }
            else if (event.currentTarget.id == "txtTDSPercentage") {
                if ((isNaN(self.ExpenseDetailVM().Amount()) || self.ExpenseDetailVM().Amount() == "" || self.ExpenseDetailVM().Amount() == undefined || parseFloat(self.ExpenseDetailVM().Amount()) <= 0)
                    && (isNaN(self.ExpenseDetailVM().PayableAmount()) || self.ExpenseDetailVM().PayableAmount() == "" || self.ExpenseDetailVM().PayableAmount() == undefined || parseFloat(self.ExpenseDetailVM().PayableAmount()) <= 0)
                ) {
                    self.ExpenseDetailVM().Amount(0); self.ExpenseDetailVM().TDS(0); self.ExpenseDetailVM().TDSPercentage(6);
                    self.ExpenseDetailVM().CGST(0); self.ExpenseDetailVM().CGSTPercentage(9);
                    self.ExpenseDetailVM().SGST(0); self.ExpenseDetailVM().SGSTPercentage(9); self.ExpenseDetailVM().PayableAmount(0);
                }
                else {
                    var sTDS = 0;
                    if (isNaN(self.ExpenseDetailVM().TDSPercentage()) || self.ExpenseDetailVM().TDSPercentage() == "" || self.ExpenseDetailVM().TDSPercentage() == undefined || parseFloat(self.ExpenseDetailVM().TDSPercentage()) <= 0) {
                        self.ExpenseDetailVM().TDSPercentage(0);
                    }
                    else {
                        if ((isNaN(self.ExpenseDetailVM().Amount()) || self.ExpenseDetailVM().Amount() == "" || self.ExpenseDetailVM().Amount() == undefined || parseFloat(self.ExpenseDetailVM().Amount()) <= 0)) {
                            if ((isNaN(self.ExpenseDetailVM().PayableAmount()) || self.ExpenseDetailVM().PayableAmount() == "" || self.ExpenseDetailVM().PayableAmount() == undefined || parseFloat(self.ExpenseDetailVM().PayableAmount()) <= 0)) {
                                sTDS = 0;
                            }
                            else {
                                sTDS = Math.round((parseFloat(amount) * parseFloat(self.ExpenseDetailVM().TDSPercentage())) / 100);
                            }
                        }
                        else {
                            sTDS = Math.round((parseFloat(self.ExpenseDetailVM().Amount()) * parseFloat(self.ExpenseDetailVM().TDSPercentage())) / 100);
                        }
                    }

                    self.ExpenseDetailVM().TDS(sTDS.toFixed(2));
                }
            }

            ////
            var CalculatedAmount = 0;
            if (event.currentTarget.id == "txtPayableAmount") {
                self.ExpenseDetailVM().Amount(amount.toFixed(2));
            }
            else {
                CalculatedAmount = parseFloat(self.ExpenseDetailVM().Amount()) + parseFloat(self.ExpenseDetailVM().CGST()) + parseFloat(self.ExpenseDetailVM().SGST()) - parseFloat(self.ExpenseDetailVM().TDS());
                self.ExpenseDetailVM().PayableAmount(CalculatedAmount.toFixed(2));
            }
        }
    }

    self.SaveExpenseVoucher = function () {
        //alert("Save Expense Voucher");
        if ($("#ExpenseVoucher").validationEngine('validate', { validateNonVisibleFields: false })) {
            var isSave = 0;
            if (self.ExpenseVoucherDetailList().length > 0) {
                //self.ExpenseVoucherWorkDetailsRelationVM.push.apply(self.ExpenseVoucherWorkDetailsRelationVM, self.RemovedExpenseVoucherWorkDetailsRelationVM());
                var url = '/Payment/SaveExpenseVoucher';

                if (new Date((self.ExpenseVoucherMasterVM().VoucherDate())) == 'Invalid Date' && self.ExpenseVoucherMasterVM().VoucherDate() != null) {
                    self.ExpenseVoucherMasterVM().VoucherDate(new Date(parseInt(self.ExpenseVoucherMasterVM().VoucherDate().replace(/(^.*\()|([+-].*$)/g, ''))));
                }

                var amount = 0;
                var NetPayableamount = 0;
                var isValidate = 1;
                $.each(self.ExpenseVoucherDetailList(), function (index, val) {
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
                if (parseInt(self.ExpenseVoucherMasterVM().NetPayable()) <= 0) {
                    Common.DisplayError("Net Payable Amount should be greater than zero.");
                    isValidate = 0;
                    return false;
                }

                NetPayableamount = self.ExpenseVoucherMasterVM().NetPayable();
                var _payAmount = 0;
                if (self.ExpenseVoucherMasterVM().VoucherTypeId() == 3) {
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
                ////ExpenseVoucherWorkCodeList
                //var _WorkCodeBudget = self.VoucherWorkCodeVM().WorkCodeBudgetBalance();
                //if (parseFloat(_WorkCodeBudget) < parseFloat(self.ExpenseVoucherMasterVM().GrossAmount())) {
                //    Common.DisplayError("Gross Amount shouldn't greater than Balance Amount.");
                //    isValidate = 0;
                //    return false;
                //}
                // work code validation
                if (expense.IsWorkCode() == "1") {
                    var _balance = 0;
                    var _grossAmount = self.ExpenseVoucherMasterVM().GrossAmount();
                    $.each(self.ExpenseVoucherWorkCodeList(), function (index, val) {
                        _balance = parseInt(_balance) + parseInt(val.Balance());
                    });

                    if (parseInt(_balance) < parseInt(_grossAmount)) {
                        Common.DisplayError("Workcode Budget Balance Amount is less than Gross Amount.");
                        isValidate = 0;
                        return false;
                    }

                }


                if (isValidate == 1) {
                    if (expense.IsWorkCode() == "2") {
                        self.ExpenseVoucherMasterVM().IsWorkCode(false);
                        self.ExpenseVoucherWorkCodeList(null);
                    }
                    else {
                        self.ExpenseVoucherMasterVM().IsWorkCode(true);
                    }
                    //skumar
                    if (self.ExpenseVoucherMasterVM().VoucherTypeId() != 4) {
                        self.ExpenseVoucherWorkCodeList()[0].ExpenseAmount(NetPayableamount);
                        //self.VendorDetail().PayAmount(NetPayableamount);
                    }

                    if (self.ExpenseVoucherMasterVM().VoucherTypeId() != 2) {
                        if (self.ExpenseVoucherMasterVM().VoucherTypeId() != 3) {
                            self.VoucherPartyList()[0].PayAmount(NetPayableamount);
                        }
                    }

                    var dataToPost = ko.toJSON({
                        ActionTypeId: 1,
                        ExpenseVoucherMasterVM: self.ExpenseVoucherMasterVM,
                        ExpenseVoucherDetailList: self.ExpenseVoucherDetailList,
                        ExpenseVoucherWorkCodeList: self.ExpenseVoucherWorkCodeList,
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
}
