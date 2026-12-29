var FinancialYear = function (data) {
    var self = this;
    self.Id = ko.observable();
    self.FYStartDate = ko.observable();
    self.FYEndDate = ko.observable();
    self.FYYearCode = ko.observable();   
    self.CreatedOn = ko.observable();
    self.CreatedBy = ko.observable();
    self.ModifiedOn = ko.observable();
    self.ModifiedBy = ko.observable();

    if (data != null)
        ko.mapping.fromJS(data, {}, self);

    ko.bindingHandlers.kendoDatePicker.options = {       
    }
}

var FinancialYearKOVM = function () {
    var self = this;
    self.FinancialYearVM = ko.observable(new FinancialYear(null));
    self.ModuleList = ko.observableArray();
    self.StyleList = ko.observableArray();
    self.DocModeList = ko.observableArray();
    self.FinancialYearList = ko.observableArray();

    self.IsEnableStyle = ko.observable(false);
    self.IsEnableFillChar = ko.observable(false);

    self.SaveData = function () {
        if ($("#addEditDocument").validationEngine('validate', { validateNonVisibleFields: false })) {
            var url = '/Setup/SaveFinancialYear';
            var dataToPost = ko.toJSON(self.FinancialYearVM());
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveFinancialYearSuccessResponse);
        }
        else {
            $("#addEditDocument").validationEngine({});
        }
    }

    self.SaveFinancialYearSuccessResponse = function (response){
        if (response != null) {
            if (response.status == parseInt(_duplicateRecord)) {
                Common.DisplayError("Duplicate Data cannot be saved");
            }
            else {
                Common.DisplaySuccess('Data saved successfully.');
                window.location.href = "/Setup/FinancialYear";
            }
        }
        else
            Common.DisplayError('Something went wrong.Contant admin.');
    }

    self.CancelData = function () {
        window.location.href = '/Setup/FinancialYear';
    }

    self.BindSelectedFinancialYear = function (data) {
        ko.mapping.fromJS(data, {}, self.FinancialYearVM());
    }

    self.BindFinancialYearGrid = function () {
        jQuery("#FinancialYearGrid").kendoGrid({
            "columns": [
                { "title": "Id", "headerAttributes": { "data-field": "Id", "data-title": "Id" }, "hidden": true, "field": "Id", "encoded": true },
                { "title": "Financial Year", "headerAttributes": { "data-field": "FYYearCode", "data-title": "Financial Year" }, "field": "FYYearCode", "encoded": true },
                { "title": "Start Date", "headerAttributes": { "data-field": "FYStartDate", "data-title": "Start Date" }, "template": "#= kendo.toString(FYStartDate==\u002701/01/0001\u0027?\u0027\u0027:FYStartDate, \"dd-MMM-yyyy\") #", "field": "FYStartDate", "encoded": true },
                { "title": "End Date", "headerAttributes": { "data-field": "FYEndDate", "data-title": "End Date" }, "template": "#= kendo.toString(FYEndDate==\u002701/01/0001\u0027?\u0027\u0027:FYEndDate, \"dd-MMM-yyyy\") #", "field": "FYEndDate", "encoded": true },
                //{ "title": "Action", "headerAttributes": { "data-field": "Id", "data-title": "Action" }, "width": "80px", "template": "\u003ca  href=\u0027/Setup/AddEditFinancialYear/#=Id#\u0027\u003e\u003ci class=\u0027fa fa-edit\u0027\u003e\u003c/i\u003e\u003c/a\u003e", "field": "Id", "encoded": true },
                {
                    command: [{
                        name: "view",
                        // for click to work when there is template, add class "k-grid-[command.name]" to some element, otherwise the click handler will not be triggered
                        template: "<a href='' class='lbl-view k-grid-view'><i class='fa fa-edit'></i></a>",
                        click(e) {
                            // prevent page scroll position change
                            e.preventDefault();
                            // e.target is the DOM element representing the button
                            var tr = $(e.target).closest("tr"); // get the current table row (tr)
                            // get the data bound to the current table row
                            var data = this.dataItem(tr);
                            self.BindSelectedFinancialYear(data);
                        }
                    }],
                    width: "100px"
                }
            ],
            "pageable": { "refresh": true, "pageSizes": [10, 20, 50, 100], "buttonCount": 5 },
            "sortable": true,
            "scrollable": { "height": "200px" },
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": (
                    function () {
                        if (kendo.data.transports['aspnetmvc-ajax']) { return 'aspnetmvc-ajax'; }
                        else { throw new Error('The kendo.aspnetmvc.min.js script is not included.'); }
                    })(),
                "transport": { "read": { "url": "/Setup/GetFinancialYearLoad" }, "prefix": "" },
                "pageSize": 10, "page": 1, "total": 0, "serverPaging": true, "serverSorting": true, "serverFiltering": true, "serverGrouping": true,
                "serverAggregates": true,
                "sort": [{ "field": "FYYearCode", "dir": "desc" }],
                "filter": [],
                "schema": {
                    "data": "Data", "total": "Total", "errors": "Errors",
                    "model": {
                        "fields": {
                            "Id": { "type": "number" },
                            "FYStartDate": { "type": "date" },
                            "FYEndDate": { "type": "date" },
                            "FYYearCode": { "type": "string" },
                            "IsActive": { "type": "boolean", "defaultValue": null },
                            "CreatedBy": { "type": "number", "defaultValue": null },
                            "CreatedOn": { "type": "date", "defaultValue": null },
                            "ModifiedBy": { "type": "number", "defaultValue": null },
                            "ModifiedOn": { "type": "date", "defaultValue": null },
                            "IsCurrentFinancialYear": { "type": "boolean",  "defaultValue": null },
                            "status": { "type": "number" },
                            "NoidaBudgetAmount": { "type": "number", "defaultValue": null },
                            "PrimaryBudgetId": { "type": "number", "defaultValue": null }
                        }
                    }
                }
            }
        });
    }


}