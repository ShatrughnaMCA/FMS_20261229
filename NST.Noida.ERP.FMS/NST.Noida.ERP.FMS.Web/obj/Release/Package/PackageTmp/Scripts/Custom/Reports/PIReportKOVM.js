var PIRPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.HeadId = ko.observable();
    self.ReportTypeId = ko.observable("1");
    self.DepartmentId = ko.observable();
    self.DivisionId = ko.observable();
    self.BankId = ko.observable();
    self.BudgetTypeId = ko.observable();
    self.ReceiptSubHeadId = ko.observable();
    self.HeadName = ko.observable();
    self.CreditAmount = ko.observable();
    self.DebitAmount = ko.observable();
    var sdate = new Date().setDate(new Date().getDate() - 15);
    self.StartDate = ko.observable(new Date(sdate));
    self.EndDate = ko.observable(new Date());
    self.FinancialYear = ko.observable();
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
    self.PIRVM = ko.observable(new PIRPrototype());

    self.DepartmentDropDown = ko.observableArray([]);
    self.DivisionDropDown = ko.observableArray([]);
    self.FinancialYearDropDown = ko.observableArray([]);
    self.DeductedTaxTypeDropDown = ko.observableArray([]);

    //initialize data
    self.InitializeBasicData = function (Id) {
        //self.BindFinancialYearDropDown();
        self.BindCurrentFinancialYear();
        self.BindDepartmentDropDown();
        self.BindDivisionDropDown();
        self.BindBudgetTypeDropDownList();
        self.SearchDeductedTaxByType();
    }

    self.BindCurrentFinancialYear = function () {
        $.get("/Common/GetFinanialYearListAsDataSource", function (data, status) {
            var currentFY = data.Data.find(x => x.IsCurrentFinancialYear == true).FYYearCode;
            var fyIndex = data.Data.findIndex(x => x.IsCurrentFinancialYear == true);
            self.PIRVM().FinancialYear(currentFY);
        });
    }

    self.BindFinancialYearDropDown = function () {
        jQuery("#FinancialYearDropDownList").kendoDropDownList({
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

    self.BindDepartmentDropDown = function () {
        jQuery("#DepartmentDropDown").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Report/GetDepartment" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "DepartmentName",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "DepartmentId",
            "optionLabel": "--select--"
        });
    };

    self.BindDivisionDropDown = function () {
        jQuery("#DivisionDropDown").kendoDropDownList({
            //"select": self.SearchDeductedTaxByType,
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

    self.BindBudgetTypeDropDownList = function () {
        jQuery("#BudgetTypeDropDownList").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetBudgetTypeMasterAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "BudgetTypeName",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "BudgetTypeId",
            "optionLabel": "--select--"
        });
    };

    self.DownloadBudgetTypeDivisionalPIReport = function () {
        if (self.PIRVM().BudgetTypeId() != undefined && self.PIRVM().BudgetTypeId() != "") {
            window.location.href = "/Report/BudgetTypeDivisionalPIR?dId=" + self.PIRVM().DivisionId() + "&typeId=" + self.PIRVM().BudgetTypeId() + "&sdate=" + self.PIRVM().StartDate().toJSON() + "&edate=" + self.PIRVM().EndDate().toJSON();
        }
        else {
            alertify.error("Please select Budget Type");
        }
    }

    self.DownloadDivisionalPIReport = function () {
        if (self.PIRVM().DivisionId() != undefined && self.PIRVM().DivisionId() != "") {
            window.location.href = "/Report/DivisionalPIReport?dId=" + self.PIRVM().DivisionId() + "&sdate=" + self.PIRVM().StartDate().toJSON() + "&edate=" + self.PIRVM().EndDate().toJSON();
            //window.location.href = "/Report/GetDepartmentPIRByHeadName?dId=" + 1 + "&sdate=" + self.PIRVM().StartDate() + "&edate=" + self.PIRVM().EndDate();
        }
        else {
            alertify.error("Please select Division");
        }
    }

    self.DownloadDepartmentalPIReport = function () {
        window.location.href = "/Report/GetDepartmentPIRByHeadName?dId=" + self.PIRVM().DepartmentId() + "&sdate=" + self.PIRVM().StartDate().toJSON() + "&edate=" + self.PIRVM().EndDate().toJSON();
    }
    self.DownloadDepartmentMasterPIReport = function () {
        window.location.href = "/Report/GetDepartmentMasterPIRByHeadName?dId=" + self.PIRVM().DepartmentId() + "&sdate=" + self.PIRVM().StartDate().toJSON() + "&edate=" + self.PIRVM().EndDate().toJSON();
    }

    self.PIRVM().DepartmentId.subscribe(function (item) {
        //alert(item);
    });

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

    self.FilterSearchParameter = function () {
        return ko.toJS(self.PIRVM());
    }

    self.SearchPIReport = function () {
        jQuery("#PIReportKendoGrid").data("kendoGrid").dataSource.read();
    }

    self.SearchDeductedTaxByType = function () {
        var grid = jQuery("#PIReportKendoGrid").kendoGrid({
            "columns": [
                { "title": "Head Id", "field": "HeadId", "hidden": true, "encoded": true, "headerAttributes": { "data-field": "HeadId", "data-title": "DivisionId" } },
                { "title": "HeadName", "field": "HeadName", "encoded": true, "headerAttributes": { "data-field": "HeadName", "data-title": "Division" } },
                { "title": "Debit Amount", "field": "DebitAmount", "encoded": true, "format": "{0:C}", "headerAttributes": { "data-field": "DebitAmount", "data-title": "Amount", style: "text-align: right;" }, attributes: { style: "text-align: right;" } },
                { "title": "Credit Amount", "field": "CreditAmount", "encoded": true, "format": "{0:C}", "headerAttributes": { "data-field": "CreditAmount", "data-title": "Tax Amount", style: "text-align: right;" }, attributes: { style: "text-align: right;" } },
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
            "excel": { "fileName": "PIRReport.xlsx", "filterable": true, "allPages": true, "proxyURL": "https://fms.mynoida.in/Budget/export" },
            "pageable": { "input": true, "buttonCount": 5, pageSizes: [50, 100, 500] }, resizable: true,
            "sortable": true, "filterable": true, "scrollable": { "height": "200px" },
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Report/GetUSPSummaryPIReportAsDataSource", "data": self.FilterSearchParameter } },
                "pageSize": 50, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": {
                    "data": "Data",
                    "total": "Total",
                    "model": {
                        "fields": {
                            "HeadId": { "type": "number" },
                            "HeadName": { "type": "string" },
                            "DebitAmount": { "type": "number", "defaultValue": null },
                            "CreditAmount": { "type": "number" }
                        }
                    }
                }
            }
        }).data("kendoGrid");
    }
}