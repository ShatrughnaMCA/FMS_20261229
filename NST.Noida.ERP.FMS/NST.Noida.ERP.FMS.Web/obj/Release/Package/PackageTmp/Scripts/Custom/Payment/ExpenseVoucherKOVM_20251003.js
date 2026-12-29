var VoucherMasterPrototype = function (data) {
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
    self.ProjectOrderTypeId = ko.observable(1);
    self.FYCode = ko.observable("2023-24");
    self.DivisionRegisterNo = ko.observable();
    self.CentralAccountRegisterNo = ko.observable();

    self.GrossAmount = ko.observable();
    self.TotalGST = ko.observable();

    if (data != null)
        ko.mapping.fromJS(data, {}, self);
}

var VoucherDetailsPrototype = function (data) {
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

var PartyPrototype = function () {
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

var ExpenseVoucherVVM = function (data) {
    var self = this;
    self.ExpenseVoucherMasterVM = ko.observable(new VoucherMasterPrototype());
    self.VendorDetail = ko.observable(new PartyPrototype());
    self.ProjectVM = ko.observable(new ProjectPrototype());
    self.RefundVM = ko.observable(new RefundPrototype());

    self.ExpenseVoucherDetailsVM = ko.observableArray([]);
    self.ExpenseVoucherDetailsVM.push(new VoucherDetailsPrototype());

    self.ExpenseVoucherWorkDetailsRelationVM = ko.observableArray([]);
    self.ExpenseVoucherWorkDetailsRelationVM.push(new VoucherWorkCodePrototype());

    self.ExpenseDeductionVM = ko.observableArray([]);
    self.ExpenseDeductionVM.push(new DeductionPrototype());

    self.DepartmentDropDown = ko.observableArray([]);
    self.DivisionDropDownList = ko.observableArray([]);
    self.WorkCodeDropDown = ko.observableArray([]);
    self.AccountCodeDropDown = ko.observableArray([]);
    self.TDSVM = ko.observableArray([]);
    self.DeductionDropdown = ko.observableArray([]);

    self.IsRefund = ko.observable("YES");
    self.IsContractBond = ko.observable(true);
    self.IsApprover = ko.observable(false);
    self.CheckTaxType = ko.observable("1");
    self.ActivePage = ko.observable("ADDVOUCHER");

    self.VoucherCode = ko.observable();

    self.IsDuplicateData = ko.observable();
    self.IsWorkCode = ko.observable("1"); // WorkCode/WithoutWorkCode
    self.TaxApplicableType = ko.observable();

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

    self.ProjectOrderTypeDropDown = ko.observableArray(
        [
            { Text: "CONTRACT BOND", Value: 1 },
            { Text: "WORK ORDER", Value: 2 },
            { Text: "SUPPLY ORDER", Value: 3 },
            { Text: "LABOUR PAYMENT", Value: 7 },
            { Text: "PERSONAL IMPREST", Value: 8 },
            { Text: "ELECTRICITY BILL", Value: 9 },
            { Text: "CNG/PETROL/DIESEL", Value: 10 },
            { Text: "CONSULTANCY", Value: 11 },
            { Text: "EOI", Value: 4 },
            { Text: "MOU", Value: 5 },
            { Text: "OTHER", Value: 6 }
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

    self.InitializeBasicInfo = function (vcode) {
        if (vcode != undefined && vcode != null && vcode != "" && vcode > 0) {
            self.ActivePage("VIEWVOUCHER");
            self.IsApprover(true);
            self.GetExpenseVoucherDetailByVoucherCode(vcode);
        }
        else {
            self.ActivePage("ADDVOUCHER");
            self.IsContractBond(true);
            self.IsApprover(false);
            self.BindCurrentFinancialYear();
            self.BindDepartmentDropDown();
            self.BindPartyComboBox();
            self.BindTDSHead();
            self.BindDeductionDropDown();
            self.BindComboBoxContractorBond();

            self.BindRefundTypeDropDownList();
        }
        self.HideShowGridColumns();
    }

    self.BindCurrentFinancialYear = function () {
        $.get("/Common/GetFinanialYearListAsDataSource", function (data, status) {
            var currentFY = data.Data.find(x => x.IsCurrentFinancialYear == true).FYYearCode;
            var fyIndex = data.Data.findIndex(x => x.IsCurrentFinancialYear == true);
            self.ExpenseVoucherMasterVM().FYCode(currentFY);
        });
    }

    self.BindRefundTypeDropDownList = function () {
        jQuery("#RefundType").kendoComboBox({
            //"change": self.ContractBondChangeEvent,
            "dataSource": self.RefundTypeDropDownList(),
            "dataTextField": "Text",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "Id",
            "placeholder": "--Select--"
        });
    };

    //Department Drop Down
    self.BindDepartmentDropDown = function () {
        Common.Ajax('GET', '/Payment/GetDepartmentDropDown', {}, 'json', DepartmentGetSuccessHandler);
        function DepartmentGetSuccessHandler(response) {
            ko.mapping.fromJS(response, {}, self.DepartmentDropDown);
        }
    }
    //Division Drop Down
    self.BindDivisionDropDownList = function (item) {
        if (item != undefined && item != "" && item != null && item > 0) {
            Common.Ajax('GET', '/Payment/GetSubDepartmentListByDept', { DepartmentId: item }, 'json', SubDepartmentGetSuccessHandler);
            function SubDepartmentGetSuccessHandler(response) {
                ko.mapping.fromJS(response, {}, self.DivisionDropDownList);
            }
        }
        else {
            self.DivisionDropDownList.removeAll();
        }
    }

    self.BindWorkCodeDropDownList = function (divisionId) {
        if (divisionId != "" && divisionId != undefined) {
            //Common.Ajax('GET', '/Payment/GetWorkCodeListAsDataSource', {WorkDepartmentId: divisionId }, 'json', BindingWorkCodeSuccessResponse);
            Common.Ajax('GET', '/Payment/GetProjectWorkCodeBudgetDetailAsDataSource', { DivisionId: divisionId }, 'json', BindingWorkCodeSuccessResponse);
            function BindingWorkCodeSuccessResponse(response) {
                ko.mapping.fromJS(response.Data, {}, self.WorkCodeDropDown);
            }
        }
        else {
            self.WorkCodeDropDown.removeAll();
        }
    }

    self.ExpenseVoucherMasterVM().DepartmentId.subscribe(function (item) {
        self.BindDivisionDropDownList(item);
        ////Clear All the pre Filled details of Work and Expense grid on change of Department
        self.ExpenseVoucherDetailsVM.removeAll();
        self.ExpenseVoucherDetailsVM.push(new VoucherDetailsPrototype());
        self.ExpenseVoucherWorkDetailsRelationVM.removeAll();
        self.ExpenseVoucherWorkDetailsRelationVM.push(new VoucherWorkCodePrototype());
        self.AccountCodeDropDown.removeAll();
        self.WorkCodeDropDown.removeAll();
    });

    self.ExpenseVoucherMasterVM().SubDepartmentId.subscribe(function (item) {
        if (item != "" && !isNaN(item) && item != null) {
            //var departmentId = self.ExpenseVoucherMasterVM().DepartmentId();
            self.BindWorkCodeDropDownList(item);
            jQuery("#ComboBoxContractBondNo").data("kendoComboBox").dataSource.read();
        }
        ////Clear All the pre Filled details of Work and Expense grid on change of Department
        self.ExpenseVoucherDetailsVM.removeAll();
        self.ExpenseVoucherDetailsVM.push(new VoucherDetailsPrototype());
        self.ExpenseVoucherWorkDetailsRelationVM.removeAll();
        self.ExpenseVoucherWorkDetailsRelationVM.push(new VoucherWorkCodePrototype());
        self.AccountCodeDropDown.removeAll();
        self.WorkCodeDropDown.removeAll();
    });

    self.ExpenseVoucherMasterVM().ProjectOrderTypeId.subscribe(function (item) {
        item = parseInt(item);
        self.ProjectVM().OrderTypeId(item);
        if (item != undefined && item != "" && item != null && item > 0) {
            if (item == 6) {
                self.ProjectVM().ProjectId('');
                self.ProjectVM().ProjectName('');
                jQuery("#ComboBoxContractBondNo").data("kendoComboBox").value('');
                jQuery("#ComboBoxContractBondNo").data("kendoComboBox").enable(false);
            }
            else {
                jQuery("#ComboBoxContractBondNo").data("kendoComboBox").enable(true);
            }
        }
        else {
            self.ProjectVM().OrderTypeId(1);
            self.ProjectVM().ProjectId('');
            self.ProjectVM().ProjectName('');
            jQuery("#ComboBoxContractBondNo").data("kendoComboBox").enable(true);
        }
        self.DisplayProjectOrderType(item);
    });

    self.DisplayProjectOrderType = function (item) {
        if (item != undefined && item != "" && item != null) {
            item = parseInt(item);
            self.ProjectVM().OrderTypeId(item);
            var cbno = "C.B. No. and Date";
            var ordno = "Work Order No and Date";
            var ordname = "Project Work Name";
            if (item == 1) {
                cbno = "C.B. No. and Date";
                ordno = "C.B. No. and Date";
                ordname = "Project Work Name";
                self.IsContractBond(true);
            }
            else if (item == 2) {
                cbno = "Work Order No and Date";
                ordno = "Work Order No and Date";
                ordname = "Work Order Name";
                self.IsContractBond(true);
            }
            else if (item == 3) {
                cbno = "Supply Order No and Date";
                ordno = "Supply Order No and Date";
                ordname = "Supply Order Name";
                self.IsContractBond(true);
            }
            else if (item == 4) {
                cbno = "EOI Order No and Date";
                ordno = "EOI Order No and Date";
                ordname = "EOI Order Name";
                self.IsContractBond(true);
            }
            else if (item == 5) {
                cbno = "MOU Order No and Date";
                ordno = "MOU Order No and Date";
                ordname = "MOU Order Name";
                self.IsContractBond(true);
            }
            else if (item == 6) {
                cbno = "Order No and Date";
                ordno = "Order No and Date";
                ordname = "Order Name";
                self.IsContractBond(false);
            }
            $('.lbl-contractor-bond').html(cbno);
            //$('.lbl-project-order-no').html(ordno);
            $('.lbl-project-order-name').html(ordname);
        }
        else {
            $('.lbl-contractor-bond').html("C.B. No. and Date");
            $('.lbl-project-order-no').html("Work Order No and Date");
            $('.lbl-project-order-name').html("Work Order Name");
            self.IsContractBond(true);
        }

        if (self.ActivePage() == "ADDVOUCHER") {
            jQuery("#ComboBoxContractBondNo").data("kendoComboBox").dataSource.read();
        }

    }

    self.BindDeductionDropDown = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/Payment/GetDeductionTypeListAsDataSource',
            success: function (response) {
                ko.mapping.fromJS(response.Data, {}, self.DeductionDropdown);
            }
        });
    }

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
            "placeholder": "--Select Bond--"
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
            ko.mapping.fromJS(e.sender.dataSource._data.find(d => d.ProjectId == e.sender._cascadedValue), {}, self.ProjectVM);

            //jQuery("#PartyNameList").data("kendoComboBox").value('');
            self.ExpenseVoucherMasterVM().ContractorVendorCode(self.ProjectVM().PartyId());
            self.ExpenseVoucherMasterVM().PartyId(self.ProjectVM().PartyId());
            //jQuery("#PartyNameList").data("kendoComboBox").dataSource.read();

            //Common.Ajax('GET', '/Payment/GetExpensePartyDetailsAsDataSource', { PartyId: self.ProjectVM().PartyId() }, 'json', PartyDetailSuccessResponse);
            //function PartyDetailSuccessResponse(response) {
            //    ko.mapping.fromJS(response.Data[0], {}, self.VendorDetail);
            //}

            self.BindWorkCodeBudgetBalance(self.ProjectVM().WorkCodeId());
            self.BindAccountCodeDropDown(self.ProjectVM().WorkCodeId());
        }
        else {
            self.ProjectVM(new ProjectPrototype());
            self.VendorDetail(new PartyPrototype());

            self.ExpenseVoucherWorkDetailsRelationVM.removeAll();
            self.ExpenseVoucherWorkDetailsRelationVM.push(new VoucherWorkCodePrototype());
            self.AccountCodeDropDown.removeAll();

            self.ExpenseVoucherMasterVM().ContractorVendorCode('');
            self.ExpenseVoucherMasterVM().PartyId('');
            jQuery("#PartyNameList").data("kendoComboBox").value('');
            jQuery("#PartyNameList").data("kendoComboBox").dataSource.read();
        }
        
    }
    
    self.BindPartyComboBox = function () {
        jQuery("#PartyNameList").kendoComboBox({
            "change": self.PartyNameChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetPartyDetailsForExpenseVoucherAsDataSource", "data": self.FilterVendorId } },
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

    self.FilterVendorId = function () {
        var pid = $('#vendorComboId').val();
        pid = (pid == "" || pid == undefined) ? 0 : pid
        return { PartyId: pid }
    }

    self.FilterVoucherCode = function () {
        return { PartyId: expense.ExpenseVoucherMasterVM().PartyId() };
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
            jQuery("#PartyNameList").data("kendoComboBox").dataSource.read();
        }
    }

    self.IsWorkCode.subscribe(function (data) {
        if (data == "2") {
            self.WorkCodeDropDown.removeAll();
            self.ExpenseVoucherWorkDetailsRelationVM.removeAll();
            self.ExpenseVoucherWorkDetailsRelationVM.push(new VoucherWorkCodePrototype());
            //bind account head by workcode id
            self.BindAccountCodeDropDown("0");
        }
        else {
            if (self.ExpenseVoucherMasterVM().SubDepartmentId() != undefined && self.ExpenseVoucherMasterVM().SubDepartmentId() != "") {
                if (self.ExpenseVoucherMasterVM().ProjectOrderTypeId() != "6") {
                    self.BindWorkCodeBudgetBalance(self.ProjectVM().WorkCodeId());
                }
                else {
                    var _divisionId = self.ExpenseVoucherMasterVM().SubDepartmentId();
                    self.BindWorkCodeDropDownList(_divisionId);
                }
            }
            else {
                 self.AccountCodeDropDown.removeAll();
            }
        }
    })

    self.IsRefund.subscribe(function (reftype) {
        if (reftype == "YES") {
            $('#RefundType').data("kendoComboBox").enable(true);
            $("#RefundVM_ReferenceId").prop("disabled", false);
            $("#RefundVM_RefundAmount").prop("disabled", false);
        }
        else {
            $('#RefundType').data("kendoComboBox").value('');
            $('#RefundType').data("kendoComboBox").enable(false);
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

    self.WorkCodeChangeEvent = function (obj, event) {
        obj.WorkCode.subscribe(function (item) {
            if (item != undefined && item != "") {
                // bind budget and balance by workcode id
                Common.Ajax('GET', '/Payment/GetWorkCodeBudgetBalance', { workcodeId: item }, 'json', WorkCodeBudgetBalanceSuccessResponse);
                function WorkCodeBudgetBalanceSuccessResponse(response) {
                    ko.mapping.fromJS(response.WorkCodeId, {}, obj.WorkCodeId);
                    ko.mapping.fromJS(response.WorkCodeDescription, {}, obj.WorkCodeDescription);
                    ko.mapping.fromJS(response.WorkAccountCode, {}, obj.AccountCode);
                    ko.mapping.fromJS(response.WorkCodeBudget, {}, obj.WorkCodeBudget);
                    ko.mapping.fromJS(response.WorkCodeBudgetBalance, {}, obj.Balance);
                    ko.mapping.fromJS(response.ExpenseAmount, {}, obj.ExpenseAmount);
                }

                //bind account head by workcode id
                self.BindAccountCodeDropDown(item);
            }
            else {
                self.ExpenseVoucherWorkDetailsRelationVM.removeAll();
                self.ExpenseVoucherWorkDetailsRelationVM.push(new VoucherWorkCodePrototype());
                self.AccountCodeDropDown.removeAll();
            }
        });
    }

    self.BindWorkCodeBudgetBalance = function (workcodeId) {
        if (workcodeId != undefined && workcodeId != "") {
            var _divisionId = self.ProjectVM().DivisionId();
            Common.Ajax('GET', '/Payment/GetProjectWorkCodeBudgetDetailAsDataSource', { DivisionId: _divisionId, Workcode: workcodeId }, 'json', WorkCodeBudgetBalanceSuccessResponse);
            function WorkCodeBudgetBalanceSuccessResponse(response) {
                ko.mapping.fromJS(response.Data, {}, self.ExpenseVoucherWorkDetailsRelationVM);
            }
        }
        else {
            self.ExpenseVoucherWorkDetailsRelationVM.removeAll();
            self.ExpenseVoucherWorkDetailsRelationVM.push(new VoucherWorkCodePrototype());
        }
    }

    self.BindAccountCodeDropDown = function (workcodeId) {
        if (workcodeId != undefined && workcodeId != "") {
            Common.Ajax('GET', '/Payment/GetAccountCodeDropDown', { WorkCodeId: workcodeId }, 'json', BindingAccountCodeSuccessResponse);
            function BindingAccountCodeSuccessResponse(response) {
                if (response != null) {
                    self.AccountCodeDropDown.removeAll();
                    ko.mapping.fromJS(response, {}, self.AccountCodeDropDown);

                    if (self.ExpenseVoucherDetailsVM().length == 0) {
                        self.ExpenseVoucherDetailsVM.push(new VoucherDetailsPrototype());
                    }
                }
            }
        }
        else {
            self.AccountCodeDropDown.removeAll();
        }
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
        self.ExpenseVoucherDetailsVM.push(new VoucherDetailsPrototype());
    }

    //get voucher detail by voucher code for view and approval
    self.GetExpenseVoucherDetailByVoucherCode = function (VoucherID) {
        Common.Ajax('GET', '/Payment/GetExpenseVoucherDetailByVoucherCode', { VoucherCode: VoucherID }, 'json', self.GetVoucherDetailSuccessResponse);
    }

    self.GetVoucherDetailSuccessResponse = function (response) {
        ko.mapping.fromJS(response.TDSVM, {}, self.TDSVM);

        if (response.ExpenseVoucherMasterVM != null) {

            expense.IsApprover(true);

            ko.mapping.fromJS(response, {
                ExpenseVoucherMasterVM: self.ExpenseVoucherMasterVM,
                ExpenseVoucherDetailsVM: self.ExpenseVoucherDetailsVM,
                ExpenseVoucherWorkDetailsRelationVM: self.ExpenseVoucherWorkDetailsRelationVM
            }, self);

            ko.mapping.fromJS(response.VendorDetail, {}, self.VendorDetail);
            ko.mapping.fromJS(response.ContractBondVM, {}, self.ProjectVM);
            self.DisplayProjectOrderType(response.ContractBondVM.OrderTypeId);
            //deduction
            ko.mapping.fromJS(response.ExpenseDeductionVM, {}, self.ExpenseDeductionVM);
            if (self.ExpenseDeductionVM().length == 0) {
                self.ExpenseDeductionVM.removeAll();
            }

            //self.ExpenseVoucherMasterVM().SubDepartmentId(response.ExpenseVoucherMasterVM.SubDepartmentId);

            //self.VoucherCode(expense.ExpenseVoucherMasterVM().VoucherCode());

            if (self.ExpenseVoucherMasterVM().TaxApplicableType() == "IGST") {
                expense.CheckTaxType(2);
            }
            else if (self.TaxApplicableType() == "SGST") {
                expense.CheckTaxType(1);
            }
            // WorkCode/WithoutWorkCode
            if (self.ExpenseVoucherMasterVM().IsWorkCode() == true) {
                expense.IsWorkCode(1);
            }
            else { expense.IsWorkCode(2); }

        }
        else {
            expense.ExpenseVoucherMasterVM().VoucherNumber(expense.ExpenseVoucherMasterVM().VoucherNumber());
            self.ExpenseVoucherDetailsVM.removeAll();
            self.ExpenseVoucherDetailsVM.push(new VoucherDetailsPrototype());
            self.ExpenseVoucherWorkDetailsRelationVM.removeAll();
            self.ExpenseVoucherWorkDetailsRelationVM.push(new VoucherWorkCodePrototype());
            self.ExpenseDeductionVM.removeAll();
            self.ExpenseDeductionVM.push(new DeductionPrototype());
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
                var ddl = expense.DeductionDropdown().find(f => f.DeductionId() == item);
                $.each(self.ExpenseDeductionVM(), function (index, val) {
                    var Codeval = 0;
                    if (isNaN(val.DeductionMasterId)) {
                        Codeval = val.DeductionMasterId();
                        var edvm = self.ExpenseDeductionVM().find(a => a.DeductionMasterId() == item);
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
                        self.ExpenseDeductionVM.remove(val);
                        return false;
                    }
                });
            }

        });
    }

    self.ClearInputFields = function () {
        self.ExpenseVoucherMasterVM(new VoucherMasterPrototype());
        self.VendorDetail(new PartyPrototype());

        self.ExpenseVoucherDetailsVM.removeAll();
        self.ExpenseVoucherDetailsVM.push(new VoucherDetailsPrototype());

        self.ExpenseVoucherWorkDetailsRelationVM.removeAll();
        self.ExpenseVoucherWorkDetailsRelationVM.push(new VoucherWorkCodePrototype());

        self.ExpenseDeductionVM.removeAll();
        self.ExpenseDeductionVM.push(new DeductionPrototype());

        $('#voucherDate').data("kendoDatePicker").value('');
        $('#PartyNameList').data("kendoComboBox").value('');
        $('#PartyNameList1').data("kendoComboBox").value('');
    }

    self.CurrentTargetTDS = function (obj) {
        if (event.currentTarget.id == "txtTDSAmount") {
            if (isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0) {
                obj.Amount(0);
                obj.TDS(0); obj.TDSPercentage(6);
                obj.CGST(0); obj.CGSTPercentage(9);
                obj.SGST(0); obj.SGSTPercentage(9);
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
                        obj.TDS(0); obj.TDSPercentage(0);
                    }
                    else {
                        sTDSPercentage = ((parseFloat(obj.TDS()) / parseFloat(obj.Amount())) * 100);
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
                        sTDS = Math.round((parseFloat(obj.Amount()) * parseFloat(obj.TDSPercentage())) / 100);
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

                if (self.TaxApplicableType() == "IGST") {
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
        _payableAmount = parseFloat(obj.Amount()) + parseFloat(obj.CGST()) + parseFloat(obj.SGST()) - parseFloat(obj.TDS());
        obj.PayableAmount(_payableAmount.toFixed(2));
    }

    self.SaveData = function () {
        if ($("#ExpenseVoucher").validationEngine('validate', { validateNonVisibleFields: false })) {
            var isSave = 0;
            if (self.ExpenseVoucherDetailsVM().length > 0) {
                //self.ExpenseVoucherWorkDetailsRelationVM.push.apply(self.ExpenseVoucherWorkDetailsRelationVM, self.RemovedExpenseVoucherWorkDetailsRelationVM());
                var url = '/Payment/CreateExpenseVoucherII';
                if (self.ExpenseVoucherMasterVM().VoucherCode() != undefined && self.ExpenseVoucherMasterVM().VoucherCode() != null && self.ExpenseVoucherMasterVM().VoucherCode() != "") {

                    if (new Date((self.ExpenseVoucherMasterVM().VoucherDate())) == 'Invalid Date' && self.ExpenseVoucherMasterVM().VoucherDate() != null) {
                        self.ExpenseVoucherMasterVM().VoucherDate(new Date(parseInt(self.ExpenseVoucherMasterVM().VoucherDate().replace(/(^.*\()|([+-].*$)/g, ''))));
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

                var amount = 0;
                var _Payableamount = 0;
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
                })

                //NetPayableamount = self.ExpenseDetailTotalAmount();
                _Payableamount = self.ExpenseDetailGrossValue();
                if (self.IsWorkCode() == "1") {
                    var WCBudgetBalance = 0;
                    WCBudgetBalance = expense.ExpenseVoucherWorkDetailsRelationVM()[0].Balance();

                    if (parseFloat(WCBudgetBalance) < parseFloat(_Payableamount)) {
                        Common.DisplayError("Gross Amount shouldn't greater than Balance Amount.");
                        isValidate = 0;
                        return false;
                    }
                    expense.ExpenseVoucherWorkDetailsRelationVM()[0].ExpenseAmount(expense.ExpenseVoucherMasterVM().NetPayable());
                }

                if (isValidate == 1) {
                    self.ExpenseVoucherMasterVM().IsActive(true);

                    self.ExpenseVoucherMasterVM().IsApproved(parseInt(sent_for_approval));

                    if (expense.IsWorkCode() == "2") {
                        self.ExpenseVoucherMasterVM().IsWorkCode(false);
                        self.ExpenseVoucherWorkDetailsRelationVM(null);
                        self.RefundVM().Description(self.ExpenseVoucherMasterVM().Description());
                    }
                    else {
                        self.ExpenseVoucherMasterVM().IsWorkCode(true);
                    }


                    //civil-93, salary-80,land-82,cash-85, labour?
                    var dept = self.ExpenseVoucherMasterVM().DepartmentId();
                    var voucherTypeId = dept == 93 ? 1 : (dept == 80 ? 2 : (dept == 82 ? 3 : (dept == 85 ? 5 : 1)));
                    self.ExpenseVoucherMasterVM().VoucherTypeId(voucherTypeId);
                    var dataToPost = ko.toJSON({
                        ExpenseVoucherMasterVM: self.ExpenseVoucherMasterVM,
                        ExpenseVoucherDetailsVM: self.ExpenseVoucherDetailsVM,
                        ExpenseVoucherWorkDetailsRelationVM: self.ExpenseVoucherWorkDetailsRelationVM,
                        ExpenseDeductionVM: self.ExpenseDeductionVM,
                        ContractBondVM: self.ProjectVM,
                        RefundVoucherVM: self.RefundVM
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
        }
    }

    self.DeleteExpense = function (expense) {
        self.ExpenseVoucherDetailsVM.remove(expense);
    }

    self.CancelData = function (expense) {
        window.location.href = "/Payment/ManageExpenseVoucher";
    }

    self.Approved = function () {
        var _grossAmount = self.ExpenseVoucherMasterVM().GrossAmount();
        var flag = true;

        if (self.ExpenseVoucherWorkDetailsRelationVM().length > 0) {
            var wc = self.ExpenseVoucherWorkDetailsRelationVM()[0];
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
            self.ExpenseVoucherMasterVM().IsApproved(parseInt(approved));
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
            var url = '/Payment/SaveExpenseVoucherStatusAction';
            //self.ExpenseVoucherMasterVM().Remarks($("#txtRemark").val().toString());
            if (self.ExpenseVoucherMasterVM().VoucherCode() != undefined && self.ExpenseVoucherMasterVM().VoucherCode() != null && self.ExpenseVoucherMasterVM().VoucherCode() != "") {
                if (new Date((self.ExpenseVoucherMasterVM().VoucherDate())) == 'Invalid Date' && self.ExpenseVoucherMasterVM().VoucherDate() != null) {
                    self.ExpenseVoucherMasterVM().VoucherDate(new Date(parseInt(self.ExpenseVoucherMasterVM().VoucherDate().replace(/(^.*\()|([+-].*$)/g, ''))));
                }
                if (new Date((self.ExpenseVoucherMasterVM().CreatedOn())) == 'Invalid Date' && self.ExpenseVoucherMasterVM().CreatedOn() != null) {
                    self.ExpenseVoucherMasterVM().CreatedOn(new Date(parseInt(self.ExpenseVoucherMasterVM().CreatedOn().replace(/(^.*\()|([+-].*$)/g, ''))));
                }
            }

            var amount = 0;
            var NetPayableamount = 0;

            $.each(self.ExpenseVoucherDetailsVM(), function (index, val) {
                amount = parseInt(amount) + parseInt(val.Amount());
            })
            self.ExpenseVoucherMasterVM().Amount(amount);
            self.ExpenseVoucherMasterVM().IsActive(true);

            var dataToPost = ko.toJSON({
                ExpenseVoucherMasterVM: self.ExpenseVoucherMasterVM,
                ExpenseVoucherDetailsVM: self.ExpenseVoucherDetailsVM,
                ExpenseVoucherWorkDetailsRelationVM: self.ExpenseVoucherWorkDetailsRelationVM,
                ExpenseDeductionVM: self.ExpenseDeductionVM,
                ContractBondVM: self.ProjectVM
            });

            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', ExpenseVoucherActionResponse);
            var ApprovedReject = self.ExpenseVoucherMasterVM().IsApproved();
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

    self.AddDeduction = function (item) {
        if (item != undefined && self.ExpenseDeductionVM().length > 0) {
            if (item.DeductionMasterId() != undefined && item.Reason() != undefined && item.DeductionAmount() != 0 && item.DeductionAmount() > 0 && item.DeductionAmount() != undefined) {
                var data = { DeductionMasterId: null, DeductionAmount: "0", Reason: "", DeductionId: 0 };
                self.ExpenseDeductionVM.push(new DeductionPrototype(data));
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