var SectorPrototype = function () {
    var self = this;
    self.SectorId = ko.observable();
    self.SectorName = ko.observable('');
    self.IsActive = ko.observable('true');
    self.NewSectorName = ko.observable();
};

var SectorVVM = function () {
    var self = this;
    self.SectorVM = ko.observable(new SectorPrototype());

    self.SectorInfoList = ko.observableArray([]);
    self.IsUpdate = ko.observable(false);

    self.InitializeBasicInfo = function () {
        self.BindSectorDropDownList();

    };

    self.BindSectorDropDownList = function () {
        Common.Ajax('GET', '/Setup/GetSectorData', {}, 'json', SectorNameGetSuccessHandler);
        function SectorNameGetSuccessHandler(response) {
            ko.mapping.fromJS(response.Data, {}, self.SectorInfoList);
        }
    };

    //Sector Name Drop Down


    self.SectorSelect = function (obj, event) {
        obj.SectorVM().SectorId.subscribe(function (item) {
            if (item != null && item != "" && item != undefined) {
                $.each(obj.SectorInfoList(), function (index, val) {
                    if (val.SectorId() == item) {
                        if (val.IsActive() || val.IsActive() == null)
                            self.SectorVM().IsActive("true");
                        else
                            self.SectorVM().IsActive("true");
                        return false;
                    }
                });
            }
        });
    };

    self.Cancel = function () {
        //$('.kendo-popup-window').data("kendoWindow").close();
        self.SectorVM().SectorId(null);
        self.SectorVM().NewSectorName(null);
    };

    self.SaveSectorInfo = function () {
        if ($("#form-container").validationEngine('validate', { validateNonVisibleFields: false })) {
            var url = '/Setup/SaveSectorData';
            var dataToPost = ko.toJSON(self.SectorVM());
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveSectorSuccessResponse);
        }
        else {
            $("#form-container").validationEngine({});
        }
    };

    self.SaveSectorSuccessResponse = function (response) {
        if (response) {
            Common.DisplaySuccess('Data Saved successfully.');
            self.SectorVM().SectorId(null);
            self.SectorVM().NewSectorName(null);
            //Common.Ajax('GET', '/Setup/GetSectorData', {}, 'json', SectorNameGetSuccessHandler);
            //function SectorNameGetSuccessHandler(response) {
            //    ko.mapping.fromJS(response.Data, {}, self.SectorInfoList);
            //}
            //$('.kendo-popup-window').data("kendoWindow").close();
            $("#SectorGrid").data("kendoGrid").dataSource.read();
        }
        else {
            self.SectorVM().SectorId(null);
            self.SectorVM().NewSectorName(null);
            //$('.kendo-popup-window').data("kendoWindow").close();
            Common.DisplayError('Sector Name Already Exists.');
        }
    };

};