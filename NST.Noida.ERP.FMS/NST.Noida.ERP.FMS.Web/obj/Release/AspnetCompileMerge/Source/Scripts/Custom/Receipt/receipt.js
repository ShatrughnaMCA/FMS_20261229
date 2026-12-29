var AccountDataPrototype = function () {
    var self = this;
    self.BankId = ko.observable();
    self.BankCodeId = ko.observable();
    self.SourceReferenceNo = ko.observable();
    self.VoucherNo = ko.observable();
    self.VoucherDate = ko.observable();
    self.DepositeDate = ko.observable();
    self.ClearanceDate = ko.observable();
    self.PaymentReceivedViaTypeId = ko.observable();
    self.Description = ko.observable();
    self.ChallanNo = ko.observable();
    self.ChallanAmount = ko.observable();
    self.DepartmentId = ko.observable();
    self.PartyId = ko.observable();
    self.LedgerId = ko.observable();
    self.DepositorName = ko.observable();
    self.RecieptType = ko.observable();
    self.Sector = ko.observable();
    self.Block = ko.observable();
    self.PlotNo = ko.observable();
    self.SectorT = ko.observable();
    self.BlockT = ko.observable();
    self.RegistrationId = ko.observable();
    self.GSTNo = ko.observable();
    self.ApplicantName = ko.observable();
    self.Address = ko.observable();
    self.TypeInfo = ko.observable();
    self.TypeDesc = ko.observable();
    self.HeadDetailVMs = ko.observableArray([]);
    self.SourceTypeId = ko.observable("2");
    self.ChallanExists = ko.observable("false");
    self.FieldDisabled = ko.observable(false);
    self.Link = ko.observable();
    self.TaxableValue = ko.observable();
    self.TaxValue = ko.observable();
    self.CheckTaxType = ko.observable(true);
    self.PaymentReceiveTypeId = ko.observable(); //new
    self.ChallanType = ko.observable(); //PIMS challan entry -- duplicate
    self.OldChallanNo = ko.observable(); //PIMS challan entry -- duplicate
    self.NewChallanNo = ko.observable(); //PIMS challan entry -- duplicate
    self.LedgerHeadDetailVMs = ko.observableArray([]);
}

var receiptVM = function () {
    var self = this;

    self.AccountCategoryDropDown = ko.observableArray([]);
    self.AccountHeadCombo = ko.observableArray([]);
    self.PaymentSourceCombo = ko.observableArray([]);
    self.DepartmentSourceCombo = ko.observableArray([]);
    self.DepositorSourceCombo = ko.observableArray([]);
    self.DivisionalAccountCombo = ko.observableArray([]);
    self.SectorCombo = ko.observableArray([]);
    self.BlockCombo = ko.observableArray([]);
    self.AccountChartData = ko.observable(new AccountDataPrototype());
    self.BankBranchMaster = new Array();
    self.HeadDetailVMs = ko.observableArray([new HeadDetails(null)]);
    self.CategorySources = ko.observableArray();
    self.HeadSources = ko.observableArray();
    self.SubHeadSources = ko.observableArray();
    self.PaymentTypeSourceCombo = ko.observableArray([]); //new
    self.ChallanTypeList = ko.observableArray([]); //PIMS challan entry -- duplicate

    self.JalApiToken = ko.observable();

    self.AccountChartData().CheckTaxType.subscribe(function (data) {
        if (data != null && data != undefined) {
            if (data) {
            }

            if (!data) {
            }
        }
    })

    //Account Catgory Drop Down
    Common.Ajax('GET', '/Receipt/GetReceiptDetails', {}, 'json', AccountCategoryVMSuccessHandler);
    function AccountCategoryVMSuccessHandler(response) {
        ko.mapping.fromJS(response.BankNameListVM, {}, self.AccountCategoryDropDown);
        ko.mapping.fromJS(response.PaymentSourceListVM, {}, self.PaymentSourceCombo);
        ko.mapping.fromJS(response.DepartmentListVM, {}, self.DepartmentSourceCombo);
        ko.mapping.fromJS(response.DepositorListVM, {}, self.DepositorSourceCombo);
        ko.mapping.fromJS(response.SectorListVM, {}, self.SectorCombo);
        ko.mapping.fromJS(response.BlockListVM, {}, self.BlockCombo);
        self.BankBranchMaster = response.BankBranchNameListVM;
    }

    Common.Ajax('GET', '/Receipt/GetAccHeadDetail', {}, 'json', CategoryDetailVMSuccessHandler);
    function CategoryDetailVMSuccessHandler(response) {
        self.CategorySources(response.CategoryHead);
        self.HeadSources(response.DepositHead);
        self.SubHeadSources(response.SubDepositHead);

        if (response.DepositHead != null) {
            ko.mapping.fromJS(response, {
                HeadDetailVMs: HeadDetailMapping
            }, self);
        }
        else {
            self.HeadDetailVMs([new receiptVM()]);
        }
    }

    self.addHeadDetail = function () {
        self.HeadDetailVMs.push(new HeadDetails());
    };

    self.removeHeadDetail = function () {
        self.HeadDetailVMs.remove(this);
    };

    self.isaddHeadDetail = function (index) {
        if (self.HeadDetailVMs().length == 1 || self.HeadDetailVMs().length == (index + 1))
            return true;
        return false;
    }

    self.isremoveHeadDetail = function (index) {
        if (self.HeadDetailVMs().length == 1)
            return false;
        return true;
    }

    //Account Head Drop Down
    self.AccountChartData().BankId.subscribe(function (newValue) {
        if (isNaN(newValue) == false && newValue != "") {
            var filteredBranch = new Array();
            ko.utils.arrayForEach(self.BankBranchMaster, function (item) {
                if (item.BankId == newValue) {
                    filteredBranch.push(item)
                }
            });
            ko.mapping.fromJS(filteredBranch, {}, self.AccountHeadCombo);
        }
        else {
            ko.mapping.fromJS([], {}, self.AccountHeadCombo);
        }
    });

    self.CancelData = function () {
        window.location.href = "/Receipt/Landing";
    }

    self.ResetData = function () {
        window.location.href = "/Receipt/Index";
    }

    //Save Chart of Account Data
    self.SaveData = function () {

        if (self.AccountChartData().ChallanExists()) {
            Common.DisplayError('Challan already exists. ');
        }
        else if (self.AccountChartData().ClearanceDate() < self.AccountChartData().DepositeDate()) {
            Common.DisplaySuccess('Cheque Clearance Date must be greater or equal to the Deposit Date ');
        }
        else if (self.AccountChartData().VoucherDate() < self.AccountChartData().ClearanceDate()) {
            Common.DisplaySuccess('Receipt Date must be greater or equal to the Cheque Clearance Date ');
        }
        else {
            if ($("#ReceiptForm").validationEngine('validate', { validateNonVisibleFields: false })) {
                //var url = '/Receipt/SaveHttpClientReceiptData';
                var url = '/Receipt/SaveReceiptData';
                if ($("#chalType").val() == "PIMS Challan") {
                    Subscription.dispose();
                    ko.mapping.fromJS(self.AccountChartData().NewChallanNo(), {}, self.AccountChartData().ChallanNo);
                }
                if (self.AccountChartData().HeadDetailVMs().length == 0) {
                    ko.utils.arrayForEach(self.HeadDetailVMs(), function (item) {
                        self.AccountChartData().HeadDetailVMs().push(item)
                    });
                }
               
                ko.utils.arrayForEach(self.HeadDetailVMs(), function (item) {
                    self.taxable_Amount = ko.observable(item.TaxableAmount());
                    var amount = item.TaxableAmount();
                    var subheadId = item.SubDepositHeadId();
                    var subhead = item.SubDepositHeadText();
                    self.AccountChartData().LedgerHeadDetailVMs.push({ "TaxableAmount": amount, "SubheadId": subheadId, "Subhead": subhead });
                    //self.AccountChartData().LedgerHeadDetailVMs = this.data;
                    
                });
                
                
               // self.totalAmount = ko.observable(100);
                var dataToPost = ko.toJSON(self.AccountChartData());
                Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', successAccountSaveHandler);
            }
            else {
                $("#AccountChart").validationEngine({});
            }
        }
    }

    function successAccountSaveHandler(response) {
        if (response.DepartmentId == 94) {
            //self.JalApiHandler(response);
        }
        else {
            ko.mapping.fromJS(response, {}, self.AccountChartData());
            self.HeadDetailVMs([new HeadDetails(null)]);
            Common.DisplaySuccess('Data saved successfully. The Receipt No is ' + response.VoucherNo);
            //alert("Receipt No is : " + response.VoucherNo);
            setTimeout(function () {
                window.location.href = "/Receipt/Index";
            }, 1000);
        }
    }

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

    //function successAccountSaveHandler(response) {
    //    ko.mapping.fromJS(response, {}, self.AccountChartData());
    //    self.HeadDetailVMs([new HeadDetails(null)]);
    //    Common.DisplaySuccess('Data saved successfully. The Receipt No is ' + response.VoucherNo);
    //    //alert("Receipt No is : " + response.VoucherNo);
    //    setTimeout(function () {
    //        //window.location.href = "/Receipt/Search";
    //        window.location.href = "/Receipt/Index";
    //    }, 1000);
    //}

    var Subscription = self.AccountChartData().ChallanNo.subscribe(function (item) {
        if (item != undefined && item != "") {
            var chaType = $("#chalType").val();//extra param added for PIMS challan entry
            ////Common.Ajax('GET', '/Receipt/GetPropertyDetail', { id: item, type: chaType }, 'json', registrationIdGetSuccessHandler);
            Common.Ajax('GET', '/Receipt/GetPropertyDetailTemp', { id: item, type: chaType }, 'json', registrationIdGetSuccessHandler);
            //Common.Ajax('GET', '/Receipt/GetChallanDetailForReceipt', { id: item, type: chaType }, 'json', registrationIdGetSuccessHandler);
            function registrationIdGetSuccessHandler(response) {
                ko.mapping.fromJS(response, {}, self.AccountChartData);

                self.HeadDetailsGridVM = ko.observableArray([]);
                if (response.HeadDetailVMs.length > 0) {
                    ko.mapping.fromJS(response, {
                        HeadDetailVMs: HeadDetailMapping
                    }, self);                    

                    ko.mapping.fromJS(response.HeadDetailVMs, {}, self.HeadDetailsGridVM);

                    $.each(viewModel.HeadDetailsGridVM(), function (index, val) {
                        viewModel.HeadDetailVMs()[index].DepositHeadId(val.DepositHeadId().toString());
                    });
                    if (response.RegistrationId != null && response.RegistrationId > 0) {
                        //$("#sourceType").attr('disabled', true);
                        //$("input[type=radio]").attr('disabled', true);
                        $('input[name=sourceType]').attr("disabled", true);
                    }
                    else {
                        $('input[name=sourceType]').attr("disabled", false);
                    }
                }
                else {
                    self.HeadDetailVMs([new HeadDetails(null)]);
                }
            }
        }
    });

    self.AccountChartData().ClearanceDate.subscribe(function (item) {
        if (item != undefined && item != "") {

        }
    });

    self.AccountChartData().PaymentReceivedViaTypeId.subscribe(function (item) {
        if (item != undefined && item != "") {
            Common.Ajax('GET', '/Receipt/GetBankDetail', { Id: item }, 'json', BankDetailVMSuccessHandler);
            function BankDetailVMSuccessHandler(response) {
                ko.mapping.fromJS(response.BankId, {}, self.AccountChartData().BankId);
                ko.mapping.fromJS(response.BankCodeId, {}, self.AccountChartData().BankCodeId);
                if (response.BankCodeId == null) {
                    Common.DisplayError('Bank is not active.');
                }
            }
        }
    });

    self.AccountChartData().ChallanAmount = ko.computed(function () {
        var sum = parseFloat(0);
        var valueT = parseFloat(0);
        var valueTax = parseFloat(0);
        var arr = self.HeadDetailVMs();
        for (var i = 0; i < arr.length; i++) {

            if (!isNaN(arr[i].TaxableAmount())) {
                sum += parseFloat(arr[i].TaxableAmount());
                if (arr[i].SubDepositHeadId() != _gst_cgst && arr[i].SubDepositHeadId() != _gst_sgst && arr[i].SubDepositHeadId() != _gst_igst)
                    valueT += parseFloat(arr[i].TaxableAmount());
                else
                    valueTax += parseFloat(arr[i].TaxableAmount());
            }

            if (self.AccountChartData().CheckTaxType()) {
                if (arr[i].CGSTPayableAmount() != null && arr[i].CGSTPayableAmount() != undefined && arr[i].SGSTPayableAmount() != null && arr[i].SGSTPayableAmount() != undefined) {
                    if (!isNaN(arr[i].CGSTPayableAmount())) {
                        sum += parseFloat(arr[i].CGSTPayableAmount());
                        valueTax += parseFloat(arr[i].CGSTPayableAmount());
                    }
                    if (!isNaN(arr[i].SGSTPayableAmount())) {
                        sum += parseFloat(arr[i].SGSTPayableAmount());
                        valueTax += parseFloat(arr[i].SGSTPayableAmount());
                    }
                }
            }

            if (!self.AccountChartData().CheckTaxType()) {
                if (arr[i].IGSTPayableAmount() != null && arr[i].IGSTPayableAmount() != undefined) {
                    if (!isNaN(arr[i].IGSTPayableAmount())) {
                        sum += parseFloat(arr[i].IGSTPayableAmount());
                        valueTax += parseFloat(arr[i].IGSTPayableAmount());
                    }
                }
            }

        }
        sum = parseFloat(sum).toFixed(2);
        ko.mapping.fromJS(sum, {}, self.AccountChartData().ChallanAmount);
        ko.mapping.fromJS(valueT, {}, self.AccountChartData().TaxableValue);
        ko.mapping.fromJS(valueTax, {}, self.AccountChartData().TaxValue);
        return sum;
    }, this);
    self.GetPaymentType = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/Setup/GetPaymentType',
            success: function (response) {
                if (response.length > 0) {
                    ko.mapping.fromJS(response, {}, self.PaymentTypeSourceCombo);
                } else {
                    self.AllotteeList.removeAll();
                }
            }
        });
    }
    self.GetPaymentType();

    //PIMS Challan entry--Duplicate
    self.GetChallanType = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/Setup/GetTempChallanType',
            success: function (response) {
                if (response.length > 0) {
                    ko.mapping.fromJS(response, {}, self.ChallanTypeList);
                } 
            }
        });
    }
    self.GetChallanType();
}

var HeadDetails = function (data) {
    var self = this;
    self.CGSTPayableAmount = ko.observable();
    self.SGSTPayableAmount = ko.observable();
    self.IGSTPayableAmount = ko.observable();
    self.FundingAmount = ko.observable();
    self.CategoryHeadId = ko.observable();
    self.DepositHeadId = ko.observable();
    self.SubDepositHeadId = ko.observable();
    self.PrimaryHeadId = ko.observable();
    self.SubDepositHeadText = ko.observable();
    self.TaxableAmount = ko.observable();
    self.RowTotalAmount = ko.observable();
    self.Description = ko.observable();
    self.HeadSourcesSel = ko.observableArray();
    self.PrimarySourcesSel = ko.observableArray();
    self.SubHeadSourcesSel = ko.observableArray();
    self.CGSTPayableTax = ko.observable(9);
    self.SGSTPayableTax = ko.observable(9);
    self.IGSTPayableTax = ko.observable(18);
    self.FieldDisableTax = ko.observable(true);

    if (data != null)
        ko.mapping.fromJS(data, {}, self);
    if (data != null) {
        if (data.TaxableAmount >= 0) {
            ko.mapping.fromJS(0, {}, self.CGSTPayableTax);
            ko.mapping.fromJS(0, {}, self.SGSTPayableTax);
            ko.mapping.fromJS(0, {}, self.IGSTPayableTax);
        }
    }

    self.RowTotalAmountOnBlurEvent = function (obj, event) {
        var self = obj;
        var total = parseFloat(0);
        var cal = 0;
        if (!isNaN(event.currentTarget.value) && event.currentTarget.value != "")
            total = parseFloat(event.currentTarget.value);

        if (viewModel.AccountChartData().CheckTaxType() != null && viewModel.AccountChartData().CheckTaxType() != undefined) {
            if (viewModel.AccountChartData().CheckTaxType()) {
                if (!isNaN(self.CGSTPayableTax()) && self.CGSTPayableTax() != "")
                    CGSTPayableTax = parseFloat(self.CGSTPayableTax());

                if (!isNaN(self.SGSTPayableTax()) && self.SGSTPayableTax() != "")
                    SGSTPayableTax = parseFloat(self.SGSTPayableTax());
            }

            if (!viewModel.AccountChartData().CheckTaxType()) {
                if (self.IGSTPayableTax() != null && self.IGSTPayableTax() != undefined) {
                    if (!isNaN(self.IGSTPayableTax()) && self.IGSTPayableTax() != "")
                        IGSTPayableTax = parseFloat(self.IGSTPayableTax());
                }
            }
        }

        cal = (total * 100) / (100 + CGSTPayableTax + SGSTPayableTax);
        cal = parseFloat(cal).toFixed(2);
        ko.mapping.fromJS(cal, {}, self.TaxableAmount);

    }

    self.RowTotalAmount = ko.computed(function () {
        var sum = parseFloat(0);
        if (!isNaN(self.TaxableAmount()) && self.TaxableAmount() != "")
            sum += parseFloat(self.TaxableAmount());
        if (viewModel != undefined) {
            if (viewModel.AccountChartData().CheckTaxType() != null && viewModel.AccountChartData().CheckTaxType() != undefined) {
                if (viewModel.AccountChartData().CheckTaxType()) {
                    if (self.CGSTPayableAmount() != null && self.CGSTPayableAmount() != undefined && self.SGSTPayableAmount() != null && self.SGSTPayableAmount() != undefined) {
                        if (!isNaN(self.CGSTPayableAmount()) && self.CGSTPayableAmount() != "")
                            sum += parseFloat(self.CGSTPayableAmount());

                        if (!isNaN(self.SGSTPayableAmount()) && self.SGSTPayableAmount() != "")
                            sum += parseFloat(self.SGSTPayableAmount());
                    }
                }

                if (!viewModel.AccountChartData().CheckTaxType()) {
                    if (self.IGSTPayableAmount() != null && self.IGSTPayableAmount() != undefined) {
                        if (!isNaN(self.IGSTPayableAmount()) && self.IGSTPayableAmount() != "")
                            sum += parseFloat(self.IGSTPayableAmount());
                    }
                }
            }
        }

        sum = parseFloat(sum).toFixed(2);

        return sum;
    }, self);

    self.DepositHeadId.subscribe(function (details) {
        if (details != undefined && details != "") {
            Common.Ajax('GET', '/Receipt/GetPrimaryHeadDetail', { Id: details }, 'json', SubHeadSuccessHandler);
            function SubHeadSuccessHandler(response) {
                ko.mapping.fromJS(response.SubDepositHead, {}, self.PrimarySourcesSel);

                if (viewModel.HeadDetailsGridVM != undefined && viewModel.HeadDetailsGridVM != null) {
                    $.each(viewModel.HeadDetailsGridVM(), function (index, val) {
                        viewModel.HeadDetailVMs()[index].PrimaryHeadId(val.PrimaryHeadId().toString());
                    });
                }
            }
        }
    }, this);

    self.PrimaryHeadId.subscribe(function (details) {
        if (details != undefined && details != "") {
            Common.Ajax('GET', '/Receipt/GetAccSubHeadDetail', { Id: details }, 'json', SubHeadSuccessHandler);
            function SubHeadSuccessHandler(response) {
                ko.mapping.fromJS(response.SubDepositHead, {}, self.SubHeadSourcesSel);

                if (viewModel.HeadDetailsGridVM != undefined && viewModel.HeadDetailsGridVM != null) {
                    $.each(viewModel.HeadDetailsGridVM(), function (index, val) {
                        viewModel.HeadDetailVMs()[index].SubDepositHeadId(val.SubDepositHeadId().toString());
                    });
                }
            }
        }
    }, this);

    self.CGSTPayableAmount = ko.computed(function () {
        //var sum = 0;
        //var tax = 0;
        //if (!isNaN(self.TaxableAmount()) && self.TaxableAmount() != "")
        //    sum = parseFloat(self.TaxableAmount());

        //if (!isNaN(self.CGSTPayableTax()) && self.CGSTPayableTax() != "")
        //    tax = parseFloat(self.CGSTPayableTax());

        //var result = sum * tax / 100;
        //result = parseFloat(result).toFixed(2);
        //return result;
    }, self);

    self.SGSTPayableAmount = ko.computed(function () {
        //var sum = 0;
        //var tax = 0;
        //if (!isNaN(self.TaxableAmount()) && self.TaxableAmount() != "")
        //    sum = parseFloat(self.TaxableAmount());
        //if (!isNaN(self.SGSTPayableTax()) && self.SGSTPayableTax() != "")
        //    tax = parseFloat(self.SGSTPayableTax());

        //var result = sum * tax / 100;
        //result = parseFloat(result).toFixed(2);
        //return result;
    }, self);

    self.IGSTPayableAmount = ko.computed(function () {
        //var sum = 0;
        //var tax = 0;
        //if (!isNaN(self.TaxableAmount()) && self.TaxableAmount() != "")
        //    sum = parseFloat(self.TaxableAmount());
        //if (!isNaN(self.IGSTPayableTax()) && self.IGSTPayableTax() != "")
        //    tax = parseFloat(self.IGSTPayableTax());

        //var result = sum * tax / 100;
        //result = parseFloat(result).toFixed(2);
        //return result;
    }, self);
}

var HeadDetailMapping = {
    create: function (options) {
        return new HeadDetails(options.data);
    }
};