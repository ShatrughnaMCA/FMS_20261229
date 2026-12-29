var ParameterPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.ReportTypeId = ko.observable('2');
    self.ReportDataTypeId = ko.observable();
    self.FinancialYearId = ko.observable();
    self.FinancialYearCode = ko.observable('2025-26');
    var endate = new Date();
    endate.setDate(endate.getDate() - 15);
    self.LedgerDate = ko.observable();
    self.StartDate = ko.observable(endate);
    self.EndDate = ko.observable(new Date());
    self.PartyId = ko.observable();
    self.PartyName = ko.observable();
    self.DepartmentId = ko.observable();
    self.DepartmentName = ko.observable();
    self.BankID = ko.observable();
    self.BranchID = ko.observable();
    self.BankName = ko.observable();
    self.BranchName = ko.observable();
    self.ReceiptHeadId = ko.observable();
    self.ReceiptHeadName = ko.observable();
    self.LedgerId = ko.observable();
    self.LedgerName = ko.observable();
    self.Sector = ko.observable();
    self.Block = ko.observable();
    self.PlotNo = ko.observable();
    self.AllotteeName = ko.observable();
    self.GSTNo = ko.observable();

    self.Regid = ko.observable();

    self.AllotteePartyId = ko.observable();
    self.VendorPartyId = ko.observable();

    self.AccountCategoryId = ko.observable();
    self.AccountHeadId = ko.observable();
    self.PrimaryAccountId = ko.observable();
    self.IntermediateAccountId = ko.observable();
    self.DivisionalAccountId = ko.observable();

    self.AccountCategoryName = ko.observable();
    self.AccountHeadName = ko.observable();
    self.PrimaryAccountName = ko.observable();
    self.IntermediateAccountName = ko.observable();
    self.DivisionalAccountName = ko.observable();

    self.SectionId = ko.observable();
    self.SectionName = ko.observable();

    self.WorkCircleId = ko.observable();
    self.WorkCircleName = ko.observable();
    self.WorkCodeId = ko.observable();
    self.WorkCodeName = ko.observable();

    self.ViewType = ko.observable();
    self.VoucherCode = ko.observable();
    self.VoucherDate = ko.observable();

    self.DivisionId = ko.observable();
    self.Division = ko.observable();

    self.DeductionTypeId = ko.observable();
    self.DeductionType = ko.observable();
    self.BudgetTypeId = ko.observable();
    self.BudgetType = ko.observable();

    self.PaymentModeId = ko.observable();
    self.MinAmount = ko.observable();
    self.MaxAmount = ko.observable();
    self.LockId = ko.observable();
    self.LockRefId = ko.observable();
    self.IsDispatched = ko.observable();

    self.OrderType = ko.observable();
};

var RefundReportVVM = function () {
    var self = this;
    //self.ParamVM = ko.observable(new TaxDetailVM());
    //self.ParamVM = ko.observable(new PIRPrototype());

    self.ParamVM = ko.observable(new ParameterPrototype());

    self.LedgerDropDownList = ko.observableArray([]);
    //self.DivisionDropDown = ko.observableArray([]);
    //self.FinancialYearDropDown = ko.observableArray([]);
    //self.DeductedTaxTypeDropDown = ko.observableArray([]);

    //initialize data
    self.InitializeBasicData = function (Id) {
        //self.BindFinancialYearDropDown();
        self.BindCurrentFinancialYear();
        self.BindFinancialYearDropDownList();
        self.BindDivisionDropDownList();
        self.BindLedgerDropDownList();
        self.BindRefundReportKendoGrid();
    };

    self.BindCurrentFinancialYear = function () {
        $.get("/Common/GetFinancialYearListAsDataSource", function (data, status) {
            var currentFY = data.Data.find(x => x.IsCurrentFinancialYear == true).FYYearCode;
            //var fyIndex = data.Data.findIndex(x => x.IsCurrentFinancialYear == true);
            //self.ParamVM().FinancialYear(currentFY);
            self.ParamVM().FinancialYearCode(currentFY);
        });
    };

    self.BindFinancialYearDropDownList = function () {
        jQuery("#FinancialYearDropDownList").kendoDropDownList({
            //"select": self.BindRefundReportKendoGrid,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetFinancialYearListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "FYYearCode",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "FYYearCode",
            "optionLabel": "--select--"
        });
    };

    //self.BindDepartmentDropDown = function () {
    //    jQuery("#DepartmentDropDown").kendoDropDownList({
    //        "dataSource": {
    //            "type": "aspnetmvc-ajax",
    //            "transport": { "read": { "url": "/Report/GetDepartment" } },
    //            "pageSize": 999, "page": 0, "total": 0,
    //            "serverPaging": true, "serverFiltering": true, "filter": [],
    //            "schema": { "data": "Data", "total": "Total" }
    //        },
    //        "dataTextField": "DepartmentName",
    //        "filter": "contains",
    //        "height": 290,
    //        "minLength": 3,
    //        "dataValueField": "DepartmentId",
    //        "optionLabel": "--select--"
    //    });
    //};

    self.BindDivisionDropDownList = function () {
        jQuery("#DivisionDropDownList").kendoDropDownList({
            "change": self.DivisionDropDownSelectEvent,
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

    self.DivisionDropDownSelectEvent = function (item) {
        var id = item.sender._cascadedValue;
        if (id != '') {
            var _div = item.sender.dataSource.data().find(x => x.DivisionId == parseInt(id));
            self.ParamVM().Division(_div.Division);
        } 
    };

    self.BindLedgerDropDownList = function () {     
        $.ajax({
            type: "GET",
            dataType: "Json",
            data: {WorkCodeId: 0},
            url: '/Payment/GetAccountCodeDropDown',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.LedgerDropDownList);
            }
        });
    };
     

    //self.DownloadBudgetTypeDivisionalPIReport = function () {
    //    if (self.ParamVM().BudgetTypeId() != undefined && self.ParamVM().BudgetTypeId() != "") {
    //        window.location.href = "/Report/BudgetTypeDivisionalPIR?dId=" + self.ParamVM().DivisionId() + "&typeId=" + self.ParamVM().BudgetTypeId() + "&sdate=" + self.ParamVM().StartDate().toJSON() + "&edate=" + self.ParamVM().EndDate().toJSON();
    //    }
    //    else {
    //        alertify.error("Please select Budget Type");
    //    }
    //};

    //self.DownloadDivisionalPIReport = function () {
    //    if (self.ParamVM().DivisionId() != undefined && self.ParamVM().DivisionId() != "") {
    //        window.location.href = "/Report/DivisionalPIReport?dId=" + self.ParamVM().DivisionId() + "&sdate=" + self.ParamVM().StartDate().toJSON() + "&edate=" + self.ParamVM().EndDate().toJSON();
    //        //window.location.href = "/Report/GetDepartmentPIRByHeadName?dId=" + 1 + "&sdate=" + self.ParamVM().StartDate() + "&edate=" + self.ParamVM().EndDate();
    //    }
    //    else {
    //        alertify.error("Please select Division");
    //    }
    //};
      
    self.FilterSearchParameter = function () {
        return ko.toJS(self.ParamVM());
    };

    self.CancelSearchAction = function () {
        window.location.href = '/Report/Index';
    };

    self.SearchRefundReport = function () {
        if ($("#security-form-container").validationEngine('validate', { validateNonVisibleFields: false })) {
            jQuery("#RefundReportKendoGrid").data("kendoGrid").dataSource.read();
        }
        else {
            $("#security-form-container").validationEngine({});
        }
    };

    self.BindRefundReportKendoGrid = function () {
        var grid = jQuery("#RefundReportKendoGrid").kendoGrid({
            "columns": [
                //{ "title": "Head Id", "field": "HeadId", "hidden": true, "encoded": true, "headerAttributes": { "data-field": "HeadId", "data-title": "DivisionId" } },
                { "title": "Division", "field": "Division", "encoded": true, "headerAttributes": { "data-field": "Division", "data-title": "Division" } },
                { "title": "Invoice Code", "field": "InvoiceCode", "encoded": true, "headerAttributes": { "data-field": "InvoiceCode", "data-title": "InvoiceCode" } },
                { "title": "PyVoucherNo", "field": "PyVoucherNumber", "encoded": true, "headerAttributes": { "data-field": "PyVoucherNumber", "data-title": "PyVoucherNumber" } },
                { "title": "Party Code", "field": "PartyCode", "encoded": true, "headerAttributes": { "data-field": "PartyCode", "data-title": "PartyCode" } },
                { "title": "Party Name", "field": "PartyName", "encoded": true, "headerAttributes": { "data-field": "PartyName", "data-title": "PartyName" } },
                { "title": "Payment Head", "field": "LedgerName", "encoded": true, "headerAttributes": { "data-field": "LedgerName", "data-title": "LedgerName" } },
                //{ "title": "Gross Amount", "field": "ExGrossAmount", "encoded": true, "format": "{0:C}", "headerAttributes": { "data-field": "ExGrossAmount", "data-title": "Amount", style: "text-align: right;" }, attributes: { style: "text-align: right;" } },
                { "title": "Amount", "field": "PyAmount", "encoded": true, "format": "{0:C}", "headerAttributes": { "data-field": "PyAmount", "data-title": "Tax Amount", style: "text-align: right;" }, attributes: { style: "text-align: right;" } },
                { "title": "Bond No", "field": "ContractBondNo", "encoded": true, "headerAttributes": { "data-field": "ContractBondNo", "data-title": "ContractBondNo" } },
                { "title": "ExVoucherNo", "field": "ExVoucherNumber", "encoded": true, "headerAttributes": { "data-field": "ExVoucherNumber", "data-title": "ExVoucherNumber" } },
                { "title": "Div Reg No", "field": "DvRegisterNo", "encoded": true, "headerAttributes": { "data-field": "DvRegisterNo", "data-title": "DvRegisterNo" } },
                { "title": "CA Reg No", "field": "CARegisterNo", "encoded": true, "headerAttributes": { "data-field": "CARegisterNo", "data-title": "CARegisterNo" } },
                { "title": "ChequeCode", "field": "ChequeCode", "encoded": true, "headerAttributes": { "data-field": "ChequeCode", "data-title": "ChequeCode" } },
                //{
                //    command: [{
                //        name: "view",
                //        // for click to work when there is template, add class "k-grid-[command.name]" to some element, otherwise the click handler will not be triggered
                //        template: "<a href='' class='lbl-view k-grid-view'><span class='k-icon k-i-preview k-i-eye k-icon-24 k-i-view'></span>View Payment</a>",
                //        click(e) {
                //            //kendo.alert("kendo alert!");
                //            // prevent page scroll position change
                //            e.preventDefault();
                //            // e.target is the DOM element representing the button
                //            var tr = $(e.target).closest("tr"); // get the current table row (tr)
                //            // get the data bound to the current table row
                //            var data = this.dataItem(tr);
                //            //console.log("Details for: " + data.Id);
                //            //self.RedirectBudgetById(data.DepartmentId, data.DeptConfigId, fyid);
                //            self.RedirectBudgetById(data.HeadId, 139, "2021-22");
                //        }
                //    }],
                //    width: "150px"
                //}
            ],
            "toolbar": ["excel"],
            "excel": { "fileName": "RefundReport.xlsx", "filterable": true, "allPages": true, "proxyURL": "https://fms.mynoida.in/Budget/export" },
            "pageable": { "input": true, "buttonCount": 5, pageSizes: [10,50, 100, 500] }, resizable: true,
            "sortable": true, "filterable": true, "scrollable": { "height": "200px" },
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Report/GetAdministrativeExpenseReportAsDataSource", "data": self.FilterSearchParameter } },
                "pageSize": 10, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": {
                    "data": "Data",
                    "total": "Total",
                    "model": {
                        "fields": {
                            "Division": { "type": "string" },
                            "InvoiceCode": { "type": "string" },
                            "ExVoucherNumber": { "type": "string" },
                            "PyVoucherNumber": { "type": "string" },
                            "PartyCode": { "type": "string" },
                            "PartyName": { "type": "string" },    //InvoiceCode
                            "LedgerName": { "type": "string" },
                            "ExGrossAmount": { "type": "number", "defaultValue": null },
                            "PyAmount": { "type": "number" },
                            "ContractBondNo": { "type": "string" },
                            "DvRegisterNo": { "type": "number" },
                            "CARegisterNo": { "type": "number" },
                            "ChequeCode": { "type": "string" }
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
    };

};