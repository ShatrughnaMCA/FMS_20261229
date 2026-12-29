var WorkAndSupplyOrderPrototype = function () {
    var self = this;
    self.OrderId = ko.observable();
    self.DepartmentId = ko.observable();
    self.DivisionId = ko.observable();
    self.WorkCodeId = ko.observable();
    self.OrderTypeId = ko.observable(2);
    self.JobNo = ko.observable();
    self.SupplyOrderName = ko.observable();

    self.Description = ko.observable();
    self.OrderDate = ko.observable();
    self.StartDate = ko.observable();
    self.EndDate = ko.observable();
    self.CompletionDate = ko.observable();
    self.EstimatedAmount = ko.observable();
    self.VariationAmount = ko.observable();
    self.OrderAmount = ko.observable();
    self.EMDAmount = ko.observable();
    self.EPFAmount = ko.observable();
    self.ESIAmount = ko.observable();
    self.PartyId = ko.observable();
    self.ApproverI = ko.observable();
    self.ApproverII = ko.observable();
    self.ApproverIII = ko.observable();
    self.IsActive = ko.observable(1);
    self.StatusId = ko.observable(1);
    self.ApproverId = ko.observable();
    self.ApprovalDate = ko.observable();
    self.Remarks = ko.observable();
    self.FinancialYearCode = ko.observable("2024-25");
    self.CreatedBy = ko.observable();
    self.CreatedDate = ko.observable();
    self.ModifiedBy = ko.observable();
    self.ModifiedDate = ko.observable();

    self.InvoiceCode = ko.observable();
    self.SanctionBy = ko.observable('SM');
    self.SanctionOfficer = ko.observable();
    self.OrderCode = ko.observable();
    self.OrderNo = ko.observable();
    self.SanctionDate = ko.observable();
    self.GISurl = ko.observable();
    self.TaxableAmount = ko.observable();
    self.GSTAmount = ko.observable();
    //self.GrossAmount = ko.observable();
    self.GrossAmount = ko.pureComputed({
        read: function () {
            var boq = (self.TaxableAmount() == undefined || self.TaxableAmount() == "") ? 0 : self.TaxableAmount();
            var cr = (self.GSTAmount() == undefined || self.GSTAmount() == "") ? 0 : self.GSTAmount();
            var vrn = (self.VariationAmount() == undefined || self.VariationAmount() == "") ? 0 : self.VariationAmount();
            var val = (parseFloat(boq) + parseFloat(cr));
            if (isNaN(val))
                val = 0;
            return val.toFixed(2);
        },
        write: function (value) {
        },
        owner: this
    });

    self.ApprovedBudget = ko.observable();
    self.RevisedBudget = ko.observable();
    self.BudgetAmount = ko.observable();
    self.BalanceAmount = ko.observable();
    self.EstimatedBalance = ko.observable();

    self.OrderType = ko.observable();
    self.Department = ko.observable();
    self.Division = ko.observable();
    self.PartyName = ko.observable();
    self.PartyCode = ko.observable();
    self.WorkCode = ko.observable();
    self.WorkCodeDescription = ko.observable();
    self.UserRefId = ko.observable();

    self.TenderDocPath = ko.observable();
    self.BOQDocPath = ko.observable();
    self.OrderDocPath = ko.observable();

    self.ActionType = ko.observable();
    self.ReturnType = ko.observable();
    self.DivisionCode = ko.observable();
    self.OrderTypeCode = ko.observable("WO");
}

var WorkSupplyOrderVVM = function () {
    var self = this;
    self.OrderVM = ko.observable(new WorkAndSupplyOrderPrototype());

    self.ActivePage = ko.observable("WorkOrder");
    self.HeaderLabelText = ko.observable("Work/Supply Order");
    self.BondLabelText = ko.observable("Contract Bond No");
    self.ActionType = ko.observable();
    self.IsOrderDocumentUploaded = ko.observable();

    self.CBPartyName = ko.observable();
    self.CBPartyCode = ko.observable();
    self.PartyName = ko.observable();
    self.PartyCode = ko.observable();
    //
    self.UserRefId = ko.observable();

    self.ContractBondList = ko.observableArray([]);

    self.BondTypeDropDownList = ko.observableArray(
        [
            { Text: "WORK ORDER", Value: 2 },
            { Text: "SUPPLY ORDER", Value: 3 },
            { Text: "LABOUR PAYMENT", Value: 7 },
            { Text: "PERSONAL IMPREST", Value: 8 },
            { Text: "ELECTRICITY BILL", Value: 9 },
            { Text: "CNG/PETROL/DIESEL", Value: 10 },
            { Text: "CONSULTANCY", Value: 11 },
            { Text: "COMMUNITY HALL", Value: 12 },
            { Text: "TENDER/EMD REFUND", Value: 13 },
            { Text: "EOI", Value: 4 },
            { Text: "MOU", Value: 5 },
            { Text: "OTHER", Value: 6 },

        ]
    );

    self.SanctionOfficerDropDownList = ko.observableArray(
        [
            { Text: "SENIOR MANAGER", Value: 'SM' },
            { Text: "ASST. GENERAL MANAGER", Value: 'AGM' },
            { Text: "DEPUTY GENERAL MANAGER", Value: 'DGM' },
            { Text: "GENERAL MANAGER", Value: 'GM' },
            { Text: "DIRECTOR", Value: 'D' },
            { Text: "DEPUTY DIRECTOR", Value: 'DD' },
            { Text: "ASST. DIRECTOR", Value: 'AD' },
            { Text: "SPO", Value: 'SPO' },
            { Text: "OSD", Value: 'OSD' },
            { Text: "DCEO", Value: 'DCEO' },
            { Text: "ACEO", Value: 'ACEO' },
            { Text: "CEO", Value: 'CEO' }
        ]
    );


    self.InitializeManageWorkSupplyOrderPage = function () {
        self.ActivePage("ManageContractBond");
        self.OrderVM().OrderTypeId(2);
        self.OrderVM().OrderType("Work Order");
        self.HeaderLabelText("Work/Supply Order");

        self.InitializeKendoPopupWindow();//
        self.BindDivisionComboBox();
        self.BindBondTypeDropDownList();
        self.BindFinancialYearDropDownList();
        self.BindPartyComboBox();
        self.BindContractBondComboBox();

        self.BindContractBondKendoGrid();
    }

    self.InitializeWorkSupplyOrderPage = function (id) {
        self.ActivePage("WorkOrder");
        self.OrderVM().OrderTypeId(2);
        self.OrderVM().OrderType("Work Order");
        self.HeaderLabelText("Work/Supply Order");

        self.BindCurrentFinancialYear();
        self.BindSanctionOfficerDropDownList();
        self.BindDivisionComboBox();
        self.BindWorkCodeComboBox();
        self.BindPartyComboBox();
        self.BindApproverComboBox();

        if (id != undefined && id != "" && id != null && id > 0) {
            self.ActionType("EDIT");
            //self.GetWorkSupplyOrderDetailById(id);
        }
        else {
            self.ActionType("ADD");
        }
    }

    //self.InitializeWorkSupplyOrderDetailPage = function (id) {
    //    self.ActivePage("WorkOrderDetail");
    //    self.OrderVM().OrderTypeId(2);
    //    self.OrderVM().OrderType("Work Order");
    //    self.HeaderLabelText("Work/Supply Order");
    //    self.ActionType("VIEW");
    //    self.GetWorkSupplyOrderDetailById(id);
    //}

    self.BindCurrentFinancialYear = function () {
        $.get("/Common/GetFinanialYearListAsDataSource", function (data, status) {
            var currentFY = data.Data.find(x => x.IsCurrentFinancialYear == true).FYYearCode;
            var fyIndex = data.Data.findIndex(x => x.IsCurrentFinancialYear == true);
            self.OrderVM().FinancialYearCode(currentFY);
        });
    }

    self.OrderVM().OrderTypeId.subscribe(function (item) {
        if (item == 2) {
            self.HeaderLabelText("Work Order");
            self.BondLabelText("Work Order");
            self.OrderVM().OrderType("Work Order");
            self.OrderVM().OrderTypeCode("WO");
        }
        else if (item == 3) {
            self.HeaderLabelText("Supply Order");
            self.BondLabelText("Supply Order");
            self.OrderVM().OrderType("Supply Order");
            self.OrderVM().OrderTypeCode("SO");
        }
        else if (item == 4) {
            self.HeaderLabelText("Work Order");
            self.BondLabelText("Work Order");
            self.OrderVM().OrderType("Work Order");
            self.OrderVM().OrderTypeCode("EOI");
        }
        else if (item == 5) {
            self.HeaderLabelText("Work Order");
            self.BondLabelText("Work Order");
            self.OrderVM().OrderType("Work Order");
            self.OrderVM().OrderTypeCode("MOU");
        }
        else if (item == 7) {
            self.HeaderLabelText("LABOUR PAYMENT");
            self.BondLabelText("LABOUR PAYMENT");
            self.OrderVM().OrderType("LABOUR PAYMENT");
            self.OrderVM().OrderTypeCode("LABOUR-PAYMENT");
        }
        else if (item == 8) {
            self.HeaderLabelText("PERSONAL IMPREST");
            self.BondLabelText("PERSONAL IMPREST");
            self.OrderVM().OrderType("PERSONAL IMPREST");
            self.OrderVM().OrderTypeCode("PI");
        }
        else if (item == 9) {
            self.HeaderLabelText("ELECTRICITY BILL");
            self.BondLabelText("ELECTRICITY BILL");
            self.OrderVM().OrderType("ELECTRICITY BILL");
            self.OrderVM().OrderTypeCode("ELECTRIC-BILL");
        }
        else if (item == 10) {
            self.HeaderLabelText("CNG/PETROL/DIESEL EXPENSE");
            self.BondLabelText("CNG/PETROL/DIESEL");
            self.OrderVM().OrderType("CNG/PETROL/DIESEL");
            self.OrderVM().OrderTypeCode("PETROLEUM");
        }
        else if (item == 11) {
            self.HeaderLabelText("CONSULTANCY EXPENSE");
            self.BondLabelText("CONSULTANCY");
            self.OrderVM().OrderType("CONSULTANCY");
            self.OrderVM().OrderTypeCode("CONSULTANCY");
        }
        else {
            self.HeaderLabelText("Other Work/Supply Order");
            self.BondLabelText("Other Work/Supply Order");
            self.OrderVM().OrderType("Other");
            self.OrderVM().OrderTypeCode("OTH");
        }
    });

    self.BindComputedOrderCode = ko.computed(function () {
        var ordno = self.OrderVM().OrderNo();
        var sby = self.OrderVM().SanctionBy();
        var dvzn = self.OrderVM().DivisionCode();
        var sancdate = self.OrderVM().SanctionDate();
        var dt = new Date();

        if (ordno == undefined || ordno == "" || ordno == null) {
            ordno = "";
        }
        if (sby == undefined || sby == "" || sby == null) {
            sby = "";
        }
        if (dvzn == undefined || dvzn == "" || dvzn == null) {
            dvzn = "";
        }

        //if (sancdate == undefined || sancdate == "" || sancdate == null) {
        //    dt = new Date();
        //}
        //else {
        //    dt = sancdate;
        //}
        var dtm = dt.getFullYear() + ("0" + (dt.getMonth() + 1)).slice(-2) + ("0" + dt.getDate()).slice(-2) + ("0" + dt.getHours()).slice(-2) + ("0" + dt.getMinutes()).slice(-2);
        //var ordcode = ordno + "/" + sby + "/" + self.OrderVM().OrderTypeCode() + "/" + dvzn + "/" + dtm;
        var ordcode = ordno + "/" + sby + "/" + dvzn + "/" + self.OrderVM().OrderTypeCode() + "/" + dtm;
        //self.OrderVM().OrderCode(ordcode);
        self.OrderVM().SupplyOrderName(ordcode);
    });

    self.BindBondTypeDropDownList = function () {
        jQuery("#BondTypeId").kendoComboBox({
            "change": self.SearchContractBondData,
            "dataSource": {
                "data": self.BondTypeDropDownList(),
            },
            "dataTextField": "Text",
            "dataValueField": "Value",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "placeholder": "---select---"
        });
    };

    self.BindContractBondComboBox = function () {
        jQuery("#ContractBondComboBox").kendoComboBox({
            "change": self.SearchContractBondData,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetDropDownProjectByIdAsDataSource", "data": self.FilterContractBond } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "ContractBondNo",
            "dataValueField": "Id", //ProjectId
            "placeholder": "--Select CB No--",
            "template": "<label class='t-cb'>#=ContractBondNo#</label>",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "size": "small"
        });
    };

    self.BindFinancialYearDropDownList = function () {
        jQuery("#FinancialYearDropDownList").kendoDropDownList({
            //"dataBound": self.FinancialYearDropDownDataBoundEvent,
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
            "minLength": 3
        });
    };

    self.FinancialYearDropDownDataBoundEvent = function (e) {
        alert("fy bound event");
    }

    self.BindSanctionOfficerDropDownList = function () {
        jQuery("#SanctionOfficerDropDownList").kendoDropDownList({
            "dataSource": {
                "data": self.SanctionOfficerDropDownList()
            },
            "dataTextField": "Text",
            "height": 290,
            "minLength": 3,
            "dataValueField": "Value",
        });
    };

    self.BindPartyComboBox = function () {
        jQuery("#PartyId").kendoComboBox({
            "change": self.PartyComboBoxChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetPartyCodeDetailsAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "PartyName",
            "dataValueField": "PartyId",
            "template": "<label class='t-party'>#=PartyName# [#=PartyCode#]</label>",
            "filter": "contains",
            "height": 290, "minLength": 3,
            "placeholder": "--Select Party--"
        });
    }

    self.PartyComboBoxChangeEvent = function (e, vm) {
        if (self.OrderVM().PartyId() != "" && self.OrderVM().PartyId() != undefined) {
            var pm = e.sender.dataSource.data().find(x => x.PartyId == e.sender._old);
            self.OrderVM().PartyCode(pm.PartyCode);
            self.OrderVM().PartyName(pm.PartyName);
        }
        else {
            self.OrderVM().PartyCode('');
            self.OrderVM().PartyName('');
        }
    }

    self.BindDivisionComboBox = function () {
        jQuery("#DivisionId").kendoComboBox({
            "change": self.DivisionComboBoxChangeEvent,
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
            "placeholder": "--select division--"
        });
    };

    self.DivisionComboBoxChangeEvent = function (e) {
        if (e.sender._old != "" && e.sender._old != undefined) {
            var wc = e.sender.dataSource.data().find(f => f.DivisionId == e.sender._old);
            self.OrderVM().DepartmentId(wc.DepartmentId);
            self.OrderVM().Division(wc.Division);
            self.OrderVM().DivisionCode(wc.DivisionCode);
        }
        else {
            self.OrderVM().DepartmentId('');
            self.OrderVM().Division('');
            self.OrderVM().DivisionCode('');
        }
    }

    self.BindWorkCodeComboBox = function () {
        jQuery("#WorkCodeId").kendoComboBox({
            "change": self.WorkCodeChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetWorkcodeListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "WorkCodeId",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "WorkId",
            "placeholder": "--select workcode--",
            "cascadeFrom": "DivisionId",
            "cascadeFromField": "DivisionId"
        });
    }

    self.WorkCodeChangeEvent = function (e) {
        if (e.sender._old != "" && e.sender._old != undefined) {
            var wc = e.sender.dataSource.data().find(f => f.WorkId == e.sender._old);
            self.OrderVM().WorkCodeDescription(wc.WorkCodeDescription);
            self.OrderVM().WorkCode(wc.WorkCodeId);

            $.get("/Payment/GetWorkCodeBudgetBalance", { workcodeId: wc.WorkId }, function (data, status) {
                self.OrderVM().ApprovedBudget(data.ApprovedBudget);
                self.OrderVM().RevisedBudget(data.RevisedBudget);
                self.OrderVM().BudgetAmount(data.RevisedBudget);
                self.OrderVM().BalanceAmount(data.BudgetBalance);
                self.OrderVM().EstimatedBalance(data.EstimatedBalance);
            });
        }
        else {
            self.OrderVM().WorkCodeDescription('');
            self.OrderVM().WorkCode('');
            self.OrderVM().ApprovedBudget('');
            self.OrderVM().RevisedBudget('');
            self.OrderVM().BudgetAmount('');
            self.OrderVM().BalanceAmount('');
            self.OrderVM().EstimatedBalance('');
        }
    }

    self.BindApproverComboBox = function () {
        jQuery("#ApproverId").kendoComboBox({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetApproverListAsDataSource", "data": self.FilterApproverByApplication } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "FullName",
            "dataValueField": "UserRefId",
            "template": "<label>#=FullName# [#=UserName#]</label>",
            "placeholder": "--select approver--",
            "filter": "contains",
            "height": 290,
            "minLength": 3
        });
    };

    self.FilterApproverByApplication = function () {
        return { ApplicationId: 108, IsActive: true };
    }

    self.OrderDocumentChangeEvent = function (vvm, event) {
        //var _file = event.target.files[0];// FileList object
        //if (_file != undefined && _file.size > 0) {
        //    self.IsOrderDocumentUploaded(true);
        //    return true;
        //}
        //else {
        //    self.IsOrderDocumentUploaded('');
        //    alertify.error("Please upload scanned Invoice document.");
        //    return false;
        //}
    };


    self.SaveWorkSupplyOrder = function () {
        if ($("#order-container").validationEngine('validate', { validateNonVisibleFields: false })) {
            var flag = true;
            if (self.ActionType() == "EDIT") {
                self.OrderVM().StatusId(1);
                var _orderDate = self.OrderVM().OrderDate();
                var _startdDate = self.OrderVM().StartDate();
                var _endDate = self.OrderVM().EndDate();
                var _completionDate = self.OrderVM().CompletionDate();
                var _sanctionDate = self.OrderVM().SanctionDate();
                if (_orderDate != undefined && _orderDate != '' && _orderDate != null && typeof (_orderDate) == 'string') {
                    self.OrderVM().OrderDate(new Date(parseInt(_orderDate.replace('/Date(', ''))));
                }
                if (_startdDate != undefined && _startdDate != '' && _startdDate != null && typeof (_startdDate) == 'string') {
                    self.OrderVM().StartDate(new Date(parseInt(_startdDate.replace('/Date(', ''))));
                }
                if (_endDate != undefined && _endDate != '' && _endDate != null && typeof (_endDate) == 'string') {
                    self.OrderVM().EndDate(new Date(parseInt(_endDate.replace('/Date(', ''))));
                }
                if (_completionDate != undefined && _completionDate != '' && _completionDate != null && typeof (_completionDate) == 'string') {
                    self.OrderVM().CompletionDate(new Date(parseInt(_completionDate.replace('/Date(', ''))));
                }
                if (_sanctionDate != undefined && _sanctionDate != '' && _sanctionDate != null && typeof (_sanctionDate) == 'string') {
                    self.OrderVM().SanctionDate(new Date(parseInt(_sanctionDate.replace('/Date(', ''))));
                }
            }
            var _balanceAmount = self.OrderVM().EstimatedBalance();
            var _orderAmount = self.OrderVM().OrderAmount();

            flag = self.ActionType() != "VIEW" ? (parseFloat(_balanceAmount) >= parseFloat(_orderAmount)) : true;
            var _action = self.ActionType() != "VIEW" ? "SAVEORDER" : "SAVESTATUS";
            self.OrderVM().ActionType(_action);
            self.OrderVM().OrderCode(self.OrderVM().SupplyOrderName());//new added
            if (flag) {
                var formData = new FormData($("#order-container").get(0));
                if (formData != null) {
                    $.ajax({
                        url: '/Payment/SaveWorkSupplyOrder',
                        type: "POST",
                        data: formData,
                        contentType: false,
                        enctype: 'multipart/form-data',
                        processData: false,
                        success: function (response) {
                            if (response != null && response != '') {
                                if (response.ReturnType == "EXIST") {
                                    alertify.error("This order no and order type already exist.");
                                }
                                else {
                                    alertify.alert('Work/Supply Order Info', 'Data saved successfully!', function () { window.location.reload(true); });
                                }
                            }
                        }
                    });
                }
            }
            else {
                alertify.error("WorkCode Budget balance is less than Order Amount.");
            }
        }
        else {
            $("#order-container").validationEngine({});
        }
    }

    //self.GetWorkSupplyOrderDetailById = function (id) {
    //    $.ajax({
    //        type: "GET",
    //        dataType: "Json",
    //        //url: '/Authority/Project/GetWorkAndSupplyOrderDetailById',
    //        url: '/Authority/Project/GetWorkSupplyOrderDetailById',
    //        data: { OrderId: id },
    //        contentType: 'application/json; charset=utf-8',
    //        success: function (response) {
    //            ko.mapping.fromJS(response, {}, self.OrderVM);
    //            if (self.ActionType() != "ADD") {
    //                self.IsOrderDocumentUploaded(true);
    //            }
    //        },
    //        error: function (textStatus, errorThrown) {
    //            alertify.error("Network Error, try again later.").dismissOthers();
    //        }
    //    });
    //}

    //self.ApproveWorkSupplyOrderDetail = function () {
    //    self.OrderVM().StatusId(2);
    //    self.OrderVM().Remarks("APPROVED");
    //    self.SaveWorkSupplyOrder();
    //}

    //self.RejectWorkSupplyOrderDetail = function () {
    //    self.OrderVM().StatusId(3);
    //    self.OrderVM().Remarks("REJECTED");
    //    self.SaveWorkSupplyOrder();
    //}

    self.OrderVM().OrderNo.subscribe(function (number) {
        if (self.ActivePage() == "WorkOrder") {
            if (number != undefined && number != "" && parseInt(number) > 0) {
                $.ajax({
                    type: "post",
                    dataType: "Json",
                    url: '/Payment/ValidateWorkSupplyOrder',
                    data: ko.toJSON(self.OrderVM()),
                    contentType: 'application/json; charset=utf-8',
                    success: function (response) {
                        if (response.Status == "EXIST") {
                            alertify.success("This Order No is already saved forWork/Supply Order.");
                        }
                    },
                    error: function (textStatus, errorThrown) {
                        alertify.error("Network Error, try again later.").dismissOthers();
                    }
                });
            }
        }
    });

    //ManageContractBond Page
    self.InitializeKendoPopupWindow = function () {
        $('.kendo-popup-window').kendoWindow({
            modal: true,
            title: "CB/Work Supply Order",
            actions: ["Close"],
            visible: false,
            position: {
                top: 60, // or "100px"
                left: "30%"
            },
            width: "40%",// height: "35%"
        });
    }

    
    self.SearchContractBondData = function (e) {
        if (self.ActivePage() == "ManageContractBond") {
            jQuery("#ContractBondKendoGrid").data("kendoGrid").dataSource.read();
        }


        if (self.ActivePage() == "UpdateContractBond") {
            if (e.sender.element[0].id == "DivisionComboBox") {
                jQuery("#ContractBondComboBox").data("kendoComboBox").dataSource.read();
            }
            if (e.sender.element[0].id == "ContractBondComboBox") {
                var dd = e.sender.dataSource._data.find(d => d.Id == e.sender._cascadedValue);

                $.ajax({
                    type: "GET",
                    dataType: "Json",
                    data: { PartyId: dd.PartyId },
                    url: '/Payment/GetContractBondsAsDataSource',
                    success: function (response) {
                        self.CBPartyName(response.Data[0].PartyName);
                        self.CBPartyCode(response.Data[0].PartyCode);
                    }
                });
            }

            if (e.sender.element[0].id == "PartyComboBox") {
                var pd = e.sender.dataSource._data.find(d => d.PartyId == e.sender._cascadedValue);
                self.PartyName(pd.PartyName);
                self.PartyCode(pd.PartyCode);
            }
        }
    }

    self.OpenActionWindow = function (data) {
        if (self.UserRefId() == 1613) {
            data.ActionType = "ChangeStatus";
            //alertify.alert("Change Status", "Are Your Sure To Change This Status.", function () { self.ContractBondStatusChange(data); });
            self.OpenKendoPopupWindow();
        }
        else {
            alertify.messages("You are not allowed to change this status");
        }
    }

    self.OpenKendoPopupWindow = function () {
        $('.kendo-popup-window').data("kendoWindow").open();
        $('.kendo-popup-window').data("kendoWindow").center();
    }

    self.ContractBondStatusChange = function (_data) {
        //alert(self.UserRefId());
        $.ajax({
            type: "GET",
            dataType: "Json",
            data: { Id: _data.Id, ActionType: "ChangeStatus" },
            url: '/Payment/SaveContractBond',
            success: function (response) {
                if (response.Id == 1) {
                    alertify.success("Status updated successfully.");
                }
            }
        });
    }


    self.BindContractBondKendoGrid = function () {
        var grid = jQuery("#ContractBondKendoGrid").kendoGrid({
            "columns": [
                { "title": "Id", "field": "Id", "hidden": true, "encoded": true, "headerAttributes": { "data-field": "Id", "data-title": "Id" } },
                { "title": "FY Code", "field": "FinancialYearCode", "encoded": true, "headerAttributes": { "data-field": "FinancialYearCode", "data-title": "FinancialYearCode" } },
                { "title": "Invoice", "field": "InvoiceCode", "encoded": true, "headerAttributes": { "data-field": "InvoiceCode", "data-title": "InvoiceCode" } },
                { "title": "Division", "field": "Division", "encoded": true, "headerAttributes": { "data-field": "Division", "data-title": "Exp VoucherNo" } },
                { "title": "Type", "field": "BondType", "encoded": true, "headerAttributes": { "data-field": "BondType", "data-title": "Bond Type" } },
                { "title": "Contract Bond No", "field": "ContractBondNo", "encoded": true, "headerAttributes": { "data-field": "ContractBondNo", "data-title": "Bank Name" } },
                { "title": "Job No", "field": "PartyJobNo", "encoded": true, "headerAttributes": { "data-field": "PartyJobNo", "data-title": "Exp VoucherNo" } },
                { "title": "WorkCode", "field": "WorkCode", "encoded": true, "headerAttributes": { "data-field": "WorkCode", "data-title": "Exp VoucherNo" } },
                { "title": "Party Code", "field": "PartyCode", "encoded": true, "headerAttributes": { "data-field": "PartyCode", "data-title": "Exp VoucherNo" } },
                { "title": "Party Name", "field": "PartyName", "encoded": true, "headerAttributes": { "data-field": "PartyName", "data-title": "Pay VoucherNo" } },
                { "title": "Start Date", "field": "StartDate", "encoded": true, type: "date", format: "{0:dd-MMM-yyyy}", "headerAttributes": { "data-field": "StartDate", "data-title": "Cheque Date" } },
                { "title": "Bond Amount", "field": "ContractBondAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "ContractBondAmount", "data-title": "Amount" }, attributes: { style: "text-align: right;" } },
                { "title": "Estimated Amount", "field": "EstimatedAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "EstimatedAmount", "data-title": "Amount" }, attributes: { style: "text-align: right;" } },
                { "title": "Work Name", "field": "WorkName", "encoded": true, "headerAttributes": { "data-field": "WorkName", "data-title": "FY Year" }, attributes: { style: "text-align: left;" } },
                { "title": "Completion", "field": "CompletionDate", "encoded": true, type: "date", format: "{0:dd-MMM-yyyy}", "headerAttributes": { "data-field": "CompletionDate", "data-title": "Cheque Date" } },
                { "title": "Actual Completion", "field": "ActualCompletionDate", "encoded": true, type: "date", format: "{0:dd-MMM-yyyy}", "headerAttributes": { "data-field": "ActualCompletionDate", "data-title": "Cheque Date" } },
                { "title": "Remarks", "field": "Narration", "encoded": true, "headerAttributes": { "data-field": "Narraion", "data-title": "Narration" } },
                { "title": "Status", "field": "IsActive", "encoded": true, "headerAttributes": { "data-field": "IsActive", "data-title": "Is Active" }, "template": "<span 'onclick'=UpdateStatus()>#if(IsActive==true){# Active #}else{# Not Active #}#</span", "attributes": { "class": "#if(IsActive==true){# td-active #}else{# td-inactive #}#" } },
                //{ "title": "Remarks", "field": "Narration", "encoded": true, "headerAttributes": { "data-field": "Narraion", "data-title": "Narration" } },
                {
                    command: [{
                        name: "view",
                        // for click to work when there is template, add class "k-grid-[command.name]" to some element, otherwise the click handler will not be triggered
                        template: "<a href='' class='lbl-view k-grid-view'><span class='fa fa-superpowers'></span>Action</a>",
                        //template: "#if(IsActive==true){#<span>Active</span> #}else{# <span> Inactive</span>#}#",
                        click(e) {
                            //kendo.alert("kendo alert!");
                            // prevent page scroll position change
                            e.preventDefault();
                            // e.target is the DOM element representing the button
                            var tr = $(e.target).closest("tr"); // get the current table row (tr)
                            // get the data bound to the current table row
                            var data = this.dataItem(tr);
                            //console.log("Details for: " + data.Id);
                            self.OpenActionWindow(data);
                            //self.RedirectBudgetById(data.DivisionId, data.TaxTypeId, data.FinancialYearCode);
                        }
                    }],
                    width: "150px",
                    attributes: { "class": "#if(IsActive==true){# td-actives #}else{# td-inactives #}#" }
                }
            ],
            "toolbar": ["excel"],
            "excel": { "fileName": "BudgetSummary.xlsx", "filterable": true, "allPages": true, "proxyURL": "https://fms.mynoida.in/Budget/export" },
            "pageable": { "input": true, "buttonCount": 5, pageSizes: [10, 50, 100, 500] }, resizable: true,
            "sortable": true, "filterable": true, "scrollable": { "height": "200px" },
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetContractBondsAsDataSource", "data": self.OrderVM() } },
                "pageSize": 10, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                //"group": [{ "field": "Division" }],
                //"sort": {"field":"Id", "dir": "desc"},
                "schema": {
                    "data": "Data",
                    "total": "Total",
                    "model": {
                        "fields": {
                            "Id": { "type": "number" },
                            "BondType": { "type": "string" },
                            "Division": { "type": "string" },
                            "ContractBondNo": { "type": "string" },
                            "PartyJobNo": { "type": "string" },
                            "WorkCode": { "type": "string" },
                            "PartyCode": { "type": "string" },
                            "PartyName": { "type": "string" },
                            "EstimatedAmount": { "type": "number", "defaultValue": null },
                            "ContractBondAmount": { "type": "number", "defaultValue": null },
                            "StartDate": { "type": "date" },
                            "WorkName": { "type": "string" },
                            "CompletionDate": { "type": "date" },
                            "ActualCompletionDate": { "type": "date" },
                            "IsActive": { "type": "boolean" },
                            "Narration": { "type": "string" },
                            "UserRefId": { "type": "number" },
                            "FinancialYearCode": { "type": "string" },
                            "InvoiceCode": { "type": "string" },
                        }
                    }
                }
            },
            dataBound: function () {
                for (var i = 0; i < this.columns.length; i++) {
                    this.autoFitColumn(i);
                }
            }
        }).data("kendoGrid");
    }
}