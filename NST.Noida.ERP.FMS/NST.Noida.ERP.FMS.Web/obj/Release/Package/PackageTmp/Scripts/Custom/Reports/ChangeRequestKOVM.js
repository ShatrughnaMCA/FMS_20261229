var ChangeRequestPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.RequestId = ko.observable();
    self.RequestTypeId = ko.observable();
    self.Priority = ko.observable();
    self.DepartmentId = ko.observable();
    self.DivisionId = ko.observable();
    self.RequestRefId = ko.observable();
    self.StatusId = ko.observable();
    self.RequestorId = ko.observable();
    self.ApproverId = ko.observable();

    self.RequestType = ko.observable();
    self.Description = ko.observable();
    self.RequestRefNo = ko.observable();
    self.RequestNotes = ko.observable();
    self.MachineName = ko.observable();
    self.IPConfig = ko.observable();
    self.RequestorNotes = ko.observable();
    self.ApproverNotes = ko.observable();
    self.Remarks = ko.observable();
    self.FinancialYearCode = ko.observable();

    self.IsActive = ko.observable();

    self.RequestDate = ko.observable();
    self.ApprovalDate = ko.observable();
    self.StartDate = ko.observable();
    self.EndDate = ko.observable();
}

var ChangeRequestVVM = function () {
    var self = this;
    self.RequestVM = ko.observable(new ChangeRequestPrototype());

    //self.DepartmentDropDown = ko.observableArray([]);
    //self.DivisionDropDown = ko.observableArray([]);
    //self.FinancialYearDropDown = ko.observableArray([]);
    //self.DeductedTaxTypeDropDown = ko.observableArray([]);
    self.ModuleTypeDropDown = ko.observableArray(
        [
            { Text: "CHALLAN", Value: "CHALLAN" },
            { Text: "RECEIPT", Value: "RECEIPT" },
            { Text: "PAYMENT", Value: "PAYMENT" },
            { Text: "CHEQUE", Value: "CHEQUE" },
            { Text: "RTGS", Value: "RTGS" }
        ]
    );
    //initialize data
    self.InitializeBasicData = function (Id) {
        self.BindDepartmentDropDown();
        self.BindFinancialYearDropDown();
        self.BindDivisionDropDown();
        self.BindModuleTypeDropDown();
        self.BindRequestTypeDropDown();
        self.BindRequestorDropDown();
        self.BindApproverDropDown();

        self.SearchChangeRequest();
    }

    self.BindFinancialYearDropDown = function () {
        jQuery("#FinancialYearDropDown").kendoDropDownList({
            //"select": self.SearchDeductedTaxByType,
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

    self.BindDepartmentDropDown = function () {
        jQuery("#DepartmentDropDown").kendoDropDownList({
            //"select": self.SearchDeductedTaxByType,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetDepartmentListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Department",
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
            "optionLabel": "--select--",
            "cascadeFrom": "DepartmentDropDown",
            "cascadeFromField": "DepartmentId"
        });
    };

    self.BindModuleTypeDropDown = function () {
        jQuery("#ModuleTypeDropDown").kendoDropDownList({
            //"select": self.SearchDeductedTaxByType,
            "dataSource": {
                "data": self.ModuleTypeDropDown()
            },
            "dataTextField": "Text",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "Text",
            "optionLabel": "--select--"
        });
    };

    //self.TaxReport().DepartmentId.subscribe(function (item) {
    //    self.SearchDeductedTaxByType();
    //});

    self.BindRequestTypeDropDown = function () {
        jQuery("#RequestTypeDropDown").kendoDropDownList({
            //"select": self.DeductedTaxTypeChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetChangeRequestTypeAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Description",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "RequestId",
            "optionLabel": "--select--",
            "cascadeFrom": "ModuleTypeDropDown",
            "cascadeFromField": "RequestType"
        });
    };

    self.BindRequestorDropDown = function () {
        jQuery("#RequestorDropDown").kendoDropDownList({
            //"select": self.DeductedTaxTypeChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetUserListByTypeAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "UserName",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "UserRefId",
            "optionLabel": "--select--"//,
            //"cascadeFrom": "PartyTypeId",
            //"cascadeFromField": "PartyTypeId"
        });
    };

    self.BindApproverDropDown = function () {
        jQuery("#ApproverDropDown").kendoDropDownList({
            //"select": self.DeductedTaxTypeChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetUserListByTypeAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "UserName",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "UserRefId",
            "optionLabel": "--select--"//,
            //"cascadeFrom": "PartyTypeId",
            //"cascadeFromField": "PartyTypeId"
        });
    };

    self.SaveChangeRequestDetail = function () {
        alert("save request");
        if (self.RequestVM().DivisionId() != undefined && self.RequestVM().DivisionId() != null) {
            dataToPost = ko.toJSON(self.RequestVM());
            Common.Ajax('POST', '/Payment/SaveChangeRequest', dataToPost, 'application/json; charset=utf-8', SuccessChangeRequestSaveHandler);
            function SuccessChangeRequestSaveHandler(response) {
                if (response.Status == '5') {
                    Common.DisplaySuccess("Cancelled Cheques saved successfully.");
                    setTimeout(null, 1000);
                    window.location.href = "/Payment/ChangeRequest";
                } else {
                    Common.DisplayError(response.Message);
                }
            }
        } else {
            Common.DisplayError("no data to transfer.");
        }
    }

    self.RedirectBudgetById = function (divisionId, taxtypeid, fycode) {
        window.location.href = "/Report/TaxDeductionDetail?divisionId=" + divisionId + "&taxTypeId=" + taxtypeid + "&fycode=" + fycode;
    }

    self.SearchChangeRequest = function () {
        //var dataToSend = { DivisionId: divisionId, TaxTypeId: taxtypeId, FinancialYearCode: "2021-22", StartDate: "2021-09-01", EndDate: "2021-10-13" };
        var grid = jQuery("#ChangeRequestDetailGrid").kendoGrid({
            "columns": [
                { "title": "Id", "field": "Id", "hidden": true, "encoded": true, "headerAttributes": { "data-field": "Id", "data-title": "Id" } },
                { "title": "Division", "field": "Division", "encoded": true, "headerAttributes": { "data-field": "Division", "data-title": "Division" } },
                { "title": "RequestType", "field": "RequestType", "encoded": true, "headerAttributes": { "data-field": "RequestType", "data-title": "RequestType" } },
                { "title": "Description", "field": "Description", "encoded": true, "headerAttributes": { "data-field": "Description", "data-title": "Description" } },
                { "title": "RequestRefNo", "field": "RequestRefNo", "encoded": true, "headerAttributes": { "data-field": "RequestRefNo", "data-title": "RequestRefNo" } },
                { "title": "RequestDate", "field": "RequestDate", "encoded": true, template: "#= kendo.toString(kendo.parseDate(RequestDate, 'yyyy-MM-dd'), 'dd-MMM-yyyy') #", "headerAttributes": { "data-field": "RequestDate", "data-title": "RequestDate" } },
                { "title": "Requestor", "field": "Requestor", "encoded": true, "headerAttributes": { "data-field": "Requestor", "data-title": "Requestor" } },
            ],
            "toolbar": ["excel"],
            "excel": { "fileName": "BudgetSummary.xlsx", "filterable": true, "allPages": true, "proxyURL": "https://fms.mynoida.in/Budget/export" },
            "pageable": { "input": true, "buttonCount": 5, pageSizes: [50, 100, 500] }, resizable: true,
            "sortable": true, "filterable": true, "scrollable": { "height": "200px" },
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Report/GetChangeRequestListAsDataSource", "data": self.RequestVM() } },
                "pageSize": 50, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                //"group": [{ "field": "Division" }],
                //"aggregate": [{ "field": "ProposedAmount", "aggregate": "sum" }],
                //"sort": [{ "field": "Id", "dir": "desc" }],
                "schema": {
                    "data": "Data",
                    "total": "Total",
                    "model": {
                        "fields": {
                            "Id": { "type": "number" },
                            "Division": { "type": "string" },
                            "RequestType": { "type": "string" },
                            "Description": { "type": "string" },
                            "RequestRefNo": { "type": "string" },
                            "Requestor": { "type": "string" },
                            "RequestDate": { "type": "date" }
                        }
                    }
                }
            }
        }).data("kendoGrid");
    }

}