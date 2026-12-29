
var DocumentNumberingScheme = function (data) {
    var self = this;
    self.Id = ko.observable();
    self.ModuleName = ko.observable();
    self.FinancialYear = ko.observable();
    self.DocDesc = ko.observable();
    self.DocType = ko.observable();
    self.DocStartDate = ko.observable();
    self.DocEndDate = ko.observable();
    self.DocMode = ko.observable();
    self.DocPrefix = ko.observable();
    self.DocSuffix = ko.observable();
    self.DocBodyLen = ko.observable();
    self.DocTotalLen = ko.observable();
    self.DocNumFill = ko.observable();
    self.DocCharFill = ko.observable();
    self.DocStartNo = ko.observable();
    self.DocEndNo = ko.observable();
    self.DocCurrNo = ko.observable();
    self.BranchId = ko.observable();
    self.CreatedOn = ko.observable();
    self.CreatedBy = ko.observable();
    self.ModifiedOn = ko.observable();
    self.ModifiedBy = ko.observable();

    if (data != null)
        ko.mapping.fromJS(data, {}, self);
}

var DocumentNumberingSchemeKOVM = function () {
    var self = this;
    self.DocumentNumberingSchemeVM = ko.observable(new DocumentNumberingScheme(null));
    self.ModuleList = ko.observableArray();
    self.StyleList = ko.observableArray();
    self.DocModeList = ko.observableArray();
    self.FinancialYearList = ko.observableArray();

    self.IsEnableStyle = ko.observable(false);
    self.IsEnableFillChar = ko.observable(false);

    self.DocumentNumberingSchemeVM().DocStartNo = ko.computed(function () {
        var _bodyLength = self.DocumentNumberingSchemeVM().DocBodyLen();
        if (_bodyLength != undefined && _bodyLength != "" && _bodyLength != 0) {
            return 1
        } else { self.DocumentNumberingSchemeVM().DocBodyLen(2); return 1; }
    }, this);

    self.DocumentNumberingSchemeVM().DocEndNo = ko.computed(function () {
        var _bodyLength = self.DocumentNumberingSchemeVM().DocBodyLen();
        if (_bodyLength != undefined && _bodyLength != "" && _bodyLength != 0) {
            return ((Math.pow(10, parseInt(_bodyLength))) - 1)
        } else { self.DocumentNumberingSchemeVM().DocBodyLen(2); return 99; }
    }, this);

    self.GetDocumentNumberingSchemeDropDown = function () {
        Common.Ajax('GET', '/Setup/GetDocumentNumberingSchemeDropDown', null, 'json', DocumentNumberingSuccessHandler);

        function DocumentNumberingSuccessHandler(response) {
            ko.mapping.fromJS(response.ModuleList, {}, documentNumberingSchemeKOVM.ModuleList);
            ko.mapping.fromJS(response.StyleList, {}, documentNumberingSchemeKOVM.StyleList);
            ko.mapping.fromJS(response.DocModeList, {}, documentNumberingSchemeKOVM.DocModeList);
            ko.mapping.fromJS(response.FinancialYearList, {}, documentNumberingSchemeKOVM.FinancialYearList);
        }
    }

    self.DocumentNumberingSchemeVM().DocType.subscribe(function (data) {
        var flag = false;
        if (data != undefined) {
            if (data == "Numeric") {
                flag = true;
                self.DocumentNumberingSchemeVM().DocSuffix('');
                self.DocumentNumberingSchemeVM().DocPrefix('');
            }
            self.IsEnableStyle(flag);
        }
    })

    self.DocumentNumberingSchemeVM().DocNumFill.subscribe(function (data) {
        var flag = false;
        if (data != undefined) {
            if (data == true) {
                flag = true;
                self.DocumentNumberingSchemeVM().DocCharFill('');
            }
            self.IsEnableFillChar(flag);
        }
    })

    self.SaveData = function () {
        if ($("#addEditDocument").validationEngine('validate', { validateNonVisibleFields: false })) {
            var url = '/Setup/SaveDocumentNumberingScheme';
            var dataToPost = ko.toJSON(documentNumberingSchemeKOVM.DocumentNumberingSchemeVM());
            Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', SuccessDocumentSaveHandler);
        }
        else {
            $("#addEditDocument").validationEngine({});
        }
    }

    function SuccessDocumentSaveHandler(response) {
        if (response != null) {
            if (response.status == parseInt(_duplicateRecord)) {
                Common.DisplayError("Duplicate Data cannot be saved");
            }
            else {
                Common.DisplaySuccess('Data saved successfully.');
                window.location.href = "/Setup/DocumentNumberingScheme";
            }
        }
        else
            Common.DisplayError('Something went wrong.Contant admin.');
    }

    self.CancelData = function () {
        window.location.href = '/Setup/DocumentNumberingScheme';
    }

    self.GetDocumentNumberingSchemebyId = function (Id) {
        if (parseInt(Id) > 0) {
            Common.Ajax('GET', '/Setup/GetDocumentNumberingSchemeById', { id: Id }, 'json', SuccessGetDocumentSaveHandler);
        }
    }

    function SuccessGetDocumentSaveHandler(response) {
        if (response != null) {
            ko.mapping.fromJS(response, {}, self.DocumentNumberingSchemeVM);
        }
        else
            Common.DisplayError('Something went wrong.Contant admin');
    }

    self.GetDocumentNumberingSchemeDropDown();
}