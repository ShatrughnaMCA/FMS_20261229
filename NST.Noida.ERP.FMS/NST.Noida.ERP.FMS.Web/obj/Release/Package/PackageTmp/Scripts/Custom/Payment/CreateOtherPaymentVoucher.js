
var PaymentVoucherOtherMaster = function () {
    var self = this;
    self.VoucherCode = ko.observable();
    self.VoucherNumber = ko.observable();
    self.VoucherDate = ko.observable();
    self.BankCode = ko.observable();
    self.BankId = ko.observable();
    self.Description = ko.observable();
    self.IsActive = ko.observable(true);
    self.CreatedBy = ko.observable();
    self.CreatedDate = ko.observable();
    self.ModifiedBy = ko.observable();
    self.ModifiedDate = ko.observable();
}
var PaymentVoucherOtherDetails = function () {
    var self = this;
    self.ID = ko.observable();
    self.VoucherCode = ko.observable();
    self.AccountCode = ko.observable();
    self.AccountHeadCode = ko.observable();

    self.AccountHeadName = ko.observable();
    self.AccountName = ko.observable();
    self.PartyName = ko.observable();

    self.Amount = ko.observable();
    self.PartyCode = ko.observable();
    self.Description = ko.observable();
    self.IsActive = ko.observable(true);
    self.IsDeleted = ko.observable(false);
    self.Is_Visible = ko.observable(true);
}
var PaymentVoucherOtherDetailsMapping = {
    create: function (options) {
        return new PaymentVoucherOtherDetails(options.data);
    }
};

var PaymentVoucherOtherMasterMapping = {
    create: function (options) {
        return new PaymentVoucherOtherMaster(options.data);
    }
};

var OtherPaymentVoucher = function (data) {
    var self = this;
    self.PaymentVoucherOtherMasterVM = ko.observable(new PaymentVoucherOtherMaster());
    self.IsGridDisplay = ko.observable(true);
    self.PaymentVoucherOtherDetailsVM = ko.observableArray([]);

    self.ContractorCodeDropDown = ko.observableArray([]);
    self.VoucherNumCombo = ko.observableArray([]);

    self.Show = ko.observable(true);

    self.BankDropDown = ko.observableArray();
    self.AccountHeadDropDown = ko.observableArray([]);

    if (data != null) {

        ko.mapping.fromJS(data, {
            PaymentVoucherOtherDetailsVM: PaymentVoucherOtherDetailsMapping,
            PaymentVoucherOtherMasterVM: PaymentVoucherOtherMasterMapping
        }, self);
    }

    self.PaymentVoucherOtherDetailsVM.push(new PaymentVoucherOtherDetails());

    Common.Ajax('GET', '/Payment/GetAllHeadDropDown', {}, 'json', AccountChartSuccessHandler);
    function AccountChartSuccessHandler(response) {
        ko.mapping.fromJS(response, {}, self.AccountHeadDropDown);
    }

    self.addNewPaymentVoucher = function () {
        self.PaymentVoucherOtherDetailsVM.push(new PaymentVoucherOtherDetails());
    }

    //self.GetVendor = function () {
    //    Common.Ajax('GET', '/Payment/GetAllVendor', {}, 'json', self.GetVendorSuccessHandler);
    //}
    //self.GetVendorSuccessHandler = function (response) {
    //    if (response != null) {
    //        ko.mapping.fromJS(response.ContractorVM, {}, self.ContractorCodeDropDown);
            
    //    }
    //}
    Common.Ajax('GET', '/Payment/GetAllPaymentVoucherOtherNum', {}, 'json', VoucherNumberSuccessHandler);
    function VoucherNumberSuccessHandler(response) {
        ko.mapping.fromJS(response, {}, self.VoucherNumCombo);
    }

    //self.GetPaymentVoucherOther = function (item)
    //{
    //    if (item != undefined && item != "") {
    //        Common.Ajax('GET', '/Payment/GetPaymentVoucherOther', { VoucherCode: item }, 'json', paymentVoucherGetSuccessHandler);
    //        function paymentVoucherGetSuccessHandler(response) {
    //            if (response.PaymentVoucherOtherMasterVM != null) {
    //                ko.mapping.fromJS(response, {
    //                    PaymentVoucherOtherMasterVM: PaymentVoucherOtherMasterMapping//,
    //                    //PaymentVoucherOtherDetailsVM: PaymentVoucherOtherDetailsMapping
    //                }, self);
    //                ko.mapping.fromJS(response.PaymentVoucherOtherDetailsVM, { PaymentVoucherOtherDetailsVM: PaymentVoucherOtherDetailsMapping }, self.PaymentVoucherOtherDetailsVM);
    //            }
    //            else {
    //                self.PaymentVoucherOtherMasterVM().VoucherDate('');
    //                self.PaymentVoucherOtherDetailsVM.removeAll();
    //                self.PaymentVoucherOtherDetailsVM.push(new PaymentVoucherOtherDetails());
    //            }
    //        }
    //    }
    //    else {
    //        self.PaymentVoucherOtherMasterVM().VoucherDate('');
    //        self.PaymentVoucherOtherDetailsVM.removeAll();
    //        self.PaymentVoucherOtherDetailsVM.push(new PaymentVoucherOtherDetails());
    //    }
    //}
    //self.PaymentVoucherOtherMasterVM().VoucherNumber.subscribe(function (item) {
    //    if (item != undefined && item != "") {
    //        Common.Ajax('GET', '/Payment/GetPaymentVoucherOther', { VoucherCode: item }, 'json', paymentVoucherGetSuccessHandler);
    //        function paymentVoucherGetSuccessHandler(response) {
    //            if (response.PaymentVoucherOtherMasterVM != null) {
    //                ko.mapping.fromJS(response, {
    //                    PaymentVoucherOtherMasterVM: PaymentVoucherOtherMasterMapping//,
    //                    //PaymentVoucherOtherDetailsVM: PaymentVoucherOtherDetailsMapping
    //                }, self);
    //                ko.mapping.fromJS(response.PaymentVoucherOtherDetailsVM, { PaymentVoucherOtherDetailsVM: PaymentVoucherOtherDetailsMapping}, self.PaymentVoucherOtherDetailsVM);
    //            }
    //            else {
    //                self.PaymentVoucherOtherMasterVM().VoucherDate('');
    //                self.PaymentVoucherOtherDetailsVM.removeAll();
    //                self.PaymentVoucherOtherDetailsVM.push(new PaymentVoucherOtherDetails());
    //            }
    //        }
    //    }
    //    else {
    //        self.PaymentVoucherOtherMasterVM().VoucherDate('');
    //        self.PaymentVoucherOtherDetailsVM.removeAll();
    //        self.PaymentVoucherOtherDetailsVM.push(new PaymentVoucherOtherDetails());
    //    }
    //});


    self.GetPaymentVoucherOther = function (VoucherCode) {
        Common.Ajax('GET', '/Payment/GetPaymentVoucherOther', { VoucherCode: VoucherCode }, 'json', self.GetPaymentVoucherOtherSuccessHandler);
    }
    self.GetPaymentVoucherOtherSuccessHandler = function (response) {
        if (response != null) {
            if (response.JournalVoucherMasterVM != null)
            {
                ko.mapping.fromJS(response, {
                    PaymentVoucherOtherDetailsVM: PaymentVoucherOtherDetailsMapping,
                    PaymentVoucherOtherMasterVM: PaymentVoucherOtherMasterMapping
                    
                }, self);
            }
            else {
                self.PaymentVoucherOtherMasterVM().VoucherDate('');
                self.PaymentVoucherOtherDetailsVM.removeAll();
                self.PaymentVoucherOtherDetailsVM.push(new PaymentVoucherOtherDetails());
            }
            ko.mapping.fromJS(response.BankNameListVM, {}, self.BankDropDown);
            ko.mapping.fromJS(response.ContractorVM, {}, self.ContractorCodeDropDown);
        }
    }


    self.CreatePaymentVoucherOther = function () {
        if ($("#OtherVoucher").validationEngine('validate', { validateNonVisibleFields: false }))
        {
            if (self.PaymentVoucherOtherDetailsVM().length > 0)
            {
                var url = '/Payment/CreatePaymentVoucherOther';
                $.each(self.PaymentVoucherOtherDetailsVM(), function (index, val) {
                    val.VoucherCode(self.PaymentVoucherOtherMasterVM().VoucherCode());
                });
                var dataToPost = ko.toJSON({
                    PaymentVoucherOtherDetailsVM: self.PaymentVoucherOtherDetailsVM,
                    PaymentVoucherOtherMasterVM: self.PaymentVoucherOtherMasterVM
                });

                Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.CreatePaymentVoucherOtherSuccessHandler);
            }
        }
    }
    
    self.CreatePaymentVoucherOtherSuccessHandler = function (response) {
        var jvNumber = response.PaymentVoucherOtherMasterVM.VoucherNumber;
        var message = "Other Payment Voucher " + jvNumber + " generated Successfully."
        Common.DisplaySuccess(message);
        self.IsGridDisplay(true);
        self.Reset();
    }
    self.Edit = function (data) {
        data.Is_Visible(true);
    }
    self.DisplayView = function (data) {
        self.IsGridDisplay(false); self.Show(false);
        var item = data.VoucherCode();
        if (item != undefined && item != "") {
            Common.Ajax('GET', '/Payment/GetPaymentVoucherOther', { VoucherCode: item }, 'json', paymentVoucherGetSuccessHandler);
            function paymentVoucherGetSuccessHandler(response) {
                if (response.PaymentVoucherOtherMasterVM != null)
                {
                    ko.mapping.fromJS(response, {
                        PaymentVoucherOtherMasterVM: PaymentVoucherOtherMasterMapping//,
                    }, self);
                    ko.mapping.fromJS(response.PaymentVoucherOtherDetailsVM,
                        { PaymentVoucherOtherDetailsVM: PaymentVoucherOtherDetailsMapping },
                        self.PaymentVoucherOtherDetailsVM);
                }
                else {
                    self.PaymentVoucherOtherMasterVM().VoucherDate('');
                    self.PaymentVoucherOtherDetailsVM.removeAll();
                    self.PaymentVoucherOtherDetailsVM.push(new PaymentVoucherOtherDetails());
                }
            }
        }
        else {
            self.PaymentVoucherOtherMasterVM().VoucherDate('');
            self.PaymentVoucherOtherDetailsVM.removeAll();
            self.PaymentVoucherOtherDetailsVM.push(new PaymentVoucherOtherDetails());
        }
        
    }

    
    self.ButtonStatus = function () 
    {
        self.Show(true);
        if (self.IsGridDisplay() == true) {
            self.Reset();
            self.IsGridDisplay(false);
        }
        else {
            self.IsGridDisplay(true);
        }
    }
    self.Cancel = function (data) {
        data.Is_Visible(false);
    }

    self.Delete = function (data) {
        if (self.PaymentVoucherOtherDetailsVM().length > 1)
            self.PaymentVoucherOtherDetailsVM.remove(data);
    }
    self.Reset = function () 
        {
        self.PaymentVoucherOtherMasterVM().VoucherDate('');
        self.PaymentVoucherOtherMasterVM().VoucherNumber('');
        self.PaymentVoucherOtherMasterVM().BankCode(0);
        self.PaymentVoucherOtherMasterVM().Description('');
        self.PaymentVoucherOtherDetailsVM.removeAll();
        self.PaymentVoucherOtherDetailsVM.push(new PaymentVoucherOtherDetails());


      

    }
   

    self.selectSubHead = function (obj, event) {
        obj.PartyCode.subscribe(function (item) {
            var count = 0; 
            $.each(self.PaymentVoucherOtherDetailsVM(), function (index, val) {
                var Codeval = 0; var Contval = 0;
                if (isNaN(val.AccountHeadCode) && isNaN(val.PartyCode))
                {
                    Codeval = val.AccountHeadCode(); Contval = val.PartyCode();
                }
                else
                {
                    Codeval = val.AccountHeadCode; Contval = val.PartyCode();
                }
                if (parseInt(Contval) == parseInt(item) && parseInt(Codeval) == parseInt(obj.AccountHeadCode()))
                {
                    ++count;
                }
                if (count > 1) {
                    Common.DisplayError('Duplicate Account Head & Party Name, cannot be selected.');
                    
                    obj.PartyCode(''); 
                    //obj.AccountHeadCode('');
                    //self.PaymentVoucherOtherDetailsVM.PartyCode(0);
                    return false;
                }
            });

            //if (item != undefined && item != "") {
            //    obj.PartyCode(item);
            //}
            //else {
            //    obj.PartyCode('');
            //}
        });
    }

    self.selectSubHead1 = function (obj, event) {
        obj.AccountHeadCode.subscribe(function (item) {
            if (item != undefined && item != "") {
                obj.AccountCode(item);
            }
            else
                obj.AccountCode('');
        });
    }



}
