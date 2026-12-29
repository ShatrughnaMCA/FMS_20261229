var VendorPaymentVoucher = function (data) {
    var self = this;
    self.PaymentVoucherVendorMasterVM = ko.observable(new PaymentVoucherVendorMaster());
    self.PaymentVoucherVendorDetailsVM = ko.observableArray([new PaymentVoucherVendorDetail()]);
    self.PaymentVoucherVenderToPay = ko.observableArray([new PaymentVoucherVendorDetail()]);
    self.ContractorCodeDropDown = ko.observableArray([]);

    self.BankBranchDropDown = ko.observableArray([]); self.BankBranchDropDownAll = ko.observableArray([]);

    self.modeofpaymentDropdown = ko.observableArray([]);

    self.IsVisibleChequeDetails = ko.observable(false);
    self.ModeOfPaymentName = ko.observable('');

    self.PaymentVoucherDetails = ko.observableArray([]); // payment details grid new

    self.BankDropDown = ko.observableArray([]);
    if (data != null) {
    }
    self.GetVendorPaymentVoucher = function () {
        Common.Ajax('GET', '/Payment/GetVendorPaymentVoucher', {}, 'json', self.GetVendorPaymentVoucherSuccessHandler);
    }
    self.GetVendorPaymentVoucherSuccessHandler = function (response) {
        if (response != null) {
            ko.mapping.fromJS(response.ContractorVM, {}, self.ContractorCodeDropDown);
            ko.mapping.fromJS(response.BankNameListVM, {}, self.BankDropDown);
            ko.mapping.fromJS(response.BankBranchVM, {}, self.BankBranchDropDownAll);
            ko.mapping.fromJS(response.ModeOfPaymentVM, {}, self.modeofpaymentDropdown);
        }
    }


    self.BranchLedgerCode = ko.observable();
    self.PaymentVoucherVendorMasterVM().BankCode.subscribe(function (newValue) {
        if (isNaN(newValue) == false && newValue != "") {
            $.each(self.BankDropDown(), function (index, val) {
                if (val.BankId() == parseInt(newValue)) {
                    //self.PaymentVoucherVendorMasterVM().BankLedgerCode(val.BankLedgerId());
                    //self.BankLedgerCode(val.BankLedgerId());
                    return false;
                }
            })
            var filteredBankBranch = new Array();
            ko.utils.arrayForEach(self.BankBranchDropDownAll(), function (item) {
                if (item.BankId() == newValue) {
                    filteredBankBranch.push(item);
                }
            });
            ko.mapping.fromJS(filteredBankBranch, {}, self.BankBranchDropDown);
        }
        else {
            ko.mapping.fromJS([], {}, self.BankBranchDropDown);
        }
    });

    self.PaymentVoucherVendorMasterVM().BranchCode.subscribe(function (newValue) {
        if (isNaN(newValue) == false && newValue != "") {
            $.each(self.BankBranchDropDown(), function (index, val) {
                if (newValue != null && newValue != "" && newValue != undefined) {
                    if (val.BranchId() == parseInt(newValue)) {
                        self.PaymentVoucherVendorMasterVM().BranchLedgerCode(val.BranchLedgerId());
                        self.BranchLedgerCode(val.BranchLedgerId());
                        return false;
                    }
                }
            })
        }


    });


    self.VendorDetail = ko.observable(new VendorDetails());

    self.PaymentVoucherVendorMasterVM().ExpenseVoucherCode.subscribe(function (item) {
        

        if (item != undefined && item != "") {
            Common.Ajax('GET', '/Payment/GetPaymentDetailByExpId', { ExpId: item }, 'json', self.GetPaymentDetailSuccessHandler);
        }
        else {
            self.PaymentVoucherVendorDetailsVM.removeAll();
        }
    });


    self.GetPaymentDetailSuccessHandler = function (response) {

        if (response != null) {
            ko.mapping.fromJS(response, {
                PaymentVoucherVendorDetailsVM: PaymentVoucherVendorDetailMapping,
            }, self.PaymentVoucherVendorDetailsVM);
        }

    }

    self.OpenPopuUp = function (data) {
        ClearData();
        //$('#OpenPopUpModal').modal('show');
        var Count = 0;
        var PayCount = 0;
            $.each(self.PaymentVoucherVendorDetailsVM(), function (index, val) {
                var amt = self.CalculateAmt(val.Amount(), val.AmountPaid());
                if (val.IsPay() !== null && val.IsPay() != false) //&& parseFloat(val.ToPay()) > 0
                {
                    PayCount++;
                    if (parseFloat(amt) < parseFloat(val.ToPay())) {
                        Count = 2;
                        return;
                    }
                    else if (parseFloat(val.ToPay()) <= 0) {
                        Count = 3; return;
                    }
                    else if (parseFloat(val.ToPay()) != parseFloat(amt)) {
                        Count = 4; return;
                    }
                    else {
                        if (Count == 0) {
                            Count = 1;
                        }
                    }
                }
            });

        
        if (Count == 1) {
            if (PayCount == 1) {
                if (data.VendorCode != undefined && data.VendorCode != "") {
                    Common.Ajax('GET', '/Payment/GetPartyDetailsByPartyId', { partyId: data.VendorCode() }, 'json', self.GetPartyDetailSuccessHandler);
                    $('#OpenPopUpModal').modal('show');
                    ClearData();
                    return;
                }
            }
            else {
                Common.DisplayError("Select only one entry at a time");
            }  
        }
        else if (Count == 0) {
            Common.DisplayError("Select at least one entry for payment.");

        } else if (Count == 3) {
            Common.DisplayError("To Pay amount should be greater than zero.");
        }
        else if (Count == 2) {
            Common.DisplayError("Amount shouldn't be less than sum of Paid Amount And To Pay Amount");
        }
        else if (Count == 4) {
            Common.DisplayError("To Pay amount should be equal to Total Dues.");
        }
        
    }

    self.GetPartyDetailSuccessHandler = function (response) {

        if (response != null) {
            ko.mapping.fromJS(response.PartyName, {}, self.PaymentVoucherVendorMasterVM().VendorName);
            ko.mapping.fromJS(response.BankName, {}, self.PaymentVoucherVendorMasterVM().BankName);
            ko.mapping.fromJS(response.BranchName, {}, self.PaymentVoucherVendorMasterVM().BranchName);
            ko.mapping.fromJS(response.PartyAcno, {}, self.PaymentVoucherVendorMasterVM().AccountNo);
            ko.mapping.fromJS(response.PartyAddress, {}, self.PaymentVoucherVendorMasterVM().Address);
            ko.mapping.fromJS(response.PartyId, {}, self.PaymentVoucherVendorMasterVM().PartyId);
            ko.mapping.fromJS(response.LedgerId, {}, self.PaymentVoucherVendorMasterVM().LedgerId);
            ko.mapping.fromJS(response.PartyId, {}, self.PaymentVoucherVendorMasterVM().VendorCode);
        }

    }

    self.OpenPopuUpOld = function () {
        ClearData();
        $('#OpenPopUpModal').modal('hide');
        var Count = 0;
        $.each(self.PaymentVoucherVendorDetailsVM(), function (index, val) {
            var amt = self.CalculateAmt(val.Amount(), val.AmountPaid());
            if (val.IsPay() !== null && val.IsPay() != false) //&& parseFloat(val.ToPay()) > 0
            {
                if (parseFloat(amt) < parseFloat(val.ToPay())) {
                    Count = 2;
                    return;
                }
                else if (parseFloat(val.ToPay()) <= 0) {
                    Count = 3; return;
                }
                else {
                    if (Count == 0) {
                        Count = 1;
                    }
                }
            }
        });

        if (Count == 1) {
            $('#OpenPopUpModal').modal('show');
            ClearData();
            return;
        }
        else if (Count == 0) {
            Common.DisplayError("Select at least one entry for payment.");

        } else if (Count == 3) {
            Common.DisplayError("To Pay amount should be greater than zero.");
        }
        else if (Count == 2) { Common.DisplayError("Amount shouldn't be less than sum of Paid Amount And To Pay Amount"); }
    }
    self.OpenPopuUp1 = function () {
        $('#OpenPopUpModal').modal('hide');
        var Count = 0;
        $.each(self.PaymentVoucherVendorDetailsVM(), function (index, val) {
            if (val.IsPay() !== null && val.IsPay() != false) {
                Count = 1; return;
            }
        });

        if (Count != 0) {
            $('#OpenPopUpModal').modal('show');
            ClearData();
            return;
        }
        else {
            Common.DisplayError("Select at least one entry for payment.");

        }

        //$.each(self.PaymentVoucherVendorDetailsVM(), function (index, val) {
        //    if (val.IsPay() !== null && val.IsPay() != false)
        //    {
        //        Count = 1;
        //        $('#OpenPopUpModal').modal('show');
        //        ClearData();
        //        return;
        //    }
        //});

    }
    //self.OpenPopuUpView = function (data) {
    //    $('#OpenPopUpModalView').modal('show');
    //    var voucherCode = data.VoucherCode();
    //    if (voucherCode != undefined && voucherCode != "") {
    //        Common.Ajax('GET', '/Payment/GetPaymentVoucherVendorDetails', { ExpenseVoucherNumber: voucherCode }, 'json', GetPaymentDetailSuccessHandler);
    //        function GetPaymentDetailSuccessHandler (response) {
    //            if (response != null) {
    //                ko.mapping.fromJS(response, {
    //                }, self.PaymentVoucherVendorMasterVM);
    //            }
    //        }
    //    }
    //}

    self.OpenPopuUpView = function (data) {
        $('#OpenPopUpModalView').modal('show');
        var voucherCode = data.VoucherCode();
        if (voucherCode != undefined && voucherCode != "") {
            Common.Ajax('GET', '/Payment/GetPaymentVoucherVendorDetails', { ExpenseVoucherNumber: voucherCode }, 'json', GetPaymentDetailSuccessHandler);
            function GetPaymentDetailSuccessHandler(response) {
                if (response != null) {
                    ko.mapping.fromJS(response, {
                    }, self.PaymentVoucherDetails);
                }
            }
        }
    }

    self.Back = function () {
        window.location.href = "/Payment/Index/196";
    }

    self.ClosePopup = function () {
        $('#OpenPopUpModal').modal('hide');
        //window.location.href = "/Payment/AllocationGrid?yearId=" + self.FinancialYear().Id();
    }
    self.ClosePopupView = function () {
        $('#OpenPopUpModalView').modal('hide');
        //window.location.href = "/Payment/AllocationGrid?yearId=" + self.FinancialYear().Id();
    }
    self.CreatePaymentVoucherVendor = function () {
        if (self.PaymentVoucherVendorMasterVM().VoucherDate() == null || self.PaymentVoucherVendorMasterVM().VoucherDate() == undefined || self.PaymentVoucherVendorMasterVM().VoucherDate() == '') {
            Common.DisplayError("Select Voucher Date.");
            return false;
        }
        if (self.PaymentVoucherVendorMasterVM().ModeOfPaymentCode() == null || self.PaymentVoucherVendorMasterVM().ModeOfPaymentCode() == undefined || self.PaymentVoucherVendorMasterVM().ModeOfPaymentCode() == '') {
            Common.DisplayError("Select Payment Mode");
            return false;
        }
        if (self.PaymentVoucherVendorMasterVM().BankCode() == null || self.PaymentVoucherVendorMasterVM().BankCode() == undefined || self.PaymentVoucherVendorMasterVM().BankCode() == '') {
            Common.DisplayError("Select Bank");
            return false;
        }
        if (self.PaymentVoucherVendorMasterVM().BranchCode() == null || self.PaymentVoucherVendorMasterVM().BranchCode() == undefined || self.PaymentVoucherVendorMasterVM().BranchCode() == '') {
            Common.DisplayError("Select Branch");
            return false;
        }
        if ($("#PaymentVoucher").validationEngine('validate', { validateNonVisibleFields: false })) {
            var url = '/Payment/CreatePaymentVoucherVendor';

            self.PaymentVoucherVendorDetailsVM.remove(function (val) { return val.IsPay() === null || val.IsPay() === false });
            $.each(self.PaymentVoucherVendorDetailsVM(), function (index, val) {
                val.VoucherDate(new Date(parseInt(val.VoucherDate().replace(/(^.*\()|([+-].*$)/g, ''))));

                if (parseFloat(val.ToPay()) + parseFloat(val.AmountPaid()) == parseFloat(val.Amount())) {
                    val.PayStatus(1);
                }
                else {
                    val.PayStatus(3);
                }

                val.IsActive(true);
                val.AmountPaid(val.ToPay());
            });

            self.PaymentVoucherVendorMasterVM().BranchLedgerCode(self.BranchLedgerCode());

            if (self.PaymentVoucherVendorMasterVM().ModeOfPaymentCode() == "31") { self.PaymentVoucherVendorMasterVM().UniqueTransactionNumber(''); self.PaymentVoucherVendorMasterVM().ChequeNumber(''); }
            var dataToPost = ko.toJSON({
                PaymentVoucherVendorMasterVM: self.PaymentVoucherVendorMasterVM,
                PaymentVoucherVendorDetailsVM: self.PaymentVoucherVendorDetailsVM
            });
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.CreatePaymentVoucherVendorSuccessHandler);
        }
    }
    self.CreatePaymentVoucherVendorSuccessHandler = function (response) {
        //Common.DisplaySuccess('Data saved successfully.');
        var jvNumber = response.PaymentVoucherVendorMasterVM.VoucherNumber;
        var message = "Payment Voucher " + jvNumber + " generated Successfully."
        Common.DisplaySuccess(message);

        $('#OpenPopUpModal').modal('hide');
        if (self.PaymentVoucherVendorMasterVM().ExpenseVoucherCode != undefined && self.PaymentVoucherVendorMasterVM().ExpenseVoucherCode != "") {
            Common.Ajax('GET', '/Payment/GetPaymentDetailByExpId', { ExpId: self.PaymentVoucherVendorMasterVM().ExpenseVoucherCode }, 'json', self.GetPaymentDetailSuccessHandler);
        }
    }
    self.CalculateAmt = function (Amount, AmountPaid) {
        if (isNaN(parseFloat(Amount)))
            Amount = 0;
        if (isNaN(parseFloat(AmountPaid)))
            AmountPaid = 0;

        var CalculatedAmount = parseFloat(Amount) - parseFloat(AmountPaid);
        if (isNaN(CalculatedAmount)) { CalculatedAmount = 0; }
        return CalculatedAmount.toFixed(2);
    }

    self.CalculateDue = function (obj) {
        var amount = 0; var AmountPaid = 0; var DueAmount = 0; var Amount = 0;
        Amount = parseFloat(obj.Amount());

        var NewDue = 0;
        if (isNaN(obj.AmountPaid()) || obj.AmountPaid() == "" || obj.AmountPaid == undefined) {
        }
        else { AmountPaid = parseFloat(obj.AmountPaid()); }

        if (isNaN(obj.DueAmount()) || obj.DueAmount() == "" || obj.DueAmount == undefined) {
        }
        else { DueAmount = parseFloat(obj.DueAmount()); }

        if (isNaN(obj.Amount()) || obj.Amount() == "" || obj.Amount == undefined) {
        }
        else { Amount = parseFloat(obj.Amount()); }

        NewDue = parseFloat(Amount) - parseFloat(AmountPaid);
        obj.DueAmount(NewDue);

    }
    self.PaymentVoucherVendorMasterVM().ModeOfPaymentCode.subscribe(function (item) {
        // self.PaymentVoucherVendorMasterVM().ModeOfPaymentDetail('');


        if (item != undefined && item != "") {
            if (item != 68) {
                self.IsVisibleChequeDetails(true);
                if (item == 29) {
                    self.ModeOfPaymentName('Cheque');

                }
                else if (item == 31) { self.ModeOfPaymentName('RTGS'); }

                else if (item == 72) { self.ModeOfPaymentName('Demand Draft'); }

            }
            else {
                self.IsVisibleChequeDetails(false);


            }


            if (item == 0) {
                self.IsVisibleChequeDetails(false);
                //self.JournalVoucherMasterVM().BankCode('');
                //self.JournalVoucherMasterVM().BranchCode('');
            }
        }
        else {

            if (item != 68) {
                self.IsVisibleChequeDetails(true);
                if (item == 29) {
                    self.ModeOfPaymentName('Cheque');

                }
                else if (item == 31) { self.ModeOfPaymentName('RTGS'); }

                else if (item == 72) { self.ModeOfPaymentName('Demand Draft'); }
            }
            else {
                self.IsVisibleChequeDetails(false);

            }




            if (item == 0) {
                self.IsVisibleChequeDetails(false);
                //self.JournalVoucherMasterVM().BankCode('');
                //
                // self.BankDropDown().removeAll();
                //self.JournalVoucherMasterVM().BranchCode('');
            }
        }
    });


}
var VendorDetails = function () {
    var self = this;
    self.BankName = ko.observable(); self.BranchName = ko.observable();
    self.AccountNo = ko.observable();
    self.IFSCCode = ko.observable();
    self.GSTNo = ko.observable();
    self.PANNo = ko.observable();
    self.Address = ko.observable();

    self.PartyId = ko.observable();
    self.LedgerId = ko.observable();
}




var PaymentVoucherVendorMaster = function () {
    var self = this;
    self.VoucherCode = ko.observable();
    self.ExpenseVoucherCode = ko.observable();
    self.VoucherNumber = ko.observable();
    self.VoucherDate = ko.observable();
    self.VendorCompanyCode = ko.observable();
    self.VendorCode = ko.observable();
    self.BankCode = ko.observable();
    self.ChequeNumber = ko.observable();
    self.ChequeDate = ko.observable();
    self.IsActive = ko.observable(true);
    self.CreatedBy = ko.observable();
    self.CreatedDate = ko.observable();
    self.ModifiedBy = ko.observable();
    self.ModifiedDate = ko.observable();

    self.PartyId = ko.observable();
    self.LedgerId = ko.observable();


    self.VendorName = ko.observable();
    self.BankName = ko.observable();
    self.BranchName = ko.observable();
    self.Address = ko.observable();
    self.AccountNo = ko.observable();

    self.ModeOfPaymentCode = ko.observable();
    self.BranchCode = ko.observable();
    self.BranchLedgerCode = ko.observable();


    self.PaymentBankName = ko.observable();
    self.PaymentBranchName = ko.observable();
    self.ModeOfPaymentName = ko.observable();

    self.UniqueTransactionNumber = ko.observable();
}

var PaymentVoucherVendorDetail = function () {
    var self = this;
    self.ID = ko.observable();
    self.VoucherCode = ko.observable();
    self.Amount = ko.observable();
    self.AmountPaid = ko.observable();
    self.DueAmount = ko.observable();
    self.ToPay = ko.observable();
    self.VendorCode = ko.observable();
    self.VendorName = ko.observable();

    self.Desciprtion = ko.observable();
    self.PayStatus = ko.observable(); self.PayStatusView = ko.observable();
    self.IsPay = ko.observable(false);// checked /uncheked
    self.ExpenseVoucherCode = ko.observable(false);

    self.IsActive = ko.observable(true);

    self.VoucherNumber = ko.observable();
    self.VoucherDate = ko.observable();
    self.PaymentVoucherNumber = ko.observable();
}
var PaymentVoucherVendorDetailMapping = {
    create: function (options) {
        return new PaymentVoucherVendorDetail(options.data);
    }
};
function ClearData() {
    $("#txtVoucherNumber").val('');
    $("#txtUniqueTransactionNumber").val('');
    $("#txtChequeNumber").val('');
    $("#dtChequeDate").val('');
    //$("#ddlBankName").data("kendoDropDownList").value(null);
    $("#ddlBankName").val('');
    $("#ddlModeOfPayment").val('');
    $("#ddlBranchName").val('');
}

