var BasicInfoPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.EmployeeId = ko.observable();
    self.EmployeeName = ko.observable();
    self.EmployeeCode = ko.observable();
    self.Gender = ko.observable();
    self.CategoryId = ko.observable();
    self.Category = ko.observable();
    self.EmployeeTypeId = ko.observable();
    self.EmployeeType = ko.observable();
    self.DateOfBirth = ko.observable();
    self.JoiningDate = ko.observable();
    self.RetiermentDate = ko.observable();
    self.PermanentAddress = ko.observable();
    self.CorrespondAddress = ko.observable();
    self.PhoneNo = ko.observable();
    self.MobileNo = ko.observable();
    self.Email = ko.observable();
    self.PAN = ko.observable();
    self.AadharNo = ko.observable();
    self.BankName = ko.observable();
    self.IFSCCode = ko.observable();
    self.BranchAddress = ko.observable();
    self.AccountNo = ko.observable();
    self.PaymentModeId = ko.observable();
    self.PaymentMode = ko.observable();
    self.StatusId = ko.observable();
    self.IsActive = ko.observable();
    self.ServiceStatusId = ko.observable();
    self.EmployeeClassId = ko.observable();
    self.ServiceStatus = ko.observable();
    self.Description = ko.observable();
    self.EDF1 = ko.observable();
    self.EDF2 = ko.observable();
    self.EDF3 = ko.observable();
    self.EDF4 = ko.observable();
    self.EDF5 = ko.observable();
    self.CreatedBy = ko.observable();
    self.CreatedDate = ko.observable();
    self.ModifiedBy = ko.observable();
    self.ModifiedDate = ko.observable();
}

var WorkProfilePrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.EmployeeId = ko.observable();
    self.DepartmentId = ko.observable();
    self.DivisionId = ko.observable();
    self.DesignationId = ko.observable();
    self.Designation = ko.observable();
    self.EmployeeClassId = ko.observable();
    self.StartDate = ko.observable();
    self.EndDate = ko.observable();
    self.Description = ko.observable();
    self.StatusId = ko.observable();
    self.IsActive = ko.observable();
    self.CreatedBy = ko.observable();
    self.CreatedDate = ko.observable();
    self.ModifiedId = ko.observable();
    self.ModifiedDate = ko.observable();

    self.Department = ko.observable();
    self.Division = ko.observable();
    self.EmployeeClass = ko.observable();
    self.Status = ko.observable();
}

var PayscalePrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.EmployeeId = ko.observable();
    self.ScaleStartDate = ko.observable();
    self.ScaleEndDate = ko.observable();
    self.StatusId = ko.observable();
    self.DesignationId = ko.observable();
    self.Designation = ko.observable();
    self.IsHRAApplied = ko.observable();
    self.IsConvenienceApplied = ko.observable();
    self.EmployeeClassId = ko.observable();
    self.PaymentModeId = ko.observable();
    self.PaymentMode = ko.observable();
    self.PayRevisionId = ko.observable();
    self.PayBand = ko.observable();
    self.PayBandName = ko.observable();
    self.ExPayScaleId = ko.observable();
    self.ExPayScale = ko.observable();
    self.PayScaleId = ko.observable();
    self.PayScale = ko.observable();
    self.GradePay = ko.observable();
    self.GLIS = ko.observable();
    self.GLIS_FeeDate = ko.observable();
    self.Advance = ko.observable();
    self.IncomeTax = ko.observable();

    self.EmployeeClass = ko.observable();
}

var EmployeeDetailsVVM = function () {
    var self = this;
    self.BasicInfoVM = ko.observable(new BasicInfoPrototype());
    self.ProfileVM = ko.observable(new WorkProfilePrototype());
    self.PayscaleVM = ko.observable(new PayscalePrototype());

    self.EmployeeWorkProfileList = ko.observableArray([]);
    self.EmployeePayscaleList = ko.observableArray([]);

    self.EmployeeTypeDropDownList = ko.observableArray(
        [
            { Text: "REGULAR", Value: 1 },
            { Text: "DEPUTATION", Value: 2 },
            { Text: "OUTSOURCING", Value: 3 },
            { Text: "OTHER", Value: 4 }
        ]
    );

    self.GenderDropDownList = ko.observableArray(
        [
            { Text: "MALE", Value: "MALE" },
            { Text: "FEMALE", Value: "FEMALE" },
            { Text: "OTHER", Value: "OTHER" }
        ]
    );

    self.CategoryDropDownList = ko.observableArray(
        [
            { Text: "GENERAL", Value: 1 },
            { Text: "OBC", Value: 2 },
            { Text: "SC", Value: 3 },
            { Text: "ST", Value: 4 }
        ]
    );

    self.ServiceStatusDropDownList = ko.observableArray(
        [
            { Text: "WORKING", Value: 1 },
            { Text: "RETIERED", Value: 2 },
            { Text: "SUSPENDED", Value: 3 },
            { Text: "TRANSFERED", Value: 4 }
        ]
    );

    self.EmployeeClassDropDownList = ko.observableArray(
        [
            { Text: "GROUP-A", Value: 1 },
            { Text: "GROUP-B", Value: 2 },
            { Text: "GROUP-C", Value: 3 },
            { Text: "GROUP-D", Value: 4 }
        ]
    );

    self.StatusDropDownList = ko.observableArray([
        { Text: "Yes", Value: true },
        { Text: "No", Value: false }
    ]);

    self.ActivePage = ko.observable();
    self.InitializeEmployeePage = function (id) {
        self.ActivePage("NewEmployee");

        self.BindDepartmentComboBox();
        self.BindDivisionComboBox();
        self.BindDesignationComboBox();
        self.BindPayscaleDesignationComboBox();
        self.BindEmployeeClassDropDownList();
        self.BindWorkingStatusDropDownList();
    }

    self.InitializeEmployeeEditPage = function (id) {
        self.ActivePage("EditEmployee");
        self.GetEmployeeBasicInfoById(id);
       
        self.BindDepartmentComboBox();
        self.BindDivisionComboBox();
        self.BindDesignationComboBox();
        self.BindPayscaleDesignationComboBox();
        self.BindEmployeeClassDropDownList();
        self.BindWorkingStatusDropDownList();
    }

    self.InitializeEmployeeDetailPage = function (id) {
        self.ActivePage("EmployeeDetail");
        self.GetEmployeeBasicInfoById(id);
        
        self.BindDepartmentComboBox();
        self.BindDivisionComboBox();
        self.BindDesignationComboBox();
        self.BindPayscaleDesignationComboBox();
        self.BindEmployeeClassDropDownList();
        self.BindWorkingStatusDropDownList();
    }

    self.BindDepartmentComboBox = function () {
        jQuery("#DepartmentComboBox").kendoComboBox({
            //"change": self.ContractBondChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetDepartmentListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Department",
            "dataValueField": "DepartmentId",
            "placeholder": "--Select--",
            "filter": "contains",
            "height": 290,
            "minLength": 3
        });
    };

    self.BindDivisionComboBox = function () {
        jQuery("#DivisionComboBox").kendoComboBox({
            //"change": self.ContractBondChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetDivisionListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Division",
            "dataValueField": "DivisionId",
            "placeholder": "--Select--",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "cascadeFrom": "DepartmentComboBox",
            "cascadeFromField": "DepartmentId"
        });
    };

    self.BindDesignationComboBox = function () {
        jQuery("#DesignationComboBox").kendoComboBox({
            //"change": self.ContractBondChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Setup/GetEmployeeDesignationListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Designation",
            "dataValueField": "DesignationId",
            "placeholder": "--Select--",
            "filter": "contains",
            "height": 290,
            "minLength": 3
        });
    };

    self.BindPayscaleDesignationComboBox = function () {
        jQuery("#PayscaleDesignationComboBox").kendoComboBox({
            //"change": self.ContractBondChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Setup/GetEmployeeDesignationListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Designation",
            "dataValueField": "DesignationId",
            "placeholder": "--Select--",
            "filter": "contains",
            "height": 290,
            "minLength": 3
        });
    };

    self.BindEmployeeClassDropDownList = function () {
        jQuery("#EmployeeClassDropDownList").kendoDropDownList({
            "dataSource": {
                "data": self.EmployeeClassDropDownList()
            },
            "dataTextField": "Text",
            "dataValueField": "Value",
            "placeholder": "--Select--",
            "filter": "contains",
            "height": 290,
            "minLength": 3
        });
    };

    self.BindWorkingStatusDropDownList = function () {
        jQuery("#WorkingStatusDropDownList").kendoDropDownList({
            "dataSource": {
                "data": self.StatusDropDownList()
            },
            "dataTextField": "Text",
            "dataValueField": "Value",
            "placeholder": "--Select--",
            "filter": "contains",
            "height": 290,
            "minLength": 3
        });
    }

    self.AddEmployeeWorkProfile = function () {
        if ($("#emp-work-profile").validationEngine('validate', { validateNonVisibleFields: false })) {
            var _division = $('#DivisionComboBox').data("kendoComboBox").text();
            var _designation = $('#DesignationComboBox').data("kendoComboBox").text();
            var _employeeClass = $('#EmployeeClassDropDownList').data("kendoDropDownList").text();
            var _isActive = $('#WorkingStatusDropDownList').data("kendoDropDownList").text();
            self.ProfileVM().Division(_division);
            self.ProfileVM().Designation(_designation);
            self.ProfileVM().EmployeeClass(_employeeClass);
            self.ProfileVM().Status(_isActive);
            var _profile = new WorkProfilePrototype();
            ko.mapping.fromJS(self.ProfileVM(), {}, _profile);
            self.EmployeeWorkProfileList.push(_profile);
        }
    }

    self.EditEmployeeProfile = function (profile) {
        ko.mapping.fromJS(profile, {}, self.ProfileVM);
    }

    self.AddEmployeePayscale = function () {
        if ($("#emp-pay-scale").validationEngine('validate', { validateNonVisibleFields: false })) {
            var _designation = $('#PayscaleDesignationComboBox').data("kendoComboBox").text();
            self.PayscaleVM().Designation(_designation);
            var _payscale = new PayscalePrototype();
            ko.mapping.fromJS(self.PayscaleVM(), {}, _payscale);
            self.EmployeePayscaleList.push(_payscale);
        }
    }

    self.EditEmployeePayscale = function (payscale) {
        ko.mapping.fromJS(payscale, {}, self.PayscaleVM);
    }

    self.SaveEmployeeBasicInfo = function () {
        if ($("#emp-basic-info").validationEngine('validate', { validateNonVisibleFields: false })) {
            var url = '/Setup/SaveEmployeeBasicInfo';
            var _dateOfBirth = self.BasicInfoVM().DateOfBirth();
            var _joiningDate = self.BasicInfoVM().JoiningDate();
            var _retirementDate = self.BasicInfoVM().RetiermentDate();

            if (_dateOfBirth != undefined && _dateOfBirth != '' && _dateOfBirth != null && typeof (_dateOfBirth) == 'string') {
                self.BasicInfoVM().DateOfBirth(new Date(parseInt(_dateOfBirth.replace('/Date(', ''))));
            }
            if (_joiningDate != undefined && _joiningDate != '' && _joiningDate != null && typeof (_joiningDate) == 'string') {
                self.BasicInfoVM().JoiningDate(new Date(parseInt(_joiningDate.replace('/Date(', ''))));
            }
            if (_retirementDate != undefined && _retirementDate != '' && _retirementDate != null && typeof (_retirementDate) == 'string') {
                self.BasicInfoVM().RetiermentDate(new Date(parseInt(_retirementDate.replace('/Date(', ''))));
            }
            var dataToPost = ko.toJSON(self.BasicInfoVM);
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveEmployeeBasicInfoSuccessResponse);
        }
    }
    self.SaveEmployeeBasicInfoSuccessResponse = function (response) {
        if (response.Id > 0) {
            self.ProfileVM().EmployeeId(esponse.EmployeeId);
            self.PayscaleVM().EmployeeId(esponse.EmployeeId);
            alertify.success("Basic Info saved successfully.");
        }
    }

    self.SaveEmployeeWorkProfile = function () {
        if (self.EmployeeWorkProfileList().length > 0) {
            if (self.EmployeePayscaleList().length > 0) {
                var url = '/Setup/SaveEmployeeWorkProfile';

                $.each(self.EmployeePayscaleList(), function (index, val) {
                    if (val.StartDate() != undefined && val.StartDate() != '' && val.StartDate() != null && typeof (val.StartDate()) == 'string') {
                        val.StartDate(new Date(parseInt(val.StartDate().replace('/Date(', ''))));
                    }
                    if (val.EndDate() != undefined && val.EndDate() != '' && val.EndDate() != null && typeof (val.EndDate()) == 'string') {
                        val.EndDate(new Date(parseInt(val.EndDate().replace('/Date(', ''))));
                    }
                })

                var dataToPost = ko.toJSON(self.EmployeeWorkProfileList);
                Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveEmployeeWorkProfileSuccessResponse);

            }
            else {
                alertify.message("Please fill required fields.");
            }
        }
        else {
            alertify.message("Please fill required fields.");
        }
    }

    self.SaveEmployeeWorkProfileSuccessResponse = function (response) {
        if (response.Status == "SUCCESS") {
            alertify.success("Employee Work Profile saved successfully.");
        }
    }

    self.SaveEmployeePayscale = function () {
        if (self.EmployeePayscaleList().length > 0) {
            var url = '/Setup/SaveEmployeePayscale';
            $.each(self.EmployeePayscaleList(), function (index, val) {
                if (val.ScaleStartDate() != undefined && val.ScaleStartDate() != '' && val.ScaleStartDate() != null && typeof (val.ScaleStartDate()) == 'string') {
                    val.ScaleStartDate(new Date(parseInt(val.ScaleStartDate().replace('/Date(', ''))));
                }
                if (val.ScaleEndDate() != undefined && val.ScaleEndDate() != '' && val.ScaleEndDate() != null && typeof (val.ScaleEndDate()) == 'string') {
                    val.ScaleEndDate(new Date(parseInt(val.ScaleEndDate().replace('/Date(', ''))));
                }
                if (val.GLIS_FeeDate() != undefined && val.GLIS_FeeDate() != '' && val.GLIS_FeeDate() != null && typeof (val.GLIS_FeeDate()) == 'string') {
                    val.GLIS_FeeDate(new Date(parseInt(val.GLIS_FeeDate().replace('/Date(', ''))));
                }
            })
            var dataToPost = ko.toJSON(self.EmployeePayscaleList);
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveEmployeePayscaleSuccessResponse);

        }
        else {
            alertify.message("Please fill required fields.");
        }
    }

    self.SaveEmployeePayscaleSuccessResponse = function (response) {
        if (response.Status == "SUCCESS") {
            alertify.success("Employee payscale saved successfully.");
        }
    }

    self.GetEmployeeBasicInfoById = function (id) {
        
        $.ajax({
            type: "GET",
            url: "/Setup/GetEmployeeDetailsAsDataSource",
            dataType: "json",
            contentType: "application/json; charset=utf-8",
            data: { Id: id },
            success: function (response) {
                ko.mapping.fromJS(response.Data[0], {}, self.BasicInfoVM);
                self.GetEmployeeWorkProfileByEmployeeId(response.Data[0].EmployeeId);
                self.GetEmployeePayscaleByEmployeeId(response.Data[0].EmployeeId);
            },
        });
    }

    self.GetEmployeeWorkProfileByEmployeeId = function (id) {
        $.ajax({
            type: "GET",
            url: "/Setup/GetEmployeeWorkProfileAsDataSource",
            dataType: "json",
            contentType: "application/json; charset=utf-8",
            data: { EmployeeId: id },
            success: function (response) {
                ko.mapping.fromJS(response.Data, {}, self.EmployeeWorkProfileList);
            },
        });
    };
    self.GetEmployeePayscaleByEmployeeId = function (id) {
        $.ajax({
            type: "GET",
            url: "/Setup/GetEmployeePayscaleInfoAsDataSource",
            dataType: "json",
            contentType: "application/json; charset=utf-8",
            data: { EmployeeId: id },
            success: function (response) {
                ko.mapping.fromJS(response.Data, {}, self.EmployeePayscaleList);
            },
        });
    };

}