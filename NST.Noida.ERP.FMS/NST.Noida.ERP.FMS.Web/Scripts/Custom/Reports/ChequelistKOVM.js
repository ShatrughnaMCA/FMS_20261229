var ChequePrototype = function () {
    var self = this;
    self.ID = ko.observable();
    self.ExVoucherCode = ko.observable();
    self.PyVoucherCode = ko.observable();
    self.BankId = ko.observable();
    self.BranchId = ko.observable();
    self.PartyId = ko.observable();
    self.CreatedBy = ko.observable();
    self.ModifiedBy = ko.observable();
    self.PayModeId = ko.observable();
    self.PayForTypeId = ko.observable();
    self.Status = ko.observable();
    self.LedgerId = ko.observable();
    self.RtgsChequeId = ko.observable();
    self.DivisionId = ko.observable();

    self.VoucherNumber = ko.observable();
    self.PyVoucherNo = ko.observable();
    self.ExVoucherNo = ko.observable();
    self.LockID = ko.observable();
    self.PartyCode = ko.observable();
    self.PartyName = ko.observable();
    self.ChequeNumber = ko.observable();
    self.CancelledChequeNo = ko.observable();
    self.Description = ko.observable();
    self.Remarks = ko.observable();
    self.ChequeContent = ko.observable();
    self.AmountInWords = ko.observable();
    self.ApproverI = ko.observable();
    self.ApproverII = ko.observable();
    self.PayMode = ko.observable();
    self.PayForType = ko.observable();
    self.BankName = ko.observable();
    self.BranchName = ko.observable();
    self.FinancialYearCode = ko.observable('2025-26');
    self.ChequeType = ko.observable();
    self.RequestorNotes = ko.observable();
    self.ApproverNotes = ko.observable();
    self.BankBranchCode = ko.observable();
    self.WorkCode = ko.observable();
    self.WorkCodeDescription = ko.observable();
    self.Division = ko.observable();

    self.ChequeAmount = ko.observable();
    self.PayableAmount = ko.observable();
    self.PaidAmount = ko.observable();
    self.TotalAmount = ko.observable();

    self.ChequeDate = ko.observable();
    self.CancelledChequeDate = ko.observable();
    self.CreatedOn = ko.observable();
    self.ModifiedOn = ko.observable();
    var fdt = new Date();
    var tdt = fdt.setDate(fdt.getDate() - 15);
    //self.FromDate = ko.observable(tdt);
    //self.ToDate = ko.observable(fdt);

    self.FromDate = ko.observable();
    self.ToDate = ko.observable();
    self.ChequePrintDate = ko.observable();
    self.DispatchDate = ko.observable();
    self.RequestDate = ko.observable();

    self.IsDispatch = ko.observable();
    self.IsChequePrinted = ko.observable();
    self.IsActive = ko.observable();
    self.IdList = ko.observableArray([]);
    self.ChequeList = ko.observableArray([]);
};

var ChequeListReportVVM = function () {
    var self = this;
    self.ChequeVM = ko.observable(new ChequePrototype()); 

    self.DivisionDropDownList = ko.observableArray([]);
    self.FinancialYearDropDownList = ko.observableArray([]);
    self.BankDropDownList = ko.observableArray([]);

    self.DispatchedChequeList = ko.observableArray([]);

    //initialize data
    self.InitializeBasicData = function (Id) {
        self.BindFinancialYearDropDownList();
        self.BindDivisionDropDownList();
        self.BindBankDropDownList();

        self.ChequeVM().ToDate(new Date());
        var _date = new Date();
        _date.setDate(_date.getDate() - 1);
        self.ChequeVM().FromDate(new Date(new Date().setDate(new Date().getDate() - 1)));

        self.BindDispatchedChequeList();
    };

    self.FinancialYearDataBoundEvent = function (e) {
        var fy = e.sender.dataSource.data().find(x => x.IsCurrentFinancialYear == true);
        if (fy != null && fy != undefined) {
            self.ChequeVM().FinancialYearCode(fy.FinancialYear);
            jQuery("#FinancialYearDropDownList").data("kendoDropDownList").value(fy.FinancialYear);
        }
    };

    self.BindFinancialYearDropDownList = function () {
        jQuery("#FinancialYearDropDownList").kendoDropDownList({
            //"change": self.SearchPaymentChecklist,
            "dataBound": self.FinancialYearDataBoundEvent,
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

    self.BindDivisionDropDownList = function () {
        jQuery("#DivisionDropDownList").kendoDropDownList({
            //"change": self.SearchPaymentChecklist,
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

    self.BindBankDropDownList = function () {
        jQuery("#BankDropDownList").kendoDropDownList({
            //"change": self.DeductedTaxTypeChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetBankListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "BankName",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            //"template": "\u003clabel\u003e#: data.PartyName #   \u003c/br\u003e\u003cb\u003e[Party Code - #: data.PartyCode #]\u003c/b\u003e\u003c/label\u003e",
            "dataValueField": "BankId",
            "optionLabel": "--select--"//,
            //"cascadeFrom": "PartyTypeId",
            //"cascadeFromField": "PartyTypeId"
        });
    };

    self.BindDispatchedChequeList = function () {
        var _fdate = new Date($('#FromDate').val()).toISOString().split('T')[0];
        var _tdate = new Date($('#ToDate').val()).toISOString().split('T')[0];
        //var datatosend = { FinancialYearCode: $('#FinancialYearDropDownList').val(), BankId: $('#BankDropDownList').val(), DivisionId: $('#DivisionkDropDownList').val(), FromDate: _fdate, ToDate: _tdate };
        var datatosend = ko.toJSON(self.ChequeVM);
        Common.Ajax('GET', '/Report/GetDispatchedChequeListAsDataSource', datatosend, 'json', GetPaymentDetailSuccessHandler);
        function GetPaymentDetailSuccessHandler(response) {
            if (response != null) {
                ko.mapping.fromJS(response.Data, {}, self.DispatchedChequeList);
            }
        }
    };

    self.DownloadSelectedChequeList = function () {
        var selectedList = self.DispatchedChequeList().filter(x => x.IsDispatch() == true);
        let emptyList = [];
        let chequeList = [];
        if (selectedList != undefined && selectedList.length > 0) {
            for (let i = 0; i < selectedList.length; i++) {
                let id = selectedList[i].ID();
                let chq = selectedList[i].ChequeNumber();
                emptyList.push(id);
                chequeList.push(chq);
            }

            window.location.href = "/Report/DownloadSelectedChequeListPDFReport?fycode=" + self.ChequeVM().FinancialYearCode() + "&bankId=" + self.ChequeVM().BankId() + "&divisionId=" + self.ChequeVM().DivisionId() + "&sdate=" + self.ChequeVM().FromDate().toJSON() + "&edate=" + self.ChequeVM().ToDate().toJSON() + "&liststring=" + JSON.stringify(chequeList);
        }
        else {
            alertify.error("Please select atleast one Cheque Number");
        }
    };

    self.DownloadChequeList = function () {
        window.location.href = "/Report/DownloadChequeListPDFReport?fycode=" + self.ChequeVM().FinancialYearCode() + "&bankId=" + self.ChequeVM().BankId() + "&divisionId=" + self.ChequeVM().DivisionId() + "&sdate=" + self.ChequeVM().FromDate().toJSON() + "&edate=" + self.ChequeVM().ToDate().toJSON();// + "&edate=2022-09-21"; 
    };

    self.DeductedTaxTypeChangeEvent = function () {
        self.SearchPaymentChecklist();
    };

    self.SearchCheckListParameter = function () {
        return ko.toJS(self.ChequeVM());  
    };

    self.SearchDispatchedChequeList = function () {
        //self.BindDispatchedChequeList();

        var formData = new FormData($("#cheque-list-ontainer").get(0)); //to do
        if (formData != null) {
            $.ajax({
                url: '/Report/GetDispatchedChequeListAsDataSource',
                type: "POST",
                data: formData,
                contentType: false,
                enctype: 'multipart/form-data',
                processData: false,
                success: function (response) {
                    if (response != null && response != '') {
                        ko.mapping.fromJS(response.Data, {}, self.DispatchedChequeList);
                    }
                }
            });
        }
    };

    self.SearchPaymentChecklist = function () {   
        var grid = jQuery("#TaxReportContent").kendoGrid({
            "columns": [
                { "title": "ID", "field": "ID", "hidden": true, "encoded": true },
                { "title": "Select", "field": "ID", "encoded": true, "selectable": "true", "template": "<input class='k-checkbox' 'type'='checkbox' />" },
                { "title": "Cheque No", "field": "ChequeNumber", "encoded": true },
                { "title": "Exp Voucher", "field": "ExVoucherNo", "encoded": true, "headerAttributes": { "data-field": "ExVoucherNo", "data-title": "Exp VoucherNo" } },
                { "title": "Pay Voucher", "field": "PyVoucherNo", "encoded": true, "headerAttributes": { "data-field": "PyVoucherNo", "data-title": "Pay VoucherNo" } },
                { "title": "Payment Date", "field": "PyVoucherDate", "encoded": true, template: "#= kendo.toString(kendo.parseDate(PyVoucherDate, 'yyyy-MM-dd'), 'dd-MM-yyyy') #" },
                { "title": "Cheque Date", "field": "ChequeDate", "encoded": true, template: "#= kendo.toString(kendo.parseDate(ChequeDate, 'yyyy-MM-dd'), 'dd-MM-yyyy') #" },
                { "title": "Division", "field": "Division", "encoded": true },
                { "title": "Amount", "field": "ChequeAmount", "encoded": true, "format": "{0:c0}", "headerAttributes": { "data-field": "ChequeAmount", "data-title": "Amount" }, attributes: { style: "text-align: right;" } },
                { "title": "Bank Code", "field": "BankBranchCode", "encoded": true, "headerAttributes": { "data-field": "BankBranchCode", "data-title": "Bank Code" } },
                { "title": "Bank Name", "field": "BankName", "encoded": true, "headerAttributes": { "data-field": "BankName", "data-title": "Bank Name" } },
                { "title": "PartyCode", "field": "PartyCode", "encoded": true, "headerAttributes": { "data-field": "PartyCode", "data-title": "Pay VoucherNo" } },
                { "title": "Party Name", "field": "PartyName", "encoded": true, "headerAttributes": { "data-field": "PartyName", "data-title": "Pay VoucherNo" } },
                { "title": "Workcode", "field": "WorkCode", "encoded": true, "headerAttributes": { "data-field": "Workcode", "data-title": "Workcode" } },
                { "title": "Workcode Description", "field": "WorkCodeDescription", "encoded": true, "headerAttributes": { "data-field": "WorkCodeDescription", "data-title": "Workcode" } },
                { "title": "I Auth", "field": "ApproverI", "encoded": true, "headerAttributes": { "data-field": "ApproverI", "data-title": "ApproverI" } },
                { "title": "II Auth", "field": "ApproverII", "encoded": true, "headerAttributes": { "data-field": "ApproverII", "data-title": "ApproverII" } },
                { "title": "Remarks", "field": "ApproverNotes", "encoded": true, "headerAttributes": { "data-field": "ApproverNotes", "data-title": "Workcode" } }
            ],
            "toolbar": ["excel"],
            "excel": { "fileName": "PaidChequelist.xlsx", "filterable": true, "allPages": true },
            "excelExport": self.ExportExcelWithHeaderTemplate,
            "pageable": { "input": true, "buttonCount": 5, pageSizes: [10, 50, 100, 500] }, resizable: true,
            "sortable": true, "filterable": true, "scrollable": { "height": "200px" },
            "selectable": "multiple, row",
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Report/GetDispatchedChequeListAsDataSource", "data": self.SearchCheckListParameter } },
                "pageSize": 10, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": {
                    "data": "Data",
                    "total": "Total",
                    "model": {
                        "fields": {
                            "DivisionId": { "type": "number" },
                            "ChequeNumber": { "type": "string" },
                            "Division": { "type": "string" },
                            "ExVoucherNo": { "type": "string" },
                            "PyVoucherNo": { "type": "string" },
                            "BankBranchCode": { "type": "string" },
                            "BankName": { "type": "string" },
                            "PartyCode": { "type": "string" },
                            "PartyName": { "type": "string" },
                            "Workcode": { "type": "string" },
                            "WorkcodeDescription": { "type": "string" },
                            "ApproverI": { "type": "string" },
                            "ApproverII": { "type": "string" },
                            "ApproverNotes": { "type": "string" },
                            "ChequeAmount": { "type": "number", "defaultValue": null },
                            "ChequeDate": { "type": "date" }
                        }
                    }
                }
            },
            "dataBound": function (e) {
                for (var i = 0; i < this.columns.length; i++) {
                    this.autoFitColumn(i);
                }
                $(".checkbox").bind("click", function (e) {
                    e.stopPropagation();
                    $(e.target).closest("tr").toggleClass("k-selected");
                });
                var rows = e.sender.element.find("tr");
                rows.each(function (e) {
                    $(this).children().first().on("click", onFirstTDClick);
                });
            },
            "change": function (e) {
                $('tr').find('[type=checkbox]').prop('checked', false);
                $('tr.k-selected').find('[type=checkbox]').prop('checked', true);
            }
        }).data("kendoGrid");
    };

    function onFirstTDClick(e) {
        e.stopPropagation();
        var tr = $(e.target).closest("tr");

        tr.find('[type=checkbox]').prop('checked', !tr.hasClass("k-selected"));
        tr.toggleClass("k-selected");
    };

    self.ExportExcelWithHeaderTemplate = function (e) { 
        var hname = "Cheque List";
        var hnameSubstring = " [ From " + $('#StartDate').val() + " To " + $('#EndDate').val() + " ]";
        var tcolnanme = "TDS";

        //if (ttn == "Deduction") {
        //    hname = $('#DivisionDropDownList').data("kendoDropDownList").text() + hnameSubstring;
        //    tcolnanme = $('#DeductedTaxTypeDropDown').data("kendoDropDownList").text();
        //}
        //else {
        //    hname = "Income Tax Report" + hnameSubstring;
        //    tcolnanme = "TDS";
        //}

        hname = "Cheque List Report: " + $('#DivisionDropDownList').data("kendoDropDownList").text() + hnameSubstring;

        var data = e.data;
        var gridColumns = e.sender.columns;
        var sheet = e.workbook.sheets[0];

        var sheet = e.workbook.sheets[0];
        sheet.frozenRows = 2;
        sheet.mergedCells = ["A1:O1"];
        sheet.name = "Cheque Report";

        var myHeaders = [{
            value: hname.toUpperCase(),
            textAlign: "center",
            background: "#7a7a7a",
            color: "#ffffff",
            font: "bold",
            fontSize: 16,
            border: 1,
            borderColor: "#000"
        }];

        sheet.rows.splice(0, 0, { cells: myHeaders, type: "header", height: 30 });

    }

};