var ReceiptHeadPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.ReceiptId = ko.observable();
    self.ReceiptHead = ko.observable();
    self.AccountHeadRefId = ko.observable();
    self.IsIndustrial = ko.observable();
    self.IsInstitutional = ko.observable();
    self.IsCommercial = ko.observable();
    self.IsResidential = ko.observable();
    self.IsHousing = ko.observable();
    self.IsGroupHousing = ko.observable();
    self.IsGeneralAdmin = ko.observable();
    self.IsJal = ko.observable();
    self.IsSalaryAndBill = ko.observable();
    self.IsOther = ko.observable();
    self.IsActive = ko.observable();
    self.Description = ko.observable();
    self.CreatedBy = ko.observable();
    self.CreatedDate = ko.observable();
    self.ModifiedBy = ko.observable();
    self.ModifiedDate = ko.observable();
}

var ReceiptHeadMasterPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.ReceiptId = ko.observable();
    self.ReceiptHead = ko.observable();
    self.ReceiptCode = ko.observable();
    self.ReceiptRefId = ko.observable();
    self.ReceiptTypeId = ko.observable();
    self.AccountTypeId = ko.observable();
    self.AccountRefId = ko.observable();
    self.LedgerId = ko.observable();
    self.OtherRefId = ko.observable();
    self.IsIndustrial = ko.observable();
    self.IsInstitutional = ko.observable();
    self.IsCommercial = ko.observable();
    self.IsResidential = ko.observable();
    self.IsHousing = ko.observable();
    self.IsGroupHousing = ko.observable();
    self.IsGeneralAdmin = ko.observable();
    self.IsJal = ko.observable();
    self.IsSalaryAndBill = ko.observable();
    self.IsOther = ko.observable();
    self.IsActive = ko.observable();
    self.IsGSTApplied = ko.observable();
    self.Description = ko.observable();
    self.OrderId = ko.observable();
    self.RDF01 = ko.observable();
    self.RDF02 = ko.observable();
    self.RDF03 = ko.observable();
    self.CreatedBy = ko.observable();
    self.CreatedDate = ko.observable();
    self.ModifiedBy = ko.observable();
    self.ModifiedDate = ko.observable();

    self.ReceiptType = ko.observable();
    self.LedgeName = ko.observable();
}

var GSTEnablementPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.ReceiptRefId = ko.observable();
    self.InIndustrial = ko.observable();
    self.InInstitutional = ko.observable();
    self.InCommercial = ko.observable();
    self.InResidential = ko.observable();
    self.InHousing = ko.observable();
    self.InGroupHousing = ko.observable();
    self.InGeneralAdmin = ko.observable();
    self.InJal = ko.observable();
    self.InCivil = ko.observable();
    self.InSalaryAndBill = ko.observable();
    self.InOther = ko.observable();
    self.IsActive = ko.observable();
    self.Description = ko.observable();
    self.MinTurnOver = ko.observable();
    self.CreatedBy = ko.observable();
    self.CreatedDate = ko.observable();
    self.ModifiedBy = ko.observable();
    self.ModifiedDate = ko.observable();
}

var ReceiptSubheadPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.ReceiptSubHeadId = ko.observable();
    self.ReceiptSubHead = ko.observable();
    self.ReceiptRefId = ko.observable();
    self.IsActive = ko.observable(true);
    self.IsGSTApplied = ko.observable(false);
    self.LedgerId = ko.observable();
    self.CreatedBy = ko.observable();
    self.CreatedDate = ko.observable();
    self.ModifiedBy = ko.observable();
    self.ModifiedDate = ko.observable();

    //self.ModifiedDate = ko.observable();
}


var ReceiptVVM = function () {
    var self = this;
    self.ReceiptHeadVM = ko.observable(new ReceiptHeadPrototype());
    self.ReceiptSubheadVM = ko.observable(new ReceiptSubheadPrototype());

    self.ReceiptTypeVM = ko.observable(new ReceiptHeadPrototype());
    self.ReceiptVM = ko.observable(new ReceiptHeadMasterPrototype());
    self.GSTVM = ko.observable(new GSTEnablementPrototype());

    self.ReceiptHeadMasterList = ko.observableArray([]);
    self.GSTReceiptList = ko.observableArray([]);

    self.ReceiptTypeDropDownList = ko.observableArray([]);
    self.StatusDropDownList = ko.observableArray([
        { Text: "YES", Value: true },
        { Text: "NO", Value: false }
    ]);


    self.ActivePage = ko.observable();

    self.InitializeReceiptHeadPage = function () {
        self.ActivePage("ReceiptHead");
        self.BindReceiptTypeDropDownList();

        self.BindReceiptRefTypeDropDownList();
        //self.BindReceiptSubHeadDropDownList();
        self.BindAccountsLedgerDropDownList();

        self.BindReceiptHeadMasterList();
    }

    self.InitializeReceiptHeadMasterPage = function () {
        self.ActivePage("ReceiptHeadMaster");
        self.BindReceiptTypeDropDownList();
        self.BindReceiptHeadMasterList();
    }

    self.InitializeGSTReceiptPage = function () {
        self.ActivePage("GSTReceipt");
        self.BindGSTReceiptList();
    }


    self.BindReceiptTypeDropDownList = function () {
        jQuery("#ReceiptTypeDropDownList").kendoDropDownList({
            "change": self.ReceiptTypeDropDownListChangeEvent,
            "dataBound": self.ReceiptTypeDropDownListDataBoundEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Setup/GetReceiptHeadAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "ReceiptHead",
            "dataValueField": "ReceiptId",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "optionLabel": "--select--"
        });
    };

    self.ReceiptTypeDropDownListDataBoundEvent = function (e) {
        //alert("dataBound");
        self.ReceiptTypeDropDownList(e.sender.dataSource.data());
    }

    self.ReceiptTypeDropDownListChangeEvent = function (e) {
        //$("#ReceiptHeadKendoGrid").data("kendoGrid").dataSource.read();
        //alert("type change event");
        var refId = parseInt(e.sender._cascadedValue);
        self.BindReceiptHeadMasterList(refId);
    }

    self.BindReceiptHeadMasterList = function (refId) {
        var url = '/Setup/GetReceiptHeadMasterAsDataSource';
        var dataToPost = ko.toJSON({ ReceiptRefId: refId });
        Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.GetReceiptHeadMasterSuccessResponse);
    }

    self.GetReceiptHeadMasterSuccessResponse = function (response) {
        ko.mapping.fromJS(response.Data, {}, self.ReceiptHeadMasterList);
    }

    self.BindGSTReceiptList = function (refId) {
        var url = '/Setup/GetReceiptGSTEnablementAsDataSource';
        var dataToPost = ko.toJSON({ ReceiptRefId: refId });
        Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.GetReceiptGSTEnablemenSuccessResponse);
    }

    self.GetReceiptGSTEnablemenSuccessResponse = function (response) {
        ko.mapping.fromJS(response.Data, {}, self.GSTReceiptList);
    }

    //GetAccountLedgerListAsDataSource
    //GetLedgerAccountDetailAsDataSource
    self.BindReceiptRefTypeDropDownList = function () {
        jQuery("#ReceiptRefTypeComboBox").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Setup/GetReceiptHeadAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "ReceiptHead",
            "dataValueField": "ReceiptId",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "optionLabel": "--select--"
        });
    };

    self.BindReceiptSubHeadDropDownList = function () {
        jQuery("#ReceiptSubHeadComboBox").kendoComboBox({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Setup/GetReceiptSubHeadAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "ReceiptSubHead",
            "dataValueField": "ReceiptSubHeadId",
            "height": 290,
            "minLength": 3
        });
    };

    self.BindAccountsLedgerDropDownList = function () {
        jQuery("#LedgerComboBox").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Setup/GetLedgerAccountDetailAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "LedgerName",
            "dataValueField": "LedgerId",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "optionLabel": "--select--"
        });
    };

    self.SaveReceiptSubHead = function () {
        //alertify.alert('RECEIPT HEAD', "Receipt saved successfully!", function () { window.location.reload(true); });
        $.ajax({
            type: 'POST',
            contentType: 'application/json; charset=utf-8',
            data: ko.toJSON(self.ReceiptVM()),
            url: '/Setup/SaveReceiptHead',
            success: function (result) {
                alertify.alert('RECEIPT HEAD', result.Message, function () { window.location.reload(true); });
                //alertify.alert('RECEIPT HEAD', result.Message, function () {  });
            },
            error: function (ajaxRequest, strError) {
                var respText = ajaxRequest.responseText;
                alertify.error("Network error, Please try again later.");
            }
        });
    }

    self.EditReceiptHeadMaster = function (data) {
        //alert("edit");
        ko.mapping.fromJS(data, {}, self.ReceiptVM);
        jQuery("#LedgerComboBox").data("kendoDropDownList").value(data.LedgerId());
        jQuery("#LedgerComboBox").data("kendoDropDownList").text(data.LedgeName());
    }

    self.EnableGSTonReceiptHead = function () {
        $.ajax({
            type: 'POST',
            contentType: 'application/json; charset=utf-8',
            data: ko.toJS(self.GSTReceiptList()),
            url: '/Setup/EnableGSTonReceiptHeadByDepartment',
            success: function (result) {
                alertify.alert('RECEIPT HEAD', "GST on Receipt updated successfully.", function () { window.location.reload(true); });
            },
            error: function (ajaxRequest, strError) {
                var respText = ajaxRequest.responseText;
                alertify.error("Network error, Please try again later.");
            }
        });
    }

    self.EnableReceiptHeadByDepartment = function () {
        $.ajax({
            type: 'POST',
            contentType: 'application/json; charset=utf-8',
            data: ko.toJSON(self.ReceiptHeadMasterList()),
            url: '/Setup/EnableReceiptHeadByDepartment',
            success: function (result) {
                alertify.alert('RECEIPT HEAD', "Receipt updated successfull.", function () { window.location.reload(true); });
            },
            error: function (ajaxRequest, strError) {
                var respText = ajaxRequest.responseText;
                alertify.error("Network error, Please try again later.");
            }
        });
    }

    self.EnableReceiptGST = function (data) {
        alert("enable");
    }

    self.DepartmentCheckedAction = function (e) {
        alert("check department");
    }
}