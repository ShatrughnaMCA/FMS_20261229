var UserPrototype = function () {
    var self = this;
    self.UserRefId = ko.observable();
    self.UserName = ko.observable();
    self.Password = ko.observable();
    self.FirstName = ko.observable();
    self.MiddleName = ko.observable();
    self.LastName = ko.observable();
    self.Email = ko.observable("skumar@svam.com");
    self.Mobile = ko.observable();
    self.UserProfile = ko.observable();
    self.UserProfileId = ko.observable();
    self.OptionalId = ko.observable();

    self.ApplicationId = ko.observable();
    self.Application = ko.observable();
    self.DepartmentId = ko.observable();
    self.Department = ko.observable();
    self.RoleId = ko.observable();
    self.RoleName = ko.observable();

    self.NewPassword = ko.observable();
    self.ConfirmPassword = ko.observable();
    self.ActionType = ko.observable();
    self.FilterType = ko.observable();
    self.ReturnType = ko.observable();

    self.FullName = ko.computed(function () {
        var fname = (self.FirstName() != undefined && self.FirstName() != "" && self.FirstName() != null) ? (self.FirstName() + " " ): "";
        var mname = (self.MiddleName() != "" && self.MiddleName() != undefined && self.MiddleName() != null) ? (self.MiddleName() + " ") : "";
        var lname = (self.LastName() != undefined && self.LastName() != "" && self.LastName() != null) ? self.LastName() : "";
        return fname + mname + lname;
    });

    self.AppRoleMenusList = ko.observableArray([]);
}

var RolePrototype = function () {
    var self = this;
    self.RoleId = ko.observable();
    self.RoleName = ko.observable();
    self.RoleDescription = ko.observable();
    self.RoleInDepartment = ko.observable();
    self.RoleType = ko.observable();
    
    self.ApplicationId = ko.observable();
    self.Application = ko.observable();
    
    self.ActionType = ko.observable("1");

    self.MenusList = ko.observableArray([]);
    self.RoleAppUserMappedList = ko.observableArray([]);
}

var MenuPrototype = function () {
    var self = this;
    
    self.MenuId = ko.observable();
    self.MenuPathId = ko.observable();
    self.MenuName = ko.observable();
    self.ParentMenuName = ko.observable();
    self.RoleId = ko.observable();
    self.RoleName = ko.observable();
    self.ApplicationId = ko.observable();
    self.ApplicationName = ko.observable();

    self.IsMenuActive = ko.observable();
    self.IsWrite = ko.observable();
    self.IsRead = ko.observable();
    self.IsUpdate = ko.observable();
    self.IsDelete = ko.observable();   
}

var UserMasterVVM = function () {
    var self = this;
    self.UserVM = ko.observable(new UserPrototype());
    self.RoleVM = ko.observable(new RolePrototype());
    self.MenuVM = ko.observable(new MenuPrototype());

    self.DepartmentList = ko.observableArray([]);
    self.DivisionList = ko.observableArray([]);
    self.MenuList = ko.observableArray([]);
    self.UserList = ko.observableArray([]);
    self.RoleAppUserMappedList = ko.observableArray([]);

    self.KendoGridUsersList = ko.observableArray([]);
    self.UsersMappedDepartmentList = ko.observableArray([]);

    self.ActionType = ko.observable("RoleMapping");
    self.ActivePage = ko.observable("ChangePassword");

    //initialize data
    self.InitializeBasicData = function (Id) {
        self.BindDepartmentList();
        self.BindDivisionList();
        self.BindApplicationComboBox();
        self.BindRoleComboBox();
        self.BindUserComboBox();
        //self.SearchBudgetAllocations();
        if (self.ActionType() == "RoleMapping") {
            self.SearchApplicationUsers();
        }
    }

    self.InitializeUserManagement = function () {
        self.BindApplicationComboBox();
        self.BindRoleComboBox();
        self.SearchApplicationUsers();
    }

    self.InitializeForUserRegistration = function () {
        self.BindApplicationComboBox();
        self.BindDepartmentList();
        self.BindDivisionList();
        self.BindUserComboBox();
        self.BindDepartmentComboBox();
        self.BindRoleComboBox();
    }

    self.InitializeDepartmentMapping = function () {
        self.ActionType("DepartmentMapping");
        self.ActivePage("DepartmentMapping");

        //self.BindUserComboBox();
        self.BindRegisteredUserComboBox();
        self.BindDepartmentComboBox();

        //self.SearchDepartmentUsers();
    }

    self.InitializeManageRole = function () {
        self.BindUpdateRoleComboBox();
        self.SearchRoleMaster();
    }

    self.InitializeForRoleMapping = function () {
        self.ActionType("RoleMapping");
        self.ActivePage("RoleMapping");

        self.BindApplicationComboBox();
        self.BindRoleComboBox();
        //self.BindUserComboBox();
        self.BindRegisteredUserComboBox();

        //self.SearchApplicationUsers();
        self.SearchRoleMappedUsersList();
    }

    self.InitializeManageAppMenu = function () {
        self.BindApplicationComboBox();
        self.BindMenuComboBox();
        self.SearchMenuMaster();
    }

    self.InitializeForRoleMenuMapping = function () {
        self.BindApplicationComboBox();
        self.BindRoleComboBox();
        self.ActionType("MenuMapping");
        self.ActivePage("MenuMapping");
    }

    self.InitializeChangePassword = function () {
        self.ActivePage("ChangePassword");
        self.BindLoginUserComboBox();
    }

    self.BindDepartmentList = function () {
        Common.Ajax('GET', '/Common/GetDepartmentListAsDataSource', { }, 'json', self.BindDepartmentListSuccessResponse);
    }

    self.BindDepartmentListSuccessResponse = function (response) {
        ko.mapping.fromJS(response.Data, {}, self.DepartmentList);
    }

    self.BindDivisionList = function () {
        Common.Ajax('GET', '/Common/GetDivisionListAsDataSource', {}, 'json', self.BindDivisionListSuccessResponse);
    }

    self.BindDivisionListSuccessResponse = function (response) {
        ko.mapping.fromJS(response.Data, {}, self.DivisionList);
    }

    self.BindRegisteredUserComboBox = function () {
        jQuery("#UserComboBox").kendoComboBox({
            "change": self.UserNameChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Home/GetUserListAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "UserName",
            "filter": "contains",
            "dataValueField": "UserRefId",
            "placeholder": "--select--",
            "template": "<label>#=FullName# <b>[#=UserName#]</b></label>"
        });
    };

    self.BindApplicationComboBox = function () {
        jQuery("#ApplicationComboBox").kendoComboBox({
            "change": self.ApplicationRoleChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Home/GetApplicationListAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "ApplicationName",
            "filter": "contains",
            "dataValueField": "ApplicationId",
            "placeholder": "--select--"
        });
    };

    self.BindDepartmentComboBox = function () {
        jQuery("#DepartmentComboBox").kendoComboBox({
            "change": self.BindDepartmentComboBoxChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": { "url": "/Common/GetDepartmentListAsDataSource", "data": {DepartmentType: "PIMS"} } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Department",
            "filter": "contains",
            "dataValueField": "DepartmentId",
            "placeholder": "--select--"
        });
    };

    self.BindDepartmentComboBoxChangeEvent = function (e) {
        if (e.sender._cascadedValue != "" && e.sender._cascadedValue != undefined) {
            //if (self.ActivePage() == "ChangePassword") {
            //    var _USER = jQuery("#LoginUserComboBox").data("kendoComboBox").dataSource.data().find(x => x.UserRefId == e.sender._cascadedValue);
            //    if (_USER != undefined) {
            //        ko.mapping.fromJS(_USER, {}, self.UserVM);
            //    }
            //    //jQuery("#DepartmentUsersKendoGrid").data("kendoGrid").dataSource.read();
            //    //self.GetUsersMappedItemList();
            //    ////self.UsersMappedDepartmentList.push(jQuery("#DepartmentUsersKendoGrid").data("kendoGrid").dataSource._data);
            //    //self.BindUserDepartmentList(self.UserVM().UserRefId());
            //}
            //if (self.ActivePage() == "RoleMapping") {
            //    //var _USER = jQuery("#UserComboBox").data("kendoComboBox").dataSource.data().find(x => x.UserRefId == e.sender._cascadedValue);
            //    //if (_USER != undefined) {
            //    //    ko.mapping.fromJS(_USER, {}, self.UserVM);
            //    //}
            //    jQuery("#UsersKendoGrid").data("kendoGrid").dataSource.read();
            //}
            if (self.ActivePage() == "DepartmentMapping") {
                var _userRefId = self.UserVM().UserRefId();
                self.BindUserDepartmentList(_userRefId);

            }
            else {

            }

        }
        else {

        }
    }

    self.BindLoginUserComboBox = function () {
        jQuery("#LoginUserComboBox").kendoComboBox({
            "change": self.UserNameChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Home/GetUserListAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "UserName",
            "filter": "contains",
            "dataValueField": "UserRefId",
            "placeholder": "--select--",
            "template": "<label>#=FullName# <b>[#=UserName#]</b></label>"
        });
    };

    self.UserNameChangeEvent = function (e) {
        if (e.sender._cascadedValue != "" && e.sender._cascadedValue != undefined) {
            if (self.ActivePage() == "ChangePassword") {
                var _USER = jQuery("#LoginUserComboBox").data("kendoComboBox").dataSource.data().find(x => x.UserRefId == e.sender._cascadedValue);
                if (_USER != undefined) {
                    ko.mapping.fromJS(_USER, {}, self.UserVM);
                }
                //jQuery("#DepartmentUsersKendoGrid").data("kendoGrid").dataSource.read();
                //self.GetUsersMappedItemList();
                ////self.UsersMappedDepartmentList.push(jQuery("#DepartmentUsersKendoGrid").data("kendoGrid").dataSource._data);
                //self.BindUserDepartmentList(self.UserVM().UserRefId());
            }
            if (self.ActivePage() == "RoleMapping") {
                //var _USER = jQuery("#UserComboBox").data("kendoComboBox").dataSource.data().find(x => x.UserRefId == e.sender._cascadedValue);
                //if (_USER != undefined) {
                //    ko.mapping.fromJS(_USER, {}, self.UserVM);
                //}
                jQuery("#UsersKendoGrid").data("kendoGrid").dataSource.read();
            }
            if (self.ActivePage() == "DepartmentMapping") {
                var _userRefId = self.UserVM().UserRefId();
                if (_userRefId != "" && _userRefId != undefined) {
                    self.BindUserDepartmentList(_userRefId);
                }
                else {
                    self.UsersMappedDepartmentList.removeAll();
                }
            }
            else {
                
            }

        }
        else {
            if (self.ActivePage() == "DepartmentMapping") {
                self.UsersMappedDepartmentList.removeAll();
            }
        }
    };

    self.BindUserComboBox = function () {
        jQuery("#UserComboBox").kendoComboBox({
            "change": self.UserChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Home/GetUserDetailListAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "FullName",
            "filter": "contains",
            "dataValueField": "UserRefId",
            "placeholder": "--select--",
            "template": "<label>#=FullName# <b>[#=UserName#]</b></label>"
        });
    };

    self.AddUserForRegistration = function () {
        var uname = jQuery("#UserComboBox").data("kendoComboBox").text();
        var dname = jQuery("#DepartmentComboBox").data("kendoComboBox").text();
        var rname = jQuery("#RoleComboBox").data("kendoComboBox").text();
        self.UserVM().UserName(uname);
        self.UserVM().Department(dname);
        self.UserVM().RoleName(rname);
        var _user = new UserPrototype();
        ko.mapping.fromJS(self.UserVM(), {}, _user);
        self.KendoGridUsersList.push(_user);
    }

    self.RemoveUserFromList = function (data) {
        if (data != null && data != undefined) {
            if (self.KendoGridUsersList != null && self.KendoGridUsersList != undefined) {
                self.KendoGridUsersList.remove(data);
            }
        }
    }

    self.RegisterApplicationUser = function () {
        if ($("#user-form").validationEngine('validate', { validateNonVisibleFields: false })) {
            var isSave = 0;
            var url = '/Home/SaveApplicationUserList';
            
            var dataToPost = ko.toJSON(self.KendoGridUsersList);

            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveApplicationUserResponse);
        }
        else {
            $("#user-form").validationEngine({});
        }
    }

    self.SaveApplicationUserResponse = function (response) {
        alertify.alert('User Registration', response, function () { window.location.reload(true); });
    }

    self.RemoveDepartmentFromList = function (data) {
        if (data != null && data != undefined) {
            //if (self.UsersMappedDepartmentList != null && self.UsersMappedDepartmentList != undefined) {
            //    self.UsersMappedDepartmentList.remove(data);
            //}
            self.UserVM().ActionType("DELETE_DEPARTMENT");
            data.ActionType("DELETE_DEPARTMENT");
            $.ajax({
                dataType: 'json',
                type: 'Post',
                contentType: 'application/json; charset=utf-8',
                data: ko.toJSON(data),
                url: '/Home/SaveUserDetail',
                success: function (result) {
                    if (result != null) {
                        if (result.ReturnType == "SUCCESS") {
                            alertify.success("User's Department saved successfully.");
                            self.BindUserDepartmentList(self.UserVM().UserRefId());
                        }

                    }
                    else
                        alertify.error("Provider failed to update Info, try later.");
                },
                error: function (ajaxRequest, strError) {
                    var respText = ajaxRequest.responseText;
                    //alert(respText);
                }
            });
        }
    }

    self.AddUserDepartmet = function () {
        var _userId = self.UserVM().UserRefId();
        var _departmentId = self.UserVM().DepartmentId();
        if (_userId == undefined || _userId == "") {
            return false;
        }
        else if (_departmentId == undefined || _departmentId == "") {
            return false;
        }
        else {
            self.UserVM().ActionType("ADD_DEPARTMENT");
            $.ajax({
                dataType: 'json',
                type: 'Post',
                contentType: 'application/json; charset=utf-8',
                data: ko.toJSON(self.UserVM),
                url: '/Home/SaveUserDetail',
                success: function (result) {
                    if (result != null) {
                        if (result.ReturnType == "SUCCESS") {
                            alertify.success("User's Department saved successfully.");
                            self.BindUserDepartmentList(self.UserVM().UserRefId());
                        }
                        
                    }
                    else
                        alertify.error("Provider failed to update Info, try later.");
                },
                error: function (ajaxRequest, strError) {
                    var respText = ajaxRequest.responseText;
                    //alert(respText);
                }
            });
        }
    }

    self.BindUserDepartmentList = function (userid) {
        if (userid != undefined && userid > 0) {
            var _departmentId = self.UserVM().DepartmentId();
            Common.Ajax('GET', '/Home/GetUsersDepartmentListAsDataSource', { UserRefId: userid, DepartmentId: _departmentId }, 'json', UsersDepartmentListSuccessResponse);

            function UsersDepartmentListSuccessResponse(response) {
                ko.mapping.fromJS(response.Data, {}, self.UsersMappedDepartmentList);
            }
        }
        else {
            self.UsersMappedDepartmentList.removeAll();
        }
    }

    self.UserChangeEvent = function (e) {
        if (e.sender._cascadedValue != "" && e.sender._cascadedValue != undefined) {
            if (self.ActivePage() == "DepartmentMapping") {
                //jQuery("#DepartmentUsersKendoGrid").data("kendoGrid").dataSource.read();
                self.GetUsersMappedItemList();
                //self.UsersMappedDepartmentList.push(jQuery("#DepartmentUsersKendoGrid").data("kendoGrid").dataSource._data);
                self.BindUserDepartmentList(self.UserVM().UserRefId());
            }
            else {
                $.ajax({
                    dataType: 'json',
                    type: 'Post',
                    contentType: 'application/json; charset=utf-8',
                    data: ko.toJSON(self.UserVM()),
                    url: '/Home/GetUsersDetailByRefId',
                    success: function (result) {
                        if (result != null) {
                            if (self.ActionType() == "RegisterUser") {
                                ko.mapping.fromJS(result, {}, self.UserVM);
                            }
                            else {
                                ko.mapping.fromJS(result.RoleAppUserMappedList, {}, self.RoleAppUserMappedList);
                            }
                        }
                    },
                    error: function (obj) {

                    }
                });
            }
            
        }
        else {
            if (self.ActionType() == "RegisterUser") {
                self.UserVM(new UserPrototype());
            }
            else {
                self.RoleAppUserMappedList.removeAll();
            }
        }
    };

    self.GetUsersMappedItemList = function () {
        $.ajax({
            dataType: 'json',
            type: 'Post',
            contentType: 'application/json; charset=utf-8',
            data: ko.toJSON(self.UserVM()),
            url: '/Home/GetUsersDetailByRefId',
            success: function (result) {
                if (result != null) {
                    if (self.ActionType() == "RegisterUser") {
                        ko.mapping.fromJS(result, {}, self.UserVM);
                    }
                    else {
                        ko.mapping.fromJS(result.RoleAppUserMappedList, {}, self.RoleAppUserMappedList);
                    }
                }
            },
            error: function (obj) {

            }
        });
    }

    self.BindRoleComboBox = function () {
        jQuery("#RoleComboBox").kendoComboBox({
            "change": self.ApplicationRoleChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Home/GetApplicationRoleListAsDataSource" } },
                "pageSize": 80, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "RoleName",
            "filter": "contains",
            "height": 290, "minLength": 3,
            "dataValueField": "RoleId",
            "placeholder": "--select role--",
            "cascadeFrom": "ApplicationComboBox",
            "cascadeFromField": "ApplicationId"
        });
    };

    self.BindUpdateRoleComboBox = function () {
        jQuery("#UpdateRoleComboBox").kendoComboBox({
            "change": self.ApplicationRoleChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Home/GetRoleListAsDataSource" } },
                "pageSize": 80, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "RoleName",
            "filter": "contains",
            "height": 290, "minLength": 3,
            "dataValueField": "RoleId",
            "placeholder": "--select role--"
        });
    };

    self.BindMenuComboBox = function () {
        jQuery("#MenuComboBox").kendoComboBox({
            "change": self.ApplicationRoleChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Home/GetApplicationMenuListAsDataSource", "data": self.FilterSearchParameter } },
                "pageSize": 80, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "MenuName",
            "filter": "contains",
            "height": 290, "minLength": 3,
            "dataValueField": "MenuId",
            "placeholder": "--select menu--"
        });
    };

    self.ApplicationRoleChangeEvent = function (e) {
        if (self.ActivePage() == "RoleMapping") {
            $('#UsersKendoGrid').data('kendoGrid').dataSource.read();
        }
        else {
            if (self.ActionType() == "RoleMapping") {
                $('#UsersKendoGrid').data('kendoGrid').dataSource.read();
            }
            else if (self.ActionType() == "UserManagement") {
                $('#UsersKendoGrid').data('kendoGrid').dataSource.read();
            }
            else if (self.ActionType() == "ManageRole") {
                if (e.sender._cascadedValue != "" && e.sender._cascadedValue != undefined) {
                    //alert(e.sender._cascadedValue);
                    var _role = e.sender.dataSource._data.find(x => x.RoleId == e.sender._cascadedValue);
                    ko.mapping.fromJS(_role, {}, self.RoleVM);
                }
                else {
                    self.RoleVM(new RolePrototype());
                }
            }
            else if (self.ActionType() == "ManageAppMenu") {
                $('#MenuMasterKendoGrid').data('kendoGrid').dataSource.read();
                jQuery("#MenuComboBox").data("kendoComboBox").dataSource.read();

            }
            else if (self.ActionType() == "MenuMapping") {
                if (e.sender._cascadedValue != "" && e.sender._cascadedValue != undefined) {
                    $.ajax({
                        dataType: 'json',
                        type: 'Post',
                        contentType: 'application/json; charset=utf-8',
                        //data: JSON.stringify({ RoleId: 1, ApplicationId: 108 }),
                        data: ko.toJSON(self.RoleVM()),
                        url: '/Home/GetApplicationMenuListAsDataSource',
                        success: function (result) {
                            if (result != null) {
                                ko.mapping.fromJS(result.Data, {}, self.MenuList);
                            }
                        },
                        error: function (obj) {

                        }
                    });
                }
                else {
                    self.MenuList.removeAll();
                }
            }
        }
        
    }

    self.WidgetEventHandler = ko.observable();

    //self.WidgetEventHandler.subscribe(function (value) {
    //    value.dataSource.group({ field: 'ParentMenuName' });
    //});

    self.SaveRoleUserMapping = function () {
        alert("role user");
        //if (self.RoleAppUserMappedList().length > 0) {
        //    var url = "/Home/SaveUsersRoleDetail"
        //    var appid = self.UserVM().ApplicationId();
        //    var rolid = self.UserVM().RoleId();
        //    var userid = self.UserVM().UserRefId();
        //    var rol = jQuery("#UsersKendoGrid").data("kendoGrid").dataSource._data.find(f => f.ApplicationId == appid && f.RoleId == rolid && f.UserRefId == userid);
        //    if (rol == undefined) {
        //        var dataToPost = ko.toJSON(self.UserVM());
        //        Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveRoleUserMappingSuccessResponse);
        //    }
        //}
        //else {
        //    alertify.error("Please select at least one User");
        //}
        var _appId = self.UserVM().ApplicationId();
        var _rolId = self.UserVM().RoleId();
        var _usrId = self.UserVM().UserRefId();
        if (_appId == undefined || _appId == "") {
            alertify.error("Please select Application");
            return false;
        }
        else if (_rolId == undefined || _rolId == "") {
            alertify.error("Please select Role");
            return false;
        }
        else if (_usrId == undefined || _usrId == "") {
            alertify.error("Please select user");
            return false;
        }
        else {
            var rol = jQuery("#UsersKendoGrid").data("kendoGrid").dataSource._data.find(f => f.ApplicationId == _appId && f.RoleId == _rolId && f.UserRefId == _usrId);
            if (rol == undefined) {
                var url = "/Home/SaveUsersRoleDetail"
                var dataToPost = ko.toJSON(self.UserVM());
                Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveRoleUserMappingSuccessResponse);
            }
            else {
                alertify.error("This Role is already mapped with User and Application");
            }
        }
    }

    self.SaveRoleUserMappingSuccessResponse = function (response) {
        if (response.ReturnType == "SUCCESS") {
            //alertify.alert("Expense Voucher", "Voucher saved successfully. Voucher No.[" + response.ExpenseVoucherMasterVM.VoucherNumber + "]", function () { window.location.reload(true); });
            if (self.ActivePage() == "RoleMapping") {
                alertify.success("User's Application Role saved successfully.");
                jQuery("#UsersKendoGrid").data("kendoGrid").dataSource.read();
            }
            else {
                window.location.reload(true);
            }
        }
        else {
            alertify.error("Provider failed to save data, try again.");
        }
    }

    self.SaveRoleMenuMapping = function () {
        if ($("#form-area").validationEngine('validate', { validateNonVisibleFields: false })) {
            var isSave = 0;
            var url = '/Home/SaveRoleMenusDetail';
            //if (new Date((self.ExpenseVoucherMasterVM().VoucherDate())) == 'Invalid Date' && self.ExpenseVoucherMasterVM().VoucherDate() != null) {
            //    self.ExpenseVoucherMasterVM().VoucherDate(new Date(parseInt(self.ExpenseVoucherMasterVM().VoucherDate().replace(/(^.*\()|([+-].*$)/g, ''))));
            //}
            //var dataToPost = ko.toJSON({
            //    ExpenseVoucherDetailsVM: self.ExpenseVoucherDetailsVM,
            //    ExpenseVoucherMasterVM: self.ExpenseVoucherMasterVM
            //});
            self.RoleVM().MenusList(self.MenuList());
            var dataToPost = ko.toJSON(self.RoleVM());
            
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveRoleMenuMappingSuccessResponse);
        }
        else {
            $("#ExpenseVoucher").validationEngine({});
        }
    }

    self.SaveRoleMenuMappingSuccessResponse = function (response) {
        if (response.ApplicationUrl == "SUCCESS") {
            //alertify.alert("Expense Voucher", "Voucher saved successfully. Voucher No.[" + response.ExpenseVoucherMasterVM.VoucherNumber + "]", function () { window.location.reload(true); });
            window.location.reload(true);
        }
        else {
            alertify.error("Provider failed to save data, try again.");
        }
    }

    self.ValidateUser = function () {
        self.UserVM().ActionType("ValidateUser");
        $.ajax({
            dataType: 'json',
            type: 'Post',
            contentType: 'application/json; charset=utf-8',
            data: ko.toJSON(self.UserVM),
            url: '/Home/SaveUserDetail',
            success: function (result) {
                if (result != null) {
                    if (result.ReturnType != "SUCCESS") {
                        alertify.message("UserName doesn't exist.");
                    }
                }
                else
                    alertify.error("Provider failed to update Info, try later.");
            },
            error: function (ajaxRequest, strError) {
                var respText = ajaxRequest.responseText;
                //alert(respText);
            }
        });
    }

    self.SaveUserPassword = function () {
        if (self.UserVM().Password() != undefined && self.UserVM().Password() != "") {
            var _newPassword = self.UserVM().Password();
            self.UserVM().NewPassword(_newPassword);
            self.ChangeUsersPassword();
        }
    }

    self.ValidatePassword = function () {
        if (self.UserVM().Password() != undefined && self.UserVM().Password() != "") {
            if (self.UserVM().NewPassword() == self.UserVM().ConfirmPassword()) {
                self.ChangeUsersPassword();
            }
            else {
                alertify.error("Password mismatch");
            }
        }
    }

    self.ChangeUsersPassword = function () {
        self.UserVM().ActionType("ChangePassword");
        $.ajax({
            dataType: 'json',
            type: 'Post',
            //contentType: false, // Not to set any content header
            //processData: false, // Not to process data
            contentType: 'application/json; charset=utf-8',
            data: ko.toJSON(self.UserVM),
            url: '/Home/SaveUserDetail',
            success: function (result) {
                if (result != null) {
                    if (result.ReturnType == 'SUCCESS') {
                        alertify.alert("Change Password", "Password: " + result.Password + " changed successfully.", function () { window.location.reload(true); });
                    }
                    //window.location.href='/Home/Logout';
                }
                else {
                    alertify.error("Provider failed to save employee info");
                }
            },
            error: function (ajaxRequest, strError) {
                alertify.error("Network error, try again later");
                $('#btn-form-submit').prop("disabled", false);
            }
        });
    }

    self.GridDataBoundColumnAutofitEvent = function (e) {
        for (var i = 0; i < this.columns.length; i++) {
            this.autoFitColumn(i);
        }
    }

    self.FilterSearchUsersParameter = function () {
        return ko.toJS(self.UserVM());
    }

    self.FilterSearchParameter = function () {
        return ko.toJS(self.UserVM());
    }

    self.RemoveRoleMappedUser = function (data) {
        //alert("remove data");
        if (data != undefined && data != null) {
            data.ActionType = "DELETE";
            var url = "/Home/SaveUsersRoleDetail"
            //var dataToPost = ko.toJSON(self.UserVM());
            var dataToPost = ko.toJSON(data);
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveRoleUserMappingSuccessResponse);
        }
    }

    self.SearchRoleMappedUsersList = function () {
        jQuery("#UsersKendoGrid").kendoGrid({
            //"dataBound": self.GridDataBoundColumnAutofitEvent,
            "columns": [
                { "title": "User Id", "field": "UserRefId", "encoded": true, "width":"100px" },
                { "title": "Username", "field": "UserName", "encoded": true, "width": "110px" },
                { "title": "Name", "field": "FullName", "encoded": true, "width": "200px" },
                { "title": "Mobile No", "field": "Mobile", "encoded": true, "width": "110px" },
                { "title": "Email", "field": "Email", "encoded": true, "width": "200px"},
                { "title": "Role Name", "field": "RoleName", "encoded": true, "width": "130px"},
                { "title": "Role In Department", "headerAttributes": { "@class": "text-center" }, "field": "RoleInDepartment", "encoded": true, "width": "180px" },
                { "title": "Application", "headerAttributes": { "@class": "text-center" },  "field": "Application", "encoded": true, "width": "250px"},
                {
                    command: [{
                        name: "view",
                        // for click to work when there is template, add class "k-grid-[command.name]" to some element, otherwise the click handler will not be triggered
                        template: "<a href='' class='lbl-view k-grid-view'><span class='k-icon k-i-trash k-i-delete'></span>Remove</a>",
                        click(e) {
                            //kendo.alert("kendo alert!");
                            // prevent page scroll position change
                            e.preventDefault();
                            // e.target is the DOM element representing the button
                            var tr = $(e.target).closest("tr"); // get the current table row (tr)
                            // get the data bound to the current table row
                            var data = this.dataItem(tr);
                            //console.log("Details for: " + data.Id);
                            //self.RedirectBudgetById(data.DivisionId, data.TaxTypeId, data.FinancialYearCode);
                            self.RemoveRoleMappedUser(data);
                        }
                    }],
                    width: "100px"
                }
            ],
            "pageable": { "input": true, "refresh": true, "pageSizes": [10, 50, 100, 500, 1000], "buttonCount": 5 },
            "filterable": true,
            //"excel": { "fileName": "ExpenseVoucher.xlsx", "filterable": true },
            "scrollable": { "height": "200px" },
            //"toolbar": { "command": [{ "name": null, "attr": " type=\"button\"", "buttonType": "ImageAndText", "text": "Export to Excel" }] },
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Home/GetUserDetailListAsDataSource", "data": self.FilterSearchUsersParameter } },
                "pageSize": 10, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true,
                "sort": [{ "field": "UserRefId", "dir": "asc" }], "filter": [],
                "schema": {
                    "data": "Data", "total": "Total",
                    "model": {
                        "fields": {
                            "UserRefId": { "type": "number", "defaultValue": null },
                            "RoleId": { "type": "number", "defaultValue": null },
                            "ApplicationId": { "type": "number", "defaultValue": null },
                            "UserProfileId": { "type": "number", "defaultValue": null },
                            "OptionalId": { "type": "number", "defaultValue": null },
                            "UserName": { "type": "string" },
                            "FirstName": { "type": "string" },
                            "MiddleName": { "type": "string" },
                            "LastName": { "type": "string" },
                            "FullName": { "type": "string" },
                            "Email": { "type": "string" },
                            "Mobile": { "type": "string" },
                            "Password": { "type": "string" },
                            "UserProfile": { "type": "string" },
                            "RoleName": { "type": "string" },
                            "Application": { "type": "string" },
                            "RoleInDepartment": { "type": "string" },
                            "RoleDescription": { "type": "string" },
                            "RoleType": { "type": "string" },
                            "IsActive": { "type": "boolean", "defaultValue": null },
                            "CreatedDate": { "type": "date", "defaultValue": null },
                            "ModifiedDate": { "type": "date", "defaultValue": null }
                        }
                    }
                }
            }
        });
    }

    self.SearchRoleMaster = function () {
        jQuery("#RoleMasterKendoGrid").kendoGrid({
            "columns": [
                { "title": "Role Id", "headerAttributes": { "data-field": "RoleId", "data-title": "Role Id" }, "width": "110px", "field": "RoleId", "encoded": true },
                { "title": "Role Name", "headerAttributes": { "data-field": "RoleName", "data-title": "Role Name" }, "width": "180px", "field": "RoleName", "encoded": true },
                { "title": "Type", "headerAttributes": { "data-field": "RoleType", "data-title": "Type" }, "width": "100px", "field": "RoleType", "encoded": true },
                { "title": "Role In Department", "headerAttributes": { "data-field": "RoleInDepartment", "data-title": "Role In Department" }, "field": "RoleInDepartment", "encoded": true },
                { "title": "Description", "headerAttributes": { "data-field": "RoleDescription", "data-title": "Description" }, "field": "RoleDescription", "encoded": true }
            ],
            "pageable": { "input": true, "refresh": true, "pageSizes": [10, 50, 100, 500, 1000], "buttonCount": 5 },
            "filterable": true,
            "excel": { "fileName": "ExpenseVoucher.xlsx", "filterable": true },
            "scrollable": { "height": "200px" },
            "toolbar": { "command": [{ "name": null, "attr": " type=\"button\"", "buttonType": "ImageAndText", "text": "Export to Excel" }] },
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Home/GetRoleListAsDataSource" } },
                "pageSize": 10, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true,
                "sort": [{ "field": "RoleId", "dir": "asc" }],
                "filter": [],
                "schema": {
                    "data": "Data", "total": "Total",
                    "model": {
                        "fields": {
                            "RoleId": { "type": "number", "defaultValue": null },
                            "ApplicationId": { "type": "number", "defaultValue": null },
                            "RoleName": { "type": "string" }, "RoleType": { "type": "string" },
                            "RoleDescription": { "type": "string" },
                            "RoleInDepartment": { "type": "string" },
                            "ApplicationName": { "type": "string" },
                            "ApplicationUrl": { "type": "string" },
                            "IsRoleActive": { "type": "boolean", "defaultValue": null },
                            "IsApplicationActive": { "type": "boolean", "defaultValue": null },
                            "MenusList": { "type": "object" }
                        }
                    }
                }
            }
        });
    }

    self.SearchMenuMaster = function () {
        jQuery("#MenuMasterKendoGrid").kendoGrid({
            "columns": [
                { "title": "Menu Id", "headerAttributes": { "data-field": "MenuId", "data-title": "Menu Id" }, "width": "110px", "field": "MenuId", "encoded": true },
                { "title": "Menu Name", "headerAttributes": { "data-field": "MenuName", "data-title": "Menu Name" }, "field": "MenuName", "encoded": true },
                { "title": "Parent Menu", "headerAttributes": { "data-field": "ParentMenuName", "data-title": "Parent Menu" }, "field": "ParentMenuName", "encoded": true },
                { "title": "Status", "headerAttributes": { "data-field": "IsMenuActive", "data-title": "Status" }, "width": "110px", "field": "IsMenuActive", "encoded": true },
                { "title": "Application", "headerAttributes": { "data-field": "ApplicationName", "data-title": "Application" }, "field": "ApplicationName", "encoded": true }
            ],
            "groupable": { "enabled": true },
            "pageable": { "input": true, "refresh": true, "pageSizes": [10, 50, 100, 500, 1000], "buttonCount": 5 },
            "filterable": true,
            "scrollable": { "height": "200px" },
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Home/GetApplicationMenuListAsDataSource", "data": self.FilterSearchParameter } },
                "pageSize": 10, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": {
                    "data": "Data", "total": "Total",
                    "model": {
                        "fields": {
                            "RoleId": { "type": "number", "defaultValue": null },
                            "MenuId": { "type": "number", "defaultValue": null },
                            "MenuPathId": { "type": "number", "defaultValue": null },
                            "MenuParentId": { "type": "number", "defaultValue": null },
                            "ApplicationId": { "type": "number", "defaultValue": null },
                            "MenuName": { "type": "string" }, "ParentMenuName": { "type": "string" },
                            "RoleName": { "type": "string" }, "ApplicationName": { "type": "string" },
                            "IsMenuActive": { "type": "boolean", "defaultValue": null },
                            "IsRead": { "type": "boolean", "defaultValue": null },
                            "IsWrite": { "type": "boolean", "defaultValue": null },
                            "IsUpdate": { "type": "boolean", "defaultValue": null },
                            "IsDelete": { "type": "boolean", "defaultValue": null },
                            "ApplicationMaster": { "type": "object" }
                        }
                    }
                }
            }
        });
    }

    self.SearchApplicationUsers = function () {
        jQuery("#UsersKendoGrid").kendoGrid({
            "dataBound": self.GridDataBoundColumnAutofitEvent,
            "columns": [
                { "title": "User Id", "field": "UserRefId", "encoded": true },
                { "title": "Username", "field": "UserName", "encoded": true },
                { "title": "Name", "field": "FullName", "encoded": true },
                { "title": "Mobile No", "field": "Mobile", "encoded": true },
                { "title": "Email", "field": "Email", "encoded": true },
                { "title": "Role Name", "field": "RoleName", "encoded": true },
                { "title": "Role In Department", "headerAttributes": { "@class": "text-center" }, "field": "RoleInDepartment", "encoded": true },
                { "title": "Application", "headerAttributes": { "@class": "text-center" }, "width": "auto", "field": "Application", "encoded": true }
            ],
            "pageable": { "input": true, "refresh": true, "pageSizes": [10, 50, 100, 500, 1000], "buttonCount": 5 },
            "filterable": true,
            "excel": { "fileName": "ExpenseVoucher.xlsx", "filterable": true },
            "scrollable": { "height": "200px" },
            "toolbar": { "command": [{ "name": null, "attr": " type=\"button\"", "buttonType": "ImageAndText", "text": "Export to Excel" }] },
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Home/GetUserDetailListAsDataSource", "data": self.FilterSearchUsersParameter } },
                "pageSize": 10, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true,
                "sort": [{ "field": "UserRefId", "dir": "asc" }], "filter": [],
                "schema": {
                    "data": "Data", "total": "Total",
                    "model": {
                        "fields": {
                            "UserRefId": { "type": "number", "defaultValue": null },
                            "RoleId": { "type": "number", "defaultValue": null },
                            "ApplicationId": { "type": "number", "defaultValue": null },
                            "UserProfileId": { "type": "number", "defaultValue": null },
                            "OptionalId": { "type": "number", "defaultValue": null },
                            "UserName": { "type": "string" },
                            "FirstName": { "type": "string" },
                            "MiddleName": { "type": "string" },
                            "LastName": { "type": "string" },
                            "FullName": { "type": "string" },
                            "Email": { "type": "string" },
                            "Mobile": { "type": "string" },
                            "Password": { "type": "string" },
                            "UserProfile": { "type": "string" },
                            "RoleName": { "type": "string" },
                            "Application": { "type": "string" },
                            "RoleInDepartment": { "type": "string" },
                            "RoleDescription": { "type": "string" },
                            "RoleType": { "type": "string" },
                            "IsActive": { "type": "boolean", "defaultValue": null },
                            "CreatedDate": { "type": "date", "defaultValue": null },
                            "ModifiedDate": { "type": "date", "defaultValue": null }
                        }
                    }
                }
            }
        });
    }

    //self.RedirectBudgetById = function (divisionId, taxtypeid, fycode) {
    //    var url = "/Report/TaxDeductionDetail";
    //    if (divisionId == 1062) {
    //        url = "/Report/LandPaymentDetail"
    //    }
    //    var taxheadname = "";
    //    if (self.TaxReport().TaxTypeName() == "Deduction") {
    //        var tid = self.TaxReport().TaxTypeId();
    //        taxheadname = jQuery("#DeductedTaxTypeDropDown").data("kendoDropDownList").dataSource._data.find(x => x.TaxTypeId == tid).TaxTypeName;
    //    }
    //    else {
    //        taxheadname = self.TaxReport().TaxTypeName();
    //    }
    //    window.location.href = url + "?divisionId=" + divisionId + "&taxTypeId=" + taxtypeid + "&fycode=" + fycode + "&taxType=" + self.TaxReport().TaxTypeName() + "&startDate=" + self.TaxReport().StartDate() + "&endDate=" + self.TaxReport().EndDate() + "&taxheadname=" + taxheadname;
    //}

    self.SearchDeductedTaxByType = function () {
        var dataToSend = ko.toJS(self.TaxReport());
        var grid = jQuery("#TaxReportContent").kendoGrid({
            "columns": [
                { "title": "FY Code", "field": "FinancialYearCode", "hidden": true, "encoded": true },
                { "title": "Tax Type Id", "field": "TaxTypeId", "hidden": true, "encoded": true },
                { "title": "Division Id", "field": "DivisionId", "hidden": true, "encoded": true, "headerAttributes": { "data-field": "DivisionId", "data-title": "DivisionId" } },
                { "title": "Division", "field": "Division", "encoded": true, "headerAttributes": { "data-field": "Division", "data-title": "Division" } },
                { "title": "Paid Amount", "field": "PaidAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "PaidAmount", "data-title": "Amount" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "PaidAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { style: "text-align: right;" } },
                { "title": "TDS Amount", "field": "DeductionAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "DeductionAmount", "data-title": "Tax Amount", "class": "tax-amt" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "DeductionAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { style: "text-align: right;" } },
                {
                    command: [{
                        name: "view",
                        // for click to work when there is template, add class "k-grid-[command.name]" to some element, otherwise the click handler will not be triggered
                        template: "<a href='' class='lbl-view k-grid-view'><span class='k-icon k-i-preview k-i-eye k-icon-24 k-i-view'></span>View Payment</a>",
                        click(e) {
                            //kendo.alert("kendo alert!");
                            // prevent page scroll position change
                            e.preventDefault();
                            // e.target is the DOM element representing the button
                            var tr = $(e.target).closest("tr"); // get the current table row (tr)
                            // get the data bound to the current table row
                            var data = this.dataItem(tr);
                            //console.log("Details for: " + data.Id);
                            //self.RedirectBudgetById(data.DepartmentId, data.DeptConfigId, fyid);
                            self.RedirectBudgetById(data.DivisionId, data.TaxTypeId, data.FinancialYearCode);
                        }
                    }],
                    width: "150px"
                }
            ],
            "toolbar": ["excel"],
            "excel": { "fileName": "TaxReport.xlsx", "filterable": true, "allPages": true },
            "excelExport": self.ExportTaxGridWithTemplatesContent,
            "pageable": { "input": true, "buttonCount": 5, pageSizes: [50, 100, 500] }, resizable: true,
            "sortable": true, "filterable": true, "scrollable": { "height": "200px" },
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Report/GetTaxReportAsDataSource", "data": dataToSend } },
                "pageSize": 50, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                //"group": [{ "field": "Department" }],
                "aggregate": [{ "field": "PaidAmount", "aggregate": "sum" }, { "field": "DeductionAmount", "aggregate": "sum" }],
                //"sort": [{ "field": "Id", "dir": "desc" }],
                "schema": {
                    "data": "Data",
                    "total": "Total",
                    "model": {
                        "fields": {
                            "TaxTypeId": { "type": "number" },
                            "DivisionId": { "type": "number" },
                            "Division": { "type": "string" },
                            "FinancialYearCode": { "type": "string" },
                            "PaidAmount": { "type": "number", "defaultValue": null },
                            "DeductionAmount": { "type": "number" }
                            //"ModfiedDate": { "type": "date" }
                        }
                    }
                }
            }
        }).data("kendoGrid");
    }

    self.ExportExcelWithHeading = function (e) {
        var ttn = self.TaxReport().TaxTypeName();
        var hname = "Income Tax";
        var tcolnanme = "TDS";
        if (ttn == "Deduction") {
            hname = $('#DeductedTaxTypeDropDown').data("kendoDropDownList").text() + " Deduction Report";
            tcolnanme = $('#DeductedTaxTypeDropDown').data("kendoDropDownList").text();
        }
        else {
            hname = "Income Tax Report";
            tcolnanme = "TDS";
        }

        var sheet = e.workbook.sheets[0];
        sheet.frozenRows = 2;
        sheet.mergedCells = ["A1:C1"];
        sheet.name = "Tax Report";

        var myHeaders = [{
            value: hname.toUpperCase(),
            textAlign: "center",
            background: "#7a7a7a",
            color: "#ffffff",
            font: "bold",
            fontSize: 16,
            border: 1,
            borderColor: "#000"
        }];

        sheet.rows.splice(0, 0, { cells: myHeaders, type: "header", height: 30 });
    }

   
    self.ExportTaxGridWithTemplatesContent = function (e) {
        var ttn = self.TaxReport().TaxTypeName();
        var hname = "Income Tax";
        //var hnameSubstring = " [ From " + $('#StartDate').data("kendoDatePicker")._oldText + " To " + $('#EndDate').data("kendoDatePicker")._oldText + " ]";
        var hnameSubstring = " [ From " + $('#StartDate').val() + " To " + $('#EndDate').val() + " ]";
        var tcolnanme = "TDS";

        if (ttn == "Deduction") {
            hname = $('#DeductedTaxTypeDropDown').data("kendoDropDownList").text() + hnameSubstring;
            tcolnanme = $('#DeductedTaxTypeDropDown').data("kendoDropDownList").text();
        }
        else {
            hname = "Income Tax Report" + hnameSubstring;
            tcolnanme = "TDS";
        }

        var data = e.data;
        var gridColumns = e.sender.columns;
        var sheet = e.workbook.sheets[0];

        var sheet = e.workbook.sheets[0];
        sheet.frozenRows = 2;
        sheet.mergedCells = ["A1:C1"];
        sheet.name = "Tax Report";

        var myHeaders = [{
            value: hname.toUpperCase(),
            textAlign: "center",
            background: "#7a7a7a",
            color: "#ffffff",
            font: "bold",
            fontSize: 16,
            border: 1,
            borderColor: "#000"
            }];

        //sheet.rows.splice(0, 0, { cells: myHeaders, type: "header", height: 20 });
        sheet.rows.splice(0, 0, { cells: myHeaders, type: "header", height: 30 });

        var visibleGridColumns = [];
        var columnTemplates = [];
        var dataItem;
        // Create element to generate templates in.
        var elem = document.createElement('div');

        // Get a list of visible columns
        for (var i = 0; i < gridColumns.length; i++) {
            if (!gridColumns[i].hidden) {
                visibleGridColumns.push(gridColumns[i]);
            }
        }

        // Create a collection of the column templates, together with the current column index
        for (var i = 0; i < visibleGridColumns.length; i++) {
            if (visibleGridColumns[i].template) {
                columnTemplates.push({ cellIndex: i, template: kendo.template(visibleGridColumns[i].template) });
            }
        }

        // Traverse all exported rows.
        for (var i = 1; i < sheet.rows.length; i++) {
            var row = sheet.rows[i];
            if (row.type == "header") {
                row.cells[2].value = tcolnanme;
            }

            // Traverse the column templates and apply them for each row at the stored column position.

            // Get the data item corresponding to the current row.
            var dataItem = data[i - 1];
            for (var j = 0; j < columnTemplates.length; j++) {
                var columnTemplate = columnTemplates[j];
                // Generate the template content for the current cell.
                elem.innerHTML = columnTemplate.template(dataItem);
                if (row.cells[columnTemplate.cellIndex] != undefined)
                    // Output the text content of the templated cell into the exported cell.
                    row.cells[columnTemplate.cellIndex].value = elem.textContent || elem.innerText || "";
            }
        }
    }
}