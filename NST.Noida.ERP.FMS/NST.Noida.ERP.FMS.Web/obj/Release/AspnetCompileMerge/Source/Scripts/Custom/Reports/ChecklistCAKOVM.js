
var TaxDetailVM = function () {
    var self = this;
    self.Id = ko.observable();
    self.DepartmentId = ko.observable();
    self.DivisionId = ko.observable();
    self.TaxTypeId = ko.observable(139);

    self.Department = ko.observable();
    self.Division = ko.observable();
    self.TaxTypeName = ko.observable("IncomeTax");
    self.PartyCode = ko.observable();
    self.PartyName = ko.observable();
    self.PartyAccountNo = ko.observable();
    self.MobileNo = ko.observable();
    self.GSTNo = ko.observable();
    self.GSTRate = ko.observable();
    self.PAN = ko.observable();
    self.TINNo = ko.observable();
    self.Description = ko.observable();
    self.StateCode = ko.observable();
    self.State = ko.observable();
    self.ExVoucherNo = ko.observable();
    self.PyVoucherNo = ko.observable();
    self.RTGSLockId = ko.observable();
    self.ChequeNo = ko.observable();
    self.Workcode = ko.observable();
    self.WorkcodeDescription = ko.observable();
    self.BankName = ko.observable();
    self.BranchAddress = ko.observable();
    self.BankBranchCode = ko.observable();
    self.BankAccountNo = ko.observable();

    self.GrossAmount = ko.observable();
    self.TaxableAmount = ko.observable();
    self.PaidAmount = ko.observable();
    self.CGSTAmount = ko.observable();
    self.SGSTAmount = ko.observable();
    self.IGSTAmount = ko.observable();
    self.TotalAmount = ko.observable();
    self.TaxAmount = ko.observable();
    self.TDSAmount = ko.observable();

    self.StartDate = ko.observable("2022-09-16");
    self.EndDate = ko.observable("2022-09-30");
    self.ExVoucherDate = ko.observable();
    self.PyVoucherDate = ko.observable();
    self.DispatchDate = ko.observable();
    self.FinancialYearCode = ko.observable("2022-23");
}

var TaxReportVVM = function () {
    var self = this;
    self.TaxReport = ko.observable(new TaxDetailVM());

    self.DepartmentDropDown = ko.observableArray([]);
    self.DivisionDropDown = ko.observableArray([]);
    self.FinancialYearDropDown = ko.observableArray([]);
    
    //initialize data
    self.InitializeBasicData = function (Id) {
        self.BindFinancialYearDropDown();
        self.BindDivisionDropDown();
        //self.BindDeductedTaxTypeDropDown();
        self.BindPaymentChecklist();
    }

    self.BindFinancialYearDropDown = function () {
        jQuery("#FinancialYearDropDown").kendoDropDownList({
            "change": self.SearchPaymentChecklist,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetFinancialYearListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "FinancialYear",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "FinancialYear",
            "optionLabel": "--select--"
        });
    };

    self.BindDivisionDropDown = function () {
        jQuery("#DivisionDropDown").kendoDropDownList({
            "change": self.SearchPaymentChecklist,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Report/GetDepartmentsDivisionAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Division",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "DivisionId",
            "optionLabel": "--select--"
        });
    };

    self.DeductedTaxTypeChangeEvent = function () {
        self.SearchPaymentChecklist();
    }

    self.SearchPaymentChecklist = function () {
        jQuery("#TaxReportContent").data("kendoGrid").dataSource.read();
    }

    self.FilterSearchParameter = function () {
        return ko.toJS(self.TaxReport());
    }

    self.BindPaymentChecklist = function () {
        //var dataToSend = ko.toJS(self.TaxReport());
        var grid = jQuery("#TaxReportContent").kendoGrid({
            "columns": [
                { "title": "Division Id", "field": "DivisionId", "hidden": true, "encoded": true, "headerAttributes": { "data-field": "DivisionId", "data-title": "DivisionId" } },
                { "title": "Division", "field": "Division", "encoded": true, "headerAttributes": { "data-field": "Division", "data-title": "Division" } },
                { "title": "Exp Voucher", "field": "ExVoucherNo", "encoded": true, "headerAttributes": { "data-field": "ExVoucherNo", "data-title": "Exp VoucherNo" } },
                { "title": "Voucher Date", "field": "ExVoucherDate", "encoded": true, "type": "date", "format": "{0:dd-MM-yyyy}" },
                { "title": "Pay Voucher", "field": "PyVoucherNo", "encoded": true, "headerAttributes": { "data-field": "PyVoucherNo", "data-title": "Pay VoucherNo" } },
                { "title": "Payment Date", "field": "PyVoucherDate", "encoded": true, template: "#= kendo.toString(kendo.parseDate(PyVoucherDate, 'yyyy-MM-dd'), 'dd-MM-yyyy') #", "headerAttributes": { "data-field": "PyVoucherNo", "data-title": "Pay VoucherNo" } },
                { "title": "Gross Amt", "field": "GrossAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "GrossAmount", "data-title": "Amount" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "GrossAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" }  },
                { "title": "Taxable Amt", "field": "TaxableAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "TaxableAmount", "data-title": "Amount" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "TaxableAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "Net Payable", "field": "NetPayable", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "NetPayable", "data-title": "Amount" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "NetPayable", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" }  },
                { "title": "Paid Amount", "field": "PaidAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "PaidAmount", "data-title": "Amount" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "PaidAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" }  },
                { "title": "TDS Amount", "field": "TDSAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "TDSAmount", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "TDSAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "CGST", "field": "CGSTAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "CGSTAmount", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "CGSTAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "SGST", "field": "SGSTAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "SGSTAmount", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "SGSTAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "IGST", "field": "IGSTAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "IGSTAmount", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "IGSTAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "PartyCode", "field": "PartyCode", "encoded": true, "headerAttributes": { "data-field": "PartyCode", "data-title": "Pay VoucherNo" } },
                { "title": "Party Name", "field": "PartyName", "encoded": true, "headerAttributes": { "data-field": "PartyName", "data-title": "Pay VoucherNo" } },
                { "title": "PAN No", "field": "PAN", "encoded": true, "headerAttributes": { "data-field": "PAN", "data-title": "PAN" } },
                { "title": "GST No", "field": "GSTNo", "encoded": true, "headerAttributes": { "data-field": "GSTNo", "data-title": "GST No" } },
                { "title": "Total Deduction", "field": "OtherDeduction", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "OtherDeduction", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "OtherDeduction", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "Pmt Deduction", "field": "PermanentDeduction", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "PermanentDeduction", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "PermanentDeduction", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" }  },
                { "title": "Withheld Amount", "field": "WithheldAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "WithheldAmount", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "WithheldAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" }  },
                { "title": "CGST(1%)", "field": "CGSTTDS", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "CGSTTDS", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "CGSTTDS", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" }  },
                { "title": "SGST(1%)", "field": "SGSTTDS", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "SGSTTDS", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "SGSTTDS", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" }  },
                { "title": "IGST(2%)", "field": "IGSTTDS", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "IGSTTDS", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "IGSTTDS", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" }  },
                { "title": "Labour Cess", "field": "LabourCess", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "LabourCess", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "LabourCess", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" }  },
                { "title": "Security", "field": "SecurityAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "SecurityAmount", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "SecurityAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" }  },
                { "title": "Penalty", "field": "PenaltyAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "PenaltyAmount", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "PenaltyAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" }  },
                { "title": "RecoveryOfMobilization", "field": "RecoveryOfMobilization", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "RecoveryOfMobilization", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "InterestOnMobilization", "field": "InterestOnMobilization", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "InterestOnMobilization", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "RecoveryOfSecuredAdvance", "field": "RecoveryOfSecuredAdvance", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "RecoveryOfSecuredAdvance", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "MescellaneousDeduction", "field": "MescellaneousDeduction", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "MescellaneousDeduction", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "TEReportDeduction", "field": "TEReportDeduction", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "TEReportDeduction", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "BondPenalty", "field": "BondPenalty", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "BondPenalty", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "VariationPenalty", "field": "VariationPenalty", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "VariationPenalty", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "Royalty", "field": "Royalty", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "Royalty", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "LIC", "field": "LIC", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "LIC", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "CPF", "field": "CPF", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "CPF", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "VCPF", "field": "VCPF", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "VCPF", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "HRR", "field": "HRR", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "HRR", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "GPF", "field": "GPF", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "GPF", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "TRANS", "field": "TRANS", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "TRANS", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "DACPF", "field": "DACPF", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "DACPF", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "BENOVALENT", "field": "BENOVALENT", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "BENOVALENT", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "ADACPF", "field": "ADACPF", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "ADACPF", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "OutstandingSalary", "field": "OutstandingSalary", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "OutstandingSalary", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "GLIS", "field": "GLIS", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "GLIS", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "UnionFund", "field": "UnionFund", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "UnionFund", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "FoodGrainAdvance", "field": "FoodGrainAdvance", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "FoodGrainAdvance", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "CoSOCAdvance", "field": "CoSOCAdvance", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "CoSOCAdvance", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "VerificationFee", "field": "VerificationFee", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "VerificationFee", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "ReliefFund", "field": "ReliefFund", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "ReliefFund", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "CycleAdvance", "field": "CycleAdvance", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "CycleAdvance", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "MedAdvance", "field": "MedAdvance", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "MedAdvance", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "HBAAdvance", "field": "HBAAdvance", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "HBAAdvance", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "InterestOnHBA", "field": "InterestOnHBA", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "InterestOnHBA", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "VehicleAdvance", "field": "VehicleAdvance", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "VehicleAdvance", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "InterestOnVehicleAdvance", "field": "InterestOnVehicleAdvance", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "InterestOnVehicleAdvance", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "CPFAdvance", "field": "CPFAdvance", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "CPFAdvance", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "ChargeToWork", "field": "ChargeToWork", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "ChargeToWork", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "AdvanceDeduction", "field": "AdvanceDeduction", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "AdvanceDeduction", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "GovernmentVehicleRent", "field": "GovernmentVehicleRent", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "GovernmentVehicleRent", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "NPS", "field": "NPS", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "NPS", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },

                { "title": "BankName", "field": "BankName", "encoded": true, "headerAttributes": { "data-field": "BankName", "data-title": "BankName" } },
                { "title": "BankAccountNo", "field": "BankAccountNo", "encoded": true, "headerAttributes": { "data-field": "BankAccountNo", "data-title": "BankAccountNo" } },
                { "title": "Workcode", "field": "Workcode", "encoded": true, "headerAttributes": { "data-field": "Workcode", "data-title": "Workcode" } },
                { "title": "Cheque No", "field": "ChequeNo", "encoded": true, "headerAttributes": { "data-field": "ChequeNo", "data-title": "ChequeNo" } },
                { "title": "Workcode Description", "field": "WorkcodeDescription", "encoded": true, "headerAttributes": { "data-field": "WorkcodeDescription", "data-title": "Workcode" } }
            ],
            "toolbar": ["excel"],
            "excel": { "fileName": "PaymentChecklist.xlsx", "filterable": true, "allPages": true, "proxyURL": "https://fms.mynoida.in/Budget/export" },
            "pageable": { "input": true, "buttonCount": 5, pageSizes: [10, 50, 100, 500] }, resizable: true,
            "sortable": true, "filterable": true, "scrollable": { "height": "200px" },
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Report/GetChecklistReportForCAAsDataSource", "data": self.FilterSearchParameter } },
                "pageSize": 10, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "aggregate": [
                    { "field": "GrossAmount", "aggregate": "sum" },
                    { "field": "TaxableAmount", "aggregate": "sum" },
                    { "field": "NetPayable", "aggregate": "sum" },
                    { "field": "PaidAmount", "aggregate": "sum" },
                    { "field": "TDSAmount", "aggregate": "sum" },
                    { "field": "CGSTAmount", "aggregate": "sum" },
                    { "field": "SGSTAmount", "aggregate": "sum" },
                    { "field": "IGSTAmount", "aggregate": "sum" },
                    { "field": "OtherDeduction", "aggregate": "sum" },
                    { "field": "WithheldAmount", "aggregate": "sum" },
                    { "field": "PermanentDeduction", "aggregate": "sum" },
                    { "field": "RecoveryOfMobilization", "aggregate": "sum" },
                    { "field": "InterestOnMobilization", "aggregate": "sum" },
                    { "field": "RecoveryOfSecuredAdvance", "aggregate": "sum" },
                    { "field": "MescellaneousDeduction", "aggregate": "sum" },
                    { "field": "CGSTTDS", "aggregate": "sum" },
                    { "field": "SGSTTDS", "aggregate": "sum" },
                    { "field": "IGSTTDS", "aggregate": "sum" },
                    { "field": "LabourCess", "aggregate": "sum" },
                    { "field": "SecurityAmount", "aggregate": "sum" },
                    { "field": "PenaltyAmount", "aggregate": "sum" },
                    { "field": "TEReportDeduction", "aggregate": "sum" },
                    { "field": "BondPenalty", "aggregate": "sum" },
                    { "field": "VariationPenalty", "aggregate": "sum" },
                    { "field": "Royalty", "aggregate": "sum" },
                    { "field": "LIC", "aggregate": "sum" },
                    { "field": "CPF", "aggregate": "sum" },
                    { "field": "VCPF", "aggregate": "sum" },
                    { "field": "HRR", "aggregate": "sum" },
                    { "field": "GPF", "aggregate": "sum" },
                    { "field": "TRANS", "aggregate": "sum" },
                    { "field": "DACPF", "aggregate": "sum" },
                    { "field": "BENOVALENT", "aggregate": "sum" },

                    { "field": "ADACPF", "aggregate": "sum" },
                    { "field": "OutstandingSalary", "aggregate": "sum" },
                    { "field": "GLIS", "aggregate": "sum" },
                    { "field": "UnionFund", "aggregate": "sum" },
                    { "field": "FoodGrainAdvance", "aggregate": "sum" },
                    { "field": "CoSOCAdvance", "aggregate": "sum" },
                    { "field": "VerificationFee", "aggregate": "sum" },
                    { "field": "ReliefFund", "aggregate": "sum" },
                    { "field": "CycleAdvance", "aggregate": "sum" },
                    { "field": "MedAdvance", "aggregate": "sum" },
                    { "field": "HBAAdvance", "aggregate": "sum" },
                    { "field": "InterestOnHBA", "aggregate": "sum" },
                    { "field": "VehicleAdvance", "aggregate": "sum" },
                    { "field": "InterestOnVehicleAdvance", "aggregate": "sum" },
                    { "field": "CPFAdvance", "aggregate": "sum" },
                    { "field": "ChargeToWork", "aggregate": "sum" },
                    { "field": "AdvanceDeduction", "aggregate": "sum" },
                    { "field": "GovernmentVehicleRent", "aggregate": "sum" },
                    { "field": "NPS", "aggregate": "sum" }
                ],
                "schema": {
                    "data": "Data",
                    "total": "Total",
                    "model": {
                        "fields": {
                            "DivisionId": { "type": "number" },
                            "Division": { "type": "string" },
                            "ExVoucherNo": { "type": "string" },
                            "PyVoucherNo": { "type": "string" },
                            "PartyCode": { "type": "string" },
                            "PartyName": { "type": "string" },
                            "GSTNo": { "type": "string" },
                            "Workcode": { "type": "string" },
                            "WorkcodeDescription": { "type": "string" },
                            "ChequeNo": { "type": "string" },
                            "BankName": { "type": "string" },
                            "BankAccountNo": { "type": "string" },
                            "PaidAmount": { "type": "number", "defaultValue": null },
                            "TDSAmount": { "type": "number" },
                            "NetPayable": { "type": "number" },
                            "TaxableAmount": { "type": "number" },
                            "GrossAmount": { "type": "number" },
                            "ExVoucherDate": { "type": "date" },
                            "PyVoucherDate": { "type": "date" },
                            "OtherDeduction": { "type": "number" },
                            "WithheldAmount": { "type": "number" },
                            "PermanentDeduction": { "type": "number" },
                            "RecoveryOfMobilization": { "type": "number" },
                            "InterestOnMobilization": { "type": "number" },
                            "RecoveryOfSecuredAdvance": { "type": "number" },
                            "MescellaneousDeduction": { "type": "number" },
                            "CGSTTDS": { "type": "number" },
                            "SGSTTDS": { "type": "number" },
                            "IGSTTDS": { "type": "number" },
                            "LabourCess": { "type": "number" },
                            "SecurityAmount": { "type": "number" },
                            "PenaltyAmount": { "type": "number" },
                            "TEReportDeduction": { "type": "number" },
                            "BondPenalty": { "type": "number" },
                            "VariationPenalty": { "type": "number" },
                            "Royalty": { "type": "number" },
                            "LIC": { "type": "number" },
                            "CPF": { "type": "number" },
                            "VCPF": { "type": "number" },
                            "HRR": { "type": "number" },
                            "GPF": { "type": "number" },
                            "TRANS": { "type": "number" },
                            "DACPF": { "type": "number" },
                            "BENOVALENT": { "type": "number" },
                            "PenaltyAmount": { "type": "number" },
                            "TEReportDeduction": { "type": "number" },
                            "ADACPF": { "type": "number" },
                            "OutstandingSalary": { "type": "number" },
                            "GLIS": { "type": "number" },
                            "UnionFund": { "type": "number" },
                            "FoodGrainAdvance": { "type": "number" },
                            "CoSOCAdvance": { "type": "number" },
                            "VerificationFee": { "type": "number" },
                            "ReliefFund": { "type": "number" },
                            "CycleAdvance": { "type": "number" },
                            "MedAdvance": { "type": "number" },
                            "HBAAdvance": { "type": "number" },
                            "InterestOnHBA": { "type": "number" },
                            "VehicleAdvance": { "type": "number" },
                            "InterestOnVehicleAdvance": { "type": "number" },
                            "CPFAdvance": { "type": "number" },
                            "ChargeToWork": { "type": "number" },
                            "AdvanceDeduction": { "type": "number" },
                            "GovernmentVehicleRent": { "type": "number" },
                            "NPS": { "type": "number" }
                        }
                    }
                }
            },
            "dataBound": function () {
                for (var i = 0; i < this.columns.length; i++) {
                    this.autoFitColumn(i);
                }
            }
        }).data("kendoGrid");
    }

}