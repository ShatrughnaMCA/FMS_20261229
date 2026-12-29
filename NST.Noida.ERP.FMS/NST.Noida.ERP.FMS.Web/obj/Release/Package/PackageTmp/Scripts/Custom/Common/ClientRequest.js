var ClientServicePrototype = function () {
    self = this;
    self.Id = ko.observable();
    self.RequestId = ko.observable();
    self.RequestTypeId = ko.observable();
    self.ServiceId = ko.observable();
    self.DepartmentId = ko.observable();
    self.SubDepartmentId = ko.observable();
    self.PropertyId = ko.observable();
    self.RegistrationId = ko.observable();
    self.SectorId = ko.observable();
    self.BlockId = ko.observable();
    self.StatusId = ko.observable();
    self.ServiceStatusId = ko.observable();
    self.ApproverId = ko.observable();
    self.ActionTypeId = ko.observable();
    self.PropertyTypeId = ko.observable();
    self.CategoryId = ko.observable();

    self.Department = ko.observable();
    self.SubDepartment = ko.observable();
    self.Sector = ko.observable();
    self.Block = ko.observable();
    self.SectorName = ko.observable();
    self.BlockName = ko.observable();
    self.PlotNo = ko.observable();
    self.PropertyNo = ko.observable();
    self.RegistrationNo = ko.observable();
    self.Applicant = ko.observable();
    self.AddressI = ko.observable();
    self.AddressII = ko.observable();
    self.MobileNo = ko.observable();
    self.Email = ko.observable();
    self.ServiceName = ko.observable();
    self.ServiceType = ko.observable();
    self.Status = ko.observable();
    self.ServiceStatus = ko.observable();
    self.RequestStatus = ko.observable();
    self.Description = ko.observable();
    self.Comment = ko.observable();
    self.Message = ko.observable();
    self.Requestor = ko.observable();
    self.Approver = ko.observable();
    self.Validator = ko.observable();
    self.ActionType = ko.observable();
    self.IdentityDocument = ko.observable();
    self.PropertyDocument = ko.observable();
    self.PropertyType = ko.observable();
    self.Category = ko.observable();

    self.IsActive = ko.observable();
    self.IsUploaded = ko.observable();

    self.RequestDate = ko.observable();
    self.CreatedDate = ko.observable();
    self.ModifiedDate = ko.observable();
    self.ApprovalDate = ko.observable();
};

var ClientServiceVVM = function () {
    var self = this;
    self.ClientVM = ko.observable(new ClientServicePrototype());

    self.RequestTypeList = ko.observableArray(
        [
            { Id: "1", Text: "PROPERTY" },
            { Id: "2", Text: "GENERAL ADMIN" }
        ]
    );

    self.PropertyList = ko.observableArray(
        [
            { Id: "1", Text: "INSTITUTIONAL" },
            { Id: "2", Text: "COMMERCIAL" },
            { Id: "3", Text: "RESIDENTIAL" },
            { Id: "4", Text: "INDUSTRY" },
            { Id: "5", Text: "HOUSING" },
            { Id: "6", Text: "GROUP HOUSING" },
            { Id: "7", Text: "5% ABADI" }
        ]
    );
    self.DepartmentList = ko.observableArray([]);
    self.PropertyTypeList = ko.observableArray([]);
    self.PropertyCategoryList = ko.observableArray([]);

    self.InitializeClientServicePage = function (typeId) { 
        ko.mapping.fromJS(self.PropertyList, {}, self.DepartmentList);
        self.BindCategoryDropDownList();
        self.BindPropertyTypeDropDownList();
    };

    self.BindCategoryDropDownList = function () {
        jQuery("#CategoryDropDownList").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Challan/GetGeneralPropertyCategoryAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text",
            "dataValueField": "Id",
            "filter": "contains",
            "optionLabel": "---select---"
        });
    };

    self.BindPropertyTypeDropDownList = function () {
        jQuery("#PropertyTypeDropDownList").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Challan/GetAllPropertyTypes" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text",
            "dataValueField": "Id",
            "filter": "contains",
            "optionLabel": "---select---",
            "cascadeFrom": "CategoryDropDownList",
            "cascadeFromField": "RefId"
        });
    };

    self.ClientVM().RequestTypeId.subscribe(function (item) {
        if (item == "1") {
            self.ClientVM().ServiceName("Generate New Registration Id");
            self.ClientVM().ServiceId(51);
            $(".col-ga").hide();
            self.ClientVM().CategoryId('');
            self.ClientVM().PropertyTypeId('');

            self.DepartmentList.removeAll(); 
            ko.mapping.fromJS(self.PropertyList, {}, self.DepartmentList);
        }
        else {
            //self.ClientVM().ServiceName("Generate New Allocation Id");
            self.ClientVM().ServiceId(52);
            $(".col-ga").show();
            self.DepartmentList.removeAll();
            self.DepartmentList.push({ Id: "90", Text: "GENERAL ADMIN" });

        }
    });

    self.SaveRequest = function () {
        if ($("#RequestForm").validationEngine('validate', { validateNonVisibleFields: false })) {
            var windowWidget = $(document.body);
            kendo.ui.progress(windowWidget, true);

            var formData = new FormData($('form#RequestForm').get(0));
            var request = $.ajax({
                url: '/Setup/SaveClientRequestData',
                data: formData,
                // Tell jQuery not to process data or not to worry about content-type
                // You *must* include these options in order to send MultipartFile objects
                cache: false,
                contentType: false,
                processData: false,
                method: 'POST',
                type: 'POST',
                success: function (response) {
                    kendo.ui.progress(windowWidget, false);

                    if (response.ReturnTypeId == 5) {
                        Common.DisplaySuccess("Data saved successfully");
                        window.location.reload(true);
                    }
                    else if (response.ReturnTypeId == 3) {
                        Common.DisplayError("This property allready exist");
                    }
                    else if (response.ReturnTypeId != 3 && response.ReturnTypeId != 5) {
                        Common.DisplayError('Provider failed to save data');
                    }
                },
                error: function () {
                    // do something
                    kendo.ui.progress(windowWidget, true);
                }
            });
            kendo.ui.progress(windowWidget, false);
        }
        else {
            $("#RequestForm").validationEngine({});
        }
    };

    self.ClearInputFields = function () {
        window.location.reload(true);
    };

};

