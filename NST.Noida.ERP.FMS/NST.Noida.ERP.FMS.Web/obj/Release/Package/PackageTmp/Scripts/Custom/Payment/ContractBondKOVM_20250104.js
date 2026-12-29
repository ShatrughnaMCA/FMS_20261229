
var ContractBondPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.DivisionId = ko.observable();
    self.Division = ko.observable();
    self.ProjectId = ko.observable();
    self.PartyId = ko.observable();
    self.PartyCode = ko.observable();
    self.PartyName = ko.observable();
    self.PartyJobNo = ko.observable();
    self.ContractBondNo = ko.observable();
    self.WorkName = ko.observable();
    self.WorkCode = ko.observable();
    self.WorkCodeId = ko.observable();
    self.EstimatedAmount = ko.observable();
    self.ContractBondAmount = ko.observable();
    self.StartDate = ko.observable();
    self.CompletionDate = ko.observable();
    self.ActualCompletionDate = ko.observable();
    self.TimeExtension = ko.observable();
    self.StatusId = ko.observable(0);
    self.IsActive = ko.observable(true);
    self.CreatedBy = ko.observable();
    self.CreatedDate = ko.observable();
    self.ModifiedBy = ko.observable();
    self.ModifiedDate = ko.observable();
    self.VariationAmount = ko.observable();
    self.BondType = ko.observable();
    self.BondTypeId = ko.observable(1);
    self.FinancialYearCode = ko.observable();
    self.RevisedBondAmount = ko.observable();
    self.Narration = ko.observable();
    self.InvoiceCode = ko.observable();
    self.TaxableAmount = ko.observable();
    self.GSTAmount = ko.observable();
    self.GrossAmount = ko.observable();
}

var ContractBondVVM = function () {
    var self = this;
    self.ContractVM = ko.observable(new ContractBondPrototype());
    self.ActivePage = ko.observable("ManageContractBond");
    self.HeaderLabelText = ko.observable("Contract Bond");
    self.BondLabelText = ko.observable("Contract Bond No");

    self.CBPartyName = ko.observable();
    self.CBPartyCode = ko.observable();
    self.PartyName = ko.observable();
    self.PartyCode = ko.observable();

    self.ContractBondList = ko.observableArray([]);
    self.BondTypeDropDownList = ko.observableArray(
        [
            { Text: "Contract Bond", Value: 1 },
            { Text: "Work Order", Value: 2 },
            { Text: "Supply Order", Value: 3 },
            { Text: "EOI", Value: 4 },
            { Text: "MOU", Value: 5 },
            { Text: "Other", Value: 6 }
        ]
    );

    self.UserRefId = ko.observable();

    self.InitializeForManageContractBondPage = function () {
        self.ActivePage("ManageContractBond");
        self.ContractVM().BondTypeId(1);
        self.ContractVM().BondType("Contract Bond");

        self.BindDivisionComboBox();
        self.BindWorkCodeComboBox();
        self.BindPartyComboBox();
        self.BindComboBoxContractorBond();
        self.BindContractBondKendoGrid();

        if (self.UserRefId() != 1613) {
            $('#ContractBondKendoGrid').data("kendoGrid").hideColumn(16);
        }

        self.BindKendoPopupWindow();
    }

    self.InitializeForContractBond = function () {
        self.ActivePage("ContractBond");
        self.ContractVM().BondTypeId(1);
        self.ContractVM().BondType("Contract Bond");
        self.HeaderLabelText("Contract Bond");

        self.BindDivisionComboBox();
        self.BindWorkCodeComboBox();
        self.BindPartyComboBox();
        //self.BindComboBoxContractorBond();
    }

    self.InitializeForUpdateContractBond = function () {
        self.ActivePage("UpdateContractBond");
        self.ContractVM().BondTypeId(1);
        self.ContractVM().BondType("Contract Bond");
        self.HeaderLabelText("Contract Bond");

        self.BindDivisionComboBox();
        //self.BindWorkCodeComboBox();
        self.BindPartyComboBox();
        self.BindComboBoxContractorBond();
    }

    self.InitializeManageWorkSupplyOrderPage = function () {
        self.ActivePage("WorkOrder");
        self.ContractVM().BondTypeId(2);
        self.ContractVM().BondType("Work Order");
        self.HeaderLabelText("Work Order");

        self.BindDivisionComboBox();
        self.BindWorkCodeComboBox();
        self.BindPartyComboBox();
        self.BindComboBoxContractorBond();
        self.BindContractBondKendoGrid();
    }

    self.InitializeWorkSupplyOrderPage = function () {
        self.ActivePage("WorkOrder");
        self.ContractVM().BondTypeId(2);
        self.ContractVM().BondType("Work Order");
        self.HeaderLabelText("Work Order");

        self.BindDivisionComboBox();
        self.BindWorkCodeComboBox();
        self.BindPartyComboBox();
    }

    self.ContractVM().BondTypeId.subscribe(function (item) {
        if (item == 1) {
            self.HeaderLabelText("Contract Bond");
            self.BondLabelText("Contract Bond No");
        }
        else if (item == 2) {
            self.HeaderLabelText("Work Order");
            self.BondLabelText("Work Order");
        }
        else if (item == 3) {
            self.HeaderLabelText("Supply Order");
            self.BondLabelText("Supply Order");
        }
        else {
            self.HeaderLabelText("Other Bond/Work/Supply Order");
            self.BondLabelText("Other Bond/Work/Supply Order");
        }
    });

    self.BindPartyComboBox = function () {
        jQuery("#PartyComboBox").kendoComboBox({
            "change": self.SearchContractBondData,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetExpensePartyDetailsAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "PartyWithCode",
            "dataValueField": "PartyId",
            //"template": "<label>#=PartyName# [#=PartyCode#]</label>",
            "filter": "contains",
            "height": 290, "minLength": 3,
            "placeholder": "--Select Party--"
        });
    }

    self.PartyNameChangeEvent = function (e, vm) {
        if (self.ContractVM().PartyId() != "" && self.ContractVM().PartyId() != undefined) {
            //ko.mapping.fromJS(e.sender.dataSource._data.find(d => d.PartyId == e.sender._cascadedValue), {}, self.VendorDetail);
            //expense.ContractVM().PartyId(e.sender._cascadedValue);
        }
        else {
            jQuery("#PartyNameList").data("kendoComboBox").dataSource.read();
        }
    }

    self.BindFinancialYearDropDown = function () {
        jQuery("#FinancialYearDropDown").kendoDropDownList({
            //"change": self.SearchPaymentChecklist,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Common/GetFinanialYearListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "FYYearCode",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "FYYearCode",
            "optionLabel": "--select--"
        });
    };

    self.BindDivisionComboBox = function () {
        jQuery("#DivisionComboBox").kendoComboBox({
            "change": self.SearchContractBondData,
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

    self.BindComboBoxContractorBond = function () {
        jQuery("#ContractBondComboBox").kendoComboBox({
            "change": self.SearchContractBondData,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetDropDownProjectByIdAsDataSource", "data": self.FilterContractBond } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "ContractBondNo",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "Id", //ProjectId
            "placeholder": "--Select CB No--"
        });
    };

    self.FilterContractBond = function () {
        return {
            DivisionId: self.ContractVM().DivisionId(),
            ProjectCategoryId: self.ContractVM().BondTypeId()
        }
    }

    self.BindWorkCodeComboBox = function () {
        jQuery("#WorkCodeComboBox").kendoComboBox({
            "change": self.SearchContractBondData,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetDropDownWorkCodeListAsDataSource", "data": self.FilterWorkCodeByDepartment } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "WorkCodeId",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "WorkId",
            "placeholder": "--select work code--",
            "template": "<span>#: data.WorkCodeId # </span><span>[#: data.WorkCodeTypeId # - #: data.LedgerId # ]</span>",
            "cascadeFrom": "DivisionComboBox",
            "cascadeFromField": "WorkDepartmentId"
            //"template": "#if(data.WorkCodeTypeId != 5){# <span style='background:red;color:white;padding:2px 2px;'>#: data.WorkCodeId # </span>#}else{#<span> #: data.WorkCodeId # </span>#}#",
        });
    }

    self.FilterWorkCodeByDepartment = function () {
        return {
            TypeId: self.ContractVM().DivisionId()
        }
    }

    self.SaveContractBond = function () {
        var url = '/Payment/SaveContractBond';
        var dataToPost = ko.toJSON(_vvm.ContractVM());
        Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.ContractBondSuccessResponse);
    }

    self.ContractBondSuccessResponse = function (response) {
        if (response != null) {
            alertify.alert('Contract Bond Info', 'Data saved successfully!', function () { window.location.reload(true); });
        }
        else
            Common.DisplayError('Provider failed to save data, try again.');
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

    self.AddContractBondParty = function () {
        var cb = new ContractBondPrototype();
        cb.PartyId(jQuery("#PartyComboBox").data("kendoComboBox").value());
        cb.PartyName(self.PartyName());
        cb.PartyCode(self.PartyCode());
        cb.ContractBondNo(jQuery("#ContractBondComboBox").data("kendoComboBox").text());
        cb.Id(jQuery("#ContractBondComboBox").data("kendoComboBox").value());
        
        self.ContractBondList.push(cb);
    }

    self.RemoveContractBond = function (e) {
        self.ContractBondList.remove(this);
    }

    self.UpdateContractBond = function () {
        var url = '/Payment/UpdateContractBondDetail';
        var dataToPost = ko.toJSON(_vvm.ContractBondList());
        Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', self.UpdateBondSuccessResponse);
    }

    self.UpdateBondSuccessResponse = function (response) {
        if (response != null) {
            alertify.alert('Contract Bond Info', 'Data saved successfully!', function () { window.location.reload(true); });
        }
        else
            Common.DisplayError('Provider failed to save data, try again.');
    }

    self.BindKendoPopupWindow = function () {
        $('.kendo-popup-window').kendoWindow({
            modal: true,
            title: "Contract Bond",
            actions: ["Close"],
            visible: false,
            position: {
                top: 60, // or "100px"
                left: "30%"
            },
            width: "40%",// height: "35%"
        });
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
            "pageable": { "input": true, "buttonCount": 5, pageSizes: [10,50, 100, 500] }, resizable: true,
            "sortable": true, "filterable": true, "scrollable": { "height": "200px" },
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Payment/GetContractBondsAsDataSource", "data": self.ContractVM() } },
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