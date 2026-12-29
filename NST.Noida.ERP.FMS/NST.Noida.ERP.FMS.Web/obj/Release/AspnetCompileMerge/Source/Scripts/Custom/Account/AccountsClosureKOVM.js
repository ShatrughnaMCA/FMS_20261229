
var AccountClosureKOVM = function () {
    var self = this;
    self.AccountClosureId = ko.observable(0);
    self.PNLList = ko.observableArray([]); // profit and loss array
    self.PNLVerifiedList = ko.observableArray([]); // verified data

    self.InitiateBtnYes = function () {
        Common.Ajax('GET', '/AccountClosure/InitiateAccountClosureProcess', null, 'json', InitiateAccountClosureProcessSuccessHandler);
    };

    function InitiateAccountClosureProcessSuccessHandler(response) {
        ko.mapping.fromJS(response.AccountClosureId, {}, self.AccountClosureId);
        window.location.href = "/AccountClosure/";
    }

    self.InitiateBtnNo = function () {
        window.location.href = "/";
    };

    self.GetAccountClosureData = function () {
        Common.Ajax('GET', '/AccountClosure/GetAccountClosureData', null, 'json', AccountClosureDataSuccessHandler);
    };

    function AccountClosureDataSuccessHandler(response) {
        ko.mapping.fromJS(response, {}, self.PNLList);
    }

    self.GetAccountClosureData();

    self.CancelData = function () {
        window.location.href = "/ChartOfAccount/ChartOfAccount";
    };

    self.VerifySelected = function () {
        let count = 0;
        self.PNLVerifiedList = ko.observableArray([]);
        if (self.PNLList() !== undefined && self.PNLList() !== null && self.PNLList() !== "") {
            let _accountHead;

            if (currentTab === 0) { _accountHead = 'REVENUE'; } else { _accountHead = 'EXPENSE'; }

            $.each(self.PNLList(), function (index, item) {
                if (item.IsVerified() === true && item.AccountClosureTransId() === 0) {

                    if (item.AccountHead() === _accountHead) {
                        count++;

                        self.PNLVerifiedList.push(item);
                    }
                }
            });

            if (count === 0) {
                Common.DisplayError("no head selected.");
            } else {
                if (count > 0) {
                    dataToPost = ko.toJSON(self.PNLVerifiedList());
                    Common.Ajax('POST', '/AccountClosure/SaveVerifiedAccounts', dataToPost, 'application/json; charset=utf-8', successVerifiedAccountsHandler);
                }
            }
        } else { Common.DisplayError("no data found."); }
    };

    function successVerifiedAccountsHandler(response) {
        if (response.Status === '5') {
            Common.DisplaySuccess(response.Message);
            self.GetAccountClosureData();
        } else {
            Common.DisplayError(response.Message);
        }
    }

    self.ProfitandLossView = function () {
        $("#wait").css("display", "block");
        var reportPath = "/Report/BalanceSheetReportSearch?ReportTypeId=3&ViewType=1&FinancialYearId=" + 1;
        $("#myPnlView").load(reportPath, function () {
            $("#wait").css("display", "none");
        });
    };
    self.allSelected = ko.observable(false);
    self.selectAll = function () {
        let selectedValue = self.allSelected();
        if (currentTab === 0) { _accountHead = 'REVENUE'; } else { _accountHead = 'EXPENSE'; }
        ko.utils.arrayForEach(self.PNLList(), function (data) {
            if (data.AccountClosureTransId() === 0 && data.AccountHead() === _accountHead) {
                data.IsVerified(!selectedValue);
            }
        });
        return true;
    };
};