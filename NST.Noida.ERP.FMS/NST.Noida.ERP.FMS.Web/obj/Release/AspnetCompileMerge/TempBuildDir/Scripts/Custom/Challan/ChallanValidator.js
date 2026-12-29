var Commonc = {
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

        else if (actionName == "ChartOfAccount") { _breadcrumb_action = '<li class="breadcrumb-item"><a href="/ChartOfAccount/ChartOfAccount">Chart of Account</a></li>'; }
        else if (actionName != "Index") { _breadcrumb_action = '<li class="breadcrumb-item"><a href="#">' + _page_title + '</a></li>'; }
    }
    var _breadcrumb_foot = '</ol>';

    var _breadcrumb = _breadcrumb_head + _breadcrumb_controller + _breadcrumb_action + _breadcrumb_foot;
    $("#breadcrumb").wrapInner(_breadcrumb);
}

function DateRangeValidation(startDate, endDate) {
    var flag = false;
    if (new Date(startDate).toISOString() > new Date(endDate).toISOString()) {
        Common.DisplayError("start date should be less than or equal to end date.");
        flag = false;
    } else { flag = true; }
    return flag;
}

// To only show current year dates.
ko.bindingHandlers.kendoDatePicker.options = {
    min: new Date(new Date().getFullYear(), 3, 1),
    max: new Date(),
    format: 'dd-MMM-yyyy'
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
    })
}





//(function ($) {
//    $.extend($.fn, {
//        validate: function (options) {

//            //// if nothing is selected, return nothing; can't chain anyway
//            //if (!this.length) {
//            //    if (options && options.debug && window.console) {
//            //        console.warn("Nothing selected, can't validate, returning nothing.");
//            //    }
//            //    return;
//            //}

//            //// check if a validator for this form was already created
//            //var validator = $.data(this[0], "validator");
//            //if (validator) {
//            //    return validator;
//            //}

//            //// Add novalidate tag if HTML5.
//            //this.attr("novalidate", "novalidate");

//            //validator = new $.validator(options, this[0]);
//            //$.data(this[0], "validator", validator);

//            //if (validator.settings.onsubmit) {

//            //    this.validateDelegate(":submit", "click", function (event) {
//            //        if (validator.settings.submitHandler) {
//            //            validator.submitButton = event.target;
//            //        }
//            //        // allow suppressing validation by adding a cancel class to the submit button
//            //        if ($(event.target).hasClass("cancel")) {
//            //            validator.cancelSubmit = true;
//            //        }

//            //        // allow suppressing validation by adding the html5 formnovalidate attribute to the submit button
//            //        if ($(event.target).attr("formnovalidate") !== undefined) {
//            //            validator.cancelSubmit = true;
//            //        }
//            //    });

//            //    // validate the form on submit
//            //    this.submit(function (event) {
//            //        if (validator.settings.debug) {
//            //            // prevent form submit to be able to see console output
//            //            event.preventDefault();
//            //        }
//            //        function handle() {
//            //            var hidden;
//            //            if (validator.settings.submitHandler) {
//            //                if (validator.submitButton) {
//            //                    // insert a hidden input as a replacement for the missing submit button
//            //                    hidden = $("<input type='hidden'/>").attr("name", validator.submitButton.name).val($(validator.submitButton).val()).appendTo(validator.currentForm);
//            //                }
//            //                validator.settings.submitHandler.call(validator, validator.currentForm, event);
//            //                if (validator.submitButton) {
//            //                    // and clean up afterwards; thanks to no-block-scope, hidden can be referenced
//            //                    hidden.remove();
//            //                }
//            //                return false;
//            //            }
//            //            return true;
//            //        }

//            //        // prevent submit for invalid forms or custom submit handlers
//            //        if (validator.cancelSubmit) {
//            //            validator.cancelSubmit = false;
//            //            return handle();
//            //        }
//            //        if (validator.form()) {
//            //            if (validator.pendingRequest) {
//            //                validator.formSubmitted = true;
//            //                return false;
//            //            }
//            //            return handle();
//            //        } else {
//            //            validator.focusInvalid();
//            //            return false;
//            //        }
//            //    });
//            //}

//            //return validator;
//            alert(options);
//            return true;
//        },

//        //greenify: function (options) {

//        //    // This is the easiest way to have default options.
//        //    var settings = $.extend({
//        //        // These are the defaults.
//        //        color: "#556b2f",
//        //        backgroundColor: "white"
//        //    }, options);

//        //    // Greenify the collection based on the settings variable.
//        //    return this.css({
//        //        color: settings.color,
//        //        backgroundColor: settings.backgroundColor
//        //    });

//        //}
//    });
//}(jQuery));