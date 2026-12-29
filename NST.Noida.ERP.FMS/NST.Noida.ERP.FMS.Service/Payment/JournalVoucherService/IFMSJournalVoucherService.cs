using NST.Noida.ERP.FMS.Service.Contracts;
using NST.Noida.ERP.FMS.ViewModel;
using System;
using System.Collections.Generic;
using Kendo.Mvc.UI;

namespace NST.Noida.ERP.FMS.Service
{
    public interface IFMSJournalVoucherService : IFMSService
    {
        JournalVoucherVM CreateJournalVoucher(JournalVoucherVM journalVoucherVM, int userId);
        JournalVoucherVM GetJournalVoucher(int VoucherCode);
        List<JournalVoucherMasterVM> GetAllJournalVoucherNum();
        List<JournalVoucherMasterVM> GetAllJournalVoucherDetails(string VoucherNumber, DateTime? VoucherDate);
        JournalVoucherVM ReverseEntryVoucher(int VoucherCode, int userId);
        DataSourceResult GetJournalVoucherEntriesAsDataSouce(DataSourceRequest request, JournalVoucherMasterVM journalVoucherModel);
        DataSourceResult GetJournalVoucherMasterDataAsDataSource(DataSourceRequest request, JournalVoucherViewModel jvm);
    }
}
