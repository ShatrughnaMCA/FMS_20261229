var UserIdAmountPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.RoleID = ko.observable();
    self.FromAmount = ko.observable('');
    self.ToAmount = ko.observable('');
    self.Description = ko.observable('');
}

var UserIDAndAmount = function () {
    var self = this;
    self.ConfigureRoleVM = ko.observable(new UserIdAmountPrototype());

    self.RoleIDs = ko.observableArray([]);
    self.canceldata = function () {
        window.location.href = "/setup/index/207";
    }

    Common.Ajax('GET', '/Setup/GetRoleID', {}, 'json', UserDataSuccessHandler);

    function UserDataSuccessHandler(response) {
        ko.mapping.fromJS(response.Data, {}, self.RoleIDs);
        viewModel.ConfigureRoleVM().RoleID(parseInt(viewModel.ConfigureRoleVM().RoleID()));
    }

    self.SaveData = function () {
        if ($("#ID").validationEngine('validate', { validateNonVisibleFields: false }))
        {
            var Description = '';
            Description = $("#RoleIDVal").data("kendoDropDownList").text(); // $('#RoleIDVal').text();
            viewModel.ConfigureRoleVM().Description(Description);
            if (parseFloat(viewModel.ConfigureRoleVM().FromAmount()) < parseFloat(viewModel.ConfigureRoleVM().ToAmount()))
            {
                var url = '/Setup/SaveUserAmountMapping';
                var dataToPost = ko.toJSON(self.ConfigureRoleVM());
                Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', successUserDataSaveHandler);
            }
            else
            {
                Common.DisplayError("To amount should be greater then From amount.");
            }
            
        }
        else {
            $("#DARates").validationEngine({});
        }
    }

    self.fetchData = function (id) {
        if (id != null && id != undefined)
            Common.Ajax('GET', '/Setup/GetConfigureRoleById', { Id: parseInt(id) }, 'json', DataSuccessHandler);
    }

    function DataSuccessHandler(response) {
        ko.mapping.fromJS(response, {}, self.ConfigureRoleVM);
    }

    function successUserDataSaveHandler(response) {
        if (response) {
            Common.DisplaySuccess("Data Saved Successfully.");
            window.location.href = "/Setup/MapRoleAppovalAmount";
        }
        else
            Common.DisplayError('Data Already Exist');

    }
}