var GrossPayoutPrototype = function () {
    var self = this;
    self.GPAmount = ko.observable();
    self.HRAAmount = ko.observable();
    self.CCAAmount = ko.observable();
    self.PayoutId = ko.observable();
}

var GrossPayValKOVM = function () {
    var self = this;

    self.DataGrosspay = ko.observable(new GrossPayoutPrototype());

    self.CancelData = function () {
        window.location.href = "/Setup/Index/207";
    }

    self.SaveData = function () {
        if ($("#GrossPayout").validationEngine('validate', { validateNonVisibleFields: false })) {
            var url = '/Setup/SaveGrossPayData66';
            var dataToPost = ko.toJSON(self.DataGrosspay());
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', successGrossPaySaveHandler);
        }
        else {
            $("#GrossPayout").validationEngine({});
        }
    }

    function successGrossPaySaveHandler(response) {
        if (response) {
            Common.DisplaySuccess("Data Saved Successfully.");
            $("#PayoutValData").data("kendoGrid").dataSource.read();
        }
        else
            Common.DisplayError('Something went wrong, please contact admin.');

    }
}
