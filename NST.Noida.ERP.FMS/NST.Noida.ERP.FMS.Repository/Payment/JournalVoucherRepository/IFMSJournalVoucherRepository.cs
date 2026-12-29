using NST.Noida.ERP.FMS.Common;
using NST.Noida.ERP.FMS.Common.Constants;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Repository.Contracts.NoidaFMSContracts;
using System.Collections.Generic;
//using NST.Noida.ERP.FMS.ViewModel.Payment;

namespace NST.Noida.ERP.FMS.Repository.Payment.JournalVoucherRepository
{
    public interface IFMSJournalVoucherRepository : IFMSRepository<JournalVoucherMaster>
    {
        void CreateJournalVoucher(JournalVoucherMaster journalVoucherMaster, int userId, string EntryType = FMSConstant.ENTRY_TYPE_N);
        List<dynamic> JournalVoucherDetailGetName(List<JournalVoucherDetail> journalVoucherDetailVM);
       
        //dynamic JournalVoucherMasterGetName(JournalVoucherMaster journalVoucherMasterVM);

    }
}
