var JournalVoucherMaster = function (data) {
    var self = this;
    self.VoucherCode = ko.observable();
    self.VoucherNumber = ko.observable();
    self.VoucherDate = ko.observable();
    self.Description = ko.observable();
    self.IsActive = ko.observable(true);
    self.ModeOfPaymentCode = ko.observable();
    self.ModeOfPaymentDetail = ko.observable();
    self.BankCode = ko.observable();
    self.BranchCode = ko.observable();
    self.BankName = ko.observable();
    self.BranchName = ko.observable();
    self.ModeOfPayment = ko.observable();
    self.ReferenceVoucherCode = ko.observable();

    self.IsApproved = ko.observable();
    self.ApprovedBy = ko.observable();
    self.Remarks = ko.observable();
    self.EntryType = ko.observable();
    self.TypeEntry = ko.observable();
    self.CreatedOn = ko.observable();
    self.VendorCode = ko.observable();
    self.VendorName = ko.observable();

    self.Status = ko.observable();  // New Entry=0 or null, ReEntry=1,Adjust Entry =2
    if (data != null)
        ko.mapping.fromJS(data, {}, self);
}
var JournalVoucherDetails = function (data) {
    var self = this;
    self.ID = ko.observable();
    self.VoucherCode = ko.observable();

    self.AccountCategoryCode = ko.observable();
    self.AccountCategoryName = ko.observable();

    self.AccountHeadCode = ko.observable();
    self.AccountCode = ko.observable();
    self.Debit = ko.observable();
    self.Credit = ko.observable();
    self.Descirption = ko.observable();
    self.IsActive = ko.observable(true);
    self.AccountHeadName = ko.observable();
    self.AccountName = ko.observable();
    self.IsDeleted = ko.observable(false);
    self.Is_Visible = ko.observable(true);
    self.CanBeDeleted = ko.observable(true);
    self.CreatedOn = ko.observable();
    self.COALedgerDetailVM = ko.observableArray([]);  // code

    if (data != null)
        ko.mapping.fromJS(data, {}, self);
}

var JournalVoucherDetailsMapping = {
    create: function (options) {
        return new JournalVoucherDetails(options.data);
    }
};

var JournalVoucherMasterMapping = {
    create: function (options) {
        return new JournalVoucherMaster(options.data);
    }
};

var JournalVoucher = function (data) {
    var self = this;
    self.IsVisiblePaymentMode = ko.observable(false);
    self.IsVisibleBankBranch = ko.observable(false);
    self.EntryType = ko.observable();
    self.ReEntryType = ko.observable();
    self.IsView = ko.observable(false);
    self.EntryType = ko.observable();  // N-New,R-Reverse,A- Adjustment, V-View, N- New

    self.JournalVoucherMasterVM = ko.observable(new JournalVoucherMaster());
    self.RemovedJournalVoucherDetailsVM = ko.observableArray([]);
    self.JournalVoucherDetailsVM = ko.observableArray([]);
    self.JournalVoucherDetailsVM.push(new JournalVoucherDetails());
    self.JournalVoucherDetailsOriginalVM = ko.observableArray([]);


    self.AccountHeadDropDown = ko.observableArray([]);
    self.AccountCategoryDropDown = ko.observableArray([]);
    self.VoucherNumCombo = ko.observableArray([]);

    self.CountDeletedOrAdded = ko.observable(0);

    self.BankDropDown = ko.observableArray([]);
    self.BankBranchDropDown = ko.observableArray([]);
    self.BankBranchDropDownAll = ko.observableArray([]);
    self.partyDropdown = ko.observableArray([]);

    if (data != null)
        ko.mapping.fromJS(data, {
            JournalVoucherDetailsVM: JournalVoucherDetailsMapping,
            JournalVoucherMasterVM: JournalVoucherMasterMapping
        }, self);


    self.InitializeBasicInfo = function (vouchercode) {
        if (vouchercode > 0) {

        }
        else {

        }
        self.BindPartyDropDownList();
        self.BindAccountDropDownList();
        //self.GetAllJournalVoucherData(vouchercode);
    }

    self.BindPartyDropDownList = function () {
        jQuery("#PartyNameList").kendoComboBox({
            //"select": onSelect,
            //"dataBound": onDataBound,
            //"filtering": OnFiltering,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Receipt/GetReceiptPartyDetails" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "PartyName",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            //"virtual": { "valueMapper": valueMapper, "itemHeight": 26 },
            //"template": "<label>#= PartyName #  [#=PartyCode#]</label>",
            "dataValueField": "PartyId",
            "placeholder": "Select Party"
        });
    }

    self.BindAccountDropDownList = function () {
        Common.Ajax('GET', '/ChartOfAccount/GetAccountCategoryDropDown', {}, 'json', DepartmentGetSuccessHandler);
        function DepartmentGetSuccessHandler(response) {
            //ko.mapping.fromJS(response, {}, self.AccountCategoryDropDown);
            $.each(response, function (index, val) {
                if (val.AccountCategoryId != 3) {
                    self.AccountCategoryDropDown.push({
                        AccountCategoryId: val.AccountCategoryId,
                        AccountCategoryDescription: val.AccountCategoryDescription,
                        LedgerCode: val.LedgerCode
                    })
                }
            });
        }
    }


    self.addNewJournal = function () {
        self.JournalVoucherDetailsVM.unshift(new JournalVoucherDetails());
        self.CountDeletedOrAdded(parseInt(self.CountDeletedOrAdded()) + 1);
    }

    self.SelectedRadionButton = ko.observable();

    self.JournalVoucherMasterVM().VendorCode.subscribe(function (data) {
        if (data == undefined || data == null || data == "") {
            jv.JournalVoucherMasterVM().ModeOfPaymentCode('');
        }
    })

    self.ReEntryType.subscribe(function (data) {

        self.JournalVoucherDetailsVM.removeAll();
        var unmapped = ko.mapping.toJS(self.JournalVoucherDetailsOriginalVM);// unmapped object form old array 
        var JVOld = ko.mapping.fromJS(unmapped);
        self.JournalVoucherDetailsVM.push.apply(self.JournalVoucherDetailsVM, JVOld());

        if (data == 2) {
            self.SelectedRadionButton(2);
            self.IsView(true); self.EntryType('A');
            $.each(self.JournalVoucherDetailsVM(), function (index, val) {
                self.JournalVoucherDetailsVM()[index].Descirption('');
                self.JournalVoucherDetailsVM()[index].ID(0);
                self.JournalVoucherDetailsVM()[index].VoucherCode(0);
                self.JournalVoucherDetailsVM()[index].CreatedBy('');
                self.JournalVoucherDetailsVM()[index].CreatedOn('');
                self.JournalVoucherDetailsVM()[index].Descirption('Adjust Entry for Voucher Number :' + self.JournalVoucherMasterVM().VoucherNumber());
            });

            self.JournalVoucherMasterVM().VoucherDate(new Date());
            self.JournalVoucherMasterVM().CreatedOn(new Date());
            self.JournalVoucherMasterVM().Description("Adjustment Entry for voucher Number :" + self.JournalVoucherMasterVM().VoucherNumber());
            self.JournalVoucherMasterVM().ReferenceVoucherCode(self.JournalVoucherMasterVM().VoucherCode());
            self.JournalVoucherMasterVM().VoucherCode(0);
            self.JournalVoucherMasterVM().Status(data);
        }
        else if (data == 1) {
            self.SelectedRadionButton(1);
            self.IsView(true); self.EntryType('R');

            var swap = 0;
            $.each(self.JournalVoucherDetailsVM(), function (index, val) {
                credit = 0;
                self.JournalVoucherDetailsVM()[index].Descirption('');
                self.JournalVoucherDetailsVM()[index].ID(0);
                self.JournalVoucherDetailsVM()[index].VoucherCode(0);
                swap = val.Credit();
                self.JournalVoucherDetailsVM()[index].Credit(val.Debit());
                self.JournalVoucherDetailsVM()[index].Debit(swap);
                self.JournalVoucherDetailsVM()[index].CreatedBy('');
                self.JournalVoucherDetailsVM()[index].CreatedOn('');
                self.JournalVoucherDetailsVM()[index].Descirption('Reverse Entry for Voucher Number :' + self.JournalVoucherMasterVM().VoucherNumber());
            });

            self.JournalVoucherMasterVM().VoucherDate(new Date());
            self.JournalVoucherMasterVM().CreatedOn(new Date());
            self.JournalVoucherMasterVM().Description("Reverse Entry for voucher Number :" + self.JournalVoucherMasterVM().VoucherNumber());
            self.JournalVoucherMasterVM().ReferenceVoucherCode(self.JournalVoucherMasterVM().VoucherCode());
            self.JournalVoucherMasterVM().VoucherCode(0);
            self.JournalVoucherMasterVM().Status(data);
        }

    })

    self.ReEntryTypeSave = function () {
        if (self.SelectedRadionButton() == null || self.SelectedRadionButton == undefined || self.SelectedRadionButton == '') {
            Common.DisplayError('Select Reverse or Adjust Entry.');
            return;
        }

        if (self.JournalVoucherMasterVM().VoucherCode() == '0') {

            self.Post();
        }
    }
    self.modeofpaymentDropdown = ko.observableArray([]);



    

    self.selectHead = function (obj, event) {
        obj.AccountCategoryCode.subscribe(function (item) {
            if (item != "" && item != null && item != undefined) {
                Common.Ajax('GET', '/Payment/GetAccountSubHead', { ServiceCode: obj.AccountCategoryCode() }
                    , 'json', AccountChartSuccessHandler);
            }
        });
        function AccountChartSuccessHandler(response) {
            ko.mapping.fromJS(response, {}, self.AccountHeadDropDown);
            ko.mapping.fromJS(response, {}, obj.COALedgerDetailVM);

        }
    }

    self.GetAllJournalVoucherData = function (VoucherID) {
        Common.Ajax('GET', '/Payment/GetJournalVoucher', { VoucherCode: VoucherID }, 'json', JournalVoucherGetSuccessHandler);
        function JournalVoucherGetSuccessHandler(response) {
            if (response.JournalVoucherMasterVM != null) {

                ko.mapping.fromJS(response.BankNameListVM, {}, self.BankDropDown);
                ko.mapping.fromJS(response.BankBranchVM, {}, self.BankBranchDropDownAll);
                ko.mapping.fromJS(response.ModeOfPaymentVM, {}, self.modeofpaymentDropdown);
                //ko.mapping.fromJS(response.PartyMasterVM, {}, self.partyDropdown);

                ko.mapping.fromJS(response, {
                    JournalVoucherDetailsVM: JournalVoucherDetailsMapping,
                    JournalVoucherMasterVM: JournalVoucherMasterMapping
                }, self);
                $("#PartyNameList").data("kendoComboBox").value(response.JournalVoucherMasterVM.VendorCode);

                $.each($("#PartyNameList").data("kendoComboBox").dataSource._data, function (index, val) {
                    if (val.PartyId == response.JournalVoucherMasterVM.VendorCode) {
                        var partyName = val.PartyName;
                        self.JournalVoucherMasterVM().VendorName(partyName);
                    }
                });

                var unmapped = ko.mapping.toJS(self.JournalVoucherDetailsVM);// unmapped object form old array 
                var JVOld = ko.mapping.fromJS(unmapped);
                self.JournalVoucherDetailsOriginalVM.push.apply(self.JournalVoucherDetailsOriginalVM, JVOld());

                //if (self.EntryType() !== 'R' || self.EntryType() !== 'A')
                if (self.EntryType() == 'R' || self.EntryType() == 'A')
                    self.ReEntryType("1");

            }
            else {

                ko.mapping.fromJS(response.BankNameListVM, {}, self.BankDropDown);
                ko.mapping.fromJS(response.BankBranchVM, {}, self.BankBranchDropDownAll);
                ko.mapping.fromJS(response.ModeOfPaymentVM, {}, self.modeofpaymentDropdown);
                //ko.mapping.fromJS(response.PartyMasterVM, {}, self.partyDropdown);

                self.JournalVoucherMasterVM().VoucherDate('');
                self.JournalVoucherDetailsVM.removeAll();
                self.JournalVoucherDetailsVM.push(new JournalVoucherDetails());
            }
            self.JournalVoucherMasterVM().EntryType(jv.EntryType());
        }
    }

    self.DebitOnBlurEvent = function (obj, event) {
        var debit = obj.Debit(); var credit = obj.Credit();
        if (isNaN(debit)) {
            obj.Debit('');
            return;
        }
        if (credit != undefined) {
            if (credit.length > 0) {
                obj.Credit('');
            }
        }
    }

    self.CreditOnBlurEvent = function (obj, event) {
        var debit = obj.Debit(); var credit = obj.Credit();
        if (isNaN(credit)) {
            obj.Credit('');
            return;
        }
        if (credit.length > 0) {
            obj.Debit('');
        }
    }

    self.Save = function () {
        if (self.JournalVoucherMasterVM() != null) {
            var VoucherID = self.JournalVoucherMasterVM().VoucherCode();
            Common.Ajax('GET', '/Payment/ReverseEntryVoucher', { VoucherCode: VoucherID }, 'json', successAccountSaveHandler);
        }
    }
    self.Post = function () {
        if ($("#JournalVoucher").validationEngine('validate', { validateNonVisibleFields: false })) {
            if (self.JournalVoucherDetailsVM().length > 0) {
                self.JournalVoucherDetailsVM.push.apply(self.JournalVoucherDetailsVM, self.RemovedJournalVoucherDetailsVM());
                var url = '/Payment/CreateJournalVoucher';
                if (self.JournalVoucherMasterVM().VoucherCode() != undefined && self.JournalVoucherMasterVM().VoucherCode() != null && self.JournalVoucherMasterVM().VoucherCode() != "") {
                    self.JournalVoucherMasterVM().VoucherDate(new Date(parseInt(self.JournalVoucherMasterVM().VoucherDate().replace(/(^.*\()|([+-].*$)/g, ''))));
                }
                var totalDebit = 0;
                var totalCredit = 0; var rows = 1;
                $.each(self.JournalVoucherDetailsVM(), function (index, val) {
                    if (val.AccountCode() == null || val.AccountCode() == 0 || val.AccountCode() == '' || val.AccountCode() == undefined) {
                        self.JournalVoucherDetailsVM.remove(val);
                    }
                    else {
                        if (val.IsActive() == true) {
                            var debit = 0;
                            var credit = 0;
                            if (isNaN(val.Debit()) || val.Debit() == '' || val.Debit() == null) {
                                debit = 0;
                            }
                            else {
                                debit = val.Debit();
                            }

                            if (isNaN(val.Credit()) || val.Credit() == '' || val.Credit() == null) {
                                credit = 0;
                            }
                            else {
                                credit = val.Credit();
                            }

                            totalDebit = parseFloat(totalDebit) + parseFloat(debit);
                            totalCredit = parseFloat(totalCredit) + parseFloat(credit);

                            if (credit == 0 && debit == 0) {
                                var i = index + 1;

                                Common.DisplayError("At row " + i + ", either debit or credit should be greater then zero.");
                                rows = 0;
                                return false;
                            }
                        }



                    }


                });
                if (rows == 0) { return; }
                if (totalDebit != totalCredit || totalDebit == 0 || totalCredit == 0) {
                    Common.DisplayError("Debit and Credit should be equal.");
                    return;
                }
                else {
                    $.each(self.JournalVoucherDetailsVM(), function (index, val) {
                        val.COALedgerDetailVM.removeAll();
                    });

                    self.JournalVoucherMasterVM().IsApproved(parseInt(sent_for_approval));
                    self.JournalVoucherMasterVM().TypeEntry(jv.JournalVoucherMasterVM().EntryType());

                    var dataToPost = ko.toJSON({
                        JournalVoucherDetailsVM: self.JournalVoucherDetailsVM,
                        JournalVoucherMasterVM: self.JournalVoucherMasterVM
                    });

                    Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', successAccountSaveHandler);
                }
            }
            else
                Common.DisplayError("Add an Account Head First.");
        }
        else {
            $("#JournalVoucher").validationEngine({});
        }
    }
    self.Reset = function () {
        self.JournalVoucherMaster().VoucherNumber('');
        self.JournalVoucherMaster().VoucherDate(new Date());
    }
    function successAccountSaveHandler(response) {
        ko.mapping.fromJS(response.JournalVoucherNumbers, {}, self.VoucherNumCombo);
        if (response.JournalVoucherMasterVM != null) {
            var jvNumber = response.JournalVoucherMasterVM.VoucherNumber;
            window.location.hash = true + "$" + jvNumber;
            window.location.href = "/Payment/ManageJournalVoucher" + window.location.hash;
        }
        else {
            jv.JournalVoucherMasterVM().VoucherNumber(jv.JournalVoucherMasterVM().VoucherCode());
            self.JournalVoucherDetailsVM.removeAll();
            self.JournalVoucherDetailsVM.push(new JournalVoucherDetails());
        }
    }



    self.Approved = function () {
        $('#SetRemarkPopUp').modal('show');
        self.JournalVoucherMasterVM().IsApproved(parseInt(approved));
        self.JournalVoucherMasterVM().EntryType(self.EntryType());
        self.JournalVoucherMasterVM().ApprovedBy(parseInt(UserId));
    }

    self.Rejected = function () {
        $('#SetRemarkPopUp').modal('show');
        self.JournalVoucherMasterVM().IsApproved(parseInt(rejected));
        self.JournalVoucherMasterVM().ApprovedBy(parseInt(UserId));

    }

    self.ApprovalRejeciton = function () {
        if ($("#JournalVoucher").validationEngine('validate', { validateNonVisibleFields: false })) {
            var url = '/Payment/CreateJournalVoucher';
            self.JournalVoucherMasterVM().Remarks($("#txtRemark").val().toString());

            self.journalVoucherPost = ko.observableArray([]);
            $.each(self.JournalVoucherDetailsVM(), function (index, val) {
                self.journalVoucherPost.push({
                    VoucherCode: val.VoucherCode(),
                    ID: val.VoucherCode(),
                    AccountCategoryCode: val.AccountCategoryCode(),
                    AccountCategoryName: val.AccountCategoryName(),
                    AccountHeadCode: val.AccountHeadCode(),
                    AccountCode: val.AccountCode(),
                    Debit: val.Debit(),
                    Credit: val.Credit(),
                    Descirption: val.Descirption(),
                    IsActive: val.IsActive(),
                    AccountHeadName: val.AccountHeadName(),
                    AccountName: val.AccountName(),
                    IsDeleted: val.IsDeleted(),
                    Is_Visible: val.Is_Visible(),
                    CreatedOn: new Date(parseInt(val.CreatedOn().replace(/(^.*\()|([+-].*$)/g, '')))
                })
            })

            self.JournalVoucherMasterVM().IsActive(true);

            self.JournalVoucherMasterVM().CreatedOn(new Date(parseInt(self.JournalVoucherMasterVM().CreatedOn().replace(/(^.*\()|([+-].*$)/g, ''))));
            self.JournalVoucherMasterVM().VoucherDate(new Date(parseInt(self.JournalVoucherMasterVM().VoucherDate().replace(/(^.*\()|([+-].*$)/g, ''))));

            var dataToPost = ko.toJSON({
                journalVoucher: {
                    JournalVoucherMasterVM: self.JournalVoucherMasterVM,
                    JournalVoucherDetailsVM: self.journalVoucherPost
                }
            });

            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', successApproveRejectSaveHandler);

            var ApprovedReject = self.JournalVoucherMasterVM().IsApproved();
            function successApproveRejectSaveHandler(response) {
                if (response.JournalVoucherMasterVM != null) {
                    // $("#journalVoucherGrid").data("kendoGrid").dataSource.read();
                    window.location.hash = true + "$" + response.JournalVoucherMasterVM.VoucherNumber + "$" + ApprovedReject;
                    window.location.href = "/Payment/ManageJournalVoucher" + window.location.hash;
                }
                else
                    Common.DisplayError('Error Occured. Please Contact Admin.');
            }
        }
        else {
            $("#JournalVoucher").validationEngine({});
        }
    }


    self.Edit = function (jv) {

        jv.Is_Visible(true);

    }

    self.Cancel = function (jv) {
        jv.Is_Visible(false);
    }

    self.Delete = function (data) {
        data.IsActive(false);
        self.RemovedJournalVoucherDetailsVM.push(data);
        self.JournalVoucherDetailsVM.remove(data);
        self.CountDeletedOrAdded(parseInt(self.CountDeletedOrAdded()) - 1);
    }

    self.CancelData = function (data) {
        window.location.href = "/Payment/ManageJournalVoucher";
    }




    self.JournalVoucherMasterVM().ModeOfPaymentCode.subscribe(function (item) {
        self.JournalVoucherMasterVM().ModeOfPaymentDetail('');
        if (item != undefined && item != "") {
            if (item == 68) {
                self.IsVisibleBankBranch(false);
                Common.Ajax('GET', '/Payment/GetMOPCategoryAndHeadId', {}, 'json', IdGetSuccessHandler);
                function IdGetSuccessHandler(response) {
                    var JsonData = $.parseJSON(response);
                    self.JournalVoucherDetailsVM()[self.CountDeletedOrAdded()].AccountCategoryCode(JsonData.CategoryId);

                    Common.Ajax('GET', '/Payment/GetAccountSubHead', { ServiceCode: JsonData.CategoryId }, 'json', AccountCatSuccessHandler);
                    function AccountCatSuccessHandler(response) {
                        ko.mapping.fromJS(response, {}, self.JournalVoucherDetailsVM()[0].COALedgerDetailVM);
                        self.JournalVoucherDetailsVM()[self.CountDeletedOrAdded()].AccountHeadCode(JsonData.HeadId);
                        self.JournalVoucherDetailsVM()[self.CountDeletedOrAdded()].AccountCode(JsonData.HeadId);
                        self.JournalVoucherDetailsVM()[self.CountDeletedOrAdded()].CanBeDeleted(false);
                    }
                }
            }
            else {
                self.IsVisibleBankBranch(true);
            }

            self.IsVisiblePaymentMode(true);
            if (item == 0) {
                self.JournalVoucherMasterVM().BankCode('');
            }

        }
        else {

            if (item == 68) {
                self.IsVisibleBankBranch(false);
            }
            else {
                self.IsVisibleBankBranch(true);
            }

            self.IsVisiblePaymentMode(false);

            if (item == 0) {
                self.JournalVoucherMasterVM().BankCode('');
            }
            self.JournalVoucherDetailsVM.removeAll();
            self.JournalVoucherDetailsVM.push(new JournalVoucherDetails());
            self.CountDeletedOrAdded(0);
            self.JournalVoucherDetailsVM()[self.CountDeletedOrAdded()].AccountCategoryCode('');
            self.JournalVoucherDetailsVM()[self.CountDeletedOrAdded()].AccountHeadCode('');
            self.JournalVoucherDetailsVM()[self.CountDeletedOrAdded()].AccountCode('');
            self.JournalVoucherDetailsVM()[self.CountDeletedOrAdded()].COALedgerDetailVM.removeAll();
        }
    });

    //self.JournalVoucherMasterVM().BankCode.subscribe(function (newValue) {
    //    if (isNaN(newValue) == false && newValue != "")
    //    {
    //         Common.Ajax('GET', '/Payment/GetBranchByBankCode', {}, 'json', AccountChartSuccessHandler);
    //         function AccountChartSuccessHandler(response)
    //         {
    //             ko.mapping.fromJS(response, {}, self.BankBranchDropDown);
    //         }
    //    }
    //});

    self.JournalVoucherMasterVM().BankCode.subscribe(function (newValue) {
        self.JournalVoucherDetailsVM.removeAll();
        self.JournalVoucherDetailsVM.push(new JournalVoucherDetails());
        self.CountDeletedOrAdded(0);
        self.JournalVoucherDetailsVM()[self.CountDeletedOrAdded()].AccountCategoryCode('');
        self.JournalVoucherDetailsVM()[self.CountDeletedOrAdded()].AccountHeadCode('');
        self.JournalVoucherDetailsVM()[self.CountDeletedOrAdded()].AccountCode('');
        self.JournalVoucherDetailsVM()[self.CountDeletedOrAdded()].COALedgerDetailVM.removeAll();
        if (isNaN(newValue) == false && newValue != "") {
            var filteredBankBranch = new Array();
            ko.utils.arrayForEach(self.BankBranchDropDownAll(), function (item) {
                if (item.BankId() == newValue) {
                    filteredBankBranch.push(item)
                }
            });
            ko.mapping.fromJS(filteredBankBranch, {}, self.BankBranchDropDown);
        }
        else {
            ko.mapping.fromJS([], {}, self.BankBranchDropDown);
        }
    });

    self.OnChangeOfBranch = function (obj, event) {
        var item = obj.JournalVoucherMasterVM().BranchCode();

        if (item != null && item != "" && item != undefined & !isNaN(item)) {
            Common.Ajax('GET', '/Payment/GetCategoryAndHeadId', { branchId: parseInt(item) }, 'json', IdGetSuccessHandler);
            function IdGetSuccessHandler(response) {
                var JsonData = $.parseJSON(response);
                self.JournalVoucherDetailsVM()[self.CountDeletedOrAdded()].AccountCategoryCode(JsonData.CategoryId);

                Common.Ajax('GET', '/Payment/GetAccountSubHead', { ServiceCode: JsonData.CategoryId }, 'json', AccountCatSuccessHandler);
                function AccountCatSuccessHandler(response) {
                    ko.mapping.fromJS(response, {}, self.JournalVoucherDetailsVM()[0].COALedgerDetailVM);
                    self.JournalVoucherDetailsVM()[self.CountDeletedOrAdded()].AccountHeadCode(JsonData.HeadId);
                    self.JournalVoucherDetailsVM()[self.CountDeletedOrAdded()].AccountCode(JsonData.HeadId);
                    self.JournalVoucherDetailsVM()[self.CountDeletedOrAdded()].CanBeDeleted(false);
                }
            }
        }
        else {
            self.JournalVoucherDetailsVM.removeAll();
            self.JournalVoucherDetailsVM.push(new JournalVoucherDetails());
            self.CountDeletedOrAdded(0);
            self.JournalVoucherDetailsVM()[self.CountDeletedOrAdded()].AccountCategoryCode('');
            self.JournalVoucherDetailsVM()[self.CountDeletedOrAdded()].AccountHeadCode('');
            self.JournalVoucherDetailsVM()[self.CountDeletedOrAdded()].AccountCode('');
            self.JournalVoucherDetailsVM()[self.CountDeletedOrAdded()].COALedgerDetailVM.removeAll();
        }
    }

    //self.JournalVoucherMasterVM().BranchCode.subscribe(function (item) {

    //});

    //self.BankEnabledDisable = function (obj, event)
    //{
    //    obj.ModeOfPayment.subscribe(function (item) {

    //    });
    //}
    self.selectSubHead = function (obj, event) {
        obj.AccountHeadCode.subscribe(function (item) {
            var count = 0;
            $.each(self.JournalVoucherDetailsVM(), function (index, val) {
                var Codeval = 0;
                if (isNaN(val.AccountHeadCode))
                    Codeval = val.AccountHeadCode();
                else
                    Codeval = val.AccountHeadCode;
                if (parseInt(Codeval) == parseInt(item)) {
                    ++count;
                }
                if (count > 1) {
                    Common.DisplayError('Duplicate Account Code cannot be selected.');
                    obj.AccountHeadCode('');
                    self.JournalVoucherDetailsVM.remove(val);
                    return false;
                }


            });

            if (item != undefined && item != "") {
                obj.AccountCode(item);
            }
            else {
                obj.AccountCode('');
            }
        });
    }
}

