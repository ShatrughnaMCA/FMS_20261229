var BlockPrototype = function () {
    var self = this;
    self.BlockId = ko.observable();
    self.BlockName = ko.observable('');
    self.IsActive = ko.observable('true');
    self.NewBlockName = ko.observable();
};

var BlockVVM = function () {
    var self = this;
    self.BlockVM = ko.observable(new BlockPrototype());
    self.BlockList = ko.observableArray([]);
    //self.BlockData = ko.observable(new BlockPrototype());
    self.IsUpdate = ko.observable(false);

    self.InitializeBasicInfo = function () {
        self.BindBlockDropDownList();
    };

    self.BindBlockDropDownList = function () {
        Common.Ajax('GET', '/Setup/GetBlockData', {}, 'json', BlockNameGetSuccessHandler);
        function BlockNameGetSuccessHandler(response) {
            ko.mapping.fromJS(response.Data, {}, self.BlockList);
        }
    };

    //Block Name Drop Down


    self.BlockSelect = function (obj, event) {
        obj.BlockVM().BlockId.subscribe(function (item) {
            if (item != null && item != "" && item != undefined) {
                $.each(obj.BlockList(), function (index, val) {
                    if (val.BlockId() == item) {
                        if (val.IsActive() || val.IsActive() == null)
                            self.BlockVM().IsActive("true");
                        else
                            self.BlockVM().IsActive("true");
                        return false;
                    }
                });
            }
        });
    };

    self.Cancel = function () {
        //$('.kendo-popup-window').data("kendoWindow").close();
        self.BlockVM().BlockId(null);
        self.BlockVM().NewBlockName(null);
    };

    self.SaveData = function () {
        if ($("#form-container").validationEngine('validate', { validateNonVisibleFields: false })) {
            var url = '/Setup/SaveBlockData';
            var dataToPost = ko.toJSON(self.BlockVM());
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveBlockSuccessResponse);
        }
        else {
            $("#form-container").validationEngine({});
        }
    };

    self.SaveBlockSuccessResponse = function (response) {
        if (response) {      
            Common.DisplaySuccess('Data Saved successfully.');
            self.BlockVM().BlockId(null);
            self.BlockVM().NewBlockName(null);
            //Common.Ajax('GET', '/Setup/GetBlockData', {}, 'json', BlockNameGetSuccessHandler);
            //function BlockNameGetSuccessHandler(response) {
            //    ko.mapping.fromJS(response.Data, {}, self.BlockNameCombo);
            //}
            //$('.kendo-popup-window').data("kendoWindow").close();
            $("#BlockGrid").data("kendoGrid").dataSource.read();
        }
        else {
            self.BlockVM().BlockId(null);
            self.BlockVM().NewBlockName(null);
            //$('.kendo-popup-window').data("kendoWindow").close();
            Common.DisplayError('Block Name Already Exists.');
        }
    };

};