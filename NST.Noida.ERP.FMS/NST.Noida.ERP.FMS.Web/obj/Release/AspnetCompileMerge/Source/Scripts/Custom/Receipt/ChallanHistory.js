var ChallanJSVM = function () {
    var self = this;
    self.Id = ko.observable();
    self.Rid = ko.observable();
    self.Department_Id = ko.observable();
    self.Bank_Id = ko.observable();
    self.Branch_Id = ko.observable();
    self.Sector_Id = ko.observable();
    self.Block_Id = ko.observable();

    self.Challan_Id = ko.observable();
    self.BankName = ko.observable();
    self.BranchName = ko.observable();
    self.Allottee = ko.observable();
    self.Content = ko.observable();
    self.DepartmentName = ko.observable();
    self.Sector = ko.observable();
    self.Block = ko.observable();
    self.Plot_No = ko.observable();
    self.Address = ko.observable();
    self.Mobile_No = ko.observable();
    self.Email = ko.observable();
    self.Account_Number = ko.observable();
    self.PAN = ko.observable();
    self.GST_No = ko.observable();
    self.PropertyNo = ko.observable();
    self.IFSCCode = ko.observable();
    self.ActionType = ko.observable();
    self.ReturnType = ko.observable();
    self.FilterType = ko.observable();
    self.ReferenceType = ko.observable();
    self.ReferenceId = ko.observable();
    self.ApplicantType = ko.observable();
    self.FinancialYear = ko.observable();

    self.ChequeDate = ko.observable();
    self.PayDueDate = ko.observable();
    //self.StartDate = ko.observable(new Date());
    self.StartDate = ko.observable();
    self.EndDate = ko.observable();

    self.FinancialYearCode = ko.observable();
};

var ChallanVVM = function () {
    var self = this;
    self.Challan = ko.observable(new ChallanJSVM());
    self.FinancialYearList = ko.observableArray([]);

    self.InitiateBindingData = function () {
        self.BindFinancialYearList();
        self.BindBankDropDownList();
        self.BindDepartmentDropDownList();

        jQuery("#StartDate").kendoDatePicker({
            "format": "d-MMM-yyyy",
            "min": new Date(1900, 0, 1, 0, 0, 0, 0),
            "max": new Date(2099, 11, 31, 0, 0, 0, 0)
        });

        jQuery("#EndDate").kendoDatePicker({
            "format": "d-MMM-yyyy",
            "min": new Date(1900, 0, 1, 0, 0, 0, 0),
            "max": new Date(2099, 11, 31, 0, 0, 0, 0)
        });

        $("#GridChallanHistory").data("kendoGrid").dataSource.read();
    };

    self.BindFinancialYearList = function () {
        Common.Ajax('GET', '/Budget/GetFinancialYearList', {}, 'json', BindingFinancialYearListSuccessHandler);
        function BindingFinancialYearListSuccessHandler(response) {
            ko.mapping.fromJS(response, {}, self.FinancialYearList);
            var fy = response.find(x => x.IsCurrentFinancialYear == true);

            self.Challan().FinancialYearCode(fy.FYYearCode);
            //self.Challan().FinancialYearId(fy.Id);
            $('#FinancialYearDropDown').data("kendoDropDownList").value(fy.FYYearCode);
        }
    };

    self.BindDepartmentDropDownList = function () {
        jQuery("#DepartmentId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Common/GetDropDownListByTypeAsDataSource",
                        "data": { "FilterType": "Department", "ReturnType": "All" }
                        //"url": "/Challan/GetDepartmentList",
                        //"data": { FilterType: "All" }
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindBankDropDownList = function () {
        jQuery("#BankId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Common/GetDropDownListByTypeAsDataSource",
                        "data": { "FilterType": "Bank" }
                        //"url": "/Challan/GetDepartmentList",
                        //"data": { FilterType: "All" }
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.Challan().Bank_Id.subscribe(function (item) {
        jQuery("#BranchId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetDropDownListByTypeAsDataSource", "data": { "FilterType": "BankBranch", "TypeId": item } } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
        //$("#BranchId").data("kendoDropDownList").dataSource.read();
    });

    self.SearchChallanData = function () {
        $("#GridChallanHistory").data("kendoGrid").dataSource.read();
    }

    self.ResetData = function () {
        self.Challan(new ChallanJSVM());
        $('#ChallanId').val('');
        $('#BankId').data("kendoDropDownList").value('');
        $('#BranchId').data("kendoDropDownList") != undefined ? $('#BranchId').data("kendoDropDownList").value('') : $('#BranchId').val('');
        $('#DepartmentId').data("kendoDropDownList").value('');
        $('#StartDate').data("kendoDatePicker").value('');
        $('#EndDate').data("kendoDatePicker").value('');
    }

    self.CancelData = function () {
        window.location.href = "/Receipt/Landing";
    }
}

jQuery(function () {
    //jQuery("#BranchId").kendoDropDownList({
    //    "dataSource": {
    //        "type": "aspnetmvc-ajax",
    //        "transport": { "read": { "url": "/Common/GetDropDownListByTypeAsDataSource", "data": { "FilterType": "BankBranch", "TypeId": $('#BankId').val() } } },
    //        "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
    //        "schema": { "data": "Data", "total": "Total" }
    //    },
    //    "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---",
    //    "cascadeFrom": "BankId"
    //});

    
});