ko.bindingHandlers.stopBinding = {
    init: function () {
        return { controlsDescendantBindings: true };
    }
};
ko.virtualElements.allowedBindings.stopBinding = true;

var ReceiptForm = function (data) {
    var self = this;
    self.header = ko.observable("adsdada");
    self.isIncomeTab = ko.observable(true);
    self.isOtherTab = ko.observable(false);
    self.swtichTab = function (value) {
        if (value == "Income") {
            self.isIncomeTab(true);
            self.isOtherTab(false);
        }
        else if (value == "Other") {
            self.isIncomeTab(false);
            self.isOtherTab(true);
        }
    }

}