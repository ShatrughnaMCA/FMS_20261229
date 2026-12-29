var ChallanPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.Rid = ko.observable();
    self.Department_Id = ko.observable();
    self.Challan_Id = ko.observable();
    self.Sector_Id = ko.observable();
    self.Block_Id = ko.observable();
    self.Plot_No = ko.observable();
    self.Allottee = ko.observable();
    self.Address = ko.observable();
    self.Mobile_No = ko.observable();
    self.Email = ko.observable();
    self.Content = ko.observable();
    self.Generate_Date = ko.observable();
    self.Bank_Id = ko.observable();
    self.Branch_Id = ko.observable();
    self.Account_Number = ko.observable();
    self.PAN = ko.observable();
    self.GST_No = ko.observable();
    self.Is_Verified = ko.observable();
    self.Is_Active = ko.observable();
    self.Created_By = ko.observable();
    self.Created_Date = ko.observable();
    self.Modified_By = ko.observable();
    self.Modified_Date = ko.observable();
    self.ServiceRequestNo = ko.observable();
    self.ChallanTypeId = ko.observable();
    self.IFSCCode = ko.observable();
    self.Sector = ko.observable();
    self.Block = ko.observable();
    self.ChallanType = ko.observable();
    self.DepartmentName = ko.observable();
    self.Division = ko.observable();
    self.BankName = ko.observable();
    self.BranchName = ko.observable();
    self.Comment = ko.observable();
    self.ReceivedFrom = ko.observable();

    self.ReceivedFromOrg = ko.observable();
    self.ChequeNumber = ko.observable();
    self.ChequeDate = ko.observable();
    self.TotalAmount = ko.observable();
    self.CategoryTypeId = ko.observable();
    self.PaymentMode = ko.observable();
    self.OldChallanId = ko.observable();
    self.BankAccountNumber = ko.observable();
    self.TransactionId = ko.observable();
    self.ReceiptNumber = ko.observable();
    self.IsEditChallan = ko.observable();
    self.FormNumber = ko.observable();
    self.CreatedUser = ko.observable();
    self.ChequeAmount = ko.observable();

    self.DivisionId = ko.observable();
    self.VendingZoneId = ko.observable();
    self.EventId = ko.observable();
    self.SchemeId = ko.observable();
    self.ControlNo = ko.observable();
    self.JalChallanId = ko.observable();
    self.ConsumerNo = ko.observable();
    self.Connection = ko.observable();
    self.BillPeriod = ko.observable();
    self.PipeSize = ko.observable();
    self.PropertyType = ko.observable();
    self.Description = ko.observable();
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

    self.TransactionHeadList = ko.observableArray([]);

    self.UserRefId = ko.observable();

    self.Declaration = ko.observable("We hereby declare that all the above informations are correct to the best of our knowledge. In case of false or misleading information, we would be liable for it.");
};

var ReceiptPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.RId = ko.observable();
    self.ChallanMasterId = ko.observable();
    self.ReceiptHeadId = ko.observable();
    self.ReceiptSubHeadId = ko.observable();
    self.LedgerId = ko.observable();
    self.HeadAmount = ko.observable();
    self.TDS = ko.observable();
    self.CGST = ko.observable();
    self.SGST = ko.observable();
    self.IGST = ko.observable();
    self.Debit = ko.observable();
    self.Credit = ko.observable();
    self.EmployeeId = ko.observable();
    self.EmployeeCode = ko.observable();
    self.EmployeeName = ko.observable();
    self.ReferenceId = ko.observable();
    self.Remarks = ko.observable();
    self.IsActive = ko.observable();
    self.CreatedBy = ko.observable();
    self.CreatedDate = ko.observable();
    self.ModifiedBy = ko.observable();
    self.ModifiedDate = ko.observable();
      
    self.ReceiptHead = ko.observable();
    self.ReceiptSubHead = ko.observable();
    self.ActionType = ko.observable();
    self.ActionTypeId = ko.observable();
};     

var ChallanMasterVVM = function () {
    var self = this;
    self.ChallanVM = ko.observable(new ChallanPrototype());
    self.ReceiptVM = ko.observable(new ReceiptPrototype());
      
    self.ReceiptHeadAmountList = ko.observableArray([]);

    self.ApproverOptionDropDownList = ko.observableArray(
        [
            { Text: "APPROVE", Value: 1 },
            { Text: "REJECT", Value: 2 } 
        ]
    );
     
    self.InitializeEditChallanPage = function (id) {
        self.BindReceiptHeadDropDownList();
        self.BindReceiptSubHeadDropDownList();

        self.GetChallanInfoDetailById(id);
    };

    self.BindReceiptHeadDropDownList = function () {
        jQuery("#ReceiptHeadId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Common/GetChallanReceiptHeadAsDataSource"
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindReceiptSubHeadDropDownList = function () {
        jQuery("#ReceiptSubHeadId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetChallanReceiptSubHeadAsDataSource" } },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---",
            "cascadeFrom": "ReceiptHeadId", "cascadeFromField": "RefId"
        });
    };

     
    self.GetChallanInfoDetailById = function (id) {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/Challan/GetChallanInfoDetailById',
            data: { Challan_Id: id },
            contentType: 'application/json; charset=utf-8',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.ChallanVM);
                ko.mapping.fromJS(response.TransactionHeadList, {}, self.ReceiptHeadAmountList);
                self.ShowAndHideReceiptKendoGridColumn(response.ChallanTypeId);
            },
            error: function (textStatus, errorThrown) {
                alertify.error("Network Error, try again later.").dismissOthers();
            }
        });
    };

    self.ShowAndHideReceiptKendoGridColumn = function (challanType) {
        if (challanType == 4) {
            $("#ReceiptKendoGrid").data("kendoGrid").showColumn(0);
        }
        else {
            var d = $("#ReceiptKendoGrid").data("kendoGrid");
            if (d != undefined) {
                $("#ReceiptKendoGrid").data("kendoGrid").hideColumn(0);
            }
        }
    };

    self.TotalChallanAmount = ko.computed(function () {
        var _receipt = self.ReceiptHeadAmountList();
        var _total = 0;
        var _cgst = 0;
        var _sgst = 0;
        var _igst = 0;
        if (_receipt != undefined && _receipt.length > 0) {
            $.each(_receipt, function (index) {
                _total = parseInt(_total) + parseInt(_receipt[index].HeadAmount());
                //var cgst = _receipt[index].CGST();
                //var sgst = _receipt[index].SGST();
                //var igst = _receipt[index].IGST();
                //cgst = isNaN(Number(cgst)) ? 0 : Number(_receipt[index].CGST());
                //sgst = isNaN(Number(sgst)) ? 0 : Number(_receipt[index].SGST());
                //igst = isNaN(Number(igst)) ? 0 : Number(_receipt[index].IGST());
                //_cgst = parseInt(_cgst) + parseInt(cgst);
                //_sgst = parseInt(_sgst) + parseInt(sgst);
                //_igst = parseInt(_igst) + parseInt(igst);
            });
            self.ChallanVM().TotalAmount(_total);
        }

        return parseInt(_total);// + parseInt(_cgst) + parseInt(_sgst) + parseInt(_igst);
    });

    self.TotalAmountInWords = ko.pureComputed(function () {
        if (self.TotalChallanAmount() == "" || self.TotalChallanAmount() == undefined || self.TotalChallanAmount() == null) {
            return "";
        }
        else {
            return UtilityJS.INRInWords(self.TotalChallanAmount()) + " Only";
        } 
    });
    
    self.AddReceiptHeadAmount = function (e) {
        var _rvm = self.ReceiptVM();
        if (_rvm.ReceiptHeadId() == undefined || _rvm.ReceiptHeadId() == "") {
            alertify.error("Please select Receipt Type");
            return false;
        }
        else if (_rvm.ReceiptSubHeadId() == undefined || _rvm.ReceiptSubHeadId() == "") {
            alertify.error("Please select Receipt Head");
            return false;
        }
        else if (_rvm.HeadAmount() == undefined || _rvm.HeadAmount() == "") {
            alertify.error("Please Enter Head Amount");
            return false;
        }
        else {
            var _receipt = self.ReceiptHeadAmountList();
            var flag = true;
            
            if (_receipt != undefined && _receipt.length > 0) {
                $.each(_receipt, function (index) {
                    if (self.ReceiptVM().ReceiptSubHeadId() == _receipt[index].ReceiptSubHeadId()) {
                        if (_receipt[index].ActionTypeId() == 1 || _receipt[index].ActionTypeId() == 2) {
                            flag = false;
                        } 
                    }
                });
            }
            if (flag) {   
                self.ReceiptVM().ActionTypeId(2);
                self.ReceiptVM().ReceiptHead($('#ReceiptHeadId').data("kendoDropDownList").text());
                self.ReceiptVM().ReceiptSubHead($('#ReceiptSubHeadId').data("kendoDropDownList").text());

                var receipt = new ReceiptPrototype();
                ko.mapping.fromJS(self.ReceiptVM(), {}, receipt);
                self.ReceiptHeadAmountList.push(receipt);
                self.ReceiptVM(new ReceiptPrototype());
                $('#ReceiptHeadId').data("kendoDropDownList").value('');
                $('#ReceiptSubHeadId').data("kendoDropDownList").value('');
            }
            else {
                alertify.alert("RECEIPT TRANSACTION", $('#ReceiptSubHeadId').data("kendoDropDownList").text() + " already added.");
            }
        }
    };

    self.RemoveReceiptHead = function (data) {
        if (data != null && data != undefined) {
            if (self.ReceiptHeadAmountList != null && self.ReceiptHeadAmountList != undefined) {
                if (data.ActionTypeId() == 2) {
                    self.ReceiptHeadAmountList.remove(data);
                }
                else if (data.ActionTypeId() == 1) {
                    data.ActionTypeId(0);
                }
                else if (data.ActionTypeId() == 0) {
                    data.ActionTypeId("1");
                } 
            }
        }
    };


    self.SubmitChallanTransaction = function () {
        if ($("#challan-content-area").validationEngine('validate', { validateNonVisibleFields: false })) {
            var url = '/Challan/UpdateChallanReceiptDetailById';
            //ko.mapping.fromJS(self.ChallanVM().TransactionHeadList, {}, self.ReceiptHeadAmountList);
            self.ChallanVM().TransactionHeadList = self.ReceiptHeadAmountList;
            var dataToPost = ko.toJSON(self.ChallanVM);
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.SaveChallanSuccessResponse);
        }
        else {
            $("#challan-content-area").validationEngine({});
        }
    };

    self.SaveChallanSuccessResponse = function (response) {
        if (response != null) {
            alertify.message("Challan updated successfully.");
            //window.location.reload(true);
        }
        else {
            alertify.error("Network Error, try again later");
        }
    };

    //self.CancelData = function () {
    //    window.location.href = "/Challan/DownloadAuthorityChallan?challanId=800437949"
    //};

};

  

