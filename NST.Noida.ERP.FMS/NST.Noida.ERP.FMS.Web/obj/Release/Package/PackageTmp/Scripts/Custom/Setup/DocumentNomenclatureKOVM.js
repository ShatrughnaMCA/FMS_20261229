var NomenclaturePrtotype = function () {
    var self = this;
    self.Id = ko.observable();
    self.FinancialYear = ko.observable();
    self.ModuleName = ko.observable();
    self.Description = ko.observable();
    self.ModuleType = ko.observable("Alpha Numeric");
    self.StartDate = ko.observable();
    self.EndDate = ko.observable();
    self.Prefix = ko.observable();
    self.Suffix = ko.observable();
    self.BodyLength = ko.observable(8);
    self.TotalLength = ko.observable(30);
    self.IsNumeric = ko.observable(false);
    self.CharacterFill = ko.observable('0');
    self.StartingNo = ko.observable(1);
    self.EndingNo = ko.observable(999999999);
    self.CurrentNo = ko.observable(1);
    self.CreatedOn = ko.observable();
    self.CreatedBy = ko.observable();
    self.ModifiedOn = ko.observable();
    self.ModifiedBy = ko.observable();

    self.DocumentNo = ko.observable();
    self.Message = ko.observable();
}

var DocumentNomenclatureVVM = function () {
    var self = this;
    self.DocumentVM = ko.observable(new NomenclaturePrtotype());

    self.ModuleTypeDropDownList = ko.observableArray(
        [
            { Text: "Numeric", Value: "Numeric" },
            { Text: "Alpha Numeric", Value: "Alpha Numeric" }
        ]
    );

    //self.DocumentNumberingSchemeVM = ko.observable(new DocumentNumberingScheme(null));
    //self.ModuleList = ko.observableArray();
    //self.StyleList = ko.observableArray();
    //self.DocModeList = ko.observableArray();
    //self.FinancialYearList = ko.observableArray();

    //self.IsEnableStyle = ko.observable(false);
    //self.IsEnableFillChar = ko.observable(false);

    self.InitializeBasicData = function () {
        self.BindFinancialYearDropDownList();
       
        //self.SearchDocumentNomenclaturedList();
    }

    self.BindFinancialYearDropDownList = function () {
        jQuery("#FinancialYearDropDownList").kendoDropDownList({
            "change": self.SearchDocumentNomenclaturedList,
            "dataBound": self.FinancialYearDropDownListDataBoundEvent,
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

    self.FinancialYearDropDownListDataBoundEvent = function (e) {
        var _FY = jQuery("#FinancialYearDropDownList").data("kendoDropDownList").dataSource.data().find(x => x.IsCurrentFinancialYear == true);
        self.DocumentVM().FinancialYear(_FY.FYYearCode);
        jQuery("#FinancialYearDropDownList").data("kendoDropDownList").value(_FY.FYYearCode);

        self.SearchDocumentNomenclaturedList();
    }

    self.SaveNomenclatureDetail = function () {
        if ($("#document-container").validationEngine('validate', { validateNonVisibleFields: false })) {
            var url = '/Setup/SaveDocumentNumberingScheme';
            var dataToPost = ko.toJSON(_vvm.DocumentVM());
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveNomenclatureSuccessResponse);
        }
        else {
            $("#document-container").validationEngine({});
        }
    }

    self.SaveNomenclatureSuccessResponse = function (response) {
        if (response != null) {
            if (response.status == parseInt(_duplicateRecord)) {
                Common.DisplayError("Duplicate Data cannot be saved");
            }
            else {
                Common.DisplaySuccess('Data saved successfully.');
                window.location.reload(true);
            }
        }
        else
            Common.DisplayError('Something went wrong.Contant admin.');
    }


    self.CancelData = function () {
        window.location.href = '/Setup/DocumentNomenclature';
    }

    //self.GetDocumentNumberingSchemebyId = function (Id) {
    //    if (parseInt(Id) > 0) {
    //        Common.Ajax('GET', '/Setup/GetDocumentNumberingSchemeById', { id: Id }, 'json', SuccessGetDocumentSaveHandler);

    //        function SuccessGetDocumentSaveHandler(response) {
    //            if (response != null) {
    //                ko.mapping.fromJS(response, {}, self.DocumentNumberingSchemeVM);
    //            }
    //            else
    //                Common.DisplayError('Something went wrong.Contant admin');
    //        }
    //    }
    //}

    self.FilterSearchParameter = function () {
        return ko.toJS(self.DocumentVM());
    }

    self.BindDocumentDetail = function (data) {
        //alert("grid bind");
        ko.mapping.fromJS(data, {}, self.DocumentVM);
    }

    function editGridRow(data) {
        ko.mapping.fromJS(data, {}, self.DocumentVM);
    }

    self.SearchDocumentNomenclaturedList = function () {
        jQuery("#NomenclatureKendoGrid").kendoGrid({
            "columns": [
                { "title": "Id", "hidden": true, "field": "Id", "encoded": true },
                { "title": "Financial Year", "width": "110px", "field": "FinancialYear", "encoded": true },
                { "title": "Module Name", "field": "ModuleName", "encoded": true },
                { "title": "Numbering Style", "field": "ModuleType", "encoded": true },
                { "title": "Prefix", "width": "100px", "field": "Prefix", "encoded": true },
                { "title": "Suffix", "width": "100px", "field": "Suffix", "encoded": true },
                { "title": "Length", "width": "80px", "field": "BodyLength", "encoded": true },
                { "title": "Start No", "width": "80px", "field": "StartingNo", "encoded": true },
                { "title": "End No", "width": "80px", "field": "EndingNo", "encoded": true },
                { "title": "Current No", "width": "100px", "field": "CurrentNo", "encoded": true },
                //{ "title": " ", "width": "50px", "template": "<span '@class'='fa fa-edit' onclick='self.BindDocumentNomenclatureVM(this)'>Edit</span>", "encoded": true },
                {
                    command: [{
                        name: "edit",
                        // for click to work when there is template, add class "k-grid-[command.name]" to some element, otherwise the click handler will not be triggered
                        template: "<a href='' class='lbl-view k-grid-edit'><span class='fa fa-edit'></span></a>",
                        click(e) {
                            //kendo.alert("kendo alert!");
                            // prevent page scroll position change
                            e.preventDefault();
                            // e.target is the DOM element representing the button
                            var tr = $(e.target).closest("tr"); // get the current table row (tr)
                            // get the data bound to the current table row
                            var data = this.dataItem(tr);
                            self.BindDocumentDetail(data);
                        }
                    }],
                    width: "50px"
                }
            ],
            "pageable": { "refresh": true, "pageSizes": [10, 50, 100], "buttonCount": 5 },
            "sortable": true, "scrollable": { "height": "200px" },
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": (function () { if (kendo.data.transports['aspnetmvc-ajax']) { return 'aspnetmvc-ajax'; } else { throw new Error('The kendo.aspnetmvc.min.js script is not included.'); } })(),
                "transport": { "read": { "url": "/Setup/GetNomenclatureInfoListAsDataSource", "data": self.FilterSearchParameter}, "prefix": "" },
                "pageSize": 10, "page": 1, "total": 0,
                "serverPaging": true, "serverFiltering": true, "serverGrouping": true, "serverAggregates": true,
                "sort": [{ "field": "Id", "dir": "desc" }],
                "filter": [],
                "schema": {
                    "data": "Data", "total": "Total", "errors": "Errors",
                    "model": {
                        "fields": {
                            "Id": { "type": "number" },
                            "FinancialYear": { "type": "string" },
                            "ModuleName": { "type": "string" }, "Description": { "type": "string" }, "ModuleType": { "type": "string" },
                            "StartDate": { "type": "date" }, "EndDate": { "type": "date" },
                            "Prefix": { "type": "string" }, "Suffix": { "type": "string" },
                            "BodyLength": { "type": "number" },"TotalLength": { "type": "number" },
                            "IsNumeric": { "type": "boolean" }, "CharacterFill": { "type": "string" },
                            "StartingNo": { "type": "number" }, "EndingNo": { "type": "number" }, "CurrentNo": { "type": "number" },
                            "CreatedOn": { "type": "date", "defaultValue": null },"CreatedBy": { "type": "number", "defaultValue": null },
                            "ModifiedOn": { "type": "date", "defaultValue": null },"ModifiedBy": { "type": "number", "defaultValue": null }
                        }
                    }
                }
            }
        });
    }
    
}