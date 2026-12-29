var ExpenseVoucherMaster = function (data) {
    var self = this;
    self.VoucherCode = ko.observable();
    self.VoucherNumber = ko.observable();
    self.VoucherDate = ko.observable();
    self.DepartmentId = ko.observable(0);
    self.Department = ko.observable();
    self.SubDepartment = ko.observable();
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
    self.FYCode = ko.observable("2021-22");
    self.DivisionRegisterNo = ko.observable();
    self.CentralAccountRegisterNo = ko.observable();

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
    self.PartyWithCode = ko.observable();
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
    self.BondNo = ko.observable();
    self.PayAmount = ko.observable();
    self.Description = ko.observable();

    self.ProjectId = ko.observable();
    self.ProjectName = ko.observable();
    self.ContractBondNo = ko.observable();
    self.ContractorCode = ko.observable();
}

var ExpenseVoucher = function (data) {
    var self = this;
    self.ExpenseVoucherTypeId = ko.observable(1);// General,Land,Salary,Cash; either for single or multiple workcode
    self.IsWorkCode = ko.observable("1"); 
    self.VoucherTypeId = ko.observable("1"); 
    self.ProjectOrderTypeId = ko.observable("");
    self.TaxTypeId = ko.observable("1");
    self.TaxApplicableType = ko.observable();
    self.VoucherCode = ko.observable();

    self.IsMultipleParty = ko.observable(false);
    self.IsMultipleWorkCode = ko.observable(false);
    self.IsWorkCodeDeletable = ko.observable(false);
    
    self.ExpenseVoucherMasterVM = ko.observable(new ExpenseVoucherMaster());
    self.ProjectVM = ko.observable(new ProjectDetailVVM());
    self.VendorDetail = ko.observable(new VendorDetails());
    self.WorkCodeVM = ko.observable(new WorkCodeDetails());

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

    self.TransactionVM = ko.observableArray([]);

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

    self.InitializeBasicData = function () {
        self.BindFinancialYearDropDown();
        self.BindDropDownExVoucherMaster();
    }
    self.BindFinancialYearDropDown = function () {
        jQuery("#FinancialYearDropDown").kendoDropDownList({
            "change": self.ReadExpenseVoucherDropDown,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetFinancialYearListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "FinancialYearCode",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "FinancialYearCode",
            "optionLabel": "--select--"
        });
    };

    self.FilterFinancialYearCode = function () {
        return ko.toJS(self.ExpenseVoucherMasterVM());
    }

    self.ReadExpenseVoucherDropDown = function (e) {
        jQuery("#DropDownExVoucherMaster").data("kendoDropDownList").dataSource.read();
    }

    self.BindDropDownExVoucherMaster = function () {
        jQuery("#DropDownExVoucherMaster").kendoDropDownList({
            //"select": self.ExpenseVoucherSelectEvent,
            "change": self.ExpenseVoucherChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetDropDownExpenseVoucherAsDataSource", "data": self.FilterFinancialYearCode } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true,
                "filter": [], "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "VoucherNumber",
            "filter": "contains",
            "dataValueField": "VoucherCode",
            "optionLabel": "---select voucher---"
        });
    }
    self.ExpenseVoucherChangeEvent = function (e) {
        if (e != undefined && e != null) {
            if (e.sender._cascadedValue != undefined && e.sender._cascadedValue != "") {
                self.GetExpenseVoucherDetail(e.sender._cascadedValue);
            }
        }

    }

    self.GetExpenseVoucherDetail = function (vcode) {
        Common.Ajax('GET', '/Payment/GetExpenseVoucherDataForVoucherPrint', { VoucherCode: vcode }, 'json', ExpenseVoucherDataSuccessHandler);
        function ExpenseVoucherDataSuccessHandler(response) {
            ko.mapping.fromJS(response.ExpenseVoucherMasterVM, {}, self.ExpenseVoucherMasterVM);
            //ko.mapping.fromJS(response.ExpenseVoucherDetailsVM, {}, self.ExpenseVoucherDetailsVM);
            //ko.mapping.fromJS(response.ExpenseVoucherWorkDetailsRelationVM, {}, self.ExpenseVoucherWorkDetailsRelationVM);
            ko.mapping.fromJS(response.ExVoucherWorkCodeVM, {}, self.ExVoucherWorkCodeVM);
            //ko.mapping.fromJS(response.WorkCodeDetailVM, {}, self.WorkCodeVM);
            //ko.mapping.fromJS(response.ExpenseDeductionVM, {}, self.ExpenseDeductionVM);
            ko.mapping.fromJS(response.ContractorVM, {}, self.ContractorVM);
            //ko.mapping.fromJS(response.PartyMasterVM, {}, self.VendorDetail);
            //ko.mapping.fromJS(response.ProjectOrderVM, {}, self.ProjectVM);
            ko.mapping.fromJS(response.TransactionList, {}, self.TransactionVM);
            if (response.ExVoucherWorkCodeVM.length > 0) {
                self.IsWorkCode("1");
                self.IsMultipleWorkCode(true);
            }
            else {
                self.IsWorkCode("2");
            }

            //if (response.ExpenseVoucherMasterVM.VoucherTypeId == 4) {
            //    self.IsWorkCode("3");
            //    self.IsMultipleWorkCode(true);
            //}
            //if (response.ExpenseVoucherMasterVM.VoucherTypeId == 2 || response.ExpenseVoucherMasterVM.VoucherTypeId == 3) {
            //    self.IsMultipleParty(true);
            //}

            //if (response.ExpenseVoucherMasterVM.ProjectOrderTypeId != 1) {
            //    self.ProjectVM().ContractBondNo(response.ProjectOrderVM.BondNo);
            //}

            //self.DisplayDataByVoucherTypeId(response.ExpenseVoucherMasterVM.VoucherTypeId);
            //var ordertypeid = (response.ExpenseVoucherMasterVM.ProjectOrderTypeId == null || response.ExpenseVoucherMasterVM.ProjectOrderTypeId == "") ? "" : response.ExpenseVoucherMasterVM.ProjectOrderTypeId;
            //self.DisplayProjectOrderTypeById(ordertypeid);
            
            //$('#DDLVoucherType').data("kendoDropDownList").enable(false);
            //$('#ddlProjectOrderType').data("kendoDropDownList").enable(false);

            //self.ExpenseVoucherMasterVM().IsApproved(2);
        }
    }

    self.DisplayDataByVoucherTypeId = function (item) {
        //alert(item);
        self.ExpenseVoucherTypeId(item);
        if (item == 2 || item == 3) {
            self.IsMultipleParty(true);
            $("#PartyGrid").data("kendoGrid").showColumn(5);
            self.IsMultipleWorkCode(false);
            $("#WorkCodeDetailGrid").data("kendoGrid").hideColumn(2);
        }
        else if (item == 4) {
            self.IsMultipleParty(false);
            $("#PartyGrid").data("kendoGrid").hideColumn(5);
            self.IsMultipleWorkCode(true);
            $("#WorkCodeDetailGrid").data("kendoGrid").showColumn(2);
        }
        else {
            self.IsMultipleParty(false);
            $("#PartyGrid").data("kendoGrid").hideColumn(5);
            self.IsMultipleWorkCode(false);
            //self.IsMultipleWorkCode(true);
            $("#WorkCodeDetailGrid").data("kendoGrid").hideColumn(2);
        }

        var deptId = item == 1 ? 93 : (item == 2 ? 80 : (item == 3 ? 82 : (item == 4 ? 0 : (item == 5 ? 85 : 0))));
        self.ExpenseVoucherMasterVM().DepartmentId(deptId);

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
        if (item != undefined && item != "") {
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

    self.TDSGetRate = function (obj, value) {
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

    self.SaveNetPayable = function (obj) {
        var amount = 0;
        if (self.TaxApplicableType() == "EPF") {
            if (!isNaN(obj.PayableAmount()) && obj.PayableAmount() != "" && obj.PayableAmount() != undefined && parseFloat(obj.PayableAmount()) > 0) {
                amount = parseFloat(obj.PayableAmount()) / (1 - (parseFloat(obj.TDSPercentage()) / 100));
            }

            if (event.currentTarget.id == "txtAmount") {
                if (isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0) {
                    obj.Amount(0); obj.TDS(0); obj.TDSPercentage(6); //obj.IGST(0); obj.IGSTPercentage(18);
                }
                else {
                    var sTDS = Math.round((parseFloat(obj.Amount()) * parseFloat(obj.TDSPercentage())) / 100);
                    obj.TDS(sTDS.toFixed(2));

                    var epfAmount = (isNaN(obj.EPF()) || obj.EPF() == "" || obj.EPF() == undefined) ? 0 : parseFloat(obj.EPF());
                    obj.EPF(epfAmount.toFixed(2));

                    var esiAmount = (isNaN(obj.ESI()) || obj.ESI() == "" || obj.ESI() == undefined) ? 0 : parseFloat(obj.ESI());
                    obj.ESI(esiAmount.toFixed(2));
                }

            }

            else if (event.currentTarget.id == "txtTDSPercentage") {
                if (isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0) {
                    obj.Amount(0); obj.TDS(0); obj.TDSPercentage(6); obj.PayableAmount(0);
                }
                else {
                    var sTDS = 0;
                    if (isNaN(obj.TDSPercentage()) || obj.TDSPercentage() == "" || obj.TDSPercentage() == undefined || parseFloat(obj.TDSPercentage()) <= 0) {
                        obj.TDSPercentage(0);
                    }
                    else {
                        if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)) {
                            sTDS = 0;
                        }
                        else {
                            sTDS = Math.round((parseFloat(obj.Amount()) * parseFloat(obj.TDSPercentage())) / 100);
                        }
                    }

                    obj.TDS(sTDS.toFixed(2));
                }
            }

            else if (event.currentTarget.id == "txtTDSAmount") {
                if (isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0) {
                    obj.Amount(0); obj.TDS(0); obj.TDSPercentage(6); //obj.PayableAmount(0);
                }
                else {
                    if (isNaN(obj.TDS()) || obj.TDS() == "" || obj.TDS() == undefined || parseFloat(obj.TDS()) <= 0) {
                        obj.TDS(0); obj.TDSPercentage(0);
                    }
                    else {
                        var sTDSPercentage = 0;
                        if ((isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0)) {
                            sTDSPercentage = 0;
                            obj.TDS(0);
                        }
                        else {
                            sTDSPercentage = ((parseFloat(obj.TDS()) / parseFloat(obj.Amount())) * 100);
                        }
                        obj.TDSPercentage(sTDSPercentage.toFixed(2));
                    }
                }
            }

            else if (event.currentTarget.id == "txtEPF") {
                if (isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0) {
                    obj.Amount(0); obj.TDS(0); obj.TDSPercentage(6); //obj.PayableAmount(0);
                }
                else {
                    if (isNaN(obj.EPF()) || obj.EPF() == "" || obj.EPF() == undefined || parseFloat(obj.EPF()) <= 0) {
                        obj.EPF(0);
                    }
                    else {
                        var epfv = Math.round(parseFloat(obj.EPF()));
                        obj.EPF(epfv.toFixed(2));
                    }
                }
            }
            else if (event.currentTarget.id == "txtESI") {
                if (isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount() == undefined || parseFloat(obj.Amount()) <= 0) {
                    obj.Amount(0); obj.TDS(0); obj.TDSPercentage(6); obj.ESI(0);
                }
                else {
                    if (isNaN(obj.ESI()) || obj.ESI() == "" || obj.ESI() == undefined || parseFloat(obj.ESI()) <= 0) {
                        obj.ESI(0);
                    }
                    else {
                        var epfv = Math.round(parseFloat(obj.ESI()));
                        obj.ESI(epfv.toFixed(2));
                    }
                }

            }

            var CalculatedAmount = 0;
            CalculatedAmount = parseFloat(obj.Amount()) - parseFloat(obj.TDS());
            obj.PayableAmount(CalculatedAmount.toFixed(2));
        }
        else if (self.TaxApplicableType() == "IGST") {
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
        else if (self.TaxApplicableType() == "SGST") {
            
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
        var isSave = 0;
        if (response.ExpenseVoucherMasterVM != null) {
            isSave = 2;
            $("#ParentID").val(response.ExpenseVoucherMasterVM.VoucherCode);
            $("#ExpenseVoucher").submit();
            $("#ExpenseGrid").data("kendoGrid").dataSource.read();
        }
        if (isSave == 2) {
            ////window.location.hash = true + "$" + response.ExpenseVoucherMasterVM.VoucherNumber + "$" + isSave;
            ////window.location.href = "/Payment/ManageExpenseVoucher" + window.location.hash;
            window.location.href = "/Payment/ManageExpenseVoucher";
        }
    }


    self.CancelData = function (expense) {
        window.location.href = "/Payment/ManageExVouchers";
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

    self.Approved = function () {
        $('#SetRemarkPopUp').modal('show');
        self.ExpenseVoucherMasterVM().IsApproved(parseInt(approved));
        //self.ExpenseVoucherMasterVM().EntryType(self.EntryType());
        self.ExpenseVoucherMasterVM().ApprovedBy(parseInt(UserId));
    }

    self.Rejected = function () {
        $('#SetRemarkPopUp').modal('show');
        self.ExpenseVoucherMasterVM().IsApproved(parseInt(rejected));
        self.ExpenseVoucherMasterVM().ApprovedBy(parseInt(UserId));
    }

    self.SaveVoucherStatus = function () {
        //return false;
        var totalpayAmount = 0;
        var balanceAmount = 0;
        $.each(self.ExpenseVoucherDetailsVM(), function (index, val) {
            totalpayAmount = parseInt(totalpayAmount) + parseInt(val.PayableAmount());
        })
        if (self.ExVoucherWorkCodeVM() != undefined && self.ExVoucherWorkCodeVM().length > 0) {
            $.each(self.ExVoucherWorkCodeVM(), function (index, val) {
                balanceAmount = parseInt(balanceAmount) + parseInt(val.WorkCodeBudgetBalance());
            })
        }

        if (balanceAmount > 0 && parseInt(totalpayAmount) > parseInt(balanceAmount)) {
            alertify.error("Payable Amount is greater than Balance Amount, Contact Administration");
            return false;

            //var url = '/Payment/SaveExpenseVoucherStatus';
            //if (self.ExpenseVoucherMasterVM().VoucherCode() != undefined && self.ExpenseVoucherMasterVM().VoucherCode() != null && self.ExpenseVoucherMasterVM().VoucherCode() != "") {
            //    var dataToPost = ko.toJSON({
            //        ExpenseVoucherDetailsVM: self.ExpenseVoucherDetailsVM,
            //        ExpenseVoucherMasterVM: self.ExpenseVoucherMasterVM,
            //        ExpenseVoucherWorkDetailsRelationVM: self.ExpenseVoucherWorkDetailsRelationVM,
            //        ExpenseDeductionVM: self.ExpenseDeductionVM

            //    });
            //    Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', successApproveRejectSaveHandler);
            //    //var ApprovedReject = self.ExpenseVoucherMasterVM().IsApproved();
            //    function successApproveRejectSaveHandler(response) {
            //        if (response.ReturnType == "SUCCESS") {
            //            Common.DisplaySuccess("Voucher Updated Successfully.");
            //            //window.location.href = "/Payment/ManageExVouchers";
            //            window.location.reload(true);
            //        }
            //        else
            //            Common.DisplayError('Provider failed to update. Please Contact Admin.');
            //    }
            //}
            //else {

            //}
        }
        else if ($("#ExpenseVoucher").validationEngine('validate', { validateNonVisibleFields: false })) {
            var url = '/Payment/SaveExpenseVoucherStatus';
            //self.ExpenseVoucherMasterVM().Remarks($("#txtRemark").val().toString());
            if (self.ExpenseVoucherMasterVM().VoucherCode() != undefined && self.ExpenseVoucherMasterVM().VoucherCode() != null && self.ExpenseVoucherMasterVM().VoucherCode() != "") {
                var dataToPost = ko.toJSON({
                    ExpenseVoucherDetailsVM: self.ExpenseVoucherDetailsVM,
                    ExpenseVoucherMasterVM: self.ExpenseVoucherMasterVM,
                    ExpenseVoucherWorkDetailsRelationVM: self.ExpenseVoucherWorkDetailsRelationVM,
                    ExpenseDeductionVM: self.ExpenseDeductionVM

                });
                Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', successApproveRejectSaveHandler);
                //var ApprovedReject = self.ExpenseVoucherMasterVM().IsApproved();
                function successApproveRejectSaveHandler(response) {
                    if (response.ReturnType == "SUCCESS") {
                        Common.DisplaySuccess("Voucher Updated Successfully.");
                        //window.location.href = "/Payment/ManageExVouchers";
                        window.location.reload(true);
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

    self.PrintExpenseVoucher = function () {
        //window.document.write('<style>header:{display:none;}</style>');
        window.print();
        //var divToPrint = document.getElementById('ExpenseVoucher');
        //var newWin = window.open('', 'Print-Window');
        //newWin.document.open();
        ////newWin.document.write('<html><body onload="window.print()">' + divToPrint.innerHTML + '</body></html>');
        //newWin.document.write("<html><head><link='http://kendo.cdn.telerik.com/2022.1.301/styles/kendo.common.min.css' rel='stylesheet' media='screen, print'></head>");
        //newWin.document.write('<body onload="window.print()">' + divToPrint.innerHTML + '</body></html>');
        //newWin.document.close();
        //setTimeout(function () { newWin.close(); }, 10);
    }
}
