var WorkCircleDetails = function (data) {
    var self = this;
    self.CircleCodeUID = ko.observable();
    self.WorkCircleCode = ko.observable();
    self.SectorID = ko.observable();
    self.BlockID = ko.observableArray();
    self.isVisible = ko.observable(data);
    self.IsVillage = ko.observable(false);
    self.VillageID = ko.observable();
    self.IsActive = ko.observable(true);
    self.BlockList = ko.observable();
    self.IsFirstRow = ko.observable();
    self.SectorName = ko.observable();
    self.BlockName = ko.observable();
    self.IsVillageName = ko.observable();
}

var WorkCircleMaster = function () {
    var self = this;
    self.WorkCircleCode = ko.observable();
    self.WorkCircle = ko.observable();
    self.ProjectCategory = ko.observable();
    self.ProjectType = ko.observable();
    self.isVisible = ko.observable();
    self.IsActive = ko.observable();
    self.ProjectCategoryName = ko.observable();
    self.ProjectTypeName = ko.observable();
    self.WorkCircleDetails_PMS = ko.observableArray([]);
    self.WorkCircleDetails_PMS.push(new WorkCircleDetails(false));
    self.IsTaskCollapsable = ko.observable();
}

var WorkCircleVM = function () {
    var self = this;
    self.WorkCircleMasterVM = ko.observable(new WorkCircleMaster());
    self.WorkCircleDetailsVM = ko.observableArray([]);
    self.WorkCircleDetailsVM.push(new WorkCircleDetails(false));
    self.isVisible = ko.observable();
}

function Arrayfilter(projectWorkCircle) {

    if (workCircleKOVM.workCircleMasterVMList_Old().length > 0) {

        ko.utils.arrayForEach(workCircleKOVM.workCircleMasterVMList_Old(), function (projectWorkCircle_Old) {

            if (projectWorkCircle_Old.WorkCircleCode() == projectWorkCircle.WorkCircleCode()) {

                var unmapped = ko.mapping.toJS(projectWorkCircle_Old);// unmapped object form old array 
                var objprojectWorkOld = ko.mapping.fromJS(unmapped); // mapped or convert object to observable object
                workCircleKOVM.workCircleMasterVMList.replace(projectWorkCircle, objprojectWorkOld); // replace that observable object in that array/list

            }
        });
    }
}

function ArrayfilterSector(projectWorkCircle) {

    if (workCircleKOVM.workCircleMasterVMList_Old().length > 0) {

        ko.utils.arrayForEach(workCircleKOVM.workCircleMasterVMList_Old(), function (projectWorkCircle_Old) {

            if (projectWorkCircle_Old.WorkCircleCode() == projectWorkCircle.WorkCircleCode()) {

                ko.utils.arrayForEach(projectWorkCircle_Old.WorkCircleDetails_PMS(), function (Worklist) {
                    if (Worklist.CircleCodeUID() == projectWorkCircle.CircleCodeUID()) {
                        var unmapped = ko.mapping.toJS(Worklist);// unmapped object form old array 
                        var objprojectWorkOld = ko.mapping.fromJS(unmapped); // mapped or convert object to observable object

                        ko.utils.arrayForEach(workCircleKOVM.workCircleMasterVMList(), function (circleList) {

                            if (circleList.WorkCircleCode() == projectWorkCircle.WorkCircleCode()) {
                                ko.utils.arrayForEach(circleList.WorkCircleDetails_PMS(), function (circleWList) {
                                    if (circleWList.CircleCodeUID() == projectWorkCircle.CircleCodeUID()) {
                                        circleList.WorkCircleDetails_PMS.replace(projectWorkCircle, objprojectWorkOld);
                                        return true;
                                    }
                                });
                            }
                        })
                    }
                });
            }
        });
    }
}

var WorkCircleKOVM = function () {

    var self = this;
    self.SectorArray = ko.observableArray();
    self.VillageArray = ko.observableArray();

    self.SectorArray_Add = ko.observableArray();
    self.VillageArray_Add = ko.observableArray();

    self.ProjectCatList = ko.observableArray([]);
    self.ProjectTypeList = ko.observableArray([]);
    self.workCircleMasterVMList = ko.observableArray([]);
    self.workCircleMasterVMList_Old = ko.observableArray([]);
    self.workCircleMasterVMList_Deleted = ko.observableArray([]);

    self.workCircleDetailsList_Deleted = ko.observableArray([]);
    self.workCircle_ResultMessage = ko.observableArray([]);

    self.visible = ko.observable(false);
    self.WorkCircleVM = ko.observable(new WorkCircleVM());

    self.workCircleDeletedArray = ko.observableArray([]);
    self.OldWorkCircleDetails = ko.observableArray([]);

    self.WorkCircleVM().WorkCircleMasterVM().ProjectCategory.subscribe(function (data) {
        if (data != undefined) {
            var _WorkCircleId = self.WorkCircleVM().WorkCircleMasterVM().WorkCircleCode();
            Common.Ajax('GET', '/Setup/GetWorkCircleSectorVillage', { ProjectCategory: parseInt(data), WorkCircleId: parseInt(_WorkCircleId) }, 'json', WorkCircleSectorVillageSuccessHandler);

            function WorkCircleSectorVillageSuccessHandler(response) {
                ko.mapping.fromJS(response.Village, {}, self.VillageArray_Add);
                ko.mapping.fromJS(response.Sector, {}, self.SectorArray_Add);
            }
        }
    })

    self.EditWorkCircleData = function (data) {
        if (data != undefined) {
            Common.Ajax('GET', '/Setup/GetWorkCircleByWorkCircleId', { WorkCircleId: parseInt(data) }, 'json', WorkCircleByWorkCircleIdSuccessHandler);

            function WorkCircleByWorkCircleIdSuccessHandler(response) {
                ko.mapping.fromJS(response.WorkCircleMasterVM, {}, self.WorkCircleVM().WorkCircleMasterVM);
                if (response.WorkCircleMasterVM.WorkCircleDetails_PMS != "")
                    ko.mapping.fromJS(response.WorkCircleMasterVM.WorkCircleDetails_PMS, {}, self.WorkCircleVM().WorkCircleMasterVM().WorkCircleDetails_PMS);
                else
                    self.WorkCircleVM().WorkCircleMasterVM().WorkCircleDetails_PMS.push(new WorkCircleDetails(false));
            }
        }
    }

    self.getWorkCircleDropDownData = function (data) {

        Common.Ajax('GET', '/Setup/GetWorkCircleDropDown', null, 'json', WorkCircleDropDownSuccessHandler);

        function WorkCircleDropDownSuccessHandler(response) {
            ko.mapping.fromJS(response.Village, {}, self.VillageArray);
            ko.mapping.fromJS(response.Sector, {}, self.SectorArray);
            ko.mapping.fromJS(response.Village, {}, self.VillageArray_Add);
            ko.mapping.fromJS(response.Sector, {}, self.SectorArray_Add);
            ko.mapping.fromJS(response.DepartmentList, {}, self.ProjectCatList);
        }
    }

    self.getWorkCircleDropDownData();

    self.GetData = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/Setup/GetAllWorkCodeData',
            success: function (response) {
                if (response != null) {
                    ko.mapping.fromJS(response, {}, self.workCircleMasterVMList);
                } else {
                    alertify.error("There is no Work Circle.").dismissOthers();
                    window.location.href = '/';
                }
            },
            error: function (textStatus, errorThrown) {
                alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
            }
        });
    }

    self.GetWorkCircleData = function () {
        $("#loader").show();
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/Setup/GetAllWorkCodeData',
            success: function (response) {
                if (response != null) {
                    ko.mapping.fromJS(response, {}, self.workCircleMasterVMList);
                    ko.mapping.fromJS(response, {}, self.workCircleMasterVMList_Old);
                } else {
                    $("#loader").hide();
                }
            },
            error: function (objAjaxRequest, strError) {
                var respText = objAjaxRequest.responseText;
                $("#loader").hide();
            }
        });
    }

    self.btnCancel = function () {
        history.back(-1);
    }

    self.CancelData = function () {
        window.location.href = "/Setup/ManageWorkCircle";
    }

    self.editWorkCircle = function (workCircle) {
        workCircle.isVisible(true);
    }

    self.editWorkCircleDetails = function (workCircledetails) {
        workCircledetails.isVisible(true);
    }

    self.clearWorkCircle = function (workCircle) {
        alertify.confirm('Information!', 'Are you want to undo all the changes for this record?', function () {
            Arrayfilter(workCircle);
        }
            , function () {
                // no
            });
    }

    self.addWorkCircle_Grid = function (data) {
        if (data != null) {
            if (data.WorkCircleCode() != null) {
                ko.utils.arrayForEach(workCircleKOVM.workCircleMasterVMList(), function (circle) {
                    if (circle.WorkCircleMasterVM.WorkCircleCode() == data.WorkCircleCode()) {
                        circle.WorkCircleDetailsVM.push({
                            CircleCodeUID: ko.observable(0),
                            WorkCircleCode: ko.observable(data.WorkCircleCode()),
                            SectorID: ko.observable(),
                            BlockID: ko.observableArray(),
                            SectorName: ko.observable(),
                            BlockName: ko.observable(),
                            isVisible: ko.observable(true),
                            BlockList: ko.observable(),
                            IsFirstRow: ko.observable(false),
                            IsVillage: ko.observable(false),
                            VillageID: ko.observable(),
                            IsActive: ko.observable(true),
                            IsVillageName: ko.observable()
                        });
                    }
                });
            }
        }
    }

    self.removeWorkCircle_Grid = function (data) {
        alertify.confirm('Information!', 'Are you want to delete this work circle?', function () {
            if (workCircleKOVM.workCircleMasterVMList().length > 0) {
                data.IsActive(false);
            }
        }
            , function () {
                // no
            });
    }

    self.addWorkCircle = function () {
        self.WorkCircleVM().WorkCircleMasterVM().WorkCircleDetails_PMS.push(new WorkCircleDetails(true));
    }

    self.removeWorkCircle = function (row) {
        self.WorkCircleVM().WorkCircleMasterVM().WorkCircleDetails_PMS.remove(row);
    }

    self.SaveData = function () {
        $("#loader").show();
        var data = [];
        if ($("#WorkCircleInputs").validationEngine('validate', { validateNonVisibleFields: true })) {

            var url = '/Setup/AddWorkCircle';
            var dataToPost = ko.toJSON(workCircleKOVM.WorkCircleVM());
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', SuccessDocumentSaveHandler);

            function SuccessDocumentSaveHandler(response) {
                if (response != null) {
                    if (response.Status == 5) {
                        Common.DisplaySuccess(response.Message);
                        window.location.href = "/Setup/ManageWorkCircle";
                    }
                    else { Common.DisplayError(response.Message); }
                }
            }
        }
    }
}