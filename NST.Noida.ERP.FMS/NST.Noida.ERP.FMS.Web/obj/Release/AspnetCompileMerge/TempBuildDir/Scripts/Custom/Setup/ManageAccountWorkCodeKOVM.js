var WorkCodePrototype = function () {
    var self = this;
    self.WorkId = ko.observable();
    self.WorkCodeId = ko.observable();
    self.WorkCodeDescription = ko.observable();
    self.WorkAccountCode = ko.observable();
    self.WorkDepartmentId = ko.observable();
    self.IsActive = ko.observable(true);
    self.CreatedBy = ko.observable();
    self.ModifiedOn = ko.observable();
    self.ModifiedBy = ko.observable();
    self.DepartmentId = ko.observable();
    self.LedgerId = ko.observable();
}

var WorkCodeKOVM = function () {
    var self = this;
    self.WorkCodeVM = ko.observable(new WorkCodePrototype());
    self.WorkAccountCodeList = ko.observableArray([]);
    self.DepartmentList = ko.observableArray([]);
    self.WorkCircleList = ko.observableArray([]);
    self.IsWorkCircleEnable = ko.observable(true);

    self.AccountCategoryList = ko.observableArray([]);

    self.AccountCategoryId = ko.observable();

    self.ActionType = ko.observable("UPDATE");

    self.InitializeBasicData = function () {
        self.BindWorkCodeCombobox();
        self.BindDepartmentCombobox();
        self.BindDivisionComboBox();
        //self.GetWorkAccountCode();
        self.BindAccountCategoryCombobox();
        self.BindLedgerAccountHead();
        
        //self.GetDepartment();
        //self.GetAllWorkCircle();
        self.BindWorkCodeKendoGrid();
    }

    //self.GetDepartment = function () {
    //    Common.Ajax('GET', '/Common/GetDepartmentListAsDataSource', null, 'json', DepartmentSuccessHandler);

    //    function DepartmentSuccessHandler(response) {
    //        ko.mapping.fromJS(response.Data, {}, self.DepartmentList);
    //    }
    //}

    self.BindWorkCodeCombobox = function () {
        jQuery("#WorkCodeComboBox").kendoComboBox({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetWorkcodeListAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "WorkCodeId", "dataValueField": "WorkId", "filter": "contains", "optionLabel": "---select---"
        });
    }

    self.BindDepartmentCombobox = function () {
        jQuery("#DepartmentComboBox").kendoComboBox({
            "change": self.ReadWorkcodeKendoGridData,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {"read": {"url": "/Common/GetDepartmentListAsDataSource"}},
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Department", "dataValueField": "DepartmentId", "filter": "contains", "optionLabel": "---select---"
        });
    }

    self.BindDivisionComboBox = function () {
        jQuery("#DivisionComboBox").kendoComboBox({
            "change": self.ReadWorkcodeKendoGridData,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetDivisionListAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Division", "dataValueField": "DivisionId", "filter": "contains", "optionLabel": "---select---",
            "cascadeFrom": "DepartmentComboBox", "cascadeFromField": "DepartmentId"
        });
    }

    self.BindAccountCategoryCombobox = function () {
        Common.Ajax('GET', '/Setup/GetAccountCategoryAsDataSource', {}, 'json', AccountCategorySuccessResponse);

        function AccountCategorySuccessResponse(response) {
            ko.mapping.fromJS(response.Data, {}, self.AccountCategoryList);
        }
    }

    self.BindLedgerAccountHead = function () {
        Common.Ajax('GET', '/Setup/GetLedgerAccountDetailAsDataSource', { AccountCategoryId: self.AccountCategoryId() }, 'json', LedgerAccountSuccessResponse);

        function LedgerAccountSuccessResponse(response) {
            ko.mapping.fromJS(response.Data, {}, self.WorkAccountCodeList);
            //workCodeKOVM.WorkCodeVM().LedgerId(_vvm.WorkCodeVM().LedgerId())
        }
    }

    //self.GetWorkAccountCode = function () {
    //    Common.Ajax('GET', '/Setup/GetWorkAccountCodeDD', { accountHeadId: 5 }, 'json', WorkAccountCodeSuccessHandler);
        
    //    function WorkAccountCodeSuccessHandler(response) {
    //        ko.mapping.fromJS(response, {}, self.WorkAccountCodeList);
    //        //workCodeKOVM.WorkCodeVM().LedgerId(_vvm.WorkCodeVM().LedgerId())
    //    }
    //}

    

    self.AccountHeadBreadCrumb = function () {
        var AccountHeadBreadCrumb = '';
        $.each(self.WorkAccountCodeList(), function (index, item) {
            if (item.LedgerId() == _vvm.WorkCodeVM().LedgerId()) {
                AccountHeadBreadCrumb = item.AccountHead() + " / " + item.PrimaryAccount() + (item.IntermediateAccount() != null ? (" / " + item.IntermediateAccount()) : "");
                return false;
            }
        });
        return AccountHeadBreadCrumb;
    }

    //self.WorkCodeVM().DepartmentId.subscribe(function (data) {
    //    if (data != undefined) {
    //        if (self.DepartmentList() != null) {

    //            var IsWorkCircleExits = ko.utils.arrayFirst(self.DepartmentList(), function (item) {
    //                if (item.DepartmentId() == parseInt(data))
    //                    return item.IsWorkCircle() == true;
    //            });
    //            if (IsWorkCircleExits) {
    //                Common.Ajax('GET', '/Setup/GetWorkCirclebyDepartmentId', { departmentId: parseInt(data) }, 'json', WorkCirclebyDepartmentIdSuccessHandler);
    //                function WorkCirclebyDepartmentIdSuccessHandler(response) {
    //                    ko.mapping.fromJS(response, {}, self.WorkCircleList);
    //                    self.IsWorkCircleEnable(true);
    //                }
    //            } else {
    //                self.WorkCodeVM().WorkDepartmentId('');
    //                ko.mapping.fromJS([], {}, self.WorkCircleList);
    //                self.IsWorkCircleEnable(false);
    //            }
    //        }
    //    }
    //})

    //self.GetAllWorkCircle = function () {
    //    Common.Ajax('GET', '/Setup/GetAllWorkCircle', null, 'json', WorkCirclebyProjectCategorySuccessHandler);

    //    function WorkCirclebyProjectCategorySuccessHandler(response) {
    //        ko.mapping.fromJS(response, {}, self.WorkCircleList);
    //    }
    //}

   
    self.EditWorkCodeData = function (data) {
        if (data != undefined) {
            Common.Ajax('GET', '/Setup/GetWorkCodeByWorkCodeId', { workCodeId: parseInt(data) }, 'json', WorkCodeByWorkCodeIdSuccessHandler);

            function WorkCodeByWorkCodeIdSuccessHandler(response) {
                ko.mapping.fromJS(response, {}, self.WorkCodeVM);
            }
        }
    }

    self.SaveData = function () {
        if ($("#addEditWorkCode").validationEngine('validate', { validateNonVisibleFields: true })) {
            var url = '/Setup/SaveWorkCode';
            var dataToPost = ko.toJSON(workCodeKOVM.WorkCodeVM());
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', SuccessDocumentSaveHandler);

            function SuccessDocumentSaveHandler(response) {
                if (response != null) {
                    if (response.Status == 5) {
                        Common.DisplaySuccess(response.Message);
                        window.location.href = "/Setup/ManageWorkCode";
                    }
                    else { Common.DisplayError(response.Message); }
                }
            }
        }
    }

    self.CancelData = function () {
        window.location.href = "/Setup/ManageAccountWorkCode";
    }

    self.ReadWorkcodeKendoGridData = function () {
        $('#WorkcodeKendoGrid').data("kendoGrid").dataSource.read();
    }

    self.FilterGridSearchParameter = function () {
        return {
            "DepartmentId": self.WorkCodeVM().DepartmentId(),
            "WorkDepartmentId": self.WorkCodeVM().WorkDepartmentId()
        }
    }

    self.WorkcodeKendoGridAutoFitColumnWidth = function (e) {
        for (var i = 0; i < this.columns.length; i++) {
            this.autoFitColumn(i);
        }
    }

    self.BindWorkCodeKendoGrid = function () {
        jQuery("#WorkcodeKendoGrid").kendoGrid({
            "dataBound": self.WorkcodeKendoGridAutoFitColumnWidth,
            "columns": [
                { "title": "Work Id", "headerAttributes": { "data-field": "WorkId", "data-title": "Work Id" }, "hidden": true, "field": "WorkId", "encoded": true },
                { "title": "Work Code", "headerAttributes": { "data-field": "WorkCodeId", "data-title": "Work Code" }, "width": "150px", "field": "WorkCodeId", "encoded": true },
                { "title": "Charge Account", "headerAttributes": { "data-field": "LedgerName", "data-title": "Charge Account" }, "width": "150px", "template": "#if(LedgerName!=null){# #=LedgerName# #} else {#--#}#", "field": "LedgerName", "encoded": true },
                { "title": "Division", "headerAttributes": { "data-field": "WorkDepartment", "data-title": "Department" }, "width": "150px", "template": "#if(WorkDepartment!=null){# #=WorkDepartment# #} else {#--#}#", "field": "WorkDepartment", "encoded": true },
                { "title": "Description", "headerAttributes": { "data-field": "WorkCodeDescription", "data-title": "Description" }, "field": "WorkCodeDescription", "encoded": true },
                { "title": "Status", "headerAttributes": { "data-field": "IsActive", "data-title": "Status" }, "width": "100px", "template": "#if(IsActive){#\u003cspan class=\u0027badge badge-success\u0027\u003eActive\u003c/span\u003e#} else {#\u003cspan class=\u0027badge badge-danger\u0027\u003eInActive\u003c/span\u003e#}#", "field": "IsActive", "filterable": false, "encoded": true },
                { "title": "Action", "headerAttributes": { "data-field": "WorkId", "data-title": "Action" }, "width": "80px", "template": "\u003ca  href=\u0027/Setup/AddEditWorkCode/#=WorkId#\u0027\u003e\u003ci class=\u0027fa fa-edit\u0027\u003e\u003c/i\u003e\u003c/a\u003e", "field": "WorkId", "sortable": false, "filterable": false, "encoded": true }
            ],
            "pageable": { "input": true, "refresh": true, "pageSizes": [10, 50, 100, 500], "buttonCount": 5 },
            "sortable": true, "filterable": true, "resizable": true, "scrollable": false,
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": (function () { if (kendo.data.transports['aspnetmvc-ajax']) { return 'aspnetmvc-ajax'; } else { throw new Error('The kendo.aspnetmvc.min.js script is not included.'); } })(),
                "transport": { "read": { "url": "/Setup/GetWorkcodeListAsDataSource", "data": self.FilterGridSearchParameter } },
                "pageSize": 10, "page": 1, "total": 0, "serverPaging": true, "serverSorting": true, "serverFiltering": true, "serverGrouping": true, "serverAggregates": true,
                "sort": [{ "field": "WorkId", "dir": "desc" }], "filter": [],
                "schema": {
                    "data": "Data", "total": "Total", "errors": "Errors",
                    "model": {
                        "fields": {
                            "WorkId": { "type": "number" }, "WorkCodeId": { "type": "string" }, "WorkCodeDescription": { "type": "string" },
                            "WorkAccountCode": { "type": "string" }, "WorkDepartmentId": { "type": "number", "defaultValue": null },
                            "IsActive": { "type": "boolean", "defaultValue": null }, "CreatedOn": { "type": "date", "defaultValue": null },
                            "CreatedBy": { "type": "number", "defaultValue": null }, "ModifiedOn": { "type": "date", "defaultValue": null },
                            "ModifiedBy": { "type": "number", "defaultValue": null }, "DepartmentId": { "type": "number", "defaultValue": null },
                            "LedgerId": { "type": "number", "defaultValue": null }, "LegacyAccountCode": { "type": "string" },
                            "WorkCodeTypeId": { "type": "number", "defaultValue": null }, "WorkCodeBudget": { "type": "number", "defaultValue": null },
                            "WorkCodeBudgetBalance": { "type": "number", "defaultValue": null }, "ExpenseAmount": { "type": "number", "defaultValue": null },
                            "ProjectName": { "type": "string" }, "COALedgerDetail": { "type": "object" }, "DepartmentMaster": { "type": "object" }
                        }
                    }
                }
            },
            //"dataBound": function AutofitKendoGridColumnWidth(e) {
            //    for (var i = 0; i < this.columns.length; i++) {
            //        this.autoFitColumn(i);
            //    }
            //}
        });
    }
}