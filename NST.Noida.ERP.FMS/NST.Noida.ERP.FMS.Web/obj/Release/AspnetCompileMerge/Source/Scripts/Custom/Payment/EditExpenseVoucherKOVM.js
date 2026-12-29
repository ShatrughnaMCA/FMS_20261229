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
    self.EntryType = ko.observable();
    self.IsWorkCode = ko.observable(); // WorkCode/WithoutWorkCode
    self.SubDepartmentId = ko.observable(0); //added on 2nd feb 2021
    self.TDSTotal = ko.observable();
    self.OtherDeductionTotal = ko.observable();
    //added on 7 april 2021
    self.WorkOrderName = ko.observable();
    self.ProjectOrderTypeId = ko.observable();
    self.PartyCode = ko.observable();
    self.VoucherTypeId = ko.observable();
    self.ContractBondNo = ko.observable();
    self.ProjectName = ko.observable();
    self.FYCode = ko.observable("2023-24");
    self.ActionTypeId = ko.observable(2);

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
    self.EPF = ko.observable();
    self.ESI = ko.observable();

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

var WorkCodeDetails = function () {
    var self = this;
    self.WorkId = ko.observable();
    self.WorkCodeId = ko.observable();
    self.WorkCodeDescription = ko.observable();
    self.WorkAccountCode = ko.observable();
    self.WorkCodeBudget = ko.observable();
    self.ProjectId = ko.observable();
    self.ProjectName = ko.observable();
    self.ExpenseAmount = ko.observable();
    self.WorkCodeBudgetBalance = ko.observable();
}

var WorkCodeVVM = function () {
    var self = this;
    self.WorkId = ko.observable();
    self.WorkCodeId = ko.observable();
    self.WorkCodeDescription = ko.observable();
    self.WorkAccountCode = ko.observable();
    self.WorkCodeBudget = ko.observable();
    self.LedgerId = ko.observable();
    self.WorkDepartmentId = ko.observable();
    self.ProjectId = ko.observable();
    self.ProjectName = ko.observable();
    self.ExpenseAmount = ko.observable();
    self.WorkCodeBudgetBalance = ko.observable();
}

var ExpenseVoucherWorkDetailsRelation = function (data) {
    var self = this;
    self.ID = ko.observable();
    self.VoucherCode = ko.observable();
    self.WorkCode = ko.observable();
    self.Balance = ko.observable();
    self.AccountCode = ko.observable();
    self.IsActive = ko.observable(true);
    self.CreatedOn = ko.observable();
    self.ProjectID = ko.observable();
    self.ExpenseAmount = ko.observable();
    self.WorkCodeBudget = ko.observable();
    self.WorkCodeBudgetBalance = ko.observable();
    self.WorkCodeId = ko.observable();
    self.WorkCodeDescription = ko.observable();
    self.Is_Visible = ko.observable(true);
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

var VendorDetails = function (data) {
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

    self.PayAmount = ko.observable();

    if (data != null)
        ko.mapping.fromJS(data, {}, self);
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

var ProjectDetailVVM = function () {
    var self = this;
    self.VoucherCode = ko.observable();
    self.OrderTypeId = ko.observable();
    self.PartyId = ko.observable();
    self.PartyCode = ko.observable();
    self.ProjectId = ko.observable();
    self.BondNo = ko.observable();
    self.PayAmount = ko.observable();
    self.Description = ko.observable();
    self.IsActive = ko.observable();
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

   
    self.ProjectName = ko.observable();
    self.ContractBondNo = ko.observable();
    self.ContractorCode = ko.observable();
}

var ExpenseVoucherVVM = function (data) {
    var self = this;
    self.ExpenseVoucherTypeId = ko.observable(1);// General,Land,Salary,Cash; either for single or multiple workcode
    self.IsWorkCode = ko.observable("1"); 
    self.VoucherTypeId = ko.observable("1"); 
    self.ProjectOrderTypeId = ko.observable("");
    self.TaxTypeId = ko.observable("1");
    self.TaxApplicableType = ko.observable();
    self.VoucherCode = ko.observable();
    self.ActionTypeId = ko.observable(2);

    self.IsMultipleParty = ko.observable(false);
    self.IsMultipleWorkCode = ko.observable(false);
    self.IsWorkCodeDeletable = ko.observable(false);
    
    self.ExpenseVoucherMasterVM = ko.observable(new ExpenseVoucherMaster());
    self.ExpenseDetailVM = ko.observable(new ExpenseVoucherDetails());
    self.ProjectVM = ko.observable(new ProjectDetailVVM());
    self.VendorDetail = ko.observable(new VendorDetails());
    self.WorkCodeVM = ko.observable(new WorkCodeDetails());
    self.DeductionVM = ko.observable(new ExpenseDeduction());

    self.WorkCodeDropDown = ko.observableArray([]);
    self.DepartmentDropDown = ko.observableArray([]);
    self.SubDepartmentDropDown = ko.observableArray([]); //added on 2nd feb 2021
    self.AccountCodeDropDown = ko.observableArray([]);
    self.ProjectDropDown = ko.observableArray([]);

    self.ExpenseVoucherDetailsVM = ko.observableArray([]);
    self.ExpenseVoucherDetailsVM.push(new ExpenseVoucherDetails());

    //self.ExVoucherDetailVM = ko.observableArray([]);         //new
    //self.ExVoucherDetailVM.push(new ExpenseVoucherDetails());//new

    self.ExpenseDeductionVM = ko.observableArray([]);
    self.ExpenseDeductionVM.push(new ExpenseDeduction());

    self.ExpenseVoucherWorkDetailsRelationVM = ko.observableArray([]);
    self.ExpenseVoucherWorkDetailsRelationVM.push(new ExpenseVoucherWorkDetailsRelation());

    self.ExVoucherWorkCodeVM = ko.observableArray([]); //new
    self.ExVoucherWorkCodeVM.push(new WorkCodeDetails());//new
    
    self.ContractorVM = ko.observableArray([]);
    self.ContractorVM.push(new VendorDetails());

    self.TDSVM = ko.observableArray([]);
    self.DeductionDropdown = ko.observableArray([]);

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

    self.TotalDeduction = ko.observable();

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
        var arr = self.ExpenseVoucherDetailsVM();
        var arrDed = self.ExpenseDeductionVM();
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

        grossAmount = taxableAmount + taxAmount + epfAmount + esiAmount;
        totalDeduction = tdsAmount + otherDeduction;
        sum = parseFloat(sum).toFixed(2);

        ko.mapping.fromJS(sum, {}, self.ExpenseDetailTotalAmount);
        ko.mapping.fromJS(taxableAmount, {}, self.ExpenseDetailTotalTaxableValue);
        ko.mapping.fromJS(taxAmount, {}, self.ExpenseDetailTotalGSTValue);
        ko.mapping.fromJS(tdsAmount, {}, self.ExpenseDetailTotalTDSValue);
        ko.mapping.fromJS(otherDeduction, {}, self.ExpenseDetailOtherDeductionValue);
        ko.mapping.fromJS(grossAmount, {}, self.ExpenseDetailGrossValue);
        ko.mapping.fromJS(totalDeduction, {}, self.TotalDeduction);
        return sum;
    }, this);

    self.ExpenseVoucherTypeDropDown = ko.observableArray(
        [
            { Text: "GENERAL", Value: 1 },
            { Text: "SALARY", Value: 2 },
            { Text: "LAND", Value: 3 },
            { Text: "LABOUR", Value: 4 },
            { Text: "CASH", Value: 5 }
        ]
    );

    self.ProjectOrderTypeDropDown = ko.observableArray(
        [
            { Text: "C.B.No", Value: 1 },
            { Text: "Work Order", Value: 2 },
            { Text: "Supply Order", Value: 3 },
            { Text: "EOI", Value: 4 },
            { Text: "MOU", Value: 5 },
            { Text: "Other", Value: 6 }
        ]
    );

    self.WorkCodeArray = ko.observableArray();
    self.WorkCodeArray.push(new WorkCodeVVM());

    // get data by voucher code
    self.GetExpenseVoucherDetail = function (vcode) {
        self.BindDepartmentDropDown();
        self.BindComboBoxPartyName();
        self.BindComboBoxContractorName();
        self.BindDropDownWorkCode();
        //$("#WorkCodeDetailGrid").data("kendoGrid").hideColumn(2);
        self.TaxTypeClickEvent();
        self.BindIncomeTaxTypeDropDown();
        self.BindAccountHeadDropDown();
        self.BindDeductionDropDown();

        Common.Ajax('GET', '/Payment/GetExpenseVoucherDataByVoucherCode', { VoucherCode: vcode }, 'json', ExpenseVoucherDataSuccessHandler);
        function ExpenseVoucherDataSuccessHandler(response) {
            ko.mapping.fromJS(response.ExpenseVoucherMasterVM, {}, self.ExpenseVoucherMasterVM);
            ko.mapping.fromJS(response.ExpenseVoucherDetailsVM, {}, self.ExpenseVoucherDetailsVM);
            ko.mapping.fromJS(response.ExpenseVoucherWorkDetailsRelationVM, {}, self.ExpenseVoucherWorkDetailsRelationVM);
            ko.mapping.fromJS(response.ExVoucherWorkCodeVM, {}, self.ExVoucherWorkCodeVM);
            //ko.mapping.fromJS(response.WorkCodeDetailVM, {}, self.WorkCodeVM);
            ko.mapping.fromJS(response.ExpenseDeductionVM, {}, self.ExpenseDeductionVM);
            ko.mapping.fromJS(response.ContractorVM, {}, self.ContractorVM);
            //ko.mapping.fromJS(response.PartyMasterVM, {}, self.VendorDetail);
            ko.mapping.fromJS(response.ProjectOrderVM, {}, self.ProjectVM);

            self.ExpenseVoucherTypeId(response.ExpenseVoucherMasterVM.VoucherTypeId);
            self.ProjectOrderTypeId(response.ExpenseVoucherMasterVM.ProjectOrderTypeId);

            if (response.ExVoucherWorkCodeVM.length > 0) {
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

            if (response.ExpenseVoucherMasterVM.ProjectOrderTypeId != 1) {
                self.ProjectVM().ContractBondNo(response.ProjectOrderVM.BondNo);
            }

            self.BindSubDepartmentDropDownByDepartmentId(self.ExpenseVoucherMasterVM().DepartmentId());
            self.DisplayDataByVoucherTypeId(response.ExpenseVoucherMasterVM.VoucherTypeId);
            self.DisplayProjectOrderTypeById(response.ExpenseVoucherMasterVM.ProjectOrderTypeId);

            $('#DDLVoucherType').data("kendoDropDownList").enable(false);
            $('#ddlProjectOrderType').data("kendoDropDownList").enable(false);


            $("#ComboBoxContractBondNo").data("kendoComboBox").dataSource.read();
            $("#ComboBoxContractBondNo").data("kendoComboBox").value(self.ProjectVM().ProjectId());
            $("#ComboBoxContractBondNo").data("kendoComboBox").text(self.ProjectVM().BondNo());

            $("#PartyNameList").data("kendoComboBox").dataSource.read();
            $("#PartyNameList").data("kendoComboBox").text(self.VendorDetail().PartyName());
            //$("PartyNameList").data("kendoComboBox").dataSource.read();

            //self.IsMultipleParty(true);
            //if (self.ExpenseDeductionVM().length > 0) {
            //    $.each(self.ExpenseDeductionVM(), function (index, val) {
            //        alert('#ddl-ddn-' + val.DeductionId());
            //        $('#ddl-ddn-' + val.DeductionId()).data("kendoDropDownList").text(val.DeductionName());
            //    });
            //}

            //self.IsMultipleWorkCode(true);
            //self.IsMultipleParty(true);
        }
    }

    self.DisplayDataByVoucherTypeId = function (items) {
        //self.ExpenseVoucherTypeId(item);
        var item = self.ExpenseVoucherTypeId();
        if (item == 2 || item == 3) {
            self.IsMultipleParty(true);
            $("#PartyGrid").data("kendoGrid").showColumn(6);
            self.IsMultipleWorkCode(false);
            //$("#WorkCodeDetailGrid").data("kendoGrid").hideColumn(2);
        }
        else if (item == 4) {
            self.IsMultipleParty(false);
            $("#PartyGrid").data("kendoGrid").hideColumn(6);
            self.IsMultipleWorkCode(true);
            //$("#WorkCodeDetailGrid").data("kendoGrid").showColumn(2);
        }
        else {
            self.IsMultipleParty(false);
            $("#PartyGrid").data("kendoGrid").hideColumn(6);
            self.IsMultipleWorkCode(false);
            //self.IsMultipleWorkCode(true);
            //$("#WorkCodeDetailGrid").data("kendoGrid").hideColumn(2);
        }

        //var deptId = item == 1 ? 93 : (item == 2 ? 80 : (item == 3 ? 82 : (item == 4 ? 0 : (item == 5 ? 85 : 0))));
        //self.ExpenseVoucherMasterVM().DepartmentId(deptId);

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

    };

    self.DisplayProjectOrderTypeById = function (item) {
        self.ProjectOrderTypeId(item);
        self.ProjectVM().OrderTypeId(item);
        if (item != undefined) {
            var ordno = "Work Order No and Date";
            var ordname = "Project Name";
            if (item == 1) {
                //ordno = "Work Order No and Date";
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
            self.ProjectOrderTypeId(item);

        }
        else {
            $('.lbl-project-order-no').html("Work Order No and Date");
            $('.lbl-project-order-name').html("Work Order Name");
        }
    };
    

    //Department Drop Down
    self.BindDepartmentDropDown = function () {
        Common.Ajax('GET', '/Payment/GetDepartmentDropDown', {}, 'json', DepartmentBindingSuccessHandler);
        function DepartmentBindingSuccessHandler(response) {
            ko.mapping.fromJS(response, {}, self.DepartmentDropDown);
        }
    }

    self.ExpenseVoucherMasterVM().DepartmentId.subscribe(function (item) {
        if (item != "" && !isNaN(item) && item != null) {
            Common.Ajax('GET', '/Payment/GetSubDepartmentListByDept', { DepartmentId: item }, 'json', SubDepartmentGetSuccessHandler);
            function SubDepartmentGetSuccessHandler(response) {
                ko.mapping.fromJS(response, {}, self.SubDepartmentDropDown);
            }

            jQuery("#ComboBoxContractBondNo").data("kendoComboBox").dataSource.read();
        }

        //self.BindDropDownWorkCode();
        $('#ComboBoxWorkCode').data("kendoComboBox").dataSource.read();
        self.BindAccountHeadDropDown();
    });

    self.BindSubDepartmentDropDownByDepartmentId= function (item) {
        if (item != "" && !isNaN(item) && item != null) {
            //Common.Ajax('GET', '/Payment/GetSubDepartmentListByDept', { DepartmentId: item }, 'json', SubDepartmentGetSuccessHandler);
            Common.Ajax('GET', '/Payment/GetSubDepartmentListByDept', { DepartmentId: item }, 'json', SubDepartmentGetSuccessHandler);
            function SubDepartmentGetSuccessHandler(response) {
                ko.mapping.fromJS(response, {}, self.SubDepartmentDropDown);
                $("#cmbsubDepartment").data("kendoDropDownList").value(self.ExpenseVoucherMasterVM().SubDepartmentId());
            }

            jQuery("#ComboBoxContractBondNo").data("kendoComboBox").dataSource.read();
        }

        //self.BindDropDownWorkCode();
        $('#ComboBoxWorkCode').data("kendoComboBox").dataSource.read();
        self.BindAccountHeadDropDown();
    };

    self.ExpenseVoucherMasterVM().SubDepartmentId.subscribe(function (item) {
        jQuery("#ComboBoxContractBondNo").data("kendoComboBox").dataSource.read();
        $('#ComboBoxWorkCode').data("kendoComboBox").dataSource.read();
        self.BindAccountHeadDropDown();
    });


    self.BindComboBoxPartyName = function () {
        jQuery("#ComboBoxContractBondNo").kendoComboBox({
            "select": self.ContractBondSelectEvent,
            //"dataBound": onDataBound,
            //"filtering": OnFiltering,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetDropDownProjectByIdAsDataSource", "data": self.FilterContractBond } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "ContractBondNo",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "ProjectId",
            "placeholder": "--Select Party--"
        });
    };

    self.FilterContractBond = function () {
        return {
            DepartmentId: self.ExpenseVoucherMasterVM().DepartmentId(),
            DivisionId: self.ExpenseVoucherMasterVM().SubDepartmentId(),
            ProjectId: self.ProjectVM().ProjectId()
        }
    }

    self.ContractBondSelectEvent = function (e) {
        ko.mapping.fromJS(e.dataItem, {}, self.ProjectVM);
        self.ProjectVM().BondNo(e.dataItem.ContractBondNo);
        if (e.dataItem.PartyId != undefined && e.dataItem.PartyId != "") {
            jQuery("#PartyNameList").data("kendoComboBox").value('');
            self.ExpenseVoucherMasterVM().ContractorVendorCode(e.dataItem.PartyId);
            jQuery("#PartyNameList").data("kendoComboBox").dataSource.read();
        }
    }

    self.BindComboBoxContractorName = function () {
        jQuery("#PartyNameList").kendoComboBox({
            "select": self.ContractorNameSelectEvent,
            "change": self.ContractorNameChangeEvent,
            //"filtering": OnFiltering,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetExpensePartyDetailsAsDataSource", "data": self.FilterVendorId } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "PartyWithCode",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "template": "\u003clabel\u003e#: data.PartyName #   \u003c/br\u003e\u003cb\u003e[Party Code - #: data.PartyCode #]\u003c/b\u003e\u003c/label\u003e",
            "dataValueField": "PartyId",
            "placeholder": "Select Party"
        });
    };

    self.FilterVendorId = function () {
        return {
            PartyId: self.ExpenseVoucherMasterVM().ContractorVendorCode()
        }
    }

    self.ContractorNameSelectEvent = function (e) {
        //ko.mapping.fromJS(e.dataItem, {}, self.VendorDetail);
        //self.ExpenseVoucherMasterVM().PartyId(e.dataItem.ContractorVendorCode);

        //if (self.ExpenseVoucherTypeId() == 1 || self.ExpenseVoucherTypeId() == 4 || self.ExpenseVoucherTypeId() == 5) {
        //    //var party = new VendorDetails();
        //    //ko.mapping.fromJS(self.VendorDetail(), {}, party);
        //    //if (self.ContractorVM().length == 1) {
        //    //    self.ContractorVM.removeAll();
        //    //    self.ContractorVM.push(party);
        //    //}
        //}
    }

    self.ContractorNameChangeEvent = function (e,vm) {
        if (self.ExpenseVoucherMasterVM().ContractorVendorCode() != "" && self.ExpenseVoucherMasterVM().ContractorVendorCode() != undefined) {
            ko.mapping.fromJS(e.sender.dataSource._data[0], {}, self.VendorDetail);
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
        }
    }

    self.AddMultipleParty = function () {      
        var flag = true;
        var payamount = self.VendorDetail().PayAmount();
        if (self.ExpenseVoucherTypeId() == 2 || self.ExpenseVoucherTypeId() == 3) {
            if (isNaN(payamount) || payamount == "" || payamount == undefined || payamount == null) {
                flag = false;
                alertify.error("Please enter valid party pay amount");
                return false;
            }
        }
        else {
            flag = false;
            alertify.error("Multiple Parties are not allowed in this Voucher Type");
            return false;
        }

        if (flag) {
            var party = new VendorDetails();
            ko.mapping.fromJS(self.VendorDetail(), {}, party);
            if (self.ContractorVM().length == 1 && (self.ContractorVM()[0].PartyId() == "" || self.ContractorVM()[0].PartyId() == undefined)) {
                self.ContractorVM.removeAll();
                self.ContractorVM.push(party);
            }
            else {
                var dp = self.ContractorVM().filter(function (party) {
                    return party.PartyId();
                });

                if (dp != undefined) {
                    if (dp[0].PartyId() == party.PartyId()) {
                        alertify.error("This party already added");
                        return false;
                    }
                    else {
                        self.ContractorVM.push(party);
                    }
                }
                else {
                    self.ContractorVM.push(party);
                }
            }
        }
    }

    self.BindDropDownWorkCode = function () {
        jQuery("#ComboBoxWorkCode").kendoComboBox({
            //"select": self.WorkCodeSelectEvent,
            "change": self.WorkCodeChangeEvent,
            //"dataBound": onDataBound,
            //"filtering": OnFiltering,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetDropDownWorkCodeListAsDataSource", "data": self.FilterWorkCodeByDepartment } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "WorkCodeId",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "WorkCodeId",
            "placeholder": "--select work code--"
        });
    }

    self.FilterWorkCodeByDepartment = function(){
        return {
            RefId: self.ExpenseVoucherMasterVM().DepartmentId(),
            TypeId: self.ExpenseVoucherMasterVM().SubDepartmentId()
        }
    }

    self.WorkCodeSelectEvent = function (e, obj) {
        ko.mapping.fromJS(e.dataItem, {}, self.WorkCodeVM);

        //if (self.ExpenseVoucherTypeId() != 4) {
        //    if (self.ExVoucherWorkCodeVM().length == 1) {
        //        var wcdata = new WorkCodeDetails();
        //        ko.mapping.fromJS(self.WorkCodeVM(), {}, wcdata);
        //        self.ExVoucherWorkCodeVM.removeAll();
        //        self.ExVoucherWorkCodeVM.push(wcdata);
        //    }
        //}
    }

    self.WorkCodeChangeEvent = function (e) {
        if (self.WorkCodeVM().WorkCodeId() != "" && self.WorkCodeVM().WorkCodeId() != undefined) {
            ko.mapping.fromJS(e.sender.dataSource._data.find(d => d.WorkCodeId == e.sender._cascadedValue), {}, self.WorkCodeVM);
        }
        else {
            self.WorkCodeVM().WorkId("");
            self.WorkCodeVM().WorkCodeId("");
            self.WorkCodeVM().WorkCodeDescription("");
            self.WorkCodeVM().WorkAccountCode("");
            self.WorkCodeVM().WorkCodeBudget("");
            self.WorkCodeVM().LedgerId("");
            self.WorkCodeVM().WorkDepartmentId("");
            self.WorkCodeVM().ProjectId("");
            self.WorkCodeVM().ProjectName("");
            self.WorkCodeVM().ExpenseAmount("");
        }
    }

    self.AddWorkCodeDetail = function () {
        var flag = true;
        var pamount = self.WorkCodeVM().ExpenseAmount();
        if (self.ExpenseVoucherTypeId() == 4) {
            if (isNaN(pamount) || pamount == "" || pamount == undefined || pamount == null) {
                flag = false;
                alertify.error("Please enter valid amount");
                return false;
            }
        }
        else {
            flag = false;
            alertify.error("Multiple Work Codes are not allowed in this Voucher Type");
            return false;
        }

        if (flag) {
            var wcdata = new WorkCodeDetails();
            ko.mapping.fromJS(self.WorkCodeVM(), {}, wcdata);

            if (self.ExVoucherWorkCodeVM().length == 1 && self.ExVoucherWorkCodeVM()[0].WorkCodeId() == undefined) {
                self.ExVoucherWorkCodeVM.removeAll();
                self.ExVoucherWorkCodeVM.push(wcdata);
            }
            else {
                if (self.ExpenseVoucherTypeId() == 4) {
                    var wc = self.ExVoucherWorkCodeVM().find(x => x.WorkId() == wcdata.WorkId());

                    if (wc != undefined) {
                        if (wc.WorkId() == wcdata.WorkId()) {
                            alertify.error("This workcode already added");
                            return false;
                        }
                        else {
                            self.ExVoucherWorkCodeVM.push(wcdata);
                        }
                    }
                    else {
                        self.ExVoucherWorkCodeVM.push(wcdata);
                    }
                }
                else {
                    alertify.error("This voucher doesn't allow multiple workcode");
                }
            }
        }
        else {
            alertify.error("Please enter valid amount");
        }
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
    
    self.BindIncomeTaxTypeDropDown = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/Payment/GetDropDownIncomeTaxTypeAsList',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.TDSVM);
                self.ExpenseVoucherDetailsVM()[0].ITSection(self.TDSVM()[1].Id());
            }
        });
    }

    self.AddExpenseDetail = function () {
        //self.ExpenseDetailVM().TDSPercentage();
        //self.ExpenseDetailVM().TDS();
        //self.ExpenseDetailVM().IGSTPercentage();
        //self.ExpenseDetailVM().IGST();
        //self.ExpenseDetailVM().CGSTPercentage();
        //self.ExpenseDetailVM().CGST();
        //self.ExpenseDetailVM().SGSTPercentage();
        //self.ExpenseDetailVM().SGST();
        //self.ExpenseDetailVM().EPF();
        //self.ExpenseDetailVM().ESI();
        if (self.ExpenseDetailVM().AccountHeadCode() == undefined || self.ExpenseDetailVM().AccountHeadCode() == "") {
            alertify.error("Please select Account Head Code");
            return false;
        }
        else if (self.ExpenseDetailVM().Amount() == undefined || self.ExpenseDetailVM().Amount() == "") {
            alertify.error("Please enter payable amount");
            return false;
        }
        else if (self.ExpenseDetailVM().ITSection() == undefined || self.ExpenseDetailVM().ITSection() == "") {
            alertify.error("Please select IT Section");
            return false;
        }
        else {
            var ed = ko.toJS(self.ExpenseDetailVM());
            var evd = new ExpenseVoucherDetails();
            ko.mapping.fromJS(ed, {}, evd);
            self.ExpenseVoucherDetailsVM.push(evd);
        }
    }

    self.ExpenseDetailVM().ITSection.subscribe(function (item) {
        $.each(self.TDSVM(), function (index, val) {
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

    self.BindAccountHeadDropDown = function () {
        if (self.ExpenseVoucherMasterVM().DepartmentId() != undefined && self.ExpenseVoucherMasterVM().DepartmentId() != "") {
            self.AccountCodeDropDown.removeAll();
            var acdata = {
                DepartmentId: self.ExpenseVoucherMasterVM().DepartmentId(),
                DivisionId: self.ExpenseVoucherMasterVM().SubDepartmentId(),
                //WorkCodeId: self.ExpenseVoucherTypeId() != 3 ? self.ExpenseVoucherWorkDetailsRelationVM()[0].WorkCode() : null,
                WorkCodeId: null,
                //LedgerId: self.ExpenseVoucherDetailsVM()[0].AccountHeadCode()
                LedgerId: null
            };
           
            Common.Ajax('GET', '/Payment/GetDropDownAccountHeadAsList', acdata, 'json', AccountHeadBindingSuccessHandler);
            function AccountHeadBindingSuccessHandler(response) {
                ko.mapping.fromJS(response, {}, self.AccountCodeDropDown);
            }
        }
        else {
            self.AccountCodeDropDown.removeAll();
        }
    }

    //self.ProjectDropDownChanged = function (obj, event) {
    //    var depart = self.ExpenseVoucherMasterVM().DepartmentId();
    //    var ProjectID = event.currentTarget.value;
    //    //  obj.WorkCodeDataVal().WorkCodeBudget(12);
    //    Common.Ajax('GET', '/Payment/GetProjectBalance', { WorkCode: parseInt(obj.WorkCode()), ProjectId: parseInt(ProjectID), DepartId: parseInt(depart) }, 'json', ProjectBugGetSuccessHandler);
    //    function ProjectBugGetSuccessHandler(response) {
    //        ko.mapping.fromJS(response, {}, obj.WorkCodeDataVal().WorkCodeBudget);
    //    };
    //}

    self.ExpenseDetailVM().AccountHeadCode.subscribe(function (item) {
        if (item != undefined && item != "") {
            var acd = self.AccountCodeDropDown().find(e => e.LedgerId() == item);
            var exp = self.ExpenseVoucherDetailsVM().find(e => e.AccountHeadCode() == item);
            if (exp != null && exp != undefined) {
                Common.DisplayError('Duplicate Account Code cannot be selected.');
                self.ExpenseDetailVM().AccountHeadCode('');
            }
            else {
                self.ExpenseDetailVM().LedgerName(acd.LedgerName);
            }
        }
    });

    self.BindDeductionDropDown = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            //url: '/Payment/GetOtherDeductionTypeList',
            url: '/Payment/GetDropDownDeductionTypeAsList',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.DeductionDropdown);
            }
        });
    }

    self.DeductionVM().DeductionId.subscribe(function (item) {
        var dflag = true;
        dflag = (item == undefined || item == "") ? false : true;
        if (dflag == true) {
            var dd = self.DeductionDropdown().find(f => f.DeductionId() == item);
            var exddn = self.ExpenseDeductionVM().find(t => t.DeductionId() == item);
            if (exddn != undefined) {
                dflag = false;
                Common.DisplayError('Duplicate Deduction Type cannot be selected.');
                //return false;
            }
            else {
                self.DeductionVM().Reason(dd.DeductionName());
                self.DeductionVM().DeductionName(dd.DeductionName());
            }
        }
        if (dflag == false) {
            self.DeductionVM().DeductionId('');
            self.DeductionVM().DeductionName('');
            self.DeductionVM().Reason('');
            self.DeductionVM().DeductionAmount('');
            $("#DeductionDropDownList").data("kendoDropDownList").text("");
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

        if (dflag) {
            var exdeduction = self.ExpenseDeductionVM().find(d => d.DeductionId() == self.DeductionVM().DeductionId());
            if (exdeduction == undefined) {
                //ko.mapping.fromJS(e.sender.dataSource._data.find(d => d.WorkCodeId == e.sender._cascadedValue), {}, self.WorkCodeVM);
                self.DeductionVM().DeductionMasterId(self.DeductionVM().DeductionId());
                var ddn = ko.toJS(self.DeductionVM());
                var deduction = new ExpenseDeduction();
                ko.mapping.fromJS(ddn, {}, deduction);
                self.ExpenseDeductionVM.push(deduction);
            }
            else {
                return alertify.error("This deduction type already added");
            }
        }
    };

    self.RemoveOtherDeduction = function () {
        self.ExpenseDeductionVM.remove(this);
    };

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
    //    //$('#PartyNameList1').data("kendoComboBox").value('');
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
            if (self.ExpenseVoucherDetailsVM().length > 0) {
                //self.ExpenseVoucherWorkDetailsRelationVM.push.apply(self.ExpenseVoucherWorkDetailsRelationVM, self.RemovedExpenseVoucherWorkDetailsRelationVM());
                var url = '/Payment/SaveExpenseVoucher';

                if (new Date((self.ExpenseVoucherMasterVM().VoucherDate())) == 'Invalid Date' && self.ExpenseVoucherMasterVM().VoucherDate() != null) {
                    self.ExpenseVoucherMasterVM().VoucherDate(new Date(parseInt(self.ExpenseVoucherMasterVM().VoucherDate().replace(/(^.*\()|([+-].*$)/g, ''))));
                }

                var amount = 0;
                var NetPayableamount = 0;
                var isValidate = 1;
                $.each(self.ExpenseVoucherDetailsVM(), function (index, val) {
                    if (parseInt(val.Amount()) <= 0 || parseInt(val.PayableAmount()) <= 0) {
                        Common.DisplayError("Net Payable Amount and Base Amount should be greater than zero.");
                        isValidate = 0;
                        return false;
                    }
                    amount = parseInt(amount) + parseInt(val.Amount());
                    //NetPayableamount = parseInt(NetPayableamount) + parseInt(val.PayableAmount());  come from disbaled field now on 8 may 2019
                })
                self.ExpenseVoucherMasterVM().NetPayable(self.ExpenseDetailTotalAmount());
                //added on 9th Feb 2021
                self.ExpenseVoucherMasterVM().TDSTotal(self.ExpenseDetailTotalTDSValue());
                self.ExpenseVoucherMasterVM().OtherDeductionTotal(self.ExpenseDetailOtherDeductionValue());
                NetPayableamount = self.ExpenseDetailTotalAmount();

                var _WorkCodeBudget = self.WorkCodeVM().WorkCodeBudget();

                if (parseFloat(_WorkCodeBudget) < parseFloat(NetPayableamount)) {
                    Common.DisplayError("Net Payable Amount shouldn't greater than Balance Amount.");
                    isValidate = 0;
                    return false;
                }

                if (isValidate == 1) {
                    self.ExpenseVoucherMasterVM().NetPayable(NetPayableamount);
                    self.ExpenseVoucherMasterVM().Amount(amount);
                    self.ExpenseVoucherMasterVM().IsActive(true);

                    //self.ExpenseVoucherMasterVM().IsApproved(parseInt(sent_for_approval));
                    //self.ExpenseVoucherMasterVM().TypeEntry(expense.ExpenseVoucherMasterVM().EntryType());

                    if (expense.IsWorkCode() == "2") {
                        self.ExpenseVoucherMasterVM().IsWorkCode(false);
                        //self.ExpenseVoucherWorkDetailsRelationVM(null);
                        self.ExVoucherWorkCodeVM(null);
                    }
                    else {
                        self.ExpenseVoucherMasterVM().IsWorkCode(true);
                    }
                    //skumar
                    if (self.ExpenseVoucherTypeId() != 4) {
                        self.ExVoucherWorkCodeVM()[0].ExpenseAmount(NetPayableamount);
                        self.VendorDetail().PayAmount(NetPayableamount);
                    }

                    if (self.ExpenseVoucherMasterVM().ProjectOrderTypeId() != 1) {
                        self.ProjectVM().BondNo(self.ProjectVM().ContractBondNo());
                    }

                    var dataToPost = ko.toJSON({
                        ActionTypeId: 2,
                        ExpenseVoucherDetailsVM: self.ExpenseVoucherDetailsVM,
                        ExpenseVoucherMasterVM: self.ExpenseVoucherMasterVM,
                        ExpenseVoucherWorkDetailsRelationVM: self.ExpenseVoucherWorkDetailsRelationVM,
                        ExVoucherWorkCodeVM: self.ExVoucherWorkCodeVM,
                        WorkCodeDetailVM: self.WorkCodeVM,
                        ExpenseDeductionVM: self.ExpenseDeductionVM,
                        ContractorVM: self.ContractorVM,
                        VendorListDetail: self.ContractorVM,
                        PartyMasterVM: self.VendorDetail,
                        ProjectOrderVM: self.ProjectVM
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

    self.SaveExpenseVoucherSuccessHandler = function(response) {
        if (response.ReturnType == "SUCCESS") {
            alertify.success("Voucher Updated successfully.");
            //window.location.href = "/Payment/ManageExVouchers";
        }
        else {
            alertify.error("Provider failed to update Voucher data, try again.");
        }
    }

    self.DeleteExpense = function (expense) {
        if (expense.AccountCode() != undefined || expense.AccountCode() != null || expense.AccountCode() != "") {
            expense.IsActive(false);
            //self.RemovedExpenseVoucherDetailsVM.push(expense);
            self.ExpenseVoucherDetailsVM.remove(expense);
        }
        else {
            self.ExpenseVoucherDetailsVM.remove(expense);
        }
    }

    self.CancelData = function (expense) {
        window.location.href = "/Payment/ManageExVouchers";
    }

    self.DeleteWorkCode = function (workCode) {
        if (workCode.WorkCode() != undefined && workCode.WorkCode() != null && workCode.WorkCode() != "") {
            Common.Ajax('GET', '/Payment/GetAccountCodeDropDown', { WorkCodeId: workCode.WorkCode() }, 'json', AccountCodeGetSuccessHandler);
            function AccountCodeGetSuccessHandler(response) {
                var IsExist = false;
                ko.utils.arrayForEach(response, function (item) {
                    $.each(self.ExpenseVoucherDetailsVM(), function (num, value) {
                        if (value.AccountCode() == item.ConfigText) {
                            IsExist = true;
                            return false;
                        }
                    });
                });

                if (!IsExist) {
                    workCode.IsActive(false);
                    //self.RemovedExpenseVoucherWorkDetailsRelationVM.push(workCode);
                    self.ExpenseVoucherWorkDetailsRelationVM.remove(workCode);
                    $.each(response, function (index, val) {
                        self.AccountCodeDropDown.remove(function (account) {
                            var configId = 0;
                            if (isNaN(account.ConfigurationId))
                                configId = account.ConfigurationId();
                            else
                                configId = account.ConfigurationId;
                            return configId === val.ConfigurationId
                        });
                    });
                }
                else {
                    Common.DisplayError('Delete All the related Expenses First.');
                }
            }
        }
        else {
            self.ExpenseVoucherWorkDetailsRelationVM.remove(workCode);
        }
    }

    self.IsWorkCode.subscribe(function (data) {

        self.AccountCodeDropDown.removeAll();
        self.ExpenseVoucherDetailsVM.removeAll();
        self.ExpenseVoucherDetailsVM.push(new ExpenseVoucherDetails());
        //self.ExpenseVoucherWorkDetailsRelationVM.removeAll();
        //self.ExpenseVoucherWorkDetailsRelationVM.push(new ExpenseVoucherWorkDetailsRelation());

        //self.BindDropDownWorkCode();
        ////$('.combobox-workcode').data("kendoComboBox").dataSource.read();
    })



    self.isaddDeduction = function (index) {
        if (self.ExpenseDeductionVM().length == 1 || self.ExpenseDeductionVM().length == (index + 1))
            return true;
        return false;
    }

    self.isremoveDeduction = function (index) {
        if (self.ExpenseDeductionVM().length == 1)
            return false;
        else
            return true;
    }
}
