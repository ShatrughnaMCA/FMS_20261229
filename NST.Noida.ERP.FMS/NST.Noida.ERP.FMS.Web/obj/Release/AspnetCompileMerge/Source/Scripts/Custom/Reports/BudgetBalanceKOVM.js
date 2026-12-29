var FinancialYearList = function () {
    return [
        { Id: "1", Text: "2019-20" },
        { Id: "2", Text: "2020-21" },
        { Id: "3", Text: "2021-22" }
    ];
}

var TaxDetailVM = function () {
    var self = this;
    self.Id = ko.observable();
    self.DepartmentId = ko.observable();
    self.DivisionId = ko.observable();
    self.TaxTypeId = ko.observable(139);

    self.Department = ko.observable();
    self.Division = ko.observable();
    self.TaxTypeName = ko.observable();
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

    self.StartDate = ko.observable("2021-10-01");
    self.EndDate = ko.observable("2021-10-13");
    self.ExVoucherDate = ko.observable();
    self.PyVoucherDate = ko.observable();
    self.DispatchDate = ko.observable();
}

var TaxReportVVM = function () {
    var self = this;
    self.TaxReport = ko.observable(new TaxDetailVM());

    self.DepartmentDropDown = ko.observableArray([]);
    self.DivisionDropDown = ko.observableArray([]);
    self.FinancialYearDropDown = ko.observableArray([]);
    self.DeductedTaxTypeDropDown = ko.observableArray([]);

    //initialize data
    self.InitializeBasicData = function (Id) {
        self.BindFinancialYearDropDown();
        self.BindDivisionDropDown();
        self.BindDeductedTaxTypeDropDown();

        
        //self.SearchBudgetAllocations();
    }

    self.BindFinancialYearDropDown = function () {
        jQuery("#FinancialYearDropDown").kendoDropDownList({
            "select": self.SearchDeductedTaxByType,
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

    self.BindDivisionDropDown = function () {
        jQuery("#DivisionDropDown").kendoDropDownList({
            "select": self.SearchDeductedTaxByType,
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

    //self.TaxReport().DepartmentId.subscribe(function (item) {
    //    self.SearchDeductedTaxByType();
    //});

    self.BindDeductedTaxTypeDropDown = function () {
        jQuery("#DeductedTaxTypeDropDown").kendoDropDownList({
            "select": self.DeductedTaxTypeChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Report/GetTaxDeductionListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "TaxTypeName",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            //"template": "\u003clabel\u003e#: data.PartyName #   \u003c/br\u003e\u003cb\u003e[Party Code - #: data.PartyCode #]\u003c/b\u003e\u003c/label\u003e",
            "dataValueField": "TaxTypeId",
            "optionLabel": "--select--"//,
            //"cascadeFrom": "PartyTypeId",
            //"cascadeFromField": "PartyTypeId"
        });
    };

    self.DeductedTaxTypeChangeEvent = function () {
        self.SearchDeductedTaxByType();
    }

    self.RedirectBudgetById = function (divisionId, taxtypeid, fycode) {
        window.location.href = "/Report/TaxDeductionDetail?divisionId=" + divisionId + "&taxTypeId=" + taxtypeid + "&fycode=" + fycode;
    }

    self.SearchDeductedTaxByType = function () {
        var dataToSend = ko.toJS(self.TaxReport());
        var grid = jQuery("#TaxReportContent").kendoGrid({
            "columns": [
                { "title": "Division Id", "field": "DivisionId", "hidden": true, "encoded": true, "headerAttributes": { "data-field": "DivisionId", "data-title": "DivisionId" } },
                { "title": "Division", "field": "Division", "encoded": true, "headerAttributes": { "data-field": "Division", "data-title": "Division" } },
                { "title": "Paid Amount", "field": "PaidAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "PaidAmount", "data-title": "Amount" }, attributes: { style: "text-align: right;" } },
                { "title": "Tax Amount", "field": "DeductionAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "DeductionAmount", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" } },
                {
                    command: [{
                        name: "view",
                        // for click to work when there is template, add class "k-grid-[command.name]" to some element, otherwise the click handler will not be triggered
                        template: "<a href='' class='lbl-view k-grid-view'><span class='k-icon k-i-preview k-i-eye k-icon-24 k-i-view'></span>View Payment</a>",
                        click(e) {
                            //kendo.alert("kendo alert!");
                            // prevent page scroll position change
                            e.preventDefault();
                            // e.target is the DOM element representing the button
                            var tr = $(e.target).closest("tr"); // get the current table row (tr)
                            // get the data bound to the current table row
                            var data = this.dataItem(tr);
                            //console.log("Details for: " + data.Id);
                            //self.RedirectBudgetById(data.DepartmentId, data.DeptConfigId, fyid);
                            self.RedirectBudgetById(data.DivisionId, 139, "2021-22");
                        }
                    }],
                    width: "150px"
                }
            ],
            "toolbar": ["excel"],
            "excel": { "fileName": "TaxReport.xlsx", "filterable": true, "allPages": true, "proxyURL": "https://fms.mynoida.in/Budget/export" },
            "pageable": { "input": true, "buttonCount": 5, pageSizes: [50, 100, 500] }, resizable: true,
            "sortable": true, "filterable": true, "scrollable": { "height": "200px" },
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Report/GetTaxReportAsDataSource", "data": dataToSend } },
                "pageSize": 50, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                //"group": [{ "field": "Department" }],
                //"aggregate": [{ "field": "ProposedAmount", "aggregate": "sum" }],
                //"sort": [{ "field": "Id", "dir": "desc" }],
                "schema": {
                    "data": "Data",
                    "total": "Total",
                    "model": {
                        "fields": {
                            "DivisionId": { "type": "number" },
                            "Division": { "type": "string" },
                            "PaidAmount": { "type": "number", "defaultValue": null },
                            "DeductionAmount": { "type": "number" }
                            //"ModfiedDate": { "type": "date" }
                        }
                    }
                }
            }
        }).data("kendoGrid");
    }
}