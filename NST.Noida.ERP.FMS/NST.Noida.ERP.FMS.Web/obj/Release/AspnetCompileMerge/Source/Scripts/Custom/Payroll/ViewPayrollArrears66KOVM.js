var PayrollSaveData = function () {
    var self = this;
    self.EmployeeId = ko.observable();
    //self.StartDate = ko.observable();
    self.EndDate = ko.observable();
    self.ReferenceNum = ko.observable();
    self.ReferenceDate = ko.observable();
}

var ReferenceNumEditData = function () {
    var self = this;
    self.EmployeeId = ko.observable();
    self.OldReferenceNum = ko.observable();
    self.NewReferenceNum = ko.observable();
    self.ReferenceDate = ko.observable();
}

var PayrollBasics = function () {
    var self = this;
    self.BasicId = ko.observable();
    self.EmployeeId = ko.observable();
    self.PayDateValue = ko.observable();
    self.BasicSixPayDr = ko.observable();
    self.GPAmountIdDr = ko.observable();
    self.GPAmountDr = ko.observable();
    self.HRAAmountDr = ko.observable();
    self.CCAAmountDr = ko.observable();

    self.BasicSixPayDu = ko.observable();
    self.GPAmountIdDu = ko.observable();
    self.GPAmountDu = ko.observable();
    self.HRAAmountDu = ko.observable();
    self.CCAAmountDu = ko.observable();
    self.IsActive = ko.observable(true);
    self.ReferenceNum = ko.observable();
}

//Added on 17 May 2019
var EmployeeIncomeTax = function () {
    var self = this;
    self.EmployeeId = ko.observable();
    self.EmpIncomeTax = ko.observable();
}


var ViewPayrollArrearsFunVM = function () {
    var self = this;

    self.PayrollGridDataVM = ko.observableArray([]);
    //self.PayrollGrid2016DataVM = ko.observableArray([]);
    //self.PayrollGrid2017ODataVM = ko.observableArray([]);
    self.OldPayrollGridDataVM = ko.observableArray([]);
    self.EmployeeName = ko.observable();
    self.EmployeeDepartment = ko.observable();
    self.EmployeeDesignation = ko.observable();
    self.EmployeePanNo = ko.observable();
    self.PayrollSaveDataVM = ko.observable(new PayrollSaveData());
    self.EmployeeDropDown = ko.observableArray([]);

    self.EmpIncomeTaxVM = ko.observable(new EmployeeIncomeTax());

    self.BasicsPayrollVM = ko.observableArray([new PayrollBasics(null)]);
    self.DeltedBasicPayrollVM = ko.observableArray([]);
    self.ViewPayrollButton = ko.observable(true);
    self.ViewPrintButton = ko.observable(false);
    self.MaxDateForPayroll = ko.observable();
    self.RefErenceNumberDuplicate = ko.observable(false);

    self.ReferenceNumberArray = ko.observableArray([]);

    self.PassedForPaymentA = ko.observable();

    self.GrossPayoutDropDown = ko.observableArray([]);


    self.TBasicPayDr = ko.observable();
    self.TGPAmountDr = ko.observable();
    self.THRAAmountDr = ko.observable();
    self.TCCAAmountDr = ko.observable();
    self.TGrossPayDr = ko.observable();

    self.TBasicPayDu = ko.observable();
    self.TGPAmountDu = ko.observable();
    self.THRAAmountDu = ko.observable();
    self.TCCAAmountDu = ko.observable();
    self.TGrossPayDu = ko.observable();
    self.TGrossPayDifference = ko.observable();

    self.EditPayrollData = ko.observable(false);
    self.IsLockedData = ko.observable(false);
    self.MinDateForPayroll = ko.observable();

    self.IsDataAfterThisExist = ko.observable(false);
    self.ReferenceEditDataVM = ko.observable(new ReferenceNumEditData());


    self.EditPayroll = function () {
        self.EditPayrollData(true);
        self.IsLockedData(true);
    }

    self.LockPayroll = function () {
        Common.Ajax('GET', '/Payroll/LockPayrollData66', { EmployeeId: parseInt(EmployeeId), ReferenceNum: self.PayrollSaveDataVM().ReferenceNum().toString() }, 'json', LockedDataGetSuccessHandler);
        function LockedDataGetSuccessHandler(response) {
            self.IsLockedData(true);
            self.EditPayrollData(false);
        }
    }


    //Employee Data Noida Staff get
    Common.Ajax('GET', '/Payroll/GetEmployeeDetailsData', {}, 'json', EmployeeGetSuccessHandler);
    function EmployeeGetSuccessHandler(response) {
        ko.mapping.fromJS(response, {}, self.EmployeeDropDown);
    }

    //Gross Payout get
    Common.Ajax('GET', '/Setup/GetGrossPayData66', {}, 'json', GrossPayoutGetSuccessHandler);
    function GrossPayoutGetSuccessHandler(response) {
        ko.mapping.fromJS(response.Data, {}, self.GrossPayoutDropDown);
    }

    self.GetGrossPayoutByIdDr = function (obj, event) {
        var GPAmt = obj.GPAmountDr();
        var isExist = false;
        if (GPAmt != "") {
            $.each(self.GrossPayoutDropDown(), function (index, val) {
                if (parseFloat(val.GPAmount()) == parseFloat(GPAmt)) {
                    obj.GPAmountIdDr(val.PayoutId());
                    obj.HRAAmountDr(val.HRAAmount());
                    obj.CCAAmountDr(val.CCAAmount());
                    isExist = true;
                    return false;
                }
            });

            if (isExist == false) {
                obj.GPAmountIdDr(null);
                obj.HRAAmountDr(0);
                obj.CCAAmountDr(0);
            }
        }
    }

    self.GetGrossPayoutByIdDu = function (obj, event) {
        var GPAmt = obj.GPAmountDu();
        var isExist = false;
        if (GPAmt != "") {
            $.each(self.GrossPayoutDropDown(), function (index, val) {
                if (parseFloat(val.GPAmount()) == parseFloat(GPAmt)) {
                    obj.GPAmountIdDu(val.PayoutId());
                    obj.HRAAmountDu(val.HRAAmount());
                    obj.CCAAmountDu(val.CCAAmount());
                    isExist = true;
                    return false;
                }
            });

            if (isExist == false) {
                obj.GPAmountIdDu(null);
                obj.HRAAmountDu(0);
                obj.CCAAmountDu(0);
            }
        }
    }

    self.addBasics = function () {
        self.BasicsPayrollVM.push(new PayrollBasics());
        self.PayrollGridDataVM.removeAll();
        self.PayrollSaveDataVM().EndDate('');
    };

    self.isaddBasics = function (index) {
        //if (self.BasicsPayrollVM().length != 0)
        //    return false;
        if (self.BasicsPayrollVM().length == 1 || self.BasicsPayrollVM().length == (index + 1))
            return true;
        return false;
    }

    self.deleteBasics = function (basicPay) {
        basicPay.IsActive(false);
        self.DeltedBasicPayrollVM.push(basicPay);
        self.BasicsPayrollVM.remove(basicPay);
        self.PayrollGridDataVM.removeAll();
        self.PayrollSaveDataVM().EndDate('');
    }

    self.CheckDuplicateRef = function (obj, event) {
        var RefNum = obj.PayrollSaveDataVM().ReferenceNum();
        if (RefNum != undefined && RefNum != "") {
            Common.Ajax('GET', '/Payroll/CheckRefNumDuplicacy66', { ReferenceNum: RefNum.toString() }, 'json', DuplicateRefCheckSuccessHandler);
            function DuplicateRefCheckSuccessHandler(response) {
                if (response) {
                    self.RefErenceNumberDuplicate(true);
                    Common.DisplayError("* Current Reference No. Already Exists. Choose Another.");
                }
                else {
                    self.RefErenceNumberDuplicate(false);
                }
            }
        }
    }

    self.GetPayrollData = function () {
        if ($("#PayrollView").validationEngine('validate', { validateNonVisibleFields: false })) {
            if (self.RefErenceNumberDuplicate() == false) {
                self.BasicsPayrollVM.push.apply(self.BasicsPayrollVM, self.DeltedBasicPayrollVM());
                var IsLess = false;
                $.each(self.BasicsPayrollVM(), function (index, val) {
                    val.EmployeeId(self.PayrollSaveDataVM().EmployeeId());
                    val.ReferenceNum(self.PayrollSaveDataVM().ReferenceNum());
                    if (val.PayDateValue() == undefined) {
                        IsLess = true;
                        return false;
                    }
                    if (new Date(val.PayDateValue()) == "Invalid Date") {
                        val.PayDateValue(new Date(parseInt(val.PayDateValue().replace(/(^.*\()|([+-].*$)/g, ''))));

                    }
                });

                var IsLess = false;
                $.each(self.BasicsPayrollVM(), function (index, val) {
                    if (new Date(val.PayDateValue()) < new Date(2006, 00, 01) || val.PayDateValue() == undefined) {
                        IsLess = true;
                        return false;
                    }
                });
                if (IsLess == false) {
                    self.ReferenceEditDataVM().ReferenceDate(new Date(Payroll.PayrollSaveDataVM().ReferenceDate()));
                    self.EmpIncomeTaxVM().EmployeeId(self.PayrollSaveDataVM().EmployeeId());

                    var url = '/Payroll/GetPayrollDetails66Data';
                    var dataToPost = ko.toJSON({
                        EmpIncomeTaxVM: self.EmpIncomeTaxVM(),
                        payrollDataVM: self.PayrollSaveDataVM(),
                        basicDetailsDataVM: self.BasicsPayrollVM(),
                        ReferenceEditDataVM: self.ReferenceEditDataVM()
                    });

                    //var dataToPost = ko.toJSON(self.PayrollSaveDataVM());
                    Common.Ajax('POST', url, dataToPost, 'application/json; charset=utf-8', PayrollDetailsGetVMSuccessHandler);
                    function PayrollDetailsGetVMSuccessHandler(response) {
                        if (response.BasicDetailsDataVal.length > 0) {
                            ko.mapping.fromJS(response.BasicDetailsDataVal, {}, self.BasicsPayrollVM);
                            self.DeltedBasicPayrollVM.removeAll();
                        }
                        if (response.PayrollDetailsVal.length > 0) {
                            ko.mapping.fromJS(response.PayrollDetailsVal, {}, self.PayrollGridDataVM);


                            Common.DisplaySuccess("Data Loaded Successfully.");
                            self.ViewPrintButton(true);
                            Common.Ajax('GET', '/Payroll/GetReferenceNumberForEmployee66', { EmployeeId: parseInt(self.PayrollSaveDataVM().EmployeeId()) }, 'json', ReferenceNumGetSuccessHandler);
                            function ReferenceNumGetSuccessHandler(response) {
                                ko.mapping.fromJS(response, {}, self.ReferenceNumberArray);
                            }
                            self.CalculatePayrollData();

                            var totalAmtA = Number(Math.round((Payroll.TGrossPayDifference()), 0).toFixed(2));
                            var wordsA = self.convertNumberToWords(totalAmtA);
                            self.PassedForPaymentA(wordsA);
                        }
                        else {
                            Common.DisplaySuccess("No Data Found.");
                            self.ViewPrintButton(false);
                        }
                    }
                }
                else {
                    Common.DisplayError("Pay Date Cannot be less than 1st January 2006");
                }
            }
            else {
                Common.DisplayError("* Current Reference No. Already Exists. Choose Another.");
            }
        }
        else {
            $("#PayrollView").validationEngine({});
            self.ViewPrintButton(false);
        }
    }


    self.SetEmployeeDetails = function (ReferenceNum, EmployeeId, ReferenceDate) {
        var datePart = new Date(ReferenceDate);
        self.PayrollSaveDataVM().ReferenceNum(ReferenceNum);
        self.PayrollSaveDataVM().ReferenceDate(datePart);
        self.ReferenceEditDataVM().EmployeeId(parseInt(EmployeeId));
        self.ReferenceEditDataVM().OldReferenceNum(ReferenceNum);
        self.ReferenceEditDataVM().NewReferenceNum(ReferenceNum);
        self.ReferenceEditDataVM().ReferenceDate(datePart);
        Common.Ajax('GET', '/Payroll/GetEmployeeDetailsById', { EmployeeId: parseInt(EmployeeId) }, 'json', EmployeeGetSuccessHandler);
        function EmployeeGetSuccessHandler(response) {
            self.PayrollSaveDataVM().EmployeeId(EmployeeId);
            self.EmployeeName(response.EMP_FULLNAME);
            self.EmployeeDepartment(response.DEPT_NAME);
            self.EmployeeDesignation(response.DESIGNATION);
            self.EmployeePanNo(response.PANNO);
            self.EmpIncomeTaxVM().EmpIncomeTax(response.INCOMETAX);
        }

        Common.Ajax('GET', '/Payroll/GetEmployeeViewGridData66', { EmployeeId: parseInt(EmployeeId), ReferenceNum: ReferenceNum.toString() }, 'json', BasicGetSuccessHandler);
        function BasicGetSuccessHandler(response) {
            if (response.BasicDetailsDataVal.length > 0) {
                if (response.BasicDetailsDataVal[0].IsLocked == true) {
                    self.IsLockedData(true);
                    self.EditPayrollData(false);
                }
                else
                    self.IsLockedData(false);
                self.PayrollSaveDataVM().EndDate(new Date(parseInt(response.PayrollReferenceEndDateVal.RefEndDate.replace(/(^.*\()|([+-].*$)/g, ''))));
                self.MaxDateForPayroll(new Date(parseInt(response.PayrollReferenceEndDateVal.RefEndDate.replace(/(^.*\()|([+-].*$)/g, ''))));
                if (response.IsDataAfterExist)
                    self.IsDataAfterThisExist(true);
                else
                    self.IsDataAfterThisExist(false);
                ko.mapping.fromJS(response.BasicDetailsDataVal, {}, self.BasicsPayrollVM);
                if (response.PayrollDetailsVal.length > 0) {
                    ko.mapping.fromJS(response.PayrollDetailsVal, {}, self.PayrollGridDataVM);
                    self.MinDateForPayroll(new Date(parseInt(self.PayrollGridDataVM()[0].PayrollDate().replace(/(^.*\()|([+-].*$)/g, ''))));

                    self.CalculatePayrollData();

                    var totalAmtA = Number(Math.round((Payroll.TGrossPayDifference()), 0).toFixed(2));
                    var wordsA = self.convertNumberToWords(totalAmtA);
                    self.PassedForPaymentA(wordsA);
                }
            }
            else {
                self.BasicsPayrollVM.removeAll();
                self.PayrollGridDataVM.removeAll();
                self.BasicsPayrollVM.push(new PayrollBasics());
            }
        }
    }

    self.convertNumberToWords = function (amount) {
        var words = new Array();
        words[0] = '';
        words[1] = 'One';
        words[2] = 'Two';
        words[3] = 'Three';
        words[4] = 'Four';
        words[5] = 'Five';
        words[6] = 'Six';
        words[7] = 'Seven';
        words[8] = 'Eight';
        words[9] = 'Nine';
        words[10] = 'Ten';
        words[11] = 'Eleven';
        words[12] = 'Twelve';
        words[13] = 'Thirteen';
        words[14] = 'Fourteen';
        words[15] = 'Fifteen';
        words[16] = 'Sixteen';
        words[17] = 'Seventeen';
        words[18] = 'Eighteen';
        words[19] = 'Nineteen';
        words[20] = 'Twenty';
        words[30] = 'Thirty';
        words[40] = 'Forty';
        words[50] = 'Fifty';
        words[60] = 'Sixty';
        words[70] = 'Seventy';
        words[80] = 'Eighty';
        words[90] = 'Ninety';
        amount = amount.toString();
        var atemp = amount.split(".");
        var number = atemp[0].split(",").join("");
        var n_length = number.length;
        var words_string = "";
        if (n_length <= 9) {
            var n_array = new Array(0, 0, 0, 0, 0, 0, 0, 0, 0);
            var received_n_array = new Array();
            for (var i = 0; i < n_length; i++) {
                received_n_array[i] = number.substr(i, 1);
            }
            for (var i = 9 - n_length, j = 0; i < 9; i++ , j++) {
                n_array[i] = received_n_array[j];
            }
            for (var i = 0, j = 1; i < 9; i++ , j++) {
                if (i == 0 || i == 2 || i == 4 || i == 7) {
                    if (n_array[i] == 1) {
                        n_array[j] = 10 + parseInt(n_array[j]);
                        n_array[i] = 0;
                    }
                }
            }
            value = "";
            for (var i = 0; i < 9; i++) {
                if (i == 0 || i == 2 || i == 4 || i == 7) {
                    value = n_array[i] * 10;
                } else {
                    value = n_array[i];
                }
                if (value != 0) {
                    words_string += words[value] + " ";
                }
                if ((i == 1 && value != 0) || (i == 0 && value != 0 && n_array[i + 1] == 0)) {
                    words_string += "Crores ";
                }
                if ((i == 3 && value != 0) || (i == 2 && value != 0 && n_array[i + 1] == 0)) {
                    words_string += "Lakhs ";
                }
                if ((i == 5 && value != 0) || (i == 4 && value != 0 && n_array[i + 1] == 0)) {
                    words_string += "Thousand ";
                }
                if (i == 6 && value != 0 && (n_array[i + 1] != 0 && n_array[i + 2] != 0)) {
                    words_string += "Hundred and ";
                } else if (i == 6 && value != 0) {
                    words_string += "Hundred ";
                }
            }
            words_string = words_string.split("  ").join(" ");
        }
        return words_string;
    }

    self.ClearData = function () {
        self.PayrollSaveDataVM().EmployeeId('');
        self.EmployeeName('');
        self.EmployeeDesignation('');
        self.EmployeeDepartment('');
        self.EmployeePanNo('');
        self.PayrollSaveDataVM().EndDate('');
        self.PayrollSaveDataVM().ReferenceNum('');
        self.PayrollSaveDataVM().ReferenceDate('');
        self.PayrollGridDataVM.removeAll();
        self.ReferenceNumberArray.removeAll();
        self.TBasicPayDr('');
        self.TGPAmountDr('');
        self.THRAAmountDr('');
        self.TCCAAmountDr('');
        self.TGrossPayDr('');
        self.TBasicPayDu('');
        self.TGPAmountDu('');
        self.THRAAmountDu('');
        self.TCCAAmountDu('');
        self.TGrossPayDu('');
        self.TGrossPayDifference('');
        self.BasicsPayrollVM.removeAll();
        self.BasicsPayrollVM([new PayrollBasics(null)]);
        self.ViewPayrollButton(false);
        self.ViewPrintButton(false);
    }

    self.CalculatePayrollData = function () {
        var TBasicDr = 0; var TBasicDu = 0;
        var TGPDr = 0; var TGPDu = 0;
        var THRADr = 0; var THRADu = 0;
        var TCCADr = 0; var TCCADu = 0;
        var TGrossDr = 0; var TGrossDu = 0;
        var TDifference = 0;

        $.each(self.PayrollGridDataVM(), function (index, val) {
            if (val.BasicPaySixDr() != null && val.BasicPaySixDr() != undefined && val.BasicPaySixDr() != "")
                TBasicDr += parseFloat(val.BasicPaySixDr());
            if (val.GPAmountSixDr() != null && val.GPAmountSixDr() != undefined && val.GPAmountSixDr() != "")
                TGPDr += parseFloat(val.GPAmountSixDr());
            if (val.HRAAmountSixDr() != null && val.HRAAmountSixDr() != undefined && val.HRAAmountSixDr() != "")
                THRADr += parseFloat(val.HRAAmountSixDr());
            if (val.CCAAmountSixDr() != null && val.CCAAmountSixDr() != undefined && val.CCAAmountSixDr() != "")
                TCCADr += parseFloat(val.CCAAmountSixDr());
            if (val.GrossPaySixDr() != null && val.GrossPaySixDr() != undefined && val.GrossPaySixDr() != "")
                TGrossDr += parseFloat(val.GrossPaySixDr());
            if (val.BasicPaySixDu() != null && val.BasicPaySixDu() != undefined && val.BasicPaySixDu() != "")
                TBasicDu += parseFloat(val.BasicPaySixDu());
            if (val.GPAmountSixDu() != null && val.GPAmountSixDu() != undefined && val.GPAmountSixDu() != "")
                TGPDu += parseFloat(val.GPAmountSixDu());
            if (val.HRAAmountSixDu() != null && val.HRAAmountSixDu() != undefined && val.HRAAmountSixDu() != "")
                THRADu += parseFloat(val.HRAAmountSixDu());
            if (val.CCAAmountSixDu() != null && val.CCAAmountSixDu() != undefined && val.CCAAmountSixDu() != "")
                TCCADu += parseFloat(val.CCAAmountSixDu());
            if (val.GrossPaySixDu() != null && val.GrossPaySixDu() != undefined && val.GrossPaySixDu() != "")
                TGrossDu += parseFloat(val.GrossPaySixDu());
            if (val.GrossPayDifference() != null && val.GrossPayDifference() != undefined && val.GrossPayDifference() != "")
                TDifference += parseFloat(val.GrossPayDifference());
        });


        self.TBasicPayDr(TBasicDr.toFixed(2));
        self.TGPAmountDr(TGPDr.toFixed(2));
        self.THRAAmountDr(THRADr.toFixed(2));
        self.TCCAAmountDr(TCCADr.toFixed(2));
        self.TGrossPayDr(TGrossDr.toFixed(2));

        self.TBasicPayDu(TBasicDu.toFixed(2));
        self.TGPAmountDu(TGPDu.toFixed(2));
        self.THRAAmountDu(THRADu.toFixed(2));
        self.TCCAAmountDu(TCCADu.toFixed(2));
        self.TGrossPayDu(TGrossDu.toFixed(2));
        self.TGrossPayDifference(TDifference.toFixed(2));
    }
}