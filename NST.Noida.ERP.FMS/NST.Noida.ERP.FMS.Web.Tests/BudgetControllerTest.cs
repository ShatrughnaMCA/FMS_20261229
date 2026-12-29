using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using NST.Noida.ERP.FMS.Common.Helpers;
using NST.Noida.ERP.FMS.Service;
using NST.Noida.ERP.FMS.Service.Contracts;
using NST.Noida.ERP.FMS.ViewModel;
using NST.Noida.ERP.FMS.ViewModel.User;
using NST.Noida.ERP.FMS.Web.Controllers;
using System.Collections.Generic;
using System.Web.Mvc;

namespace NST.Noida.ERP.FMS.Web.Tests
{
    [TestClass]
    public class BudgetControllerTest
    {
        Mock<IFMSBudgetService> mockFMSBudgetService = new Mock<IFMSBudgetService>();
        Mock<IPIMSService> mockPIMSService = new Mock<IPIMSService>();
        Mock<ISessionProvider> mockSessionProvider = new Mock<ISessionProvider>();
        [TestMethod]
        public void TestIndex()
        {
            // Arrange
            var controller = new BudgetController(mockFMSBudgetService.Object, mockSessionProvider.Object);

            // Act
            var result = controller.Index() as ViewResult;

            // Assert
            Assert.AreEqual("Index", result.ViewName);
        }

        [TestMethod]
        public void AnnualIndex()
        {
            // Arrange
            var controller = new BudgetController(mockFMSBudgetService.Object, mockSessionProvider.Object);

            // Act
            var result = controller.Annual() as ViewResult;

            // Assert
            Assert.AreEqual("Annual", result.ViewName);
        }
        [TestMethod]
        public void TestAnnualPost()
        {
            //Arrange
            var mockData = new BudgetAnnualSaveVM();
            mockData.PrimaryBudgetVM = GetPrimaryBudgetVM(Id: 0, BudgetCode: "BudgetCode", FinancialYearId: 1, OpeningBalance: 10.0m);
            mockData.BudgetDetailVMs = new List<BudgetDetailVM>();
            mockData.BudgetDetailVMs.Add(GetBudgetDetailVM(Id: 0, PrimaryBudgetId: 0, SourceId: 1, FundingAmount: 100, FundingCost: 10, FundingCostTypeId: 1));

            //var mockFMSBudgetService = new Mock<IFMSBudgetService>();
            //var mockPIMSService = new Mock<IPIMSService>();
            mockSessionProvider.SetupAllProperties();
            mockSessionProvider.Object.SessionCurrentUserDetail = new CurrentUserDetail
            {
                UserID = 1
            };
            mockFMSBudgetService.Setup(x => x.CreateAnnualBudget(mockData, 1))
                .Returns(mockData);
            

            var controller = new BudgetController(mockFMSBudgetService.Object, mockSessionProvider.Object);

            //Act
            var result = controller.Annual(mockData) as JsonResult;
            var response = (BudgetAnnualSaveVM)result.Data;
            //Assert
            Assert.AreEqual(1, response.PrimaryBudgetVM.FinancialYearId);

        }
        [TestMethod]
        public void TestGetAnnualBudget()
        {
            //Arrange
            var mockData = new BudgetAnnualGetVM
            {
                PrimaryBudgetVM = GetPrimaryBudgetVM(Id: 1, BudgetCode: "BudgetCode", FinancialYearId: 1, OpeningBalance: 10.0m)
            };
            mockFMSBudgetService.Setup(x => x.GetAnnualBudget(1))
                .Returns(mockData);
            //mockFMSBudgetService.Setup(x => x.GetAll<ConfigurationVM, usingFMSEntityDataModel.Configuration>(It.IsAny<Expression<Func<usingFMSEntityDataModel.Configuration, bool>>>(), It.IsAny<Func<IQueryable<usingFMSEntityDataModel.Configuration>, IOrderedEnumerable<usingFMSEntityDataModel.Configuration>>>(), It.IsAny<string>()))
            //    .Returns(new List<ConfigurationVM> { new ConfigurationVM { ConfigText = "" } });
            //mockFMSBudgetService.Setup(x => x.GetAll<FinancialYearVM, FinancialYear>(It.IsAny<Expression<Func<FinancialYear, bool>>>(), It.IsAny<Func<IQueryable<FinancialYear>, IOrderedEnumerable<FinancialYear>>>(), It.IsAny<string>()))
            //    .Returns(new List<FinancialYearVM> { new FinancialYearVM { Id = 1, FYYearCode = "FY 2019" } });

            var controller = new BudgetController(mockFMSBudgetService.Object, mockSessionProvider.Object);

            // Act
            var result = controller.GetAnnualBudget(1) as JsonResult;
            var response = (BudgetAnnualGetVM)result.Data;

            // Assert
            //Assert.AreEqual(1, response.FinancialYearId);
            Assert.AreEqual("BudgetCode", response.PrimaryBudgetVM.BudgetCode);
        }

        #region setup data
        /// <summary>
        /// Returns Mock PrimaryBudgetVM
        /// </summary>
        /// <param name="Id"></param>
        /// <param name="BudgetCode"></param>
        /// <param name="FinancialYearId"></param>
        /// <param name="OpeningBalance"></param>
        /// <returns></returns>
        public PrimaryBudgetVM GetPrimaryBudgetVM(int Id = 0, string BudgetCode = null, int FinancialYearId = 0, decimal OpeningBalance = 0)
        {
            return new PrimaryBudgetVM
            {
                Id = Id,
                BudgetCode = BudgetCode,
                FinancialYearId = FinancialYearId,
                OpeningBalance = OpeningBalance
            };
        }

        /// <summary>
        /// Returns Mock BudgetDetailVM
        /// </summary>
        /// <param name="Id"></param>
        /// <param name="PrimaryBudgetId"></param>
        /// <param name="SourceId"></param>
        /// <param name="FundingAmount"></param>
        /// <param name="FundingCost"></param>
        /// <param name="FundingCostTypeId"></param>
        /// <returns></returns>
        public BudgetDetailVM GetBudgetDetailVM(int Id = 0, int PrimaryBudgetId = 0, int SourceId = 0, decimal FundingAmount = 0, decimal FundingCost = 0, int FundingCostTypeId = 0)
        {
            return new BudgetDetailVM
            {
                FundingAmount = FundingAmount,
                FundingCost = FundingCost,
                FundingCostTypeId = FundingCostTypeId,
                Id = Id,
                PrimaryBudgetId = PrimaryBudgetId,
                SourceId = SourceId
            };
        }
        #endregion
    }
}
