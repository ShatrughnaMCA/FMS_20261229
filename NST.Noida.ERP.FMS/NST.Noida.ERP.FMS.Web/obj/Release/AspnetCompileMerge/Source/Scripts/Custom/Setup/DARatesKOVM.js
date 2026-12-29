var DARatePrototype = function () {
    var self = this;
    self.DARateDate = ko.observable();
    self.DARateSixth = ko.observable('');
    self.DARateSeventh = ko.observable('');
    self.DARateId = ko.observable();
}

var DARateValKOVM = function () {
    var self = this;

    self.DataDARates = ko.observable(new DARatePrototype());

    self.CancelData = function () {
        window.location.href = "/Setup/Index/207";
    }

    self.SaveData = function () {
        if ($("#DARates").validationEngine('validate', { validateNonVisibleFields: false })) {
            var url = '/Setup/SaveDARateData';
            var dataToPost = ko.toJSON(self.DataDARates());
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', successDARateSaveHandler);
        }
        else {
            $("#DARates").validationEngine({});
        }
    }

    function successDARateSaveHandler(response) {
        if (response) {
            Common.DisplaySuccess("Data Saved Successfully.");
            $("#DARateValData").data("kendoGrid").dataSource.read();
        }
        else
            Common.DisplayError('Something went wrong, please contact admin.');

    }
}