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

var JalApiPrototype = function () {
    self = this;
    self.Erp_Receipt_Id = ko.observable();
    self.Rid = ko.observable();
    self.Consumer_No = ko.observable();
    self.Paid_Amt = ko.observable();
    self.Challan_NO = ko.observable();
    self.Clearance_Date = ko.observable();
    self.Status = ko.observable();
    self.Bank_Code = ko.observable();
}

var ApiReceiptPrototype = function () {
    self = this;
    self.ClearanceDate = ko.observable();
    self.DepositeDate = ko.observable();
    self.BankTransactionNo = ko.observable();
    self.ChallanNo = ko.observable();
    self.PaymentMode = ko.observable();
    self.User = ko.observable();
    self.Amount = ko.observable();
    self.Status = ko.observable(1002);
    self.OF1 = ko.observable();
    self.OF2 = ko.observable();
    self.OF3 = ko.observable();
    self.BankId = ko.observable();
    self.challanId = ko.observable();
}
var ApiChallanPrototype = function () {
    self = this;
    self.Department_Id = ko.observable();
    self.Allottee = ko.observable();
    self.Address = ko.observable();
    self.Mobile_No = ko.observable();
    self.BankCode = ko.observable();
    self.ChallanTypeId = ko.observable();
    self.TotalAmount = ko.observable();
    self.PaymentModeId = ko.observable();
    self.FormNumber = ko.observable();
    self.ChallanChargesVM = ko.observableArray([]);
    self.Email = ko.observable();
    self.Rid = ko.observable();
    self.Plot_No = ko.observable();
    self.PAN = ko.observable();
    self.GST_No = ko.observable();
    self.SectorName = ko.observable();
    self.BlockName = ko.observable();
    self.User = ko.observable();
    self.CategoryTypeId = ko.observable();
    self.ConsumerNo = ko.observable();
    self.ChallanId = ko.observable();
    self.OldChallanId = ko.observable();
    self.Status = ko.observable();
    self.PropertyType = ko.observable();
    self.ServiceRequestNo = ko.observable();
}

var ApiChallanReceiptPrototype = function () {
    self = this;
    self.Rid = ko.observable();
    self.HeadId = ko.observable();
    self.HeadName = ko.observable();
    self.SubheadId = ko.observable();
    self.SubHeadName = ko.observable();
    self.Amount = ko.observable();
}


var ChallanPrototype = function () {
    self = this;
    self.Id = ko.observable();
    self.ChallanId = ko.observable();
    self.ChallanNo = ko.observable();
    self.ChallanTypeId = ko.observable("1");
    self.RegistrationId = ko.observable();
    self.DepartmentId = ko.observable();
    self.Department = ko.observable();
    self.SectorId = ko.observable();
    self.BlockId = ko.observable();
    self.Sector = ko.observable();
    self.Block = ko.observable();
    self.PlotNo = ko.observable();

    self.Allottee = ko.observable();
    self.Applicant = ko.observable();
    self.Address = ko.observable();
    self.MobileNo = ko.observable();
    self.Email = ko.observable();
    self.AccountNo = ko.observable();
    self.PAN = ko.observable();
    self.GSTNo = ko.observable();

    self.BankId = ko.observable();
    self.BankName = ko.observable();
    self.BankCode = ko.observable();
    self.BranchId = ko.observable();
    self.BranchName = ko.observable();
    self.PropertyNo = ko.observable();
    self.IFSCCode = ko.observable();

    self.TotalAmount = ko.observable();
    self.HtmlContent = ko.observable();

    self.EmployeeCode = ko.observable();
    self.EmployeeId = ko.observable();
    self.ReferenceNo = ko.observable();
    self.ReferenceId = ko.observable();
    self.ReceivedBank = ko.observable();
    self.ReceivedOrg = ko.observable();
    self.ChequeNumber = ko.observable();
    self.ChequeDate = ko.observable();
    self.ChequeAmount = ko.observable();
    self.EmployeeName = ko.observable();
    self.ConsumerNumber = ko.observable();
    self.BillStartDate = ko.observable();
    self.BillEndDate = ko.observable();

    self.ActionType = ko.observable();
    self.ActionTypeId = ko.observable();
    self.ReturnType = ko.observable();
    self.ReturnTypeId = ko.observable();
    self.FilterType = ko.observable();

    self.IsVerified = ko.observable();
    self.IsActive = ko.observable();
    self.IsRegistered = ko.observable("1");
    self.IsEmployeeChallan = ko.observable("1");

    self.PaymentMode = ko.observable("DD/Cash/Fund Transfer");
    self.ChallanTransList = ko.observable([]);
}

var ChallanReceiptPrototype = function () {
    self = this;
    self.Id = ko.observable();
    self.RegistrationId = ko.observable();
    self.ChallanMasterId = ko.observable();
    self.ChallanId = ko.observable();
    self.ReceiptHeadId = ko.observable();
    self.ReceiptSubHeadId = ko.observable();
    self.ReceiptHead = ko.observable();
    self.ReceiptSubHead = ko.observable();
    self.LedgerId = ko.observable();
    self.Amount = ko.observable();
    self.IsActive = ko.observable();
    self.ActionType = ko.observable();
    self.ActionTypeId = ko.observable();
    self.EmployeeCode = ko.observable();
    self.EmployeeName = ko.observable();
    self.ReferenceId = ko.observable();
    self.Remarks = ko.observable();
}

var OBPASPrototype = function () {
    var self = this;
    self.ChallanNo = ko.observable();
    self.Transaction_id = ko.observable();
    self.Status = ko.observable();
    self.FormNumber = ko.observable();
    self.OwnerName = ko.observable();
    self.Transaction_amount = ko.observable();
    self.PaymentMode = ko.observable();
    self.Reciept_no = ko.observable();
    self.Payment_date = ko.observable();

    self.Message = ko.observable();
    self.UserRefId = ko.observable();
    self.ReturnType = ko.observable();
}

var ExApiChallanPrototype = function () {
    var self = this;
    self.Department_Id = ko.observable();
    self.Allottee = ko.observable();
    self.Address = ko.observable();
    self.Mobile_No = ko.observable();
    self.BankCode = ko.observable();
    self.ChallanTypeId = ko.observable();
    self.TotalAmount = ko.observable();
    self.PaymentModeId = ko.observable();
    self.FormNumber = ko.observable();
    self.Email = ko.observable();
    self.Rid = ko.observable();
    self.Plot_No = ko.observable();
    self.PAN = ko.observable();
    self.GST_No = ko.observable();
    self.SectorName = ko.observable();
    self.BlockName = ko.observable();
    self.User = ko.observable();
    self.ControlNo = ko.observable();
    self.CategoryTypeId = ko.observable();
    self.DivisionId = ko.observable();
    self.VendingZoneId = ko.observable();
    self.EventId = ko.observable();
    self.SchemeId = ko.observable();

    self.ConsumerNo = ko.observable();
    self.ChallanId = ko.observable();
    self.OldChallanId = ko.observable();
    self.Status = ko.observable();
    self.PropertyType = ko.observable();
    self.ServiceRequestNo = ko.observable();
    self.DueDate = ko.observable();
    self.BillPeriod = ko.observable();
    self.ConnectionType = ko.observable();
    self.CustomerType = ko.observable();

    self.UDF01 = ko.observable();
    self.UDF02 = ko.observable();
    self.UDF03 = ko.observable();
    self.UDF04 = ko.observable();
    self.UDF05 = ko.observable();
    self.UDF06 = ko.observable();
    self.UDF07 = ko.observable();
    self.UDF08 = ko.observable();
    self.UDF09 = ko.observable();
    self.UDF10 = ko.observable();

    self.ChallanChargesVM = ko.observableArray([]);

    self.Sector_Id = ko.observable();
    self.Block_Id = ko.observable();
    self.BankId = ko.observable();
    self.BranchId = ko.observable();
    self.AccountNo = ko.observable();
    self.IFSC = ko.observable();
}
var ExApiChallanChargesPrototype = function () {
    var self = this;
    self.Rid = ko.observable();
    self.HeadId = ko.observable();
    self.SubheadId = ko.observable();
    self.Amount = ko.observable();

    self.HeadName = ko.observable();
    self.SubHeadName = ko.observable();
}

var ApiReceiptChallanVVM = function () {
    var self = this;
    self.ApiCredential = ko.observable(new ApiCredentialPrototype());
    self.ApiToken = ko.observable(new ApiTokenPrototype());
    self.ApiChallan = ko.observable(new ApiChallanPrototype());
    self.ApiReceipt = ko.observable(new ApiReceiptPrototype());
    self.JalApiReceipt = ko.observable(new JalApiPrototype());

    self.OBPASVM = ko.observable(new OBPASPrototype());

    self.ExChallanVM = ko.observable(new ExApiChallanPrototype());
    self.ExChallanChargeVM = ko.observable(new ExApiChallanChargesPrototype());
    self.ExChallanReceiptHeadList = ko.observableArray([]);

    //self.HeaderText = ko.observable("Property Details");
    //self.RidLabelText = ko.observable("Registration Id");
    //self.PropertyLabelText = ko.observable("Do you have Registration Id?");

    self.Challan = ko.observable(new ChallanPrototype());
    self.Receipt = ko.observable(new ChallanReceiptPrototype());

    //self.ChallanTypeAR = ko.observableArray(new ChallanType());

    self.PropertyPaymentList = ko.observableArray([]);
    self.PartyPaymentList = ko.observableArray([]);

    self.ReceiptHeadAmountList = ko.observableArray([]);

    self.OfflinepayStatus = ko.observableArray([]);

    self.ChallanTypeList = ko.observableArray(
        [
            { Id: "1", Text: "Property" },
            { Id: "2", Text: "Noida Jal" },
            { Id: "3", Text: "General Admin" },
            { Id: "4", Text: "Sallary And Bill" },
            { Id: "5", Text: "Other" }
        ]
    );

    self.PaymentStatusList = ko.observableArray(
        [
            { Id: "1001", Text: "PENDING" },
            { Id: "1002", Text: "CLEAR" },
            { Id: "1003", Text: "CANCEL" }
        ]
    );

    self.ERPApiServer = ko.observable();
    self.ERPApiUrl = ko.observable();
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

    self.BindPrimaryData = function () {
        self.ActivePage("JALAPI");
        self.BindApiUserDropDownList();

        self.BindDepartmentDropDownList();
        self.BindSectorDropDownList();
        self.BindBlockDropDownList();

        self.BindChallanDropDownList();

        self.BindApiPaymentModeDropDownList();

        //self.BindRidDropDownList();

        //self.BindSectorDropDownList("Sector");
        //self.BindBlockDropDownList("Block");
        self.BindReceiptHeadDropDownList();
        self.BindReceiptSubHeadDropDownList();

        self.BindBankDropDownList();
        //self.BindBankBranchDropDownList();

        //$("#ReceiptKendoGrid").data("kendoGrid").hideColumn(0);
    };

    self.InitializeChallanApiPage = function () {
        self.SetERPApiUrl(self.ERPApiServer());

        self.BindApiUserDropDownList();
        self.BindDepartmentDropDownList();
        self.BindDivisionDropDownList();
        self.BindSectorDropDownList();
        self.BindBlockDropDownList();
        self.BindApiPaymentModeDropDownList();
        self.BindReceiptHeadDropDownList();
        self.BindReceiptSubHeadDropDownList();
        self.BindBankDropDownList();
        self.BindBankBranchDropDownList();
    }

    self.InitializeReceiptApiPage = function () {
        self.SetERPApiUrl(self.ERPApiServer());
        self.BindApiUserDropDownList();
        self.BindChallanDropDownList();
        self.BindApiPaymentModeDropDownList();
    }

    self.InitializePropertyApiPage = function () {
        self.SetERPApiUrl(self.ERPApiServer());
        self.BindApiUserDropDownList();
        self.BindDepartmentDropDownList();
        self.BindChallanDropDownList();
        self.BindApiPaymentModeDropDownList();
    }

    self.InitializeOBPAS = function (id) {
        self.ActivePage("OBPASAPI");
        if (id != undefined && id != "" && id != null) {
            self.BindOBPASChallanNo(id);
        }
    }
    self.BindOBPASChallanNo = function (challanId) {
        if (challanId != undefined && challanId != "" && challanId != null) {
            $.ajax({
                type: 'GET',
                contentType: 'application/json; charset=utf-8',
                data: { ChallanNo: challanId },
                url: '/Receipt/GetChallanReceiptDetailsForOBPAS',
                success: function (response) {
                    ko.mapping.fromJS(response, {}, self.OBPASVM);
                },
                error: function (ajaxRequest, strError) {
                    var respText = ajaxRequest.responseText;
                    alertify.error("Network error, Please try again later.");
                }
            });
        }
        else {
            alertify.error("Network error, Please try again later.");
        }
    }

    self.PostOBPASReceiptData = function (obpas) {
        var obpsmodel =
        {
            "OfflinepayStatus":
                [
                    {
                        "ChallanNo": obpas.OBPASVM().ChallanNo(),
                        "Transaction_id": obpas.OBPASVM().Transaction_id(),
                        "Status": obpas.OBPASVM().Status(),
                        "FormNumber": obpas.OBPASVM().FormNumber(),
                        "OwnerName": obpas.OBPASVM().OwnerName(),
                        "Transaction_amount": obpas.OBPASVM().Transaction_amount(),
                        "PaymentMode": obpas.OBPASVM().PaymentMode(),
                        "Reciept_no": obpas.OBPASVM().Reciept_no(),
                        "Payment_date": obpas.OBPASVM().Payment_date()
                    }
                ]
        };
        $.ajax({
            //dataType: 'json',
            type: 'POST',
            contentType: 'application/json; charset=utf-8',
            //data: JSON.stringify(obpas.OBPASVM),
            data: JSON.stringify(obpsmodel),
            url: 'https://buildingcell.noidaauthorityonline.com/apiforpaymentreciept.php',
            success: function (result) {
                alertify.alert("OBPAS Api Response", result);
            },
            error: function (ajaxRequest, strError) {
                var respText = ajaxRequest.responseText;
                alertify.alert("Jal Api Response", strError);
                //alertify.error("Network error, Please try again later.");
            }
        });
    }

    self.ClearOBPASReceiptData = function () {
        self.OBPASVM(new OBPASPrototype());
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
        $('#PaymentModeDropDownList').data("kendoDropDownList").dataSource.read();
    }

    self.ApiCredential().username.subscribe(function (item) {
        //alert(item);
        self.ApiCredential().username(item);
        //jQuery("#PaymentModeDropDownList").data("kendoDropDownList").dataSource.read();
    });

    self.BindApiPaymentModeDropDownList = function () {
        jQuery("#PaymentModeDropDownList").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetApiPaymentModeListAsDataSource", "data": self.FilterPaymentModeByBankCode } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "PaymentMode", "dataValueField": "ModeValue", "filter": "contains", "optionLabel": "---select---"
        });

        function FilterBankCode() {
            return {
                BankCode: self.ApiCredential().username()
            };
        }
        //{ BankCode: self.ApiCredential().username()}
    };

    self.FilterPaymentModeByBankCode = function () {
        return {
            BankCode: self.ApiCredential().username()
        };
    }

    self.BindDepartmentDropDownList = function () {
        jQuery("#DepartmentDropDownList").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Common/GetDepartmentListAsDataSource"//,
                        //"data": { FilterType: "All" }
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Department", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindDivisionDropDownList = function () {
        jQuery("#DivisionDropDownList").kendoDropDownList({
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
            "dataTextField": "Division", "dataValueField": "DivisionId", "filter": "contains", "optionLabel": "---select---",
            "cascadeFrom": "DepartmentDropDownList", "cascadeFromField": "DepartmentId"
        });
    };

    self.BindSectorDropDownList = function () {
        jQuery("#SectorDropDownList").kendoDropDownList({
            //"change": self.ApiUserChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetSectorListAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Text", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindBlockDropDownList = function () {
        jQuery("#BlockDropDownList").kendoDropDownList({
            //"change": self.ApiUserChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetBlockListAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Text", "filter": "contains", "optionLabel": "---select---"
        });
    };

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

    self.BindChallanDropDownList = function () {
        jQuery("#ChallanDropDownList").kendoDropDownList({
            "change": self.ChallanDropDownListChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Receipt/GetChallanNoDropDownAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "ChallanId", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.ChallanDropDownListChangeEvent = function (e) {
        e.preventDefault();
        var _tokenLabel = $('#lbl-token').val();
        
        var _url = self.ERPApiUrl() + "api/Receipt/GetChallanInfo";
        var item = e.sender._cascadedValue;
        var _chalan = jQuery("#ChallanDropDownList").data("kendoDropDownList").dataSource._data.find(x => x.ChallanId == item);
        if (self.ActivePage() == "PROPERTYAPI") {
            return false;
        }
        else {
            self.ApiReceipt().Amount(_chalan.TotalAmount);
            if (item != undefined && item != '' && item != null) {
                $.ajax({
                    type: 'POST',
                    contentType: 'application/json; charset=utf-8',
                    headers: { 'Authorization': "bearer " + $('#lbl-token').val() },
                    data: ko.toJSON({ challanId: item, BankId: self.ApiCredential().username(), Amount: self.ApiReceipt().Amount() }),
                    url: _url,
                    success: function (result) {
                        self.ApiReceipt().ChallanNo(item);
                        self.ApiReceipt().BankId(self.ApiCredential().username());
                        alertify.alert("API CHALLAN!", "Challan is ready to post receipt!");
                    },
                    error: function (ajaxRequest, strError) {
                        var respText = ajaxRequest.responseText;
                        //alertify.error("Network error, Please try again later.");
                        alertify.alert("CHALLAN STATUS!", respText);
                        $('#lbl-token-status').html("Token Not Generated!");
                    }
                });
            }
            else {
                //kendo.ui.progress(windowWidget, false);
            }
        }
        
    }

    self.PostChallanReceipt = function () {
        self.ApiReceipt().User(self.ApiCredential().username());
        var _url = self.ERPApiUrl() + "api/Receipt/CreateReceiptVoucher";
        $.ajax({
            type: 'POST',
            contentType: 'application/json; charset=utf-8',
            headers: { 'Authorization': "bearer " + $('#lbl-token').val() },
            data: ko.toJSON(self.ApiReceipt()),
            url: _url,
            success: function (result) {
                alertify.alert("API RECEIPT!", "Receipt Generated Successfully!", function () { self.PostAnotherChallan();});
            },
            error: function (ajaxRequest, strError) {
                var respText = ajaxRequest.responseText;
                alertify.error("Network error, Please try again later.");
            }
        });
    }

    self.PostAnotherChallan = function () {
        //self.ApiReceipt(new ApiReceiptPrototype());
        //$('#dt-deposit-date').data("kendoDatePicker").value('');
        //$('#dt-clearance-date').data("kendoDatePicker").value('');

        ////$('#ChallanDropDownList').data("kendoDropDownList").dataSource.value('');
        //self.BindApiPaymentModeDropDownList();
    }

    self.Challan().ChallanTypeId.subscribe(function (item) {
        if (item == "2") {
            //self.HeaderText("Consumer Details");
            //self.RidLabelText("Consumer Id");
            //self.PropertyLabelText("Do you have Consumer Id?");
            //self.IsJalChallan();
        }
        else {
            //self.HeaderText("Property Details");
            //self.RidLabelText("Registration Id");
            //self.PropertyLabelText("Do you have Registration Id?");
            //$("#ReceiptKendoGrid").data("kendoGrid").hideColumn(0);
        }
        //self.DisplayReceiptColumn(item);
        //self.BindRidDropDownList(item);
    });

    self.BindRidDropDownList = function (typeId) {
        var filterType = (typeId == 1 ? "RID" : (typeId == 2 ? "Jal" : (typeId == 3 ? "GA" : (typeId == 4 ? "Employee" : "Other"))));
        jQuery("#Rid").kendoDropDownList({
            "change": self.RegistrationIdChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Challan/GetRegistrationIdListAsDataSource",
                        //"data": FilterChallanType
                        "data": { "TypeId": typeId, FilterType: filterType }
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.RegistrationIdChangeEvent = function (e) {
        e.preventDefault();
        var item = e.sender._cascadedValue;
        var challanTypeId = viewModel.Challan().ChallanTypeId();
        var actionType = viewModel.Challan().IsRegistered() == false ? "UnRegistered" : "Registered";

        if (item != undefined && item != '' && item != null) {
            Common.Ajax('GET', '/Common/GetApplicantDetailForChallanById', { ActionType: actionType, ChallanTypeId: challanTypeId, RegistrationId: item }, 'json', PropertyBindingSuccessHandler);
            function PropertyBindingSuccessHandler(response) {
                ko.mapping.fromJS(response, {}, viewModel.Challan);
                $('#SectorId').data("kendoDropDownList").value(response.SectorId);
                $('#BlockId').data("kendoDropDownList").value(response.BlockId);
                $('#DepartmentId').data("kendoDropDownList").value(response.DepartmentId);
                viewModel.Challan().IsRegistered("1");
                viewModel.Challan().PaymentMode("DD/Cash/Fund Transfer");
                //kendo.ui.progress(windowWidget, false);
            }
        }
        else {
            //kendo.ui.progress(windowWidget, false);
        }
    }


    self.BindReceiptHeadDropDownList = function () {
        jQuery("#ReceiptHeadDropDownList").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Common/GetChallanReceiptHeadAsDataSource",
                        //"data": FilterChallanType
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    }

    self.BindReceiptSubHeadDropDownList = function () {
        jQuery("#ReceiptSubHeadDropDownList").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetChallanReceiptSubHeadAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---",
            "cascadeFrom": "ReceiptHeadDropDownList", "cascadeFromField": "RefId"
        });
    }

    self.ExChallanChargeVM().SubheadId.subscribe(function () {
        self.ExChallanChargeVM().HeadName($('#ReceiptHeadDropDownList').data("kendoDropDownList").text());
        self.ExChallanChargeVM().SubHeadName($('#ReceiptSubHeadDropDownList').data("kendoDropDownList").text());
        //self.Challan().ReceiptHead($('#ReceiptHeadId').data("kendoDropDownList").text());
        //self.Challan().ReceiptSubHead($('#ReceiptSubHeadId').data("kendoDropDownList").text());
    });

    self.Receipt().ReceiptSubHeadId.subscribe(function () {
        self.Receipt().ReceiptHead($('#ReceiptHeadId').data("kendoDropDownList").text());
        self.Receipt().ReceiptSubHead($('#ReceiptSubHeadId').data("kendoDropDownList").text());
        //self.Challan().ReceiptHead($('#ReceiptHeadId').data("kendoDropDownList").text());
        //self.Challan().ReceiptSubHead($('#ReceiptSubHeadId').data("kendoDropDownList").text());
    });

    self.BindBankDropDownList = function () {
        jQuery("#BankDropDownList").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetBankListAsDataSource", } },
                //"transport": { "read": { "url": "http://BankApiUAT.mynoida.in/api/Receipt/GetBankDropDownList", } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "BankName", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    }

    self.BindBankBranchDropDownList = function () {
        jQuery("#BranchDropDownList").kendoDropDownList({
            "change": self.BranchDropDownListChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetBanksBranchListAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "BranchName", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---",
            "cascadeFrom": "BankDropDownList", "cascadeFromField": "BankId"
        });
    }

    self.BranchDropDownListChangeEvent = function (e) {
        e.preventDefault();
        var item = e.sender._cascadedValue;
        var bdl = e.sender.dataSource._data.find(x => x.BranchId == item);
        self.ExChallanVM().AccountNo(bdl.AccountNumber);
        self.ExChallanVM().IFSC(bdl.IFSCcode);
        self.ExChallanVM().BankCode(bdl.BanksBranchCode);
    }

    self.AddExChallanChargeAmount = function () {
        var charge = new ExApiChallanChargesPrototype();
        ko.mapping.fromJS(self.ExChallanChargeVM(), {}, charge);
        self.ExChallanVM().ChallanChargesVM.push(charge);
    };

    self.AddReceiptHeadAmount = function () {
        var tchalan = new ChallanReceiptPrototype();
        ko.mapping.fromJS(self.Receipt(), {}, tchalan);
        self.ReceiptHeadAmountList.push(tchalan);

        //var tchalan = new ChallanPrototype();
        //ko.mapping.fromJS(self.Challan(), {}, tchalan);
        //self.ReceiptHeadAmountList.push(tchalan);
    };

    self.RemoveExChallanHeadAmount = function (e) {
        self.ExChallanVM().ChallanChargesVM.remove(e);
    }

    self.RemoveReceiptHeadAmount = function (e) {
        self.ReceiptHeadAmountList.remove(e);
    }

    self.CreateExApiChallan = function () {
        var _url = self.ERPApiUrl();
        var url_extension = "api/Receipt/CreateChallan";
        var total = 0;
        $.each(self.ExChallanVM().ChallanChargesVM(), function () { total += parseFloat(this.Amount()) || 0; });
        self.ExChallanVM().TotalAmount(total);
        var lblToken = $('#lbl-token').val();
        //alert(lblToken);
        $.ajax({
            dataType: 'json',
            type: 'POST',
            contentType: 'application/json; charset=utf-8',
            headers: { 'Authorization': "bearer " + lblToken },
            //data: JSON.stringify(self.ExChallanVM()),
            data: ko.toJSON(self.ExChallanVM),
            url: (self.ERPApiUrl() + url_extension),
            success: function (response) {
                //alertify.alert("Jal Api Response", response);
                if (response.StatusCode == 200) {
                    //alertify.alert("Challan Info", "Challan updated successfully.", function () { window.location.reload(true); });
                    $("#divChallanBody").html(response.ChallanContent);
                    $('#divPrintChallan').modal('show');
                }
                else {
                    alertify.error("Challan is not updated, try again.");
                }
            },
            error: function (ajaxRequest, strError) {
                var respText = ajaxRequest.responseText;
                alertify.alert("Jal Api Response", ajaxRequest.responseText);
                //alertify.error("Network error, Please try again later.");
            }
        });
    }

    self.SaveChallan = function () {
        //var dataToPost = ko.toJSON({
        //    PartyMasterVM: self.VendorDetail,
        //    ProjectOrderVM: self.ProjectVM
        //});
        var eflag = self.Challan().IsEmployeeChallan() == "1" ? true : false;
        var rflag = self.Challan().IsRegistered() == "1" ? true : false;
        self.Challan().IsRegistered(rflag);
        self.Challan().IsEmployeeChallan(eflag);
        ko.mapping.fromJS(self.ReceiptHeadAmountList, {}, self.Challan().ChallanTransList);
        var request = $.ajax({
            url: '/Common/SaveAndGenerateChallan',
            data: ko.toJSON(self.Challan()),
            contentType: 'application/json; charset=utf-8',
            method: 'POST',
            type: 'POST',
            success: function (response) {
                if (response.ReturnType == "SUCCESS") {
                    //alertify.alert("Challan Info", "Challan updated successfully.", function () { window.location.reload(true); });
                    $("#divChallanBody").html(response.HtmlContent);
                    $('#divPrintChallan').modal('show');
                }
                else {
                    alertify.error("Challan is not updated, try again.");
                }
            },
            error: function () {
                alertify.error("Network Error, try again.");
            }
        });
    }

    self.GetChallanDetails = function () {
        var rdata = {
            "challanId": $('#txt-receipt-id').val(),
            "BankId": $('#txt-registration-id').val(),
            "Amount": $('#num-paid-amount').val()
        }
        var lblToken = $('#lbl-token').val();
        //alert(lblToken);
        $.ajax({
            dataType: 'json',
            type: 'POST',
            //contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
            contentType: 'application/json; charset=utf-8',
            headers: { 'Authorization': "bearer " + lblToken },
            data: JSON.stringify(rdata),
            url: 'http://103.145.36.151:89/api/Challan/InsertChallan',
            success: function (result) {
                alertify.alert("Jal Api Response", result);
                //$('#lbl-token').html(result.access_token);
            },
            error: function (ajaxRequest, strError) {
                var respText = ajaxRequest.responseText;
                alertify.alert("Jal Api Response", ajaxRequest.responseText);
                //alertify.error("Network error, Please try again later.");
            }
        });
    };

    self.GetPropertyPaymentInfoByRegistrationId = function () {
        $('#lbl-result').html('');
        self.PropertyPaymentList([]);
        var rdata = {
            "RegistrationId": self.ExChallanVM().Rid(),
            "DepartmentId": self.ExChallanVM().Department_Id()
        }
        var _url = self.ERPApiUrl() + "api/Receipt/GetPaymentInfoByRegistrationId";
        var lblToken = $('#lbl-token').val();
        $.ajax({
            dataType: 'json',
            type: 'POST',
            contentType: 'application/json; charset=utf-8',
            headers: { 'Authorization': "bearer " + lblToken },
            data: JSON.stringify(rdata),
            url: _url,
            success: function (result) {
                //ko.mapping.fromJS(self.PropertyPaymentList, {}, result);
                ko.mapping.fromJS(result, {}, self.PropertyPaymentList);

                //$('#lbl-result').html(result.access_token);
            },
            error: function (ajaxRequest, strError) {
                var respText = ajaxRequest.responseText;
                alertify.alert("Jal Api Response", ajaxRequest.responseText);
                //alertify.error("Network error, Please try again later.");
            }
        });
    }
    self.GetPropertyChallanReceiptByChallanId = function () {
        $('#lbl-result').html('');
        self.PropertyPaymentList([]);
        var rdata = {
            "ChallanId": self.ExChallanVM().ChallanId(),
            "DepartmentId": self.ExChallanVM().Department_Id()
        }
        var _url = self.ERPApiUrl() + "api/Receipt/GetChallanReceiptByChallanId";
        var lblToken = $('#lbl-token').val();
        $.ajax({
            dataType: 'json',
            type: 'POST',
            contentType: 'application/json; charset=utf-8',
            headers: { 'Authorization': "bearer " + lblToken },
            data: JSON.stringify(rdata),
            url: _url,
            success: function (result) {
                //ko.mapping.fromJS(self.PropertyPaymentList, {}, result);
                ko.mapping.fromJS(result, {}, self.PropertyPaymentList);

                //$('#lbl-result').html(result.access_token);
            },
            error: function (ajaxRequest, strError) {
                var respText = ajaxRequest.responseText;
                alertify.alert("Jal Api Response", ajaxRequest.responseText);
                //alertify.error("Network error, Please try again later.");
            }
        });
    }
    self.GetPropertyChallanByChallanNo = function () {
        $('#lbl-result').html('');
        self.PropertyPaymentList([]);
        var rdata = {
            "ChallanId": self.ExChallanVM().ChallanId(),
            "ChallanNo": self.ExChallanVM().ChallanId(),
            "DepartmentId": self.ExChallanVM().Department_Id()
        }
        var _url = self.ERPApiUrl() + "api/Receipt/GetGeneratedChallanByChallanNo";
        var lblToken = $('#lbl-token').val();
        $.ajax({
            dataType: 'json',
            type: 'POST',
            contentType: 'application/json; charset=utf-8',
            headers: { 'Authorization': "bearer " + lblToken },
            data: JSON.stringify(rdata),
            url: _url,
            success: function (result) {
                $("#divChallanBody").html(result);
                $('#divPrintChallan').modal('show');

                //$('#lbl-result').html(result);
            },
            error: function (ajaxRequest, strError) {
                var respText = ajaxRequest.responseText;
                alertify.alert("Jal Api Response", ajaxRequest.responseText);
                //alertify.error("Network error, Please try again later.");
            }
        });
    }

    self.GetNoidaPartyPayment = function () {
        $('#lbl-result').html('');
        self.PartyPaymentList([]);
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
                $('#txt-VoucherNo2').val(result.VoucherNo);
                $('#txt-Amount').val(result.ChequeAmount);
                $('#txt-ChequeNo').val(result.ChequeNo);
                $('#txt-ChequeDate').val(result.ChequeDate);
                $('#txt-BankName').val(result.BankName);
                $('#txt-BranchAddress').val(result.BranchAddress);
                $('#txt-IFSC').val(result.IFSC);
                $('#txt-AccountNo').val(result.AccountNo);
                $('#spn-AmountInWords').html(result.AmountInWords);
                ko.mapping.fromJS(result.PartyPaymentVoucherList, {}, self.PartyPaymentList);
            },
            error: function (ajaxRequest, strError) {
                var respText = ajaxRequest.responseText;
                alertify.alert("Jal Api Response", ajaxRequest.responseText);
                //alertify.error("Network error, Please try again later.");
            }
        });
    }
    //divChallanBody
    self.PrintChallan = function () {
        var contents = document.getElementById("divChallanBody").innerHTML;
        var frame1 = document.createElement('iframe');
        frame1.name = "frame1";
        frame1.style.position = "absolute";
        frame1.style.top = "-1000000px";
        document.body.appendChild(frame1);
        var frameDoc = frame1.contentWindow ? frame1.contentWindow : frame1.contentDocument.document ? frame1.contentDocument.document : frame1.contentDocument;
        frameDoc.document.open();
        frameDoc.document.write('<style>.td-amount {padding-right: 30px;}#lbl-result {padding: 5px;font-size:10pt;}#authorityChallan {border: 1px solid black;padding: 5px;} .h4-dept{margin-top:0px; margin-bottom:0px;}.h4-noida{margin-bottom:2px;}</style>');
        frameDoc.document.write('</head><body style="font-size:10pt;">');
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

    self.FilterRegistrationId = function () {
        return { Rid: 0 };
    }

}




