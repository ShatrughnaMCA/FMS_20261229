
var AllocationPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.PrimaryBudgetId = ko.observable();
    self.AccountCategoryId = ko.observable();
    self.AccountHeadId = ko.observable();
    self.PrimaryAccountId = ko.observable();
    self.IntermediateAccountId = ko.observable();
    self.DepartmentId = ko.observable();
    self.TypeId = ko.observable();
    self.ProjectCategoryId = ko.observable();
    self.ProjectCategoryName = ko.observable();
    self.ProjectTypeId = ko.observable();
    self.Sector_VillageId = ko.observable();
    self.IsVillageVal = ko.observable();
    self.WorkCircleId = ko.observable();
    self.WorkCodeId = ko.observable();
    self.ProjectId = ko.observable();
    self.BudgetAmount = ko.observable();
    self.IsVisible = ko.observable(false);
    self.AccountCategory = ko.observable();
    self.AccountHead = ko.observable();
    self.PrimaryAccount = ko.observable();
    self.IntermediateAccount = ko.observable();
    self.WorkCircle = ko.observable();
    self.WorkCode = ko.observable();
    self.Project = ko.observable();
    self.IsAllocatedBudgetExist = false;

    self.FinancialYearId = ko.observable(2);
    self.FinancialYearCode = ko.observable();
}

var WorkCodePrototype = function () {
    var self = this;
    self.WorkCodeId = ko.observable();
    self.WorkAccountCode = ko.observable();
    self.WorkCodeDescription = ko.observable();
    self.WorkDepartmentId = ko.observable();
}

var FinancialYearVM = function () {
    var self = this;
    self.Id = ko.observable();
    self.FYStartDate = ko.observable();
    self.FYEndDate = ko.observable();
    self.FYYearCode = ko.observable();
    self.FinancialYear = ko.computed(function () {
        if (self.FYYearCode() != undefined)
            return self.FYYearCode().substring(2);
    }, self);
}

var BudgetAllocation = function () {
    var self = this;

    self.budgetAllocationData = ko.observable(new AllocationPrototype());
    self.primaryBudgetAllocationDetailVM = ko.observableArray([]);
    self.WorkCode = ko.observable(new WorkCodePrototype());
    self.DepartmentDropDown = ko.observableArray([]);
    self.ProjectTypeDropDown = ko.observableArray([]);
    self.ProjectCategoryDropDown = ko.observableArray([]);
    self.WorkCircleDropDown = ko.observableArray([]);
    self.WorkCodeDropDown = ko.observableArray([]);
    self.ProjectCodeDropDown = ko.observableArray([]);
    //self.IsVisible = ko.observable(false);
    self.IsRemainingDropDown = ko.observable(false);

    self.FinancialYear = ko.observable(new FinancialYearVM());
    self.FinancialYears = ko.observableArray();
    self.IsWorkCodeExists = ko.observable(true);
    self.DataAsDataSource = ko.observable([]);

    self.DisplayBasicData = function (Id) {
        if (Id != '') {
            Id = parseInt(Id);
            self.FinancialYear().Id(Id);
            self.budgetAllocationData().FinancialYearId(Id);
            Common.Ajax('GET', '/Budget/GetBudgetAllocationData', { FinancialYearId: self.FinancialYear().Id() }, 'json', BasicDataSuccessHandler);
        }
        else
            Common.Ajax('GET', '/Budget/GetBudgetAllocationData', { FinancialYearId: 2 }, 'json', BasicDataSuccessHandler);

        function BasicDataSuccessHandler(response) {
            ko.mapping.fromJS(response.Departments, {}, self.DepartmentDropDown);
            ko.mapping.fromJS(response.FinancialYears, {}, self.FinancialYears);
            ko.mapping.fromJS(response.FinancialYear, {}, self.FinancialYear);
            
            $.each(self.FinancialYears(), function (index, val) {
                if (Id == "")
                    Id = 1;
                if (val.Id() == Id)
                    FYYearCode = val.FYYearCode();
            });
            self.FinancialYear().FYYearCode(FYYearCode);
            self.budgetAllocationData().IsAllocatedBudgetExist = response.IsAllocatedBudgetExist;
            if (response.IsAllocatedBudgetExist == true) {
                budgetAllocation.SearchBudgetAllocations();
            }
        }
    }

    self.displayBudget = function (Id, FYYearCode) {
        if (isNaN(Id)) {
            Id = Id();
            FYYearCode = FYYearCode();
        }

        self.FinancialYear().Id(Id);
        self.FinancialYear().FYYearCode(FYYearCode);
        self.budgetAllocationData().FinancialYearId(Id);
        self.budgetAllocationData().FinancialYearCode(FYYearCode);
        Common.Ajax('GET', '/Budget/GetBudgetAllocationData', { FinancialYearId: self.FinancialYear().Id() }, 'json', BudgetAllocationVMSuccessHandler);
    }

    function BudgetAllocationVMSuccessHandler(response)
    {
        ko.mapping.fromJS(response.Departments, {}, self.DepartmentDropDown);
        ko.mapping.fromJS(response.FinancialYears, {}, self.FinancialYears);
        ko.mapping.fromJS(response.FinancialYear, {}, self.FinancialYear);
        budgetAllocation.SearchBudgetAllocations();
    }

    self.displayBudgetOnEdit = function (Id) {
        if (Id != '') {
            Id = parseInt(Id);
            self.FinancialYear().Id(Id);
            self.budgetAllocationData().FinancialYearId(Id);
            Common.Ajax('GET', '/Budget/GetBudgetAllocationData', { FinancialYearId: self.FinancialYear().Id() }, 'json', BudgetAllocationVMSuccessHandler);
        }
        else
            Common.Ajax('GET', '/Budget/GetBudgetAllocationData', { FinancialYearId: 0 }, 'json', BudgetAllocationVMSuccessHandler);
        function BudgetAllocationVMSuccessHandler(response) {
            ko.mapping.fromJS(response.Departments, {}, self.DepartmentDropDown);
            ko.mapping.fromJS(response.FinancialYears, {}, self.FinancialYears);
            ko.mapping.fromJS(response.FinancialYear, {}, self.FinancialYear);
            $.each(self.FinancialYears(), function (index, val) {
                if (Id == "")
                    Id = 1;
                if (val.Id() == Id)
                    FYYearCode = val.FYYearCode();
            });
            self.FinancialYear().FYYearCode(FYYearCode);
            budgetAllocation.SearchBudgetAllocations();
        }
    }

    self.Back = function () {
        window.location.href = "/Budget/Index/198";
    }

    self.budgetAllocationData().DepartmentId.subscribe(function (item) {
        if (item != undefined && item != "") {

            var IsWorkCircleExits = ko.utils.arrayFirst(self.DepartmentDropDown(), function (data) {
                if (data.DepartmentId() == parseInt(item))
                    return data.IsWorkCircle() == true;
            });

            self.ProjectTypeDropDown([]);
            self.WorkCircleDropDown([]);
            self.ProjectCodeDropDown([]);
            self.loadProjectTypeList(item, 0);
            budgetAllocation.budgetAllocationData().WorkCodeId('');

            if (IsWorkCircleExits) {
                self.IsWorkCodeExists(true);
                self.loadWork_CirclesByDepartment(item);
            } else {
                self.IsWorkCodeExists(false);
                self.loadWorkCodeByDepartment(item);
            }
        }
        else {
            self.ProjectCodeDropDown([]);
            self.ProjectTypeDropDown([]);
            self.WorkCircleDropDown([]);
            self.ProjectCodeDropDown([]);
        }
    });

    self.loadWork_CirclesByDepartment = function (DepartmentValue) {
        if (DepartmentValue != "") {
            Common.Ajax('GET', '/Budget/GetWorkCircleDropDownByDepartment', { DepartmentId: DepartmentValue }, 'json', WorkCircleByDepartmentSuccessHandler);
            function WorkCircleByDepartmentSuccessHandler(response) {
                if (response.length > 0) {
                    ko.mapping.fromJS(response, {}, self.WorkCircleDropDown);
                }
                else {
                    self.WorkCircleDropDown([]);
                }
            }
        }
    }

    self.loadWorkCodeByDepartment = function (departmentId) {
        Common.Ajax('GET', '/Budget/GetAllWorkCodeDropDownByDepartmentId', { departmentId: departmentId }, 'json', WorkCodeDepartmentSuccessHandler);
        function WorkCodeDepartmentSuccessHandler(response) {
            ko.mapping.fromJS(response, {}, self.WorkCodeDropDown);
        }
    }

    self.budgetAllocationData().WorkCircleId.subscribe(function (item) {
        if (item != undefined && item != "") {
            //WorkCode Drop Down
            Common.Ajax('GET', '/Budget/GetAllWorkCodeDropDownByWorkCircleId', { workCircleId: item }, 'json', WorkCodeGetSuccessHandler);
            function WorkCodeGetSuccessHandler(response) {
                ko.mapping.fromJS(response, {}, self.WorkCodeDropDown);
            }
        } else {
            ko.mapping.fromJS([], {}, self.WorkCodeDropDown);
            budgetAllocation.budgetAllocationData().WorkCodeId('');
        }
    })

    self.loadProjectTypeList = function (item, CatId) {
        if (item != null && item != "") {
            Common.Ajax('GET', '/Budget/GetProjectTypeDropDown', { ProjectCategory: item }, 'json', TypeSuccessHandler);
            function TypeSuccessHandler(response) {
                if (response.length > 0) {
                    ko.mapping.fromJS(response, {}, self.ProjectTypeDropDown);
                }
            }
        }
    }

    self.loadVillSectorDropDownList = function (ProjectCategoryValue, DepartmentValue) {
        if (ProjectCategoryValue != null && ProjectCategoryValue != "") {
            Common.Ajax('GET', '/Budget/GetVillSectorFlagForDropDown', { DepartmentId: DepartmentValue, ProjectCategoryId: ProjectCategoryValue }, 'json', TypeSuccessHandler);
            function TypeSuccessHandler(response) {
                if (response.length > 0) {
                    ko.mapping.fromJS(response, {}, self.Village_Sector);
                }
                else {
                    self.Village_Sector([]);
                    self.Vill_Sect_DropDown([]);
                    self.WorkCircleDropDown([]);
                    //Common.DisplayError("Sector/Village Not Found.");
                }
            }
        }
        else {
            self.Village_Sector([]);
            self.Vill_Sect_DropDown([]);
            self.WorkCircleDropDown([]);
        }
    }


    self.budgetAllocationData().IsVillageVal.subscribe(function (item) {
        var DepartmentValue = self.budgetAllocationData().DepartmentId();
        var ProjectCategoryValue = 0;
        var VillSectorValue = self.budgetAllocationData().IsVillageVal();

        if (VillSectorValue != undefined && DepartmentValue != undefined && ProjectCategoryValue != undefined) {
            self.loadVillages_Sectors(ProjectCategoryValue, DepartmentValue, VillSectorValue);
        }
    });

    self.loadVillages_Sectors = function (ProjectCategoryValue, DepartmentValue, VillSectorValue) {
        if (ProjectCategoryValue != null && DepartmentValue != "" && VillSectorValue != "") {
            Common.Ajax('GET', '/Budget/GetVillSectorDropDown', { DepartmentId: DepartmentValue, ProjectCategoryId: ProjectCategoryValue, VillSectorValue: VillSectorValue }, 'json', VillageSectorSuccessHandler);
            function VillageSectorSuccessHandler(response) {
                if (response.length > 0) {
                    ko.mapping.fromJS(response, {}, self.Vill_Sect_DropDown);
                }
                else {
                    self.Village_Sector([]);
                    self.Vill_Sect_DropDown([]);
                    self.WorkCircleDropDown([]);
                    Common.DisplayError("No Village/Sector Exists.");
                }
            }
        }
        else {
            self.Vill_Sect_DropDown([]);
            self.WorkCircleDropDown([]);
        }
    }

    self.budgetAllocationData().Sector_VillageId.subscribe(function (item) {
        var DepartmentValue = self.budgetAllocationData().DepartmentId();
        var ProjectCategoryValue = 0;
        var VillSectorValue = self.budgetAllocationData().IsVillageVal();
        var SectorVillageId = parseInt(item);
        if (item == "") {
            self.WorkCircleDropDown([]);
        }
        else if (VillSectorValue != undefined && DepartmentValue != undefined && ProjectCategoryValue != undefined && SectorVillageId != undefined) {
            self.loadWork_Circles(ProjectCategoryValue, DepartmentValue, VillSectorValue, SectorVillageId);
        }
    });

    self.loadWork_Circles = function (ProjectCategoryValue, DepartmentValue, VillSectorValue, SectorVillageId) {
        if (ProjectCategoryValue != null && DepartmentValue != "" && VillSectorValue != "" && SectorVillageId != "") {
            Common.Ajax('GET', '/Budget/GetWorkCircleDropDown', { DepartmentId: DepartmentValue, ProjectCategoryId: ProjectCategoryValue, VillSectorValue: VillSectorValue, SectorVillage: SectorVillageId }, 'json', WorkCircleSuccessHandler);
            function WorkCircleSuccessHandler(response) {
                if (response.length > 0) {
                    ko.mapping.fromJS(response, {}, self.WorkCircleDropDown);
                }
                else {
                    self.WorkCircleDropDown([]);
                    Common.DisplayError("No Work Circle Exists.");
                }
            }
        }
    }

    self.budgetAllocationData().WorkCodeId.subscribe(function (item) {
        if (item != undefined && item != "") {
            Common.Ajax('GET', '/Budget/GetProjectCodeDropDown', { WorkCode: item }, 'json', ProjectCodeGetSuccessHandler);
            function ProjectCodeGetSuccessHandler(response) {
                ko.mapping.fromJS(response, {}, self.ProjectCodeDropDown);
            }
        } else {
            ko.mapping.fromJS([], {}, self.ProjectCodeDropDown);
            budgetAllocation.budgetAllocationData().ProjectId('');
        }
    });

    self.editBudgetGrid = function (budget) {
        var YearId = self.FinancialYear().Id();
        window.location.href = "/Budget/Edit?id=" + budget.Id + "&YearId=" + YearId;
    }
   
    //self.SearchBudgetAllocation = function () {
    //    var gridWidget = $("#BudgetAllocationGrid").data("kendoGrid");
    //    kendo.ui.progress(gridWidget.element, true);
        
    //    var dataToSend = self.budgetAllocationData();
    //    //var url = '/Budget/SearchBudgetAllocation';
    //    var url = '/Budget/SearchAllocatedBudgetAsDataSource';
    //    self.budgetAllocationData().PrimaryBudgetId(self.FinancialYear().Id());
    //    var dataToPost = ko.toJSON(self.budgetAllocationData());
    //    Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', successBudgetAllocationSearchHandler);

    //    function successBudgetAllocationSearchHandler(response) {
    //        if (response != null) {
    //            if (response.length != 0) {
    //                //ko.mapping.fromJS(response, {}, self.primaryBudgetAllocationDetailVM);
    //                var grid = $("#BudgetAllocationGrid").data("kendoGrid");
    //                var dataSource = new kendo.data.DataSource({ data: response.Data, pageSize: 10, sort: { field: 'Id', dir: 'desc' } });
    //                grid.setDataSource(dataSource);
    //                //grid.dataSource.read();
                   
    //                Common.DisplaySuccess("Data loaded Successfully!");
    //            }
    //            else {
    //                self.primaryBudgetAllocationDetailVM.removeAll();
    //                Common.DisplayError("No record found!");
    //            }
    //        }
    //        else {
    //            self.primaryBudgetAllocationDetailVM.removeAll();
    //            Common.DisplayError("No record found!");
    //        }
    //        kendo.ui.progress(gridWidget.element, false);
    //    }
    //}

    self.AutoFitColumnDataBoundEvent = function (e) {
        for (var i = 0; i < this.columns.length; i++) {
            this.autoFitColumn(i);
        }
    }

    self.FilterSearchParameterForBudget = function () {
        self.budgetAllocationData().FinancialYearId(self.FinancialYear().Id());
        return ko.toJS(self.budgetAllocationData());
        //self.FinancialYear().Id(Id);
        //self.budgetAllocationData().FinancialYearId(Id);
    }

    self.SearchBudgetAllocations = function () {
        //var dataToSend = self.budgetAllocationData();
        jQuery("#AllocatedBudged").kendoGrid({
            "dataBound": self.AutoFitColumnDataBoundEvent,
            "columns": [
                { "title": "Id", "headerAttributes": { "data-field": "Id", "data-title": "Id" }, "hidden": true, "field": "Id", "encoded": true },
                { "title": "Department", "headerAttributes": { "data-field": "DepartmentName", "data-title": "DepartmentName" }, "hidden": true, "field": "DepartmentName", "encoded": true },
                { "title": "Ac Head", "headerAttributes": { "data-field": "AccountHead", "data-title": "AccountHead" }, "hidden": true, "field": "AccountHead", "encoded": true },
                { "title": "Pr Account", "headerAttributes": { "data-field": "PrimaryAccount", "data-title": "PrimaryAccount" }, "hidden": true, "field": "PrimaryAccount", "encoded": true },
                { "title": "Sec Account", "headerAttributes": { "data-field": "IntermediateAccount", "data-title": "IntermediateAccount" }, "hidden": true, "field": "IntermediateAccount", "encoded": true },
                { "title": "Division", "headerAttributes": { "data-field": "WorkCircle", "data-title": "WorkCircle" }, "field": "WorkCircle", "encoded": true, width: "150px" },
                { "title": "Budget Type", "headerAttributes": { "data-field": "ProjectType", "data-title": "ProjectType" }, "field": "ProjectType", "encoded": true, width: "170px" },
                { "title": "Work Code", "headerAttributes": { "data-field": "WorkCode", "data-title": "WorkCode" }, "field": "WorkCode", "encoded": true, width: "120px" },
                { "title": "Work Code Description", "headerAttributes": { "data-field": "WorkCodeDescription", "data-title": "WorkCodeDescription" }, "field": "WorkCodeDescription", "encoded": true },
                //{ "title": "Proposed Budget", "headerAttributes": { "data-field": "ProposedBudget", "data-title": "ProposedBudget" }, "field": "ProposedBudget", "encoded": true, width: "150px"},
                { "title": "Proposed Budget", "headerAttributes": { "data-field": "ProposedBudget", "data-title": "ProposedBudget" }, "field": "ProposedBudget", "encoded": true, width: "150px", culture: "en-IN", format: "{0:##,###}", "attributes": { "class": "text-right" } },
                { "title": "Revised Budget", "headerAttributes": { "data-field": "BudgetAmount", "data-title": "BudgetAmount" }, "field": "BudgetAmount", "encoded": true, width: "150px", culture: "en-IN", format: "{0:##,###}", "attributes": { "class": "text-right" } },
                {
                    command: [{
                        name: "view",
                        // for click to work when there is template, add class "k-grid-[command.name]" to some element, otherwise the click handler will not be triggered
                        template: "<a href='' class='lbl-view k-grid-view'><span class='k-icon k-i-preview k-i-eye k-icon-24 k-i-view'></span>View</a>",
                        //template: "#if(BudgetAmount == '0') {#<div class='customClass'>View</div>#} else{#-- #}#",
                        click(e) {
                            //kendo.alert("Settings clicked!");
                            // prevent page scroll position change
                            e.preventDefault();
                            // e.target is the DOM element representing the button
                            var tr = $(e.target).closest("tr"); // get the current table row (tr)
                            // get the data bound to the current table row
                            var data = this.dataItem(tr);
                            //console.log("Details for: " + data.Id);
                            if (data.BudgetAmount == 0) {
                                kendo.alert("Budget is not allocated");
                            }
                            else {
                                budgetAllocation.editBudgetGrid(data);
                            }
                            
                        }
                    }],
                    width: "120px"
                }
            ],
            "pageable": { "input": true, "buttonCount": 5, pageSizes: [10, 50, 100] }, resizable: true,
            "sortable": true, "filterable": true, "scrollable": { "height": "200px" }, //groupable: true,
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Budget/SearchAllocatedBudgetAsDataSource", "data": self.FilterSearchParameterForBudget } },
                "pageSize": 10, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [], 
                //"sort": [{ "field": "Id", "dir": "desc" }],
                "schema": {
                    "data": "Data",
                    "total": "Total",
                    "model": {
                        "fields": {
                            "Id": { "type": "number" },
                            "DepartmentName": { "type": "string", "defaultValue": null },
                            "AccountHead": { "type": "string" },
                            "PrimaryAccount": { "type": "string", "defaultValue": null },
                            "IntermediateAccount": { "type": "string" },
                            "WorkCircle": { "type": "string" },
                            "WorkCode": { "type": "string" },
                            "ProjectType": { "type": "string" },
                            "BudgetAmount": { "type": "number" },
                            "WorkCodeTypeId": { "type": "number" },
                            "LegacyAccountCode": { "type": "string" },
                            "WorkCodeDescription": { "type": "string" }
                        }
                    }
                }
            }
        });
    }

}