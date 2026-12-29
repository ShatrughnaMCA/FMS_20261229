var BudgetTransferPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.FYYearId = ko.observable(3);
    self.WorkCodeIdSource = ko.observable();
    self.WorkCodeBudgetSource = ko.observable();
    self.WorkCodeBudgetBalanceSource = ko.observable();
    self.WorkCodeIdDestination = ko.observable();
    self.WorkCodeBudgetDestination = ko.observable();
    self.WorkCodeBudgetBalanceDestination = ko.observable();
    self.TransferAmount = ko.observable();
    self.TransferDate = ko.observable();
    self.TransferNarration = ko.observable();
    self.CreatedBy = ko.observable();
    self.CreatedOn = ko.observable();
    self.PrimaryBudgetId = ko.observable(32);

    self.WorkCodeSourceName = ko.observable();
    self.WorkCodeSourceDescription = ko.observable();
    self.WorkCodeDestinationName = ko.observable();
    self.WorkCodeDestinationDescription = ko.observable();
    self.FYYearCode = ko.observable();
}

var BudgetTransfer = function () {
    var self = this;
    self.WorkCodeBudget = ko.observable(new BudgetTransferPrototype());

    self.WorkCodeGrid = ko.observableArray([]);

    self.IsCurrentFinancialYear = ko.observable(true);
    self.SourceWorkCodeBudgetBalance = ko.observable();
    self.TransferApprovalDate = ko.observable();
    self.TransferRefNo = ko.observable();
    self.BudgetTransferApprover = ko.observable();
    self.BudgetTransferApproverList = ko.observableArray(
        [
            { Approver: "AO", ApproverCode: "AO" },
            { Approver: "CFAO", ApproverCode: "CFAO" },
            { Approver: "FC", ApproverCode: "FC" },
            { Approver: "ACEO", ApproverCode: "ACEO" },
            { Approver: "CEO", ApproverCode: "CEO" }
        ]
    );

    self.InitializeBasicData = function () {
        self.BindFinancialYearList();
        self.BindSouceWorkCodeComboBox();
        self.BindDestinationWorkCodeComboBox();

        self.SearchTransferedBudget();
    }

    self.BindFinancialYearList = function () {
        $("#DDLFinancialYearList").kendoDropDownList({
            dataTextField: "FYYearCode",
            dataValueField: "Id",
            dataSource: {
                transport: {
                    read: {
                        type: "GET",
                        dataType: "json",
                        url: '/Budget/GetFinancialYearList'
                    }
                }
            },
            index: 2,
            change: self.FinancialYearChangeEvent
        });
    }

    self.FinancialYearChangeEvent = function (e) {
        var fy = e.sender.dataSource.data().find(x => x.Id == e.sender._cascadedValue);
        self.WorkCodeBudget().FYYearId(e.sender._cascadedValue);
        self.WorkCodeBudget().PrimaryBudgetId(fy.PrimaryBudgetId);
        self.IsCurrentFinancialYear(fy.IsCurrentFinancialYear);

        jQuery("#SourceWorkCodeComboBox").data("kendoComboBox").dataSource.read();
        jQuery("#DestinationWorkCodeComboBox").data("kendoComboBox").dataSource.read();

        self.SearchTransferedBudget();
    }

    self.FilterWorkCode = function () {
        return {
            PrimaryBudgetId: self.WorkCodeBudget().PrimaryBudgetId()
        }
    }

    self.BindSouceWorkCodeComboBox = function () {
        jQuery("#SourceWorkCodeComboBox").kendoComboBox({
            //"change": self.WorkCodeChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetBudgetAllocatedWorkCodeListAsDataSource", "data": self.FilterWorkCode } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "WorkCode",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "Id",
            "placeholder": "--select work code--"
        });
    }

    self.BindDestinationWorkCodeComboBox = function () {
        jQuery("#DestinationWorkCodeComboBox").kendoComboBox({
            //"change": self.WorkCodeChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/GetBudgetAllocatedWorkCodeListAsDataSource", "data": self.FilterWorkCode } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "WorkCode",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "Id",
            "placeholder": "--select work code--"
        });
    }


    self.WorkCodeBudget().WorkCodeIdSource.subscribe(function (newValue) {
        if (isNaN(newValue) == false && newValue != "") {
            var swc = $("#SourceWorkCodeComboBox").data("kendoComboBox").dataSource._data.find(x => x.Id == newValue);

            self.WorkCodeBudget().WorkCodeSourceName(swc.WorkCode);
            self.WorkCodeBudget().WorkCodeSourceDescription(swc.WorkCodeDescription);

            Common.Ajax('GET', '/Budget/GetAllBudgetDetailsByWorkCode', { workcode: parseInt(newValue) }, 'json', WorkCodeSourceSuccessHandler);
            function WorkCodeSourceSuccessHandler(response) {
                _transfer.WorkCodeBudget()
                    .WorkCodeBudgetBalanceSource(response.WorkCodeBudgetBalance)
                    .WorkCodeBudgetSource(response.WorkCodeBudgetAmount);
                //.TransferAmount(response.WorkCodeBudgetBalance);

                self.SourceWorkCodeBudgetBalance(response.WorkCodeBudgetBalance);
            }
        }
        else {
            _transfer.WorkCodeBudget()
                .WorkCodeBudgetBalanceSource('')
                .WorkCodeBudgetSource('')
                .TransferAmount('');

            self.WorkCodeBudget().WorkCodeSourceName('');
            //self.SourceWorkCodeBudgetBalance('');
        }
    });

    self.WorkCodeBudget().WorkCodeIdDestination.subscribe(function (newValue) {
        if (isNaN(newValue) == false && newValue != "") {
            var dwc = $("#DestinationWorkCodeComboBox").data("kendoComboBox").dataSource._data.find(x => x.Id == newValue);

            self.WorkCodeBudget().WorkCodeDestinationName(dwc.WorkCode);
            self.WorkCodeBudget().WorkCodeDestinationDescription(dwc.WorkCodeDescription);
            Common.Ajax('GET', '/Budget/GetAllBudgetDetailsByWorkCode', { workcode: parseInt(newValue) }, 'json', WorkCodeDestinationSuccessHandler);
            function WorkCodeDestinationSuccessHandler(response) {
                _transfer.WorkCodeBudget()
                    .WorkCodeBudgetBalanceDestination(response.WorkCodeBudgetBalance)
                    .WorkCodeBudgetDestination(response.WorkCodeBudgetAmount);
            }
        }
        else {
            _transfer.WorkCodeBudget()
                .WorkCodeBudgetBalanceDestination('')
                .WorkCodeBudgetDestination('');

            self.WorkCodeBudget().WorkCodeDestinationName('');
        }
    });

    self.Back = function () {
        window.location.href = '/Budget/Index';
    }

    self.BudgetTransferNarration = ko.computed(function () {
        var narration = "";
        var sum = self.WorkCodeBudget().TransferAmount();
        var approver = self.BudgetTransferApprover();
        var approvaldate = self.TransferApprovalDate();
        var refno = self.TransferRefNo();
        if (sum != undefined && sum != "") {
            narration = "Transfer of Rs. " + sum;
        }
        if (approver != undefined && approver != "") {
            narration = narration + " approved by " + approver;
        }
        if (approvaldate != undefined && approvaldate != "") {
            narration = narration + " on " + approvaldate;
        }
        if (refno != undefined && refno != "") {
            narration = narration + " with reference/letter no." + refno;
        }
        return narration;
    }, this);

    self.addWorkCodeData = function () {
        var flag = true;
        if ($("#BudgetTrasfer").validationEngine('validate', { validateNonVisibleFields: false })) {
            if (self.WorkCodeBudget().WorkCodeIdSource() == "" || self.WorkCodeBudget().WorkCodeIdSource() == undefined) {
                alertify.error("Please select Source Work Code");
                return flag = false;
            }
            else if (self.WorkCodeBudget().WorkCodeIdDestination() == "" || self.WorkCodeBudget().WorkCodeIdDestination() == undefined) {
                alertify.error("Please select Destination Work Code");
                return flag = false;
            }
            else if (self.WorkCodeBudget().WorkCodeIdSource() == self.WorkCodeBudget().WorkCodeIdDestination()) {
                alertify.error("Source and Destination Work Code are same, select different.");
                return flag = false;
            }
            else if (self.WorkCodeBudget().TransferAmount() == "" || self.WorkCodeBudget().TransferAmount() == undefined) {
                alertify.error("Please enter transferable amount");
                return flag = false;
            }
            else if (self.WorkCodeBudget().TransferAmount() > self.WorkCodeBudget().WorkCodeBudgetBalanceSource()) {
                alertify.error("Transferable amount is greater than Balance source amount");
                return flag = false;
            }

            //var sum;
            if (self.WorkCodeBudget().TransferAmount() > 0) {
                var sum = parseFloat(self.WorkCodeBudget().TransferAmount());
                if (self.WorkCodeGrid() != undefined && self.WorkCodeGrid() != null) {
                    $.each(self.WorkCodeGrid(), function (index, item) {
                        if (item.WorkCodeIdSource() == self.WorkCodeBudget().WorkCodeIdSource() && item.WorkCodeIdDestination() == self.WorkCodeBudget().WorkCodeIdDestination()) {
                            Common.DisplayError("already added.");
                            return flag = false;
                        }

                        if (item.WorkCodeIdSource() == self.WorkCodeBudget().WorkCodeIdSource()) {
                            sum += parseFloat(item.TransferAmount());
                        }
                    });

                    if (sum > self.WorkCodeBudget().WorkCodeBudgetBalanceSource()) {
                        flag = false;
                        return Common.DisplayError("Amount can't be transfered greater than Source Budget Amount.");;
                    }
                }
            }

            if (flag) {
                var balance = parseFloat(self.SourceWorkCodeBudgetBalance()) - parseFloat(self.WorkCodeBudget().TransferAmount());
                self.SourceWorkCodeBudgetBalance(balance);
                self.WorkCodeBudget().TransferNarration(self.BudgetTransferNarration());
                var wcdata = new BudgetTransferPrototype();
                ko.mapping.fromJS(self.WorkCodeBudget(), {}, wcdata);
                self.WorkCodeGrid.push(wcdata);

                self.WorkCodeBudget().WorkCodeIdSource('')
                    .WorkCodeBudgetSource('')
                    .WorkCodeBudgetBalanceSource('')
                    .WorkCodeIdDestination('')
                    .WorkCodeBudgetDestination('')
                    .WorkCodeBudgetBalanceDestination('')
                    .TransferAmount('')
                    .TransferNarration('')
                    .WorkCodeSourceName('')
                    .WorkCodeDestinationName('');
                $('#ApprovalDate').data("kendoDatePicker").value('');
                $('#BudgetApprover').data("kendoComboBox").value('');
                self.TransferApprovalDate('');
                self.BudgetTransferApprover('');
                self.TransferRefNo('');
                //self.BudgetTransferNarration('');
                $('#SourceWorkCodeComboBox').data("kendoComboBox").value('');
                $('#DestinationWorkCodeComboBox').data("kendoComboBox").value('');
                self.SourceWorkCodeBudgetBalance('');
            }
        }

    }

    self.removeWorkCode = function (data) {
        self.WorkCodeGrid.remove(function (item) { return (item.WorkCodeIdSource() == data.WorkCodeIdSource() && item.WorkCodeIdDestination() == data.WorkCodeIdDestination()); });
    }

    self.TransferBudget = function () {
        if (self.WorkCodeGrid() != undefined && self.WorkCodeGrid() != null && self.WorkCodeGrid().length > 0) {
            dataToPost = ko.toJSON(self.WorkCodeGrid());
            Common.Ajax('POST', '/Budget/SaveTransferBudgetDetails', dataToPost, 'application/json; charset=utf-8', successBudgetSaveHandler);
            function successBudgetSaveHandler(response) {
                if (response.Status == '5') {
                    Common.DisplaySuccess("budget transferred successfully.");
                    setTimeout(null, 1000);
                    window.location.href = "/Budget/Transfer";
                } else {
                    Common.DisplayError(response.Message);
                }
            }
        } else {
            Common.DisplayError("no data to transfer.");
        }
    }

    self.SearchTransferedBudget = function () {
        var dataToSend = self.WorkCodeBudget();
        jQuery("#TransferdBudget").kendoGrid({
            //"dataBound": self.AutoFitColumnDataBoundEvent,
            "columns": [
                { "title": "Id", "field": "Id", "hidden": true, "encoded": true, "headerAttributes": { "data-field": "Id", "data-title": "Id" } },
                { "title": "Source", "field": "WorkCodeSourceName", "encoded": true, width: "130px", "headerAttributes": { "data-field": "WorkCodeSourceName", "data-title": "Source" } },
                { "title": "Destination", "field": "WorkCodeDestinationName", "encoded": true, width: "130px", "headerAttributes": { "data-field": "WorkCodeDestinationName", "data-title": "Destination" } },
                //{ "title": "Budget Type", "field": "ProjectType", "encoded": true, width: "170px", "headerAttributes": { "data-field": "ProjectType", "data-title": "ProjectType" } },                
                { "title": "Narration", "field": "TransferNarration", "encoded": true, width: "480px", "headerAttributes": { "data-field": "TransferNarration", "data-title": "TransferNarration" } },
                { "title": "Transfer Date", "field": "TransferDate", "encoded": true, width: "140px", "headerAttributes": { "data-field": "TransferDate", "data-title": "TransferDate" }, "format": "{0: dd-MMM-yyyy}" },
                { "title": "Transfer Amount", "field": "TransferAmount", "encoded": true, width: "160px", culture: "en-IN", format: "{0:##,###}", "headerAttributes": { "data-field": "TransferAmount", "data-title": "TransferAmount" }, "attributes": { "class": "text-right" } },
                { "title": "FYYearCode", "field": "FYYearCode", "encoded": true, width: "130px", "headerAttributes": { "data-field": "FYYearCode", "data-title": "FYYearCode" } },
                {
                    //command: [{
                    //    name: "view",
                    //    // for click to work when there is template, add class "k-grid-[command.name]" to some element, otherwise the click handler will not be triggered
                    //    template: "<a href='' class='lbl-view k-grid-view'><span class='k-icon k-i-preview k-i-eye k-icon-24 k-i-view'></span>View</a>",
                    //    //template: "#if(BudgetAmount == '0') {#<div class='customClass'>View</div>#} else{#-- #}#",
                    //    click(e) {
                    //        //kendo.alert("Settings clicked!");
                    //        // prevent page scroll position change
                    //        e.preventDefault();
                    //        // e.target is the DOM element representing the button
                    //        var tr = $(e.target).closest("tr"); // get the current table row (tr)
                    //        // get the data bound to the current table row
                    //        var data = this.dataItem(tr);
                    //        //console.log("Details for: " + data.Id);
                    //        if (data.BudgetAmount == 0) {
                    //            kendo.alert("Budget is not allocated");
                    //        }
                    //        else {
                    //            //self.RedirectToAction(data);
                    //        }

                    //    }
                    //}],
                    //width: "120px"
                }
            ],
            "pageable": { "input": true, "buttonCount": 5, pageSizes: [10, 50, 100] }, resizable: true,
            "sortable": true, "filterable": true, "scrollable": { "height": "200px" }, //groupable: true,
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": "aspnetmvc-ajax",
                //"transport": { "read": { "url": "/Budget/GetTransferedBudgetAsDataSource", "data": dataToSend } },
                "transport": { "read": { "url": "/Budget/GetTransferedBudgetAsDataSource", "data": dataToSend } },
                "pageSize": 10, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                //"sort": [{ "field": "Id", "dir": "desc" }],
                "schema": {
                    "data": "Data",
                    "total": "Total",
                    "model": {
                        "fields": {
                            "Id": { "type": "number" },
                            "WorkCodeSourceName": { "type": "string", "defaultValue": null },
                            "WorkCodeDestinationName": { "type": "string" },
                            "TransferNarration": { "type": "string" },
                            "Narration": { "type": "string" },
                            "TransferAmount": { "type": "number" },
                            "FYYearCode": { "type": "string" },
                            "TransferDate": { "type": "date" }
                        }
                    }
                }
            }
        });
    }
}