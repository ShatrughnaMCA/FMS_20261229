var PaymentVVM = function () {
    self = this;
    self.ProductCode = ko.observable();
    self.ClientCode = ko.observable();
    self.UserName = ko.observable();
    self.Password = ko.observable();
    self.TransationId = ko.observable();
    self.Amount = ko.observable();
    self.AuthenticationKey = ko.observable();
    self.AuthenticationIV = ko.observable();
    self.SuccessUrl = ko.observable();
    self.FailureUrl = ko.observable();
    self.FirstName = ko.observable();
    self.LastName = ko.observable();
    self.Email = ko.observable();
    self.Address = ko.observable();
    self.MobileNo = ko.observable();
    self.ProgramId = ko.observable();
    self.GatewayUrl = ko.observable();
}
var ChallanVVM = function () {
    self = this;
    self.Id = ko.observable();
    self.PropPayUID = ko.observable();

    self.Rid = ko.observable();
    self.Department_Id = ko.observable();
    self.Dept_Id = ko.observable();
    self.Branch_Id = ko.observable();
    self.Bank_Id = ko.observable();
    self.Sector_Id = ko.observable();
    self.Block_Id = ko.observable();
    self.Created_By = ko.observable();
    self.Modified_By = ko.observable();
    self.ServiceRequestNo = ko.observable();
    self.ReceiptHeadId = ko.observable();
    self.ReceiptSubHeadId = ko.observable();
    self.ActionTypeId = ko.observable();
    self.ReturnTypeId = ko.observable();
    self.PropertyId = ko.observable();
    self.PropertyTypeId = ko.observable();
    self.EmployeeCode = ko.observable();
    self.ChallanTypeId = ko.observable();
    self.TypeId = ko.observable();

    //ChallanTran
    self.Challan_Master_Id = ko.observable();
    self.Head_Id = ko.observable();
    self.Subhead_Id = ko.observable();
    self.Amount = ko.observable();

    self.Challan_Id = ko.observable();
    self.BankName = ko.observable();
    self.BranchName = ko.observable();
    self.Allottee = ko.observable();
    self.Content = ko.observable();
    self.DepartmentName = ko.observable();
    self.Plot_No = ko.observable();
    self.Address = ko.observable();
    self.Mobile_No = ko.observable();
    self.Email = ko.observable();
    self.Account_Number = ko.observable();
    self.PAN = ko.observable();
    self.GST_No = ko.observable();
    self.PropertyNo = ko.observable();
    self.IFSCCode = ko.observable();
    self.ActionType = ko.observable();
    self.ReturnType = ko.observable();
    self.FilterType = ko.observable();
    self.ReferenceType = ko.observable();
    self.ReferenceId = ko.observable();
    self.ApplicantType = ko.observable();
    self.NonEmployeeRefId = ko.observable();

    self.Sector = ko.observable();
    self.Block = ko.observable();
    self.ReceiptHead = ko.observable();
    self.ReceiptSubHead = ko.observable();
    self.HtmlContent = ko.observable();
    self.ReferenceNo = ko.observable();
    self.ReceivedBank = ko.observable();
    self.ReceivedOrg = ko.observable();
    self.ChequeNumber = ko.observable();
    self.EmployeeName = ko.observable();
    self.ConsumerNumber = ko.observable();
    self.BillStartDate = ko.observable();
    self.BillEndDate = ko.observable();

    self.Is_Verified = ko.observable();
    self.Is_Active = ko.observable();
    self.IsPropertyFunctional = ko.observable();
    self.IsLeaseDeadDone = ko.observable();
    self.IsMortgaged = ko.observable();
    self.IsOneTimeLeasePaid = ko.observable();
    self.IsTotalPremiumPaid = ko.observable();
    self.IsInstallmentPaid = ko.observable();
    self.IsLeaserentPaid = ko.observable();
    self.IsRentDuesPaid = ko.observable();
    self.IsDuesExist = ko.observable();
    self.IsPartialChallan = ko.observable();
    self.IsHistoricalData = ko.observable();
    self.IsJalDuesPaid = ko.observable();
    self.IsAllotteeGST = ko.observable();
    self.IsGSTNo = ko.observable(false);
    self.IsRegistered = ko.observable(false);

    self.Generate_Date = ko.observable();
    self.Created_Date = ko.observable();
    self.Modified_Date = ko.observable();
    self.LeaseRentDueDate = ko.observable();
    self.InstallmentDueDate = ko.observable();
    self.DuesUptoDate = ko.observable();
    self.ChequeDate = ko.observable();
    self.PayDueDate = ko.observable();
    self.StartDate = ko.observable();
    self.EndDate = ko.observable();
    self.LeaseDeedDate = ko.observable();

    self.HeadAmount = ko.observable();
    self.PartialAmount = ko.observable();
    self.PaymentMode = ko.observable();
}

var OnlinePayment = function () {
    var self = this;
    self.IsReadonly = ko.observable(false);
    self.RidLabelText = ko.observable("Registration Id");
    self.Challan = ko.observable(new ChallanVVM());
    self.GetChallanDetail = function () {
        var id = self.Challan().Challan_Id();
        var test = $("#ChallanId").val();
        if (id != "" && id != undefined) {
            $.ajax({
                dataType: 'json',
                type: 'Post',
                contentType: 'application/json; charset=utf-8',
                //data: JSON.stringify({ Challan_Id: 800004461, Challan_Master_Id: 800004461 }),
                data: JSON.stringify({ Challan_Id: id, Challan_Master_Id: id }),
                url: '/Challan/GetOnlinePaymentChallanById',
                success: function (result) {
                    if (result != null) {
                        if (result.PaymentMode == "Online") {
                            ko.mapping.fromJS(result, {}, self.Challan);
                            $("#divChallanContent").html(result.HtmlContent);
                            $('.lbl-paymentmode').html('Online Payment');
                            $('#BankId').data("kendoDropDownList").value(result.Bank_Id);
                            $('.td-apl').css("padding-left", "25px");
                        }
                        else {
                            alertify.error("This is offline challan.");
                        }
                        //displayChallan(id);
                    }
                    else {
                        alertify.error("Provider failed to create challan, try again.");
                    }

                },
                error: function (ajaxRequest, strError) {
                    var respText = ajaxRequest.responseText;
                    alertify.error("Network Error, please try again later.");
                }
            });
        }
    }

    self.ViewChallan = function () {
        var status = $('#div-challan-content').css("display");
        if (status == "none") {
            $('.btn-cancel').val("Hide Challan");
            $('#div-challan-content').show();
        }
        else {
            $('.btn-cancel').val("View Challan");
            $('#div-challan-content').css("display","none");
        }
    }

    self.PayChallanOnline = function () {
            self.Challan().HtmlContent("");
            var bankid = self.Challan().Bank_Id();
        var challanId = self.Challan().Challan_Id();
        if (bankid == "" || bankid == undefined) {
            Common.DisplayError("Please select Bank");
            return false;
        }
        if (challanId == "" || challanId == undefined) {
            Common.DisplayError("Please enter cahllan Number");
            return false;
        }
        if (bankid == "7" || bankid == "50") {
            
                $.ajax({
                    dataType: 'json',
                    type: 'Post',
                    method: 'Post',
                    //contentType: 'application/json; charset=utf-8',
                    //data: JSON.stringify({ model: self.Challan() }),
                    data: self.Challan(),
                    url: '/Challan/PayOnlineChallanById',
                    success: function (result) {
                        if (result != null) {
                            if (bankid == "7") {
                                window.location.href = result.HtmlPayForm;
                            }
                            if (bankid == "50") {
                                $('#pgpage').html(result.HtmlPayForm);
                                $('form').submit();
                            }
                        }
                        else {
                            alertify.error("Provider failed to pay challan, try again.");
                        }
                    },
                    error: function (ajaxRequest, strError) {
                        var respText = ajaxRequest.responseText;
                        //alert(ajaxRequest.responseText);
                        //$('#pgpage').html(ajaxRequest.responseText);
                        //$('form').submit();
                        alertify.error("Network Error, please try again later.");
                    }
                });
            }
        
    }
}

jQuery(function () {
    jQuery("#BankId").kendoDropDownList({
        "change": BankChangeEvent,
        //"dataSource": {
        //    "type": "aspnetmvc-ajax",
        //    "transport": { "read": { "url": "/Challan/GetBankListForPayment", } },
        //    "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
        //    "schema": { "data": "Data", "total": "Total" }
        //},
        dataSource: [
            { Text: "CANARA BANK", Id: "7" },
            { Text: "HDFC BANK", Id: "50" }
        ],
        "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
    });
});

//jQuery(function () {
//    jQuery("#ReceiptHeadAmountKendoGrid").kendoGrid({
//        //"dataBound": ChallanGridEvent,
//        "columns": [
//            { "title": "Id", "headerAttributes": { "data-field": "Id", "data-title": "Id" }, "hidden": true, "field": "Id", "encoded": true },
//            { "title": "Rid", "headerAttributes": { "data-field": "Rid", "data-title": "Rid" }, "hidden": true, "field": "Rid", "encoded": true },
//            //{ "title": "Applicant", "headerAttributes": { "data-field": "Allottee", "data-title": "Applicant" }, "field": "Allottee", "encoded": true },
//            { "title": "Receipt Head Id", "headerAttributes": { "data-field": "ReceiptHeadId", "data-title": "Receipt Head Id" }, "hidden": true, "field": "ReceiptHeadId", "encoded": true },
//            { "title": "Receipt Sub Head Id", "headerAttributes": { "data-field": "ReceiptSubHeadId", "data-title": "Receipt Sub Head Id" }, "hidden": true, "field": "ReceiptSubHeadId", "encoded": true },
//            //{ "title": "Receipt Head", "headerAttributes": { "data-field": "ReceiptHead", "data-title": "Receipt Head" }, "field": "ReceiptHead", "encoded": true },
//            { "title": "Receipt Sub Head", "headerAttributes": { "data-field": "ReceiptSubHead", "data-title": "Receipt Sub Head" }, "footerTemplate": "\u003cdiv\u003eTotal Amount(₹) :-\u003c/div\u003e", "field": "ReceiptSubHead", "encoded": true },
//            //{ "title": "Dues Amount(₹)", "attributes": { "style": "text-align:right; " }, "footerAttributes": { "style": "text-align:right; " }, "headerAttributes": { "style": "text-align:right; ", "data-field": "Amount", "data-title": "Dues Amount(₹)", "data-aggregates": "sum" }, "footerTemplate": "\u003cdiv\u003e\u003ci class=\u0027fa fa-inr\u0027\u003e\u003c/i\u003e #= kendo.toString(sum, \u0027n\u0027) #\u003c/div\u003e", "field": "Amount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"] },
//            { "title": "Head Amount(₹)", "attributes": { "style": "text-align:right; " }, "footerAttributes": { "style": "text-align:right; " }, "headerAttributes": { "style": "text-align:right; ", "data-field": "HeadAmount", "data-title": "Head Amount(₹)", "data-aggregates": "sum" }, "footerTemplate": "\u003cdiv\u003e\u003cspan class=\u0027fa fa-rupee\u0027\u003e\u003c/span\u003e #= kendo.toString(sum, \u0027n\u0027) #\u003c/div\u003e", "field": "HeadAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"] },
//            //{ "title": "Action", "headerAttributes": { "data-field": "Id", "data-title": "Action" }, "width": "110px", "template": "#if(IsDuesExist==true){#\u003cspan\u003e\u003c/span\u003e#}else{#\u003ca class=\u0027hyperlink\u0027 onclick=\u0027javascript:RemoveChallanDetails(this);\u0027style=\u0027color:blue;\u0027\u003eRemove\u003c/a\u003e#}#", "field": "Id", "sortable": false, "filterable": false, "encoded": true }
//        ],
//        "resizable": true, "scrollable": false, "messages": { "noRecords": "No records available." }, "autoBind": true,
//        "dataSource": {
//            "type": (function () { if (kendo.data.transports['aspnetmvc-ajax']) { return 'aspnetmvc-ajax'; } else { throw new Error('The kendo.aspnetmvc.min.js script is not included.'); } })(),
//            "transport": { "read": { "url": "/Challan/GetPayableAmountListAsDataSource", "data": FilterRegistrationIdParam }, "prefix": "" },
//            "serverPaging": true, "serverSorting": true, "serverFiltering": true, "serverGrouping": true, "serverAggregates": true,
//            "aggregate": [
//                { "field": "HeadAmount", "aggregate": "sum" },
//                { "field": "Amount", "aggregate": "sum" }
//            ],
//            "filter": [],
//            "schema": {
//                "data": "Data", "total": "Total", "errors": "Errors",
//                "model": {
//                    "id": "Id",
//                    "fields": {
//                        "Id": { "type": "number" },
//                        "Rid": { "type": "number", "defaultValue": null },
//                        //"Allottee": { "type": "string" },
//                        "ReceiptHeadId": { "type": "number", "defaultValue": null },
//                        "ReceiptSubHeadId": { "type": "number", "defaultValue": null },
//                        //"ReceiptHead": { "type": "string" },
//                        "ReceiptSubHead": { "type": "string" },
//                        //"Amount": { "type": "number", "defaultValue": null },
//                        "HeadAmount": { "type": "number", "defaultValue": null },
//                        //"Id": { "type": "number" }
//                    }
//                }
//            }
//        }
//    });
//});

//function FilterRegistrationIdParam() {
//    return {
//        Challan_Id: 800004461,
//        Challan_Master_Id: 800004461
//    }
//}

//function displayChallan(id) {
//    if (id != "" && id != undefined) {
//        $.ajax({
//            dataType: 'json',
//            type: 'Post',
//            contentType: 'application/json; charset=utf-8',
//            //data: JSON.stringify({ Challan_Id: 800004461, Challan_Master_Id: 800004461 }),
//            data: JSON.stringify({ Challan_Id: id, Challan_Master_Id: id }),
//            url: '/Challan/GetOnlinePaymentChallanById',
//            success: function (result) {
//                if (result != null) {
//                    $("#divChallanContent").html(result.HtmlContent);
//                    $('.lbl-paymentmode').html('Online Payment');
//                    $('.td-apl').css("padding-left", "25px")
//                }
//                else {
//                    alertify.error("Provider failed to create challan, try again.");
//                }

//            },
//            error: function (ajaxRequest, strError) {
//                var respText = ajaxRequest.responseText;
//                alertify.error("Network Error, please try again later.");
//            }
//        });
//    }
    
//}

function BankChangeEvent() {
    if ($('#BankId').val() == "" || $('#BankId').val() == undefined) {
        $('.lbl-bankname').html("Net Banking");
    }
    else {
        $('.lbl-bankname').html($('#BankId').data("kendoDropDownList").text());
        $('#BankName').html($('#BankId').data("kendoDropDownList").text());
        viewModel.Challan().BankName($('#BankId').data("kendoDropDownList").text());
        viewModel.Challan().Amount($('.td-total-amount').text());
    }
}

//function SearchChallan() {
//    var id = $('#ChallanId').val();
//    if (id == "" || id == undefined) {

//    }
//    else {
//        displayChallan(id);
//    }
//}