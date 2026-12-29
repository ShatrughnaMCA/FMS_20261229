using Kendo.Mvc.UI;
using NST.Noida.ERP.FMS.Service.Contracts;
using NST.Noida.ERP.FMS.ViewModel;
using NST.Noida.ERP.FMS.ViewModel.LMSModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.Service
{
    public interface IReceiptService : IFMSService
    {
        ReceiptIncomeModel AddReceiptIncome(ReceiptIncomeModel addReceipt, int userId);
        ReceiptDetailAddModelVM UpdateReceipt(int Id, int userId);
        List<M> GetAllInfo<M, T>(Expression<Func<T, bool>> filter = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "") where M : class where T : class;
        ReceiptDetailOtherAddModelVM CreateReceiptOther(ReceiptDetailOtherAddModelVM receiptDetailAddModelVM, int userId);
        ReceiptDetailAddModelVM AddReceiptDue(ReceiptDetailAddModelVM addReceipt, int userId, List<PaymentScheduleVM> lst, string emptryString);
        //ReceiptDetailAddModelVM UpdateReceiptDue(ReceiptDetailAddModelVM ReceiptDetailAddModelVM, int userId);

        ReceiptDetailAddModelVM GetDuesByRegistrationId(int AllotteeNumber,int Checking, out List<PaymentScheduleVM> PaymentSchedule, DateTime? dtFrom, DateTime? dtTo);
        //List<ReceiptDetailAddModelVM> Autofunction();

        List<ReceiptIncomeDetailCumulativeViewModelVM> GetDetailsRecordCumulative(List<ReceiptIncomeDetailViewModelVM> lst);
        void Autofunction();
        ReceiptDetailAddModelVM UpdateReceiptDue(ReceiptDetailAddModelVM ReceiptDetailAddModelVM, int userId, int regid);
        List<PaymentScheduleVM> GetCalculatedSchedule(object[] parameters);
        int UpdateReceiptDueIfMismatchLMS(object[] parameters);
        ReceiptDetailAddModelVM UpdateReceiptDueLMS(List<ReceiptDetailAddModelVM> ReceiptDetailAddModelVM, int userId, int regid = 0);

        DataSourceResult GetAllReceiptDetails(DataSourceRequest request, ReceiptDetailAddModelVM searchModel, int? RoleId,int UserId);

        DataSourceResult GetReceiptIncomeAsDataSource(DataSourceRequest request, ReceiptIncomeVVM model);
        DataSourceResult SearchChallanHistoryAsDataSource(DataSourceRequest request, ChallanViewModel model);
        DataSourceResult GetReceiptIncomeListAsDataSource(DataSourceRequest request, ReceiptIncomeViewModel model);
        DataSourceResult GetReceiptIncomeDetailByReceiptIdAsDataSource(DataSourceRequest request, ReceiptIncomeViewModel model);
        DataSourceResult GetChallanNoDropDownAsDataSource(DataSourceRequest request, ReceiptChallanViewModel model);
        DataSourceResult GetPaidChallanReceiptHeadAsDataSource(DataSourceRequest request, ReceiptChallanViewModel model);
        ReceiptChallanViewModel GetPaidChallanDetailToEditById(ReceiptChallanViewModel model);
        ReceiptChallanViewModel UpdateChallanAndReceiptByChallanNo(ReceiptChallanViewModel model);
        ReceiptChallanViewModel SaveReceiptChallanDetail(ReceiptChallanViewModel model);
        DataSourceResult GetReceiptIncomeReportForCAAsDataSource(DataSourceRequest request, ReceiptMasterViewModel model);
        JalPaymentMasterVM SaveJalChallanPaymentDetail(JalPaymentMasterVM model);
        DataSourceResult GetJalChallanReceiptIncomeDetailAsDataSource(DataSourceRequest request, ReceiptChallanViewModel model);
        ChallanReceiptIncomeVM GetChallanDetailForReceipt(ChallanReceiptIncomeVM receipt);
        ChallanReceiptIncomeVM SaveReceiptIncomeData(ChallanReceiptIncomeVM receiptVM);
        DataSourceResult GetJalChallanAsDataSource(DataSourceRequest request, ChallanViewModel model);
        ReceiptChallanViewModel GetReceiptChallanDetialsByReceiptIncomeId(ReceiptChallanViewModel model);
        OBPASApiViewModel GetChallanReceiptDetailsForOBPAS(OBPASApiViewModel model);
        DataSourceResult GeChequeDemandDrafttReceiptAsDataSource(DataSourceRequest request, DemandDraftViewModel model);
        DataSourceResult GetChallanInfoDetailAsDataSource(DataSourceRequest request, ReceiptChallanViewModel model);
        ReceiptChallanViewModel GetChallanInfoDetailById(ReceiptChallanViewModel model);
        ReceiptIncomeViewModel GetReceiptIncomeDetialsByReceiptIncomeId(ReceiptIncomeViewModel model);
        List<AccountViewModel> GetAccountLedgerListByType(AccountViewModel model);
        ReceiptIncomeViewModel GetChallanInformationForReceipt(string id);
        ReceiptIncomeViewModel SaveReceiptIncomeInfo(ReceiptIncomeViewModel model);
        ReceiptChallanViewModel GetReceiptChallanDetialsByChallanId(ReceiptChallanViewModel model);
        DataSourceResult GetPendingChallanInfoAsDataSource(DataSourceRequest request, PendingChallanInfoVM model);
        ResponseViewModel SavePendingChallanReceipt(List<PendingChallanInfoVM> list);
        ResponseViewModel SavePendingChallanInfo(PendingChallanInfoVM model);
        DemandDraftViewModel SavePendingDemandDraft(DemandDraftViewModel model);
    }
}
