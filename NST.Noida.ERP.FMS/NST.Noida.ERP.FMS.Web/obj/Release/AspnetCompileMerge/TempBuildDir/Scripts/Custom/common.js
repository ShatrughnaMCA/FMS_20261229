var Common = {
    Ajax: function (httpMethod, url, data, type, successCallBack, async, cache) {
        if (typeof async == "undefined") {
            async = true;
        }
        if (typeof cache == "undefined") {
            cache = false;
        }
        var ajaxObj = $.ajax({
            beforeSend: function () {
                $("#wait").css("display", "block");
            },
            type: httpMethod.toUpperCase(),
            url: url,
            data: data,
            contentType: type,
            async: async,
            cache: cache,
            success: successCallBack,
            error: function (err, type, httpStatus) {
                Common.AjaxFailureCallback(err, type, httpStatus);
            },
            complete: function () {
                $("#wait").css("display", "none");
            }
        });

        return ajaxObj;
    },

    DisplaySuccess: function (message) {
        Common.ShowSuccessSavedMessage(message);
    },

    DisplayError: function (message) {
        Common.ShowFailSavedMessage(message);
    },

    DisplayAlert: function (messageTitle, message, succesFunction, cancelFunction) {
        Common.ShowAlertMessage(messageTitle, message, succesFunction, cancelFunction);
    },

    AjaxFailureCallback: function (err, type, httpStatus) {
        if (httpStatus == 'Unauthorized') {
            window.location.href = _pimsLogoutUrl;
        }
        else {
            var failureMessage = 'Error occurred in ajax call' + err.status + " - " + err.responseText + " - " + httpStatus;
            console.log(failureMessage);
            this.DisplayError('An error occurred while processing your request, Please Try Again Later!');
        }
    },

    ShowSuccessSavedMessage: function (messageText) {

        alertify.success(messageText);
    },

    ShowFailSavedMessage: function (messageText) {

        alertify.error(messageText);
        
    },
    HideError: function () {
        alertify.error("");
    },
    ShowAlertMessage: function (messageTitle, messageText, succesFunction, cancelFunction) {
        alertify.confirm(messageTitle, messageText, function () { succesFunction(); }, function () { cancelFunction(); });
    }
};

// Get menu name
function GetMenuName() {
    var url = window.location.pathname.split("/");
    var controllerName = url[1];
    var actionName = url[2];
    var _controllerName = (controllerName != "" && controllerName != null) ? controllerName.toLowerCase() : "home";

    if (_controllerName == 'report' || _controllerName == 'receipt' || _controllerName == 'payment') { SetMenuAsSelected(_controllerName + "s"); }
    else if (_controllerName == 'chartofaccount') { SetMenuAsSelected("chart of accounts"); }
    else { SetMenuAsSelected(_controllerName); }

    GetBreadcrumb(controllerName, actionName);
}

// Select menu as per controller name
function SetMenuAsSelected(menuName) {
    if (menuName != '' && menuName != 'NULL' && menuName != undefined) {
        $("ul#menu li[parentlititle] a").removeClass("selected");
        $("ul#menu li[parentlititle='" + menuName + "'] a").addClass("selected");
    }
}

// Get breadcrumb
function GetBreadcrumb(controllerName, actionName) {
    var _controllerName = (controllerName != "" && controllerName != null) ? controllerName : "Home";

    var _breadcrumb_head = '<ol class="breadcrumb rounded-0 breadcrumb-custom" id="olClass"><li class="breadcrumb-item"><a href="/Home/Index">Home</a></li>';
    var _breadcrumb_controller = '';
    var _breadcrumb_action = '';

    if (_controllerName != "Home") {
        if (_controllerName == "ChartOfAccount") {
            _breadcrumb_controller = '<li class="breadcrumb-item"><a href="/ChartOfAccount/ChartOfAccount">Chart of Account</a></li>';
        } else if (_controllerName == "Receipt") {
            _breadcrumb_controller = '<li class="breadcrumb-item"><a href="/Receipt/Landing">' + _controllerName + '</a></li>';
        } else {
            _breadcrumb_controller = '<li class="breadcrumb-item"><a href="/' + _controllerName + '">' + _controllerName + '</a></li>';
        }

        if (actionName == "Landing") { _breadcrumb_action = '<li class="breadcrumb-item"><a href="#"></a></li>'; }

        //else if (actionName == "ChartOfAccount") { _breadcrumb_action = '<li class="breadcrumb-item"><a href="/ChartOfAccount/ChartOfAccount">Chart of Account</a></li>'; }
        else if (actionName == "ChartOfAccount") { _breadcrumb_action = ''; }

        else if (actionName != "Index") { _breadcrumb_action = '<li class="breadcrumb-item"><a href="#">' + _page_title + '</a></li>'; }
    }
    var _breadcrumb_foot = '</ol>';

    var _breadcrumb = _breadcrumb_head + _breadcrumb_controller + _breadcrumb_action + _breadcrumb_foot;
    $("#breadcrumb").wrapInner(_breadcrumb);
}

function DateRangeValidation(startDate, endDate) {
    var flag = false;
    //if (new Date(startDate).toISOString() > new Date(endDate).toISOString()) {
    //    Common.DisplayError("start date should be less than or equal to end date.");
    //    flag = false;
    //} else { flag = true; }
    if (new Date(startDate).toLocaleString("hi-IN") > new Date(endDate).toLocaleString("hi-IN")) {
        Common.DisplayError("start date should be less than or equal to end date.");
        flag = false;
    } else { flag = true; }
    return flag;
}

// To only show current year dates.
ko.bindingHandlers.kendoDatePicker.options = {
    //min: new Date(new Date().getFullYear(), 3, 1),
    //max: new Date(),
    //format: 'dd-MMM-yyyy'
    "format": "d-MMM-yyyy",
    "min": new Date(1900, 0, 1, 0, 0, 0, 0),
    "max": new Date(2099, 11, 31, 0, 0, 0, 0)
};

ko.bindingHandlers.kendoComboBox.options = {
    filter: 'contains',
    change: function (e) {
        if (e.sender._inputWrapper[0].baseURI.indexOf("ChartOfAccount") < 0 && e.sender._inputWrapper[0].baseURI.indexOf("ManageBankandBranch") < 0) {
            if (this.value() && this.selectedIndex == -1) {   //or use this.dataItem to see if it has an object                 
                this.value('');
            }
        }
    }
};

function CorrectDate(date) {
    if (date != null || date != '') {
        var curDate = new Date(date);
        return new Date(curDate.getTime() - (curDate.getTimezoneOffset() * 60000)).toJSON();
    }
}

$.fn.digits = function () {
    return this.each(function () {
        $(this).text($(this).text().replace(/(\d)(?=(\d\d\d)+(?!\d))/g, "$1,"));
    });
};

function IsNullOrEmpty(value) {
    return !value || value.trim().length === 0;
}

var UtilityJS = {
    VedicNumberFormat: function (amount) {
        return amount.toLocaleString('en-IN');
    },

    IndianStandard: function (amount) {
        if (amount != undefined && amount != "") {
            var amtlength = amount.length;
            if (amtlength > 3 && amtlength <= 5) {
                return amount.substring(0, amtlength - 3) + "," + amount.substring(amtlength-3,3);
            }
            else if (amtlength > 5 && amtlength <= 7) {
                return amount.substring(0, amtlength - 5) + "," + amount.substring(amtlength - 5, 2) + "," + amount.substring(amtlength - 3, 3);
            }
            else if (amtlength > 7) {
                return amount.substring(0, amtlength - 7) + "," + amount.substring(amtlength - 7, 2) + "," + amount.substring(amtlength - 5, 2) + "," + amount.substring(amtlength - 3, 3);
            }
            else {
                return amount;
            }
        }
    },

    INRInWords: function (amount) {
        const num = Number(amount)
        if (isNaN(num)) return '';
        if (num === 0) return '';

        const numStr = num.toString();
        if (numStr.length == 1) return this.SingleDigitNumber(num);
        if (numStr.length == 2) return this.TwoDigitNumber(num);
        if (numStr.length == 3) return this.ThreeDigitNumber(num);
        //if (numStr.length > 3) return this.MultiDigitNumber(num);
        if (numStr.length == 4 || numStr.length == 5) {
            return this.TwoDigitNumber(parseInt(num / 1000)) + ' Thousand ' + this.ThreeDigitNumber(num % 1000);
        }
        if (numStr.length == 6 || numStr.length == 7) {
            const thousandNum = parseInt(num % 100000);
            return this.TwoDigitNumber(parseInt(num / 100000)) + ' Lakh ' + this.TwoDigitNumber(parseInt((num % 100000) / 1000)) + ' Thousand ' + this.ThreeDigitNumber(num % 1000);
        }
        if (numStr.length > 7) {
            const thousandNum = parseInt(num % 100000);
            return this.INRInWords(parseInt(num / 10000000)) + ' Crore ' + this.INRInWords(num % 10000000);
        }
    },
    SingleDigitNumber: function (amount) {
        const num = Number(amount);
        if (num == 0) return '';
        if (num == 1) return 'One';
        if (num == 2) return 'Two';
        if (num == 3) return 'Three';
        if (num == 4) return 'Four';
        if (num == 5) return 'Five';
        if (num == 6) return 'Six';
        if (num == 7) return 'Seven';
        if (num == 8) return 'Eight';
        if (num == 9) return 'Nine';
    },
    TwoDigitNumber: function (amount) {
        const num = Number(amount);
        const numStr = num.toString();
        if (numStr.length == 1) return this.SingleDigitNumber(num);
        if (num == 10) return 'Ten';
        if (num == 11) return 'Eleven';
        if (num == 12) return 'Twelve';
        if (num == 13) return 'Thirteen';
        if (num == 14) return 'Fourteen';
        if (num == 15) return 'Fifteen';
        if (num == 16) return 'Sixteen';
        if (num == 17) return 'Seventeen';
        if (num == 18) return 'Eighteen';
        if (num == 19) return 'Nineteen';
        
        if (num >= 20 && num <= 29) return 'Twenty' + ' ' + this.SingleDigitNumber(num % 10);
        if (num >= 30 && num <= 39) return 'Thirty' + ' ' + this.SingleDigitNumber(num % 10);
        if (num >= 40 && num <= 49) return 'Forty' + ' ' + this.SingleDigitNumber(num % 10);
        if (num >= 50 && num <= 59) return 'Fifty' + ' ' + this.SingleDigitNumber(num % 10);
        if (num >= 60 && num <= 69) return 'Sixty' + ' ' + this.SingleDigitNumber(num % 10);
        if (num >= 70 && num <= 79) return 'Seventy' + ' ' + this.SingleDigitNumber(num % 10);
        if (num >= 80 && num <= 89) return 'Eighty' + ' ' + this.SingleDigitNumber(num % 10);
        if (num >= 90 && num <= 99) return 'Ninty' + ' ' + this.SingleDigitNumber(num % 10);
    },
    ThreeDigitNumber: function (amount) {
        const num = Number(amount);
        const numStr = num.toString();
        if (numStr.length == 1) return this.SingleDigitNumber(num);
        if (numStr.length == 2) return this.TwoDigitNumber(num);
        
        return this.SingleDigitNumber(parseInt(num / 100)) + ' Hundred ' + this.TwoDigitNumber(num % 100);
    },
    MultiDigitNumber: function (amount) {
        const num = Number(amount);
        const numStr = num.toString();
        if (num === 0) return 'Zero';
        if (numStr.length == 1) return this.SingleDigitNumber(num);
        if (numStr.length == 2) return this.TwoDigitNumber(num);
        if (numStr.length == 3) return this.ThreeDigitNumber(num);
        if (numStr.length < 4) {
            return this.ThreeDigitNumber(num);
        }
        if (numStr.length == 4 || numStr.length == 5) {
            return this.TwoDigitNumber(parseInt(num / 1000)) + ' Thousand ' + this.ThreeDigitNumber(num%1000);
        }
        if (numStr.length == 6 || numStr.length == 7) {
            const thousandNum = parseInt(num % 100000);
            return this.TwoDigitNumber(parseInt(num / 100000)) + ' Lakh ' + this.TwoDigitNumber(parseInt((num % 100000) / 1000)) + ' Thousand ' + this.ThreeDigitNumber(num % 1000);
        }
        if (numStr.length > 7) {
            const thousandNum = parseInt(num % 100000);
            return this.MultiDigitNumber(parseInt(num / 10000000)) + ' Crore ' + this.MultiDigitNumber(num%10000000);
        }
    }
};