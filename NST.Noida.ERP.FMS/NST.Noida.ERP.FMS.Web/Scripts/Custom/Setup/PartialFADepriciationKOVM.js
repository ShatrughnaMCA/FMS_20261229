var FADepriciatePrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.AssetId = ko.observable();
    self.FinancialYearId = ko.observable();
    self.DepriciationRate = ko.observable();
}

var FADepriciationVM = function () {
    var self = this;
    self.FixedAssetDropDown = ko.observableArray([]);
    self.FADepriciationData = ko.observable(new FADepriciatePrototype());

    //User Drop Down
    Common.Ajax('GET', '/Setup/GetFixedAssetData', {}, 'json', UserGetSuccessHandler);
    function UserGetSuccessHandler(response) {
        ko.mapping.fromJS(response, {}, self.FixedAssetDropDown);
    }

    self.Cancel = function () {
        $('.kendo-popup-window').data("kendoWindow").close();
        self.FADepriciationData().AssetId(null);
        self.FADepriciationData().DepriciationRate(null);
    }

    self.SaveData = function () {
        if ($("#FADepPartial").validationEngine('validate', { validateNonVisibleFields: false })) {
            var url = '/Setup/SaveFADepriciationData';

            var dataToPost = ko.toJSON(self.FADepriciationData());
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', successFADepriciateSaveHandler);
        }
        else {
            $("#FADepPartial").validationEngine({});
        }
    }

    function successFADepriciateSaveHandler(response) {
        if (response) {
            Common.DisplaySuccess('Data Saved successfully.');
            self.FADepriciationData().AssetId(null);
            self.FADepriciationData().DepriciationRate(null);
            $('.kendo-popup-window').data("kendoWindow").close();
            $("#FADepGrid").data("kendoGrid").dataSource.read();
        }
        else {
            self.FADepriciationData().AssetId(null);
            self.FADepriciationData().DepriciationRate(null);
            $('.kendo-popup-window').data("kendoWindow").close();
            Common.DisplayError('Depriciation Rate for Chosen Fixed Asset already exists.');
        }
    }
}