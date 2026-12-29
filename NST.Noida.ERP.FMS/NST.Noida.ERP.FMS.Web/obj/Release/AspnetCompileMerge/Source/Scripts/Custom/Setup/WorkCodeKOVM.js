var WorkCodePrototype = function () {
    var self = this;
    self.WorkId = ko.observable();
    self.WorkCodeId = ko.observable();
    self.WorkCodeDescription = ko.observable();
    self.WorkAccountCode = ko.observable();
    self.WorkDepartmentId = ko.observable();
    self.IsActive = ko.observable(true);
    self.CreatedBy = ko.observable();
    self.ModifiedOn = ko.observable();
    self.ModifiedBy = ko.observable();
    self.DepartmentId = ko.observable();
    self.LedgerId = ko.observable();
    self.LegacyAccountCode = ko.observable();
    self.WorkCodeTypeId = ko.observable();
    self.WorkType = ko.observable();
    self.CodeOwner = ko.observable();

    self.DivisionId = ko.observable();
    self.Division = ko.observable();
    self.Department = ko.observable();
    self.WorkDepartment = ko.observable();
    self.WorkCodeType = ko.observable();
    self.BudgetTypeId = ko.observable();
    self.BudgetTypeRefId = ko.observable();
    self.BudgetType = ko.observable();
    self.LedgerName = ko.observable();
    self.LedgerType = ko.observable();
    self.DivisionCode = ko.observable();
    self.PrefixCode = ko.observable();
    self.PrimaryCode = ko.observable();
    self.DerivedCode = ko.observable();
    self.SuffixCode = ko.observable();
    self.ConfigCode = ko.observable();
    self.BudgetCode = ko.observable();
    self.UserRefId = ko.observable();
};

var WorkCodeKOVM = function () {
    var self = this;
    self.WorkCodeVM = ko.observable(new WorkCodePrototype());
    self.LedgerAccountList = ko.observableArray([]);
     
    self.DivisionList = ko.observableArray([]);
    self.BudgetTypeList = ko.observableArray([]);

    self.AccountTypeDropDownList = ko.observableArray(
        [
            { Text: "ASSETS", Value: 1 },
            { Text: "LIABILITES & PROVISIONS", Value: 2 },
            { Text: "REVENUE", Value: 4 },
            { Text: "EXPENSES", Value: 5 }
        ]
    );

    self.ActivePage = ko.observable();
    self.PageHeader = ko.observable("Add Work Code");

    self.InitializeBasicInfo = function (id) {
        self.ActivePage("WORKCODE");
        if (id != null && id != '' && id != undefined) {
            self.PageHeader("Edit Work Code");
            self.BindWorkkCodeByWorkId(id);
        }

        self.BindDivisionDropDownList();
        self.BindBudgetTypeDropDownList();
        self.BindWorkCodeLedgerAccount();

    };

    self.InitializeAddEditWorkCodePage = function (id) {
        if (id != null && id != '' && id != undefined) {
            self.PageHeader("Edit Work Code");
            self.BindWorkkCodeByWorkId(id);
        }
        //self.BindDivisionList();
        //self.BindBudgetTypeList();
        self.BindWorkCodeLedgerAccount();
    };

    self.InitializeWorkCodeInfoPage = function (id) {
        self.ActivePage("WORKCODEINFO");
        if (id != null && id != '' && id != undefined) {
            self.PageHeader("Edit Work Code");
            self.BindWorkkCodeByWorkId(id);
        }

        self.BindDivisionDropDownList();
        self.BindBudgetTypeDropDownList();
        self.BindWorkCodeLedgerAccount();

    };

    self.BindDivisionDropDownList = function () {
        jQuery("#DivisionDropDownList").kendoDropDownList({
            "change": self.DivisionDropDownChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Setup/GetDivisionListAsDataSource", "data" : self.DivisionSearchParameter } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Division",
            "dataValueField": "DivisionId",
            "optionLabel": "--Select Division--",
            "filter": "contains",
            "height": 290,
            "minLength": 3
        });
    };

    self.DivisionSearchParameter = function () {
        if (self.ActivePage() == "WORKCODEINFO") {
            return { DivisionId: self.WorkCodeVM().DivisionId() };
        }
        else {
            return null;
        }
    };

    self.DivisionDropDownChangeEvent = function (e) {
      //to do
    };

    self.BindBudgetTypeDropDownList = function () {
        jQuery("#BudgetTypeDropDownList").kendoDropDownList({
            //"change": self.BudgetTypeDropDownChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Setup/GetBudgetTypeMasterAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "BudgetTypeName",
            "dataValueField": "BudgetTypeId",
            "optionLabel": "--Select Budget Type--",
            "filter": "contains",
            "height": 290,
            "minLength": 3
        });
    };

    self.WorkCodeVM().WorkCodeTypeId.subscribe(function (_bTypeId) {
        //var _bTypeId = e.sender._cascadedValue;
        if (_bTypeId != undefined && _bTypeId != "") {
            var _BudgetType = $('#BudgetTypeDropDownList').data("kendoDropDownList").dataSource.data().find(x => x.BudgetTypeId == parseInt(_bTypeId));
            if (_BudgetType != null && _BudgetType != undefined && _BudgetType != null) {
                self.WorkCodeVM().PrimaryCode(_BudgetType.PrimaryCode);
                self.WorkCodeVM().DerivedCode(_BudgetType.BudgetCode);
                self.WorkCodeVM().BudgetCode(_BudgetType.BudgetCode);
                if (self.ActivePage() == "WORKCODEINFO") {
                    //$('#BudgetTypeDropDownList').data("kendoDropDownList").value(_BudgetType.BudgetTypeId);
                    $('#BudgetTypeDropDownList').data("kendoDropDownList").text(_BudgetType.BudgetType);
                }
            }
        }
        else {
            //to do
        }
    });

    self.BudgetTypeDropDownChangeEvent = function (e) {
        var _bTypeId = e.sender._cascadedValue;
        if (_bTypeId != undefined && _bTypeId != "") {
            var _BudgetType = $('#BudgetTypeDropDownList').data("kendoDropDownList").dataSource.data().find(x => x.BudgetTypeId == parseInt(_bTypeId));
            if (_BudgetType != null && _BudgetType != undefined && _BudgetType != null) {
                self.WorkCodeVM().PrimaryCode(_BudgetType.PrimaryCode);
                self.WorkCodeVM().DerivedCode(_BudgetType.BudgetCode);
                self.WorkCodeVM().BudgetCode(_BudgetType.BudgetCode);
            } 
        }
        else {
            //to do
        }
        //$('#WorkCodeKendoGrid').data("kendoGrid").dataSource.read();
    };

    self.BindWorkCodeLedgerAccount = function () {
        Common.Ajax('GET', '/Setup/GetWorkAccountCodeDD', { accountHeadId: 5 }, 'json', self.BindWorkCodeLedgerAccountSuccessResponse);
    };
    self.BindWorkCodeLedgerAccountSuccessResponse = function (response) {
        ko.mapping.fromJS(response, {}, self.LedgerAccountList);
    };

    //self.BindDivisionList = function () {
    //    Common.Ajax('GET', '/Setup/GetDivisionListAsDataSource', {}, 'json', self.DivisionListSuccessResponse);
    //};
    //self.DivisionListSuccessResponse = function (response) {
    //    ko.mapping.fromJS(response.Data, {}, self.DivisionList);
    //};

    //self.BindBudgetTypeList = function () {
    //    Common.Ajax('GET', '/Setup/GetBudgetTypeMasterAsDataSource', {}, 'json', self.BudgetTypeListSuccessResponse);
    //};
    //self.BudgetTypeListSuccessResponse = function (response) {
    //    ko.mapping.fromJS(response.Data, {}, self.BudgetTypeList);
    //};

    self.AccountHeadBreadCrumb = function () {
        var AccountHeadBreadCrumb = '';
        $.each(self.LedgerAccountList(), function (index, item) {
            if (item.LedgerId() == _vvm.WorkCodeVM().LedgerId()) {
                AccountHeadBreadCrumb = item.AccountHead() + " / " + item.PrimaryAccount() + (item.InterMediateAccount() != null ? (" / " + item.InterMediateAccount()) : "");
                return false;
            }
        });
        return AccountHeadBreadCrumb;
    };

    self.WorkCodeVM().WorkDepartmentId.subscribe(function (id) {
        if (id != undefined && id != "") {
            var _division = $('#DivisionDropDownList').data("kendoDropDownList").dataSource.data().find(x => x.DivisionId == parseInt(id));
            if (_division != undefined && _division != null) {
                self.WorkCodeVM().DivisionId(_division.DivisionId);
                self.WorkCodeVM().DepartmentId(_division.DepartmentId);
                self.WorkCodeVM().DivisionCode(_division.DivisionCode);
                self.WorkCodeVM().PrefixCode(_division.PrefixCode);
                $('#DivisionDropDownList').data("kendoDropDownList").text(_division.Division);
            }
            else {
                self.WorkCodeVM().DepartmentId('');
                self.WorkCodeVM().DivisionId('');
                self.WorkCodeVM().DivisionCode('');
                self.WorkCodeVM().PrefixCode('');
                $('#DivisionDropDownList').data("kendoDropDownList").text('');
            } 
        }

        if (self.ActivePage() == "WORKCODEINFO") {
            $('#WorkCodeKendoGrid').data("kendoGrid").dataSource.read();
        }  
    });

    self.BindWorkkCodeByWorkId = function (id) {
        if (id != undefined && id != '') {
            if (self.ActivePage() == "WORKCODEINFO") {
                Common.Ajax('GET', '/Setup/GetWorkCodeInfoDetailById', { Id: parseInt(id) }, 'json', self.BindWorkCodeSuccessResponse);
            }
            else {
                Common.Ajax('GET', '/Setup/GetWorkCodeByWorkCodeId', { workCodeId: parseInt(id) }, 'json', self.BindWorkCodeSuccessResponse);
            }
            
        }
    };

    self.BindWorkCodeSuccessResponse = function (response) {
        ko.mapping.fromJS(response, {}, self.WorkCodeVM);
        //$('#BudgetTypeDropDownList').data("kendoDropDownList").value(response.BudgetTypeId);
        //$('#BudgetTypeDropDownList').data("kendoDropDownList").text(response.BudgetType);
    };

    self.EditWorkCodeData = function (data) {
        if (data != undefined) {
            Common.Ajax('GET', '/Setup/GetWorkCodeByWorkCodeId', { workCodeId: parseInt(data) }, 'json', WorkCodeByWorkCodeIdSuccessHandler);
        }
    };

    function WorkCodeByWorkCodeIdSuccessHandler(response) {
        ko.mapping.fromJS(response, {}, self.WorkCodeVM);
    }

    self.SaveWorkCodeData = function () {
        if ($("#workcode-content-area").validationEngine('validate', { validateNonVisibleFields: true })) {
            var url = '/Setup/SaveWorkCode';
            if (self.ActivePage() == "WORKCODEINFO") {
                url = '/Setup/SaveWorkCodeInfo';
            }
            var dataToPost = ko.toJSON(_vvm.WorkCodeVM());
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveWorkCodeSuccessResponse);
        }
    };

    self.SaveWorkCodeSuccessResponse = function (response) {
        if (response != null) {
            if (response.Status == "SUCCESS") {  
                if (self.ActivePage() == "WORKCODEINFO") {
                    alertify.success("Work Code saved successfully.");
                    $('#WorkCodeKendoGrid').data("kendoGrid").dataSource.read();
                }
                else {
                    Common.DisplaySuccess(response.Message);
                    window.location.href = "/Setup/ManageWorkCode";
                }
            }
            else if (response.Status == "EXIST") {
                alertify.error("This Work Code already exist.");
            }
            else {
                Common.DisplayError(response.Message);
            }
        }
    };

    self.CancelData = function () {
        window.location.href = "/Setup/ManageWorkCode";
    };

    self.WorkCodeComputation = ko.computed(function () {
        var _Prefix = self.WorkCodeVM().PrefixCode();
        var _Primary = self.WorkCodeVM().PrimaryCode();  //DerivedCode
        var _Derived = self.WorkCodeVM().DerivedCode();
        var _Suffix = self.WorkCodeVM().SuffixCode();
        var _Budget = self.WorkCodeVM().BudgetCode();
       
        if (_Prefix == undefined || _Prefix == null) {
            _Prefix = "";
        }
        if (_Primary == undefined || _Primary == null) {
            _Primary = "";
        }
        if (_Derived == undefined || _Derived == null) {
            _Derived = "";
        }
        if (_Suffix == undefined || _Suffix == null) {
            _Suffix = "";
        }
        var _WorkCode = _Prefix + _Primary + _Derived + _Suffix;
        //self.WorkCodeVM().WorkCodeId(_WorkCode);
        self.WorkCodeVM().WorkAccountCode(_WorkCode);
        return false;
    });

    self.BindWorkCodeInfoDetail = function (id) {
        alert(id);
    };
};