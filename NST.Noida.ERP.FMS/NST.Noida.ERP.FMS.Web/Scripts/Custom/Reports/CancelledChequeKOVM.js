var ChequeDispatchPrototype = function () {
    var self = this;
    self.ID = ko.observable();
    self.ExVoucherCode = ko.observable();
    self.PyVoucherCode = ko.observable();
    self.BankId = ko.observable();
    self.BranchId = ko.observable();
    self.PartyId = ko.observable();
    self.CreatedBy = ko.observable();
    self.ModifiedBy = ko.observable();
    self.PayModeId = ko.observable("29");
    self.PayForTypeId = ko.observable();
    self.Status = ko.observable();
    self.LedgerId = ko.observable();
    self.RtgsChequeId = ko.observable();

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
    self.FinancialYearCode = ko.observable("2022-23");
    self.ChequeType = ko.observable();
    self.RequestorNotes = ko.observable();
    self.ApproverNotes = ko.observable();
    self.BankBranchCode = ko.observable();

    self.ChequeAmount = ko.observable();
    self.PayableAmount = ko.observable();
    self.PaidAmount = ko.observable();
    self.TotalAmount = ko.observable();

    self.ChequeDate = ko.observable();
    self.CancelledChequeDate = ko.observable();
    self.CreatedOn = ko.observable();
    self.ModifiedOn = ko.observable();
    var cdt = new Date();
    cdt.setDate(cdt.getDate() - 15);
    self.FromDate = ko.observable(cdt);
    self.ToDate = ko.observable(new Date());
    self.ChequePrintDate = ko.observable();
    self.DispatchDate = ko.observable();
    self.RequestDate = ko.observable();

    self.IsDispatch = ko.observable();
    self.IsChequePrinted = ko.observable();
    self.IsActive = ko.observable();

    self.BankCode = ko.observable();
    self.BranchCode = ko.observable();
    self.BranchLedgerCode = ko.observable();
}

var ChequeVVM = function () {
    var self = this;
    self.ChequeDispatch = ko.observable(new ChequeDispatchPrototype());

    self.ChequeDispatchList = ko.observableArray([]);
    self.FinancialYearDropDown = ko.observableArray([]);

    self.ActivePage = ko.observable("CancelCheque");

    //initialize data to cancel cheque
    self.InitializeBasicData = function (Id) {
        self.ActivePage = ko.observable("CancelCheque");
        self.BindFinancialYearDropDown();
        self.BindBankDropDownList();
        //self.BindBankBranchDropDownList();
        self.BindChequeNoDropDown();

        self.BindNewChequeBankDropDownList();
        self.BindNewBankBranchDropDownList();
    }

    //initialize data for Cancelled Cheque Report
    self.InitializeBasicDataForChequeReport = function (Id) {
        self.ActivePage = ko.observable("CancelledChequeReport");
        self.BindFinancialYearDropDown();
        
        self.SearchCancelledCheque();
    }

    self.SearchCancelledChequeReport = function () {
        if (self.ActivePage() == "CancelledChequeReport") {
            jQuery("#CancelledChequeListGrid").data("kendoGrid").dataSource.read();
        }
        //self.SearchCancelledCheque();
    }

    self.BindFinancialYearDropDown = function () {
        jQuery("#FinancialYearDropDownList").kendoDropDownList({
            "change": self.SearchCancelledChequeReport,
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

    self.BindBankDropDownList = function () {
        jQuery("#BankId").kendoDropDownList({
            "change": self.ReadChequeDropDownList,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetBankListAsDataSource", } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "BankName", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    }
    
    //self.BindBankBranchDropDownList = function () {
    //    jQuery("#BranchId").kendoDropDownList({
    //        "change": self.ReadChequeDropDownList,
    //        "dataSource": {
    //            "type": "aspnetmvc-ajax",
    //            "transport": { "read": { "url": "/Common/GetBanksBranchListAsDataSource" } },
    //            "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
    //            "schema": { "data": "Data", "total": "Total" }
    //        },
    //        "dataTextField": "BranchName", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---",
    //        "cascadeFrom": "BankId", "cascadeFromField": "BankId"
    //    });
    //}

    self.BindNewChequeBankDropDownList = function () {
        jQuery("#BankCode").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetBankListAsDataSource", } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "BankName", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    }

    self.BindNewBankBranchDropDownList = function () {
        jQuery("#BranchCode").kendoDropDownList({
            //"change": self.ReadChequeDropDownList,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetBanksBranchListAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "BranchName", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---",
            "cascadeFrom": "BankCode", "cascadeFromField": "BankId"
        });
    }

    self.FilterChequeType = function () {
        var _chequeType = self.ChequeDispatch().PayModeId() == 31 ? "RTGS" : "PARTYCHEQUE";
        self.ChequeDispatch().ChequeType(_chequeType);
        //return {
        //    ChequeType: self.ChequeDispatch().PayModeId() == 31 ? "RTGS" : "PARTYCHEQUE"           
        //}
        return ko.toJS(self.ChequeDispatch());
    }

    self.BindChequeNoDropDown = function () {
        jQuery("#ChequeNoDropDownList").kendoDropDownList({
            "select": self.ChequeNumberSelectEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetChequeListByTypeAsDataSource", "data": self.FilterChequeType } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "ChequeNumber",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "ChequeNumber",
            "optionLabel": "--select--"
        });
    };

    self.ChequeNumberSelectEvent = function (e) {
        self.ChequeDispatch().PyVoucherNo(e.dataItem.PyVoucherNo);
        self.ChequeDispatch().CancelledChequeDate(e.dataItem.ChequeDate);
        //$('#k-ChequeDate').data("kendoDatePicker").value(e.dataItem.ChequeDate);
        self.ChequeDispatch().ChequeAmount(e.dataItem.ChequeAmount);
        self.ChequeDispatch().PyVoucherCode(e.dataItem.PyVoucherCode);
        self.ChequeDispatch().ExVoucherCode(e.dataItem.ExVoucherCode);
        self.ChequeDispatch().ExVoucherNo(e.dataItem.ExVoucherNo);
        self.ChequeDispatch().BankId(e.dataItem.BankId);
        self.ChequeDispatch().BankName(e.dataItem.BankName);
        self.ChequeDispatch().BranchId(e.dataItem.BranchId);
        self.ChequeDispatch().BranchName(e.dataItem.BranchName);
        self.ChequeDispatch().BankBranchCode(e.dataItem.BankBranchCode);
        self.ChequeDispatch().RtgsChequeId(e.dataItem.RtgsChequeId);
        self.ChequeDispatch().LockID(e.dataItem.LockID);
    }

    self.ChequeDispatch().PayModeId.subscribe(function (item) {
        //var chequetype = item == "31" ? "RTGS" : "PARTYCHEQUE";
        //self.ChequeDispatch().PayModeId(item);
        //self.ChequeDispatch().ChequeType(chequetype);
        //jQuery("#ChequeNoDropDownList").data("kendoDropDownList").dataSource.read();
        self.ReadChequeDropDownList();
    });

    self.ReadChequeDropDownList = function () {
        var chequetype = self.ChequeDispatch().PayModeId() == "31" ? "RTGS" : "PARTYCHEQUE";
        //self.ChequeDispatch().PayModeId(item);
        self.ChequeDispatch().ChequeType(chequetype);
        jQuery("#ChequeNoDropDownList").data("kendoDropDownList").dataSource.read();
    }

    self.AddCancelledCheque = function () {
        var wcdata = new ChequeDispatchPrototype();
        ko.mapping.fromJS(self.ChequeDispatch(), {}, wcdata);
        //self.ChequeDispatchList.push(ko.toJS(self.ChequeDispatch()));
        self.ChequeDispatchList.push(wcdata);
        //self.SearchChequeForCancellation();
       // var cheqNo = 
    }

    self.RemoveChequeDetail = function (data) {
        self.ChequeDispatchList.remove(function (item) { return (item.CancelledChequeNo() == data.CancelledChequeNo()); });
    }

    self.SaveCancelledChequeDetail = function () {
        if (self.ChequeDispatch().CancelledChequeNo() != undefined && self.ChequeDispatch().CancelledChequeNo() != null) {
            dataToPost = ko.toJSON(self.ChequeDispatch());
            Common.Ajax('POST', '/Payment/SaveChequeCancellationInfo', dataToPost, 'application/json; charset=utf-8', SuccessCancelledChequeSaveHandler);
            function SuccessCancelledChequeSaveHandler(response) {
                if (response.Status == '1') {
                    Common.DisplaySuccess("Cancelled Cheques saved successfully.");
                    setTimeout(null, 1000);
                    window.location.reload(true);
                } else {
                    Common.DisplayError(response.Message);
                }
            }
        } else {
            Common.DisplayError("no data to transfer.");
        }
    }

    self.DownloadCancelledChequeReport = function () {
        window.location.href = "/Report/DownloadCancelledChequeReport?fromDate=" + self.ChequeDispatch().FromDate().toJSON() + "&toDate=" + self.ChequeDispatch().ToDate().toJSON();
        //window.location.href = "/Report/DownloadCancelledChequeReport?fromDate=" + "2022-06-15" + "&toDate=" + "2022-06-15";
    }
    
    self.RedirectBudgetById = function (divisionId, taxtypeid, fycode) {
        window.location.href = "/Report/TaxDeductionDetail?divisionId=" + divisionId + "&taxTypeId=" + taxtypeid + "&fycode=" + fycode;
    }
    self.CancelledChequeListGridAutoFitColumn = function (e) {
        for (var i = 0; i < this.columns.length; i++) {
            this.autoFitColumn(i);
        }
    }
    self.FilterSearchParameter = function () {
        return ko.toJS(self.ChequeDispatch());
    }
    //CancelledChequeNo
    self.SearchCancelledCheque = function () {
        //var dataToSend = { DivisionId: divisionId, TaxTypeId: taxtypeId, FinancialYearCode: "2021-22", StartDate: "2021-09-01", EndDate: "2021-10-13" };
        //var dataToSend = self.ChequeDispatch();
        var grid = jQuery("#CancelledChequeListGrid").kendoGrid({
            "columns": [
                { "title": "Id", "field": "ID", "hidden": true, "encoded": true, "headerAttributes": { "data-field": "ID", "data-title": "Id" } },
                { "title": "Cheque No", "field": "CancelledChequeNo", "encoded": true, "headerAttributes": { "data-field": "CancelledChequeNo", "data-title": "Exp VoucherNo" } },
                { "title": "Exp Voucher", "field": "ExVoucherNo", "encoded": true, "headerAttributes": { "data-field": "ExVoucherNo", "data-title": "Exp VoucherNo" } },
                { "title": "Pay Voucher", "field": "PyVoucherNo", "encoded": true, "headerAttributes": { "data-field": "PyVoucherNo", "data-title": "Pay VoucherNo" } },
                { "title": "Bank", "field": "BankName", "encoded": true, "headerAttributes": { "data-field": "BankName", "data-title": "Bank Name" } },
                { "title": "Cheque Date", "field": "CancelledChequeDate", "encoded": true, "type": "date", "format": "{0:dd-MM-yyyy}", "headerAttributes": { "data-field": "CancelledChequeDate", "data-title": "Cheque Date" } },
                { "title": "Cheque Amount", "field": "ChequeAmount", "encoded": true, "format": "{0:C}", "headerAttributes": { "data-field": "ChequeAmount", "data-title": "Amount" }, attributes: { style: "text-align: right;" } },
                { "title": "Notes", "field": "RequestorNotes", "encoded": true, "headerAttributes": { "data-field": "RequestorNotes", "data-title": "Requestor Notes" } },
                { "title": "Financial Year", "field": "FinancialYearCode", "encoded": true, "headerAttributes": { "data-field": "FinancialYearCode", "data-title": "FY Year" }, attributes: { style: "text-align: right;" } },
            ],
            "toolbar": ["excel"],
            "excel": { "fileName": "CancelledChequeReport.xlsx", "filterable": true, "allPages": true, "proxyURL": "https://fms.mynoida.in/Budget/export" },
            "pageable": { "input": true, "buttonCount": 5, pageSizes: [50, 100, 500] }, resizable: true,
            "sortable": true, "filterable": true, "scrollable": { "height": "200px" },
            "messages": { "noRecords": "No records available." },
            "dataBound": self.CancelledChequeListGridAutoFitColumn,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Report/GetCancelledChequeListAsDataSource", "data": self.FilterSearchParameter } },
                "pageSize": 50, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                //"group": [{ "field": "Department" }],
                //"aggregate": [{ "field": "ProposedAmount", "aggregate": "sum" }],
                //"sort": [{ "field": "Id", "dir": "desc" }],
                "schema": {
                    "data": "Data",
                    "total": "Total",
                    "model": {
                        "fields": {
                            "ID": { "type": "number" },
                            "BankName": { "type": "string" },
                            "ExVoucherNo": { "type": "string" },
                            "PyVoucherNo": { "type": "string" },
                            "FinancialYearCode": { "type": "string" },
                            "ChequeAmount": { "type": "number", "defaultValue": null },
                            "CancelledChequeDate": { "type": "date" },
                            "CancelledChequeNo": { "type": "string" }
                        }
                    }
                }
            }
        }).data("kendoGrid");
    }

    //self.SearchChequeForCancellation = function () {
    //    var grid = jQuery("#CancelChequeList").kendoGrid({
    //        "columns": [
    //            //{ "title": "Id", "field": "ID", "hidden": true, "encoded": true, "headerAttributes": { "data-field": "ID", "data-title": "Id" } },
    //            { "title": "CancelledChequeNo", "field": "CancelledChequeNo", "encoded": true, "headerAttributes": { "data-field": "CancelledChequeNo", "data-title": "Division" } },
    //            { "title": "Cheque Amount", "field": "ChequeAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "ChequeAmount", "data-title": "Amount" }, attributes: { style: "text-align: right;" } },
    //            { "title": "New Cheque No", "field": "ChequeNumber", "encoded": true, "headerAttributes": { "data-field": "ChequeNumber", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" } }
    //        ],
    //        "messages": { "noRecords": "No records available." },
    //        "dataSource": {
    //            "dataType": "jsonp",
    //            "data": self.ChequeDispatchList,
    //            "schema": {
    //                "data": "Data",
    //                "total": "Total",
    //                "model": {
    //                    "fields": {
    //                        //"ID": { "type": "number" },
    //                        "CancelledChequeNo": { "type": "string" },
    //                        "ChequeAmount": { "type": "number", "defaultValue": null },
    //                        "ChequeNumber": { "type": "string" }
    //                        //"ModfiedDate": { "type": "date" }
    //                    }
    //                }
    //            }
    //        }
    //    }).data("kendoGrid");
    //}
}