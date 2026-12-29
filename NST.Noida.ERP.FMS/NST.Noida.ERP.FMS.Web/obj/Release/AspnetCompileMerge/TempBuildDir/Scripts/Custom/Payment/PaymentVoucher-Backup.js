
ko.bindingHandlers.stopBinding = {
    init: function () {
        return { controlsDescendantBindings: true };
    }
};
ko.virtualElements.allowedBindings.stopBinding = true;

var PaymentVoucher = function (data) {
    var self = this;
    self.header = ko.observable("adsdada");
    self.isVendorTab = ko.observable(true);
    self.isOtherTab = ko.observable(false);
    self.swtichTab = function (value) {
        if (value == "Vendor") {
            self.isVendorTab(true);
            self.isOtherTab(false);
        }
        else if (value == "Other") {
            self.isVendorTab(false);
            self.isOtherTab(true);
        }
    }

}