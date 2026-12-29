var checkduplicateWC = function (field, rules, i, options) {
    var count = 0;
    $.each(workCircleKOVM.workCircleMasterVMList(), function (index, val) {

        if (field.val().toLowerCase() == val.WorkCircleMasterVM.WorkCircle().toLowerCase()) {
            count = count + 1;
        }

    });
    if (count > 1) {
        return "Work Circle/Division already exists";
    }
};

var checkDuplicate = function (field, rules, i, options) {
    var count = 0; var returnmesage = '';
    $.each(workCircleKOVM.WorkCircleVM().WorkCircleMasterVM().WorkCircleDetails_PMS(), function (index, val) {
        if (field.val() == val.SectorID()) {
            count = count + 1;
        }
    })
    if (count > 1) {
        returnmesage = "Sector already selected";
        return returnmesage;
    }
    else
        return false;
}

var checkDuplicateVillageName = function (field, rules, i, options) {
    var count = 0; var returnmesage = '';
    $.each(workCircleKOVM.WorkCircleVM().WorkCircleMasterVM().WorkCircleDetails_PMS(), function (index, val) {
        if (field.val() == val.VillageID()) {
            count = count + 1;
        }
    })
    if (count > 1) {
        returnmesage = "Village already selected";
        return returnmesage;
    }
    else
        return false;
}

var checkDuplicateSectorGrid = function (field, rules, i, options) {
    var count = 0; var returnmesage = ''
    var name = (field[0].id).split('_');
    if (name != '' && name.length > 0) {
        var SectorId = (field.val());
        var WorkCodeId = name[1];
        var result = '';
        if (workCircleKOVM.workCircleMasterVMList().length > 0) {
            $.each(workCircleKOVM.workCircleMasterVMList(), function (index, val) {
                if (val.WorkCircleCode() == WorkCodeId) {
                    $.each(val.WorkCircleDetails_PMS(), function (index_c, val_c) {
                        if (val_c.SectorID() == SectorId) {
                            count = count + 1;
                        }
                    });
                }
            });
            if (count > 1) {
                returnmesage = "Sector already exists for this work circle";
                return returnmesage;
            }
        }
    }
}

var checkDuplicateVillageGrid = function (field, rules, i, options) {
    var count = 0; var returnmesage = ''
    var name = (field[0].id).split('_');
    if (name != '' && name.length > 0) {
        var VillageId = (field.val());
        var WorkCodeId = name[1];
        var result = '';
        if (workCircleKOVM.workCircleMasterVMList().length > 0) {
            $.each(workCircleKOVM.workCircleMasterVMList(), function (index, val) {
                if (val.WorkCircleCode() == WorkCodeId) {
                    $.each(val.WorkCircleDetails_PMS(), function (index_c, val_c) {
                        if (val_c.VillageID() == VillageId) {
                            count = count + 1;
                        }
                    });
                }
            });
            if (count > 1) {
                returnmesage = "Village already exists for this work circle";
                return returnmesage;
            }
        }
    }
}