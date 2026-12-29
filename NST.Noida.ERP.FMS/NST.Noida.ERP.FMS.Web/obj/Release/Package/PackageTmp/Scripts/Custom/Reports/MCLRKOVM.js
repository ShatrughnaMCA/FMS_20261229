var MCLRPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.DeprtmentId = ko.observable();
    self.TypeRefId = ko.observable();
    self.StartDate = ko.observable();
    self.EndDate = ko.observable();
    self.NormalRate = ko.observable();
    self.PenalRate = ko.observable();
    self.OfficeOrder = ko.observable();
    self.IsActive = ko.observable();
    self.OtherRefId = ko.observable();
    self.Optional = ko.observable();
    self.Description = ko.observable();
}

var MCLRVVM = function () {
    var self = this;
    self.MCLRVM = ko.observable(new MCLRPrototype());

    self.InitializeBasicData = function () {
        self.BindMCLRKendoGridData();
    }

    self.FilterSearchParameter = function () {
        return ko.toJS(self.MCLRVM());
    }

    self.BindMCLRKendoGridData = function () {
        var grid = jQuery("#MCLRGridContent").kendoGrid({
            "columns": [
                { "title": "Id", "field": "Id", "hidden": true, "encoded": true },
                { "title": "Office Order", "field": "OfficeOrder", "encoded": true },
                { "title": "Start Date", "field": "StartDate", "width": "15%", "encoded": true, "format": "{0:dd-MMM-yyyy}", attributes: { style: "text-align: center;" }, headerAttributes: { style: "text-align: center;" }},
                { "title": "End Date", "field": "EndDate", "width": "15%", "encoded": true, "format": "{0:dd-MMM-yyyy}", attributes: { style: "text-align: center;" }, headerAttributes: { style: "text-align: center;" } },
                { "title": "Normal Rate", "field": "NormalRate", "width": "12%", "encoded": true, "format": "{0:n}", attributes: { style: "text-align: right;" }, headerAttributes: { style: "text-align: right;" }},
                { "title": "Penal Rate", "field": "PenalRate", "width": "12%", "encoded": true, "format": "{0:n}", attributes: { style: "text-align: right;" }, headerAttributes: { style: "text-align: right;" } },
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
                //            self.RedirectBudgetById(data.DivisionId, data.TaxTypeId, data.FinancialYearCode);
                //        }
                //    }],
                //    width: "150px"
                //}
            ],
            "toolbar": ["excel"],
            "excel": { "fileName": "MCLR.xlsx", "filterable": true, "allPages": true },
            //"excelExport": self.ExportTaxGridWithTemplatesContent,
            "pageable": { "input": true, "buttonCount": 5, pageSizes: [50, 100, 500] }, resizable: true,
            "sortable": true, "filterable": true, "scrollable": { "height": "200px" },
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Report/GetMCLRReportAsDataSource", "data": self.FilterSearchParameter } },
                "pageSize": 50, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],           
                //"sort": [{ "field": "Id", "dir": "desc" }],
                "schema": {
                    "data": "Data",
                    "total": "Total",
                    "model": {
                        "fields": {
                            "Id": { "type": "number" },
                            "OfficeOrder": { "type": "string" },
                            "StartDate": { "type": "date" },
                            "EndDate": { "type": "date" },
                            "NormalRate": { "type": "number", "defaultValue": null },
                            "PenalRate": { "type": "number", "defaultValue": null }
                        }
                    }
                }
            }
        }).data("kendoGrid");
    }
}