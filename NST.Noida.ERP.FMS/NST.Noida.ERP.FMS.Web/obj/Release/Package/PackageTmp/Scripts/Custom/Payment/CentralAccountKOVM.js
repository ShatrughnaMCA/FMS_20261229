var VoucherMasterPrototype = function () {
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

    self.ProjectType = ko.observable("OT");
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
    self.SubDepartmentId = ko.observable(); //added on 2nd feb 2021
    self.TDSTotal = ko.observable();
    self.OtherDeductionTotal = ko.observable();
    self.VoucherTypeId = ko.observable(1);
    self.ProjectOrderTypeId = ko.observable(6);
    self.FYCode = ko.observable();
    self.DivisionRegisterNo = ko.observable();
    self.CentralAccountRegisterNo = ko.observable();

    self.GrossAmount = ko.observable();
    self.TotalGST = ko.observable();

    self.SanctionOfficer = ko.observable("FAO");
    self.DivisionCode = ko.observable();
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

var DeductionPrototype = function (data) {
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

    self.DivisionDropDownList = ko.observableArray([]);
    self.WorkCodeDropDownList = ko.observableArray([]);
    self.AccountCodeDropDownList = ko.observableArray([]);
    self.TDSDropDownList = ko.observableArray([]);
    self.DeductionDropDownList = ko.observableArray([]);

    self.IsRefund = ko.observable("YES");
    self.WorkCodeRadioButton = ko.observable("1"); // WorkCode/WithoutWorkCode
    self.ActivePage = ko.observable("ADDVOUCHER");

    self.ExpenseDetailTotalAmount = ko.observable();
    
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
            
            self.GetExpenseVoucherDetailByVoucherCode(vcode);
        }
        else {
            self.ActivePage("ADDVOUCHER");
            
            self.BindCurrentFinancialYear();
            self.BindDivisionComboBox();
            self.BindSanctionOfficerDropDownList();
            self.BindPartyComboBox();
            self.BindTDSDropDownList();
            self.BindDeductionDropDownList();
            self.BindRefundTypeDropDownList();
        }
        //self.HideShowGridColumns();
        self.VoucherMasterVM().TaxApplicableType("SGST");
    }

    self.BindCurrentFinancialYear = function () {
        $.get("/Common/GetFinanialYearListAsDataSource", function (data, status) {
            var currentFY = data.Data.find(x => x.IsCurrentFinancialYear == true).FYYearCode;
            var fyIndex = data.Data.findIndex(x => x.IsCurrentFinancialYear == true);
            self.VoucherMasterVM().FYCode(currentFY);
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

    self.BindDivisionComboBox = function () {
        jQuery("#DivisionComboBox").kendoComboBox({
            "change": self.DivisionComboBoxChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetDivisionListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Division",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "DivisionId",
            "placeholder": "--select--"
        });
    };
    self.DivisionComboBoxChangeEvent = function (e) {
        if (e.sender._old != "" && e.sender._old != undefined) {
            var wc = e.sender.dataSource.data().find(f => f.DivisionId == e.sender._old);
            self.VoucherMasterVM().DepartmentId(wc.DepartmentId);
            self.VoucherMasterVM().DivisionCode(wc.DivisionCode);
            self.BindWorkCodeDropDownList(e.sender._old);
        }
        else {
            self.VoucherMasterVM().DepartmentId('');
            self.VoucherMasterVM().DivisionCode('');
            self.WorkCodeDropDownList.removeAll();
        }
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
        self.ProjectVM().BondNo(ordcode);
    });

    self.BindWorkCodeDropDownList = function (divisionId) {
        if (divisionId != "" && divisionId != undefined) {
            Common.Ajax('GET', '/Payment/GetProjectWorkCodeBudgetDetailAsDataSource', { DivisionId: divisionId }, 'json', BindingWorkCodeSuccessResponse);
            function BindingWorkCodeSuccessResponse(response) {
                ko.mapping.fromJS(response.Data, {}, self.WorkCodeDropDownList);
            }
        }
        else {
            self.WorkCodeDropDownList.removeAll();
        }
    }
    

    self.VoucherMasterVM().SubDepartmentId.subscribe(function (item) {
        if (item != "" && !isNaN(item) && item != null) {
            ////var departmentId = self.VoucherMasterVM().DepartmentId();
            //self.BindWorkCodeDropDownList(item);
        }
        ////Clear All the pre Filled details of Work and Expense grid on change of Department
        self.VoucherDetailsList.removeAll();
        self.VoucherDetailsList.push(new VoucherDetailsPrototype());
        self.VoucherWorkCodeList.removeAll();
        self.VoucherWorkCodeList.push(new VoucherWorkCodePrototype());
        self.AccountCodeDropDownList.removeAll();
        self.WorkCodeDropDownList.removeAll();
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

    self.BindPartyComboBox = function () {
        jQuery("#PartyComboBox").kendoComboBox({
            "change": self.PartyNameChangeEvent,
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

    self.PartyNameChangeEvent = function (e, vm) {
        var _bondNo = self.ProjectVM().BondNo();
        var _pvmDescription = self.ProjectVM().Description();
        if (self.VoucherMasterVM().ContractorVendorCode() != "" && self.VoucherMasterVM().ContractorVendorCode() != undefined) {
            ko.mapping.fromJS(e.sender.dataSource._data.find(d => d.PartyId == e.sender._cascadedValue), {}, self.ProjectVM);
            _vvm.VoucherMasterVM().PartyId(e.sender._cascadedValue);
            self.ProjectVM().BondNo(_bondNo);
            self.ProjectVM().Description(_pvmDescription);
        }
        else {
            self.ProjectVM(new ProjectPrototype());
            self.ProjectVM().BondNo(_bondNo);
            self.ProjectVM().Description(_pvmDescription);
            self.VoucherMasterVM().PartyId('');
            self.VoucherMasterVM().ContractorVendorCode('');
            jQuery("#PartyComboBox").data("kendoComboBox").dataSource.read();
        }
    }

    self.WorkCodeRadioButton.subscribe(function (data) {
        if (data == "2") {
            self.BindAccountCodeDropDownList("0");
        }
        else {
            self.AccountCodeDropDownList.removeAll();
            var wc = self.VoucherWorkCodeList()[0];
            if (wc != undefined && wc.WorkCode() != undefined && wc.WorkCode() != '') {
                self.BindAccountCodeDropDownList(wc.WorkCode());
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
                    ko.mapping.fromJS(response.LedgerId, {}, obj.AccountCode);
                    ko.mapping.fromJS(response.WorkCodeBudget, {}, obj.WorkCodeBudget);
                    ko.mapping.fromJS(response.WorkCodeBudgetBalance, {}, obj.Balance);
                    ko.mapping.fromJS(response.ExpenseAmount, {}, obj.ExpenseAmount);
                }

                //bind account head by workcode id
                self.BindAccountCodeDropDownList(item);
            }
            else {
                self.VoucherWorkCodeList.removeAll();
                self.VoucherWorkCodeList.push(new VoucherWorkCodePrototype());
                self.AccountCodeDropDownList.removeAll();
            }
        });
    }

    self.BindWorkCodeBudgetBalance = function (workcodeId) {
        if (workcodeId != undefined && workcodeId != "") {
            var _divisionId = self.ProjectVM().DivisionId();
            Common.Ajax('GET', '/Payment/GetProjectWorkCodeBudgetDetailAsDataSource', { DivisionId: _divisionId, Workcode: workcodeId }, 'json', WorkCodeBudgetBalanceSuccessResponse);
            function WorkCodeBudgetBalanceSuccessResponse(response) {
                ko.mapping.fromJS(response.Data, {}, self.VoucherWorkCodeList);
            }
        }
        else {
            self.VoucherWorkCodeList.removeAll();
            self.VoucherWorkCodeList.push(new VoucherWorkCodePrototype());
        }
    }

    self.BindAccountCodeDropDownList = function (workcodeId) {
        if (workcodeId != undefined && workcodeId != "") {
            Common.Ajax('GET', '/Payment/GetAccountCodeDropDown', { WorkCodeId: workcodeId }, 'json', BindingAccountCodeSuccessResponse);
            function BindingAccountCodeSuccessResponse(response) {
                if (response != null) {
                    self.AccountCodeDropDownList.removeAll();
                    ko.mapping.fromJS(response, {}, self.AccountCodeDropDownList);

                    if (self.VoucherDetailsList().length == 0) {
                        self.VoucherDetailsList.push(new VoucherDetailsPrototype());
                    }
                }
            }
        }
        else {
            self.AccountCodeDropDownList.removeAll();
        }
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
    self.TDSChangeEvent = function (obj, value) {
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

    self.VoucherMasterVM().TaxApplicableType.subscribe(function (type) {
        if (type == "IGST") {
            $("#ExpenseGrid").data("kendoGrid").hideColumn(4);
            $("#ExpenseGrid").data("kendoGrid").hideColumn(5);
            $("#ExpenseGrid").data("kendoGrid").showColumn(3);
        }
        else {
            $("#ExpenseGrid").data("kendoGrid").hideColumn(3);
            $("#ExpenseGrid").data("kendoGrid").showColumn(4);
            $("#ExpenseGrid").data("kendoGrid").showColumn(5);
        }
    });

    self.ExpenseDetailTotalAmount = ko.computed(function () {
        var _TaxableAmount = parseFloat(0);
        var _TotalGST = parseFloat(0);
        var _TotalTDS = parseFloat(0);
        var _GrossAmount = parseFloat(0);
        var _TotalDeduction = parseFloat(0);
        var _PayableAmount = parseFloat(0);
        var _ExpList = self.VoucherDetailsList();
        var _DeductionList = self.VoucherDeductionList();
        
        for (var i = 0; i < _ExpList.length; i++) {

            if (!isNaN(_ExpList[i].Amount())) {
                _PayableAmount += parseFloat(_ExpList[i].Amount());
                _TaxableAmount += parseFloat(_ExpList[i].Amount());
            }

            if (_ExpList[i].CGST() != null && _ExpList[i].CGST() != undefined && _ExpList[i].SGST() != null && _ExpList[i].SGST() != undefined) {
                if (_ExpList[i].CGST() != null && _ExpList[i].CGST() != undefined) {
                    if (!isNaN(_ExpList[i].CGST())) {
                        _PayableAmount += parseFloat(_ExpList[i].CGST());
                        _TotalGST += parseFloat(_ExpList[i].CGST());
                    }
                }

                if (_ExpList[i].SGST() != null && _ExpList[i].SGST() != undefined) {
                    if (!isNaN(_ExpList[i].SGST())) {
                        _PayableAmount += parseFloat(_ExpList[i].SGST());
                        _TotalGST += parseFloat(_ExpList[i].SGST());
                    }
                }
            }

            if (_ExpList[i].IGST() != null && _ExpList[i].IGST() != undefined) {
                if (!isNaN(_ExpList[i].IGST())) {
                    _PayableAmount += parseFloat(_ExpList[i].IGST());
                    _TotalGST += parseFloat(_ExpList[i].IGST());
                }
            }

            if (!isNaN(_ExpList[i].TDS())) {
                _PayableAmount -= parseFloat(_ExpList[i].TDS());
                _TotalTDS += parseFloat(_ExpList[i].TDS());
            }
        }
        
        if (_DeductionList != null) {
            for (var i = 0; i < _DeductionList.length; i++) {
                if (!isNaN(_DeductionList[i].DeductionAmount())) {
                    _PayableAmount -= parseFloat(_DeductionList[i].DeductionAmount());
                    _TotalDeduction += parseFloat(_DeductionList[i].DeductionAmount());
                }
            }
        }
        _GrossAmount = _TaxableAmount + _TotalGST;
        _PayableAmount = parseFloat(_PayableAmount).toFixed(2);
        
        self.VoucherMasterVM().GrossAmount(_GrossAmount);
        self.VoucherMasterVM().Amount(_TaxableAmount);
        self.VoucherMasterVM().NetPayable(_PayableAmount);
        self.VoucherMasterVM().TDSTotal(_TotalTDS);
        self.VoucherMasterVM().TotalGST(_TotalGST);
        self.VoucherMasterVM().OtherDeductionTotal(_TotalDeduction);

        return _PayableAmount;
    }, this);

    self.AddNewExpense = function () {
        self.VoucherDetailsList.push(new VoucherDetailsPrototype());
    }

    //get voucher detail by voucher code for view and approval
    self.GetExpenseVoucherDetailByVoucherCode = function (VoucherID) {
        Common.Ajax('GET', '/Payment/GetExpenseVoucherDetailByVoucherCode', { VoucherCode: VoucherID }, 'json', self.GetVoucherDetailSuccessResponse);
    }

    self.GetVoucherDetailSuccessResponse = function (response) {
        ko.mapping.fromJS(response.TDSVM, {}, self.TDSDropDownList);

        if (response.VoucherMasterVM != null) {
            ko.mapping.fromJS(response, {
                ExpenseVoucherMasterVM: self.VoucherMasterVM,
                ExpenseVoucherDetailsVM: self.VoucherDetailsList,
                ExpenseVoucherWorkDetailsRelationVM: self.VoucherWorkCodeList
            }, self);

            ko.mapping.fromJS(response.VendorDetail, {}, self.VendorDetail);
            ko.mapping.fromJS(response.ContractBondVM, {}, self.ProjectVM);
            self.DisplayProjectOrderType(response.ContractBondVM.OrderTypeId);
            //deduction
            ko.mapping.fromJS(response.ExpenseDeductionVM, {}, self.VoucherDeductionList);
            if (self.VoucherDeductionList().length == 0) {
                self.VoucherDeductionList.removeAll();
            }

            //self.VoucherMasterVM().SubDepartmentId(response.VoucherMasterVM.SubDepartmentId);

            //self.VoucherCode(_vvm.VoucherMasterVM().VoucherCode());

            //if (self.VoucherMasterVM().TaxApplicableType() == "IGST") {
            //    _vvm.CheckTaxType(2);
            //}
            //else if (self.TaxApplicableType() == "SGST") {
            //    _vvm.CheckTaxType(1);
            //}
            // WorkCode/WithoutWorkCode
            if (self.VoucherMasterVM().IsWorkCode() == true) {
                _vvm.IsWorkCode(1);
            }
            else { _vvm.IsWorkCode(2); }

        }
        else {
            _vvm.VoucherMasterVM().VoucherNumber(_vvm.VoucherMasterVM().VoucherNumber());
            self.VoucherDetailsList.removeAll();
            self.VoucherDetailsList.push(new VoucherDetailsPrototype());
            self.VoucherWorkCodeList.removeAll();
            self.VoucherWorkCodeList.push(new VoucherWorkCodePrototype());
            self.VoucherDeductionList.removeAll();
            self.VoucherDeductionList.push(new DeductionPrototype());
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

    self.DeductionTypeChangeEvent = function (obj, event) {
        obj.DeductionMasterId.subscribe(function (item) {
            if (item != "" && item != undefined && item != null) {
                var count = 0;
                var ddl = _vvm.DeductionDropDownList().find(f => f.DeductionId() == item);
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

    self.AddDeduction = function (item) {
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

    self.RemoveDeduction = function () {
        self.VoucherDeductionList.remove(this);
    };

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
                //self.VoucherMasterVM().TaxApplicableType();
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
        _payableAmount = parseFloat(obj.Amount()) + parseFloat(obj.CGST()) + parseFloat(obj.SGST()) - parseFloat(obj.TDS());
        obj.PayableAmount(_payableAmount.toFixed(2));
    }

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

                    var amount = 0; var NetPayableamount = 0;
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
                        val.GrossAmount(parseInt(val.Amount()) + parseInt(cgstv) + parseInt(sgstv) + parseInt(igstv));
                    }
                })

                //NetPayableamount = self.ExpenseDetailTotalAmount();
                _GrossAmount = self.VoucherMasterVM().GrossAmount();
                if (self.WorkCodeRadioButton() == "1") {
                    var WCBudgetBalance = 0;
                    WCBudgetBalance = _vvm.VoucherWorkCodeList()[0].Balance();

                    if (parseFloat(WCBudgetBalance) < parseFloat(_GrossAmount)) {
                        Common.DisplayError("Gross Amount shouldn't greater than Balance Amount.");
                        isValidate = 0;
                        return false;
                    }
                    _vvm.VoucherWorkCodeList()[0].ExpenseAmount(_vvm.VoucherMasterVM().NetPayable());
                }

                if (isValidate == 1) {
                    self.VoucherMasterVM().IsActive(true);

                    self.VoucherMasterVM().IsApproved(2); // 2:sent_for_approval

                    if (_vvm.WorkCodeRadioButton() == "2") {
                        self.VoucherMasterVM().IsWorkCode(false);
                        //self.VoucherWorkCodeList(null);
                        self.RefundVM().Description(self.VoucherMasterVM().Description());
                    }
                    else {
                        self.VoucherMasterVM().IsWorkCode(true);
                    }

                    self.ProjectVM().OrderTypeId(6);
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
            //window.location.reload(true);
        }
        else {
            alertify.error("Network Error, try again later");
        }
    }

    self.DeleteExpense = function (expense) {
        self.VoucherDetailsList.remove(expense);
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
                if (response.VoucherMasterVM != null) {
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

    self.ClearInputFields = function () {
        self.VoucherMasterVM(new VoucherMasterPrototype());
        
        self.VoucherDetailsList.removeAll();
        self.VoucherDetailsList.push(new VoucherDetailsPrototype());

        self.VoucherWorkCodeList.removeAll();
        self.VoucherWorkCodeList.push(new VoucherWorkCodePrototype());

        self.VoucherDeductionList.removeAll();
        self.VoucherDeductionList.push(new DeductionPrototype());

        $('#InvoiceDate').data("kendoDatePicker").value('');
        $('#PartyComboBox').data("kendoComboBox").value('');
    }
}