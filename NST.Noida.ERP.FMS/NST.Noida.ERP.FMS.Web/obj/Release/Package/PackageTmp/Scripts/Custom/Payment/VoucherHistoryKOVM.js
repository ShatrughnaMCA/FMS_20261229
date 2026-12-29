
var PaymentVoucherVendorMaster = function () {
    var self = this;
    self.VoucherCode = ko.observable();
    self.VoucherNumber = ko.observable();
    self.VoucherDate = ko.observable();
    self.VendorCompanyCode = ko.observable();
    self.VendorCode = ko.observable();
    self.BankCode = ko.observable();
    self.ChequeNumber = ko.observable();
    self.ChequeDate = ko.observable();
    self.IsActive = ko.observable(true);
    self.CreatedBy = ko.observable();
    self.CreatedDate = ko.observable();
    self.ModifiedBy = ko.observable();
    self.ModifiedDate = ko.observable();
    self.PartyId = ko.observable();
    self.LedgerId = ko.observable();
    self.ModeOfPaymentCode = ko.observable();
    self.BranchLedgerCode = ko.observable();
    self.BranchCode = ko.observable();
    self.UniqueTransactionNumber = ko.observable();
    self.IsDispatch = ko.observable();
    self.LockID = ko.observable();
    self.FinancialYearCode = ko.observable("2021-22");
    self.DivisionId = ko.observable();

    self.PartyTypeId = ko.observable();
    self.VendorName = ko.observable();
    self.BankName = ko.observable();
    self.BranchName = ko.observable();
    self.Address = ko.observable();
    self.AccountNo = ko.observable();
    self.VoucherTypeId = ko.observable();
    self.PaymentBankName = ko.observable();
    self.PaymentBranchName = ko.observable();
    self.ModeOfPaymentName = ko.observable();
}

var PaymentVoucherVendorDetail = function () {
    var self = this;
    self.ID = ko.observable();
    self.VoucherCode = ko.observable();
    self.InvoiceDate = ko.observable();
    self.InvoiceNumber = ko.observable();
    self.Amount = ko.observable();
    self.AmountPaid = ko.observable();
    self.DueDate = ko.observable();
    self.DueAmount = ko.observable();
    self.Desciprtion = ko.observable();
    self.PayStatus = ko.observable();
    self.ExpenseVoucherCode = ko.observable();
    self.IsActive = ko.observable(true);
    self.CreatedBy = ko.observable();
    self.CreatedOn = ko.observable();
    self.ModifiedBy = ko.observable();
    self.ModifiedOn = ko.observable();
    self.PartyId = ko.observable();

    self.ToPay = ko.observable();
    self.PayStatusView = ko.observable();
    self.IsPay = ko.observable(false);// checked /uncheked
    self.VoucherNumber = ko.observable();
    self.VoucherDate = ko.observable();
    self.PaymentVoucherNumber = ko.observable();
}

var VendorPaymentVoucher = function (data) {
    var self = this;
    self.PaymentMasterVM = ko.observable(new PaymentVoucherVendorMaster());
    self.PaymentDetailVM = ko.observableArray([new PaymentVoucherVendorDetail()]);
    
    self.FinancialYearList = ko.observableArray([]);
    self.PaidExpenseVoucherList = ko.observableArray([]); // for popup window show
   
    self.ModeOfPaymentName = ko.observable('');

    self.VoucherTypeDropDownList = ko.observableArray(
        [
            { VoucherType: "GENERAL", VoucherTypeId: 1 },
            { VoucherType: "SALARY", VoucherTypeId: 2 },
            { VoucherType: "LAND", VoucherTypeId: 3 },
            { VoucherType: "LABOUR", VoucherTypeId: 4 },
            { VoucherType: "CASH", VoucherTypeId: 5 }
        ]
    );

    self.PartyTypeDropDownList = ko.observableArray(
        [
            { PartyType: "CONTRACTOR", PartyTypeId: 27 },
            { PartyType: "VENDOR/SUPPLIER", PartyTypeId: 71 },
            { PartyType: "ALLOTTEE/CUSTOMER/DEPOSITOR", PartyTypeId: 32 },
            { PartyType: "EMPLOYEE", PartyTypeId: 28 }
        ]
    );

    self.PaymentModeDropDownList = ko.observableArray(
        [
            { PaymentMode: "RTGS", PaymentModeId: 31 },
            { PaymentMode: "CHEQUE", PaymentModeId: 29 },
            { PaymentMode: "CASH", PaymentModeId: 68 }
        ]
    );

    self.InitializeBasicData = function () {
        self.BindFinancialYearDropDownList();
        self.BindPartyDropDownList();
        self.BindDivisionDropDown();

        self.SearchVoucherHistory();
    }

    self.PaymentMasterVM().FinancialYearCode.subscribe(function (item) {
        self.ReadPaidVoucherListByType();
    });

    self.BindFinancialYearDropDownList = function () {
        Common.Ajax('GET', '/Payment/GetFinancialYearList', {}, 'json', self.BindingFinancialYearDropDownListResponse);
    }
    self.BindingFinancialYearDropDownListResponse = function (response) {
        ko.mapping.fromJS(response, {}, self.FinancialYearList);
    }

    self.BindPartyDropDownList = function () {
        jQuery("#PartyDropDownList").kendoDropDownList({
            "change": self.ReadPaidVoucherListByType,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetPartyDetailForPaymentHistoryAsDataSource", "data": self.FilterPartyTypeId } },
                "pageSize": 100, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "PartyWithCode",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            //"template": "<span>#: data.PartyName # </span><br/><b><span>[PARTY CODE - #: data.PartyCode #]</span></b>",
            "template": "<span>#=PartyName # </span><br/><b><span>[PARTY CODE - #=PartyCode #]</span></b>",
            "dataValueField": "PartyId",
            "optionLabel": "--select--"
        });
    };

    self.FilterPartyTypeId = function () {
        return {
            PartyTypeId: self.PaymentMasterVM().PartyTypeId()
        }
    }

    self.OpenPaidDetailPopupWindow = function (data) {
        var voucherCode = data.VoucherCode;
        
        if (voucherCode != undefined && voucherCode != "") {
            Common.Ajax('GET', '/Payment/GetPaidPaymentVoucherDetails', { VoucherCode: voucherCode }, 'json', GetPaidVoucherDetailResponse);
            function GetPaidVoucherDetailResponse(response) {
                if (response != null) {
                    ko.mapping.fromJS(response.PaymentVoucherVendorMasterList, {}, self.PaidExpenseVoucherList);
                    if (response.PaymentVoucherVendorMasterList.length > 0) {
                        self.ModeOfPaymentName(response.PaymentVoucherVendorMasterList[0].ModeOfPaymentName);

                        //if (response.PaymentVoucherVendorMasterList[0].ModeOfPaymentCode != undefined && response.PaymentVoucherVendorMasterList[0].ModeOfPaymentCode == 31) {
                        //    $('#PaymentDetails').data("kendoGrid").hideColumn(4);
                        //    $('#PaymentDetails').data("kendoGrid").hideColumn(5);
                        //    $('#PaymentDetails').data("kendoGrid").hideColumn(7);
                           
                        //    self.ModeOfPaymentName(response.PaymentVoucherVendorMasterList[0].ModeOfPaymentName);
                        //}
                        //else {
                        //    $('#PaymentDetails').data("kendoGrid").showColumn(4);
                        //    $('#PaymentDetails').data("kendoGrid").showColumn(5);
                        //    //$('#PaymentDetails').data("kendoGrid").showColumn(7);
                        //    $('#PaymentDetails').data("kendoGrid").hideColumn(7);
                        //    self.ModeOfPaymentName(response.PaymentVoucherVendorMasterList[0].ModeOfPaymentName);
                        //}
                    }
                    else {
                        self.ModeOfPaymentName("Cheque");
                    }
                    $('#PaidDetailPopupWindowModal').modal('show');
                }
                else {
                    alertify.error("Provider failed to access data, try agian.");
                }
            }
        }
    }

    self.ClosePaidDetailWindow = function () {
        $('#PaidDetailPopupWindowModal').modal('hide');
    }

    self.PaymentMasterVM().VoucherTypeId.subscribe(function (item) {
        self.ReadPaidVoucherListByType();
    });

    self.FilterDivision = function () {
        return { RefId: 0 };
    }

    self.BindDivisionDropDown = function () {
        jQuery("#DivisionDropDownList").kendoDropDownList({
            "change": self.ReadPaidVoucherListByType,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetDropDownDivisionListAsDataSource", "data": self.FilterDivision } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "filter": "contains", "dataValueField": "Id", "optionLabel": "--select--"
        });
    }

    self.ReadPaidVoucherListByType = function () {
        jQuery("#VoucherHistoryContent").data("kendoGrid").dataSource.read();
    }

    self.FilterSearchVoucherParameter = function () {
        return ko.toJS(self.PaymentMasterVM());
    }

    self.SearchVoucherHistory = function () {
        var grid = jQuery("#VoucherHistoryContent").kendoGrid({
            "columns": [
                { "title": "ExVoucherCode", "field": "ExVoucherCode", "encoded": true, "hidden": true,  },
                { "title": "Department", "field": "Department", "encoded": true, "hidden": true, },
                { "title": "Division", "field": "DivisionName", "encoded": true, "width":"12%" },
                { "title": "ExpV No", "field": "ExVoucherNumber", "encoded": true, "width": "12%" },
                { "title": "ExpV Date", "field": "VoucherDate", "encoded": true, "type": "date", "format": "{0:dd-MMM-yyyy}", "width": "10%"  },
                { "title": "Party Code", "field": "PartyCode", "encoded": true, "width": "10%" },
                { "title": "Party Name", "field": "PartyName", "encoded": true },
                { "title": "Gross Amt", "field": "GrossAmount", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "width": "10%" },
                { "title": "Paid Amt", "field": "PaidAmount", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "width": "10%" },
                {
                    command: [{
                        name: "view",
                        // for click to work when there is template, add class "k-grid-[command.name]" to some element, otherwise the click handler will not be triggered
                        template: "<a href='' class='lbl-view k-grid-view'><span class='k-icon k-i-preview k-i-eye k-icon-24 k-i-view'></span>View</a>",
                        click(e) {
                            //kendo.alert("kendo alert!");
                            // prevent page scroll position change
                            e.preventDefault();
                            // e.target is the DOM element representing the button
                            var tr = $(e.target).closest("tr"); // get the current table row (tr)
                            // get the data bound to the current table row
                            var data = this.dataItem(tr);
                            self.OpenPaidDetailPopupWindow(data);
                        }
                    }],
                    width: "8%"
                }
            ],
            "toolbar": ["excel"],
            "excel": { "fileName": "PaymentHistory.xlsx", "filterable": true, "allPages": true, "proxyURL": "https://fms.mynoida.in/Budget/export" },
            "pageable": { "input": true, "buttonCount": 5, pageSizes: [50, 100, 500] }, resizable: true,
            "sortable": true, "filterable": true, "scrollable": { "height": "200px" },
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetExpenseVoucherHistoryAsDataSource", "data": self.FilterSearchVoucherParameter } },
                "pageSize": 50, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": {
                    "data": "Data",
                    "total": "Total",
                    "model": {
                        "fields": {
                            "ExVoucherCode": { "type": "number" },
                            "ExVoucherNumber": { "type": "string" },
                            "Department": { "type": "string", "defaultValue": null },
                            "DivisionName": { "type": "string" },
                            "NetPayable": { "type": "number", "defaultValue": null },
                            "PaidAmount": { "type": "number" },
                            "PartyCode": { "type": "string" },
                            "PartyName": { "type": "string" },
                            "VoucherDate": { "type": "date" }
                        }
                    }
                }
            }
        }).data("kendoGrid");
    }
}




