var ReceiptInfoPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.ReceiptIncomeId = ko.observable();
    self.SourceReferenceNo = ko.observable();
    self.SourceTypeId = ko.observable('2');
    self.VoucherNo = ko.observable();
    self.VoucherDate = ko.observable(new Date());
    self.BankId = ko.observable();
    self.BankCode = ko.observable();
    self.BankName = ko.observable();
    self.BranchId = ko.observable();
    self.BranchAddress = ko.observable();
    self.IFSC = ko.observable();
    self.BankAccountNo = ko.observable();
    self.AccountNo = ko.observable();
    self.DepositeDate = ko.observable();
    self.ClearanceDate = ko.observable();

    self.Description = ko.observable('CENTRAL ACCOUNT');
    self.ChallanId = ko.observable();
    self.ChallanNo = ko.observable();
    self.ChallanAmount = ko.observable();
    self.DepartmentId = ko.observable();
    self.Department = ko.observable();
    self.Depositor = ko.observable();
    self.SectorId = ko.observable();
    self.SectorName = ko.observable();
    self.BlockId = ko.observable();
    self.BlockName = ko.observable();
    self.PlotNo = ko.observable();
    self.PropertyNo = ko.observable();
    self.RegistrationId = ko.observable();
    self.GSTNo = ko.observable();
    self.Allottee = ko.observable();
    self.Applicant = ko.observable();
    self.ApplicantAddress = ko.observable();
    self.FinancialYearId = ko.observable();
    self.FinancialYear = ko.observable();
    self.IsYearClosed = ko.observable();
    self.LedgerId = ko.observable();
    self.LedgerName = ko.observable();
    self.OldReceiptId = ko.observable();
    self.CanEditReceipt = ko.observable();
    self.IsReceiptEditable = ko.observable();
    self.PaymentModeId = ko.observable();
    self.PaymentMode = ko.observable();
    self.PaymentReceiveTypeId = ko.observable();
    self.PaymentReceiveType = ko.observable();
    self.SourceType = ko.observable();
    self.HtmlContent = ko.observable();

    self.ChallanTypeId = ko.observable();
    self.ChallanType = ko.observable();
    self.DivisionId = ko.observable();
    self.Division = ko.observable();
    self.VendingZoneId = ko.observable();
    self.VendingZone = ko.observable();
    self.PropertyTypeId = ko.observable();
    self.PropertyType = ko.observable();
    self.FormNumber = ko.observable();
    self.ControlNo = ko.observable();
    self.ChallanDate = ko.observable();
    self.StartDate = ko.observable();
    self.EndDate = ko.observable();
    self.DueDate = ko.observable();

    self.ReceivedFrom = ko.observable();
    self.ChequeIssueBank = ko.observable();
    self.ChequeDate = ko.observable();
    self.ChequeAmount = ko.observable();

    self.JalChallanId = ko.observable();
    self.ConsumerNo = ko.observable();
    self.Connection = ko.observable();
    self.PipeSize = ko.observable();
    self.BillPeriod = ko.observable();
    self.PaymentDueDate = ko.observable();

    self.AmountInWords = ko.observable();
    self.IsActive = ko.observable();
    self.UserRefId = ko.observable();

    self.CreatedOn = ko.observable();
    self.CreatedBy = ko.observable();
    self.ModifiedOn = ko.observable();
    self.ModifiedBy = ko.observable();

    self.IsChallanExist = ko.observable(false);
    self.IsReeiptExist = ko.observable(false);
    self.Hyperlink = ko.observable();
    self.IsEditable = ko.observable(true);

    self.ReceiptTransactionList = ko.observableArray([]);
};

var TransactionPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.ReceiptIncomeId = ko.observable();
    self.AccountHeadId = ko.observable();
    self.PrimaryAccountId = ko.observable();
    self.TaxableAmount = ko.observable();
    self.HeadAmount = ko.observable();
    self.CGSTAmount = ko.observable();
    self.SGSTAmount = ko.observable();
    self.IGSTAmount = ko.observable();
    self.IsActive = ko.observable();
    self.ReceiptTypeId = ko.observable();
    self.ReceiptHeadId = ko.observable();
    self.LedgerId = ko.observable();
    self.LedgerName = ko.observable();
    self.ReceiptType = ko.observable();
    self.ReceiptHead = ko.observable();
    self.AccountHead = ko.observable();
    self.PrimaryAccount = ko.observable();
    self.Description = ko.observable();
    self.EmployeeName = ko.observable();
    self.EmployeeCode = ko.observable();

    self.ActionTypeId = ko.observable();
    self.ActionType = ko.observable();
};

var ReceiptMasterVVM = function () {
    var self = this;
    self.ReceiptVM = ko.observable(new ReceiptInfoPrototype());
    self.TransactionVM = ko.observable(new TransactionPrototype());

    self.TransactionList = ko.observableArray([new TransactionPrototype()]);
    //self.AccountCategoryList = ko.observableArray([]);
    self.AccountTypeList = ko.observableArray([]);
    self.AccountHeadList = ko.observableArray([]);
    self.PrimaryAccountList = ko.observableArray([]);

    self.ReceiptTypeList = ko.observableArray([]);
    self.ReceiptHeadList = ko.observableArray([]);

    self.PaymentModeList = ko.observableArray([]);

    self.ChallanTypeList = ko.observableArray(
        [
            { Text: "ERP CHALLAN", Value: "ERP CHALLAN" },
            { Text: "OLD CHALLAN", Value: "OLD CHALLAN" }
        ]
    );

    self.AccountCategoryList = ko.observableArray(
        [
            { Text: "ASSETS", Value: 1 },
            { Text: "LIABILITIES & PROVISIONS", Value: 2 },
            { Text: "RETAINED EARNINGS", Value: 3 },
            { Text: "REVENUE", Value: 4 },
            { Text: "EXPENSES", Value: 5 }
        ]
    );

    self.InitializeBasicInfo = function () {
        self.BindCurrentFinancialYear();  
        self.BindDepartmentDropDownList();
        //self.BindDivisionDropDownList();
        self.BindSectorDropDownList("sector");
        self.BindBlockDropDownList("block");
        self.BindPropertyTypeDropDownList();

        self.BindBankDropDownList();
        self.BindBankBranchDropDownList();
        self.BindPaymentModeDropDownList();
        //self.BindAccountHeadDropDownList();

        self.BindAccountHeadDropDownList();
        self.BindPrimaryAccountDropDownList();

        self.BindReceiptTypeDropDownList();
        self.BindReceiptHeadDropDownList();
    };

    self.BindCurrentFinancialYear = function () {
        $.get("/Common/GetFinancialYearListAsDataSource", function (data, status) {
            var currentFY = data.Data.find(x => x.IsCurrentFinancialYear == true).FYYearCode;
            var fyIndex = data.Data.findIndex(x => x.IsCurrentFinancialYear == true);
            self.ReceiptVM().FinancialYear(currentFY);
            //self.FinancialYear(currentFY);
        });
    };

    self.BindAccountTypeDropDownList = function () {
        Common.Ajax('GET', '/Receipt/GetAccHeadDetail', {}, 'json', self.BindingAccountSuccessResponse);
    };

    self.BindingAccountSuccessResponse = function (response) {
        //ko.mapping.fromJS(response.CategoryHead, {}, self.AccountCategoryList);
        ko.mapping.fromJS(response, {}, self.AccountTypeList); 
    };

    self.BindAccountHeadDropDownList = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            data: { "FilterType": "ACCOUNT_HEAD"},
            url: '/Receipt/GetAccountLedgerListByType',
            success: function (response) {
                if (response.length > 0) {
                    ko.mapping.fromJS(response, {}, self.AccountHeadList);
                } else {
                    //self.AllotteeList.removeAll();
                }
            }
        });
    };

    self.BindPrimaryAccountDropDownList = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            data: { "FilterType": "PRIMARY_ACCOUNT" },
            url: '/Receipt/GetAccountLedgerListByType',
            success: function (response) {
                if (response.length > 0) {
                    ko.mapping.fromJS(response, {}, self.PrimaryAccountList);
                } else {
                    //self.AllotteeList.removeAll();
                }
            }
        });
    };

    self.BindDepartmentDropDownList = function () {
        jQuery("#DepartmentId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Common/GetDepartmentListAsDataSource"
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Department", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindDivisionDropDownList = function () {
        jQuery("#DivisionId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Common/GetDivisionListAsDataSource"
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Division",
            "dataValueField": "DivisionId",
            "filter": "contains",
            "optionLabel": "---select---",
            "cascadeFrom": "DepartmentId",
            "cascadeFromField": "DepartmentId"
        });
    };

    self.BindSectorDropDownList = function (sector) {
        jQuery("#SectorId").kendoDropDownList({
            //"change": ChangeRegistrationIdEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Common/GetDropDownListByTypeAsDataSource",
                        "data": { "FilterType": "Sector" }
                    }
                },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindBlockDropDownList = function (block) {
        jQuery("#BlockId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Common/GetDropDownListByTypeAsDataSource",
                        "data": { "FilterType": "Block" }
                    }
                },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindPropertyTypeDropDownList = function () {
        jQuery("#PropertyTypeId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Common/GetPropertyTypeListAsDataSource"
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Type",
            "dataValueField": "TypeId",
            "filter": "contains",
            "optionLabel": "---select---"
        });
    };

    self.BindVendingZoneDropDownList = function () {
        jQuery("#VendingZoneId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetVendingZoneListAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true,
                "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "VendingZone",
            "filter": "contains",
            "dataValueField": "VendingZoneId",
            "optionLabel": "---select---"
        });
    };

    self.BindReceiptTypeDropDownList = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            data: { },
            url: '/Common/GetChallanReceiptHeadAsDataSource',
            success: function (response) {
                ko.mapping.fromJS(response.Data, {}, self.ReceiptTypeList);
            }
        });

        //jQuery("#ReceiptTypeId").kendoDropDownList({
        //    "dataSource": {
        //        "type": "aspnetmvc-ajax",
        //        "transport": {
        //            "read": {
        //                "url": "/Common/GetChallanReceiptHeadAsDataSource"
        //            }
        //        },
        //        "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
        //        "schema": { "data": "Data", "total": "Total" }
        //    },
        //    "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        //});
    };

    self.BindReceiptHeadDropDownList = function (typeid) {
        $.ajax({
            type: "GET",
            dataType: "Json",
            data: { id: typeid },
            url: '/Common/GetChallanReceiptSubHeadAsDataSource',
            success: function (response) {
                ko.mapping.fromJS(response.Data, {}, self.ReceiptHeadList);
            }
        });
        //jQuery("#ReceiptHeadId").kendoDropDownList({
        //    "dataSource": {
        //        "type": "aspnetmvc-ajax",
        //        "transport": { "read": { "url": "/Common/GetChallanReceiptSubHeadAsDataSource" } },
        //        "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
        //        "schema": { "data": "Data", "total": "Total" }
        //    },
        //    "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---",
        //    "cascadeFrom": "ReceiptHeadId", "cascadeFromField": "RefId"
        //});
    };

    //self.TransactionVM().ReceiptHeadId.subscribe(function () {
    //    self.TransactionVM().ReceiptType($('#ReceiptTypeId').data("kendoDropDownList").text());
    //    self.TransactionVM().ReceiptHead($('#ReceiptHeadId').data("kendoDropDownList").text());
    //});

    self.TransactionVM().ReceiptTypeId.subscribe(function (id) {
        self.BindReceiptHeadDropDownList(id);
        //self.TransactionVM().ReceiptType($('#ReceiptTypeId').data("kendoDropDownList").text());
        //self.TransactionVM().ReceiptHead($('#ReceiptHeadId').data("kendoDropDownList").text());
    });

    self.BindBankDropDownList = function () {
        jQuery("#BankId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetBankListAsDataSource", } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "BankName", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindBankBranchDropDownList = function () {
        jQuery("#BranchId").kendoDropDownList({
            "change": self.BranchIdChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetBanksBranchListAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "BranchName", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---",
            "cascadeFrom": "BankId", "cascadeFromField": "BankId"
        });
    };

    self.BranchIdChangeEvent = function (e) {
        e.preventDefault();
        var item = e.sender._cascadedValue;
        var bdl = e.sender.dataSource._data.find(x => x.BranchId == item);
        self.ReceiptVM().AccountNo(bdl.AccountNumber);
        self.ReceiptVM().IFSC(bdl.IFSCcode);
        self.ReceiptVM().BankName($('#BankId').data("kendoDropDownList").text());
        self.ReceiptVM().BranchAddress($('#BranchId').data("kendoDropDownList").text());
    };

    self.BindPaymentModeDropDownList = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            data: {ConfigType: "PAYMENT_MODE"},
            url: '/Common/GetFMSConfigurationListAsDataSource',
            success: function (response) {
                if (response.Data.length > 0) {
                    ko.mapping.fromJS(response.Data, {}, self.PaymentModeList);
                } else {
                    //self.AllotteeList.removeAll();
                }
            }
        });
    };

    self.AddTransactionInfo = function () {
        self.TransactionList.push(new TransactionPrototype());
    };

    self.RemoveTransactionInfo = function () {
        self.TransactionList.remove(this);
    };

    self.IsVisibleAddIcon = function (index) {
        if (self.TransactionList().length == 1 || self.TransactionList().length == (index + 1))
            return true;
        return false;
    };

    self.IsFirstRowTransation = function (index) {
        if (self.TransactionList().length == 1)
            return false;
        return true;
    };

    self.CancelButtonAction = function () {
        window.location.href = "/Receipt/Landing";
    };

    self.ResetButtonAction = function () {
        window.location.href = "/Receipt/Index";
    };

    self.ReceiptVM().ChallanId.subscribe(function (item) {
        if (item != undefined && item != "") {
            var chaType = self.ReceiptVM().ChallanType();//extra param added for PIMS challan entry
            Common.Ajax('GET', '/Receipt/GetPropertyDetail', { id: item, type: chaType }, 'json', self.ChallanIdSubscribeSuccessResponse);
            //Common.Ajax('GET', '/Receipt/GetPropertyDetailTemp', { id: item, type: chaType }, 'json', registrationIdGetSuccessHandler);
            //Common.Ajax('GET', '/Receipt/GetChallanDetailForReceipt', { id: item, type: chaType }, 'json', registrationIdGetSuccessHandler);
            
        }
    });

    self.ChallanIdSubscribeSuccessResponse = function (response) {
        if (response.IsReceiptExist == true) {
            var message = "<a href='" + response.Hyperlink + "' target='_blank'>Receipt allready exist.</a>";
            alertify.alert("RECEIPT STATUS", message, function () { window.location.reload(true); });
        }
        else {
            ko.mapping.fromJS(response, {}, self.ReceiptVM);
            self.ReceiptVM().VoucherDate(new Date());

            //self.TransactionList = ko.observableArray([]);
            if (response.ReceiptTransactionList.length > 0) {
                //ko.mapping.fromJS(response.ReceiptTransactionList, {}, self.TransactionList);   

                self.TransactionList.removeAll();
                $.each(response.ReceiptTransactionList, function (index, val) {
                    var tp = new TransactionPrototype();
                    ko.mapping.fromJS(response.ReceiptTransactionList[index], {}, tp);
                    self.TransactionList.push(tp);
                });
            }
            else {
                self.TransactionList([new TransactionPrototype()]);
            }
        }
        
    };

    self.ReceiptVM().ChallanAmount = ko.computed(function () {
        var sum = parseFloat(0);  
        var arr = self.TransactionList();
        for (var i = 0; i < arr.length; i++) {

            if (!isNaN(arr[i].TaxableAmount())) {
                sum += parseFloat(arr[i].TaxableAmount()); 
            }  
        }
        sum = parseFloat(sum).toFixed(2);
        ko.mapping.fromJS(sum, {}, self.ReceiptVM().ChallanAmount); 
        var amount = UtilityJS.INRInWords(self.ReceiptVM().ChallanAmount());
        self.ReceiptVM().AmountInWords(amount);
        return sum;
    }, this);

    //self.TotalAmountInWords = ko.pureComputed(function () {
    //    if (self.ReceiptVM().ChallanAmount() == "" || self.ReceiptVM().ChallanAmount() == undefined || self.ReceiptVM().ChallanAmount() == null) {
    //        return "";
    //    }
    //    else {
    //        return UtilityJS.INRInWords(self.ReceiptVM().ChallanAmount()) + " Only";
    //    }
    //});

    self.IndianFormatAmount = ko.pureComputed(function () {
        if (self.ReceiptVM().ChallanAmount() == "" || self.ReceiptVM().ChallanAmount() == undefined || self.ReceiptVM().ChallanAmount() == null) {
            return "";
        }
        else {
            return UtilityJS.VedicNumberFormat(Math.trunc(self.ReceiptVM().ChallanAmount()));
        }
    });

    self.SaveReceiptDetail = function () {
        if ($("#ReceiptForm").validationEngine('validate', { validateNonVisibleFields: false })) {
            if (self.ReceiptVM().ClearanceDate() < self.ReceiptVM().DepositeDate()) {
                Common.DisplaySuccess('Cheque Clearance Date must be greater or equal to the Deposit Date ');
            }
            else if (self.ReceiptVM().VoucherDate() < self.ReceiptVM().ClearanceDate()) {
                Common.DisplaySuccess('Receipt Date must be greater or equal to the Cheque Clearance Date ');
            }
            else {       
                var url = '/Receipt/SaveReceiptIncomeInfo';
                if (self.ReceiptVM().ReceiptTransactionList().length == 0) {
                    ko.utils.arrayForEach(self.TransactionList(), function (item) {
                        self.ReceiptVM().ReceiptTransactionList().push(item);
                    });
                }

                var dataToPost = ko.toJSON(self.ReceiptVM());
                Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveReceiptSuccessResponse);
            }
        }
        else {
            $("#ReceiptForm").validationEngine();
        } 
    };

    self.SaveReceiptSuccessResponse = function (response) {  
        var message = 'Receipt created successfully of Challan No: ' + response.ChallanId;
        alertify.alert("RECEIPT INFO", message, function () { window.location.reload(true); });    
        //setTimeout(function () {
        //    window.location.href = "/Receipt/Index";
        //}, 1000);
    };

};
