var JournalVoucherMaster = function (data) {
    var self = this;
    self.VoucherCode = ko.observable();
    self.VoucherNumber = ko.observable();
    self.VoucherDate = ko.observable();
    self.Description = ko.observable();
    self.IsActive = ko.observable(true);
    self.ModeOfPaymentCode = ko.observable();
    self.ModeOfPaymentDetail = ko.observable();
    self.BankId = ko.observable();
    self.BranchId = ko.observable();
    self.BankName = ko.observable();
    self.BranchName = ko.observable();
    self.ModeOfPayment = ko.observable();
    self.ReferenceVoucherCode = ko.observable();

    self.IsApproved = ko.observable();
    self.ApprovedBy = ko.observable();
    self.Remarks = ko.observable();
    self.EntryType = ko.observable("N");// N-New,R-Reverse,A- Adjustment, V-View, N- New
    self.TypeEntry = ko.observable("N");
    self.CreatedOn = ko.observable();
    self.VendorCode = ko.observable();
    self.VendorName = ko.observable();

    self.FinancialYearCode = ko.observable();
    self.DivisionId = ko.observable();
    self.EntryDate = ko.observable(new Date());
    self.BankId = ko.observable();
    self.BranchId = ko.observable();
    self.AccountNo = ko.observable();
    self.IFSCcode = ko.observable();
    self.RegisterReferenceNo = ko.observable();

    self.Status = ko.observable(0);  // New Entry=0 or null, ReEntry=1,Adjust Entry =2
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
    self.AccountHeadName = ko.observable();
    self.AccountCode = ko.observable();
    self.AccountName = ko.observable();
    self.WorkCode = ko.observable();
    self.WorkCodeId = ko.observable();
    self.WorkCodeDescription = ko.observable();
    self.Debit = ko.observable();
    self.Credit = ko.observable();
    self.Description = ko.observable();
    self.IsActive = ko.observable(true);
    
    self.IsDeleted = ko.observable(false);
    self.Is_Visible = ko.observable(true);
    self.CanBeDeleted = ko.observable(true);
    self.CreatedOn = ko.observable();
    //self.COALedgerDetailVM = ko.observableArray([]);  // code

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
    self.JournalVoucherMasterVM = ko.observable(new JournalVoucherMaster());
    self.JournalVoucherDetailsVM = ko.observable(new JournalVoucherDetails());

    self.JournalVoucherDetailsList = ko.observableArray([]);
    
    self.AdjustmentType = ko.observable("Debit");
    self.ActivePage = ko.observable();
    self.FinancialYearIndex = ko.observable(4);
    
    self.AccountHeadDropDown = ko.observableArray([]);
    self.AccountCategoryDropDown = ko.observableArray([]);
    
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

        self.ActivePage("JournalVoucherEntry");
        //self.BindCurrentFinancialYear();
        self.BindFinancialYearDropDownList();
        self.BindDivisionComboBox();
        self.BindSouceWorkCodeComboBox();
        self.BindPartyDropDownList();
        self.BindAccountCategoryDropDownList();
        self.BindAccountHeadDropDownList(1);

        self.BindApproverDropDownList();
    }

    self.InitilizeManageJournalVoucher = function () {
        self.ActivePage("ManageJournalVoucher");
        //self.BindCurrentFinancialYear();
        self.BindFinancialYearDropDownList();
        self.BindDivisionComboBox();
        self.BindSouceWorkCodeComboBox();
        self.BindPartyDropDownList();
        self.SearchJournalVoucherData();
    }

    self.AdjustmentType.subscribe(function (item) {
        if (self.AdjustmentType() == "Debit") {
            self.JournalVoucherDetailsVM().Credit('');
        }
        if (self.AdjustmentType() == "Credit") {
            self.JournalVoucherDetailsVM().Debit('');
        }
    });
    
    //self.BindCurrentFinancialYear = function () {
    //    $.get("/Common/GetFinanialYearListAsDataSource", function (data, status) {
    //        var currentFY = data.Data.find(x => x.IsCurrentFinancialYear == true).FYYearCode;
    //        var fyIndex = data.Data.findIndex(x => x.IsCurrentFinancialYear == true);
    //        self.JournalVoucherMasterVM().FinancialYearCode(currentFY);
    //        self.FinancialYearIndex(fyIndex);
    //    });
    //}

    self.FinancialYearDataBoundEvent = function (e) {
        if (e.sender._cascadedValue != undefined) {
            var FY = e.sender.dataSource._data.find(x => x.IsCurrentFinancialYear == true);
            self.JournalVoucherMasterVM().FinancialYearCode(FY.FYYearCode);
            jQuery("#FinancialYearDropDownList").data("kendoDropDownList").value(FY.FYYearCode);

            if (self.ActivePage() == "ManageJournalVoucher") {
                self.SearchJournalVoucherMasterData();
            }
        }
    }

    self.BindFinancialYearDropDownList = function () {
        jQuery("#FinancialYearDropDownList").kendoDropDownList({
            "change": self.SearchJournalVoucherMasterData,
            "dataBound": self.FinancialYearDataBoundEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetFinanialYearListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "FYYearCode",
            "dataValueField": "FYYearCode",
            "filter": "contains",
            "optionLabel": "--select--",
            "height": 290,
            "minLength": 3,
            "index": 3
        });
    };

    self.BindDivisionComboBox = function () {
        jQuery("#DivisionComboBox").kendoComboBox({
            "change": self.SearchJournalVoucherMasterData,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetDivisionListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Division",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "DivisionId",
            "placeholder": "--select--"
        });
    };

    self.BindSouceWorkCodeComboBox = function () {
        jQuery("#SourceWorkCodeComboBox").kendoComboBox({
            "change": self.SearchJournalVoucherMasterData,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetWorkCodeListAsDataSource"} },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "WorkCodeId",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "WorkId",
            "placeholder": "--select work code--",
            "cascadeFrom": "DivisionComboBox",
            "cascadeFromField": "WorkDepartmentId"
        });
    }

    self.JournalVoucherDetailsVM().WorkCodeId.subscribe(function (newValue) {
        if (isNaN(newValue) == false && newValue != "") {
            var swc = $("#SourceWorkCodeComboBox").data("kendoComboBox").dataSource._data.find(x => x.WorkId == newValue);

            self.JournalVoucherDetailsVM().WorkCode(swc.WorkCodeId);
            self.JournalVoucherDetailsVM().WorkCodeDescription(swc.WorkCodeDescription);
            self.JournalVoucherDetailsVM().Description(swc.WorkCodeDescription);
        }
    });

    self.BindPartyDropDownList = function () {
        jQuery("#PartyNameList").kendoComboBox({
            "change": self.SearchJournalVoucherMasterData,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetPartyCodeDetailsAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "PartyWithCode",
            "dataValueField": "PartyId",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            //"template": "<label>#= PartyName #  [#=PartyCode#]</label>",  
            "placeholder": "Select Party"
        });
    }

    self.BindApproverDropDownList = function () {
        jQuery("#ApproverDropDown").kendoComboBox({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetAccountsOfficerListAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "FullName",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "template": "<label>#=FullName#  <b>[#=UserName#]</b></label>",
            "dataValueField": "UserRefId",
            "placeholder": "---select---"
        });
    }


    self.BindAccountCategoryDropDownList = function () {
        Common.Ajax('GET', '/ChartOfAccount/GetAccountCategoryDropDown', {}, 'json', AccountCategorySuccessResponse);
        function AccountCategorySuccessResponse(response) {
            ko.mapping.fromJS(response, {}, self.AccountCategoryDropDown);
        }
    }

    self.BindAccountHeadDropDownList = function (item) {
        if (item != "" && item != null && item != undefined) {
            Common.Ajax('GET', '/Payment/GetAccountSubHead', { ServiceCode: item }, 'json', AccountHeadSuccessResponse);
        }
        else {
            Common.Ajax('GET', '/Payment/GetAccountSubHead', { ServiceCode: 1 }, 'json', AccountHeadSuccessResponse);
        }
        function AccountHeadSuccessResponse(response) {
            ko.mapping.fromJS(response, {}, self.AccountHeadDropDown);
        }
    }

    self.JournalVoucherDetailsVM().AccountHeadCode.subscribe(function (item) {
        var head = self.AccountHeadDropDown().find(x => x.LedgerId() == item);
        self.JournalVoucherDetailsVM().AccountHeadName(head.LedgerName());
        self.JournalVoucherDetailsVM().Description(head.LedgerName());
    });

    self.AddJournalVoucherDetail = function () {
        var vdetail = new JournalVoucherDetails();
        ko.mapping.fromJS(self.JournalVoucherDetailsVM(), {}, vdetail);

        self.JournalVoucherDetailsList.push(vdetail);
    }

    self.RemoveJouranalVoucherDetail = function (data) {
        self.JournalVoucherDetailsList.remove(data);
    }

    self.CancelData = function (data) {
        window.location.href = "/Payment/ManageJournalVoucher";
    }

    self.JournalVoucherMasterVM().VendorCode.subscribe(function (data) {
        if (data == undefined || data == null || data == "") {
            jv.JournalVoucherMasterVM().ModeOfPaymentCode('');
        }
    });

    self.JournalVoucherDetailsVM().AccountCategoryCode.subscribe(function (item) {
        if (item != "" && item != null && item != undefined) {
            Common.Ajax('GET', '/Payment/GetAccountSubHead', { ServiceCode: item }, 'json', AccountSubHeadSuccessResponse);
        }
        function AccountSubHeadSuccessResponse(response) {
            ko.mapping.fromJS(response, {}, self.AccountHeadDropDown);
        }
    });

    self.Post = function () {
        if ($("#JournalVoucher").validationEngine('validate', { validateNonVisibleFields: false })) {
            if (self.JournalVoucherDetailsList().length > 0) {
                var url = '/Payment/CreateJournalVoucher';
                //if (self.JournalVoucherMasterVM().VoucherCode() != undefined && self.JournalVoucherMasterVM().VoucherCode() != null && self.JournalVoucherMasterVM().VoucherCode() != "") {
                //    self.JournalVoucherMasterVM().VoucherDate(new Date(parseInt(self.JournalVoucherMasterVM().VoucherDate().replace(/(^.*\()|([+-].*$)/g, ''))));
                //}
                var totalDebit = 0;
                var totalCredit = 0; var rows = 1;
                $.each(self.JournalVoucherDetailsList(), function (index, val) {
                    if (val.AccountHeadCode() == null || val.AccountHeadCode() == 0 || val.AccountHeadCode() == '' || val.AccountHeadCode() == undefined) {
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
                    //$.each(self.JournalVoucherDetailsVM(), function (index, val) {
                    //    val.COALedgerDetailVM.removeAll();
                    //});

                    //self.JournalVoucherMasterVM().IsApproved(parseInt(sent_for_approval));
                    //self.JournalVoucherMasterVM().TypeEntry(jv.JournalVoucherMasterVM().EntryType());

                    var dataToPost = ko.toJSON({
                        JournalVoucherDetailsVM: self.JournalVoucherDetailsList,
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

    self.JVMVoucherCode = ko.observable();

    self.DisplayJournalVoucher = function (data) {

        //window.location.href = "/Report/ExportJournalVoucherAsPDF?jvcode=" + data.VoucherCode;
        self.JVMVoucherCode(data.VoucherCode);
        if (data != null && data != undefined) {
            Common.Ajax('GET', '/Payment/GetAllJournalVoucherDetails', { VoucherCode: data.VoucherCode }, 'json', VoucherDetailSuccessResponse);
        }
        function VoucherDetailSuccessResponse(response) {
            $('#p-division').html(response.Data[0].Division);
            $('#p-voucher-no').html(response.Data[0].VoucherNumber);
            $('#p-work-code').html(response.Data[0].WorkCode);
            $('#lbl-party-name').html(response.Data[0].VendorName.toUpperCase());
            ko.mapping.fromJS(response.Data, {}, self.JournalVoucherDetailsList);
        }
        $('#PayPopupWindowModal').modal('show');
    }

    self.ExportJournalVoucherReport = function () {
        window.location.href = "/Report/ExportJournalVoucherAsPDF?jvcode=" + self.JVMVoucherCode();
    }

    self.SearchJournalVoucherMasterData = function () {
        if (self.ActivePage() == "ManageJournalVoucher") {
            $('#JournalVoucherKendoGrid').data('kendoGrid').dataSource.read();
        }
    }

    self.FilterGridSearchParameter = function () {
        return ko.toJS(self.JournalVoucherMasterVM());
    }

    self.SearchJournalVoucherData = function () {
        jQuery("#JournalVoucherKendoGrid").kendoGrid({
            "columns": [
                { "title": "Voucher No", "headerAttributes": { "data-field": "VoucherNumber", "data-title": "Voucher No" }, "hidden": true, "width": "160px", "field": "VoucherNumber", "encoded": true },
                { "title": "Division", "headerAttributes": { "data-field": "Division", "data-title": "Division" }, "width": "120px", "field": "Division", "encoded": true },
                { "title": "WorkCode", "headerAttributes": { "data-field": "WorkCode", "data-title": "WorkCode" }, "width": "120px", "field": "WorkCode", "encoded": true },
                { "title": "Date", "headerAttributes": { "data-field": "VoucherDate", "data-title": "Date" }, "width": "110px", "field": "VoucherDate", "format": "{0:dd-MMM-yyyy}", "encoded": true },
                { "title": "Vendor/Party Name", "headerAttributes": { "data-field": "VendorName", "data-title": "VendorName" }, "field": "VendorName", "encoded": true },
                { "title": "Entry Date", "headerAttributes": { "data-field": "EntryDate", "data-title": "EntryDate" }, "width": "110px", "field": "EntryDate", "format": "{0:dd-MMM-yyyy}", "encoded": true },
                { "title": "Debit", "headerAttributes": { "data-field": "TotalDebit", "data-title": "Debit" }, "width": "110px", "field": "TotalDebit", "format": "{0:n}", "encoded": true, attributes: { style: "text-align: right;" } },
                { "title": "Credit", "headerAttributes": { "data-field": "TotalCredit", "data-title": "TotalCredit" }, "width": "110px", "field": "TotalCredit", "format": "{0:n}", "encoded": true, attributes: { style: "text-align: right;" } },
                //{ "title": "Action", "headerAttributes": { "data-field": "VoucherCode", "data-title": "Action" }, "width": "100px", "template": "#if(VoucherCode == 0){##}else{# <a title='View Details' href='/Payment/JournalVoucher/?Id= #=VoucherCode# &flag=V'><i class='fa fa-eye font-weight-normal'></i>View</a> #}#", "field": "VoucherCode", "filterable": false, "encoded": true }
                {
                    command: [{
                        name: "view",
                        // for click to work when there is template, add class "k-grid-[command.name]" to some element, otherwise the click handler will not be triggered
                        template: "<a href='' class='lbl-view k-grid-view'><span class='k-icon k-i-preview k-i-eye k-icon-24 k-i-view'></span>View</a>",
                        click(e) {
                            //kendo.alert("kendo alert!");
                            // prevent page scroll position change
                            e.preventDefault();
                            // e.target is the DOM element representing the button
                            var tr = $(e.target).closest("tr"); // get the current table row (tr)
                            // get the data bound to the current table row
                            var data = this.dataItem(tr);
                            self.DisplayJournalVoucher(data);
                        }
                    }],
                    width: "100px"
                }
            ],
            "pageable": { "input": true, "refresh": true, "pageSizes": [10, 20, 50, 100], "buttonCount": 5 },
            "filterable": true,
            "toolbar": ["excel","pdf"],
            "excel": { "fileName": "JournalVoucher.xlsx", "allPages": true, "filterable": true },
            "excelExport": self.ExportTaxGridWithTemplatesContent,
            "pdf": {
                "allPages": true,
                "avoidLinks": true,
                "fileName": "JournalVoucher.pdf",
                "paperSize": "Letter",
                "landscape": true,
                "margin": { "top": "2.5cm", "right": "1cm", "bottom": "1cm", "left": "1cm" },
                "template": jQuery('#page-template').html(),
                "repeatHeaders": true,
                "scale": 0.6
            },
            "scrollable": { "height": "200px" },
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": (function () { if (kendo.data.transports['aspnetmvc-ajax']) { return 'aspnetmvc-ajax'; } else { throw new Error('The kendo.aspnetmvc.min.js script is not included.'); } })(),
                //"transport": { "read": { "url": "/Payment/GetAllJournalVoucherDetails", "data": self.FilterGridSearchParameter }, "prefix": "" },
                "transport": { "read": { "url": "/Payment/GetJournalVoucherMasterDataAsDataSource", "data": self.FilterGridSearchParameter }, "prefix": "" },
                "pageSize": 10, "page": 1, "total": 0,
                "serverPaging": true, "serverSorting": true, "serverFiltering": true, "serverGrouping": true, "serverAggregates": true,
                "sort": [{ "field": "VoucherCode", "dir": "desc" }],
                //"group": [{ "field": "VoucherNumber", "dir": "asc" }],
                "filter": [],
                "schema": {
                    "data": "Data", "total": "Total", "errors": "Errors",
                    "model": {
                        "id": "VoucherCode",
                        "fields": {
                            "VoucherCode": { "type": "number" },
                            "VendorId": { "type": "number", "defaultValue": null },
                            "DivisionId": { "type": "number", "defaultValue": null },
                            "Status": { "type": "number", "defaultValue": null },
                            "LedgerId": { "type": "number", "defaultValue": null },
                            "WorkCodeId": { "type": "number", "defaultValue": null },
                            "BankId": { "type": "number", "defaultValue": null },
                            "BranchId": { "type": "number", "defaultValue": null },
                            "ModeOfPaymentCode": { "type": "number", "defaultValue": null },
                            "ReferenceVoucherCode": { "type": "number", "defaultValue": null },
                            "IsApproved": { "type": "number", "defaultValue": null },
                            "ApprovedBy": { "type": "number", "defaultValue": null },
                            "IsChildCreated": { "type": "number", "defaultValue": null },
                            "RegisterReferenceNo": { "type": "number", "defaultValue": null },
                            "VoucherNumber": { "type": "string" },
                            "Division": { "type": "string" },
                            "WorkCode": { "type": "string" },
                            "LedgerName": { "type": "string" },
                            "VendorCode": { "type": "string" },
                            "VendorName": { "type": "string" },
                            "Description": { "type": "string" },
                            "JVMasterDescription": { "type": "string" },
                            "JVDetailDescription": { "type": "string" },
                            "BankName": { "type": "string" },
                            "BranchName": { "type": "string" },
                            "ModeOfPayment": { "type": "string" },
                            "TypeEntry": { "type": "string" },
                            "Remarks": { "type": "string" },
                            "EntryType": { "type": "string" },
                            "FinancialYearCode": { "type": "string" },
                            "ModeOfPaymentDetail": { "type": "string" },
                            "IsActive": { "type": "boolean", "defaultValue": null },
                            "VoucherDate": { "type": "date", "defaultValue": null },
                            "EntryDate": { "type": "date", "defaultValue": null },
                            "CreatedOn": { "type": "date", "defaultValue": null },
                            "ModifiedOn": { "type": "date", "defaultValue": null },
                            "Debit": { "type": "number", "defaultValue": null },
                            "Credit": { "type": "number", "defaultValue": null },
                            "TotalDebit": { "type": "number", "defaultValue": null },
                            "TotalCredit": { "type": "number", "defaultValue": null }
                        }
                    }
                }
            }
        });
    }


    self.ExportExcelWithHeading = function (e) {
        var flag = $('#DivisionDropDown').val();
        var hname = "Journal Voucher";
        //var hnameSubstring = " [ From " + $('#StartDate').val() + " To " + $('#EndDate').val() + " ]";
        //if (flag != "" && flag != undefined) {
        //    hname = $('#DivisionDropDown').data("kendoDropDownList").text() + " Checklist " + hnameSubstring;
        //}
        //else {
        //    hname = "All Division Checklist " + hnameSubstring;
        //}

        var sheet = e.workbook.sheets[0];
        sheet.frozenRows = 2;
        sheet.mergedCells = ["A1:G1"];
        sheet.name = "Journal Voucher";

        var myHeaders = [{
            value: hname.toUpperCase(),
            textAlign: "center",
            background: "#7a7a7a",
            color: "#ffffff",
            font: "bold",
            fontSize: 16,
            border: 1,
            borderColor: "#000"
        }];

        sheet.rows.splice(0, 0, { cells: myHeaders, type: "header", height: 30 });
    }

    self.ExportTaxGridWithTemplatesContent = function (e) {
        var ttn = "Journal Voucher"; //self.TaxReport().TaxTypeName();
        var hname = "Journal Voucher";
        var hnameSubstring = "JV"; //" [ From " + $('#StartDate').val() + " To " + $('#EndDate').val() + " ]";
        var tcolnanme = "Particulars";


        var data = e.data;
        var gridColumns = e.sender.columns;
        var sheet = e.workbook.sheets[0];

        var sheet = e.workbook.sheets[0];
        sheet.frozenRows = 2;
        sheet.mergedCells = ["A1:G1"];
        sheet.name = "Journal Voucher";

        var myHeaders = [{
            value: hname.toUpperCase(),
            textAlign: "center",
            background: "#7a7a7a",
            color: "#ffffff",
            font: "bold",
            fontSize: 16,
            border: 1,
            borderColor: "#000"
        }];

        //sheet.rows.splice(0, 0, { cells: myHeaders, type: "header", height: 20 });
        sheet.rows.splice(0, 0, { cells: myHeaders, type: "header", height: 30 });

        var visibleGridColumns = [];
        var columnTemplates = [];
        var dataItem;
        // Create element to generate templates in.
        var elem = document.createElement('div');

        // Get a list of visible columns
        for (var i = 0; i < gridColumns.length; i++) {
            //if (!gridColumns[i].hidden) {
            //    visibleGridColumns.push(gridColumns[i]);
            //}
            if (!gridColumns[i].hidden) {
                if (i != 1 && i != 2 && i != 3) {
                    visibleGridColumns.push(gridColumns[i]);
                }
            }
        }

        // Create a collection of the column templates, together with the current column index
        for (var i = 0; i < visibleGridColumns.length; i++) {
            if (i != 1 && i != 2 && i != 3) {
                if (visibleGridColumns[i].template) {
                    columnTemplates.push({ cellIndex: i, template: kendo.template(visibleGridColumns[i].template) });
                }
            }
            //if (visibleGridColumns[i].template) {
            //    columnTemplates.push({ cellIndex: i, template: kendo.template(visibleGridColumns[i].template) });
            //}
        }

        var dcount = 0;
        // Traverse all exported rows.
        for (var i = 1; i < sheet.rows.length; i++) {
            var row = sheet.rows[i];
            //if (row.type == "header") {
            //    ////row.cells[0].colSpan = 3;
            //    row[i].mergedCells = ["B2:D2"];
            //    //row.cells[4].value = tcolnanme;
            //}
            //else {

            //}

            if (row.type == "group-header") {
                var rws = e.data[dcount];
                if (rws != undefined) {
                    row.cells[0].value = rws.items[0].VoucherNumber + ":" + rws.items[0].VendorName.toUpperCase();
                    row.cells[0].textAlign = "center";
                }
                dcount++;
            }
            else {
                ////row.cells.colSpan = 3;
                //if (row.cells.length > 0) {
                //    for (var z = 0; z < row.cells.length; z++) {
                //        row.cells[z].colSpan = 3;
                //    }
                //}
            }

            // Traverse the column templates and apply them for each row at the stored column position.

            // Get the data item corresponding to the current row.
            var dataItem = data[i - 1];
            for (var j = 0; j < columnTemplates.length; j++) {
                var columnTemplate = columnTemplates[j];
                // Generate the template content for the current cell.
                elem.innerHTML = columnTemplate.template(dataItem);
                if (row.cells[columnTemplate.cellIndex] != undefined)
                    // Output the text content of the templated cell into the exported cell.
                    row.cells[columnTemplate.cellIndex].value = elem.textContent || elem.innerText || "";
            }
        }
    }

    self.PrintJournalVoucher2 = function () {
        var contents = document.getElementById("JournalVoucherPrintContent").innerHTML;
        var frame1 = document.createElement('iframe');
        frame1.name = "frame1";
        frame1.style.position = "absolute";
        frame1.style.top = "-1000000px";
        document.body.appendChild(frame1);
        var frameDoc = frame1.contentWindow ? frame1.contentWindow : frame1.contentDocument.document ? frame1.contentDocument.document : frame1.contentDocument;
        frameDoc.document.open();
        frameDoc.document.write('<link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css">');
        frameDoc.document.write('<html><head><title></title>');
        frameDoc.document.write('<style>.k-grid{width:100%;}</style>');
        frameDoc.document.write('</head><body style="width: auto; height: auto; border:1px solid balck;">');
        
        frameDoc.document.write(contents);
        frameDoc.document.write('</body></html>');
        frameDoc.document.close();

        setTimeout(function () {
            window.frames["frame1"].focus();
            window.frames["frame1"].print();
            document.body.removeChild(frame1);
        }, 500);
        return false;
    }

    self.PrintJournalVoucher1 = function () {
        //var divContents = document.getElementById("JournalVoucherPrintContent").innerHTML;
        //var a = window.open('', '', 'height=600, width=800');
        //a.document.write('<link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css"><html>');
        //a.document.write('<body >');
        //a.document.write(divContents);
        //a.document.write('</body></html>');
        //a.document.close();
        //a.print();

        $("#JVD").data("kendoGrid").saveAsPDF();
        //$("#JournalVoucherPrintContent").saveAsPDF();
    }

    self.PrintJournalVoucher = function (selector) {
        //kendo.drawing.drawDOM($(selector)).then(function (group) {
        //    kendo.drawing.pdf.saveAs(group, "JournalVoucher.pdf");
        //});
    }
}

