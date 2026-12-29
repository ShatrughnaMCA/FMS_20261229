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
    self.FinancialYear = ko.observable();

    self.BranchAddress = ko.observable();

    self.ReceiptIncomeDetails = ko.observableArray([]);
};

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
};

var ReceiptIncomeVVM = function () {
    var self = this;
    self.ReceiptVM = ko.observable(new ReceiptIncomePrototype());
    self.TransactionVM = ko.observable(new ReceiptIncomeDetailPrototype());

    //self.LedgerAccountDropDownList = ko.observableArray([]);

    self.TransactionListVM = ko.observableArray([new ReceiptIncomeDetailPrototype(null)]);
              
    //self.ChallanAccountHeadList = ko.observableArray([]);

    self.DepartmentDropDownList = ko.observableArray([]);
    self.BankDropDownList = ko.observableArray([]);
    self.BranchDropDownList = ko.observableArray([]);
    self.PaymentModeDropDownList = ko.observableArray([]);
    self.SectorDropDownList = ko.observableArray([]);
    self.BlockDropDownList = ko.observableArray([]);

    self.AccountHeadList = ko.observableArray([]);
    self.ReceiptSubHeadList = ko.observableArray([]);
    self.BankBranchAddressList = new Array();

    self.DisabledField = ko.observable(false);
    self.TotalAmount = ko.observable();

    self.ReceiptChallanReflink = ko.observable();
    self.ReceiptChallanNo = ko.observable();
    self.IsChallanReceiptGenerated = ko.observable(false);

    self.AmountInWords = ko.observable();
    self.FinancialYear = ko.observable();

    self.InitializeBasicData = function () {
        self.BindBasicReceiptDetails();
        self.BindAccountCategoryAndReceipt();
        self.BindPaymentModeDropDownList();
    };

    self.BindCurrentFinancialYear = function () {
        $.get("/Common/GetFinancialYearListAsDataSource", function (data, status) {
            var currentFY = data.Data.find(x => x.IsCurrentFinancialYear == true).FYYearCode;
            var fyIndex = data.Data.findIndex(x => x.IsCurrentFinancialYear == true);
            self.ReceiptVM().FinancialYear(currentFY);
            self.FinancialYear(currentFY);
        });
    };

    self.BindBasicReceiptDetails = function () {
        Common.Ajax('GET', '/Receipt/GetReceiptDetails', {}, 'json', BasicReceiptDetailSuccessResponse);
        function BasicReceiptDetailSuccessResponse(response) {
            ko.mapping.fromJS(response.DepartmentListVM, {}, self.DepartmentDropDownList);  
            ko.mapping.fromJS(response.BankNameListVM, {}, self.BankDropDownList);
            ko.mapping.fromJS(response.BankBranchNameListVM, {}, self.BranchDropDownList);
            ko.mapping.fromJS(response.DepositorListVM, {}, self.DepositorSourceCombo);
            ko.mapping.fromJS(response.SectorListVM, {}, self.SectorDropDownList);
            ko.mapping.fromJS(response.BlockListVM, {}, self.BlockDropDownList);
            self.BankBranchAddressList = response.BankBranchNameListVM;   
        }
    };

    self.BindAccountCategoryAndReceipt = function () {
        //Common.Ajax('GET', '/Receipt/GetAccHeadDetail', {}, 'json', CategoryDetailVMSuccessHandler);
        Common.Ajax('GET', '/Receipt/GetAccountHeadDetail', {}, 'json', CategoryAndReceiptSuccessResponse);
        function CategoryAndReceiptSuccessResponse(response) {
            self.AccountHeadList(response.AccountHeadList);
            self.ReceiptSubHeadList(response.ReceiptSubHeadList); 
        }
    };

    self.BindPaymentModeDropDownList = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            //url: '/Setup/GetPaymentType',
            data: { ConfigType: "PAYMENT_MODE" },
            url: '/Common/GetFMSConfigurationListAsDataSource',
            success: function (response) {
                if (response.Data.length > 0) {
                    ko.mapping.fromJS(response.Data, {}, self.PaymentModeDropDownList);
                } else {
                    self.PaymentModeDropDownList([]);
                }
            }
        });
    };
      
    self.IsAddableTransactionDetail = function (index) {
        if (self.TransactionListVM().length == 1 || self.TransactionListVM().length == (index + 1))
            return true;
        return false;
    };

    self.AddTransactionDetail = function () {
        self.TransactionListVM.push(new ReceiptIncomeDetailPrototype());
    };

    self.IsRemovableTransactionDetail = function (index) {
        if (self.TransactionListVM().length == 1)
            return false;
        return true;
    };

    self.RemoveTransactionDetail = function () {
        self.TransactionListVM.remove(this);
    };
      
    self.CancelReceiptData = function () {
        window.location.href = "/Receipt/Landing";
    };

    self.ResetReceiptData = function () {
        window.location.href = "/Receipt/CREntry";
    };

    //Save Challan Receipt Info
    self.SaveReceiptData = function () {
        if ($("#ReceiptForm").validationEngine('validate', { validateNonVisibleFields: false })) {
            if (self.ReceiptVM().ClearanceDate() < self.ReceiptVM().DepositeDate()) {
                Common.DisplaySuccess('Clearance Date must be greater or equal to the Deposit Date ');
            }
            else if (self.ReceiptVM().VoucherDate() < self.ReceiptVM().ClearanceDate()) {
                Common.DisplaySuccess('Receipt Date must be greater or equal to the Clearance Date ');
            }
            else {  
                var url = '/Receipt/SaveReceiptIncomeData';

                if (self.ReceiptVM().ReceiptIncomeDetails().length == 0) {
                    ko.utils.arrayForEach(self.TransactionListVM(), function (item) {
                        self.ReceiptVM().ReceiptIncomeDetails().push(item);
                    });
                }

                var dataToPost = ko.toJSON(self.ReceiptVM());
                Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveReceiptDataSuccessResponse);
            }
        }
        else {
            $("#ReceiptForm").validationEngine({});
        } 
    };

    self.SaveReceiptDataSuccessResponse = function (response) {
        if (response != null) {
            alertify.alert('Receipt Info', 'Data saved successfully. The Receipt No is ' + response.VoucherNo, function () { window.location.reload(true); });
        }
        else {
            alertify.error("Network Error.. Try after some time.");
        }
    };

    self.ReceiptVM().ChallanNo.subscribe(function (item) {
        if (item != undefined && item != "") {
            var chaType = $("#chalType").val();//extra param added for PIMS challan entry
            ////Common.Ajax('GET', '/Receipt/GetPropertyDetail', { id: item, type: chaType }, 'json', registrationIdGetSuccessHandler);
            //Common.Ajax('GET', '/Receipt/GetPropertyDetailTemp', { id: item, type: chaType }, 'json', registrationIdGetSuccessHandler);
            Common.Ajax('GET', '/Receipt/GetChallanDetailForReceipt', { id: item, type: chaType }, 'json', self.ChallanSubscribeActionSuccessResponse);

        }
    });

    self.ChallanSubscribeActionSuccessResponse = function (response) {
        if (response.CanEditReceipt == true) {
            self.ReceiptChallanReflink(response.SourceReferenceNo);
            self.ReceiptChallanNo(response.ChallanNo);
            //self.IsChallanReceiptGenerated(true);
            var message = "<a href='" + response.SourceReferenceNo + "' target='_blank'>Receipt allready exist.</a>";
            alertify.alert("RECEIPT STATUS", message, function () { window.location.reload(true); });
        }
        else {
            ko.mapping.fromJS(response, {}, self.ReceiptVM);

            if (response.ReceiptIncomeDetails.length > 0) {
                //self.ChallanAccountHeadList.removeAll();
                //ko.mapping.fromJS(response.ReceiptIncomeDetails, {}, self.ChallanAccountHeadList);
                self.TransactionListVM.removeAll();
                ko.mapping.fromJS(response.ReceiptIncomeDetails, {}, self.TransactionListVM);
                //$.each(viewModel.ChallanAccountHeadList(), function (index, val) {
                //    var tp = new ReceiptIncomeDetailPrototype();
                //    ko.mapping.fromJS(response.ReceiptIncomeDetails[index], {}, tp);
                //    self.TransactionListVM.push(tp);
                //});
                var _Branch = self.BranchDropDownList().find(x => x.BranchId() == response.PaymentReceivedViaTypeId);
                self.ReceiptVM().BranchAddress(_Branch.BranchName());
            }
            else {
                self.TransactionListVM([new ReceiptIncomeDetailPrototype(null)]);
                //self.ChallanAccountHeadList([]);
            }
        }
    };

   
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
        ko.mapping.fromJS(Math.trunc(sum), {}, self.ReceiptVM().ChallanAmount);
        var amount = UtilityJS.INRInWords(self.ReceiptVM().ChallanAmount());
        self.AmountInWords(amount);
        return sum;
    }, this);

    self.IndianFormatAmount = ko.pureComputed(function () {
        if (self.ReceiptVM().ChallanAmount() == "" || self.ReceiptVM().ChallanAmount() == undefined || self.ReceiptVM().ChallanAmount() == null) {
            return "";
        }
        else {
            return UtilityJS.VedicNumberFormat(Math.trunc(self.ReceiptVM().ChallanAmount()));
        }
    });

};
