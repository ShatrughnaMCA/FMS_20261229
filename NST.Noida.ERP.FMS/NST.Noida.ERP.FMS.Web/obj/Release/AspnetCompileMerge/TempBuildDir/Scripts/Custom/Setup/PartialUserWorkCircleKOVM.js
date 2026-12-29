var UserCirclePrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.UserId = ko.observable('');
    self.WorkCircleId = ko.observable();
}

var UserWorkCircleVM = function () {
    var self = this;
    self.UserDropDown = ko.observableArray([]);
    self.WorkCircleDropDown = ko.observableArray([]);
    self.UserWorkCircleData = ko.observable(new UserCirclePrototype());
    
    //User Drop Down
    Common.Ajax('GET', '/Setup/GetUserData', {}, 'json', UserGetSuccessHandler);
    function UserGetSuccessHandler(response) {
        ko.mapping.fromJS(response, {}, self.UserDropDown);
    }

    //WorkCircle Drop Down
    Common.Ajax('GET', '/Setup/GetWorkCircleData', {}, 'json', WorkCircleGetSuccessHandler);
    function WorkCircleGetSuccessHandler(response) {
        ko.mapping.fromJS(response, {}, self.WorkCircleDropDown);
    }

    self.Cancel = function () {
        $('.kendo-popup-window').data("kendoWindow").close();
        self.UserWorkCircleData().UserId(null);
        self.UserWorkCircleData().WorkCircleId(null);
    }

    self.SaveData = function () {
        if ($("#UserWCPartial").validationEngine('validate', { validateNonVisibleFields: false })) {
            var url = '/Setup/SaveUserWorkCircleData';

            var dataToPost = ko.toJSON(self.UserWorkCircleData());
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', successUserWorkCircleSaveHandler);
        }
        else {
            $("#UserWCPartial").validationEngine({});
        }
    }

    function successUserWorkCircleSaveHandler(response) {
        if (response) {
            Common.DisplaySuccess('Data Saved successfully.');
            self.UserWorkCircleData().UserId(null);
            self.UserWorkCircleData().WorkCircleId(null);
            $('.kendo-popup-window').data("kendoWindow").close();
            $("#UserWCGrid").data("kendoGrid").dataSource.read();
        }
        else {
            self.UserWorkCircleData().UserId(null);
            self.UserWorkCircleData().WorkCircleId(null);
            $('.kendo-popup-window').data("kendoWindow").close();
            Common.DisplayError('User With Given Work Circle Already Exists.');
        }
    }
}
