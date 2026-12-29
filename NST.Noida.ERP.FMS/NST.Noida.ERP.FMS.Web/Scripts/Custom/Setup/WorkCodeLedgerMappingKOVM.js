var WorkCodeVM = function () {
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
    self.LegacyAccountCode = ko.observable();
    self.WorkCodeTypeId = ko.observable();
    self.WorkType = ko.observable();

    self.AccountTypeId = ko.observable(5);
};

var WorkCodeKOVM = function () {
    var self = this;
    self.WorkCodeVM = ko.observable(new WorkCodeVM());
    self.WorkAccountCodeList = ko.observableArray([]);
    self.DepartmentList = ko.observableArray([]);
    self.WorkCircleList = ko.observableArray([]);
    self.IsWorkCircleEnable = ko.observable(true);

    self.DepartmentDropDown = ko.observableArray([]);
    self.WorkCircleDropDown = ko.observableArray([]);

    self.AccountLedgerDescending = ko.observable();

    self.InitializeBasicData = function () {
        self.BindDivisionComboBoxList();
        //self.BindDepartmentDropDown();
        self.BindWorkCodeComboBoxList();
        self.BindAccountTypeComboBoxList();
        self.BindAccountLedgerComboBoxList();

        self.SearchWorkCodeGrid();
    };

    ////Department Drop Down
    //self.BindDepartmentDropDown = function () {
    //    Common.Ajax('GET', '/Payment/GetDepartmentDropDown', {}, 'json', DepartmentBindingSuccessHandler);
    //    function DepartmentBindingSuccessHandler(response) {
    //        ko.mapping.fromJS(response, {}, self.DepartmentDropDown);
    //    }
    //};

    //self.WorkCodeVM().DepartmentId.subscribe(function (item) {
    //    if (item != "" && !isNaN(item) && item != null) {
    //        Common.Ajax('GET', '/Payment/GetSubDepartmentListByDept', { DepartmentId: item }, 'json', SubDepartmentGetSuccessHandler);
    //        function SubDepartmentGetSuccessHandler(response) {
    //            ko.mapping.fromJS(response, {}, self.WorkCircleDropDown);
    //        }
    //    }
    //    //jQuery("#ComboBoxWorkCode").data("kendoComboBox").dataSource.read();
    //    self.SearchWorkCodeGrid();
    //});

    //self.WorkCodeVM().WorkDepartmentId.subscribe(function (item) {
    //    self.SearchWorkCodeGrid();
    //});

    self.BindDivisionComboBoxList = function () {
        jQuery("#DivisionComboBoxList").kendoComboBox({
            "change": self.DivisionComboBoxChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Setup/GetDivisionListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Division",
            "dataValueField": "DivisionId",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "placeholder": "--select--"
        });
    };

    self.DivisionComboBoxChangeEvent = function (e) {
        var _id = e.sender._cascadedValue;
        if (_id != undefined && _id != "") {
            var _division = e.sender.dataSource.data().find(x => x.DivisionId == _id);
            self.WorkCodeVM().DepartmentId(_division.DepartmentId);
        }
        else {
            self.WorkCodeVM().DepartmentId('');
        }
        self.SearchWorkCodeGrid();
    };

    self.BindWorkCodeComboBoxList = function () {
        jQuery("#WorkCodeComboBoxList").kendoComboBox({
            "change": self.WorkCodeChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Setup/GetWorkCodeListAsDataSource", "data": self.FilterWorkCodeByDepartment } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "WorkCodeId",
            "dataValueField": "WorkId",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "placeholder": "--select work code--",
            "cascadeFrom": "DivisionComboBoxList",
            "cascadeFromField": "DivisionId"
        });
    };

    self.FilterWorkCodeByDepartment = function () {
        return {
            //DepartmentId: self.WorkCodeVM().DepartmentId(),
            WorkDepartmentId: self.WorkCodeVM().WorkDepartmentId()//,
            //WorkId: self.WorkCodeVM().WorkId()
        };
    };

    self.WorkCodeChangeEvent = function (e, vm) {
        //ko.mapping.fromJS(e.dataItem, {}, self.WorkCodeVM);
        //self.WorkCodeVM().WorkCodeDescription(e.dataItem.WorkCodeDescription);
        var _wcid = e.sender._cascadedValue;
        if (_wcid != "" && _wcid != undefined) {
            var wc = e.sender.dataSource._data.find(d => d.WorkId == _wcid);
            if (wc != undefined && wc != null) {
                self.WorkCodeVM().WorkCodeDescription(wc.WorkCodeDescription);
                if (wc.LedgerId != null && wc.LedgerId != "") {
                    self.WorkCodeVM().LedgerId(wc.LedgerId);
                }
                else {
                    self.WorkCodeVM().LedgerId('');
                }
                jQuery("#LedgerComboBoxList").data("kendoComboBox").dataSource.read();
            }
            else {
                self.WorkCodeVM().WorkCodeDescription('');
            }
        }
        else {
            self.WorkCodeVM().WorkCodeDescription('');
        }
    };

    self.BindAccountTypeComboBoxList = function () {
        jQuery("#AccountTypeComboBoxList").kendoComboBox({
            "change": self.AccountCategoryChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Setup/GetAccountCategoryAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "AccountCategory",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "AccountCategoryId",
            "placeholder": "--select--"
        });
    };

    self.BindAccountLedgerComboBoxList = function () {
        jQuery("#LedgerComboBoxList").kendoComboBox({
            "change": self.AccountLedgerChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Setup/GetAccountLedgerListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "LedgerName",
            "dataValueField": "LedgerId",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "placeholder": "--select--",
            "cascadeFrom": "AccountTypeComboBoxList",
            "cascadeFromField": "AccountCategoryId"
        });
    };

    self.AccountLedgerChangeEvent = function (e, vm) {
        if (e != "" && e != undefined) {
            if (e.sender._cascadedValue != "" && e.sender._cascadedValue != undefined) {
                var wc = e.sender.dataSource._data.find(d => d.LedgerId == e.sender._cascadedValue);
                if (wc != undefined && wc != null) {
                    self.AccountLedgerDescending($.trim(wc.AccountCategory) + "/" + $.trim(wc.AccountHead) + "/" + $.trim(wc.PrimaryAccount) + (wc.IntermediateAccount == null ? '' : "/" + $.trim(wc.IntermediateAccount)));
                }
                else {
                    self.AccountLedgerDescending('');
                }
            }
            else {
                self.AccountLedgerDescending('');
            }
        }
        else {
            self.AccountLedgerDescending('');
        }

        // self.SearchWorkCodeGrid();
    };

    self.SaveData = function () {
        if ($("#wc-mapping-area").validationEngine('validate', { validateNonVisibleFields: true })) {
            var url = '/Setup/SaveWorkcodeLedgerMapping';
            var dataToPost = ko.toJSON(self.WorkCodeVM());
            //Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', SuccessDocumentSaveHandler);
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.WorkCodeLedgerMappingSuccessResponse);
        }
    };

    self.WorkCodeLedgerMappingSuccessResponse = function (response) {
        if (response != null) {
            if (response.ReturnTypeId == 1) {
                Common.DisplaySuccess("Workcode Ledger mapped successfully.");
                self.WorkCodeVM().WorkId('');
                $('#WorkCodeComboBoxList').data("kendoComboBox").text('');
                self.WorkCodeVM().WorkCodeDescription(''); 
                self.WorkCodeVM().LedgerId('');
                $('#LedgerComboBoxList').data("kendoComboBox").text('');
                self.AccountLedgerDescending('');

                self.SearchWorkCodeGrid();
            }
            else {
                Common.DisplayError("Provider failed to map workcode and ledger, try again.");
            }
        }
    };

    self.CancelData = function () {
        window.location.href = "/Setup/Index";
    };

    self.SearchWorkCodeGrid = function () {
        var dataToSend = self.WorkCodeVM();
        //var dataToSend = { WorkDepartmentId: self.WorkCodeVM().DepartmentId() };
        jQuery("#WorkCodeGrid").kendoGrid({
            "dataBound": self.AutoFitColumnDataBoundEvent,
            "columns": [
                { "title": "Work Id", "headerAttributes": { "data-field": "WorkId", "data-title": "Work Id" }, "hidden": true, "field": "WorkId", "encoded": true },
                { "title": "Department", "headerAttributes": { "data-field": "WorkDepartment", "data-title": "Department" }, "width": "180px", "field": "WorkDepartment", "encoded": true },
                { "title": "Work Code", "headerAttributes": { "data-field": "WorkCodeId", "data-title": "Work Code" }, "width": "150px", "field": "WorkCodeId", "encoded": true },
                { "title": "Work Code Description", "headerAttributes": { "data-field": "WorkCodeDescription", "data-title": "Work Code Description" }, "field": "WorkCodeDescription", "encoded": true },
                { "title": "Ledger Type", "headerAttributes": { "data-field": "LedgerType", "data-title": "Ledger Type" }, "field": "LedgerType", "encoded": true },
                { "title": "Ledger Id", "headerAttributes": { "data-field": "LedgerId", "data-title": "Ledger Id" }, "width": "150px", "field": "LedgerId", "encoded": true },
                { "title": "Ledger Name", "headerAttributes": { "data-field": "LedgerName", "data-title": "Ledger Name" }, "field": "LedgerName", "encoded": true },
                { "title": "Status", "headerAttributes": { "data-field": "IsActive", "data-title": "Status" }, "width": "100px", "template": "#if(IsActive){#\u003cspan class=\u0027badge badge-success\u0027\u003eActive\u003c/span\u003e#} else {#\u003cspan class=\u0027badge badge-danger\u0027\u003eInActive\u003c/span\u003e#}#", "field": "IsActive", "filterable": false, "encoded": true },
                { "title": "Action", "headerAttributes": { "data-field": "WorkId", "data-title": "Action" }, "width": "80px", "template": "\u003ca  href=\u0027/Setup/AddEditWorkCode/#=WorkId#\u0027\u003e\u003ci class=\u0027fa fa-edit\u0027\u003e\u003c/i\u003e\u003c/a\u003e", "field": "WorkId", "sortable": false, "filterable": false, "encoded": true }
            ],
            "pageable": { "input": true, "refresh": true, "pageSizes": [10, 20, 50, 100], "buttonCount": 5 },
            "sortable": true, "filterable": true, "resizable": true, "scrollable": false,
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": (function () { if (kendo.data.transports['aspnetmvc-ajax']) { return 'aspnetmvc-ajax'; } else { throw new Error('The kendo.aspnetmvc.min.js script is not included.'); } })(),
                "transport": { "read": { "url": "/Setup/GetWorkCodeListAsDataSource", "data": dataToSend }, "prefix": "" },
                "pageSize": 10, "page": 1, "total": 0,
                "serverPaging": true, "serverSorting": true, "serverFiltering": true, "serverGrouping": true, "serverAggregates": true,
                "sort": [{ "field": "WorkId", "dir": "desc" }],
                "filter": [],
                "schema": {
                    "data": "Data", "total": "Total", "errors": "Errors",
                    "model": {
                        "fields": {
                            "WorkId": { "type": "number" },
                            "WorkCodeId": { "type": "string" },
                            "WorkCodeDescription": { "type": "string" },
                            "WorkAccountCode": { "type": "string" },
                            "WorkDepartmentId": { "type": "number", "defaultValue": null },
                            "IsActive": { "type": "boolean", "defaultValue": null },
                            "DepartmentId": { "type": "number", "defaultValue": null },
                            "LedgerId": { "type": "number", "defaultValue": null },
                            "LegacyAccountCode": { "type": "string" },
                            "WorkCodeTypeId": { "type": "number", "defaultValue": null },
                            "LedgerType": { "type": "string" },
                            "LedgerName": { "type": "string" }//,
                            //"COALedgerDetail": { "type": "object" },
                            //"DepartmentMaster": { "type": "object" }
                        }
                    }
                }
            }
        });
    };

    self.AutoFitColumnDataBoundEvent = function (e) {
        for (var i = 0; i < this.columns.length; i++) {
            this.autoFitColumn(i);
        }
    };
};