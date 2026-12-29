var AccountDataPrototype = function () {
    var self = this;
    self.BankId = ko.observable();
    self.BankCode = ko.observable();
    self.SourceReferenceNo = ko.observable();
    self.VoucherNo = ko.observable();
    self.VoucherDate = ko.observable(new Date());
    self.DepositeDate = ko.observable();
    self.PaymentReceivedViaTypeId = ko.observable();
    self.Description = ko.observable();
    self.ChallanNo = ko.observable();
    self.ChallanAmount = ko.observable();
    self.DepartmentId = ko.observable();
    self.DivisionId = ko.observable();
    self.PartyId = ko.observable();
    self.DepositorName = ko.observable();
    self.RecieptType = ko.observable();
    self.Sector = ko.observable();
    self.Block = ko.observable();
    self.PlotNo = ko.observable();
    self.RegistrationId = ko.observable();
    self.GSTNo = ko.observable();
    self.ApplicantName = ko.observable();
    self.Address = ko.observable();
    self.HeadDetailVMs = ko.observableArray([]);
    self.SourceTypeId = ko.observable("2");
    self.SearchResult = ko.observable(false);

    self.FinancialYearId = ko.observable(3);
    self.FinancialYearCode = ko.observable("2022-23");
    self.PaymentReceiveTypeId = ko.observable();

    self.BillStartDate = ko.observable();
    self.BillEndDate = ko.observable();
}

var receiptVM = function () {
    var self = this;

    self.AccountCategoryDropDown = ko.observableArray([]);
    self.AccountHeadCombo = ko.observableArray([]);
    self.PaymentSourceCombo = ko.observableArray([]);
    self.DepartmentSourceCombo = ko.observableArray([]);
    self.DivisionalAccountCombo = ko.observableArray([]);
    self.DepositorSourceCombo = ko.observableArray([]);
    self.AccountChartData = ko.observable(new AccountDataPrototype());
    self.BankBranchMaster = new Array();    
    self.HeadSources = ko.observableArray();
    self.SubHeadSources = ko.observableArray();

    self.InitializeBasicData = function () {
        self.BindFinancialYearDropDown();
        self.BindDepartmentDropDownList();
        self.BindDivisionDropDownList();
        self.BindBankDropDownList();
        self.BindBankBranchDropDownList();
        self.BindPaymentModeDropDown();

        self.BindReceiptIncomeKendoGrid();
    }

    self.BindFinancialYearDropDown = function () {
        jQuery("#FinancialYearDropDown").kendoDropDownList({
            "change": self.SearchPaymentChecklist,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetFinanialYearListAsDataSource" } },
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


    self.BindDepartmentDropDownList = function () {
        jQuery("#DepartmentId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetDepartmentListAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Department", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindDivisionDropDownList = function () {
        jQuery("#DivisionId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": { "url": "/Common/GetDivisionListAsDataSource", "data": {"DepartmentId": 94} } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Division", "dataValueField": "DivisionId", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindBankDropDownList = function () {
        jQuery("#BankId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetBankListAsDataSource", } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "BankName", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    }

    self.BindBankBranchDropDownList = function () {
        jQuery("#BranchId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetBanksBranchListAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "BranchName", "dataValueField": "BanksBranchCode", "filter": "contains", "optionLabel": "---select---",
            "template": "<label>#= BranchName # <b>[#=BanksBranchCode#]</b></label>",
            "cascadeFrom": "BankId", "cascadeFromField": "BankId"
        });
    }

    self.BindPaymentModeDropDown = function () {
        jQuery("#PaymentModeList").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": { "url": "/Common/GetDropDownListByTypeAsDataSource", "data": { "FilterType": "Configuration", "Type": "ModeOfPayment" } }
                },
                "pageSize": 80, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            //"virtual": { "valueMapper": valueMapper, "itemHeight": 26 },
            //"template": "#= PartyName #",
            "dataValueField": "Id",
            "optionLabel": "--Select--"
        });
    }
    
    self.CancelData = function () {
        window.location.href = "/Receipt/Landing";
    }

    self.SearchReceiptIncomeKendoGrid = function () {
        $('#ReceiptIncomeKendoGrid').data('kendoGrid').dataSource.read();
    }

    self.ReceiptGridDataBindingEvent = function (e) {
        for (var i = 0; i < this.columns.length; i++) {
            this.autoFitColumn(i);
        }
    }

    self.ReceiptGridDataBoundEvent = function (e) {
        this.expandRow(this.tbody.find("tr.k-master-row").first());
    }

    self.FilterReceiptSearchParameter = function () {
        return ko.toJS(self.AccountChartData());
    }

    var detailExportPromises = [];

    self.BindReceiptIncomeKendoGrid = function () {
        jQuery("#ReceiptIncomeKendoGrid").kendoGrid({
            //"dataBinding": self.ReceiptGridDataBindingEvent,
            "dataBound": self.ReceiptGridDataBindingEvent,
            "columns": [
                { "title": "Receipt Id", "hidden": true, "field": "ReceiptIncomeId", "encoded": true },
                { "title": "Division", "field": "Division", "encoded": true },
                { "title": "Receipt Voucher No", "headerAttributes": { "data-field": "VoucherNo", "data-title": "Receipt Voucher No" }, "field": "VoucherNo", "encoded": true },
                { "title": "Receipt Date", "headerAttributes": { "data-field": "VoucherDate", "data-title": "Receipt Date" }, "field": "VoucherDate", "format": "{0:dd-MMM-yyyy}", "encoded": true },
                { "title": "Clearence Date", "headerAttributes": { "data-field": "ClearanceDate", "data-title": "Clearence Date" }, "field": "ClearanceDate", "format": "{0:dd-MMM-yyyy}", "encoded": true },
                { "title": "ERP Challan No", "headerAttributes": { "data-field": "ChallanNo", "data-title": "Challan No" }, "field": "ChallanNo", "encoded": true },
                { "title": "Jal Challan No", "headerAttributes": { "data-field": "ChallanRefNo", "data-title": "Challan No" }, "field": "ChallanRefNo", "encoded": true },
                { "title": "Bill Start Date", "field": "BillStartDate", "format": "{0:dd-MMM-yyyy}", "encoded": true },
                { "title": "Bill End Date", "field": "BillEndDate", "type": "date", "format": "{0:dd-MMM-yyyy}", "encoded": true },
                { "title": "Bill Due Date", "field": "BillDueDate", "format": "{0:dd-MMM-yyyy}", "encoded": true },
                { "title": "Amount(₹)", "attributes": { "style": "text-align:right; " }, "headerAttributes": { "data-field": "ChallanAmount", "data-title": "Amount(₹)" }, "field": "ChallanAmount", "format": "{0:n}", "encoded": true },
                { "title": "Sector",  "field": "SectorName", "encoded": true },
                { "title": "Block",  "field": "BlockName", "encoded": true },
                { "title": "Plot No", "field": "PlotName", "encoded": true },
                { "title": "RId", "headerAttributes": { "data-field": "RegId", "data-title": "RId" }, "field": "RegId", "encoded": true },
                { "title": "Bank Name", "headerAttributes": { "data-field": "BankName", "data-title": "Bank Name" }, "field": "BankName", "encoded": true },
                { "title": "Bank Code", "headerAttributes": { "data-field": "BankCode", "data-title": "Bank Name" }, "field": "BankCode", "encoded": true },
                { "title": "Payment Mode", "headerAttributes": { "data-field": "PaymentReceivedType", "data-title": "Payment Mode" }, "field": "PaymentReceivedType", "encoded": true },
                { "title": "Cheque/DD No", "headerAttributes": { "data-field": "SourceReferenceNo", "data-title": "Cheque/DD/RTGS No" }, "field": "SourceReferenceNo", "encoded": true },
                { "title": "Party Name", "headerAttributes": { "data-field": "DepositorName", "data-title": "Party Name" }, "field": "DepositorName", "encoded": true },
                { "title": "Status", "headerAttributes": { "data-field": "IsEditable", "data-title": "Status" }, "template": "#if(IsEditable){#\u003cspan\u003eActive\u003c/span\u003e#}else{#\u003cspan\u003eCancelled\u003c/span\u003e#}#", "field": "IsEditable", "encoded": true },
                { "title": "Action", "headerAttributes": { "data-field": "ReceiptIncomeId", "data-title": "Action" }, "width": "110px", "template": "#if(IsEditable){#\u003ca href=\u0027/Receipt/History/${ReceiptIncomeId}\u0027\u003eView\u003c/a\u003e#}#", "field": "ReceiptIncomeId", "filterable": false, "encoded": true }
            ],
            "pageable": { "input": true, "refresh": true, "pageSizes": [10, 50, 100, 500], "buttonCount": 5 },
            "sortable": true, "filterable": true,
            "resizable": true, "scrollable": { "height": "200px" },
            "toolbar": ["excel"],
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": (function () { if (kendo.data.transports['aspnetmvc-ajax']) { return 'aspnetmvc-ajax'; } else { throw new Error('The kendo.aspnetmvc.min.js script is not included.'); } })(),
                "transport": { "read": { "url": "/Receipt/GetJalChallanReceiptIncomeDetailAsDataSource", "data": self.FilterReceiptSearchParameter }, "prefix": "" },
                "pageSize": 10, "page": 1, "total": 0,
                "serverPaging": true, "serverSorting": true, "serverFiltering": true, "serverGrouping": true, "serverAggregates": true, "filter": [],
                "schema": {
                    "data": "Data", "total": "Total", "errors": "Errors",
                    "model": {
                        "id": "ReceiptIncomeId",
                        "fields": {
                            "Id": { "type": "number", "defaultValue": null }, "ReceiptId": { "type": "number", "defaultValue": null },
                            "SourceTypeId": { "type": "number", "defaultValue": null }, "ReceiptIncomeId": { "type": "number", "defaultValue": null },
                            "BankId": { "type": "number", "defaultValue": null }, "BranchId": { "type": "number", "defaultValue": null },
                            "DepartmentId": { "type": "number", "defaultValue": null }, "PaymentReceivedViaTypeId": { "type": "number", "defaultValue": null },
                            "SectorId": { "type": "number", "defaultValue": null }, "BlockId": { "type": "number", "defaultValue": null },
                            "FinancialYearId": { "type": "number", "defaultValue": null }, "RegId": { "type": "number", "defaultValue": null },
                            "PlotNoId": { "type": "number", "defaultValue": null }, "ModifiedBy": { "type": "number", "defaultValue": null },
                            "LedgerId": { "type": "number", "defaultValue": null }, "PaymentReceiveTypeId": { "type": "number", "defaultValue": null },
                            "CreatedBy": { "type": "number", "defaultValue": null }, "OldReceiptId": { "type": "number", "defaultValue": null },
                            "DepositHeadId": { "type": "number", "defaultValue": null }, "SubDepositHeadId": { "type": "number", "defaultValue": null },
                            "ItemSlno": { "type": "number", "defaultValue": null }, "ReceiptHeadId": { "type": "number", "defaultValue": null },
                            "ReceiptSubheadId": { "type": "number", "defaultValue": null }, "SourceReferenceNo": { "type": "string" },
                            "VoucherNo": { "type": "string" }, "BankCode": { "type": "string" }, "BankName": { "type": "string" }, "BranchAddress": { "type": "string" },
                            "IFSC": { "type": "string" }, "AccountNo": { "type": "string" }, "Description": { "type": "string" }, "ChallanNo": { "type": "string" },
                            "DepartmentName": { "type": "string" }, "DepositorName": { "type": "string" }, "SectorName": { "type": "string" }, "BlockName": { "type": "string" },
                            "PlotName": { "type": "string" }, "GSTNo": { "type": "string" }, "ApplicantName": { "type": "string" }, "ApplicantAddress": { "type": "string" },
                            "TypeInfo": { "type": "string" }, "TypeDesc": { "type": "string" }, "PIMSReceiptStatus": { "type": "string" }, "FinancialYearCode": { "type": "string" },
                            "PaymentReceivedType": { "type": "string" }, "ReceiptHead": { "type": "string" }, "ReceiptSubHead": { "type": "string" }, "PropertyNo": { "type": "string" },
                            "LedgerAccountName": { "type": "string" }, "IsYearClosed": { "type": "boolean", "defaultValue": null }, "IsEditable": { "type": "boolean", "defaultValue": null },
                            "IsActive": { "type": "boolean", "defaultValue": null }, "ChallanAmount": { "type": "number", "defaultValue": null },
                            "TaxableAmount": { "type": "number", "defaultValue": null }, "CGSTPayableAmount": { "type": "number", "defaultValue": null },
                            "SGSTPayableAmount": { "type": "number", "defaultValue": null }, "IGSTPayableAmount": { "type": "number", "defaultValue": null },
                            "VoucherDate": { "type": "date", "defaultValue": null }, "DepositeDate": { "type": "date", "defaultValue": null },
                            "CreatedOn": { "type": "date", "defaultValue": null }, "ModifiedOn": { "type": "date", "defaultValue": null },
                            "ClearanceDate": { "type": "date", "defaultValue": null }, "StartDate": { "type": "date", "defaultValue": null },
                            "EndDate": { "type": "date", "defaultValue": null },
                            "BillStartDate": { "type": "date", "defaultValue": null }, "BillEndDate": { "type": "date", "defaultValue": null }, "BillDueDate": { "type": "date", "defaultValue": null }
                        }
                    }
                }
            }
        });
    }

    //self.BindReceiptIncomeKendoGrid = function () {
    //    jQuery("#ReceiptIncomeKendoGrid").kendoGrid({
    //        "dataBinding": self.ReceiptGridDataBindingEvent,
    //        //"dataBound": self.ReceiptGridDataBoundEvent,
    //        "columns": [
    //            { "title": "Receipt Id", "headerAttributes": { "data-field": "ReceiptIncomeId", "data-title": "Receipt Id" }, "hidden": true, "field": "ReceiptIncomeId", "encoded": true },
    //            { "title": "Receipt Voucher No", "headerAttributes": { "data-field": "VoucherNo", "data-title": "Receipt Voucher No" }, "field": "VoucherNo", "encoded": true },
    //            { "title": "Receipt Date", "headerAttributes": { "data-field": "VoucherDate", "data-title": "Receipt Date" }, "field": "VoucherDate", "format": "{0:dd-MMM-yyyy}", "encoded": true },
    //            { "title": "Deposit Date", "headerAttributes": { "data-field": "DepositeDate", "data-title": "Deposit Date" }, "field": "DepositeDate", "format": "{0:dd-MMM-yyyy}", "encoded": true },
    //            { "title": "Clearence Date", "headerAttributes": { "data-field": "ClearanceDate", "data-title": "Clearence Date" }, "field": "ClearanceDate", "format": "{0:dd-MMM-yyyy}", "encoded": true },
    //            { "title": "Challan No", "headerAttributes": { "data-field": "ChallanNo", "data-title": "Challan No" }, "field": "ChallanNo", "encoded": true },
    //            { "title": "Party Name", "headerAttributes": { "data-field": "DepositorName", "data-title": "Party Name" }, "field": "DepositorName", "encoded": true },
    //            { "title": "Amount(₹)", "attributes": { "style": "text-align:right; " }, "headerAttributes": { "data-field": "ChallanAmount", "data-title": "Amount(₹)" }, "field": "ChallanAmount", "format": "{0:n}", "encoded": true },
    //            { "title": "Bank Name", "headerAttributes": { "data-field": "BankName", "data-title": "Bank Name" }, "field": "BankName", "encoded": true },
    //            { "title": "Payment Mode", "headerAttributes": { "data-field": "PaymentReceivedType", "data-title": "Payment Mode" }, "field": "PaymentReceivedType", "encoded": true },
    //            { "title": "Cheque/DD/RTGS No", "headerAttributes": { "data-field": "SourceReferenceNo", "data-title": "Cheque/DD/RTGS No" }, "field": "SourceReferenceNo", "encoded": true },
    //            { "title": "RId", "headerAttributes": { "data-field": "RegId", "data-title": "RId" }, "field": "RegId", "encoded": true },
    //            { "title": "Status", "headerAttributes": { "data-field": "IsEditable", "data-title": "Status" }, "template": "#if(IsEditable){#\u003cspan\u003eActive\u003c/span\u003e#}else{#\u003cspan\u003eCancelled\u003c/span\u003e#}#", "field": "IsEditable", "encoded": true },
    //            { "title": "Action", "headerAttributes": { "data-field": "ReceiptIncomeId", "data-title": "Action" }, "width": "110px", "template": "#if(IsEditable){#\u003ca href=\u0027/Receipt/History/${ReceiptIncomeId}\u0027\u003eView\u003c/a\u003e#}#", "field": "ReceiptIncomeId", "filterable": false, "encoded": true }
    //        ],
    //        "pageable": { "input": true, "refresh": true, "pageSizes": [10, 50, 100, 500], "buttonCount": 5 },
    //        "sortable": true, "filterable": true,
    //        //"excel": { "fileName": "ReceiptList.xlsx", "allPages": true, "filterable": true },
    //        "resizable": true, "scrollable": { "height": "200px" },
    //        //"toolbar": { "command": [{ "name": null, "attr": " type=\"button\"", "buttonType": "ImageAndText", "text": "Export to Excel" }] },
    //        "toolbar": ["excel"],
    //        "messages": { "noRecords": "No records available." },
    //        "dataSource": {
    //            "type": (function () { if (kendo.data.transports['aspnetmvc-ajax']) { return 'aspnetmvc-ajax'; } else { throw new Error('The kendo.aspnetmvc.min.js script is not included.'); } })(),
    //            "transport": { "read": { "url": "/Receipt/GetReceiptIncomeListAsDataSource", "data": self.FilterReceiptSearchParameter }, "prefix": "" },
    //            "pageSize": 10, "page": 1, "total": 0,
    //            "serverPaging": true, "serverSorting": true, "serverFiltering": true, "serverGrouping": true, "serverAggregates": true, "filter": [],
    //            "schema": {
    //                "data": "Data", "total": "Total", "errors": "Errors",
    //                "model": {
    //                    "id": "ReceiptIncomeId",
    //                    "fields": {
    //                        "Id": { "type": "number", "defaultValue": null }, "ReceiptId": { "type": "number", "defaultValue": null },
    //                        "SourceTypeId": { "type": "number", "defaultValue": null }, "ReceiptIncomeId": { "type": "number", "defaultValue": null },
    //                        "BankId": { "type": "number", "defaultValue": null }, "BranchId": { "type": "number", "defaultValue": null },
    //                        "DepartmentId": { "type": "number", "defaultValue": null }, "PaymentReceivedViaTypeId": { "type": "number", "defaultValue": null },
    //                        "SectorId": { "type": "number", "defaultValue": null }, "BlockId": { "type": "number", "defaultValue": null },
    //                        "FinancialYearId": { "type": "number", "defaultValue": null }, "RegId": { "type": "number", "defaultValue": null },
    //                        "PlotNoId": { "type": "number", "defaultValue": null }, "ModifiedBy": { "type": "number", "defaultValue": null },
    //                        "LedgerId": { "type": "number", "defaultValue": null }, "PaymentReceiveTypeId": { "type": "number", "defaultValue": null },
    //                        "CreatedBy": { "type": "number", "defaultValue": null }, "OldReceiptId": { "type": "number", "defaultValue": null },
    //                        "DepositHeadId": { "type": "number", "defaultValue": null }, "SubDepositHeadId": { "type": "number", "defaultValue": null },
    //                        "ItemSlno": { "type": "number", "defaultValue": null }, "ReceiptHeadId": { "type": "number", "defaultValue": null },
    //                        "ReceiptSubheadId": { "type": "number", "defaultValue": null }, "SourceReferenceNo": { "type": "string" },
    //                        "VoucherNo": { "type": "string" }, "BankCode": { "type": "string" }, "BankName": { "type": "string" }, "BranchAddress": { "type": "string" },
    //                        "IFSC": { "type": "string" }, "AccountNo": { "type": "string" }, "Description": { "type": "string" }, "ChallanNo": { "type": "string" },
    //                        "DepartmentName": { "type": "string" }, "DepositorName": { "type": "string" }, "SectorName": { "type": "string" }, "BlockName": { "type": "string" },
    //                        "PlotName": { "type": "string" }, "GSTNo": { "type": "string" }, "ApplicantName": { "type": "string" }, "ApplicantAddress": { "type": "string" },
    //                        "TypeInfo": { "type": "string" }, "TypeDesc": { "type": "string" }, "PIMSReceiptStatus": { "type": "string" }, "FinancialYearCode": { "type": "string" },
    //                        "PaymentReceivedType": { "type": "string" }, "ReceiptHead": { "type": "string" }, "ReceiptSubHead": { "type": "string" }, "PropertyNo": { "type": "string" },
    //                        "LedgerAccountName": { "type": "string" }, "IsYearClosed": { "type": "boolean", "defaultValue": null }, "IsEditable": { "type": "boolean", "defaultValue": null },
    //                        "IsActive": { "type": "boolean", "defaultValue": null }, "ChallanAmount": { "type": "number", "defaultValue": null },
    //                        "TaxableAmount": { "type": "number", "defaultValue": null }, "CGSTPayableAmount": { "type": "number", "defaultValue": null },
    //                        "SGSTPayableAmount": { "type": "number", "defaultValue": null }, "IGSTPayableAmount": { "type": "number", "defaultValue": null },
    //                        "VoucherDate": { "type": "date", "defaultValue": null }, "DepositeDate": { "type": "date", "defaultValue": null },
    //                        "CreatedOn": { "type": "date", "defaultValue": null }, "ModifiedOn": { "type": "date", "defaultValue": null },
    //                        "ClearanceDate": { "type": "date", "defaultValue": null }, "StartDate": { "type": "date", "defaultValue": null },
    //                        "EndDate": { "type": "date", "defaultValue": null }
    //                    }
    //                }
    //            }
    //        },
    //        "detailInit": self.BindReceiptIncomeNestedKendoGrid,
    //        "dataBound": function () {
    //            detailExportPromises = [];
    //        },
    //        excelExport: function (e) {
    //            // prevent saving the file because we will update the workbook
    //            e.preventDefault();

    //            var workbook = e.workbook;

    //            // Export all detail grids
    //            $("#ReceiptIncomeKendoGrid [data-role=grid]").each(function () {
    //                $(this).data("kendoGrid").saveAsExcel();
    //            });

    //            // wait for all detail grids to finish exporting
    //            $.when.apply(null, detailExportPromises).then(function () {
    //                // get the export results
    //                var detailExports = $.makeArray(arguments);

    //                /*
    //                   need to recalculate the master row indexes of each export
    //                   everytime you click expand in the master grid, the master row indexes are recalculated by Kendo
    //                   e.g. you expand row 4 (which will display a grid with 6 rows), then you expand row 1 (which will display a grid with 12 rows)
    //                   when you do this, the index of "row 4" is updated with 4 + 12. So the new index of "row 4" is actually 16
    //                */

    //                // first we need to create a copy of the original values, otherwise every subsequent export will have the already updated rows and it will try to update again
    //                for (var i = 0; i < detailExports.length; i++)
    //                    detailExports[i].newMasterRowIndex = detailExports[i].masterRowIndex;

    //                //commented by skumar
    //                for (var i = 1; i < detailExports.length; i++) {
    //                    if (!detailExports[i].isDetailGrid2) {
    //                        for (var j = 0; j < i; j++) {
    //                            if (detailExports[i].newMasterRowIndex <= detailExports[j].newMasterRowIndex) {
    //                                detailExports[j].newMasterRowIndex = detailExports[j].newMasterRowIndex + detailExports[i].sheet.rows.length - 1; // -1 to discount header
    //                                if (detailExports[i].sheet.rows[detailExports[i].sheet.rows.length - 1].type == "footer")
    //                                    detailExports[j].newMasterRowIndex = detailExports[j].newMasterRowIndex - 1
    //                            }
    //                        }
    //                    }
    //                }

    //                // sort by masterRowIndex
    //                detailExports.sort(function (a, b) {
    //                    return a.newMasterRowIndex - b.newMasterRowIndex;
    //                });

    //                // merge the detail export sheet rows with the master sheet rows
    //                var rowCount = 0;
    //                for (var i = 0; i < detailExports.length; i++) {
    //                    // we need to recalculate the masterRowIndex everytime because the detailGrid2 should be inserted "in the middle" of the detailGrid
    //                    // and not simply after it as you would normally do when you have only two grids
    //                    var masterRowIndex = rowCount + detailExports[i].newMasterRowIndex + 1; // +1 to compensate for the header row

    //                    var sheet = detailExports[i].sheet;

    //                    if (sheet.rows[sheet.rows.length - 1].type == "footer")
    //                        sheet.rows.splice(-1, 1); // don't export the footer

    //                    if (detailExports[i].isDetailGrid2) {
    //                        // prepend two empty cells to each row
    //                        for (var ci = 0; ci < sheet.rows.length; ci++) {
    //                            if (sheet.rows[ci].cells[0].value) {
    //                                sheet.rows[ci].cells.unshift({});
    //                                sheet.rows[ci].cells.unshift({});
    //                            }
    //                            for (var cellIndex = 2; cellIndex < sheet.rows[ci].cells.length; cellIndex++) {
    //                                var colTitle = sheet.rows[ci].cells[cellIndex].value;
    //                                sheet.rows[ci].cells[cellIndex].background = "#C7D4E9";
    //                            }
    //                        }
    //                        rowCount = rowCount + sheet.rows.length;
    //                    }
    //                    else {

    //                        // prepend an empty cell to each row
    //                        for (var ci = 0; ci < sheet.rows.length; ci++) {
    //                            if (sheet.rows[ci].cells[0].value) {
    //                                sheet.rows[ci].cells.unshift({});
    //                            }
    //                            for (var cellIndex = 1; cellIndex < sheet.rows[ci].cells.length; cellIndex++) {
    //                                var colTitle = sheet.rows[ci].cells[cellIndex].value;
    //                                sheet.rows[ci].cells[cellIndex].background = "#CEE3F6";
    //                            }
    //                        }
    //                        rowCount = rowCount + 1;
    //                    }

    //                    // insert the detail sheet rows in the correct place
    //                    [].splice.apply(workbook.sheets[0].rows, [masterRowIndex + 1, 0].concat(sheet.rows));
    //                }

    //                // update the indexes of the rows so they are exported correctly
    //                for (var i = 0; i < workbook.sheets[0].rows.length; i++) {
    //                    workbook.sheets[0].rows[i].index = i;
    //                }

    //                // save the workbook
    //                kendo.saveAs({
    //                    dataURI: new kendo.ooxml.Workbook(workbook).toDataURL(),
    //                    fileName: "ExportR.xlsx"
    //                })
    //            });
    //        }
    //    });
    //}

    //self.BindReceiptIncomeNestedKendoGrid = function (e) {
    //    // initiallize a new jQuery Deferred http://api.jquery.com/jQuery.Deferred/
    //    var deferred = $.Deferred();

    //    // get the index of the master row
    //    var masterRowIndex = e.masterRow.index(".k-master-row");

    //    // add the deferred to the list of promises
    //    detailExportPromises.push(deferred);

    //    $("<div />").appendTo(e.detailCell).kendoGrid({
    //        columns: [
    //            { field: "ReceiptSubHead" },
    //            { field: "TaxableAmount" },
    //            { field: "CGSTPayableAmount" },
    //            { field: "SGSTPayableAmount" },
    //            { field: "IGSTPayableAmount" }
    //        ],
    //        dataSource: {
    //            "transport": { "read": { "url": "/Receipt/GetReceiptIncomeDetailByReceiptIdAsDataSource", "data": { "ReceiptIncomeId": e.data.ReceiptIncomeId } }, "prefix": "" },
    //            serverPaging: true,
    //            serverSorting: true,
    //            serverFiltering: true,
    //            filter: { field: "ReceiptIncomeId", operator: "eq", value: e.data.ReceiptIncomeId },
    //            "schema": {
    //                "data": "Data", "total": "Total", "errors": "Errors",
    //                "model": {
    //                    "id": "ReceiptIncomeId",
    //                    "fields": {
    //                        "Id": { "type": "number", "defaultValue": null }, "ReceiptId": { "type": "number", "defaultValue": null },
    //                        "SourceTypeId": { "type": "number", "defaultValue": null }, "ReceiptIncomeId": { "type": "number", "defaultValue": null },
    //                        "BankId": { "type": "number", "defaultValue": null }, "BranchId": { "type": "number", "defaultValue": null },
    //                        "DepartmentId": { "type": "number", "defaultValue": null }, "PaymentReceivedViaTypeId": { "type": "number", "defaultValue": null },
    //                        "SectorId": { "type": "number", "defaultValue": null }, "BlockId": { "type": "number", "defaultValue": null },
    //                        "FinancialYearId": { "type": "number", "defaultValue": null }, "RegId": { "type": "number", "defaultValue": null },
    //                        "PlotNoId": { "type": "number", "defaultValue": null }, "ModifiedBy": { "type": "number", "defaultValue": null },
    //                        "LedgerId": { "type": "number", "defaultValue": null }, "PaymentReceiveTypeId": { "type": "number", "defaultValue": null },
    //                        "CreatedBy": { "type": "number", "defaultValue": null }, "OldReceiptId": { "type": "number", "defaultValue": null },
    //                        "DepositHeadId": { "type": "number", "defaultValue": null }, "SubDepositHeadId": { "type": "number", "defaultValue": null },
    //                        "ItemSlno": { "type": "number", "defaultValue": null }, "ReceiptHeadId": { "type": "number", "defaultValue": null },
    //                        "ReceiptSubheadId": { "type": "number", "defaultValue": null }, "SourceReferenceNo": { "type": "string" },
    //                        "VoucherNo": { "type": "string" }, "BankCode": { "type": "string" }, "BankName": { "type": "string" }, "BranchAddress": { "type": "string" },
    //                        "IFSC": { "type": "string" }, "AccountNo": { "type": "string" }, "Description": { "type": "string" }, "ChallanNo": { "type": "string" },
    //                        "DepartmentName": { "type": "string" }, "DepositorName": { "type": "string" }, "SectorName": { "type": "string" }, "BlockName": { "type": "string" },
    //                        "PlotName": { "type": "string" }, "GSTNo": { "type": "string" }, "ApplicantName": { "type": "string" }, "ApplicantAddress": { "type": "string" },
    //                        "TypeInfo": { "type": "string" }, "TypeDesc": { "type": "string" }, "PIMSReceiptStatus": { "type": "string" }, "FinancialYearCode": { "type": "string" },
    //                        "PaymentReceivedType": { "type": "string" }, "ReceiptHead": { "type": "string" }, "ReceiptSubHead": { "type": "string" }, "PropertyNo": { "type": "string" },
    //                        "LedgerAccountName": { "type": "string" }, "IsYearClosed": { "type": "boolean", "defaultValue": null }, "IsEditable": { "type": "boolean", "defaultValue": null },
    //                        "IsActive": { "type": "boolean", "defaultValue": null }, "ChallanAmount": { "type": "number", "defaultValue": null },
    //                        "TaxableAmount": { "type": "number", "defaultValue": null }, "CGSTPayableAmount": { "type": "number", "defaultValue": null },
    //                        "SGSTPayableAmount": { "type": "number", "defaultValue": null }, "IGSTPayableAmount": { "type": "number", "defaultValue": null },
    //                        "VoucherDate": { "type": "date", "defaultValue": null }, "DepositeDate": { "type": "date", "defaultValue": null },
    //                        "CreatedOn": { "type": "date", "defaultValue": null }, "ModifiedOn": { "type": "date", "defaultValue": null },
    //                        "ClearanceDate": { "type": "date", "defaultValue": null }, "StartDate": { "type": "date", "defaultValue": null },
    //                        "EndDate": { "type": "date", "defaultValue": null }
    //                    }
    //                }
    //            }
    //        },
    //        excelExport: function (e) {
    //            // prevent saving the file
    //            e.preventDefault();

    //            // resolve the deferred
    //            deferred.resolve({
    //                masterRowIndex: masterRowIndex,
    //                sheet: e.workbook.sheets[0]
    //            });
    //        }
    //    });
    //}
}