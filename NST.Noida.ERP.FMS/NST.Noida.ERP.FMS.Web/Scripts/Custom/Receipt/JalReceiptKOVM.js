var ReceiptIncomePrototype = function () {
    var self = this;
    self.ReceiptIncomeId = ko.observable();
    self.SourceReferenceNo = ko.observable();
    self.SourceTypeId = ko.observable(2);
    self.VoucherNo = ko.observable();
    self.VoucherDate = ko.observable();
    self.BankId = ko.observable();
    self.BankCode = ko.observable();
    self.BankName = ko.observable();
    self.DepositeDate = ko.observable();
    self.PaymentReceivedViaTypeId = ko.observable();//for Bank's Branch Id
    self.Description = ko.observable();
    self.ChallanNo = ko.observable();
    self.ChallanAmount = ko.observable();
    self.DepartmentId = ko.observable();
    self.DepartmentName = ko.observable();
    self.DepositorName = ko.observable();
    self.SectorId = ko.observable();
    self.SectorName = ko.observable();
    self.BlockId = ko.observable();
    self.BlockName = ko.observable();
    self.PlotNoId = ko.observable();
    self.PlotName = ko.observable();
    self.RegId = ko.observable();
    self.GSTNo = ko.observable();
    self.ApplicantName = ko.observable();
    self.ApplicantAddress = ko.observable();
    self.FYCode = ko.observable();
    self.IsYearClosed = ko.observable();
    self.CreatedOn = ko.observable();
    self.CreatedBy = ko.observable();
    self.ModifiedOn = ko.observable();
    self.ModifiedBy = ko.observable();
    self.LedgerId = ko.observable();
    self.ClearanceDate = ko.observable();
    self.OldReceiptId = ko.observable();
    self.CanEditReceipt = ko.observable();
    self.TypeInfo = ko.observable();
    self.TypeDesc = ko.observable();
    self.PaymentReceiveTypeId = ko.observable();
    self.PIMSReceiptStatus = ko.observable();
    self.ReceiptIncomeDetails = ko.observableArray([]);
}

var ReceiptIncomeVVM = function () {
    var self = this;
    self.ReceiptVM = ko.observable(new ReceiptIncomePrototype());
    self.TransactionListVM = ko.observableArray([new ReceiptIncomeDetailPrototype(null)]);
    self.ChallanAccountHeadList = ko.observableArray([]);

    self.DepartmentDropDownList = ko.observableArray([]);
    self.BankDropDownList = ko.observableArray([]);
    self.BranchDropDownList = ko.observableArray([]);
    self.PaymentModeDropDownList = ko.observableArray([]);
    self.SectorDropDownList = ko.observableArray([]);
    self.BlockDropDownList = ko.observableArray([]);

    self.AccountHeadList = ko.observableArray([]);
    self.ReceiptSubHeadList = ko.observableArray([]);
    self.BankBranchAddressList = new Array();

    self.JalApiToken = ko.observable();
    self.DisabledField = ko.observable(false);
    self.TotalAmount = ko.observable();

    self.InitializeBasicData = function () {
        self.BindBasicReceiptDetails();
        self.BindAccountCategoryAndReceipt();
        self.BindModeOfPaymentType();
    }

    self.BindBasicReceiptDetails = function () {
        Common.Ajax('GET', '/Receipt/GetReceiptDetails', {}, 'json', BasicReceiptDetailSuccessResponse);
        function BasicReceiptDetailSuccessResponse(response) {
            ko.mapping.fromJS(response.DepartmentListVM, {}, self.DepartmentDropDownList);
            //ko.mapping.fromJS(response.PaymentSourceListVM, {}, self.PaymentModeDropDownList);
            ko.mapping.fromJS(response.BankNameListVM, {}, self.BankDropDownList);
            ko.mapping.fromJS(response.DepositorListVM, {}, self.DepositorSourceCombo);
            ko.mapping.fromJS(response.SectorListVM, {}, self.SectorDropDownList);
            ko.mapping.fromJS(response.BlockListVM, {}, self.BlockDropDownList);
            self.BankBranchAddressList = response.BankBranchNameListVM;
        }
    }

    self.BindAccountCategoryAndReceipt = function () {
        //Common.Ajax('GET', '/Receipt/GetAccHeadDetail', {}, 'json', CategoryDetailVMSuccessHandler);
        Common.Ajax('GET', '/Receipt/GetAccountHeadDetail', {}, 'json', CategoryAndReceiptSuccessResponse);
        function CategoryAndReceiptSuccessResponse(response) {
            self.AccountHeadList(response.AccountHeadList);
            self.ReceiptSubHeadList(response.ReceiptSubHeadList);
            //self.HeadSources(response.DepositHead);
            //self.SubHeadSources(response.SubDepositHead);
        }
    }

    self.BindModeOfPaymentType = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/Setup/GetPaymentType',
            success: function (response) {
                if (response.length > 0) {
                    ko.mapping.fromJS(response, {}, self.PaymentModeDropDownList);
                } else {
                    self.PaymentModeDropDownList([]);
                }
            }
        });
    }

    self.IsAddableTransactionDetail = function (index) {
        if (self.TransactionListVM().length == 1 || self.TransactionListVM().length == (index + 1))
            return true;
        return false;
    }
    self.AddTransactionDetail = function () {
        self.TransactionListVM.push(new ReceiptIncomeDetailPrototype());
    };

    self.IsRemovableTransactionDetail = function (index) {
        if (self.TransactionListVM().length == 1)
            return false;
        return true;
    }
    self.RemoveTransactionDetail = function () {
        self.TransactionListVM.remove(this);
    };

    //Account Head Drop Down
    self.ReceiptVM().BankId.subscribe(function (newValue) {
        if (isNaN(newValue) == false && newValue != "") {
            var filteredBranch = new Array();
            ko.utils.arrayForEach(self.BankBranchAddressList, function (item) {
                if (item.BankId == newValue) {
                    filteredBranch.push(item)
                }
            });
            ko.mapping.fromJS(filteredBranch, {}, self.BranchDropDownList);

            var _bankName = self.BankDropDownList().find(b => b.BankId() == newValue).BankName();
            self.ReceiptVM().BankName(_bankName);
        }
        else {
            ko.mapping.fromJS([], {}, self.BranchDropDownList);
        }
    });

    self.CancelReceiptData = function () {
        window.location.href = "/Receipt/Landing";
    }

    self.ResetReceiptData = function () {
        window.location.href = "/Receipt/CREntry";
    }

    //Save Chart of Account Data
    self.SaveReceiptData = function () {
        if (self.ReceiptVM().CanEditReceipt()) {
            Common.DisplayError('Challan already exists. ');
        }
        else if (self.ReceiptVM().ClearanceDate() < self.ReceiptVM().DepositeDate()) {
            Common.DisplaySuccess('Cheque Clearance Date must be greater or equal to the Deposit Date ');
        }
        else if (self.ReceiptVM().VoucherDate() < self.ReceiptVM().ClearanceDate()) {
            Common.DisplaySuccess('Receipt Date must be greater or equal to the Cheque Clearance Date ');
        }
        else {
            if ($("#ReceiptForm").validationEngine('validate', { validateNonVisibleFields: false })) {
                //var url = '/Receipt/SaveHttpClientReceiptData';
                var url = '/Receipt/SaveReceiptIncomeData';
                
                if (self.ReceiptVM().ReceiptIncomeDetails().length == 0) {
                    ko.utils.arrayForEach(self.TransactionListVM(), function (item) {
                        self.ReceiptVM().ReceiptIncomeDetails().push(item)
                    });
                }

                var dataToPost = ko.toJSON(self.ReceiptVM());
                Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveReceiptDataSuccessResponse);
            }
            else {
                $("#ReceiptForm").validationEngine({});
            }
        }
    }

    self.SaveReceiptDataSuccessResponse = function (response) {
        if (response.DepartmentId == 94) {
            //self.JalApiHandler(response);
            alertify.alert('Receipt Info', 'Data saved successfully. The Receipt No is ' + response.VoucherNo, function () { window.location.reload(true); });
        }
        else {
            //ko.mapping.fromJS(response, {}, self.ReceiptVM());
            //self.TransactionListVM([new ReceiptIncomeDetailPrototype(null)]);
            alertify.alert('Receipt Info', 'Data saved successfully. The Receipt No is ' + response.VoucherNo, function () { window.location.reload(true); });
            //Common.DisplaySuccess('Data saved successfully. The Receipt No is ' + response.VoucherNo);            
            //setTimeout(function () {
            //    window.location.href = "/Receipt/CREntry";
            //}, 1000);
        }
    }

    self.ReceiptVM().ChallanNo.subscribe(function (item) {
        if (item != undefined && item != "") {
            var chaType = $("#chalType").val();//extra param added for PIMS challan entry
            ////Common.Ajax('GET', '/Receipt/GetPropertyDetail', { id: item, type: chaType }, 'json', registrationIdGetSuccessHandler);
            //Common.Ajax('GET', '/Receipt/GetPropertyDetailTemp', { id: item, type: chaType }, 'json', registrationIdGetSuccessHandler);
            Common.Ajax('GET', '/Receipt/GetChallanDetailForReceipt', { id: item, type: chaType }, 'json', GetChallanDetailSuccessResponse);
            function GetChallanDetailSuccessResponse(response) {
                ko.mapping.fromJS(response, {}, self.ReceiptVM);

                if (response.ReceiptIncomeDetails.length > 0) {
                    //ko.mapping.fromJS(response, {
                    //    HeadDetailVMs: HeadDetailMapping
                    //}, self);

                    self.ChallanAccountHeadList.removeAll();
                    ko.mapping.fromJS(response.ReceiptIncomeDetails, {}, self.ChallanAccountHeadList);

                    self.TransactionListVM.removeAll();
                    $.each(viewModel.ChallanAccountHeadList(), function (index, val) {
                        //alert("catg - " + index + " - " + val.DepositHeadId());
                        //viewModel.TransactionListVM()[index].DepositHeadId(val.DepositHeadId().toString());
                        var tp = new ReceiptIncomeDetailPrototype();
                        ko.mapping.fromJS(response.ReceiptIncomeDetails[index], {}, tp);
                        self.TransactionListVM.push(tp);
                    });

                    //if (response.RegistrationId != null && response.RegistrationId > 0) {
                    //    //$("#sourceType").attr('disabled', true);
                    //    //$("input[type=radio]").attr('disabled', true);
                    //    $('input[name=sourceType]').attr("disabled", true);
                    //}
                    //else {
                    //    $('input[name=sourceType]').attr("disabled", false);
                    //}
                }
                else {
                    self.TransactionListVM([new ReceiptIncomeDetailPrototype(null)]);
                    self.ChallanAccountHeadList([]);
                }
            }
        }
    });

    self.JalApiHandler = function (response) {
        $.ajax({
            type: 'POST',
            contentType: 'application/x-www-form-urlencoded',
            data: { username: "admin", password: "Admin", grant_type: "password" },
            url: 'http://103.145.36.151:89/token',
            success: function (result) {
                self.JalApiToken(result.access_token);
                var rdata = {
                    "Erp_Receipt_Id": result.VoucherNo, "Rid": result.Rid, "Consumer_No": result.Consumer_No,
                    "Paid_Amt": result.ChallanAmount, "Challan_NO": result.ChallanNo, "Clearance_Date": result.ClearanceDate,
                    "Status": "SUCCESS", "Bank_Code": result.Bank_Code
                }
                $.ajax({
                    dataType: 'json',
                    type: 'POST',
                    contentType: 'application/json; charset=utf-8',
                    headers: { 'Authorization': "bearer " + self.JalApiToken() },
                    data: JSON.stringify(rdata),
                    url: 'http://103.145.36.151:89/api/Challan/InsertChallan',
                    success: function (result) {
                        alertify.message(result);
                        setTimeout(function () { window.location.href = "/Receipt/Index"; }, 1000);
                    },
                    error: function (ajaxRequest, strError) {
                        var respText = ajaxRequest.responseText;
                        alertify.error("Network error, Please try again later.");
                    }
                });
            },
            error: function (ajaxRequest, strError) {
                var respText = ajaxRequest.responseText;
                alertify.error("Network error, Please try again later.");
            }
        });
    }

    //self.ReceiptVM().PaymentReceivedViaTypeId.subscribe(function (item) {
    //    if (item != undefined && item != "") {
    //        Common.Ajax('GET', '/Receipt/GetBankDetail', { Id: item }, 'json', BankDetailVMSuccessHandler);
    //        function BankDetailVMSuccessHandler(response) {
    //            ko.mapping.fromJS(response.BankId, {}, self.ReceiptVM().BankId);
    //            ko.mapping.fromJS(response.BankCodeId, {}, self.ReceiptVM().BankCodeId);
    //            if (response.BankCodeId == null) {
    //                Common.DisplayError('Bank is not active.');
    //            }
    //        }
    //    }
    //});

    self.TotalAmount = ko.computed(function () {
        var sum = parseFloat(0);
        //var valueT = parseFloat(0);
        //var valueTax = parseFloat(0);
        var arr = self.TransactionListVM();
        for (var i = 0; i < arr.length; i++) {
            if (!isNaN(arr[i].TaxableAmount())) {
                sum += parseFloat(arr[i].TaxableAmount());
                //if (arr[i].SubDepositHeadId() != _gst_cgst && arr[i].SubDepositHeadId() != _gst_sgst && arr[i].SubDepositHeadId() != _gst_igst)
                //    valueT += parseFloat(arr[i].TaxableAmount());
                //else
                //    valueTax += parseFloat(arr[i].TaxableAmount());
            }
        }
        sum = parseFloat(sum).toFixed(2);
        //ko.mapping.fromJS(sum, {}, self.ReceiptVM().ChallanAmount);
        //ko.mapping.fromJS(valueT, {}, self.ReceiptVM().TaxableValue);
        //ko.mapping.fromJS(valueTax, {}, self.ReceiptVM().TaxValue);
        return sum;
    }, this);

}

var ReceiptIncomeDetailPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.ReceiptIncomeId = ko.observable();
    self.DepositHeadId = ko.observable();
    self.DepositHead = ko.observable();
    self.SubDepositHeadId = ko.observable();
    self.DepositSubHead = ko.observable();
    self.PrimaryAccountId = ko.observable();
    self.PrimaryAccount = ko.observable();
    self.LedgerId = ko.observable();
    self.LedgerName = ko.observable();
    self.TaxableAmount = ko.observable();
    self.CGSTPayableAmount = ko.observable();
    self.SGSTPayableAmount = ko.observable();
    self.IGSTPayableAmount = ko.observable();
    self.ItemSlno = ko.observable();
    self.Description = ko.observable();
    self.IsActive = ko.observable();
    self.CreatedOn = ko.observable();
    self.CreatedBy = ko.observable();
    self.ModifiedOn = ko.observable();
    self.ModifiedBy = ko.observable();
    self.ReceiptHeadId = ko.observable();
    self.ReceiptHead = ko.observable();
    self.ReceiptSubheadId = ko.observable();
    self.ReceiptSubhead = ko.observable();

    self.TotalAmount = ko.observable();
    self.PrimaryHeadId = ko.observable();
    self.PrimaryLedgerAccountDropDownList = ko.observableArray([]);
    self.SecondaryLedgerAccountDropDownList = ko.observableArray([]);

    self.DepositHeadId.subscribe(function (details) {
        if (details != undefined && details != "") {
            Common.Ajax('GET', '/Receipt/GetPrimaryLedgerAccountHeadDetail', { Id: details }, 'json', PrimaryLedgerAccountSuccessResponse);
            function PrimaryLedgerAccountSuccessResponse(response) {
                ko.mapping.fromJS(response.PrimaryAccountHeadList, {}, self.PrimaryLedgerAccountDropDownList);

                if (viewModel.ChallanAccountHeadList != undefined && viewModel.ChallanAccountHeadList != null) {
                    $.each(viewModel.ChallanAccountHeadList(), function (index, val) {
                        viewModel.TransactionListVM()[index].PrimaryAccountId(val.PrimaryAccountId());
                    });
                }
            }
        }
    }, this);

    self.PrimaryAccountId.subscribe(function (details) {
        if (details != undefined && details != "") {
            Common.Ajax('GET', '/Receipt/GetSecondaryAccountHeadDetail', { Id: details }, 'json', SecondaryAccountSuccessResponse);
            function SecondaryAccountSuccessResponse(response) {
                ko.mapping.fromJS(response.SecondaryAccountHeadList, {}, self.SecondaryLedgerAccountDropDownList);

                if (viewModel.ChallanAccountHeadList != undefined && viewModel.ChallanAccountHeadList != null) {
                    $.each(viewModel.ChallanAccountHeadList(), function (index, val) {
                        viewModel.TransactionListVM()[index].SubDepositHeadId(val.SubDepositHeadId());
                        var rshd = viewModel.ReceiptSubHeadList().find(x => x.ReceiptSubHeadId == viewModel.TransactionListVM()[index].ReceiptSubheadId());
                        viewModel.TransactionListVM()[index].ReceiptSubhead(rshd.ReceiptSubHead);
                    });
                }
            }
        }
    }, this);

    self.TotalAmountOnBlurEvent = function (obj, event) {
        var self = obj;
        var total = parseFloat(0);
        var cal = 0;
        if (!isNaN(event.currentTarget.value) && event.currentTarget.value != "")
            total = parseFloat(event.currentTarget.value);

        cal = parseFloat(total).toFixed(2);
        ko.mapping.fromJS(cal, {}, self.TaxableAmount);
    }

    self.TotalAmount = ko.computed(function () {
        var sum = parseFloat(0);
        if (!isNaN(self.TaxableAmount()) && self.TaxableAmount() != "")
            sum += parseFloat(self.TaxableAmount());  
        
        sum = parseFloat(sum).toFixed(2);
        return sum;
    }, self);
}