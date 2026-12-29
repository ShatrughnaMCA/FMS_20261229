describe("GetAnnualBudget", function () {
    var viewModel;
    beforeEach(function () {
        viewModel = new BudgetAnnual(null);
    });

    it("Check FinancialYear Id", function () {
        // We are going to pass "" (null) value to the function 
        //var retVal = indexPage.isNullValue("");
        expect(viewModel.FinancialYearId()).toEqual(1);
    });

    it("Check FinancialYears", function () {
        setTimeout(function () {
            expect(viewModel.FinancialYears().length).toBeGreaterThanOrEqual(1);
            done(); // call this to finish off the it block
        }, 10000);
    });

}); 