var CostCenterMaster = function (data) {
    var self = this;
    self.Id = ko.observable();
    self.Type = ko.observable();
    self.Name = ko.observable();
    self.Description = ko.observable();
    self.AllocatedBudget = ko.observable();
    self.ParentId = ko.observable();
    if (data != null)
        ko.mapping.fromJS(data, {}, self);
}

var CostCenterMasterMapping = {
    create: function (options) {
        return new CostCenterMaster(options.data);
    }
};

var CostCenter = function (data) {
    var self = this;
    self.CostCenterData = ko.observableArray();
    self.CostCenterMasterVM = ko.observable(new CostCenterMaster(null));
    if (data != null)
        ko.mapping.fromJS(data, { CostCenterMasterVM: CostCenterMasterMapping }, self);
    self.PrimaryCostCenterTypes = ko.observableArray();
    var CostCenterVM = {
        CostCenterMasterVM: self.CostCenterMasterVM
    }
    self.IsPrimaryCostCenterTypesVisible = ko.observable(false);
    self.CostCenterMasterVM().Type.subscribe(function (newValue) {
        if (newValue == "Intermediate Cost Center") {
            Common.Ajax('GET', '/Budget/GetPrimaryCostCenterTypes', null, 'json', PrimaryCostCenterTypesHandler);
            self.IsPrimaryCostCenterTypesVisible(true);
        }
        else
            self.IsPrimaryCostCenterTypesVisible(false);
    });
    function PrimaryCostCenterTypesHandler(response) {
        self.PrimaryCostCenterTypes(response);
    }
    self.CostCenterType = function (value, text) {
        this.value = value;
        this.text = text;
    };
    self.CostCenterTypes = ko.observableArray([
        new self.CostCenterType("Primary Cost Center", "Primary Cost Center"),
        new self.CostCenterType("Intermediate Cost Center", "Intermediate Cost Center")
    ]);

    self.create = function () {
        if ($("#CostCenter").validationEngine('validate', { validateNonVisibleFields: false })) {
            var url = '/Budget/CostCenter';
            var dataToPost = ko.toJSON(CostCenterVM);
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', successCostCenterCreateHandler);
        }
        else {
            $("#CostCenter").validationEngine({});
        }
    }

    function successCostCenterCreateHandler(response) {
        if (response == 'successful') {
            Common.DisplaySuccess('cost center details saved successfully.');
            $("#grid").data("kendoGrid").dataSource.read();
        }
    }
}