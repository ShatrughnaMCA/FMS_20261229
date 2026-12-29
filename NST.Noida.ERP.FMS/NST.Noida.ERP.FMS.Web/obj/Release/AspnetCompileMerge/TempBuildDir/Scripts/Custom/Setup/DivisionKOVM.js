var DivisionPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.DivisionId = ko.observable();
    self.DivisionName = ko.observable();
    self.DepartmentId = ko.observable();
    self.IsActive = ko.observable(true);
    self.PIMSDeptId = ko.observable();
}

var DivisionAreaPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.DivisionId = ko.observable();
    self.SectorId = ko.observable();
    self.VillageId = ko.observable();
    self.IsActive = ko.observable(true);
    self.AreaType = ko.observable("SECTOR");

    self.IsVillage = ko.observable(false);
}

var DivisionVVM = function () {
    var self = this;
    self.DivisionVM = ko.observable(new DivisionPrototype());
    self.DivisionAreaVM = ko.observable(new DivisionAreaPrototype());

    self.DepartmentList = ko.observableArray([]);
    self.DivisionList = ko.observableArray([]);
    self.SectorList = ko.observableArray([]);
    self.VillageList = ko.observableArray([]);
    self.DivisionAreaList = ko.observableArray([]);
    self.DivisionAreaList.push(new DivisionAreaPrototype());

    self.AreaTypeList = ko.observableArray(
        [
            { Text: "SECTOR", Value: 'SECTOR' },
            { Text: "VILLAGE", Value: 'VILLAGE' }
        ]
    );

    self.ActivePage = ko.observable();
    self.PageHeader = ko.observable("Add Division & Area");

    self.InitializeBasicInfo = function (id) {
        if (id != undefined && id != '') {
            self.PageHeader("Edit Division & Area");
            self.BindDivisionDetailById(id);
        }
       
        self.BindDivisionList();
        self.BindSectorList();
        self.BindVillageList();

        self.BindDepartmentDropDownList();
        self.BindDivisionDropDownList();
    }

    self.BindDepartmentDropDownList = function () {
        jQuery("#DepartmentDropDownList").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Setup/GetDepartmentListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "DepartmentName",
            "dataValueField": "DepartmentId",
            "optionLabel": "--department--",
            "filter": "contains",
            "height": 290,
            "minLength": 3
        });
    };

    self.BindDivisionDropDownList = function () {
        jQuery("#DivisionDropDownList").kendoDropDownList({
            "change": self.DivisionDropDownChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Setup/GetDivisionListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Division",
            "dataValueField": "DivisionId",
            "optionLabel": "--division--",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "cascadeFrom": "DepartmentDropDownList",
            "cascadeFromField": "DepartmentId"
        });
    };

    self.DivisionDropDownChangeEvent = function (e) {
        if (e.sender._old > 0) {
            //alert(e.sender._old);
            var dvzn = jQuery("#DivisionDropDownList").data("kendoDropDownList").dataSource.data().find(x => x.DivisionId == e.sender._old);
            self.DivisionVM().DivisionName(dvzn.Division);
        }
        else {
            self.DivisionVM().DivisionName('');
        }
    }


    self.BindDivisionList = function () {
        Common.Ajax('GET', '/Setup/GetDivisionListAsDataSource', {}, 'json', self.DivisionListSuccessResponse);
    }
    self.DivisionListSuccessResponse = function (response) {
        ko.mapping.fromJS(response.Data, {}, self.DivisionList);
    }

    self.BindSectorList = function () {
        Common.Ajax('GET', '/Setup/GetSectorListAsDataSource', {}, 'json', self.SectorListSuccessResponse);
    }
    self.SectorListSuccessResponse = function (response) {
        ko.mapping.fromJS(response.Data, {}, self.SectorList);
    }
    self.BindVillageList = function () {
        Common.Ajax('GET', '/Setup/GetVillageListAsDataSource', {}, 'json', self.VillageListSuccessResponse);
    }
    self.VillageListSuccessResponse = function (response) {
        ko.mapping.fromJS(response.Data, {}, self.VillageList);
    }

    self.AddDivisionAreaList = function () {
        self.DivisionAreaList.push(new DivisionAreaPrototype());
    }
    self.RemoveAreaFromDivisionAreaList = function (row) {
        self.DivisionAreaList.remove(row);
    }

    self.SaveDivisionData = function () {
        if ($("#division-content").validationEngine('validate', { validateNonVisibleFields: true })) {
            var url = '/Setup/SaveDivisionDetail';
            var dataToPost = ko.toJSON(self.DivisionVM);
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveDivisionSuccessResponse);
        }
    }
    self.SaveDivisionSuccessResponse = function (response) {
        if (response != null) {
            Common.DisplaySuccess("Data saved successfully.");
        }
    }

    self.SaveDivisionAreaData = function () {
        //$("#loader").show();
        var data = [];
        if ($("#division-area-content").validationEngine('validate', { validateNonVisibleFields: true })) {
            var url = '/Setup/SaveDivisionAreaList';
            var dataToPost = ko.toJSON(self.DivisionAreaList);
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveDivisionAreaSuccessResponse);
        }
    }

    self.SaveDivisionAreaSuccessResponse = function (response) {
        if (response != null) {
            Common.DisplaySuccess("Data saved successfully.");
        }
    }

    self.BindDivisionDetailById = function (id) {
        if (id != undefined) {
            Common.Ajax('GET', '/Setup/GetDivisionListAsDataSource', { DivisionId: parseInt(id) }, 'json', DivisionDetailSuccessResponse);

            function DivisionDetailSuccessResponse(response) {
                ko.mapping.fromJS(response.Data, {}, self.DivisionList);
                //ko.mapping.fromJS(response.Data[0], {}, self.DivisionVM);
                var _division = response.Data[0];
                self.DivisionVM().Id(_division.Id);
                self.DivisionVM().DivisionId(_division.DivisionId);
                self.DivisionVM().DivisionName(_division.Division);
                self.DivisionVM().DepartmentId(_division.DepartmentId);
                self.DivisionVM().PIMSDeptId(_division.PIMS_DepartmentId);
                self.DivisionVM().IsActive(_division.IsActive);
                //jQuery("#DepartmentDropDownList").data("kendoDropDownList").dataSource.Value(response.Data[0].DepartmentId);
               
                self.BindDivisionAreaListByDivisionId(id);
            }
        }
    }

    self.BindDivisionAreaListByDivisionId = function (id) {
        if (id != undefined) {
            Common.Ajax('GET', '/Setup/GetDivisionAreaListAsDataSource', { DivisionId: parseInt(id) }, 'json', DivisionAreaListSuccessResponse);

            function DivisionAreaListSuccessResponse(response) {
                ko.mapping.fromJS(response.Data, {}, self.DivisionAreaList);
            }
        }
    }
}
