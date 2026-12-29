var GSTMasterPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.RegistrationId = ko.observable();
    self.DepartmentId = ko.observable();
    self.DivisionId = ko.observable();
    self.Applicant = ko.observable();
    self.PAN = ko.observable();
    self.GSTNo = ko.observable();
    self.MobileNo = ko.observable();
    self.Email = ko.observable();
    self.AnnualTurnover = ko.observable();
    self.IsActive = ko.observable();
    self.RefURL = ko.observable();
    self.CreatedOn = ko.observable();
    self.CreatedBy = ko.observable();
    self.ModifiedOn = ko.observable();
    self.ModifiedBy = ko.observable();
}

var GSTMasterVVM = function () {
    var self = this;
    self.GSTMasterVM = ko.observable(new GSTMasterPrototype());

    self.InitializeBasicData = function () {

    }
}