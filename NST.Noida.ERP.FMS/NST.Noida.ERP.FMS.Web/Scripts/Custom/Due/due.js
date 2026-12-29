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
    //self.DepositorName = ko.observable();
    self.RecieptType = ko.observable();
    self.Sector = ko.observable();
    self.Block = ko.observable();
    self.PlotNo = ko.observable();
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

    self.ScheduleID = ko.observable();
    self.ScheduleIDRange = ko.observable();
}

var receiptVM = function () {
    var self = this;

    self.EnableDisable = ko.observable(false);
    self.RegistrationId = ko.observableArray();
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

    //Account Catgory Drop Down
    Common.Ajax('GET', '/Receipt/GetReceiptDetails', {}, 'json', AccountCategoryVMSuccessHandler);
    function AccountCategoryVMSuccessHandler(response) {
        ko.mapping.fromJS(response.BankNameListVM, {}, self.AccountCategoryDropDown);
        ko.mapping.fromJS(response.PaymentSourceListVM, {}, self.PaymentSourceCombo);
        ko.mapping.fromJS(response.DepartmentListVM, {}, self.DepartmentSourceCombo);
        //ko.mapping.fromJS(response.DepositorListVM, {}, self.DepositorSourceCombo);
        ko.mapping.fromJS(response.SectorListVM, {}, self.SectorCombo);
        ko.mapping.fromJS(response.BlockListVM, {}, self.BlockCombo);
        self.BankBranchMaster = response.BankBranchNameListVM;
    }

    self.clearData = function () {
        self.AccountChartData().DepartmentId('');
        self.AccountChartData().PlotNo('');
        self.AccountChartData().Sector('');
        self.AccountChartData().Block('');
        self.AccountChartData().ApplicantName('');
        self.AccountChartData().PaymentReceivedViaTypeId('');
        self.AccountChartData().BankId('');
        self.AccountChartData().BankCodeId('');
        self.HeadDetailVMs.removeAll();
        self.HeadDetailVMs([new HeadDetails(null)]);
        $("#PartyNameList").data("kendoComboBox").value("");
        $("#PartyNameList").data("kendoComboBox").enable(true);
    }
    self.AccountChartData().RegistrationId.subscribe(function (item) {
        if (!isNaN(item) && item != undefined && item != "") {
            Common.Ajax('GET', '/Receipt/GetDuesByRegistrationId', { ReferenceNumber: item }, 'json', registrationIdGetSuccessHandler);
            function registrationIdGetSuccessHandler(response) {
                if (response.RegistrationId != null)
                {
                    ko.mapping.fromJS(response, {}, self.AccountChartData);
                    self.HeadDetailsGridVM = ko.observableArray([]);
                    if (response.HeadDetailVMs.length > 0) {
                        ko.mapping.fromJS(response, {
                            HeadDetailVMs: HeadDetailMapping
                        }, self);

                        $("#PartyNameList").data("kendoComboBox").value(response.PartyId);
                        $("#PartyNameList").data("kendoComboBox").enable(false);

                        ko.mapping.fromJS(response.HeadDetailVMs, {}, self.HeadDetailsGridVM);

                        $.each(viewModel.HeadDetailsGridVM(), function (index, val) {
                            viewModel.HeadDetailVMs()[index].DepositHeadId(val.DepositHeadId().toString());
                        });
                    }
                    else {
                        self.HeadDetailVMs([new HeadDetails(null)]);
                    }
                }

                if (response.RegistrationId != null) {
                    self.EnableDisable(true);
                }
                else {
                    self.EnableDisable(false);
                    self.clearData();
                }
            }
        }
        else {
            /// Clear Data
            self.clearData();


        }
        self.AccountChartData().SourceTypeId(2);
    });

    //self.AccountChartData().RegistrationId.subscribe(function (item) {

    //    if (item != "" && item != null && !isNaN(item)) {
    //        self.RegistrationId(item);
    //        Common.Ajax('GET', '/Receipt/GetDuesByRegistrationId', { ReferenceNumber: item }, 'json', ReceiptPropertySuccessHandler);
    //    }
    //    else {
    //        Common.Ajax('GET', '/Receipt/GetReceiptDetails', {}, 'json', AccountCategoryVMSuccessHandler);
    //        self.AccountChartData().SourceTypeId(2);
    //    }
    //});

    //function ReceiptPropertySuccessHandler(response) {
    //    if (response != null)
    //    {
    //        ko.mapping.fromJS(response, {}, viewModel.AccountChartData);
    //        // ko.mapping.fromJS(response.HeadDetailVMs, {}, viewModel.HeadDetailVMs);
    //        if (response.HeadDetailVMs.length > 0) {
    //            ko.mapping.fromJS(response, {
    //                HeadDetailVMs: HeadDetailMapping
    //            }, self);
    //            self.HeadDetailsGridVM = ko.observableArray([]);

    //            ko.mapping.fromJS(response.HeadDetailVMs, {}, self.HeadDetailsGridVM);

    //            $.each(viewModel.HeadDetailsGridVM(), function (index, val) {
    //                viewModel.HeadDetailVMs()[index].DepositHeadId(val.DepositHeadId().toString());
    //            });
    //        }
    //        else {
    //            self.HeadDetailVMs([new HeadDetails(null)]);
    //            self.AccountChartData().SourceTypeId(2);
    //        }
    //    }
    //    else {
    //        self.AccountChartData().SourceTypeId(2);
    //    }


    //    //self.AccountChartData().RegistrationId(viewModel.AccountChartData().RegistrationId());
    //    //viewModel.AccountChartData().DepartmentId(parseInt(viewModel.AccountChartData().DepartmentId()));
    //    //viewModel.AccountChartData().DepartmentId(93);
    //    //viewModel.AccountChartData().PartyId(11031); 
    //}

    Common.Ajax('GET', '/Receipt/GetAccHeadDetail', {}, 'json', CategoryDetailVMSuccessHandler);
    function CategoryDetailVMSuccessHandler(response) {
        self.CategorySources(response.CategoryHead);
        self.HeadSources(response.DepositHead);
        self.SubHeadSources(response.SubDepositHead);

        if (response.DepositHead != null) {
            ko.mapping.fromJS(response, {
                HeadDetailVMs: HeadDetailMapping
            }, self);
            // Common.DisplaySuccess("Data loaded Successfully!");
        }
        else {
            self.HeadDetailVMs([new receiptVM()]);
            // Common.DisplaySuccess("No record found!");
        }

    }

    self.addHeadDetail = function () {
        self.HeadDetailVMs.push(new HeadDetails());
    };

    self.removeHeadDetail = function () {
        self.HeadDetailVMs.remove(this);
    };

    self.isaddHeadDetail = function (index) {
        //if (self.HeadDetailVMs().length >= self.HeadSources().length)
        //    return false;
        if (self.HeadDetailVMs().length == 1 || self.HeadDetailVMs().length == (index + 1))
            return true;
        return false;
    }

    self.isremoveHeadDetail = function (index) {
        if (self.HeadDetailVMs().length == 1)
            return false;
        return true;
    }

    self.DebitOnBlurEvent = function (obj, event) {
        var debit = obj.CGSTPayableAmount();
        var credit = obj.SGSTPayableAmount();
        if (isNaN(debit)) {
            obj.CGSTPayableAmount('');
            return;
        }

        if (credit != undefined) {
            if (credit.length > 0) {
                obj.SGSTPayableAmount('');
            }
        }
    }

    self.CreditOnBlurEvent = function (obj, event) {
        var debit = obj.CGSTPayableAmount();
        var credit = obj.SGSTPayableAmount();
        if (isNaN(credit)) {
            obj.SGSTPayableAmount('');
            return;
        }

        if (debit != undefined) {
            if (debit.length > 0) {
                obj.CGSTPayableAmount('');
            }
        }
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
        window.location.href = "/Receipt/Due";
    }


    // Autofunction
    //self.Autofunction = function()
    //{
    //    Common.Ajax('GET', '/Receipt/Autofunction', {}, 'json', successAutofunctionHandler);
    //}
    //function successAutofunctionHandler(response) {
    //    //if (response.RegistrationId != null) {
    //        ko.mapping.fromJS(response, {}, self.AccountChartData);
    //        self.HeadDetailsGridVM = ko.observableArray([]);
    //        if (response.HeadDetailVMs.length > 0) {
    //            ko.mapping.fromJS(response, {
    //                HeadDetailVMs: HeadDetailMapping
    //            }, self);

    //            $("#PartyNameList").data("kendoComboBox").value(response.PartyId);
    //            $("#PartyNameList").data("kendoComboBox").enable(false);

    //            ko.mapping.fromJS(response.HeadDetailVMs, {}, self.HeadDetailsGridVM);

    //            $.each(viewModel.HeadDetailsGridVM(), function (index, val) {
    //                viewModel.HeadDetailVMs()[index].DepositHeadId(val.DepositHeadId().toString());
    //            });
    //        }
    //        else {
    //            self.HeadDetailVMs([new HeadDetails(null)]);
    //        }
    //    //}

    //    if (response.RegistrationId != null) {
    //        self.EnableDisable(true);
    //    }
    //    else {
    //        self.EnableDisable(false);
    //        self.clearData();
    //    }
    //}
     // Autofunction



    //Save Chart of Account Data
    self.SaveData = function () {
        //if (self.AccountChartData().ClearanceDate() < self.AccountChartData().DepositeDate()) {
        //    Common.DisplaySuccess('Cheque Clearance Date must be greater or equal to the Deposite Date ');
        //}
        //else if (self.AccountChartData().VoucherDate() < self.AccountChartData().ClearanceDate()) {
        //    Common.DisplaySuccess('Receipt date Date must be greater or equal to the Cheque Clearance Date ');
        //}
        //else
        {
            if ($("#ReceiptForm").validationEngine('validate', { validateNonVisibleFields: false })) {
                var url = '/Receipt/SaveDueData';
                var debit = parseFloat(0);
                var credit = parseFloat(0);

                if (self.HeadDetailVMs().length > 0) {
                    var totalDebit = 0;
                    var totalCredit = 0;
                    var rows = 1;
                    $.each(self.HeadDetailVMs(), function (index, item) {

                        var debit = 0;
                        var credit = 0;
                        if (isNaN(item.CGSTPayableAmount()) || item.CGSTPayableAmount() == '' || item.CGSTPayableAmount() == null) {
                            debit = 0;
                        }
                        else {
                            debit = parseFloat(item.CGSTPayableAmount());
                        }

                        if (isNaN(item.SGSTPayableAmount()) || item.SGSTPayableAmount() == '' || item.SGSTPayableAmount() == null) {
                            credit = 0;
                        }
                        else {
                            credit = parseFloat(item.SGSTPayableAmount());
                        }

                        //totalDebit = totalDebit + parseFloat(item.CGSTPayableAmount());
                        //totalCredit = totalCredit + parseFloat(item.SGSTPayableAmount());

                        if (credit == 0 && debit == 0) {
                            var i = index + 1;

                            Common.DisplayError("At row " + i + ", either debit or credit should be greater then zero.");
                            rows = 0;
                            return false;
                        }
                    });
                }
                if (rows == 0) { return; }
                if (self.AccountChartData().HeadDetailVMs().length == 0) {
                    ko.utils.arrayForEach(self.HeadDetailVMs(), function (item) {
                        self.AccountChartData().HeadDetailVMs().push(item);
                        totalDebit = totalDebit + parseFloat(item.CGSTPayableAmount());
                        totalCredit = totalCredit + parseFloat(item.SGSTPayableAmount());
                    });
                }

                if (totalDebit != totalCredit) {
                    Common.DisplaySuccess('Debit and Credit did not match.');
                }
                else {
                    var dataToPost = ko.toJSON(self.AccountChartData());
                    Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', successAccountSaveHandler);
                }
            }
            else {
                $("#AccountChart").validationEngine({});
            }
        }
    }


    function successAccountSaveHandler(response) {
        ko.mapping.fromJS(response, {}, self.AccountChartData());
        self.HeadDetailVMs([new HeadDetails(null)]);
        Common.DisplaySuccess('Due Generated Successfully.');
        setTimeout(function () {
            window.location.href = "/Receipt/SearchDue";
        }, 1000);
    }

    self.AccountChartData().ChallanNo.subscribe(function (item) {
        if (item != undefined && item != "") {
            Common.Ajax('GET', '/Receipt/GetPropertyDetail', { id: item }, 'json', registrationIdGetSuccessHandler);
            function registrationIdGetSuccessHandler(response) {
                ko.mapping.fromJS(response, {}, self.AccountChartData);

                if (response.HeadDetailVMs.length > 0) {
                    ko.mapping.fromJS(response, {
                        HeadDetailVMs: HeadDetailMapping
                    }, self);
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
                    Common.DisplayError('Bank with given Code does not exist.');
                }
            }
        }
    });


    self.selectSubHead = function (obj, event) {
        obj.PrimaryHeadId.subscribe(function (item) {
            var count = 0;
            $.each(self.HeadDetailVMs(), function (index, val) {
                var Codeval = 0;
                if (isNaN(val.PrimaryHeadId))
                    Codeval = val.PrimaryHeadId();
                else
                    Codeval = val.PrimaryHeadId;
                if (parseInt(Codeval) == parseInt(item)) {
                    ++count;
                }
                if (count > 1) {
                    Common.DisplayError('Duplicate Account Code cannot be selected.');
                    obj.PrimaryHeadId('');
                    self.HeadDetailVMs.remove(val);
                    return false;
                }
            });

            if (item != undefined && item != "") {
                obj.PrimaryHeadId(item);
            }
            else {
                obj.PrimaryHeadId('');
            }
        });
    }

}


var HeadDetails = function (data) {
    var self = this;
    self.CGSTPayableAmount = ko.observable(0);
    self.SGSTPayableAmount = ko.observable(0);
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
    self.SubHeadSourcesSel = ko.observableArray();
    self.PrimarySourcesSel = ko.observableArray();
    self.CGSTPayableTax = ko.observable(9);
    self.SGSTPayableTax = ko.observable(9);
    if (data != null)
        ko.mapping.fromJS(data, {}, self);

    self.DepositHeadId.subscribe(function (newValue) {
        Common.Ajax('GET', '/Receipt/GetPrimaryHeadDetail', { Id: newValue }, 'json', SubHeadSuccess1Handler);
        function SubHeadSuccess1Handler(response) {
            ko.mapping.fromJS(response.SubDepositHead, {}, self.PrimarySourcesSel);
            if (viewModel.HeadDetailsGridVM != undefined && viewModel.HeadDetailsGridVM != null) {

                $.each(viewModel.HeadDetailsGridVM(), function (index, val) {
                    viewModel.HeadDetailVMs()[index].PrimaryHeadId(val.PrimaryHeadId().toString());
                });
            }
        }
    }, this);
    self.PrimaryHeadId.subscribe(function (newValue) {
        if (newValue != undefined && newValue != "") {
            Common.Ajax('GET', '/Receipt/GetAccSubHeadDetail', { Id: newValue }, 'json', SubHeadSuccess2Handler);
            function SubHeadSuccess2Handler(response) {
                ko.mapping.fromJS(response.SubDepositHead, {}, self.SubHeadSourcesSel);
                if (viewModel.HeadDetailsGridVM != undefined && viewModel.HeadDetailsGridVM != null) {
                    $.each(viewModel.HeadDetailsGridVM(), function (index, val) {
                        viewModel.HeadDetailVMs()[index].SubDepositHeadId(val.SubDepositHeadId().toString());
                    });
                }
            }

            if (viewModel.EnableDisable() == false) {
                var count = 0;
                $.each(viewModel.HeadDetailVMs(), function (index, val) {
                    var Codeval = 0;
                    if (isNaN(val.PrimaryHeadId))
                        Codeval = val.PrimaryHeadId();
                    else
                        Codeval = val.PrimaryHeadId;
                    if (parseInt(Codeval) == parseInt(newValue)) {
                        ++count;
                    }
                    if (count > 1) {
                        Common.DisplayError('Duplicate Account Code cannot be selected.');
                        self.PrimaryHeadId('');
                        viewModel.HeadDetailVMs.remove(val);
                        return false;
                    }
                });
            }

            //if (item != undefined && item != "") {
            //    obj.PrimaryHeadId(newValue);
            //}
            //else {
            //    obj.PrimaryHeadId('');
            //}
        }
    }, this);

}
var HeadDetailMapping = {
    create: function (options) {
        return new HeadDetails(options.data);
    }
};

