using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Repository.Implementations.NoidaFMSImplementations;


namespace NST.Noida.ERP.FMS.Repository.Payment.PaymentVoucherOtherRepository
{
    public class FMSPaymentVoucherOtherRepository : FMSRepository<PaymentVoucherOtherMaster>, IFMSPaymentVoucherOtherRepository
    {
        public FMSPaymentVoucherOtherRepository(DbContext context) : base(context)
        { }

        public void CreatePaymentVoucherOther(PaymentVoucherOtherMaster paymentVoucherOther)
        {
            if (paymentVoucherOther.VoucherCode != 0)
            {
                foreach (var item in paymentVoucherOther.PaymentVoucherOtherDetails)
                {
                    item.VoucherCode = paymentVoucherOther.VoucherCode;
                    _context.Entry(item).State = item.ID == 0 ? EntityState.Added : EntityState.Modified;
                }
                _context.Entry(paymentVoucherOther).State = EntityState.Modified;
            }
            else
                _context.Set<PaymentVoucherOtherMaster>().Add(paymentVoucherOther);
        }

        public List<dynamic> GetPaymentVoucherOtherDetail(List<PaymentVoucherOtherDetail> paymentvoucherotherDetailVM)
        {
            var COALedgerDetails = _context.Set<COALedgerDetail>();
            var VendorDetails = _context.Set<PartyMaster>();
            var data = (from paymentVoucherOther in paymentvoucherotherDetailVM
                        join coa in COALedgerDetails on paymentVoucherOther.AccountHeadCode equals coa.LedgerId
                        join coa1 in COALedgerDetails on paymentVoucherOther.AccountCode equals coa1.LedgerId
                        join con in VendorDetails on paymentVoucherOther.PartyCode equals con.PartyId
                        select new
                        {
                            paymentVoucherOther.ID,
                            paymentVoucherOther.VoucherCode,
                            paymentVoucherOther.AccountHeadCode,
                            paymentVoucherOther.AccountCode,

                            paymentVoucherOther.Amount,
                            paymentVoucherOther.PartyCode,
                            paymentVoucherOther.Description,
                            paymentVoucherOther.IsActive,
                            Is_Visible = false,
                            IsDeleted = false,
                            AccountHeadName = coa.LedgerName,
                            AccountName = coa1.AccountLedegerCode,
                            PartyName = con.PartyName
                        }).ToList<dynamic>();

            return data;
        }

       

    }
}
