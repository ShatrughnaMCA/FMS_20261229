var ApiCredentialPrototype = function () {
    self = this;
    self.username = ko.observable("Admin");
    self.password = ko.observable("Admin");
    self.grant_type = ko.observable("password");
}
var ApiTokenPrototype = function () {
    self = this;
    self.access_token = ko.observable();
    self.token_type = ko.observable();
    self.expires_in = ko.observable();
}
var RTGSPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.VoucherNo = ko.observable();
    self.LockId = ko.observable();
    self.ChequeNo = ko.observable();
    self.ChequeAmount = ko.observable();
    self.AmountInWords = ko.observable();
    self.ChequeDate = ko.observable();
    self.BankId = ko.observable();
    self.BankCode = ko.observable();
    self.BankName = ko.observable();
    self.BranchId = ko.observable();
    self.BranchAddress = ko.observable();
    self.IFSC = ko.observable();
    self.AccountNo = ko.observable();
    self.PaymentModeId = ko.observable();
    self.PaymentMode = ko.observable();
    self.Message = ko.observable();
    self.FinancialYearCode = ko.observable();

    self.PartyPaymentVoucherList = ko.observableArray([]);
}

var VoucherPrototype = function () {
    var self = this;
    self.VoucherCode = ko.observable();
    self.VoucherNo = ko.observable();
    self.VoucherDate = ko.observable();
    self.RTGSId = ko.observable();
    self.PartyId = ko.observable();
    self.PartyName = ko.observable();
    self.PartyCode = ko.observable();
    self.BankName = ko.observable();
    self.BranchAddress = ko.observable();
    self.AccountNo = ko.observable();
    self.IFSC = ko.observable();
    self.Amount = ko.observable();
    self.AmountInWords = ko.observable();
    self.UTRNo = ko.observable();
    self.PaymentDate = ko.observable();
    self.IsPaidByBank = ko.observable();
    self.Message = ko.observable();
    self.FinancialYearCode = ko.observable();
}

var PaymentApiVVM = function () {
    var self = this;
    self.ApiCredential = ko.observable(new ApiCredentialPrototype());
    self.ApiToken = ko.observable(new ApiTokenPrototype());
    self.RTGS = ko.observable(new RTGSPrototype());
    self.PyVoucher = ko.observable(new VoucherPrototype());

    self.ERPApiUrl = ko.observable();
    self.ERPApiServer = ko.observable();
    self.ActivePage = ko.observable();

    self.SetERPApiUrl = function (server) {
        if (server == "LOCALHOST") {
            self.ERPApiUrl("http://localhost:59233/");
        }
        if (server == "UAT") {
            self.ERPApiUrl("https://bankapiuat.mynoida.in/");
        }
        if (server == "PRODUCTION") {
            self.ERPApiUrl("https://bankapi.mynoida.in/");
        }
    }
    self.ERPApiUrl("http://localhost:59233/");
    //self.ERPApiUrl("https://bankapiuat.mynoida.in/");
    //self.ERPApiUrl("https://bankapi.mynoida.in/");

    self.InitializeBasicInfo = function () {
        self.BindApiUserDropDownList();
    }

    self.InitializePaymentApiPage = function () {
        self.SetERPApiUrl(self.ERPApiServer());
        self.BindApiUserDropDownList();
    }

    self.GenerateApiToken = function () {
        var _url = self.ERPApiUrl() + "token";
        $.ajax({
            type: 'POST',
            contentType: 'application/x-www-form-urlencoded',
            data: ko.toJS(self.ApiCredential()),
            url: _url,
            success: function (result) {
                //ko.mapping.fromJS(self.ApiToken, {}, result);
                ko.mapping.fromJS(result, {}, self.ApiToken());
                $('#lbl-token').val(result.access_token);
                $('#lbl-token-status').html("Token Generated!");
                //alertify.alert("API TOKEN!", result.access_token);
                //alert("Token Generated!");
            },
            error: function (ajaxRequest, strError) {
                var respText = ajaxRequest.responseText;
                alertify.error("Network error, Please try again later.");
                $('#lbl-token-status').html("Token Not Generated!");
            }
        });
    }

    self.BindApiUserDropDownList = function () {
        jQuery("#UserDropDownList").kendoDropDownList({
            "change": self.ApiUserChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetBankApiUserListAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Text", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.ApiUserChangeEvent = function (e) {
        e.preventDefault();
        if (e.sender._cascadedValue != "" && e.sender._cascadedValue != undefined) {
            var _userList = jQuery("#UserDropDownList").data("kendoDropDownList").dataSource._data;
            var _usr = _userList.find(x => x.Text == e.sender._cascadedValue);
            self.ApiCredential().password(_usr.Value);
        } else {
            self.ApiCredential().password("");
        }
    }

    self.ApiCredential().username.subscribe(function (item) {
        //alert(item);
        self.ApiCredential().username(item);
        //jQuery("#PaymentModeDropDownList").data("kendoDropDownList").dataSource.read();
    });


    self.GetNoidaPartyPayment = function () {
        $('#lbl-result').html('');
        self.RTGS().PartyPaymentVoucherList([]);
        var rdata = {
            "VoucherNo": $('#txt-PaymentMode').val() == "DD" ? $('#txt-VoucherNo').val() : "",
            "LockId": $('#txt-PaymentMode').val() == "DD" ? "" : $('#txt-VoucherNo').val(),
            "BankCode": $('#txt-BankCode').val(),
            "PaymentMode": $('#txt-PaymentMode').val()
        }
        var _url = self.ERPApiUrl() + "api/Payment/GetNoidaPartyPayment";
        var lblToken = $('#lbl-token').val();
        $.ajax({
            dataType: 'json',
            type: 'POST',
            contentType: 'application/json; charset=utf-8',
            headers: { 'Authorization': "bearer " + lblToken },
            data: JSON.stringify(rdata),
            url: _url,
            success: function (result) {
                //ko.mapping.fromJS(result.PartyPaymentVoucherList, {}, self.PartyPaymentList);
                ko.mapping.fromJS(result, {}, self.RTGS);
                //ko.mapping.fromJS(result.PartyPaymentVoucherList, {}, self.RTGS().PartyPaymentVoucherList);
            },
            error: function (ajaxRequest, strError) {
                var respText = ajaxRequest.responseText;
                alertify.alert("Jal Api Response", ajaxRequest.responseText);
                //alertify.error("Network error, Please try again later.");
            }
        });
    }

    self.UpdatePaymentVoucherUTRNo = function () {
        
        var _url = self.ERPApiUrl() + "api/Payment/UpdatePartyPaymentUTRNo";
        var lblToken = $('#lbl-token').val();
        $.ajax({
            dataType: 'json',
            type: 'POST',
            contentType: 'application/json; charset=utf-8',
            headers: { 'Authorization': "bearer " + lblToken },
            data: ko.toJSON(self.RTGS), //JSON.stringify(self.RTGS()),
            url: _url,
            success: function (result) {
                
                //ko.mapping.fromJS(result.PartyPaymentVoucherList, {}, self.PartyPaymentList);
                ko.mapping.fromJS(result, {}, self.RTGS);
                //ko.mapping.fromJS(result.PartyPaymentVoucherList, {}, self.RTGS().PartyPaymentVoucherList);
            },
            error: function (ajaxRequest, strError) {
                var respText = ajaxRequest.responseText;
                alertify.alert("Jal Api Response", ajaxRequest.responseText);
                //alertify.error("Network error, Please try again later.");
            }
        });
    }
}