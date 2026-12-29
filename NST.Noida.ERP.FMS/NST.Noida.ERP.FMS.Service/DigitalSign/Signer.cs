using NST.Noida.ERP.FMS.Common;
using NST.Noida.ERP.FMS.Common.Enums;
using NST.Noida.ERP.FMS.Service.Implementations;
using NST.Noida.ERP.FMS.ViewModel;
using System;
using System.Linq;
using System.Security.Cryptography.X509Certificates;


namespace NST.Noida.ERP.FMS.Service.DigitalSign
{
    public class Signer : FMSService, ISigner
    {
        private ICommonService _commonService;
        private IFMSSetupService _fmsSetupService;
        public Signer(ICommonService commonService, IFMSSetupService fMSSetupService)
        {
            _commonService = commonService;
            _fmsSetupService = fMSSetupService;
        }
        public SignatureVM SignatureDetails(int Approver, string id, string YearId)
        {
            var cert = Signer.GetByDialog();
            return SignatureFormat(cert, id, YearId, Approver);
        }

        private SignatureVM SignatureFormat(X509Certificate2 cert, string id, string YearId, int Approver)
        {
            int BudgetId = Convert.ToInt32(id);
            var Approver1 = FMSConstant.APPROVER_LEVEL_1; // (int)BudgetEstimateApproverIds.ApproverL1;
            var Approver2 = FMSConstant.APPROVER_LEVEL_2; // (int)BudgetEstimateApproverIds.ApproverL2;
            var Approver3 = FMSConstant.APPROVER_LEVEL_3; // (int)BudgetEstimateApproverIds.ApproverL3;
            var Approver4 = FMSConstant.APPROVER_LEVEL_4; // (int)BudgetEstimateApproverIds.ApproverL4;
            var Approver5 = FMSConstant.APPROVER_LEVEL_5;
            SignatureVM _SignatureVM = new SignatureVM();
            _SignatureVM.Name = "_";
            _SignatureVM.Details = "_";
            int? LevelStatus;
            //var BudgetApproval = _fMSUnitOfWork.BudgetEstimationApprovalRepository.GetAll().Where(x => x.BudgetEstimateId == BudgetId).ToList();
            //if (BudgetApproval != null && BudgetApproval.Count() > 0)
            //{
            //    if (Approver1 == Approver)
            //    {
            //        LevelStatus = BudgetApproval.Select(x => x.Level1Status).FirstOrDefault();
            //        if (LevelStatus == 1)
            //        {                        
            //            _SignatureVM.Name = cert.GetNameInfo(X509NameType.SimpleName, false).ToString();
            //            _SignatureVM.Details = cert.Subject.ToString();
            //        }
            //    }
            //    if (Approver2 == Approver)
            //    {
            //        LevelStatus = BudgetApproval.Select(x => x.Level2Status).FirstOrDefault();
            //        if (LevelStatus == 1)
            //        {
            //            _SignatureVM.Name = cert.GetNameInfo(X509NameType.SimpleName, false).ToString();
            //            _SignatureVM.Details = cert.Subject.ToString();
            //        }
            //    }
            //    if (Approver3 == Approver)
            //    {
            //        LevelStatus = BudgetApproval.Select(x => x.Level3Status).FirstOrDefault();
            //        if (LevelStatus == 1)
            //        {
            //            _SignatureVM.Name = cert.GetNameInfo(X509NameType.SimpleName, false).ToString();
            //            _SignatureVM.Details = cert.Subject.ToString();
            //        }
            //    }
            //    if (Approver4 == Approver)
            //    {
            //        LevelStatus = BudgetApproval.Select(x => x.Level4Status).FirstOrDefault();
            //        if (LevelStatus == 1)
            //        {
            //            _SignatureVM.Name = cert.GetNameInfo(X509NameType.SimpleName, false).ToString();
            //            _SignatureVM.Details = cert.Subject.ToString();
            //        }
            //    }
            //}
            ////_SignatureVM.Name = cert.GetNameInfo(X509NameType.SimpleName, false).ToString();
            ////_SignatureVM.Details = cert.Subject.ToString();
            return _SignatureVM;
        }


        public static X509Certificate2 GetByDialog(StoreName storeName = StoreName.My, StoreLocation storeLocation = StoreLocation.CurrentUser, bool validOnly = false, bool requirePrivateKey = false)
        {
            X509Store store = null;
            X509Certificate2 result;
            try
            {
                store = new X509Store(storeName, storeLocation);
                store.Open(OpenFlags.ReadOnly);
                var selections = store.Certificates;

                result = selections.Cast<X509Certificate2>().FirstOrDefault();//.ToArray().ToList();


                //if (requirePrivateKey)
                //{
                //    var filtered = selections.Cast<X509Certificate2>().Where(cert => cert.HasPrivateKey && cert.SerialNumber != null).ToArray().First();
                //    selections = new X509Certificate2Collection(filtered);
                //}
                //var selection = X509Certificate2UI.SelectFromCollection(selections, "Certificates", "Select one to sign", X509SelectionFlag.SingleSelection);
                //result = selection.Count == 0 ? null : selection.Cast<X509Certificate2>().FirstOrDefault();

            }
            finally
            {
                if (store != null)
                {
                    store.Close();
                }
            }
            return result;
        } 

    }
}
