var PayrollPrototype = function () {
    var self = this;
    self.PayDate = ko.observable();
    self.DARateSix = ko.observable();
    self.DARateSeven = ko.observable();
    self.BasicPaySix = ko.observable();
    self.BasicPaySeven = ko.observable();
    self.GPAmountSix = ko.observable();
    self.DAAmountSix = ko.observable();
    self.DAAmountSeven = ko.observable();
    self.GrossPaySix = ko.observable();
    self.GrossPaySeven = ko.observable();
    self.GrossPayDifference = ko.observable();
    self.CPFDeduction = ko.observable();
    self.NetBeforeTaxes = ko.observable();
}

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
    self.BasicSixPay = ko.observable();
    self.GPAmountSix = ko.observable();
    self.BasicSevenPay = ko.observable();
    self.IsActive = ko.observable(true);
    self.ReferenceNum = ko.observable();
    self.IsLocked = ko.observable(false);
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
    self.PayrollGrid2016DataVM = ko.observableArray([]);
    self.PayrollGrid2017ODataVM = ko.observableArray([]);
    self.EmployeeName = ko.observable();
    self.EmployeeDepartment = ko.observable();
    self.EmployeeDesignation = ko.observable();
    self.EmployeePanNo = ko.observable();
    self.EmployeeAdvance = ko.observable();

    self.EmpIncomeTaxVM = ko.observable(new EmployeeIncomeTax());

    self.PayrollSaveDataVM = ko.observable(new PayrollSaveData());
    self.EmployeeDropDown = ko.observableArray([]);

    self.AdvanceAmount = ko.observable();
    self.NBTAfterAdjustment = ko.observable();

    self.TBasicPaySix = ko.observable();
    self.TBasicPaySeven = ko.observable();
    self.TGPAmountSix = ko.observable();
    self.TDAAmountSix = ko.observable();
    self.TDAAmountSeven = ko.observable();
    self.TGrossPaySix = ko.observable();
    self.TGrossPaySeven = ko.observable();
    self.TGrossPayDifference = ko.observable();
    self.TCPFDeduction = ko.observable();
    self.TNetBeforeTaxes = ko.observable();

    self.TBasicPaySix6 = ko.observable();
    self.TBasicPaySeven6 = ko.observable();
    self.TGPAmountSix6 = ko.observable();
    self.TDAAmountSix6 = ko.observable();
    self.TDAAmountSeven6 = ko.observable();
    self.TGrossPaySix6 = ko.observable();
    self.TGrossPaySeven6 = ko.observable();
    self.TGrossPayDifference6 = ko.observable();
    self.TCPFDeduction6 = ko.observable();
    self.TNetBeforeTaxes6 = ko.observable();

    self.TBasicPaySix7 = ko.observable();
    self.TBasicPaySeven7 = ko.observable();
    self.TGPAmountSix7 = ko.observable();
    self.TDAAmountSix7 = ko.observable();
    self.TDAAmountSeven7 = ko.observable();
    self.TGrossPaySix7 = ko.observable();
    self.TGrossPaySeven7 = ko.observable();
    self.TGrossPayDifference7 = ko.observable();
    self.TCPFDeduction7 = ko.observable();
    self.TNetBeforeTaxes7 = ko.observable();

    self.CalculationYear2016 = ko.observable(false);
    self.CalculationYear2017 = ko.observable(false);

    self.BasicsPayrollVM = ko.observableArray([new PayrollBasics(null)]);
    self.DeltedBasicPayrollVM = ko.observableArray([]);
    self.ViewPrintButton = ko.observable(false);
    self.EditPayrollData = ko.observable(false);
    self.IsLockedData = ko.observable(false);
    self.MinDateForPayroll = ko.observable();
    self.MaxDateForPayroll = ko.observable();
    self.PassedForPaymentA = ko.observable();
    self.PassedForPaymentB = ko.observable();

    self.IsDataAfterThisExist = ko.observable(false);
    self.ReferenceEditDataVM = ko.observable(new ReferenceNumEditData());
    self.RefErenceNumberDuplicate = ko.observable(false);

    self.CloseAdjustmentPop = function () {
        $('.kendo-popup-window').data("kendoWindow").close();
    }

    //self.AdjustAdvance = function () {
    //    var amt = parseFloat(self.TNetBeforeTaxes()) - parseFloat(self.AdvanceAmount());
    //    self.NBTAfterAdjustment(amt);
    //    $('.kendo-popup-window').data("kendoWindow").close();
    //}

    self.EditPayroll = function () {
        self.EditPayrollData(true);
        self.IsLockedData(true);
    }

    self.LockPayroll = function () {
        Common.Ajax('GET', '/Payroll/LockPayrollData', { EmployeeId: parseInt(EmployeeId), ReferenceNum: self.PayrollSaveDataVM().ReferenceNum().toString() }, 'json', LockedDataGetSuccessHandler);
        function LockedDataGetSuccessHandler(response) {
            self.IsLockedData(true);
            self.EditPayrollData(false);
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
            self.EmployeeAdvance(response.ADVANCE);
            self.EmpIncomeTaxVM().EmpIncomeTax(response.INCOMETAX);
        }

        Common.Ajax('GET', '/Payroll/GetEmployeeViewGridData', { EmployeeId: parseInt(EmployeeId), ReferenceNum: ReferenceNum.toString() }, 'json', BasicGetSuccessHandler);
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
                    //self.PayrollSaveDataVM().EndDate(new Date(parseInt(self.PayrollGridDataVM()[self.PayrollGridDataVM().length - 1].PayrollDate().replace(/(^.*\()|([+-].*$)/g, ''))));
                    if (self.PayrollGrid2016DataVM().length > 0)
                        self.PayrollGrid2016DataVM.removeAll();
                    if (self.PayrollGrid2017ODataVM().length > 0)
                        self.PayrollGrid2017ODataVM.removeAll();
                    $.each(self.PayrollGridDataVM(), function (index, val) {
                        var year = new Date(parseInt(val.PayrollDate().replace(/(^.*\()|([+-].*$)/g, ''))).getFullYear();
                        if (year == 2016)
                            self.PayrollGrid2016DataVM.push(val);
                        else
                            self.PayrollGrid2017ODataVM.push(val);
                    });
                    self.CalculatePayrollData();

                    var totalAmtA = Number(Math.round((Payroll.TGrossPayDifference6()), 0).toFixed(2));
                    var wordsA = self.convertNumberToWords(totalAmtA);
                    self.PassedForPaymentA(wordsA);

                    var totalAmtB = Number(Math.round((Payroll.TGrossPayDifference()), 0).toFixed(2));
                    var wordsB = self.convertNumberToWords(totalAmtB);
                    self.PassedForPaymentB(wordsB);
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

    self.CheckDuplicateRef = function (obj, event) {
        var RefNum = obj.ReferenceEditDataVM().NewReferenceNum();
        if (RefNum != undefined && RefNum != "") {
            if (RefNum != self.PayrollSaveDataVM().ReferenceNum()) {
                Common.Ajax('GET', '/Payroll/CheckRefNumDuplicacy', { ReferenceNum: RefNum.toString() }, 'json', DuplicateRefCheckSuccessHandler);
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

                $.each(self.BasicsPayrollVM(), function (index, val) {
                    if (new Date(val.PayDateValue()) < new Date(2016, 00, 01) || val.PayDateValue() == undefined) {
                        IsLess = true;
                        return false;
                    }
                });

                if (IsLess == false) {
                    self.ReferenceEditDataVM().ReferenceDate(new Date(Payroll.PayrollSaveDataVM().ReferenceDate()));
                    self.EmpIncomeTaxVM().EmployeeId(self.PayrollSaveDataVM().EmployeeId());

                    var url = '/Payroll/GetPayrollDetailsData';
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
                        self.EditPayrollData(false);
                        if (response.PayrollDetailsVal.length > 0) {
                            ko.mapping.fromJS(response.PayrollDetailsVal, {}, self.PayrollGridDataVM);
                            if (self.ReferenceEditDataVM().NewReferenceNum() != null)
                                self.ReferenceEditDataVM().OldReferenceNum(self.ReferenceEditDataVM().NewReferenceNum());
                            self.PayrollSaveDataVM().ReferenceNum(self.ReferenceEditDataVM().NewReferenceNum());
                            if (self.PayrollGrid2016DataVM().length > 0)
                                self.PayrollGrid2016DataVM.removeAll();
                            if (self.PayrollGrid2017ODataVM().length > 0)
                                self.PayrollGrid2017ODataVM.removeAll();
                            $.each(self.PayrollGridDataVM(), function (index, val) {
                                var year = new Date(parseInt(val.PayrollDate().replace(/(^.*\()|([+-].*$)/g, ''))).getFullYear();
                                if (year == 2016)
                                    self.PayrollGrid2016DataVM.push(val);
                                else
                                    self.PayrollGrid2017ODataVM.push(val);
                            });
                            Common.DisplaySuccess("Data Loaded Successfully.");
                            self.ViewPrintButton(true);
                            self.CalculatePayrollData();
                            self.IsLockedData(false);
                        }
                        else {
                            Common.DisplaySuccess("No Data Found.");
                            self.ViewPrintButton(false);
                        }
                    }
                }
                else {
                    Common.DisplayError("Pay Date Cannot be less than 1st January 2016");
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

    self.editPayrollGrid = function (payrollVal) {
        payrollVal.IsVisible(true);
    }

    self.OnBlurEvent = function (obj, event) {
        if (obj.BasicPaySix() != null && obj.BasicPaySix() != "" && obj.BasicPaySix() != undefined && obj.GPAmountSix() != null && obj.GPAmountSix() != "" && obj.GPAmountSix() != undefined) {
            var DAAmount = (parseFloat(obj.DARateSix()) * (parseFloat(obj.BasicPaySix()) + parseFloat(obj.GPAmountSix()))) / 100;
            obj.DAAmountSix(DAAmount.toFixed(2));
            var GrossPay = parseFloat(obj.BasicPaySix()) + parseFloat(obj.GPAmountSix()) + DAAmount;
            obj.GrossPaySix(GrossPay.toFixed(2));
        }

        if (obj.BasicPaySeven() != null && obj.BasicPaySeven() != "" && obj.BasicPaySeven() != undefined) {
            var DAAmount = (parseFloat(obj.DARateSeven()) * parseFloat(obj.BasicPaySeven())) / 100;
            obj.DAAmountSeven(DAAmount.toFixed(2));
            var GrossPay = parseFloat(obj.BasicPaySeven()) + DAAmount;
            obj.GrossPaySeven(GrossPay.toFixed(2));
        }

        if (obj.GrossPaySix() != null && obj.GrossPaySix() != "" && obj.GrossPaySix() != undefined && obj.GrossPaySeven() != null && obj.GrossPaySeven() != "" && obj.GrossPaySeven() != undefined) {
            var GrossDiff = parseFloat(obj.GrossPaySeven()) - parseFloat(obj.GrossPaySix());
            obj.GrossPayDifference(GrossDiff.toFixed(2));

            var year = new Date(parseInt(obj.PayrollDate().replace(/(^.*\()|([+-].*$)/g, ''))).getFullYear();
            if (year == 2016)
                CPFDeductPercent = 80;
            else
                CPFDeductPercent = 12;

            var CPFDeductAmt = (CPFDeductPercent * parseFloat(obj.GrossPayDifference())) / 100;
            obj.CPFDeduction(CPFDeductAmt.toFixed(2));

            var netBeforeTaxAmt = parseFloat(obj.GrossPayDifference()) - parseFloat(obj.CPFDeduction());
            obj.NetBeforeTaxes(netBeforeTaxAmt.toFixed(2));
        }
    }

    self.CalculatePayrollData = function () {
        var TSixBasic6 = 0; var TSixBasic7 = 0;
        var TSixGP6 = 0; var TSixGP7 = 0;
        var TSixDA6 = 0; var TSixDA7 = 0;
        var TSixGross6 = 0; var TSixGross7 = 0;
        var TSevenBasic6 = 0; var TSevenBasic7 = 0;
        var TSevenDA6 = 0; var TSevenDA7 = 0;
        var TSevenGross6 = 0; var TSevenGross7 = 0;
        var TDiff6 = 0; var TDiff7 = 0;
        var TCPFDeduct6 = 0; var TCPFDeduct7 = 0;
        var TNetPayable6 = 0; var TNetPayable7 = 0;

        $.each(self.PayrollGridDataVM(), function (index, val) {
            var year = new Date(parseInt(val.PayrollDate().replace(/(^.*\()|([+-].*$)/g, ''))).getFullYear();
            if (year == 2016) {
                self.CalculationYear2016(true);
                if (val.BasicPaySix() != null && val.BasicPaySix() != undefined && val.BasicPaySix() != "")
                    TSixBasic6 += parseFloat(Math.round(val.BasicPaySix()).toFixed(2));
                if (val.GPAmountSix() != null && val.GPAmountSix() != undefined && val.GPAmountSix() != "")
                    TSixGP6 += parseFloat(Math.round(val.GPAmountSix()).toFixed(2));
                if (val.DAAmountSix() != null && val.DAAmountSix() != undefined && val.DAAmountSix() != "")
                    TSixDA6 += parseFloat(Math.round(val.DAAmountSix()).toFixed(2));
                if (val.GrossPaySix() != null && val.GrossPaySix() != undefined && val.GrossPaySix() != "")
                    TSixGross6 += parseFloat(Math.round(val.GrossPaySix()).toFixed(2));
                if (val.BasicPaySeven() != null && val.BasicPaySeven() != undefined && val.BasicPaySeven() != "")
                    TSevenBasic6 += parseFloat(Math.round(val.BasicPaySeven()).toFixed(2));
                if (val.DAAmountSeven() != null && val.DAAmountSeven() != undefined && val.DAAmountSeven() != "")
                    TSevenDA6 += parseFloat(Math.round(val.DAAmountSeven()).toFixed(2));
                if (val.GrossPaySeven() != null && val.GrossPaySeven() != undefined && val.GrossPaySeven() != "")
                    TSevenGross6 += parseFloat(Math.round(val.GrossPaySeven()).toFixed(2));
                if (val.GrossPayDifference() != null && val.GrossPayDifference() != undefined && val.GrossPayDifference() != "")
                    TDiff6 += parseFloat(Math.round(val.GrossPayDifference()).toFixed(2));
                //if (val.CPFDeduction() != null && val.CPFDeduction() != undefined && val.CPFDeduction() != "")
                //    TCPFDeduct6 += parseFloat(val.CPFDeduction());
                //if (val.NetBeforeTaxes() != null && val.NetBeforeTaxes() != undefined && val.NetBeforeTaxes() != "")
                //    TNetPayable6 += parseFloat(val.NetBeforeTaxes());
            }
            else {
                self.CalculationYear2017(true);
                if (val.BasicPaySix() != null && val.BasicPaySix() != undefined && val.BasicPaySix() != "")
                    TSixBasic7 += parseFloat(Math.round(val.BasicPaySix()).toFixed(2));
                if (val.GPAmountSix() != null && val.GPAmountSix() != undefined && val.GPAmountSix() != "")
                    TSixGP7 += parseFloat(Math.round(val.GPAmountSix()).toFixed(2));
                if (val.DAAmountSix() != null && val.DAAmountSix() != undefined && val.DAAmountSix() != "")
                    TSixDA7 += parseFloat(Math.round(val.DAAmountSix()).toFixed(2));
                if (val.GrossPaySix() != null && val.GrossPaySix() != undefined && val.GrossPaySix() != "")
                    TSixGross7 += parseFloat(Math.round(val.GrossPaySix()).toFixed(2));
                if (val.BasicPaySeven() != null && val.BasicPaySeven() != undefined && val.BasicPaySeven() != "")
                    TSevenBasic7 += parseFloat(Math.round(val.BasicPaySeven()).toFixed(2));
                if (val.DAAmountSeven() != null && val.DAAmountSeven() != undefined && val.DAAmountSeven() != "")
                    TSevenDA7 += parseFloat(Math.round(val.DAAmountSeven()).toFixed(2));
                if (val.GrossPaySeven() != null && val.GrossPaySeven() != undefined && val.GrossPaySeven() != "")
                    TSevenGross7 += parseFloat(Math.round(val.GrossPaySeven()).toFixed(2));
                if (val.GrossPayDifference() != null && val.GrossPayDifference() != undefined && val.GrossPayDifference() != "")
                    TDiff7 += parseFloat(Math.round(val.GrossPayDifference()).toFixed(2));
                //if (val.CPFDeduction() != null && val.CPFDeduction() != undefined && val.CPFDeduction() != "")
                //    TCPFDeduct7 += parseFloat(val.CPFDeduction());
                //if (val.NetBeforeTaxes() != null && val.NetBeforeTaxes() != undefined && val.NetBeforeTaxes() != "")
                //    TNetPayable7 += parseFloat(val.NetBeforeTaxes());
            }
        });

        TCPFDeduct6 = parseFloat(parseFloat(TDiff6) * 0.80);
        TNetPayable6 = parseFloat(parseFloat(TDiff6) * 0.20);

        TCPFDeduct7 = parseFloat(parseFloat(TDiff7) * 0.12);
        TNetPayable7 = parseFloat(parseFloat(TDiff7) * 0.88);

        self.TBasicPaySix((TSixBasic6 + TSixBasic7).toFixed(2)); self.TBasicPaySix6(TSixBasic6.toFixed(2)); self.TBasicPaySix7(TSixBasic7.toFixed(2));
        self.TBasicPaySeven((TSevenBasic6 + TSevenBasic7).toFixed(2)); self.TBasicPaySeven6(TSevenBasic6.toFixed(2)); self.TBasicPaySeven7(TSevenBasic7.toFixed(2));
        self.TGPAmountSix((TSixGP6 + TSixGP7).toFixed(2)); self.TGPAmountSix6(TSixGP6.toFixed(2)); self.TGPAmountSix7(TSixGP7.toFixed(2));
        self.TDAAmountSix((TSixDA6 + TSixDA7).toFixed(2)); self.TDAAmountSix6(TSixDA6.toFixed(2)); self.TDAAmountSix7(TSixDA7.toFixed(2));
        self.TDAAmountSeven((TSevenDA6 + TSevenDA7).toFixed(2)); self.TDAAmountSeven6(TSevenDA6.toFixed(2)); self.TDAAmountSeven7(TSevenDA7.toFixed(2));
        self.TGrossPaySix((TSixGross6 + TSixGross7).toFixed(2)); self.TGrossPaySix6(TSixGross6.toFixed(2)); self.TGrossPaySix7(TSixGross7.toFixed(2));
        self.TGrossPaySeven((TSevenGross6 + TSevenGross7).toFixed(2)); self.TGrossPaySeven6(TSevenGross6.toFixed(2)); self.TGrossPaySeven7(TSevenGross7.toFixed(2));
        self.TGrossPayDifference((TDiff6 + TDiff7).toFixed(2)); self.TGrossPayDifference6(TDiff6.toFixed(2)); self.TGrossPayDifference7(TDiff7.toFixed(2));
        self.TCPFDeduction((TCPFDeduct6 + TCPFDeduct7).toFixed(2)); self.TCPFDeduction6(TCPFDeduct6.toFixed(2)); self.TCPFDeduction7(TCPFDeduct7.toFixed(2));
        self.TNetBeforeTaxes((TNetPayable6 + TNetPayable7).toFixed(2)); self.TNetBeforeTaxes6(TNetPayable6.toFixed(2)); self.TNetBeforeTaxes7(TNetPayable7.toFixed(2));

        if (self.EmployeeAdvance() != 0) {
            var amt = parseFloat(self.TNetBeforeTaxes()) - parseFloat(self.EmployeeAdvance());
            self.NBTAfterAdjustment(amt);
        }
    }
}