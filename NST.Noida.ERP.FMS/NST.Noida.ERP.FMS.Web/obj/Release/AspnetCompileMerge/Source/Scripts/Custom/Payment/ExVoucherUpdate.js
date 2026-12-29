var ExpenseVoucherPrototype = function (data) {
    var self = this;
    self.FinancialYearCode = ko.observable("2021-22");
    self.VoucherCode = ko.observable();
    self.VoucherNumber = ko.observable();
    self.VoucherDate = ko.observable();
    self.DepartmentId = ko.observable(93);
    self.Department = ko.observable();
    self.DivisionId = ko.observable(0);
    self.DivisionName = ko.observable();
    self.SubDepartmentId = ko.observable(0);
    self.GrossAmount = ko.observable();
    self.NetPayable = ko.observable();
    self.TDSAmount = ko.observable();
    self.DeductionAmount = ko.observable();
    self.WorkCode = ko.observable();
    self.WorkCodeName = ko.observable();
    self.WorkCodeId = ko.observable();
    self.ReferenceNumber = ko.observable();
    self.Narration = ko.observable();

    
}

var DeductionPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.ExpenseVoucherId = ko.observable();
    self.DeductionId = ko.observable();
    self.DeductionMasterId = ko.observable();
    self.DeductionName = ko.observable();
    self.DeductionAmount = ko.observable();
    self.DeductionType = ko.observable();

    self.ExVoucherDate = ko.observable();
    self.DivisionName = ko.observable();
    self.WorkCode = ko.observable();
    self.GrossAmount = ko.observable();
    self.NetPayable = ko.observable();
    self.TDSAmount = ko.observable();
    self.TotalDeduction = ko.observable();
    self.Narration = ko.observable();
}

var ExpenseVoucherVVM = function () {
    var self = this;
    self.VoucherVM = ko.observable(new ExpenseVoucherPrototype());
    self.ExVoucherVM = ko.observable(new DeductionPrototype());

    self.ExpVoucherList = ko.observableArray([]);
    self.ExpVoucherDeductionList = ko.observableArray([]);

    self.InitializeBasicData = function () {
        self.BindFinancialYearDropDownList();
        self.BindDropDownExVoucherMaster();
        self.BindDropDownExVoucherMasterII();
        self.BindDropDownDepartment();
        self.BindDropDownDivision();
        self.BindDropDownWorkCode();
        self.BindDropDownDeductions();
    };

    self.BindFinancialYearDropDownList = function () {
        jQuery("#FinancialYearDropDownList").kendoDropDownList({
            "dataBound": self.FinancialYearDataBoundEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetFinanialYearListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "FYYearCode",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "FYYearCode",
            "optionLabel": "--select--"
        });
    };

    self.FinancialYearDataBoundEvent = function (e) {
        if (e.sender != undefined) {
            var FY = e.sender.dataSource._data.find(x => x.IsCurrentFinancialYear == true);

            self.VoucherVM().FinancialYearCode(FY.FYYearCode);
            jQuery("#FinancialYearDropDownList").data("kendoDropDownList").value(FY.FYYearCode);
        }
    };

    self.BindDropDownExVoucherMaster = function () {
        jQuery("#DropDownExVoucherMaster").kendoDropDownList({
            "select": self.ExpenseVoucherSelectEvent,
            //"change": DepartmentChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetDropDownExpenseVoucherAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true,
                "filter": [], "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "VoucherNumber",
            "filter": "contains",
            "dataValueField": "VoucherCode",
            "optionLabel": "---select voucher---"
        });
    };

    self.ExpenseVoucherSelectEvent = function (e) {
        if (e != undefined && e != null) {
            self.VoucherVM().VoucherNumber(e.dataItem.VoucherNumber);
            self.VoucherVM().VoucherDate(e.dataItem.VoucherDate);
            self.VoucherVM().Department(e.dataItem.Department);
            self.VoucherVM().DivisionName(e.dataItem.DivisionName);
            self.VoucherVM().WorkCode(e.dataItem.WorkCodeName);
            self.VoucherVM().GrossAmount(e.dataItem.GrossAmount);
            self.VoucherVM().NetPayable(e.dataItem.NetPayable);
            self.VoucherVM().TDSAmount(e.dataItem.TDSTotal);
        }
        
    }

    self.BindDropDownExVoucherMasterII = function () {
        jQuery("#DropDownExVoucherMasterII").kendoDropDownList({
            "select": self.ExpenseVoucherIISelectEvent,
            //"change": DepartmentChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetDropDownExpenseVoucherAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true,
                "filter": [], "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "VoucherNumber",
            "filter": "contains",
            "dataValueField": "VoucherCode",
            "optionLabel": "---select voucher---"
        });
    }

    self.ExpenseVoucherIISelectEvent = function (e) {
        if (e != undefined && e != null) {
            //self.ExVoucherVM().VoucherNumber(e.dataItem.VoucherNumber);
            self.ExVoucherVM().ExVoucherDate(e.dataItem.VoucherDate);
            self.ExVoucherVM().TotalDeduction(e.dataItem.TotalDeduction);
            self.ExVoucherVM().DivisionName(e.dataItem.DivisionName);
            self.ExVoucherVM().WorkCode(e.dataItem.WorkCodeName);
            self.ExVoucherVM().GrossAmount(e.dataItem.GrossAmount);
            self.ExVoucherVM().NetPayable(e.dataItem.NetPayable);
            self.ExVoucherVM().TDSAmount(e.dataItem.TDSTotal);
        }
    };
    
    self.BindDropDownDepartment = function () {
        jQuery("#DropDownDepartment").kendoDropDownList({
            //"select": DepartmentSelectEvent,
            //"change": DepartmentChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetDropDownDepartmentListAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true,
                "filter": [], "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text",
            "filter": "contains",
            "dataValueField": "Id",
            "optionLabel": "--select--"
        });
    }

    self.BindDropDownDivision = function () {
        jQuery("#DropDownDivision").kendoDropDownList({
            //"change": DivisionChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetDropDownDivisionListAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true,
                "filter": [], "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text",
            "filter": "contains",
            "dataValueField": "Id",
            "optionLabel": "--select--",
            "cascadeFrom": "DropDownDepartment",
            "cascadeFromField": "TypeId"
        });
    };

    self.BindDropDownWorkCode = function () {
        jQuery("#DropDownWorkCode").kendoDropDownList({
            //"select": self.WorkCodeSelectEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetDropDownWorkCodeListAsDataSource"} },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true,
                "filter": [], "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "WorkCodeId",
            "filter": "contains",
            "dataValueField": "WorkId",
            "optionLabel": "--select--",
        });
    };

    self.BindDropDownDeductions = function () {
        jQuery("#DeductionDropDown").kendoDropDownList({
            //"select": self.WorkCodeSelectEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetDeductionDetailAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true,
                "filter": [], "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "DeductionName",
            "filter": "contains",
            "dataValueField": "DeductionId",
            "optionLabel": "--select--",
        });
    };

    self.Back = function () {
        window.location.href = "/Payment/Index";
    }

    self.AddModifiedVoucher = function () {
        var nrsn = self.VoucherVM().Narration();
        if (nrsn == undefined || $.trim(nrsn) == "") {
            alertify.error("Please Fill Narration(Reason for change)");
            return false;
        }
        else {
            var _expvoucher = new ExpenseVoucherPrototype();
            ko.mapping.fromJS(self.VoucherVM(), {}, _expvoucher);
            var kdivision = jQuery("#DropDownDivision").data("kendoDropDownList").dataSource._data;
            var kworkcode = jQuery("#DropDownWorkCode").data("kendoDropDownList").dataSource._data;

            if (self.VoucherVM().DivisionId() != null && self.VoucherVM().DivisionId() != undefined && self.VoucherVM().DivisionId() != "") {
                _expvoucher.DivisionName(kdivision.find(b => b.Id == self.VoucherVM().DivisionId()).Text);
            }
            else {
                _expvoucher.DivisionName(self.VoucherVM().DivisionName());
            }

            if (self.VoucherVM().WorkCodeId() != null && self.VoucherVM().WorkCodeId() != undefined && self.VoucherVM().WorkCodeId() != "") {
                _expvoucher.WorkCodeName(kworkcode.find(b => b.WorkId == self.VoucherVM().WorkCodeId()).WorkCodeId);
            }
            else {
                _expvoucher.WorkCodeName(self.VoucherVM().WorkCode());
            }
            self.ExpVoucherList.push(_expvoucher);
        }       
    };

    self.AddExVoucherDeduction = function () {
        var nrsn = self.ExVoucherVM().ExpenseVoucherId();
        var amt = self.ExVoucherVM().DeductionAmount();
        if (nrsn == undefined || $.trim(nrsn) == "") {
            alertify.error("Please Select Deduction Type");
            return false;
        }
        else if (amt == undefined || $.trim(amt) == "" || amt <= 0) {
            alertify.error("Please Fill Dedution Amount");
            return false;
        }
        else {
            //var _deduction = jQuery("#DeductionDropDown").data("kendoDropDownList").dataSource._data;
            //self.ExVoucherVM().DeductionName(_deduction.find(b => b.DeductionId == self.ExVoucherVM().DeductionId()).Text);
            self.ExVoucherVM().DeductionName(jQuery("#DeductionDropDown").data("kendoDropDownList").text());
            var _expvoucher = new DeductionPrototype();
            ko.mapping.fromJS(self.ExVoucherVM(), {}, _expvoucher);
            self.ExpVoucherDeductionList.push(_expvoucher);
        }
    };

    self.RemoveVoucher = function (data) {
        if (data != null && data != undefined) {
            if (self.ExpVoucherList != null && self.ExpVoucherList != undefined) {
                self.ExpVoucherList.remove(data);
            }
        }
    }

    self.RemoveExVoucherDeduction = function (data) {
        if (data != null && data != undefined) {
            if (self.ExpVoucherDeductionList != null && self.ExpVoucherDeductionList != undefined) {
                self.ExpVoucherDeductionList.remove(data);
            }
        }
    }

    self.SaveExVoucherDeduction = function () {
        if ($("#div-expense-voucher").validationEngine('validate', { validateNonVisibleFields: false })) {
            var url = '/Payment/SaveExpenseVoucherDeduction';

            var dataToPost = ko.toJSON(self.ExpVoucherDeductionList);
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveExpenseVoucherSuccessResponse);
        }
    }

    self.SaveExpenseVoucher = function () {
        if ($("#div-expense-voucher").validationEngine('validate', { validateNonVisibleFields: false })) {
            var url = '/Payment/UpdateExpenseVoucherMasterDetail';

            var dataToPost = ko.toJSON(self.ExpVoucherList);
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveExpenseVoucherSuccessResponse);
        }
    }
    self.SaveExpenseVoucherSuccessResponse = function (response) {
        if (response.Status == "SUCCESS") {
            alertify.alert("Expense Voucher", "Expense Voucher updated successfully.", function () { window.location.reload(true); });
        }
        else {
            alertify.error("Provider failed to save data, try again.");
        }
    }

    self.ExVoucherVM().ExpenseVoucherId.subscribe(function (id) {
        if (id != undefined && id != "") {
            Common.Ajax('POST', '/Payment/GetExpenseVoucherDeductionListAsDataSource', ko.toJSON({ ExVoucherCode: id }), 'application/json; charset=utf-8', GetExpVoucherDeductionSuccessResponse);
            function GetExpVoucherDeductionSuccessResponse(result) {
                //ko.mapping.fromJS(self.ExpVoucherDeductionList, {}, result.Data);
                ko.mapping.fromJS(result.Data, {}, self.ExpVoucherDeductionList);
            }
        }

    });

    self.BindExpenseVoucherDeduction = function () {
        if ($("#div-expense-voucher").validationEngine('validate', { validateNonVisibleFields: false })) {
            var url = '/Payment/UpdateExpenseVoucherMasterDetail';

            var dataToPost = ko.toJSON(self.ExpVoucherList);
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveExpenseVoucherSuccessResponse);
        }
    }

}

