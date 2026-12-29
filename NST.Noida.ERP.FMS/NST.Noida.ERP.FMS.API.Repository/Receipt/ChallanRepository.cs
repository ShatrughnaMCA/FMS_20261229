using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using log4net;
using NST.Noida.ERP.FMS.Common;
using NST.Noida.ERP.FMS.Common.Constants;
using NST.Noida.ERP.FMS.Common.Helpers;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Model.DbContextEntities.PIMSEntityDataModel;
using NST.Noida.ERP.FMS.ViewModel;
using System.Data.Entity;
using static NST.Noida.ERP.FMS.ViewModel.DNSModuleNames;
using System.Net;

namespace NST.Noida.ERP.FMS.API.Repository
{
    public class ChallanRepository : IChallanRepository
    {
        private static readonly ILog _log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        CultureInfo cultures = new CultureInfo("en-US");
        private readonly string _CGST = Convert.ToString(ConfigurationManager.AppSettings["CGST_Output"], new CultureInfo("en-US"));
        private readonly string _SGST = Convert.ToString(ConfigurationManager.AppSettings["SGST_Output"], new CultureInfo("en-US"));
        private readonly string _IGST = Convert.ToString(ConfigurationManager.AppSettings["IGST_Output"], new CultureInfo("en-US"));
        private readonly string _Role = ConfigurationManager.AppSettings["Role"].ToString();

        private readonly List<string> _NOIDA_ADMIN = new List<string> { "ADMIN", "NOIDA_JAL", "PLANNING", "COMPLETION" };
        private readonly int _validity_days = Convert.ToInt32(ConfigurationManager.AppSettings["CHALLAN_VALIDITY"]);

        private readonly IHttpClientHelper _HttpClient;

        public ChallanRepository() //IHttpClientHelper httpClient
        {
            _HttpClient = new HttpClientHelper();
        }

        public ReceiptIncomeVM AddReceiptVoucher(ReceiptIncomeVM receiptDetails)
        {
            using (var dbcontext = new NoidaFMSEntities())
            {
                int SlNo = 0;
                var newVoucherNo = string.Empty;
                var duplicateTransNo = dbcontext.ReceiptIncomes.Where(r => r.SourceReferenceNo == receiptDetails.SourceReferenceNo && r.BankCode == receiptDetails.UserId).FirstOrDefault();
                if (duplicateTransNo == null)
                {
                    var receiptIncomes = dbcontext.ReceiptIncomes.Where(xc => xc.ChallanNo == receiptDetails.ChallanNo && xc.CanEditReceipt).FirstOrDefault();
                    if (receiptIncomes == null)
                    {
                        var _userInfo = dbcontext.Bank_UserMaster.FirstOrDefault(x => x.UserName.ToUpper() == receiptDetails.UserId.ToUpper());
                        var challanMst = dbcontext.ChallanMasters.Where(m => m.Challan_Id == receiptDetails.ChallanNo).FirstOrDefault();
                        var challanDetails = dbcontext.ChallanTrans.Where(m => m.Challan_Master_Id.ToString() == receiptDetails.ChallanNo).ToList();
                        try
                        {
                            if (challanMst != null && challanDetails.Count > 0)
                            {
                                if (challanMst.TotalAmount == receiptDetails.ChallanAmount)
                                {
                                    int? payTypeId = !string.IsNullOrEmpty(receiptDetails.PaymentReceiveType) ? dbcontext.BankPaymentModes.Where(m => m.ModeValue.ToUpper() == receiptDetails.PaymentReceiveType.ToUpper()).FirstOrDefault().ConfigId : 68;
                                    var _FY = dbcontext.FinancialYears.Where(m => m.IsCurrentFinancialYear == true).FirstOrDefault();
                                    var fY = dbcontext.FinancialYears.Where(m => m.IsCurrentFinancialYear == true).FirstOrDefault().Id;
                                    var prefix = "RI-" + DateTime.Now.Year.ToString() + DateTime.Now.Month + DateTime.Now.Day + DateTime.Now.Hour + DateTime.Now.Minute;
                                    receiptDetails.VoucherNo = prefix + receiptDetails.ChallanNo;

                                    //Creating New Receipt
                                    var newReceipt = new ReceiptIncome();
                                    newReceipt.SourceReferenceNo = receiptDetails.SourceReferenceNo;
                                    newReceipt.SourceTypeId = 2;
                                    newReceipt.VoucherNo = receiptDetails.VoucherNo;
                                    newReceipt.VoucherDate = DateTime.Now;
                                    newReceipt.BankId = challanMst.Bank_Id;
                                    newReceipt.BankName = dbcontext.BankMasters.Where(m => m.bankId == challanMst.Bank_Id).FirstOrDefault().bankName;
                                    newReceipt.BankCode = dbcontext.BranchMasters.Where(m => m.branchId == challanMst.Branch_Id).FirstOrDefault().Bank_BranchCode;
                                    newReceipt.DepositeDate = receiptDetails.DepositeDate;
                                    newReceipt.Description = receiptDetails.Description;
                                    newReceipt.ChallanNo = receiptDetails.ChallanNo;
                                    newReceipt.ChallanAmount = challanMst.TotalAmount;

                                    if (challanMst.Department_Id != null && challanMst.Department_Id > 0)
                                    {
                                        newReceipt.DepartmentId = challanMst.Department_Id;
                                        var _Deparment = dbcontext.DepartmentMasters.Where(d => d.DepartmentId == challanMst.Department_Id).FirstOrDefault();
                                        if (_Deparment != null)
                                        {
                                            newReceipt.DepartmentName = _Deparment.DepartmentName;
                                        }
                                        else
                                        {
                                            newReceipt.DepartmentName = "OTHER";
                                        }
                                    }
                                    else
                                    {
                                        newReceipt.DepartmentId = 9;
                                        newReceipt.DepartmentName = "OTHER";
                                    }

                                    newReceipt.DepositorName = challanMst.Allottee;
                                    newReceipt.SectorId = challanMst.Sector_Id;
                                    newReceipt.SectorName = challanMst.Sector_Name;
                                    newReceipt.BlockId = challanMst.Block_Id;
                                    newReceipt.BlockName = challanMst.Block_Name;
                                    newReceipt.PlotName = challanMst.Plot_No;
                                    newReceipt.RegId = challanMst.Rid;
                                    newReceipt.GSTNo = challanMst.GST_No;
                                    newReceipt.ApplicantName = challanMst.Allottee;
                                    newReceipt.ApplicantAddress = challanMst.Address;
                                    newReceipt.FYCode = _FY.Id;
                                    newReceipt.FinancialYear = _FY.FYYearCode;
                                    newReceipt.CreatedOn = DateTime.Now;
                                    newReceipt.CreatedBy = (_userInfo != null && _userInfo.UserRefId != null) ? _userInfo.UserRefId : challanMst.Bank_Id;//new added
                                    newReceipt.ClearanceDate = receiptDetails.ClearanceDate;
                                    newReceipt.CanEditReceipt = true;
                                    newReceipt.PaymentReceiveTypeId = payTypeId > 0 ? payTypeId : null;
                                    newReceipt.Description = "Through API";

                                    dbcontext.ReceiptIncomes.Add(newReceipt);
                                    // to do changes
                                    var _BankBranch = dbcontext.BranchMasters.Where(m => m.branchId == challanMst.Branch_Id).FirstOrDefault();
                                    receiptDetails.BankLedgerId = _BankBranch.BranchLedgerId == null ? 1710 : (int)_BankBranch.BranchLedgerId;

                                    //receiptDetails.BankLedgerId = (int)dbcontext.BranchMasters.Where(m => m.branchId == challanMst.Branch_Id).FirstOrDefault().BranchLedgerId;
                                    //LedgerCodeVM LedgerCodeVM = new LedgerCodeVM
                                    //{
                                    //    BankBalance = receiptDetails.BankLedgerId //1710
                                    //};
                                    //LedgerCodeVM.CGSTPayable = Convert.ToInt32(_CGST, cultures);
                                    //LedgerCodeVM.SGSTPayable = Convert.ToInt32(_SGST, cultures);
                                    //LedgerCodeVM.IGSTPayable = Convert.ToInt32(_IGST, cultures);

                                    List<AccountTransaction> AccountTransList = new List<AccountTransaction>();
                                    List<ReceiptIncomeDetail> reciptTransList = new List<ReceiptIncomeDetail>();
                                    AccountTransaction accTranBank = new AccountTransaction
                                    {
                                        VNo = receiptDetails.VoucherNo,
                                        VDate = DateTime.Now,
                                        GlCode = receiptDetails.BankLedgerId,
                                        DrAmt = challanMst.TotalAmount,
                                        LocalDrAmt = challanMst.TotalAmount,
                                        SNO = ++SlNo,
                                        FYId = _FY.Id,
                                        CreatedOn = DateTime.Now,
                                        DepartmentID = Convert.ToInt32(newReceipt.DepartmentId),
                                        PartyId = receiptDetails.LedgerId,
                                        TransactionType = FMSConstant.RECEIPT_INVOICE_PREFIX,
                                        Narration = "BankTrans",
                                        Remarks = "BankTrans"
                                    };
                                    AccountTransList.Add(accTranBank);
                                    foreach (var item in challanDetails)
                                    {
                                        //var Sub_LedgerId = dbcontext.RECEIPT_SUB_HEAD.Where(m => m.RECEIPT_SUBHEAD_ID == item.Subhead_Id).FirstOrDefault().AccruedLedgerId;
                                        var Sub_LedgerId = dbcontext.ReceiptSubHeadMsts.Where(m => m.ReceiptSubHeadId == item.Subhead_Id).FirstOrDefault().LedgerId;
                                        var LedgerDetails = dbcontext.COALedgerDetails.Where(m => m.LedgerId == Sub_LedgerId).FirstOrDefault();
                                        int? Primary_LedgerId = 0, Head_LedgerId = 0;
                                        if (LedgerDetails != null)
                                        {
                                            Primary_LedgerId = LedgerDetails.PrimaryAccountId;
                                            Head_LedgerId = LedgerDetails.AccountCategoryId;
                                        }
                                        ReceiptIncomeDetail receiptIncomeDetails = new ReceiptIncomeDetail();

                                        receiptIncomeDetails.ReceiptIncomeId = newReceipt.ReceiptIncomeId;
                                        receiptIncomeDetails.DepositHeadId = Head_LedgerId;
                                        //receiptIncomeDetails.LedgerId = Primary_LedgerId;
                                        receiptIncomeDetails.SubDepositHeadId = Sub_LedgerId;
                                        //receiptIncomeDetails.TaxableAmount = item.Amount;
                                        if (item.Subhead_Id == 622 || item.Subhead_Id == 633 || item.Subhead_Id == 635)
                                        {
                                            item.Amount = item.Amount == null ? 0 : (item.Amount < 0 ? item.Amount : decimal.Negate(item.Amount.Value));
                                        }
                                        receiptIncomeDetails.TaxableAmount = item.Amount;
                                        receiptIncomeDetails.SGSTPayableAmount = decimal.Zero;
                                        receiptIncomeDetails.CGSTPayableAmount = decimal.Zero;
                                        receiptIncomeDetails.IGSTPayableAmount = decimal.Zero;
                                        receiptIncomeDetails.IsActive = true;
                                        receiptIncomeDetails.ReceiptHeadId = item.Head_Id;
                                        receiptIncomeDetails.ReceiptSubheadId = item.Subhead_Id;

                                        reciptTransList.Add(receiptIncomeDetails);

                                        AccountTransaction acctran = new AccountTransaction
                                        {
                                            VNo = receiptDetails.VoucherNo,
                                            VDate = DateTime.Now,
                                            GlCode = (int)Sub_LedgerId,
                                            CrAmt = item.Amount,
                                            LocalCrAmt = item.Amount,
                                            SNO = ++SlNo,
                                            FYId = _FY.Id,
                                            CreatedOn = DateTime.Now,
                                            DepartmentID = Convert.ToInt32(newReceipt.DepartmentId),//receiptDetails.DepartmentId
                                            PartyId = receiptDetails.LedgerId,
                                            TransactionType = FMSConstant.RECEIPT_INVOICE_PREFIX
                                        };

                                        AccountTransList.Add(acctran);
                                    }
                                    dbcontext.ReceiptIncomeDetails.AddRange(reciptTransList);
                                    dbcontext.AccountTransactions.AddRange(AccountTransList);
                                    dbcontext.SaveChanges();

                                    ////jal API Integration July 2022
                                    //if (challanMst.Department_Id == 94)
                                    //{
                                    //    var _JalApiToken = _HttpClient.GetJalApiToken();

                                    //    string[] _receiptId = newReceipt.VoucherNo.Split('-');
                                    //    var _jalReceipt = new JalApiModel
                                    //    {
                                    //        Erp_Receipt_Id = _receiptId[1],
                                    //        Rid = newReceipt.RegId != null ? newReceipt.RegId.ToString() : "",
                                    //        Consumer_No = challanMst.FormNumber,
                                    //        Paid_Amt = (float)newReceipt.ChallanAmount,
                                    //        Challan_NO = newReceipt.ChallanNo,
                                    //        Clearance_Date = newReceipt.ClearanceDate.Value,
                                    //        Status = "SUCCESS",
                                    //        Bank_Code = newReceipt.BankCode
                                    //    };

                                    //    var data = _HttpClient.PostJalReceiptData(_JalApiToken.access_token, _jalReceipt);
                                    //}

                                    //}
                                    receiptDetails.ReturnType = ReturnType.Success;
                                    //}
                                }
                                else
                                {
                                    receiptDetails.ReturnType = ReturnType.Mismatch;
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            //throw ex;
                            receiptDetails.ReturnType = ReturnType.Exception;
                            receiptDetails.StatusMessage = "Message: " + ex.Message + ", StackTrace: " + ex.StackTrace;
                            return receiptDetails;
                        }

                    }
                    else
                    {
                        receiptDetails.ReturnType = ReturnType.Exist;
                    }
                }
                else
                {
                    receiptDetails.ReturnType = ReturnType.Duplicate;
                }
                return receiptDetails;
            }
        }

        public ChallanViewModel GetChallanByChallanId(string challanId, string bankId, decimal? Amount)
        {
            using (var dbcontext = new NoidaFMSEntities())
            {
                var ChallanData = (from mst in dbcontext.ChallanMasters
                                   join dept in dbcontext.DepartmentMasters on mst.Department_Id equals dept.DepartmentId
                                   join bank in dbcontext.BankMasters on mst.Bank_Id equals bank.bankId
                                   where mst.Challan_Id == challanId && mst.Is_Active == true
                                   select new ChallanViewModel
                                   {
                                       Challan_Id = mst.Challan_Id,
                                       Id = mst.Id,
                                       Rid = mst.Rid,
                                       Department_Id = mst.Department_Id,
                                       DepartmentName = dept.DepartmentName,
                                       BankName = bank.bankName,
                                       BranchName = mst.BranchMaster.branchName,
                                       //Sector_Id = mst.Sector_Id,
                                       //Block_Id = mst.Block_Id,
                                       Plot_No = mst.Plot_No,
                                       Allottee = mst.Allottee,
                                       Address = mst.Address,
                                       Mobile_No = mst.Mobile_No,
                                       Email = mst.Email,
                                       //Bank_Id = mst.Bank_Id,
                                       //Branch_Id = mst.Branch_Id,
                                       Account_Number = mst.Account_Number,
                                       IFSCCode = mst.IFSCCode,
                                       //ChallanTypeId = mst.ChallanTypeId,
                                       Created_Date = mst.Created_Date,
                                       Generate_Date = mst.Generate_Date,
                                       //Created_By = mst.Created_By,
                                       PAN = mst.PAN,
                                       GST_No = mst.GST_No,

                                       //added on 31st may 2020
                                       Sector = mst.Sector_Name,
                                       Block = mst.Block_Name,
                                       ReceivedFromOrg = mst.ReceivedFromOrg,
                                       ReceivedFrom = mst.ReceivedFrom,
                                       ChequeDate = mst.ChequeDate,
                                       ChequeNumber = mst.ChequeNumber,
                                       TotalAmount = mst.TotalAmount,
                                       //CategoryTypeId = mst.CategoryTypeId,
                                       //CategoryName = dbcontext.WorkCircleMaster_PMS.Where(w => w.WorkCircleCode == mst.CategoryTypeId).FirstOrDefault().WorkCircle,
                                       CategoryName = mst.CategoryTypeId != null ? dbcontext.DivisionMasters.Where(w => w.DivisionId == mst.CategoryTypeId).FirstOrDefault().DivisionName : string.Empty,
                                       PaymentMode = mst.PaymentMode
                                   }).FirstOrDefault();
                if (ChallanData != null && ChallanData.Id >= 0)
                {
                    ChallanData.TransactionHeadList = (from tran in dbcontext.ChallanTrans
                                                  join head in dbcontext.ReceiptHeadMsts on tran.Head_Id equals head.ReceiptId
                                                  join sub in dbcontext.ReceiptSubHeadMsts on tran.Subhead_Id equals sub.ReceiptSubHeadId
                                                  where tran.Challan_Master_Id.ToString() == ChallanData.Challan_Id
                                                  select new ChallanTransViewModel
                                                  {
                                                      ReceiptHead = head.ReceiptHead,
                                                      ReceiptHeadId = tran.Head_Id,
                                                      ReceiptSubHead = sub.ReceiptSubHead,
                                                      ReceiptSubHeadId = tran.Subhead_Id,
                                                      HeadAmount = tran.Amount,
                                                      RId = tran.Rid
                                                  }).ToList();
                }
                return ChallanData;
            }
        }
        private string GetDocumentNumber(DocumentNumberingSchemeVM documentNumberingSchemeVM)
        {
            var documentNumbering = documentNumberingSchemeVM;

            var number = string.Empty;
            if (!string.IsNullOrEmpty(documentNumbering.DocPrefix))
                number = documentNumbering.DocPrefix;
            var currentNo = documentNumbering.DocCurrNo.ToString();
            if (!documentNumbering.DocNumFill)
            {
                if (documentNumbering.DocCharFill != null)
                {
                    currentNo = currentNo.PadLeft(documentNumbering.DocBodyLen,
                        Convert.ToChar(documentNumbering.DocCharFill));
                }
            }
            number += currentNo;
            if (!string.IsNullOrEmpty(documentNumbering.DocSuffix))
                number += documentNumbering.DocSuffix;

            return number;
        }
        public DocumentNumberingSchemeVM GetDocumentNumberByModuleName(string ModuleName)
        {
            using (var dbcontext = new NoidaFMSEntities())
            {
                var documentNum = new DocumentNumberingSchemeVM();
                if (!string.IsNullOrEmpty(ModuleName))
                {
                    var documentNumbering = (from doc in dbcontext.DocumentNumberingSchemes
                                             where doc.ModuleName == ModuleName && doc.FinancialYear1.FYStartDate.Year == DateTime.Now.Year
                                             select new DocumentNumberingSchemeVM
                                             {
                                                 ModuleName = doc.ModuleName,
                                                 FinancialYear = doc.FinancialYear,
                                                 DocBodyLen = doc.DocBodyLen,
                                                 DocCharFill = doc.DocCharFill,
                                                 DocCurrNo = doc.DocCurrNo,
                                                 DocDesc = doc.DocDesc,
                                                 DocEndDate = doc.DocEndDate,
                                                 DocEndNo = doc.DocEndNo,
                                                 DocMode = doc.DocMode,
                                                 DocNumFill = doc.DocNumFill,
                                                 DocPrefix = doc.DocPrefix,
                                                 DocStartDate = doc.DocStartDate,
                                                 DocStartNo = doc.DocStartNo,
                                                 DocSuffix = doc.DocSuffix,
                                                 DocTotalLen = doc.DocTotalLen,
                                                 DocType = doc.DocType,
                                                 FinancialYearCode = doc.FinancialYear1.FYYearCode
                                             }).FirstOrDefault();
                    if (documentNumbering != null)
                    {
                        if (documentNumbering.DocCurrNo == documentNumbering.DocEndNo)
                        {
                            documentNumbering.status = ReturnType.NotAvailable; // current number is equal to end number
                            return documentNumbering;
                        }

                        if (documentNumbering != null)
                            documentNumbering.DocumentNumber = GetDocumentNumber(documentNumbering);
                        else
                            documentNumbering.status = ReturnType.NotExist; // no data found
                    }
                    documentNum = documentNumbering;
                }
                return documentNum;
            }
        }

        public FinancialYearVM GetFYData()
        {
            var currentDate = DateTime.Now;

            using (var dbcontext = new NoidaFMSEntities())
            {
                var result = new FinancialYearVM();
                //var Data = dbcontext.FinancialYears.Where(xc => xc.FYStartDate <= currentDate && xc.FYEndDate >= currentDate).FirstOrDefault();
                var Data = dbcontext.FinancialYears.Where(xc => xc.IsCurrentFinancialYear == true).FirstOrDefault();
                if (Data != null)
                {
                    result.FYEndDate = Data.FYEndDate;
                    result.FYStartDate = Data.FYStartDate;
                    result.FYYearCode = Data.FYYearCode;
                }
                return result;
            }
        }

        public ActionResponseVM ValidateBank(string challanId, string bankId)
        {
            ActionResponseVM _response = new ActionResponseVM();
            using (var dbcontext = new NoidaFMSEntities())
            {
                var _ExChallan = dbcontext.ChallanMasters.FirstOrDefault(x => x.Challan_Id == challanId);
                if (_ExChallan != null)
                {
                    var _BankBranch = dbcontext.BranchMasters.Where(m => m.Bank_BranchCode == bankId && m.IsActive == true).FirstOrDefault();
                    var _Bank = _BankBranch?.BankMaster;
                    if (_BankBranch != null && _Bank != null)
                    {
                        if (_ExChallan.BranchMaster.Bank_BranchCode == bankId)
                        {
                            _response.Status = FMSConstant.STATUS_ACTIVE;
                            _response.Message = "SUCCESS";
                        }
                        else
                        {
                            _response.Status = FMSConstant.STATUS_INACTIVE;
                            _response.Message = ValidationMessages.API_InvalidBank_Challan;
                        }
                    }
                    else
                    {
                        _response.Status = FMSConstant.STATUS_INACTIVE;
                        _response.Message = ValidationMessages.API_BankValid;
                    }
                }
                else
                {
                    _response.Status = FMSConstant.STATUS_INACTIVE;
                    _response.Message = "Challan: " + ValidationMessages.API_NotFound;
                }

                return _response;
            }
        }

        public ActionResponseVM DepositeDemandDraft(ReceiptIncomeVM receiptDetails)
        {
            var _response = new ActionResponseVM();
            using (var dbcontext = new NoidaFMSEntities())
            {
                var challan = dbcontext.ChallanMasters.Where(c => c.Challan_Id == receiptDetails.ChallanNo && c.Is_Active == true).FirstOrDefault();
                if (challan.TotalAmount == receiptDetails.ChallanAmount)
                {
                    var _FY = dbcontext.FinancialYears.FirstOrDefault(x=>x.IsCurrentFinancialYear == true);
                    var demandDraft = dbcontext.Bank_DemandDraft.Where(x => x.ChallanId.ToString() == receiptDetails.ChallanNo && x.Is_Active == true).FirstOrDefault();
                    if (demandDraft == null)
                    {
                        var dd = new Bank_DemandDraft
                        {
                            ChallanId = Convert.ToInt32(receiptDetails.ChallanNo),
                            Challan_Generate_Date = challan.Generate_Date,
                            BankCode = receiptDetails.UserId,
                            ChallanAmount = challan.TotalAmount,
                            CreatedDate = DateTime.Now,
                            DDStatus = FMSConstant.STATUS_PENDING,// BankPaymentStatus.PendingStatus,
                            DemandDraftNo = receiptDetails.SourceReferenceNo,
                            Depositedate = receiptDetails.DepositeDate,
                            PaymentMode = "DD",
                            Is_Active = true,
                            FinancialYear = _FY.FYYearCode
                        };

                        dbcontext.Bank_DemandDraft.Add(dd);
                        dbcontext.SaveChanges();

                        _response.Message = ValidationMessages.API_DDDeposit;
                        _response.Status = FMSConstant.STATUS_ACTIVE;
                    }
                    else if (demandDraft.DDStatus.ToUpper() == FMSConstant.STATUS_PENDING.ToUpper())
                    {
                        _response.Message = ValidationMessages.API_DuplicateDD;
                        _response.Status = FMSConstant.STATUS_INACTIVE;
                    }
                    else if (demandDraft.DDStatus.ToUpper() == FMSConstant.STATUS_CLEAR.ToUpper())
                    {
                        _response.Message = ValidationMessages.API_InvalidDD;
                        _response.Status = FMSConstant.STATUS_INACTIVE;
                    }
                }
                else
                {
                    _response.Status = FMSConstant.STATUS_INACTIVE;
                    _response.Message = "Amount: " + ValidationMessages.API_Mismatch;
                }
                return _response;
            }
        }

        public ActionResponseVM ClearDemandDraft(ReceiptIncomeVM receiptDetails)
        {
            var _response = new ActionResponseVM();
            using (var dbcontext = new NoidaFMSEntities())
            {
                var demandDraft = dbcontext.Bank_DemandDraft.Where(x => x.ChallanId.ToString() == receiptDetails.ChallanNo && x.Is_Active == true && x.DDStatus == FMSConstant.STATUS_PENDING).FirstOrDefault();
                if (demandDraft != null)
                {
                    if (receiptDetails.PaymentStatus == FMSConstant.BANK_PAYMENT_CANCEL)
                    {
                        demandDraft.DDStatus = FMSConstant.STATUS_CANCEL;
                        demandDraft.Is_Active = false;
                        demandDraft.ModifiedDate = DateTime.Now;
                        demandDraft.Reason = receiptDetails.OF2;

                        dbcontext.SaveChanges();

                        _response.Status = FMSConstant.STATUS_ACTIVE;
                        _response.Message = ValidationMessages.API_DDCancel;
                    }
                    else if (receiptDetails.PaymentStatus == FMSConstant.BANK_PAYMENT_CLEAR)
                    {
                        demandDraft.DDStatus = FMSConstant.STATUS_CLEAR;
                        demandDraft.ModifiedDate = DateTime.Now;
                        demandDraft.ClearanceDate = receiptDetails.ClearanceDate;

                        dbcontext.SaveChanges();

                        _response.Status = FMSConstant.STATUS_ACTIVE;
                        _response.Message = ValidationMessages.API_DDClear;
                    }
                }
                else
                {
                    var _FY = dbcontext.FinancialYears.FirstOrDefault(x=>x.IsCurrentFinancialYear == true);
                    var _Challan = dbcontext.ChallanMasters.FirstOrDefault(x => x.Challan_Id == receiptDetails.ChallanNo);
                    var _ExDD = dbcontext.Bank_DemandDraft.Where(x => x.ChallanId.ToString() == receiptDetails.ChallanNo && x.Is_Active == true).FirstOrDefault();
                    if (_ExDD == null)
                    {
                        string _ddstatus = receiptDetails.PaymentStatus == FMSConstant.BANK_PAYMENT_CLEAR ? "Clear" : (receiptDetails.PaymentStatus == FMSConstant.BANK_PAYMENT_CANCEL ? "Cancel" : "Pending");
                        var newDD = new Bank_DemandDraft
                        {
                            ChallanId = Convert.ToInt32(receiptDetails.ChallanNo),
                            Challan_Generate_Date = _Challan != null ? _Challan.Generate_Date : DateTime.Now,
                            BankCode = receiptDetails.UserId,
                            ChallanAmount = receiptDetails.ChallanAmount,
                            CreatedDate = DateTime.Now,
                            DDStatus = _ddstatus,
                            DemandDraftNo = receiptDetails.SourceReferenceNo,
                            Depositedate = receiptDetails.DepositeDate,
                            ClearanceDate = receiptDetails.ClearanceDate,
                            PaymentMode = "DD",
                            Is_Active = true,
                            FinancialYear = _FY.FYYearCode
                        };
                        dbcontext.Bank_DemandDraft.Add(newDD);
                        dbcontext.SaveChanges();
                    }

                    _response.Status = FMSConstant.STATUS_ACTIVE;
                    _response.Message = ValidationMessages.API_DDDeposit;
                }
                return _response;
            }
        }

        public ActionResponseVM ValidateDemandDraft(ReceiptIncomeVM receiptDetails)
        {
            var _response = new ActionResponseVM();
            using (var dbcontext = new NoidaFMSEntities())
            {
                var _ExDD = dbcontext.Bank_DemandDraft.Where(x => x.ChallanId.ToString() == receiptDetails.ChallanNo && x.Is_Active == true).FirstOrDefault();
                if (_ExDD != null)
                {
                    if (_ExDD.DDStatus.ToUpper() == FMSConstant.STATUS_PENDING.ToUpper())
                    {
                        _response.Status = FMSConstant.STATUS_ACTIVE;
                        _response.StatusCode = FMSConstant.BANK_PAYMENT_PENDING;
                        _response.Message = "DD: " + FMSConstant.STATUS_PENDING;
                    }
                    else if (_ExDD.DDStatus.ToUpper() == FMSConstant.STATUS_CANCEL.ToUpper())
                    {
                        _response.Status = FMSConstant.STATUS_ACTIVE;
                        _response.StatusCode = FMSConstant.BANK_PAYMENT_CANCEL;
                        _response.Message = "DD: " + FMSConstant.STATUS_CANCEL;
                    }
                    else if (_ExDD.DDStatus.ToUpper() == FMSConstant.STATUS_CLEAR.ToUpper())
                    {
                        _response.Status = FMSConstant.STATUS_ACTIVE;
                        _response.StatusCode = FMSConstant.BANK_PAYMENT_CLEAR;
                        _response.Message = "DD: " + FMSConstant.STATUS_CLEAR;
                    }
                    else if (_ExDD.ChallanAmount != receiptDetails.ChallanAmount)
                    {
                        _response.Status = FMSConstant.STATUS_ACTIVE;
                        _response.StatusCode = FMSConstant.BANK_PAYMENT_PENDING;
                        _response.Message = "DD: Amount " + ValidationMessages.API_Mismatch;
                    }
                    else
                    {
                        _response.Status = FMSConstant.STATUS_ACTIVE;
                        _response.StatusCode = 0;
                        _response.Message = "DD: Exist but status not cleared. ";
                    }
                }
                else
                {
                    _response.Status = FMSConstant.STATUS_INACTIVE;
                    _response.StatusCode = Convert.ToInt32(HttpStatusCode.NotFound);
                    _response.Message = ValidationMessages.API_DDNotFound;
                }
                return _response;
            }
        }

        public PaymentModeVM GetPaymentModeDetails(string userId, string paymentReceiveType)
        {
            using (var dbcontext = new NoidaFMSEntities())
            {
                var paymentType = (from pay in dbcontext.PaymentModes
                                   where pay.ModeValue.ToUpper() == paymentReceiveType.ToUpper() && pay.BankCode == userId && pay.IsActive == true
                                   select new PaymentModeVM
                                   {
                                       PaymentMode1 = pay.PaymentMode1,
                                       PaymentMode_ConfigId = pay.PaymentMode_ConfigId,
                                       ModeValue = pay.ModeValue,
                                       BankCode = pay.BankCode,
                                       Description = pay.Description,
                                       Id = pay.Id,
                                       StatusCode = 200,
                                       StatusMessage = ValidationMessages.API_Success,
                                       ModeType = pay.ModeType
                                   }).FirstOrDefault();
                return paymentType;
            }
        }

        public List<string> GetPaymentModeList(string userId)
        {
            List<string> paymentlist = new List<string>();
            using (var dbcontext = new NoidaFMSEntities())
            {
                //paymentlist = (from pay in dbcontext.PaymentModes
                //               where pay.BankCode == userId && pay.IsActive == true
                //               select pay.PaymentMode1).ToList();
                paymentlist = (from pay in dbcontext.BankPaymentModes
                               where pay.BankCode == userId && pay.IsActive == true
                               select pay.ModeValue.ToUpper()).ToList();

                return paymentlist;
            }
        }
        public List<Bank_UserMasterVM> GetBankUserList()
        {
            List<Bank_UserMasterVM> UserList = new List<Bank_UserMasterVM>();
            using (var dbcontext = new NoidaFMSEntities())
            {
                UserList = (from bank in dbcontext.Bank_UserMaster
                            where bank.Is_Active == true
                            select new Bank_UserMasterVM
                            {
                                UserName = bank.UserName,
                                Password = bank.Password,
                                UserRole = _Role,
                                UserId = bank.UserId,
                                Bank_BranchCode = bank.Bank_BranchCode,
                                BankId = bank.BankId,
                                BranchId = bank.BranchId,
                                BankName = bank.BankName,
                                Is_Active = bank.Is_Active
                            }).ToList();

                return UserList;
            }
        }

        public ActionResponseVM ValidatePaymentMode(int? PaymentMode, string challanNo)
        {
            var _response = new ActionResponseVM();
            using (var dbcontext = new NoidaFMSEntities())
            {
                var challan = dbcontext.ChallanMasters.Where(c => c.Challan_Id == challanNo && c.Is_Active == true).FirstOrDefault();
                if (challan != null)
                {
                    var PaymentType = (challan.PaymentMode == FMSConstant.CHALLAN_RTGS_NEFT_IMPS || challan.PaymentMode == FMSConstant.CHALLAN_RTGS_NEFT) ? 1 : (challan.PaymentMode == FMSConstant.CHALLAN_DD_CASH_FT ? 2 : (challan.PaymentMode == FMSConstant.CHALLAN_ONLINE ? 3 : 0));
                    if (PaymentType == PaymentMode)
                    {
                        _response.Status = FMSConstant.STATUS_ACTIVE;
                        _response.Message = "Success";
                    }
                    else
                    {
                        _response.Status = FMSConstant.STATUS_INACTIVE;
                        _response.Message = "Payment Mode: " + ValidationMessages.API_InvalidPaymentType;
                    }
                }
                return _response;
            }
        }

        public ChallanViewModel CreateChallan(ChallanViewModel model)
        {
            var _ChallanTypeList = new List<int?>() { 1, 2, 6, 7 };
            
            using (var dbcontext = new NoidaFMSEntities())
            {
                if (_ChallanTypeList.Contains(model.ChallanTypeId))
                {
                    if(model.Rid != null)
                    {
                        var _Property = dbcontext.VUPropertyAllotmentSummaries.FirstOrDefault(x => x.RegistrationId == model.Rid);
                        if (_Property != null)
                        {
                            model.Rid = model.Rid != null ? model.Rid : _Property.RegistrationId;
                            model.Sector_Id = model.Sector_Id != null ? model.Sector_Id : _Property.SectorId;
                            model.Sector = model.Sector != null ? model.Sector : _Property.SectorName;
                            model.Block_Id = model.Block_Id != null ? model.Block_Id : _Property.BlockId;
                            model.Block = model.Block != null ? model.Block : _Property.BlockName;
                            model.Plot_No = model.Plot_No != null ? model.Plot_No : _Property.PropertyNo;
                        }
                    }
                }

                if (model.Sector_Id == null)
                {
                    var _sectorName = string.IsNullOrEmpty(model.Sector) ? "NA" : model.Sector;
                    var _Sector = dbcontext.SectorMasters.FirstOrDefault(x => x.SectorName == _sectorName);
                    if (_Sector != null)
                    {
                        model.Sector_Id = _Sector.SectorId;
                    }
                }

                if (model.Block_Id == null)
                {
                    var _blockName = string.IsNullOrEmpty(model.Block) ? "NA" : model.Block;
                    //var _Block = dbcontext.Blocks.FirstOrDefault(x => x.BlockName == _blockName);
                    var _Block = dbcontext.BlockMasters.FirstOrDefault(x => x.BlockName == _blockName);
                    if (_Block != null)
                    {
                        model.Block_Id = _Block.BlockId;
                    }
                }

                var _appuser = dbcontext.Bank_UserMaster.FirstOrDefault(x => x.UserName.ToUpper() == model.AppUser.ToUpper());
                var exChallan = dbcontext.ChallanMasters.Where(c => c.ChallanTypeId == 6 & c.FormNumber == model.FormNumber).FirstOrDefault();
                if (exChallan == null)
                {
                    var _Division = dbcontext.DivisionMasters.Where(d => d.DivisionId == model.CategoryTypeId && d.IsActive == true).FirstOrDefault();
                    var _Department = dbcontext.DepartmentMasters.Where(d => d.DepartmentId == model.Department_Id && d.IsActive == true).FirstOrDefault();
                    var _Branch = dbcontext.BranchMasters.Where(m => m.Bank_BranchCode == model.BankBranchCode && m.IsActive == true).FirstOrDefault();
                    if (_Branch != null)
                    {
                        model.Bank_Id = _Branch.bankId;
                        model.BankName = _Branch.BankMaster.bankName;
                        model.Branch_Id = _Branch.branchId;
                        model.BranchName = _Branch.branchName;
                        //model.BankBranchCode = _Branch.Bank_BranchCode;
                        model.OfflineChallanText = _Branch.OfflineChallanText;
                        model.OnlineChallanText = _Branch.OnlineChallanText;
                        model.Prefix = _Branch.Prefix;
                        model.FixedAccountNumber = _Branch.FixedAccountNumber;
                        model.IFSCCode = _Branch.IFSCcode;
                        model.BankAccountNumber = _Branch.accountNumber;
                    }
                    if (_Department != null)
                    {
                        model.DepartmentName = _Department.DepartmentName;
                    }

                    if (_Division != null)
                    {
                        model.DivisionId = _Division.DivisionId;
                        model.Division = _Division.DivisionName;
                        model.CategoryName = _Division.DivisionName;
                    }
                    else
                    {
                        _Division = dbcontext.DivisionMasters.FirstOrDefault(x => x.DepartmentId == model.Department_Id);
                        if (_Division != null)
                        {
                            model.DivisionId = _Division.DivisionId;
                            model.Division = _Division.DivisionName;
                        }
                    }

                    List<int?> _PropertyTypeList = new List<int?>() { 1, 2, 3, 4, 5, 6, 7 };
                    if (_PropertyTypeList.Contains(model.Department_Id))
                    {
                        model.PropertyTypeId = model.Department_Id;
                        model.PropertyType = model.DepartmentName;
                    }
                    else
                    {
                        model.PropertyTypeId = model.Department_Id;
                        model.PropertyType = "OTHER";
                    }

                    if(model.DueDate == null)
                    {
                        model.DueDate = DateTime.Now.AddDays(15);
                    }

                    model.PaymentMode = model.PaymentModeId == 1 ? FMSConstant.CHALLAN_RTGS_NEFT_IMPS : (model.PaymentModeId == 2 ? FMSConstant.CHALLAN_DD_CASH_FT : (model.PaymentModeId == 3 ? FMSConstant.CHALLAN_ONLINE : string.Empty));

                    if (model.TransactionHeadList != null)
                    {
                        ChallanMaster challanMaster = new ChallanMaster();
                        challanMaster.Allottee = model.Allottee;
                        challanMaster.Department_Id = model.Department_Id;
                        challanMaster.Address = model.Address;
                        challanMaster.Mobile_No = model.Mobile_No;
                        challanMaster.Email = model.Email;
                        challanMaster.Bank_Id = model.Bank_Id;
                        challanMaster.Branch_Id = model.Branch_Id;
                        challanMaster.IFSCCode = model.IFSCCode;
                        challanMaster.ChallanTypeId = model.ChallanTypeId;
                        challanMaster.Created_By = (_appuser != null && _appuser.UserRefId != null) ? _appuser.UserRefId : 0;
                        challanMaster.Created_Date = DateTime.Now;
                        challanMaster.Generate_Date = DateTime.Now;
                        challanMaster.Is_Active = true;
                        challanMaster.Is_Verified = false;
                        challanMaster.PAN = model.PAN;
                        challanMaster.GST_No = model.GST_No;
                        challanMaster.PaymentMode = model.PaymentMode.ToUpperInvariant();
                        challanMaster.BankAccountNumber = model.BankAccountNumber;
                        challanMaster.TotalAmount = model.TotalAmount;
                        challanMaster.FormNumber = model.FormNumber;

                        //optional
                        challanMaster.Sector_Id = model.Sector_Id;
                        challanMaster.Block_Id = model.Block_Id;
                        challanMaster.Plot_No = model.Plot_No;
                        challanMaster.Rid = model.Rid;
                        challanMaster.Sector_Name = model.Sector;
                        challanMaster.Block_Name = model.Block;
                        challanMaster.CategoryTypeId = model.CategoryTypeId;
                        challanMaster.CreatedUser = model.AppUser;
                        challanMaster.FinancialYear = dbcontext.FinancialYears.FirstOrDefault(x => x.IsCurrentFinancialYear == true).FYYearCode;
                        challanMaster.StartDate = model.StartDate;
                        challanMaster.EndDate = model.EndDate;
                        challanMaster.DueDate = model.DueDate;
                        challanMaster.PropertyTypeId = model.PropertyTypeId;

                        dbcontext.ChallanMasters.Add(challanMaster);

                        List<ChallanTran> _TransactionList = new List<ChallanTran>();
                        foreach (var data in model.TransactionHeadList)
                        {
                            data.ReceiptHead = dbcontext.ReceiptHeadMsts.Where(r => r.ReceiptId == data.ReceiptHeadId && r.IsActive == true).FirstOrDefault().ReceiptHead;
                            data.ReceiptSubHead = dbcontext.ReceiptSubHeadMsts.Where(r => r.ReceiptSubHeadId == data.ReceiptSubHeadId && r.IsActive == true).FirstOrDefault().ReceiptSubHead;

                            var _transaction = new ChallanTran
                            {
                                Rid = model.Rid,
                                Challan_Master_Id = challanMaster.Id,
                                Head_Id = data.ReceiptHeadId,
                                Subhead_Id = data.ReceiptSubHeadId,
                                Amount = data.HeadAmount,
                                EmployeeCode = data.EmployeeCode,
                                EmployeeName = data.EmployeeName,
                                ReferenceId = data.ReferenceId,
                                Is_Active = true,
                                Created_Date = DateTime.Now
                            };

                            _TransactionList.Add(_transaction);
                        }

                        dbcontext.ChallanTrans.AddRange(_TransactionList);
                        dbcontext.SaveChanges();

                        var _CHALLAN_TYPE = model.ChallanTypeId == 1 ? "PROPERTY" : (model.ChallanTypeId == 2 ? "JAL" : (model.ChallanTypeId == 3 ? "GENERAL ADMIN" : (model.ChallanTypeId == 4 ? "SALARY AND BILL" : "OTHER")));
                        var _AmountInWords = Utility.ConvertNumberIntoWords((Int64)model.TotalAmount);
                        var _Extension = new ChallanExtension
                        {
                            ChallanId = challanMaster.Id,
                            DivisionId = model.DivisionId,
                            VendingZoneId = model.VendingZoneId,
                            EventId = model.EventId,
                            SchemeId = model.SchemeId,
                            PaymentDueDate = model.DueDate,
                            PropertyType = model.PropertyType,
                            Description = "API GENERATED CHALLAN",
                            UDF01 = _CHALLAN_TYPE, //model.UDF01,
                            UDF02 = model.Allottee, //model.UDF02,
                            UDF03 = model.Division, //model.UDF03,
                            UDF04 = model.PropertyType, //model.UDF04,
                            UDF05 = model.UDF05,
                            UDF06 = model.UDF06,
                            UDF07 = model.UDF07,
                            UDF08 = model.UDF08,
                            UDF09 = model.UDF09,
                            UDF10 = _AmountInWords //model.UDF10
                        };

                        dbcontext.ChallanExtensions.Add(_Extension);

                        if (model.PaymentMode.ToUpperInvariant() == FMSConstant.CHALLAN_RTGS_NEFT.ToUpperInvariant())
                        {
                            challanMaster.Account_Number = !string.IsNullOrEmpty(_Branch.Prefix) ? _Branch.Prefix + challanMaster.Id : _Branch.accountNumber;
                            model.Account_Number = challanMaster.Account_Number;
                        }
                        else if (model.PaymentMode.ToLowerInvariant() == FMSConstant.CHALLAN_DD_CASH_FT.ToUpperInvariant())
                        {
                            if (model.Bank_Id == 15)
                            {
                                challanMaster.Account_Number = !string.IsNullOrEmpty(_Branch.FixedAccountNumber) ? _Branch.FixedAccountNumber + challanMaster.Id : (!string.IsNullOrEmpty(_Branch.Prefix) ? _Branch.Prefix + challanMaster.Id : _Branch.accountNumber);
                            }
                            else
                            {
                                challanMaster.Account_Number = !string.IsNullOrEmpty(_Branch.FixedAccountNumber) ? _Branch.FixedAccountNumber : (!string.IsNullOrEmpty(_Branch.Prefix) ? _Branch.Prefix + challanMaster.Id : _Branch.accountNumber);
                            }
                            model.Account_Number = challanMaster.Account_Number;
                        }
                        else
                        {
                            challanMaster.Account_Number = _Branch.accountNumber;
                        }

                        //HTM Challan format
                        var challanId = challanMaster.Id;
                        model.Id = challanMaster.Id;
                        model.Challan_Id = challanMaster.Id.ToString();

                        string challanTemplate = string.Empty;
                        string bankCopy = string.Empty;
                        string adminCopy = string.Empty;
                        string allotteeCopy = string.Empty;
                        string financeCopy = string.Empty;

                        string challanDetail = string.Empty;
                        string applicantDetail = string.Empty;
                        string footer = string.Empty;

                        if (model.ChallanTypeId == 1 || model.ChallanTypeId == 6 || model.ChallanTypeId == 7)
                        {
                            challanDetail = ApiChallanExtension.GetPropertyChargesTemplate(model);
                            applicantDetail = ApiChallanExtension.GetPropertyApplicantTemplate(model);
                            footer = ApiChallanExtension.GetChallanFooterTemplate(model);
                        }
                        else if (model.ChallanTypeId == 2)
                        {
                            challanDetail = ApiChallanExtension.GetJalChargesTemplate(model);
                            applicantDetail = ApiChallanExtension.GetJalApplicantTemplate(model);
                            footer = ApiChallanExtension.GetChallanFooterTemplate(model);
                        }
                        else if (model.ChallanTypeId == 3)
                        {
                            challanDetail = ApiChallanExtension.GetGeneralAdminChargesTemplate(model);
                            applicantDetail = ApiChallanExtension.GetGeneralAdminApplicantTemplate(model);
                            footer = ApiChallanExtension.GetChallanFooterTemplate(model);
                        }
                        else if (model.ChallanTypeId == 4)
                        {
                            challanDetail = ApiChallanExtension.GetEmployeeChargesTemplate(model);
                            footer = ApiChallanExtension.GetEmployeeFooterTemplate(model);
                        }
                        else
                        {
                            challanDetail = ApiChallanExtension.GetOtherChargesTemplate(model);
                            applicantDetail = ApiChallanExtension.GetOtherApplicantTemplate(model);
                            footer = ApiChallanExtension.GetChallanFooterTemplate(model);
                        }

                        string content = string.Empty;

                        if (model.PaymentMode.ToUpper() == "ONLINE")
                        {
                            content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> "
                                + challanDetail + "</td><td style='width:50%;'>"
                                + applicantDetail + " </td></tr></table>";
                            challanTemplate = ApiChallanExtension.GetOnlineChallanHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                        }
                        else
                        {
                            //content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                            if (model.ChallanTypeId == 1 || model.ChallanTypeId == 6 || model.ChallanTypeId == 7)
                            {
                                content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                                bankCopy = ApiChallanExtension.GetPropertyHeaderTemplate(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                                allotteeCopy = ApiChallanExtension.GetPropertyHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                                adminCopy = ApiChallanExtension.GetPropertyHeaderTemplate(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                                financeCopy = ApiChallanExtension.GetPropertyHeaderTemplate(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                            }
                            if (model.ChallanTypeId == 2)
                            {
                                content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                                bankCopy = ApiChallanExtension.GetJalHeaderTemplate(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                                allotteeCopy = ApiChallanExtension.GetJalHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                                adminCopy = ApiChallanExtension.GetJalHeaderTemplate(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                                financeCopy = ApiChallanExtension.GetJalHeaderTemplate(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                            }
                            if (model.ChallanTypeId == 3)
                            {
                                content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                                bankCopy = ApiChallanExtension.GetGeneralAdminHeaderTemplate(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                                allotteeCopy = ApiChallanExtension.GetGeneralAdminHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                                adminCopy = ApiChallanExtension.GetGeneralAdminHeaderTemplate(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                                financeCopy = ApiChallanExtension.GetGeneralAdminHeaderTemplate(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                            }
                            if (model.ChallanTypeId == 4)
                            {
                                content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:100%;'> " + challanDetail + "</td></tr></table>";
                                bankCopy = ApiChallanExtension.GetEmployeeHeaderTemplate(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                                allotteeCopy = ApiChallanExtension.GetEmployeeHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                                adminCopy = ApiChallanExtension.GetEmployeeHeaderTemplate(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                                financeCopy = ApiChallanExtension.GetEmployeeHeaderTemplate(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                            }
                            if (model.ChallanTypeId == 5)
                            {
                                content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                                bankCopy = ApiChallanExtension.GetOtherHeaderTemplate(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                                allotteeCopy = ApiChallanExtension.GetOtherHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                                adminCopy = ApiChallanExtension.GetOtherHeaderTemplate(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                                financeCopy = ApiChallanExtension.GetOtherHeaderTemplate(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                            }
                            challanTemplate = bankCopy + allotteeCopy + adminCopy + financeCopy;
                        }

                        challanMaster.Content = challanTemplate;

                        challanMaster.Content = challanTemplate;

                        var originalChallan = new OriginalChallan
                        {
                            ChallanId = model.Challan_Id,
                            PrintContent = challanTemplate,
                            CreatedDate = DateTime.Now
                        };

                        dbcontext.OriginalChallans.Add(originalChallan);
                        dbcontext.SaveChanges();
                        model.HtmlContent = challanTemplate;
                        model.ReturnTypeId = ReturnType.Success;
                        return model;
                    }
                    else
                    {
                        model.ReturnTypeId = ReturnType.Failed;
                        return model;
                    }
                }
                else
                {
                    model.ReturnTypeId = ReturnType.Exist;
                    model.Message = "Challan Already Exist";
                    return model;
                }

            }
        }

        //private string GetOnlineChallanHeaderTemplate(ChallanMasterVM model, string HeaderName)
        //{
        //    string today = model.DisplayType == "View" ? ((DateTime)model.Created_Date).ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture) : DateTime.Now.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture);

        //    var rid_lbl = model.ChallanTypeId == 2 ? "Consumer No:" : "Registration Id:";
        //    var rid_val = model.Rid.ToString();
        //    string content = "<div id='authorityChallan' style='page-break-before:auto;overflow:always'>" +
        //        "<Table style='width:100%;'>" +
        //            "<tr><td style='width:25%;'><b><span class='lbl-bankname'>" + "NET BANKING" + "</span></b></td><td colspan='2'><center>Date:<b>" + today.ToUpperInvariant() + "</b></center></td><td style='text-align:right;width:25%;'><b><span class='lbl-paymentmode'>" + "ONLINE" + "</span></b></td></tr>" +
        //            "<tr><td colspan='4'><center><h4 class='h4-noida'><b>NEW OKHLA INDUSTRIAL DEVELOPMENT AUTHORITY</b></h4></center></td></tr>" +
        //            "<tr><td colspan='4'><center><h4 style='padding-top:0px;'><b>GST No.: " + NoidaAuthority.NoidaAuthorityGSTNo + "</b></h4></center></td></tr>" +
        //            "<tr><td colspan='2'>" + rid_lbl + "<b>" + rid_val + "</b></td><td colspan='2' style='text-align:right;'>Challan No.:<b>" + model.Challan_Id + "</b></td></tr>" +
        //            "<tr><td colspan='2'>Account No.: <b>" + "Online" + "</b></td><td colspan='2'  style='text-align:right;'>Property Type: <b>" + model.DepartmentName.ToUpperInvariant() + "</b></td></tr>" +
        //           "<tr><td colspan='2'></td><td colspan='2'  style='text-align:right;'>Application No: <b>" + model.FormNumber + "</b></td></tr>" +
        //        "</table>";
        //    return content;
        //}
        //private string GetChallanFooterTemplate(ChallanMasterVM model)
        //{
        //    string content = "<Table>" +
        //            "<tr style='padding-top:15px;'><td colspan='3'><p>Please find enclosed herewith Draft/Pay order No./Cash________________  Dated________________ for Rs._______________Drawn On" +
        //                "________________  against above mentioned account head the payment of property Allotted / Lease / Sublease /Rent or any charges to me by NOIDA Authority." +
        //                "</p></td></tr>" +
        //            "<tr><td colspan='3' style='height:6px;'></td></tr>" +
        //            "<tr><td><b>Authorised Signatory</b></td><td></td><td style='text-align:right;'><b>Depositor Signature</b></td></tr>" +

        //            "<tr><td colspan='3'>" +
        //                "<table style='width:100%;border:1px solid;'>" +
        //                    "<tr><td colspan=9 ><center style='border-bottom:1px solid black;'><b> Details of Notes </b></center></td></tr>" +
        //                    "<tr class='tr-notetype' style='border-bottom:1px solid black;padding-bottom:2px'><td style='border-right:1px solid black;'><center>2000*</center></td><td style='border-right:1px solid black;'><center>500*</center></td><td style='border-right:1px solid black;'><center>200*</center></td><td style='border-right:1px solid black;'><center>100*</center></td><td style='border-right:1px solid black;'><center>50*</center></td><td  style='border-right:1px solid black;'><center>20*</center></td><td style='border-right:1px solid black;'><center>10*</center></td><td style='border-right:1px solid black;'><center>5*</center></td><td>Total</td></tr>" +
        //                    "<tr style='padding-top:2px;padding-bottom:2px'><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td>&nbsp;</td></tr>" +
        //                "</table>" +
        //             "</td></tr>" +
        //            "<tr><td colspan='3'>" +
        //                "<p style='font-size:11px;'><b>Note: </b></p>" +
        //                "<p style='font-size:11px;'>(1)Payment alone will not accrue any right to allottee.</p>" +
        //                "<p style='font-size:11px;'>(2)Notwithstanding any request of the allotee the payment, made by the allotee shall be first adjusted towards the interest due, if any, and the balance shall be adjusted towards the annual leaserent and the installment respectively.</p>" +
        //                "<p style='font-size:11px;'>(3)<b>Allottee will pay GST by Reverse Charge Mechanism against Property. Authority's GST No: 09AAALN0120A1ZV</b></p>" +
        //                "<p style='font-size:11px;'>(4)<b>Make the payment within validity days else the authority will not entertain later.</b></p>" +
        //                "<p style='font-size:11px;'>(5)<b>Currently Authority is not accepting Payment through IMPS/UPI. Allottee are requested to use the same payment methods printed in their challan.</b></p>" +
        //             "</td></tr>" +
        //             "<hr style='display:block; margin-left:auto;margin-right:auto;margin-top:0;margin-bottom:0;border-style=inset;border-width;1px;'>" +
        //        "</Table></div>";
        //    return content;
        //}
        //private string GetApplicantTable(ChallanMasterVM model)
        //{
        //    string content = string.Empty;
        //    string gst = model.GST_No;
        //    string pan = model.PAN;
        //    content = "<Table class='tbl-aplicant' style='width:100%;'>";
        //    content = content + "<tr style=''><td class='td-apl'  colspan='2'>Property: <b> Sector-" + model.Sector + ", Block-" + model.Block + ", Plot/Flat No-" + model.Plot_No + " </b></td></tr>";
        //    content = content + "<tr style=''><td class='td-apl'  colspan='2'>Applicant: <b>" + model.Allottee + "</b></td></tr>";
        //    content = content + "<tr style=''><td class='td-apl'  colspan='2'>Mobile No: <b>" + model.Mobile_No + "</b></td></tr>";
        //    content = content + "<tr style=''><td class='td-apl'  colspan='2'>E-mail: <b>" + model.Email + "</b></td></tr>";
        //    content = content + "<tr style=''><td class='td-apl'  colspan='2'>PAN No.:<b>" + model.PAN + "</b> </td></tr>";
        //    content = content + "<tr style=''><td class='td-apl'  colspan='2'>GST No.:<b>" + model.GST_No + "</b> </td></tr>";
        //    content = content + "<tr style=''><td class='td-apl'  colspan='2'>Address: <b>" + model.Address + "</b></td></tr>";
        //    content = content + "</Table>";
        //    return content;
        //}
        //private string GetApplicantTableForJAL(ChallanMasterVM model)
        //{
        //    string content = string.Empty;
        //    string gst = model.GST_No;
        //    string pan = model.PAN;
        //    content = "<Table class='tbl-aplicant' style='width:100%;'>";
        //    content = content + "<tr style=''><td class='td-apl'  colspan='2'>Location: <b> Sector-" + model.Sector + ", Block-" + model.Block + ", Plot/Flat No-" + model.Plot_No + " </b></td></tr>";
        //    content = content + "<tr style=''><td class='td-apl'  colspan='2'>Applicant: <b>" + model.Allottee + "</b></td></tr>";
        //    content = content + "<tr style=''><td class='td-apl'  colspan='2'>Mobile No: <b>" + model.Mobile_No + "</b></td></tr>";
        //    content = content + "<tr style=''><td class='td-apl'  colspan='2'>E-mail: <b>" + model.Email + "</b></td></tr>";
        //    content = content + "<tr style=''><td class='td-apl'  colspan='2'>Address: <b>" + model.Address + "</b></td></tr>";
        //    content = content + "<tr style=''><td class='td-apl'  colspan='2'>PAN No.:<b>" + model.PAN + "</b> </td></tr>";
        //    content = content + "<tr style=''><td class='td-apl'  colspan='2'>GST No.:<b>" + model.GST_No + "</b> </td></tr>";
        //    content = content + "<tr style=''><td class='td-apl'  colspan='2'>Connection:<b>" + model.ConnectionType + "</b> </td></tr>";
        //    content = content + "<tr style=''><td class='td-apl'  colspan='2'>Consumer type:<b>" + model.CustomerType + "</b> </td></tr>";
        //    content = content + "<tr style=''><td class='td-apl'  colspan='2'>Dues Date: <b>" + model.DueDate.Value.ToString("dd-MMM-yyyy") + "</b></td></tr>";
        //    content = content + "<tr style=''><td class='td-apl'  colspan='2'>Bill Period: <b>" + model.BillPeriod + "</b></td></tr>";
        //    content = content + "</Table>";
        //    return content;
        //}
        //private string GetChallanChargesTable(ChallanMasterVM model)
        //{
        //    string content = string.Empty;
        //    int count = 1;
        //    decimal? total = 0;
        //    content = "<Table style='width:100%;'><tr style=''><td class='tr-no'>S.No</td><td class='td-head'>Account Head</td><td class='td-amount' style='text-align:right;'>Amount</td>";
        //    foreach (var data in model.challanTransVM)
        //    {
        //        content = content + "<tr  style=''><td class='i-no'>" + count + "</td><td class='td-head'>" + data.ReceiptSubHeadName + "</td><td class='td-amount' style='text-align:right;'>" + data.Amount.Value.ToString("#,##") + "</td></tr>";
        //        //content = content + "<tr  style=''><td class='i-no'>" + count + "</td><td class='td-head'>" + data.ReceiptSubHead + "</td><td class='td-amount' style='text-align:right;'>" + string.Format("{0:#,0.00}", data.HeadAmount) + "</td></tr>";
        //        count++;
        //        //total = total + data.Amount;
        //        if (data.Subhead_Id == 622 || data.Subhead_Id == 633 || data.Subhead_Id == 635)
        //        {
        //            total = total - data.Amount;
        //        }
        //        else
        //        {
        //            total = total + data.Amount;
        //        }
        //    }
        //    content = content + "<tr  style=''><td class='i-no'></td><td class='td-head' style='text-align:right;'><b>Total: </b></td><td class='td-amount td-total-amount' style='text-align:right;'>" + total.Value.ToString("#,##", CultureInfo.InvariantCulture) + "</td></tr>";
        //    content = content + "<tr  style=''><td class='i-no' colspan='3'style=''><b>In Words:" + Utility.ConvertNumberIntoWords((long)total) + " Rupees Only.</b></td></tr>";
        //    //var test = string.Format("{0:#,0.00}", total);
        //    //content = content + "<tr  style=''><td class='i-no'></td><td class='td-head' style='text-align:right;'>Total: </td><td class='td-amount td-total-amount' style='text-align:right;'>" + string.Format("{0:#,0.00}", total) + "</td></tr>";
        //    content = content + "</Table>";
        //    return content;
        //}
        //private string GetChallanHeaderTemplate(ChallanMasterVM model, string HeaderName)
        //{
        //    string today = model.DisplayType == "View" ? ((DateTime)model.Created_Date).ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture) : DateTime.Now.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture);
        //    var rid_lbl = model.ChallanTypeId == 2 ? "Consumer No:" : (model.ChallanTypeId == 3 ? "Allocation Id:" : "Registration Id:");
        //    var rid_val = model.Rid.ToString();
        //    //var bankwiseDDText = model.Bank_Id == 15 && model.PaymentMode== PaymentModeChallan.DD_Cash ? " ( "+PaymentModeChallan.ICICI_DD + " )" : (model.Bank_Id == 42 && model.PaymentMode == PaymentModeChallan.DD_Cash ? " ( "+ PaymentModeChallan.Indus_DD + " )" : string.Empty);
        //    var bankwiseDDText = model.PaymentMode == PaymentModeChallan.DD_Cash && model.OfflineChallanText != null ? " ( " + model.OfflineChallanText + " )" : (model.OnlineChallanText != null && (model.PaymentMode == PaymentModeChallan.RTGS_NEFT || model.PaymentMode == PaymentModeChallan.RTGS) ? " ( " + model.OnlineChallanText + " )" : string.Empty);
        //    string content = "<div id='authorityChallan' style='page-break-before:always;overflow:auto'>" +
        //        "<Table style='width:100%;'>" +
        //            "<tr><td colspan='4'><center><h4 style='padding-top:0px;'><b>" + model.PaymentMode.ToUpperInvariant() + bankwiseDDText + "</b></h4></center></td></tr>" +
        //            "<tr><td class='lbl-bankname' style='width:25%;'><b>" + model.BankName.ToUpperInvariant() + "</b></td><td colspan='2'><center><b>" + today.ToUpperInvariant() + " (VALIDITY 30 DAYS)</b></center></td><td class='lbl-headername' style='text-align:right;width:25%;'><b>" + HeaderName.ToUpperInvariant() + "</b></td></tr>" +
        //            "<tr><td colspan='4'><center><h4 class='h4-noida'><b>NEW OKHLA INDUSTRIAL DEVELOPMENT AUTHORITY</b></h4></center></td></tr>" +
        //            "<tr><td colspan='4'><center><h4 style='padding-top:0px;'><b>GST No.: " + NoidaAuthority.NoidaAuthorityGSTNo + "</b></h4></center></td></tr>" +
        //            "<tr><td colspan='2'>" + rid_lbl + "<b>" + rid_val + "</b></td><td colspan='2' style='text-align:right;'>Challan No.:<b>" + model.Challan_Id + "</b></td></tr>" +
        //            "<tr><td colspan='2'>Account No.: <b>" + model.Account_Number + "</b></td><td colspan='2'  style='text-align:right;'>Department: <b>" + model.DepartmentName.ToUpperInvariant() + "</b></td></tr>" +
        //            "<tr><td colspan='2'>IFSC Code: <b>" + model.IFSCCode + "</b></td><td colspan='2'  style='text-align:right;'>Application No: <b>" + model.FormNumber + "</b></td></tr>" +
        //         "</Table>";
        //    return content;
        //}
        //private string GetChallanHeaderTemplateForOther(ChallanMasterVM model, string HeaderName)
        //{
        //    string today = model.DisplayType == "View" ? ((DateTime)model.Created_Date).ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture) : DateTime.Now.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture);
        //    var bankwiseDDText = model.PaymentMode == PaymentModeChallan.DD_Cash && model.OfflineChallanText != null ? " ( " + model.OfflineChallanText + " )" : (model.OnlineChallanText != null && (model.PaymentMode == PaymentModeChallan.RTGS_NEFT || model.PaymentMode == PaymentModeChallan.RTGS) ? " ( " + model.OnlineChallanText + " )" : string.Empty);
        //    string content = "<div id='authorityChallan' style='page-break-before:always;overflow:auto'>" +
        //        "<Table style='width:100%;'>" +
        //            "<tr><td colspan='4'><center><h4 style='padding-top:0px;'><b>" + model.PaymentMode.ToUpperInvariant() + bankwiseDDText + "</b></h4></center></td></tr>" +
        //            "<tr><td style='width:25%;'><b>" + model.BankName.ToUpperInvariant() + "</b></td><td colspan='2'><center><b>" + today.ToUpperInvariant() + " (VALIDITY 30 DAYS)</b></center></td><td style='text-align:right;width:25%;'><b>" + HeaderName.ToUpperInvariant() + "</b></td></tr>" +
        //            "<tr><td colspan='4'><center><h4 class='h4-noida'><b>NEW OKHLA INDUSTRIAL DEVELOPMENT AUTHORITY</b></h4></center></td></tr>" +
        //            "<tr><td colspan='4'><center><h4 style='padding-top:0px;'><b>GST No.: " + NoidaAuthority.NoidaAuthorityGSTNo + "</b></h4></center></td></tr>" +
        //            "<tr><td colspan='2'>Account No.: <b>" + model.Account_Number + "</b></td><td colspan='2' style='text-align:right;'>Challan No.:<b>" + model.Challan_Id + "</b></td></tr>" +
        //            "<tr><td colspan='2'>IFSC Code: <b>" + model.IFSCCode + "</b></td><td colspan='2'  style='text-align:right;'>Property Type: <b>" + model.DepartmentName.ToUpperInvariant() + "</b></td></tr>" +
        //    "<tr><td colspan='2'>Application No: " + model.FormNumber + "</td><td colspan='2'  style='text-align:right;'>Division: <b>" + model.CategoryName.ToUpperInvariant() + "</b></td></tr>" +
        //    "</Table>";
        //    return content;
        //}

        //private string GetChallanChargesTableForJAL(ChallanMasterVM model)
        //{
        //    string content = string.Empty;
        //    int count = 1;
        //    decimal? total = 0;
        //    content = "<Table style='width:100%;'><tr style=''><td class='tr-no'>S.No</td><td class='td-head'>Account Head</td><td class='td-amount' style='text-align:right;'>Amount</td>";
        //    foreach (var data in model.challanTransVM)
        //    {
        //        if (data.Subhead_Id == 621)
        //        {
        //            content = content + "<tr  style=''><td class='i-no'>" + count + "</td><td class='td-head'>" + data.ReceiptSubHeadName + " UPTO " + model.DueDate.Value.ToString("dd-MMM-yyyy") + "</td><td class='td-amount' style='text-align:right;'>" + data.Amount.Value.ToString("#,##") + "</td></tr>";
        //        }
        //        else
        //        {
        //            content = content + "<tr  style=''><td class='i-no'>" + count + "</td><td class='td-head'>" + data.ReceiptSubHeadName + "</td><td class='td-amount' style='text-align:right;'>" + data.Amount.Value.ToString("#,##") + "</td></tr>";
        //        }

        //        //content = content + "<tr  style=''><td class='i-no'>" + count + "</td><td class='td-head'>" + data.ReceiptSubHead + "</td><td class='td-amount' style='text-align:right;'>" + string.Format("{0:#,0.00}", data.HeadAmount) + "</td></tr>";
        //        count++;
        //        total = total + data.Amount;
        //        //if (data.Subhead_Id == 622 || data.Subhead_Id == 633 || data.Subhead_Id == 635)
        //        //{
        //        //    total = total - data.Amount;
        //        //}
        //        //else
        //        //{
        //        //    total = total + data.Amount;
        //        //}
        //    }
        //    content = content + "<tr  style=''><td class='i-no'></td><td class='td-head' style='text-align:right;'><b>Total: </b></td><td class='td-amount td-total-amount' style='text-align:right;'>" + total.Value.ToString("#,##", CultureInfo.InvariantCulture) + "</td></tr>";
        //    content = content + "<tr  style=''><td class='i-no' colspan='3'style=''><b>In Words:" + Utility.ConvertNumberIntoWords((long)total) + " Rupees Only.</b></td></tr>";
        //    //var test = string.Format("{0:#,0.00}", total);
        //    //content = content + "<tr  style=''><td class='i-no'></td><td class='td-head' style='text-align:right;'>Total: </td><td class='td-amount td-total-amount' style='text-align:right;'>" + string.Format("{0:#,0.00}", total) + "</td></tr>";
        //    content = content + "</Table>";
        //    return content;
        //}
        //private string GetChallanHeaderTemplateForJAL(ChallanMasterVM model, string HeaderName)
        //{
        //    string today = model.DisplayType == "View" ? ((DateTime)model.Created_Date).ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture) : DateTime.Now.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture);
        //    var rid_lbl = "Registration Id:";
        //    //var rid_lbl = model.ChallanTypeId == 3 ? "Allocation Id:" : "Registration Id:";
        //    var rid_val = model.Rid.ToString();
        //    //var bankwiseDDText = model.Bank_Id == 15 && model.PaymentMode== PaymentModeChallan.DD_Cash ? " ( "+PaymentModeChallan.ICICI_DD + " )" : (model.Bank_Id == 42 && model.PaymentMode == PaymentModeChallan.DD_Cash ? " ( "+ PaymentModeChallan.Indus_DD + " )" : string.Empty);
        //    var bankwiseDDText = model.PaymentMode == PaymentModeChallan.DD_Cash && model.OfflineChallanText != null ? " ( " + model.OfflineChallanText + " )" : (model.OnlineChallanText != null && (model.PaymentMode == PaymentModeChallan.RTGS_NEFT || model.PaymentMode == PaymentModeChallan.RTGS) ? " ( " + model.OnlineChallanText + " )" : string.Empty);
        //    string content = "<div id='authorityChallan' style='page-break-before:always;overflow:auto'>" +
        //        "<Table style='width:100%;'>" +
        //            "<tr><td colspan='4'><center><h4 style='padding-top:0px;'><b>Valid For: " + model.PaymentMode.ToUpperInvariant() + bankwiseDDText + "</b></h4></center></td></tr>" +
        //            "<tr><td class='lbl-bankname' style='width:25%;'><b>" + model.BankName.ToUpperInvariant() + "</b></td><td colspan='2'><center>Date:<b>" + today.ToUpperInvariant() + " (VALIDITY 30 DAYS)</b></center></td><td class='lbl-headername' style='text-align:right;width:25%;'><b>" + HeaderName.ToUpperInvariant() + "</b></td></tr>" +
        //            "<tr><td colspan='4'><center><h4 class='h4-noida'><b>NEW OKHLA INDUSTRIAL DEVELOPMENT AUTHORITY</b></h4></center></td></tr>" +
        //            "<tr><td colspan='4'><center><h4 style='padding-top:0px;'><b>GST No.: " + NoidaAuthority.NoidaAuthorityGSTNo + "</b></h4></center></td></tr>" +
        //            "<tr><td colspan='2'>" + rid_lbl + "<b>" + rid_val + "</b></td><td colspan='2' style='text-align:right;'>Challan No.:<b>" + model.Challan_Id + "</b></td></tr>" +
        //            "<tr><td colspan='2'>Account No.: <b>" + model.Account_Number + "</b></td><td colspan='2'  style='text-align:right;'>Property Type: <b>" + model.CategoryName.ToUpperInvariant() + "(" + model.ChallanType + ")" + "</b></td></tr>" +
        //    "<tr><td colspan='2'>IFSC Code: <b>" + model.IFSCCode + "</b></td><td colspan='2'  style='text-align:right;'>Consumer No.: <b>" + model.FormNumber + "</b></td></tr>" +
        //    "</Table>";
        //    return content;
        //}

        //private string GetChallanFooterTemplateForJAL(ChallanMasterVM model)
        //{
        //    string content = "<Table>" +
        //            "<tr style='padding-top:15px;'><td colspan='3'><p>Please find enclosed herewith Draft/Pay order No./Cash________________  Dated_________________ for Rs._________________Drawn On" +
        //                "_________________  against above mentioned account head the payment of property Allotted / Lease / Sublease /Rent or any charges to me by NOIDA Authority.</p></td></tr>" +
        //            "<tr><td colspan='3' style='height:6px;'></td></tr>" +
        //            "<tr><td><b>Authorised Signatory</b></td><td></td><td style='text-align:right;'><b>Depositor Signature</b></td></tr>" +

        //            "<tr><td colspan='3'>" +
        //                "<table style='width:100%;border:1px solid;'>" +
        //                    "<tr><td colspan=9 ><center style='border-bottom:1px solid black;'><b> Details of Notes </b></center></td></tr>" +
        //                    "<tr class='tr-notetype' style='border-bottom:1px solid black;padding-bottom:2px'><td style='border-right:1px solid black;'><center>2000*</center></td><td style='border-right:1px solid black;'><center>500*</center></td><td style='border-right:1px solid black;'><center>200*</center></td><td style='border-right:1px solid black;'><center>100*</center></td><td style='border-right:1px solid black;'><center>50*</center></td><td  style='border-right:1px solid black;'><center>20*</center></td><td style='border-right:1px solid black;'><center>10*</center></td><td style='border-right:1px solid black;'><center>5*</center></td><td>Total</td></tr>" +
        //                    "<tr style='padding-top:2px;padding-bottom:2px'><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td>&nbsp;</td></tr>" +
        //                 "</table>" +
        //             "</td></tr>" +
        //             "<tr><td colspan='3'>" +
        //                "<p style='font-size:11px;'><b>Note: </b></p>" +
        //                "<p style='font-size:11px;'>(1)Payment alone will not accrue any right to allottee.</p>" +
        //                "<p style='font-size:11px;'>(2)Notwithstanding any request of the allotee the payment, made by the allotee shall be first adjusted towards the interest due, if any, and the balance shall be adjusted towards the annual leaserent and the installment respectively.</p>" +
        //                "<p style='font-size:11px;'>(3)<b>Allottee will pay GST by Reverse Charge Mechanism against Property. Authority's GST No: 09AAALN0120A1ZV</b></p>" +
        //                "<p style='font-size:11px;'>(4)<b>Make the payment within validity days else the authority will not entertain later.</b></p>" +
        //                "<p style='font-size:11px;'>(5)<b>Currently Authority is not accepting Payment through IMPS/UPI. Allottee are requested to use the same payment methods printed in their challan</b></p>" +
        //                "<p style='font-size:11px;'>(6)<b>Errors and Omissions Excepted (E & O E).</b></p>" +
        //            //"<p style='font-size:11px;'>(7)<b>Consumers will get special discount on interest as 40% in January, 30% in February and 20% in March as per One Time Settlement Scheme by the Authority. </b></p>" +
        //            "</td></tr>" +
        //       "</Table>" +
        //       "<hr style='display:block; margin-left:auto;margin-right:auto;margin-top:0;margin-bottom:0;border-style=inset;border-width;1px;'></div>";

        //    return content;
        //}

        public ChallanViewModel GetChallanTemplate(string challanNo)
        {
            var challanModel = new ChallanViewModel();
            using (var dbcontext = new NoidaFMSEntities())
            {
                challanModel = (from mst in dbcontext.ChallanMasters
                                join dept in dbcontext.DepartmentMasters on mst.Department_Id equals dept.DepartmentId
                                join bank in dbcontext.BankMasters on mst.Bank_Id equals bank.bankId
                                let branch = dbcontext.BranchMasters.FirstOrDefault(x=>x.branchId == mst.Branch_Id)
                                let ext = dbcontext.ChallanExtensions.FirstOrDefault(c=>c.ChallanId == mst.Id)
                                where mst.Challan_Id == challanNo && mst.Is_Active == true
                                select new ChallanViewModel
                                {
                                    Challan_Id = mst.Challan_Id,
                                    Id = mst.Id,
                                    Rid = mst.Rid,
                                    Department_Id = mst.Department_Id,
                                    DepartmentName = dept.DepartmentName,
                                    Sector_Id = mst.Sector_Id,
                                    Block_Id = mst.Block_Id,
                                    Plot_No = mst.Plot_No,
                                    Allottee = mst.Allottee,
                                    Address = mst.Address,
                                    Mobile_No = mst.Mobile_No,
                                    Email = mst.Email,
                                    BankName = bank.bankName,
                                    BranchName = mst.BranchMaster.branchName,
                                    Bank_Id = mst.Bank_Id,
                                    Branch_Id = mst.Branch_Id,
                                    Account_Number = mst.Account_Number,
                                    IFSCCode = mst.IFSCCode,
                                    BankBranchCode = mst.BranchMaster.Bank_BranchCode,
                                    BankAccountNumber = mst.BankAccountNumber,
                                    ChallanTypeId = mst.ChallanTypeId,
                                    Created_Date = mst.Created_Date,
                                    Generate_Date = mst.Generate_Date,
                                    Created_By = mst.Created_By,
                                    PAN = mst.PAN,
                                    GST_No = mst.GST_No,
                                    Sector = mst.Sector_Name,
                                    Block = mst.Block_Name,
                                    ReceivedOrg = mst.ReceivedFromOrg,
                                    ReceivedBank = mst.ReceivedFrom,
                                    ChequeDate = mst.ChequeDate,
                                    ChequeNumber = mst.ChequeNumber,
                                    DepositedAmount = mst.TotalAmount,
                                    CategoryTypeId = mst.CategoryTypeId,
                                    CategoryName = mst.CategoryTypeId != null ? dbcontext.DivisionMasters.Where(w => w.DivisionId == mst.CategoryTypeId).FirstOrDefault().DivisionName : string.Empty,                                    
                                    DisplayType = "View",
                                    PaymentMode = mst.PaymentMode,
                                    TotalAmount = mst.TotalAmount,
                                    Is_Edited = mst.IsEditChallan,
                                    FormNumber = mst.FormNumber,
                                    OldChallanId = mst.OldChallanId,
                                    FinancialYear = mst.FinancialYear,
                                    StartDate = mst.StartDate,
                                    EndDate = mst.EndDate,
                                    DueDate = mst.DueDate,
                                    ChallanType = mst.ChallanTypeId == 1 ? "Property" : (mst.ChallanTypeId == 2 ? "Noida Jal" : (mst.ChallanTypeId == 3 ? "General Admin" : (mst.ChallanTypeId == 4 ? "Salary & Bill" : (mst.ChallanTypeId == 6 ? "Scheme" : (mst.ChallanTypeId == 7 ? "Building Cell" : "Others"))))),
                                    DivisionId = ext.DivisionId,
                                    VendingZoneId = ext.VendingZoneId,
                                    SchemeId = ext.SchemeId,
                                    EventId = ext.EventId,
                                    ControlId = ext.ControlNo,
                                    JalChallanId = ext.JalChallanId,
                                    ConsumerNumber = ext.ConsumerNo,
                                    ConnectionType = ext.Connection,
                                    BillPeriod = ext.BillPeriod,
                                    PipeSize = ext.PipeSize,
                                    PropertyType = ext.PropertyType,
                                    PayDueDate = ext.PaymentDueDate,
                                    Description = ext.Description
                                }).FirstOrDefault();
                if(challanModel.DivisionId == null)
                {
                    challanModel.Division = dbcontext.DivisionMasters.Where(w => w.DepartmentId == challanModel.Department_Id && w.IsActive==true).FirstOrDefault().DivisionName;
                }
                if (challanModel.Challan_Id.Length > 0)
                {
                    challanModel.TransactionHeadList = (from tran in dbcontext.ChallanTrans
                                                   join head in dbcontext.ReceiptHeadMsts on tran.Head_Id equals head.ReceiptId
                                                   join sub in dbcontext.ReceiptSubHeadMsts on tran.Subhead_Id equals sub.ReceiptSubHeadId
                                                   where tran.Challan_Master_Id.ToString() == challanModel.Challan_Id && tran.Is_Active == true
                                                   select new ChallanTransViewModel
                                                   {
                                                       ReceiptHead = head.ReceiptHead,
                                                       ReceiptHeadId = tran.Head_Id,
                                                       ReceiptSubHead = sub.ReceiptSubHead,
                                                       ReceiptSubHeadId = tran.Subhead_Id,
                                                       HeadAmount = tran.Amount,
                                                       RId = tran.Rid
                                                   }).ToList();
                    //HTML Challan format
                    string challanTemplate = string.Empty;
                    string bankCopy = string.Empty;
                    string adminCopy = string.Empty;
                    string allotteeCopy = string.Empty;
                    string financeCopy = string.Empty;
                    
                    string challanDetail = string.Empty;
                    string applicantDetail = string.Empty;
                    string footer = string.Empty;
                    
                    if (challanModel.ChallanTypeId == 1 || challanModel.ChallanTypeId == 6 || challanModel.ChallanTypeId == 7)
                    {
                        challanDetail = ApiChallanExtension.GetPropertyChargesTemplate(challanModel);
                        applicantDetail = ApiChallanExtension.GetPropertyApplicantTemplate(challanModel);
                        footer = ApiChallanExtension.GetChallanFooterTemplate(challanModel);
                    }
                    else if (challanModel.ChallanTypeId == 2)
                    {
                        challanDetail = ApiChallanExtension.GetJalChargesTemplate(challanModel);
                        applicantDetail = ApiChallanExtension.GetJalApplicantTemplate(challanModel);
                        footer = ApiChallanExtension.GetChallanFooterTemplate(challanModel);
                    }
                    else if (challanModel.ChallanTypeId == 3)
                    {
                        challanDetail = ApiChallanExtension.GetGeneralAdminChargesTemplate(challanModel);
                        applicantDetail = ApiChallanExtension.GetGeneralAdminApplicantTemplate(challanModel);
                        footer = ApiChallanExtension.GetChallanFooterTemplate(challanModel);
                    }
                    else if (challanModel.ChallanTypeId == 4)
                    {
                        challanDetail = ApiChallanExtension.GetEmployeeChargesTemplate(challanModel);
                        footer = ApiChallanExtension.GetEmployeeFooterTemplate(challanModel);
                    }
                    else
                    {
                        challanDetail = ApiChallanExtension.GetOtherChargesTemplate(challanModel);
                        applicantDetail = ApiChallanExtension.GetOtherApplicantTemplate(challanModel);
                        footer = ApiChallanExtension.GetChallanFooterTemplate(challanModel);
                    }

                    string content = string.Empty;

                    if (challanModel.PaymentMode.ToUpperInvariant() == "ONLINE")
                    {
                        content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> "
                            + challanDetail + "</td><td style='width:50%;'>"
                            + applicantDetail + " </td></tr></table>";
                        challanTemplate = ApiChallanExtension.GetOnlineChallanHeaderTemplate(challanModel, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                    }
                    else
                    {
                        //content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                        if (challanModel.ChallanTypeId == 1 || challanModel.ChallanTypeId == 6 || challanModel.ChallanTypeId == 7)
                        {
                            content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                            bankCopy = ApiChallanExtension.GetPropertyHeaderTemplate(challanModel, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                            allotteeCopy = ApiChallanExtension.GetPropertyHeaderTemplate(challanModel, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                            adminCopy = ApiChallanExtension.GetPropertyHeaderTemplate(challanModel, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                            financeCopy = ApiChallanExtension.GetPropertyHeaderTemplate(challanModel, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                        }
                        if (challanModel.ChallanTypeId == 2)
                        {
                            content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                            bankCopy = ApiChallanExtension.GetJalHeaderTemplate(challanModel, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                            allotteeCopy = ApiChallanExtension.GetJalHeaderTemplate(challanModel, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                            adminCopy = ApiChallanExtension.GetJalHeaderTemplate(challanModel, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                            financeCopy = ApiChallanExtension.GetJalHeaderTemplate(challanModel, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                        }
                        if (challanModel.ChallanTypeId == 3)
                        {
                            content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                            bankCopy = ApiChallanExtension.GetGeneralAdminHeaderTemplate(challanModel, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                            allotteeCopy = ApiChallanExtension.GetGeneralAdminHeaderTemplate(challanModel, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                            adminCopy = ApiChallanExtension.GetGeneralAdminHeaderTemplate(challanModel, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                            financeCopy = ApiChallanExtension.GetGeneralAdminHeaderTemplate(challanModel, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                        }
                        if (challanModel.ChallanTypeId == 4)
                        {
                            content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:100%;'> " + challanDetail + "</td></tr></table>";
                            bankCopy = ApiChallanExtension.GetEmployeeHeaderTemplate(challanModel, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                            allotteeCopy = ApiChallanExtension.GetEmployeeHeaderTemplate(challanModel, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                            adminCopy = ApiChallanExtension.GetEmployeeHeaderTemplate(challanModel, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                            financeCopy = ApiChallanExtension.GetEmployeeHeaderTemplate(challanModel, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                        }
                        if (challanModel.ChallanTypeId == 5)
                        {
                            content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                            bankCopy = ApiChallanExtension.GetOtherHeaderTemplate(challanModel, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                            allotteeCopy = ApiChallanExtension.GetOtherHeaderTemplate(challanModel, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                            adminCopy = ApiChallanExtension.GetOtherHeaderTemplate(challanModel, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                            financeCopy = ApiChallanExtension.GetOtherHeaderTemplate(challanModel, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                        }
                        challanTemplate = bankCopy + allotteeCopy + adminCopy + financeCopy;
                    }
                    
                    challanModel.HtmlContent = challanTemplate;
                }
                return challanModel;
            }
        }

        public ChallanViewModel CreateJalChallan(ChallanViewModel model)
        {
            using (var dbcontext = new NoidaFMSEntities())
            {
                var exChallan = dbcontext.ChallanMasters.Where(c => c.ChallanTypeId == 2 & c.OldChallanId == model.OldChallanId).FirstOrDefault();
                if (exChallan == null)
                {
                    var _appuser = dbcontext.Bank_UserMaster.FirstOrDefault(x => x.UserName.ToUpper() == model.AppUser.ToUpper());
                    var _FY = dbcontext.FinancialYears.FirstOrDefault(x => x.IsCurrentFinancialYear == true);
                    var _division = dbcontext.DivisionMasters.Where(d => d.DivisionId == model.CategoryTypeId).FirstOrDefault();
                    var _department = dbcontext.DepartmentMasters.Where(d => d.DepartmentId == model.Department_Id && d.IsActive == true).FirstOrDefault();
                    var _bankdetail = dbcontext.BranchMasters.Where(m => m.Bank_BranchCode == model.BankBranchCode && m.IsActive == true).FirstOrDefault();
                    if (_bankdetail != null)
                    {
                        model.Bank_Id = _bankdetail.BankMaster.bankId;
                        model.BankName = _bankdetail.BankMaster.bankName;
                        model.Branch_Id = _bankdetail.branchId;
                        model.BranchName = _bankdetail.branchName;
                        model.BankBranchCode = _bankdetail.Bank_BranchCode;
                        model.OfflineChallanText = _bankdetail.OfflineChallanText;
                        model.OnlineChallanText = _bankdetail.OnlineChallanText;
                        model.Prefix = _bankdetail.Prefix;
                        model.FixedAccountNumber = _bankdetail.FixedAccountNumber;
                        model.IFSCCode = _bankdetail.IFSCcode;
                        model.BankAccountNumber = _bankdetail.accountNumber;
                    }
                    if (_department != null)
                    {
                        model.DepartmentName = _department.DepartmentName;
                    }
                    if (_division != null)
                    {
                        model.CategoryName = _division.DivisionName;
                        model.Division = _division.DivisionName;
                    }

                    List<int?> _PropertyTypeList = new List<int?>() { 1, 2, 3, 4, 5, 6, 7 };
                    if (model.PropertyTypeId == null || model.PropertyTypeId == 0)
                    {
                        model.PropertyTypeId = model.Department_Id;
                        model.PropertyType = model.ChallanType;
                    }
                    else
                    {
                        model.PropertyTypeId = model.Department_Id;
                        model.PropertyType = string.IsNullOrEmpty(model.PropertyType) ? model.ChallanType : model.PropertyType;
                    }

                    if(model.DueDate == null)
                    {
                        model.DueDate = DateTime.Now.AddDays(15);
                    }
                    if(model.ControlNo == null)
                    {
                        model.ControlNo = 0;
                    }

                    model.PaymentMode = model.PaymentModeId == 1 ? FMSConstant.CHALLAN_RTGS_NEFT : (model.PaymentModeId == 2 ? FMSConstant.CHALLAN_DD_CASH_FT : (model.PaymentModeId == 3 ? FMSConstant.CHALLAN_ONLINE : string.Empty));

                    if (model.TransactionHeadList != null)
                    {
                        ChallanMaster challanMaster = new ChallanMaster();
                        challanMaster.Allottee = model.Allottee;
                        challanMaster.Department_Id = model.Department_Id;
                        challanMaster.Address = model.Address;
                        challanMaster.Mobile_No = model.Mobile_No;
                        challanMaster.Email = model.Email;
                        challanMaster.Bank_Id = model.Bank_Id;
                        challanMaster.Branch_Id = model.Branch_Id;
                        challanMaster.IFSCCode = model.IFSCCode;
                        challanMaster.ChallanTypeId = model.ChallanTypeId;
                        challanMaster.Created_By = (_appuser != null && _appuser.UserRefId != null) ? _appuser.UserRefId : 0;
                        challanMaster.Created_Date = DateTime.Now;
                        challanMaster.Generate_Date = DateTime.Now;
                        challanMaster.Is_Active = true;
                        challanMaster.Is_Verified = false;
                        challanMaster.PAN = model.PAN;
                        challanMaster.GST_No = model.GST_No;
                        challanMaster.PaymentMode = model.PaymentMode.ToUpperInvariant();
                        challanMaster.BankAccountNumber = model.BankAccountNumber;
                        challanMaster.TotalAmount = model.TotalAmount;
                        challanMaster.FormNumber = model.FormNumber;//consumer no
                        challanMaster.Modified_Date = model.DueDate;
                        challanMaster.ReceivedFromOrg = model.BillPeriod;

                        challanMaster.Rid = model.Rid;
                        challanMaster.Sector_Name = model.Sector;
                        challanMaster.Block_Name = model.Block;
                        challanMaster.CategoryTypeId = model.CategoryTypeId;
                        challanMaster.CreatedUser = model.AppUser;
                        challanMaster.OldChallanId = model.OldChallanId;
                        challanMaster.ReceivedFrom = model.ChallanType;

                        var _sector = dbcontext.SectorMasters.FirstOrDefault(s => s.SectorName == model.Sector);
                        var _block = dbcontext.BlockMasters.FirstOrDefault(b => b.BlockName == model.Block);
                        challanMaster.Sector_Id = _sector != null ? _sector.SectorId : 211;
                        challanMaster.Block_Id = _block != null ? _block.BlockId : 1;
                        challanMaster.Plot_No = model.Plot_No;
                        challanMaster.FinancialYear = _FY.FYYearCode;//new add on
                        challanMaster.StartDate = model.StartDate;
                        challanMaster.EndDate = model.EndDate;
                        challanMaster.DueDate = model.DueDate;
                        challanMaster.PropertyTypeId = model.PropertyTypeId;

                        dbcontext.ChallanMasters.Add(challanMaster);
                        //dbcontext.SaveChanges();

                        List<ChallanTran> challanTrans = new List<ChallanTran>();
                        foreach (var data in model.TransactionHeadList)
                        {
                            data.ReceiptHead = dbcontext.ReceiptHeadMsts.FirstOrDefault(r => r.ReceiptId == data.ReceiptHeadId && r.IsActive == true).ReceiptHead;
                            data.ReceiptSubHead = dbcontext.ReceiptSubHeadMsts.FirstOrDefault(r => r.ReceiptSubHeadId == data.ReceiptSubHeadId && r.IsActive == true).ReceiptSubHead;

                            ChallanTran trans = new ChallanTran
                            {
                                Rid = model.Rid,
                                Challan_Master_Id = challanMaster.Id,
                                Head_Id = dbcontext.ReceiptSubHeadMsts.FirstOrDefault(r => r.ReceiptSubHeadId == data.ReceiptSubHeadId && r.IsActive == true).ReceiptRefId,
                                Subhead_Id = data.ReceiptSubHeadId,
                                Amount = data.HeadAmount,
                                Is_Active = true,
                                Created_Date = DateTime.Now
                            };

                            challanTrans.Add(trans);
                        }

                        dbcontext.ChallanTrans.AddRange(challanTrans);
                        dbcontext.SaveChanges();

                        // skumar new detail for jal 
                        var _AmountInWords = Utility.ConvertNumberIntoWords((Int64)model.TotalAmount);
                        int _challanId = challanMaster.Id;
                        var _Extension = new ChallanExtension
                        {
                            ChallanId = _challanId,
                            DivisionId = model.CategoryTypeId,
                            JalChallanId = model.JalChallanId,
                            PropertyType = string.IsNullOrEmpty(model.PropertyType) ? model.ChallanType : model.PropertyType.ToUpper(),
                            ConsumerNo = model.ConsumerNumber,
                            Connection = model.CustomerType.ToUpperInvariant(),
                            BillPeriod = model.BillPeriod,
                            PipeSize = model.ConnectionType,
                            PaymentDueDate = model.DueDate,
                            Description = "API GENERATED CHALLAN",
                            UDF01 = "JAL", //model.UDF01,
                            UDF02 = model.Allottee, //model.UDF02,
                            UDF03 = model.Division, //model.UDF03,
                            UDF04 = model.PropertyType, //model.UDF04,
                            UDF05 = model.UDF05,
                            UDF06 = model.UDF06,
                            UDF07 = model.UDF07,
                            UDF08 = model.UDF08,
                            UDF09 = model.UDF09,
                            UDF10 = _AmountInWords //model.TotalAmountInWords //model.UDF10
                        };
                        dbcontext.ChallanExtensions.Add(_Extension);
                        dbcontext.SaveChanges();

                        string _pipesize = model.ConnectionType;
                        model.ConsumerType = model.CustomerType;
                        model.PipeSize = _pipesize;
                        model.ConnectionType = model.CustomerType;
                        model.BillPeriod = _Extension.BillPeriod;

                        if (model.PaymentMode.ToUpper() == FMSConstant.CHALLAN_RTGS_NEFT.ToUpper())
                        {
                            challanMaster.Account_Number = !string.IsNullOrEmpty(_bankdetail.Prefix) ? _bankdetail.Prefix + challanMaster.Id : _bankdetail.accountNumber;
                            model.Account_Number = challanMaster.Account_Number;
                        }
                        else if (model.PaymentMode.ToUpper() == FMSConstant.CHALLAN_DD_CASH_FT.ToUpper())
                        {
                            if (model.Bank_Id == 15)
                            {
                                challanMaster.Account_Number = !string.IsNullOrEmpty(_bankdetail.FixedAccountNumber) ? _bankdetail.FixedAccountNumber + challanMaster.Id : (!string.IsNullOrEmpty(_bankdetail.Prefix) ? _bankdetail.Prefix + challanMaster.Id : _bankdetail.accountNumber);
                            }
                            else
                            {
                                challanMaster.Account_Number = !string.IsNullOrEmpty(_bankdetail.FixedAccountNumber) ? _bankdetail.FixedAccountNumber : (!string.IsNullOrEmpty(_bankdetail.Prefix) ? _bankdetail.Prefix + challanMaster.Id : _bankdetail.accountNumber);
                            }
                            model.Account_Number = challanMaster.Account_Number;
                        }
                        else
                        {
                            challanMaster.Account_Number = _bankdetail.accountNumber;
                        }

                        //Challan format
                        var challanId = challanMaster.Id;
                        model.Id = challanMaster.Id;
                        model.Challan_Id = challanMaster.Id.ToString();
                        string challanTemplate = string.Empty;
                        string bankCopy = string.Empty;
                        string adminCopy = string.Empty;
                        string allotteeCopy = string.Empty;
                        string financeCopy = string.Empty;
                        
                        string challanDetail = ApiChallanExtension.GetJalChargesTemplate(model);
                        string applicantDetail = ApiChallanExtension.GetJalApplicantTemplate(model);
                        string footer = ApiChallanExtension.GetJalChallanFooterTemplate(model);
                        //string footer = ApiChallanExtension.GetChallanFooterTemplate(model);

                        string content = string.Empty;

                        if (model.PaymentMode.ToUpper() == "ONLINE")
                        {
                            content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'>"+
                                "<tr>"+
                                    "<td style='width:50%;border-right: 1px solid black;'>" + challanDetail + "</td>"+
                                    "<td style='width:50%;'>" + applicantDetail + " </td>"+
                                 "</tr></table>";
                            challanTemplate = ApiChallanExtension.GetOnlineChallanHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                        }
                        else
                        {
                            content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                            bankCopy = ApiChallanExtension.GetJalHeaderTemplate(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                            allotteeCopy = ApiChallanExtension.GetJalHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                            adminCopy = ApiChallanExtension.GetJalHeaderTemplate(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                            financeCopy = ApiChallanExtension.GetJalHeaderTemplate(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;

                            challanTemplate = bankCopy + allotteeCopy + adminCopy + financeCopy;
                        }

                        challanMaster.Content = challanTemplate;

                        var originalChallan = new OriginalChallan
                        {
                            ChallanId = model.Challan_Id,
                            PrintContent = challanTemplate,
                            CreatedDate = DateTime.Now
                        };

                        dbcontext.OriginalChallans.Add(originalChallan);
                        dbcontext.SaveChanges();
                        model.HtmlContent = challanTemplate;
                        model.ReturnTypeId = ReturnType.Success;
                        return model;
                    }
                    else
                    {
                        model.ReturnTypeId = ReturnType.Failed;
                        return model;
                    }
                }
                else
                {
                    model.ReturnTypeId = ReturnType.Exist;
                    return model;
                }

            }
        }

        public List<ApiBankViewModel> GetBankListForChallan(ApiBankViewModel model)
        {
            using (var dbcontext = new NoidaFMSEntities())
            {
                var list = (from bk in dbcontext.BankMasters
                            join br in dbcontext.BranchMasters on bk.bankId equals br.bankId
                            where bk.IsActive == true && br.IsActive == true && br.IsChallanAccount == true
                            //&& bk.BankType.ToUpper() == "DBIT" && br.BranchType.ToUpper() == "DEBIT"
                            select new ApiBankViewModel
                            {
                                BankId = bk.bankId,
                                BankName = bk.bankName,
                                BankType = bk.BankType,
                                BankCode = br.Bank_BranchCode,
                                BranchId = br.branchId,
                                BranchAddress = br.branchName,
                                Prefix = br.Prefix,
                                FixedAccountNo = br.FixedAccountNumber,
                                AccountNo = br.accountNumber,
                                IFSC = br.IFSCcode,
                                OnlineChallanText = br.OnlineChallanText,
                                OfflineChallanText = br.OfflineChallanText
                            }).ToList();
                return list;
            }
        }

        public ReceiptIncomeVM CreateJalPaymentReceiptVoucher(ReceiptIncomeVM receiptDetails)
        {
            using (var dbcontext = new NoidaFMSEntities())
            {
                int SlNo = 0;
                var newVoucherNo = string.Empty;
                var _ExTransactionNo = dbcontext.ReceiptIncomes.Where(r => r.SourceReferenceNo.Trim() == receiptDetails.SourceReferenceNo.Trim() && r.BankCode == receiptDetails.UserId).FirstOrDefault();
                if (_ExTransactionNo == null)
                {
                    var _ExReceipt = dbcontext.ReceiptIncomes.Where(xc => xc.ChallanNo.Trim() == receiptDetails.ChallanNo.Trim() && xc.CanEditReceipt).FirstOrDefault();
                    if (_ExReceipt == null)
                    {
                        var challanMst = dbcontext.ChallanMasters.Where(m => m.Challan_Id == receiptDetails.ChallanNo).FirstOrDefault();
                        var challanDetails = dbcontext.ChallanTrans.Where(m => m.Challan_Master_Id.ToString() == receiptDetails.ChallanNo).ToList();
                        try
                        {
                            if (challanMst != null && challanDetails.Count > 0)
                            {
                                if (challanMst.TotalAmount == receiptDetails.ChallanAmount)
                                {
                                    //Creating New Receipt
                                    int? payTypeId = !string.IsNullOrEmpty(receiptDetails.PaymentReceiveType) ? dbcontext.Configurations.Where(m => m.ConfigType == FMSConstant.MODE_OF_PAYMENT && m.ConfigText == receiptDetails.PaymentReceiveType).FirstOrDefault().ConfigurationId : 0;
                                    var fY = dbcontext.FinancialYears.Where(m => m.IsCurrentFinancialYear == true).FirstOrDefault().Id;
                                    var prefix = "RI-" + DateTime.Now.Year.ToString() + DateTime.Now.Month + DateTime.Now.Day + DateTime.Now.Hour + DateTime.Now.Minute;
                                    receiptDetails.VoucherNo = prefix + receiptDetails.ChallanNo;

                                    var newReceipt = new ReceiptIncome
                                    {
                                        SourceReferenceNo = receiptDetails.SourceReferenceNo,
                                        SourceTypeId = 2,
                                        VoucherNo = receiptDetails.VoucherNo,
                                        VoucherDate = DateTime.Now,
                                        BankId = challanMst.Bank_Id,
                                        BankName = dbcontext.BankMasters.Where(m => m.bankId == challanMst.Bank_Id).FirstOrDefault().bankName,
                                        BankCode = dbcontext.BranchMasters.Where(m => m.branchId == challanMst.Branch_Id).FirstOrDefault().Bank_BranchCode,
                                        DepositeDate = receiptDetails.DepositeDate,
                                        Description = receiptDetails.Description,
                                        ChallanNo = receiptDetails.ChallanNo
                                    };
                                    var _departmentId = challanMst.Department_Id;
                                    var _Department = dbcontext.DepartmentMasters.Where(d => d.DepartmentId == _departmentId).FirstOrDefault();
                                    if (_Department != null)
                                    {
                                        //newReceipt.DepartmentId = challanMst.Department_Id;
                                        newReceipt.DepartmentName = _Department.DepartmentName;
                                    }

                                    newReceipt.DepartmentId = challanMst.Department_Id;
                                    //newReceipt.DepartmentName = challanMst.DepartmentMaster.DepartmentName;
                                    newReceipt.DepositorName = challanMst.Allottee;
                                    newReceipt.SectorId = challanMst.Sector_Id;
                                    newReceipt.SectorName = challanMst.Sector_Name;
                                    newReceipt.BlockId = challanMst.Block_Id;
                                    newReceipt.BlockName = challanMst.Block_Name;
                                    newReceipt.PlotName = challanMst.Plot_No;
                                    newReceipt.RegId = challanMst.Rid;
                                    newReceipt.GSTNo = challanMst.GST_No;
                                    newReceipt.ApplicantName = challanMst.Allottee;
                                    newReceipt.ApplicantAddress = challanMst.Address;
                                    newReceipt.FYCode = fY;
                                    newReceipt.FinancialYear = challanMst.FinancialYear;
                                    newReceipt.CreatedOn = DateTime.Now;
                                    newReceipt.CreatedBy = 1472;  //NOIDA_JAL-1472
                                    newReceipt.ClearanceDate = receiptDetails.ClearanceDate;
                                    newReceipt.CanEditReceipt = true;
                                    newReceipt.PaymentReceiveTypeId = payTypeId > 0 ? payTypeId : null;
                                    newReceipt.Description = "Through API";

                                    newReceipt.ChallanAmount = challanMst.TotalAmount;
                                    dbcontext.ReceiptIncomes.Add(newReceipt);

                                    receiptDetails.BankLedgerId = (int)dbcontext.BranchMasters.Where(m => m.branchId == challanMst.Branch_Id).FirstOrDefault().BranchLedgerId;
                                    LedgerCodeVM LedgerCodeVM = new LedgerCodeVM
                                    {
                                        BankBalance = receiptDetails.BankLedgerId
                                    };
                                    LedgerCodeVM.CGSTPayable = Convert.ToInt32(_CGST, cultures);
                                    LedgerCodeVM.SGSTPayable = Convert.ToInt32(_SGST, cultures);
                                    LedgerCodeVM.IGSTPayable = Convert.ToInt32(_IGST, cultures);

                                    List<AccountTransaction> AccountTransList = new List<AccountTransaction>();
                                    List<ReceiptIncomeDetail> reciptTransList = new List<ReceiptIncomeDetail>();
                                    AccountTransaction accTranBank = new AccountTransaction
                                    {
                                        VNo = receiptDetails.VoucherNo,
                                        VDate = DateTime.Now,
                                        GlCode = LedgerCodeVM.BankBalance,
                                        DrAmt = challanMst.TotalAmount,
                                        LocalDrAmt = challanMst.TotalAmount,
                                        SNO = ++SlNo,
                                        FYId = fY,
                                        CreatedOn = DateTime.Now,
                                        DepartmentID = Convert.ToInt32(newReceipt.DepartmentId),
                                        PartyId = receiptDetails.LedgerId,
                                        TransactionType = FMSConstant.RECEIPT_INVOICE_PREFIX,
                                        Narration = "BankTrans",
                                        Remarks = "BankTrans"
                                    };
                                    AccountTransList.Add(accTranBank);
                                    foreach (var item in challanDetails)
                                    {
                                        //var Sub_LedgerId = dbcontext.RECEIPT_SUB_HEAD.Where(m => m.RECEIPT_SUBHEAD_ID == item.Subhead_Id).FirstOrDefault().AccruedLedgerId;
                                        var Sub_LedgerId = dbcontext.ReceiptSubHeadMsts.Where(m => m.ReceiptSubHeadId == item.Subhead_Id).FirstOrDefault().LedgerId;
                                        var LedgerDetails = dbcontext.COALedgerDetails.Where(m => m.LedgerId == Sub_LedgerId).FirstOrDefault();
                                        int? Primary_LedgerId = 0, Head_LedgerId = 0;
                                        if (LedgerDetails != null)
                                        {
                                            Primary_LedgerId = LedgerDetails.PrimaryAccountId;
                                            Head_LedgerId = LedgerDetails.AccountCategoryId;
                                        }
                                        ReceiptIncomeDetail receiptIncomeDetails = new ReceiptIncomeDetail();

                                        receiptIncomeDetails.ReceiptIncomeId = newReceipt.ReceiptIncomeId;
                                        receiptIncomeDetails.DepositHeadId = Head_LedgerId;
                                        //receiptIncomeDetails.LedgerId = Primary_LedgerId;
                                        receiptIncomeDetails.SubDepositHeadId = Sub_LedgerId;
                                        receiptIncomeDetails.TaxableAmount = item.Amount;
                                        receiptIncomeDetails.SGSTPayableAmount = decimal.Zero;
                                        receiptIncomeDetails.CGSTPayableAmount = decimal.Zero;
                                        receiptIncomeDetails.IGSTPayableAmount = decimal.Zero;
                                        receiptIncomeDetails.IsActive = true;
                                        receiptIncomeDetails.ReceiptHeadId = item.Head_Id;
                                        receiptIncomeDetails.ReceiptSubheadId = item.Subhead_Id;

                                        reciptTransList.Add(receiptIncomeDetails);

                                        AccountTransaction acctran = new AccountTransaction
                                        {
                                            VNo = receiptDetails.VoucherNo,
                                            VDate = DateTime.Now,
                                            GlCode = (int)Sub_LedgerId,
                                            CrAmt = item.Amount,
                                            LocalCrAmt = item.Amount,
                                            SNO = ++SlNo,
                                            FYId = fY,
                                            CreatedOn = DateTime.Now,
                                            DepartmentID = Convert.ToInt32(newReceipt.DepartmentId),//receiptDetails.DepartmentId
                                            PartyId = receiptDetails.LedgerId,
                                            TransactionType = FMSConstant.RECEIPT_INVOICE_PREFIX
                                        };

                                        AccountTransList.Add(acctran);
                                    }
                                    dbcontext.ReceiptIncomeDetails.AddRange(reciptTransList);
                                    dbcontext.AccountTransactions.AddRange(AccountTransList);
                                    dbcontext.SaveChanges();

                                    receiptDetails.ReturnType = ReturnType.Success;
                                }
                                else
                                {
                                    receiptDetails.ReturnType = ReturnType.Mismatch;
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            throw ex;
                        }

                    }
                    else
                    {
                        receiptDetails.ReturnType = ReturnType.Exist;
                    }
                }
                else
                {
                    receiptDetails.ReturnType = ReturnType.Duplicate;
                }
                return receiptDetails;
            }
        }

        public List<ReceiptChallanVM> GetPaidChallanInfoByRegistrationId(ReceiptChallanVM model)
        {
            using (var dbcontext = new NoidaFMSEntities())
            {
                var _receipt = (from rcpt in dbcontext.ReceiptIncomes
                                join rcdt in dbcontext.ReceiptIncomeDetails on rcpt.ReceiptIncomeId equals rcdt.ReceiptIncomeId
                                join dept in dbcontext.DepartmentMasters on rcpt.DepartmentId equals dept.DepartmentId
                                join rhd in dbcontext.ReceiptHeadMsts on rcdt.ReceiptHeadId equals rhd.ReceiptId
                                join rshd in dbcontext.ReceiptSubHeadMsts on rcdt.ReceiptSubheadId equals rshd.ReceiptSubHeadId
                                let chln = dbcontext.ChallanMasters.FirstOrDefault(c => c.Challan_Id.Trim() == rcpt.ChallanNo.Trim())
                                where rcpt.RegId == model.RegistrationId && rcpt.DepartmentId == model.DepartmentId
                                select new ReceiptChallanVM
                                {
                                    ChallanId = rcpt.ChallanNo,
                                    ReceiptRefNo = rcpt.VoucherNo,
                                    BankRefNo = rcpt.SourceReferenceNo,
                                    RegistrationId = rcpt.RegId,
                                    DepartmentId = rcpt.DepartmentId,
                                    Department = dept.DepartmentName,
                                    Applicant = rcpt.ApplicantName,
                                    Address = rcpt.ApplicantAddress,
                                    GSTNo = rcpt.GSTNo,
                                    Sector = rcpt.SectorName,
                                    Block = rcpt.BlockName,
                                    PlotNo = rcpt.PlotName,
                                    TotalAmount = rcpt.ChallanAmount,
                                    DepositDate = rcpt.DepositeDate,
                                    ClearanceDate = rcpt.ClearanceDate,
                                    ReceiptHeadId = rcdt.ReceiptHeadId,
                                    ReceiptSubHeadId = rcdt.ReceiptSubheadId,
                                    ReceiptHead = rhd.ReceiptHead,
                                    ReceiptSubHead = rshd.ReceiptSubHead,
                                    HeadAmount = rcdt.TaxableAmount,
                                    BankId = rcpt.BankId,
                                    BankName = rcpt.BankName,
                                    ConsumerNo = chln != null ? chln.FormNumber : ""
                                }).ToList();

                return _receipt;
            }
        }

        public List<ReceiptChallanVM> GetChallanReceiptByChallanId(ReceiptChallanVM model)
        {
            using (var dbcontext = new NoidaFMSEntities())
            {
                var _receipt = (from rcpt in dbcontext.ReceiptIncomes
                                join rcdt in dbcontext.ReceiptIncomeDetails on rcpt.ReceiptIncomeId equals rcdt.ReceiptIncomeId
                                join dept in dbcontext.DepartmentMasters on rcpt.DepartmentId equals dept.DepartmentId
                                join rhd in dbcontext.ReceiptHeadMsts on rcdt.ReceiptHeadId equals rhd.ReceiptId
                                join rshd in dbcontext.ReceiptSubHeadMsts on rcdt.ReceiptSubheadId equals rshd.ReceiptSubHeadId
                                where rcpt.ChallanNo == model.ChallanId && rcpt.DepartmentId == model.DepartmentId
                                select new ReceiptChallanVM
                                {
                                    ChallanId = rcpt.ChallanNo,
                                    //ChallanNo = rcpt.ChallanNo,
                                    RegistrationId = rcpt.RegId,
                                    DepartmentId = rcpt.DepartmentId,
                                    Department = dept.DepartmentName,
                                    Applicant = rcpt.ApplicantName,
                                    Address = rcpt.ApplicantAddress,
                                    GSTNo = rcpt.GSTNo,
                                    Sector = rcpt.SectorName,
                                    Block = rcpt.BlockName,
                                    PlotNo = rcpt.PlotName,
                                    TotalAmount = rcpt.ChallanAmount,
                                    DepositDate = rcpt.DepositeDate,
                                    ClearanceDate = rcpt.ClearanceDate,
                                    ReceiptHeadId = rcdt.ReceiptHeadId,
                                    ReceiptSubHeadId = rcdt.ReceiptSubheadId,
                                    ReceiptHead = rhd.ReceiptHead,
                                    ReceiptSubHead = rshd.ReceiptSubHead,
                                    HeadAmount = rcdt.TaxableAmount
                                }).ToList();

                return _receipt;
            }
        }

        public string GetGeneratedChallanByChallanId(ReceiptChallanVM model)
        {
            using (var dbcontext = new NoidaFMSEntities())
            {
                var _ExChallan = dbcontext.ChallanMasters.Where(c => c.Id == model.ChallanNo && c.Department_Id == model.DepartmentId).FirstOrDefault();
                if (_ExChallan != null)
                {
                    return _ExChallan.Content;
                }
                else
                {
                    return string.Empty;
                }
            }
        }

        public ApiResponseVM CreateAuthorityChallan(ChallanViewModel model)
        {
            var _ChallanTypeList = new List<int?>() { 1, 2, 6, 7 };
            ApiResponseVM _ReturnTypeModel = new ApiResponseVM();
            
            using (var dbcontext = new NoidaFMSEntities())
            {
                if (_ChallanTypeList.Contains(model.ChallanTypeId))
                {
                    if(model.Rid != null)
                    {
                        var _Property = dbcontext.VUPropertyAllotmentSummaries.FirstOrDefault(x => x.RegistrationId == model.Rid);
                        if (_Property != null)
                        {
                            model.Rid = model.Rid != null ? model.Rid : _Property.RegistrationId;
                            model.Sector_Id = model.Sector_Id != null ? model.Sector_Id : _Property.SectorId;
                            model.Sector = model.Sector != null ? model.Sector : _Property.SectorName;
                            model.Block_Id = model.Block_Id != null ? model.Block_Id : _Property.BlockId;
                            model.Block = model.Block != null ? model.Block : _Property.BlockName;
                            model.Plot_No = model.Plot_No != null ? model.Plot_No : _Property.PropertyNo;
                        }
                    }
                }

                if (model.Sector_Id == null)
                {
                    var _sectorName = string.IsNullOrEmpty(model.Sector) ? "NA" : model.Sector;
                    //var _Sector = dbcontext.Sectors.FirstOrDefault(x => x.SectorName == _sectorName);
                    var _Sector = dbcontext.SectorMasters.FirstOrDefault(x => x.SectorName == _sectorName);
                    if (_Sector != null)
                    {
                        model.Sector_Id = _Sector.SectorId;
                    }
                }

                if (model.Block_Id == null)
                {
                    var _blockName = string.IsNullOrEmpty(model.Block) ? "NA" : model.Block;
                    var _Block = dbcontext.BlockMasters.FirstOrDefault(x => x.BlockName == _blockName);

                    if (_Block != null)
                    {
                        model.Block_Id = _Block.BlockId;
                    }
                }

                var _appuser = dbcontext.Bank_UserMaster.FirstOrDefault(x => x.UserName.ToUpper() == model.AppUser.ToUpper());
                var exChallan = dbcontext.ChallanMasters.Where(c => c.ChallanTypeId == 6 & c.FormNumber == model.FormNumber).FirstOrDefault();
                var _FY = dbcontext.FinancialYears.FirstOrDefault(x => x.IsCurrentFinancialYear == true);
                if (exChallan == null)
                {
                    var category = dbcontext.DivisionMasters.Where(d => d.DivisionId == model.CategoryTypeId && d.IsActive == true).FirstOrDefault();
                    var department = dbcontext.DepartmentMasters.Where(d => d.DepartmentId == model.Department_Id && d.IsActive == true).FirstOrDefault();
                    var branchdetails = dbcontext.BranchMasters.Where(m => m.Bank_BranchCode == model.BankBranchCode && m.IsActive == true).FirstOrDefault();
                    if (branchdetails != null)
                    {
                        model.Bank_Id = branchdetails.BankMaster.bankId;
                        model.BankName = branchdetails.BankMaster.bankName;
                        model.Branch_Id = branchdetails.branchId;
                        model.BranchName = branchdetails.branchName;
                        model.BankBranchCode = branchdetails.Bank_BranchCode;
                        model.OfflineChallanText = branchdetails.OfflineChallanText;
                        model.OnlineChallanText = branchdetails.OnlineChallanText;
                        model.Prefix = branchdetails.Prefix;
                        model.FixedAccountNumber = branchdetails.FixedAccountNumber;
                        model.IFSCCode = branchdetails.IFSCcode;
                        model.BankAccountNumber = branchdetails.accountNumber;
                    }

                    if (department != null)
                    {
                        model.DepartmentName = department.DepartmentName;
                    }

                    if (category != null)
                    {
                        model.DivisionId = category.DivisionId;
                        model.Division = category.DivisionName;
                        model.CategoryName = category.DivisionName;
                    }
                    else
                    {
                        var _Division = dbcontext.DivisionMasters.FirstOrDefault(x => x.DepartmentId == model.Department_Id);
                        if (_Division != null)
                        {
                            model.DivisionId = _Division.DivisionId;
                            model.Division = _Division.DivisionName;
                        }
                    }

                    List<int?> _PropertyTypeList = new List<int?>() { 1,2,3,4,5,6,7};
                    if(model.PropertyTypeId == null || model.PropertyTypeId == 0)
                    {
                        if (_PropertyTypeList.Contains(model.Department_Id))
                        {
                            model.PropertyTypeId = model.Department_Id;
                            model.PropertyType = model.DepartmentName;
                        }
                        else
                        {
                            model.PropertyTypeId = model.Department_Id;
                            model.PropertyType = "OTHER";
                        }
                    }
                    else
                    {
                        model.PropertyType = "OTHER";
                    }

                    if(model.DueDate == null)
                    {
                        model.DueDate = DateTime.Now.AddDays(15);
                    }
                    

                    model.PaymentMode = model.PaymentModeId == 1 ? FMSConstant.CHALLAN_RTGS_NEFT : (model.PaymentModeId == 2 ? FMSConstant.CHALLAN_DD_CASH_FT : (model.PaymentModeId == 3 ? FMSConstant.CHALLAN_ONLINE : string.Empty));

                    if (model.TransactionHeadList != null)
                    {
                        ChallanMaster challanMaster = new ChallanMaster
                        {
                            Allottee = model.Allottee,
                            Department_Id = model.Department_Id,
                            Address = model.Address,
                            Mobile_No = model.Mobile_No,
                            Email = model.Email,
                            Bank_Id = model.Bank_Id,
                            Branch_Id = model.Branch_Id,
                            IFSCCode = model.IFSCCode,
                            ChallanTypeId = model.ChallanTypeId,
                            Created_By = (_appuser != null && _appuser.UserRefId != null) ? _appuser.UserRefId : 0,
                            Created_Date = DateTime.Now,
                            Generate_Date = DateTime.Now,
                            Is_Active = true,
                            Is_Verified = false,
                            PAN = model.PAN,
                            GST_No = model.GST_No,
                            PaymentMode = model.PaymentMode.ToUpperInvariant(),
                            BankAccountNumber = model.BankAccountNumber,
                            TotalAmount = model.TotalAmount,
                            FormNumber = model.FormNumber,
                            
                            Sector_Id = model.Sector_Id,
                            Block_Id = model.Block_Id,
                            Plot_No = model.Plot_No,
                            Rid = model.Rid,
                            Sector_Name = model.Sector,
                            Block_Name = model.Block,
                            CategoryTypeId = model.CategoryTypeId,
                            CreatedUser = model.AppUser,
                            FinancialYear = _FY.FYYearCode,
                            StartDate = model.StartDate,
                            EndDate = model.EndDate,
                            DueDate = model.DueDate,
                            PropertyTypeId = model.PropertyTypeId
                        };

                        dbcontext.ChallanMasters.Add(challanMaster);
                        dbcontext.SaveChanges();

                        var _CHALLAN_TYPE = model.ChallanTypeId == 1 ? "PROPERTY" : (model.ChallanTypeId == 2 ? "JAL" : (model.ChallanTypeId == 3 ? "GENERAL ADMIN" : (model.ChallanTypeId == 4 ? "SALARY AND BILL" : "OTHER")));
                        var _AmountInWords = Utility.ConvertNumberIntoWords((Int64)model.TotalAmount);
                        var _Extension = new ChallanExtension
                        {
                            ChallanId = challanMaster.Id,
                            DivisionId = model.DivisionId,
                            VendingZoneId = model.VendingZoneId,
                            EventId = model.EventId,
                            SchemeId = model.SchemeId,
                            PropertyType = model.PropertyType,
                            PaymentDueDate = model.DueDate,
                            UDF01 = _CHALLAN_TYPE, //model.UDF01,
                            UDF02 = model.Allottee, //model.UDF02,
                            UDF03 = model.Division, //model.UDF03,
                            UDF04 = model.PropertyType, //model.UDF04,
                            UDF05 = model.UDF05,
                            UDF06 = model.UDF06,
                            UDF07 = model.UDF07,
                            UDF08 = model.UDF08,
                            UDF09 = model.UDF09,
                            UDF10 = _AmountInWords, //model.UDF10,
                            Description = "API GENERATED CHALLAN"
                        };

                        dbcontext.ChallanExtensions.Add(_Extension);

                        List<ChallanTran> challanTrans = new List<ChallanTran>();
                        foreach (var data in model.TransactionHeadList)
                        {
                            data.ReceiptHead = dbcontext.ReceiptHeadMsts.Where(r => r.ReceiptId == data.ReceiptHeadId && r.IsActive == true).FirstOrDefault().ReceiptHead;
                            data.ReceiptSubHead = dbcontext.ReceiptSubHeadMsts.Where(r => r.ReceiptSubHeadId == data.ReceiptSubHeadId && r.IsActive == true).FirstOrDefault().ReceiptSubHead;

                            ChallanTran trans = new ChallanTran
                            {
                                Rid = model.Rid,
                                Challan_Master_Id = challanMaster.Id,
                                Head_Id = dbcontext.ReceiptSubHeadMsts.Where(r => r.ReceiptSubHeadId == data.ReceiptSubHeadId && r.IsActive == true).FirstOrDefault().ReceiptRefId,
                                Subhead_Id = data.ReceiptSubHeadId,
                                Amount = data.HeadAmount,
                                Is_Active = true,
                                Created_Date = DateTime.Now,
                                EmployeeCode = data.EmployeeCode,
                                EmployeeName = data.EmployeeName
                            };
                            challanTrans.Add(trans);
                        }

                        dbcontext.ChallanTrans.AddRange(challanTrans);
                        dbcontext.SaveChanges();

                        if (model.PaymentMode.ToUpper() == FMSConstant.CHALLAN_RTGS_NEFT.ToUpper())
                        {
                            challanMaster.Account_Number = !string.IsNullOrEmpty(branchdetails.Prefix) ? branchdetails.Prefix + challanMaster.Id : branchdetails.accountNumber;
                            model.Account_Number = challanMaster.Account_Number;
                        }
                        else if (model.PaymentMode.ToUpper() == FMSConstant.CHALLAN_DD_CASH_FT.ToUpper())
                        {
                            if (model.Bank_Id == 15)
                            {
                                challanMaster.Account_Number = !string.IsNullOrEmpty(branchdetails.FixedAccountNumber) ? branchdetails.FixedAccountNumber + challanMaster.Id : (!string.IsNullOrEmpty(branchdetails.Prefix) ? branchdetails.Prefix + challanMaster.Id : branchdetails.accountNumber);
                            }
                            else
                            {
                                challanMaster.Account_Number = !string.IsNullOrEmpty(branchdetails.FixedAccountNumber) ? branchdetails.FixedAccountNumber : (!string.IsNullOrEmpty(branchdetails.Prefix) ? branchdetails.Prefix + challanMaster.Id : branchdetails.accountNumber);
                            }
                            model.Account_Number = challanMaster.Account_Number;
                        }
                        else
                        {
                            challanMaster.Account_Number = branchdetails.accountNumber;
                        }

                        //HTML Challan format
                        var challanId = challanMaster.Id;
                        model.Id = challanMaster.Id;
                        model.Challan_Id = challanMaster.Id.ToString();
                        string challanTemplate = string.Empty;
                        string bankCopy = string.Empty;
                        string adminCopy = string.Empty;
                        string allotteeCopy = string.Empty;
                        string financeCopy = string.Empty;
                        //var header = GetBankChallanHeaderTemplate(challan);

                        //var challanDetail = (challanModel.ChallanTypeId == 1 || challanModel.ChallanTypeId == 2 || challanModel.ChallanTypeId == 3 || challanModel.ChallanTypeId == 5 || challanModel.ChallanTypeId == 6 || challanModel.ChallanTypeId == 7) ? ApiChallanExtension.GetChallanChargesTable(challanModel) : string.Empty;
                        //var applicantDetail = (challanModel.ChallanTypeId == 1 || challanModel.ChallanTypeId == 2 || challanModel.ChallanTypeId == 3 || challanModel.ChallanTypeId == 5 || challanModel.ChallanTypeId == 6 || challanModel.ChallanTypeId == 7) ? ApiChallanExtension.GetApplicantTable(challanModel) : string.Empty;
                        //var footer = (challanModel.ChallanTypeId == 1 || challanModel.ChallanTypeId == 2 || challanModel.ChallanTypeId == 3 || challanModel.ChallanTypeId == 5 || challanModel.ChallanTypeId == 6 || challanModel.ChallanTypeId == 7) ? ApiChallanExtension.GetChallanFooterTemplate(challanModel) : string.Empty;

                        string challanDetail = string.Empty;
                        string applicantDetail = string.Empty;
                        string footer = string.Empty;


                        if (model.ChallanTypeId == 1 || model.ChallanTypeId == 6 || model.ChallanTypeId == 7)
                        {
                            challanDetail = ApiChallanExtension.GetPropertyChargesTemplate(model);
                            applicantDetail = ApiChallanExtension.GetPropertyApplicantTemplate(model);
                            footer = ApiChallanExtension.GetChallanFooterTemplate(model);
                        }
                        else if (model.ChallanTypeId == 2)
                        {
                            challanDetail = ApiChallanExtension.GetJalChargesTemplate(model);
                            applicantDetail = ApiChallanExtension.GetJalApplicantTemplate(model);
                            footer = ApiChallanExtension.GetChallanFooterTemplate(model);
                        }
                        else if (model.ChallanTypeId == 3)
                        {
                            challanDetail = ApiChallanExtension.GetGeneralAdminChargesTemplate(model);
                            applicantDetail = ApiChallanExtension.GetGeneralAdminApplicantTemplate(model);
                            footer = ApiChallanExtension.GetChallanFooterTemplate(model);
                        }
                        else if (model.ChallanTypeId == 4)
                        {
                            challanDetail = ApiChallanExtension.GetEmployeeChargesTemplate(model);
                            footer = ApiChallanExtension.GetEmployeeFooterTemplate(model);
                        }
                        else
                        {
                            challanDetail = ApiChallanExtension.GetOtherChargesTemplate(model);
                            applicantDetail = ApiChallanExtension.GetOtherApplicantTemplate(model);
                            footer = ApiChallanExtension.GetChallanFooterTemplate(model);
                        }

                        string content = string.Empty;

                        if (model.PaymentMode.ToUpper() == "ONLINE")
                        {
                            content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> "
                                + challanDetail + "</td><td style='width:50%;'>"
                                + applicantDetail + " </td></tr></table>";
                            challanTemplate = ApiChallanExtension.GetOnlineChallanHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                        }
                        else
                        {
                            //content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                            if (model.ChallanTypeId == 1 || model.ChallanTypeId == 6 || model.ChallanTypeId == 7)
                            {
                                content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                                bankCopy = ApiChallanExtension.GetPropertyHeaderTemplate(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                                allotteeCopy = ApiChallanExtension.GetPropertyHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                                adminCopy = ApiChallanExtension.GetPropertyHeaderTemplate(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                                financeCopy = ApiChallanExtension.GetPropertyHeaderTemplate(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                            }
                            if (model.ChallanTypeId == 2)
                            {
                                content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                                bankCopy = ApiChallanExtension.GetJalHeaderTemplate(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                                allotteeCopy = ApiChallanExtension.GetJalHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                                adminCopy = ApiChallanExtension.GetJalHeaderTemplate(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                                financeCopy = ApiChallanExtension.GetJalHeaderTemplate(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                            }
                            if (model.ChallanTypeId == 3)
                            {
                                content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                                bankCopy = ApiChallanExtension.GetGeneralAdminHeaderTemplate(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                                allotteeCopy = ApiChallanExtension.GetGeneralAdminHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                                adminCopy = ApiChallanExtension.GetGeneralAdminHeaderTemplate(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                                financeCopy = ApiChallanExtension.GetGeneralAdminHeaderTemplate(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                            }
                            if (model.ChallanTypeId == 4)
                            {
                                content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:100%;'> " + challanDetail + "</td></tr></table>";
                                bankCopy = ApiChallanExtension.GetEmployeeHeaderTemplate(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                                allotteeCopy = ApiChallanExtension.GetEmployeeHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                                adminCopy = ApiChallanExtension.GetEmployeeHeaderTemplate(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                                financeCopy = ApiChallanExtension.GetEmployeeHeaderTemplate(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                            }
                            if (model.ChallanTypeId == 5)
                            {
                                content = "<table style='width:100%;border-top:1px solid black;border-bottom:1px solid black;'><tr><td style='width:50%;border-right: 1px solid black;'> " + challanDetail + "</td><td style='width:50%;'>" + applicantDetail + " </td></tr></table>";
                                bankCopy = ApiChallanExtension.GetOtherHeaderTemplate(model, FMSConstant.CHALLAN_BANK_COPY) + content + footer;
                                allotteeCopy = ApiChallanExtension.GetOtherHeaderTemplate(model, FMSConstant.CHALLAN_ALLOTTEE_COPY) + content + footer;
                                adminCopy = ApiChallanExtension.GetOtherHeaderTemplate(model, FMSConstant.CHALLAN_ADMIN_COPY) + content + footer;
                                financeCopy = ApiChallanExtension.GetOtherHeaderTemplate(model, FMSConstant.CHALLAN_FINANCE_COPY) + content + footer;
                            }
                            challanTemplate = bankCopy + allotteeCopy + adminCopy + financeCopy;
                        }

                        challanMaster.Content = challanTemplate;

                        var originalChallan = new OriginalChallan
                        {
                            ChallanId = model.Challan_Id,
                            PrintContent = challanTemplate,
                            CreatedDate = DateTime.Now
                        };

                        dbcontext.OriginalChallans.Add(originalChallan);
                        dbcontext.SaveChanges();

                        _ReturnTypeModel.ChallanNo = model.Challan_Id;
                        _ReturnTypeModel.ChallanContent = challanTemplate;
                        _ReturnTypeModel.StatusCode = 200;
                        _ReturnTypeModel.Status = "SUCCESS";
                        _ReturnTypeModel.StatusMessage = "CHALLAN CREATED SUCCESSFULLY";
                        _ReturnTypeModel.Message = "CHALLAN CREATED SUCCESSFULLY";
                        return _ReturnTypeModel;
                    }
                    else
                    {
                        //_ReturnTypeModel.StatusCode = ReturnType.Mismatch;
                        _ReturnTypeModel.StatusCode = 406;
                        _ReturnTypeModel.Status = "FAILED";
                        _ReturnTypeModel.StatusMessage = "TOTAL AMOUNT MISMATCH";
                        _ReturnTypeModel.Message = "TOTAL AMOUNT MISMATCH";
                        return _ReturnTypeModel;
                    }
                }
                else
                {
                    //_ReturnTypeModel.StatusCode = ReturnType.Exist;
                    _ReturnTypeModel.StatusCode = 406;
                    _ReturnTypeModel.Status = "FAILED";
                    _ReturnTypeModel.StatusMessage = "CHALLAN ALREADY EXIST";
                    _ReturnTypeModel.Message = "CHALLAN ALREADY EXIST FOR THIS FORM NUMBER";
                    return _ReturnTypeModel;
                }
            }
        }

        public List<ApiChallanReceiptModel> GetDivisionalChallanReceipt(ApiChallanReceiptModel model)
        {
            using (var dbcontext = new NoidaFMSEntities())
            {
                var _receipt = (from rcpt in dbcontext.ReceiptIncomes
                                join chln in dbcontext.ChallanMasters on rcpt.ChallanNo equals chln.Challan_Id
                                join cfgn in dbcontext.Configurations on rcpt.PaymentReceiveTypeId equals cfgn.ConfigurationId
                                let dvzn = dbcontext.DivisionMasters.FirstOrDefault(x => x.DivisionId == chln.CategoryTypeId)
                                where rcpt.CanEditReceipt != false
                                && (model.StartDate == null || DbFunctions.TruncateTime(rcpt.VoucherDate) >= DbFunctions.TruncateTime(model.StartDate))
                                && (model.EndDate == null || DbFunctions.TruncateTime(rcpt.VoucherDate) >= DbFunctions.TruncateTime(model.EndDate))
                                && (model.DepartmentId == null || rcpt.DepartmentId == model.DepartmentId)
                                && (model.DivisionId == null || chln.CategoryTypeId == model.DivisionId)
                                select new ApiChallanReceiptModel
                                {
                                    ChallanId = rcpt.ChallanNo,
                                    ChallanNo = chln.Id,
                                    RegistrationId = rcpt.RegId,
                                    ConsumerNo = chln.FormNumber,
                                    JalChallanId = chln.OldChallanId,
                                    DepartmentId = rcpt.DepartmentId,
                                    Department = rcpt.DepartmentName,
                                    DivisionId = chln.CategoryTypeId,
                                    Division = dvzn.DivisionName,
                                    Applicant = rcpt.ApplicantName,
                                    Sector = rcpt.SectorName,
                                    Block = rcpt.BlockName,
                                    PlotNo = rcpt.PlotName,
                                    Debit = 0,
                                    Credit = chln.TotalAmount,
                                    TotalAmount = rcpt.ChallanAmount,
                                    VoucherNo = rcpt.VoucherNo,
                                    VoucherDate = rcpt.VoucherDate,
                                    DepositDate = rcpt.DepositeDate,
                                    ClearanceDate = rcpt.ClearanceDate,
                                    BankReferenceNo = rcpt.SourceReferenceNo,
                                    BankName = rcpt.BankName,
                                    PaymentMode = cfgn.ConfigText,
                                    Application = rcpt.Description
                                }).ToList();

                return _receipt;
            }
        }

        public ActionResponseVM ValidateChallanReceiptBank(ReceiptIncomeVM model)
        {
            var _ActionResponseVM = new ActionResponseVM();
            using (var dbcontext = new NoidaFMSEntities())
            {
                var _receipt = dbcontext.ReceiptIncomes.Where(xc => xc.ChallanNo == model.ChallanNo && xc.CanEditReceipt).FirstOrDefault();
                if (_receipt == null)
                {
                    //var uflag = true;
                    var _ExChallan = dbcontext.ChallanMasters.FirstOrDefault(x => x.Challan_Id.Trim() == model.ChallanNo.Trim());
                    if (_ExChallan != null)
                    {
                        //if (model.BankId.ToUpper() != "ADMIN" && model.BankId.ToUpper() != "NOIDA_JAL" && model.BankId.ToUpper() != "PLANNING" && model.BankId.ToUpper() != "COMPLETION")
                        if (!_NOIDA_ADMIN.Contains(model.BankId.ToUpper()))
                        {
                            var _ExDDCheque = dbcontext.Bank_DemandDraft.FirstOrDefault(x => x.ChallanId.ToString() == model.ChallanNo.Trim());
                            DateTime _challanDate = _ExChallan.Created_Date.Value;
                            DateTime _expireDate = _challanDate.AddDays(_validity_days);
                            if (_ExDDCheque == null)
                            {
                                if (DateTime.Now > _expireDate)
                                {
                                    _ActionResponseVM.StatusCode = Convert.ToInt32(HttpStatusCode.NotAcceptable);
                                    _ActionResponseVM.Status = FMSConstant.STATUS_INACTIVE;
                                    _ActionResponseVM.Message = "Challan validity expired, payment will not be entertained by NOIDA.";
                                }
                                else
                                {
                                    var _branch = dbcontext.BranchMasters.Where(m => m.Bank_BranchCode == model.BankId && m.IsActive == true).FirstOrDefault();
                                    var _bank = _branch?.BankMaster;
                                    if (_bank != null && _bank.IsActive == true && _branch != null && _branch.IsActive == true)
                                    {
                                        var _Challan = dbcontext.ChallanMasters.FirstOrDefault(x => x.Challan_Id == model.ChallanNo && x.Is_Active == true);
                                        if (_Challan != null)
                                        {
                                            if (_Challan.BranchMaster.Bank_BranchCode.ToUpper() == model.BankId.ToUpper() && _Challan.BranchMaster.IsActive == true)
                                            {
                                                if (_Challan.TotalAmount == model.ChallanAmount)
                                                {
                                                    _ActionResponseVM.StatusCode = Convert.ToInt32(HttpStatusCode.OK);
                                                    _ActionResponseVM.Status = FMSConstant.STATUS_ACTIVE;
                                                    _ActionResponseVM.Message = "SUCCESS";
                                                }
                                                else
                                                {
                                                    _ActionResponseVM.StatusCode = Convert.ToInt32(HttpStatusCode.NotAcceptable);
                                                    _ActionResponseVM.Status = FMSConstant.STATUS_MISMATCH;
                                                    _ActionResponseVM.Message = "Amount: " + ValidationMessages.API_Mismatch;
                                                }
                                            }
                                            else
                                            {
                                                _ActionResponseVM.StatusCode = Convert.ToInt32(HttpStatusCode.NotAcceptable);
                                                _ActionResponseVM.Status = FMSConstant.STATUS_INVALID;
                                                _ActionResponseVM.Message = ValidationMessages.API_InvalidBank_Challan;
                                            }
                                        }
                                        else
                                        {
                                            _ActionResponseVM.StatusCode = Convert.ToInt32(HttpStatusCode.NotAcceptable);
                                            _ActionResponseVM.Status = FMSConstant.STATUS_NOT_FOUND;
                                            _ActionResponseVM.Message = ValidationMessages.API_ChallanNotFound;
                                        }
                                    }
                                    else
                                    {
                                        _ActionResponseVM.StatusCode = Convert.ToInt32(HttpStatusCode.NotAcceptable);
                                        _ActionResponseVM.Status = FMSConstant.STATUS_INACTIVE;
                                        _ActionResponseVM.Message = ValidationMessages.API_BankValid;
                                    }
                                }
                            }
                            else
                            {
                                _ActionResponseVM.StatusCode = Convert.ToInt32(HttpStatusCode.OK);
                                _ActionResponseVM.Status = FMSConstant.STATUS_ACTIVE;
                                _ActionResponseVM.Message = "SUCCESS";
                            }
                        }
                        else
                        {
                            _ActionResponseVM.StatusCode = Convert.ToInt32(HttpStatusCode.OK);
                            _ActionResponseVM.Status = FMSConstant.STATUS_ACTIVE;
                            _ActionResponseVM.Message = "SUCCESS";
                        }
                    }
                    else
                    {
                        _ActionResponseVM.StatusCode = Convert.ToInt32(HttpStatusCode.NotAcceptable);
                        _ActionResponseVM.Status = FMSConstant.STATUS_MISMATCH;
                        _ActionResponseVM.Message = "Challan No: This challan No doesn't exist.";
                    }
                }
                else
                {
                    _ActionResponseVM.StatusCode = Convert.ToInt32(HttpStatusCode.NotAcceptable);
                    _ActionResponseVM.Status = FMSConstant.STATUS_DUPLICATE;
                    _ActionResponseVM.Message = "Challan No: " + ValidationMessages.API_DuplicateReceipt;
                }

                return _ActionResponseVM;

            }
        }

        public ReceiptIncomeVM SaveChallanReceiptDetail(ReceiptIncomeVM apiReceipt)
        {
            using (var dbcontext = new NoidaFMSEntities())
            {
                int SlNo = 0;
                var newVoucherNo = string.Empty;
                var _ExTransactionNo = dbcontext.ReceiptIncomes.Where(r => r.SourceReferenceNo == apiReceipt.SourceReferenceNo && r.BankCode == apiReceipt.UserId).FirstOrDefault();
                if (_ExTransactionNo == null)
                {
                    var _ExReceipt = dbcontext.ReceiptIncomes.Where(xc => xc.ChallanNo == apiReceipt.ChallanNo && xc.CanEditReceipt).FirstOrDefault();
                    if (_ExReceipt == null)
                    {
                        var _bankUser = dbcontext.Bank_UserMaster.FirstOrDefault(x => x.UserName.ToUpper() == apiReceipt.BankId.ToUpper());
                        var challanMst = dbcontext.ChallanMasters.Where(m => m.Challan_Id == apiReceipt.ChallanNo).FirstOrDefault();
                        var challanDetails = dbcontext.ChallanTrans.Where(m => m.Challan_Master_Id.ToString() == apiReceipt.ChallanNo).ToList();
                        try
                        {
                            if (challanMst != null && challanDetails.Count > 0)
                            {
                                if (challanMst.TotalAmount == apiReceipt.ChallanAmount)
                                {
                                    //int? payTypeId = !string.IsNullOrEmpty(apiReceipt.PaymentReceiveType) ? dbcontext.Configurations.Where(m => m.ConfigType == configTypes.ModeOfPayment && m.ConfigText == apiReceipt.PaymentReceiveType).FirstOrDefault().ConfigurationId : 0;
                                    int? payTypeId = !string.IsNullOrEmpty(apiReceipt.PaymentReceiveType) ? dbcontext.BankPaymentModes.FirstOrDefault(c => c.ModeValue.ToUpper() == apiReceipt.PaymentReceiveType.ToUpper()).ConfigId : 68;
                                    var _FY = dbcontext.FinancialYears.Where(m => m.IsCurrentFinancialYear == true).FirstOrDefault();
                                    var fY = dbcontext.FinancialYears.Where(m => m.IsCurrentFinancialYear == true).FirstOrDefault().Id;
                                    var prefix = "RI-" + DateTime.Now.Year.ToString() + DateTime.Now.Month + DateTime.Now.Day + DateTime.Now.Hour + DateTime.Now.Minute;
                                    apiReceipt.VoucherNo = prefix + apiReceipt.ChallanNo;

                                    //Creating New Receipt
                                    var newReceipt = new ReceiptIncome();
                                    newReceipt.SourceReferenceNo = apiReceipt.SourceReferenceNo;
                                    newReceipt.SourceTypeId = 2;
                                    newReceipt.VoucherNo = apiReceipt.VoucherNo;
                                    newReceipt.VoucherDate = DateTime.Now;
                                    newReceipt.BankId = challanMst.Bank_Id;
                                    newReceipt.BankName = dbcontext.BankMasters.Where(m => m.bankId == challanMst.Bank_Id).FirstOrDefault().bankName;
                                    newReceipt.BankCode = dbcontext.BranchMasters.Where(m => m.branchId == challanMst.Branch_Id).FirstOrDefault().Bank_BranchCode;
                                    newReceipt.DepositeDate = apiReceipt.DepositeDate;
                                    newReceipt.Description = apiReceipt.Description;
                                    newReceipt.ChallanNo = apiReceipt.ChallanNo;
                                    newReceipt.ChallanAmount = challanMst.TotalAmount;

                                    if (challanMst.Department_Id != null && challanMst.Department_Id > 0)
                                    {
                                        newReceipt.DepartmentId = challanMst.Department_Id;
                                        var _Deparment = dbcontext.DepartmentMasters.Where(d => d.DepartmentId == challanMst.Department_Id).FirstOrDefault();
                                        if (_Deparment != null)
                                        {
                                            newReceipt.DepartmentName = _Deparment.DepartmentName;
                                        }
                                        else
                                        {
                                            newReceipt.DepartmentName = "OTHER";
                                        }
                                    }
                                    else
                                    {
                                        newReceipt.DepartmentId = 9;
                                        newReceipt.DepartmentName = "OTHER";
                                    }

                                    newReceipt.DepositorName = challanMst.Allottee;
                                    newReceipt.SectorId = challanMst.Sector_Id;
                                    newReceipt.SectorName = challanMst.Sector_Name;
                                    newReceipt.BlockId = challanMst.Block_Id;
                                    newReceipt.BlockName = challanMst.Block_Name;
                                    newReceipt.PlotName = challanMst.Plot_No;
                                    newReceipt.RegId = challanMst.Rid;
                                    newReceipt.GSTNo = challanMst.GST_No;
                                    newReceipt.ApplicantName = challanMst.Allottee;
                                    newReceipt.ApplicantAddress = challanMst.Address;
                                    newReceipt.FYCode = _FY.Id;
                                    newReceipt.FinancialYear = _FY.FYYearCode;
                                    newReceipt.CreatedOn = DateTime.Now;
                                    newReceipt.CreatedBy = (_bankUser != null && _bankUser.UserRefId != null) ? _bankUser.UserRefId : 0; //TO DO
                                    newReceipt.ClearanceDate = apiReceipt.ClearanceDate;
                                    newReceipt.CanEditReceipt = true;
                                    newReceipt.PaymentReceiveTypeId = payTypeId > 0 ? payTypeId : null;
                                    newReceipt.Description = "Through API";

                                    dbcontext.ReceiptIncomes.Add(newReceipt);

                                    var _BankBranch = dbcontext.BranchMasters.Where(m => m.branchId == challanMst.Branch_Id).FirstOrDefault();
                                    if (_BankBranch != null && _BankBranch.BranchLedgerId != null)
                                    {
                                        apiReceipt.BankLedgerId = (int)_BankBranch.BranchLedgerId;
                                    }
                                    else
                                    {
                                        apiReceipt.BankLedgerId = 1710;
                                    }

                                    List<AccountTransaction> AccountTransList = new List<AccountTransaction>();
                                    List<ReceiptIncomeDetail> reciptTransList = new List<ReceiptIncomeDetail>();
                                    AccountTransaction accTranBank = new AccountTransaction
                                    {
                                        VNo = apiReceipt.VoucherNo,
                                        VDate = DateTime.Now,
                                        GlCode = apiReceipt.BankLedgerId,
                                        DrAmt = challanMst.TotalAmount,
                                        LocalDrAmt = challanMst.TotalAmount,
                                        SNO = ++SlNo,
                                        FYId = _FY.Id,
                                        CreatedOn = DateTime.Now,
                                        DepartmentID = Convert.ToInt32(newReceipt.DepartmentId),
                                        PartyId = apiReceipt.LedgerId,
                                        TransactionType = FMSConstant.RECEIPT_INVOICE_PREFIX,
                                        Narration = "BankTrans",
                                        Remarks = "BankTrans"
                                    };
                                    AccountTransList.Add(accTranBank);
                                    foreach (var item in challanDetails)
                                    {
                                        var Sub_LedgerId = dbcontext.ReceiptSubHeadMsts.Where(m => m.ReceiptSubHeadId == item.Subhead_Id).FirstOrDefault().LedgerId;
                                        var LedgerDetails = dbcontext.COALedgerDetails.Where(m => m.LedgerId == Sub_LedgerId).FirstOrDefault();
                                        int? Primary_LedgerId = 0, Head_LedgerId = 0;
                                        if (LedgerDetails != null)
                                        {
                                            Primary_LedgerId = LedgerDetails.PrimaryAccountId;
                                            Head_LedgerId = LedgerDetails.AccountCategoryId;
                                        }
                                        ReceiptIncomeDetail receiptIncomeDetails = new ReceiptIncomeDetail();

                                        receiptIncomeDetails.ReceiptIncomeId = newReceipt.ReceiptIncomeId;
                                        receiptIncomeDetails.DepositHeadId = Head_LedgerId;
                                        //receiptIncomeDetails.LedgerId = Primary_LedgerId;
                                        receiptIncomeDetails.SubDepositHeadId = Sub_LedgerId;
                                        //receiptIncomeDetails.TaxableAmount = item.Amount;
                                        if (item.Subhead_Id == 622 || item.Subhead_Id == 633 || item.Subhead_Id == 635)
                                        {
                                            item.Amount = item.Amount == null ? 0 : (item.Amount < 0 ? item.Amount : decimal.Negate(item.Amount.Value));
                                        }
                                        receiptIncomeDetails.TaxableAmount = item.Amount;
                                        receiptIncomeDetails.SGSTPayableAmount = decimal.Zero;
                                        receiptIncomeDetails.CGSTPayableAmount = decimal.Zero;
                                        receiptIncomeDetails.IGSTPayableAmount = decimal.Zero;
                                        receiptIncomeDetails.IsActive = true;
                                        receiptIncomeDetails.ReceiptHeadId = item.Head_Id;
                                        receiptIncomeDetails.ReceiptSubheadId = item.Subhead_Id;

                                        reciptTransList.Add(receiptIncomeDetails);

                                        AccountTransaction acctran = new AccountTransaction
                                        {
                                            VNo = apiReceipt.VoucherNo,
                                            VDate = DateTime.Now,
                                            GlCode = (int)Sub_LedgerId,
                                            CrAmt = item.Amount,
                                            LocalCrAmt = item.Amount,
                                            SNO = ++SlNo,
                                            FYId = _FY.Id,
                                            CreatedOn = DateTime.Now,
                                            DepartmentID = Convert.ToInt32(newReceipt.DepartmentId),//apiReceipt.DepartmentId
                                            PartyId = apiReceipt.LedgerId,
                                            TransactionType = FMSConstant.RECEIPT_INVOICE_PREFIX
                                        };

                                        AccountTransList.Add(acctran);
                                    }
                                    dbcontext.ReceiptIncomeDetails.AddRange(reciptTransList);
                                    dbcontext.AccountTransactions.AddRange(AccountTransList);
                                    dbcontext.SaveChanges();

                                    apiReceipt.ReturnType = ReturnType.Success;
                                    apiReceipt.StatusMessage = "Challan No: " + apiReceipt.ChallanNo + ", Receipt Created Successfully.";
                                }
                                else
                                {
                                    apiReceipt.ReturnType = ReturnType.Mismatch;
                                    apiReceipt.StatusMessage = "Challan No: " + apiReceipt.ChallanNo + ", Total Amount mismatch.";
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            apiReceipt.ReturnType = ReturnType.Failed;
                            apiReceipt.StatusMessage = "Challan No: " + apiReceipt.ChallanNo + ",Throw exception. Message: " + ex.Message + "Stack Trace: " + ex.StackTrace;
                            return apiReceipt;
                            //throw ex;
                        }

                    }
                    else
                    {
                        apiReceipt.ReturnType = ReturnType.Exist;
                        apiReceipt.StatusMessage = "Challan No: " + apiReceipt.ChallanNo + ", Already Challan Receipt Exist.";
                    }
                }
                else
                {
                    apiReceipt.ReturnType = ReturnType.Duplicate;
                    apiReceipt.StatusMessage = "Duplicate Bank Transaction No.: " + apiReceipt.SourceReferenceNo;
                }
                return apiReceipt;
            }
        }

        public ActionResponseVM SaveDemandDraftChallanDetail(ReceiptIncomeVM receiptDetails)
        {
            var _result = new ActionResponseVM();
            using (var dbcontext = new NoidaFMSEntities())
            {
                var challan = dbcontext.ChallanMasters.Where(c => c.Challan_Id == receiptDetails.ChallanNo && c.Is_Active == true).FirstOrDefault();
                if (challan.TotalAmount == receiptDetails.ChallanAmount)
                {
                    var _demandDraft = dbcontext.Bank_DemandDraft.Where(x => x.ChallanId.ToString() == receiptDetails.ChallanNo && x.Is_Active == true).FirstOrDefault();
                    if (_demandDraft == null)
                    {
                        var _FY = dbcontext.FinancialYears.FirstOrDefault(x=>x.IsCurrentFinancialYear == true);
                        var _ddstatus = string.Empty;
                        if (receiptDetails.PaymentStatus == FMSConstant.BANK_PAYMENT_PENDING) _ddstatus = FMSConstant.STATUS_PENDING;
                        if (receiptDetails.PaymentStatus == FMSConstant.BANK_PAYMENT_CANCEL) _ddstatus = FMSConstant.STATUS_CANCEL;
                        if (receiptDetails.PaymentStatus == FMSConstant.BANK_PAYMENT_CLEAR) _ddstatus = FMSConstant.STATUS_CLEAR;
                        var dd = new Bank_DemandDraft
                        {
                            ChallanId = Convert.ToInt32(receiptDetails.ChallanNo),
                            Challan_Generate_Date = challan.Generate_Date,
                            BankCode = receiptDetails.UserId,
                            ChallanAmount = challan.TotalAmount,
                            CreatedDate = DateTime.Now,
                            DDStatus = _ddstatus,
                            DemandDraftNo = receiptDetails.SourceReferenceNo,
                            Depositedate = receiptDetails.DepositeDate,
                            ClearanceDate = receiptDetails.ClearanceDate,
                            PaymentMode = "DD",
                            Is_Active = true,
                            FinancialYear = _FY.FYYearCode
                        };
                        dbcontext.Bank_DemandDraft.Add(dd);
                        dbcontext.SaveChanges();
                        _result.Message = ValidationMessages.API_DDDeposit;
                        _result.StatusCode = 200;
                        _result.StatusId = ReturnType.Success;
                        _result.Status = FMSConstant.STATUS_ACTIVE;
                    }
                    else
                    {
                        if (receiptDetails.PaymentStatus == FMSConstant.BANK_PAYMENT_CANCEL)
                        {
                            _demandDraft.DDStatus = FMSConstant.STATUS_CANCEL;
                            _demandDraft.Is_Active = false;
                            _demandDraft.ModifiedDate = DateTime.Now;
                            _demandDraft.Reason = receiptDetails.OF2;

                            dbcontext.SaveChanges();

                            _result.Status = FMSConstant.STATUS_ACTIVE;
                            _result.Message = ValidationMessages.API_DDCancel;
                            _result.StatusCode = 200;
                            _result.StatusId = ReturnType.Success;
                        }
                        else if (receiptDetails.PaymentStatus == FMSConstant.BANK_PAYMENT_CLEAR)
                        {
                            _demandDraft.DDStatus = FMSConstant.STATUS_CLEAR;
                            _demandDraft.ModifiedDate = DateTime.Now;
                            _demandDraft.ClearanceDate = receiptDetails.ClearanceDate;

                            dbcontext.SaveChanges();

                            _result.Status = FMSConstant.STATUS_ACTIVE;
                            _result.Message = ValidationMessages.API_DDClear;
                            _result.StatusCode = 200;
                            _result.StatusId = ReturnType.Success;
                        }
                        else
                        {
                            //if (_demandDraft.DDStatus == BankPaymentStatus.ClearStatus) _result.Message = ValidationMessages.API_InvalidDD;
                            _result.Message = ValidationMessages.API_DuplicateDD;
                            _result.Status = FMSConstant.STATUS_INACTIVE;
                            _result.StatusCode = Convert.ToInt32(HttpStatusCode.ExpectationFailed);
                            _result.StatusId = ReturnType.Failed;
                        }
                    }
                }
                else
                {
                    _result.Status = FMSConstant.STATUS_INACTIVE;
                    _result.Message = "Amount: " + ValidationMessages.API_Mismatch;
                    _result.StatusCode = Convert.ToInt32(HttpStatusCode.ExpectationFailed);
                    _result.StatusId = ReturnType.Failed;
                }
                return _result;
            }
        }

        public List<string> GetDDAndChequePaymentModeList(string user)
        {
            List<string> paymentlist = new List<string>();
            using (var dbcontext = new NoidaFMSEntities())
            {
                paymentlist = (from pay in dbcontext.BankPaymentModes
                               where pay.BankCode == user && pay.IsActive == true && (pay.ConfigId == 72 || pay.ConfigId == 29)
                               select pay.ModeValue.Trim().ToUpper()).ToList();

                return paymentlist;
            }
        }

        public ApiResponseVM GetChallanValidityStatus(ApiResponseVM model)
        {
            using (var dbcontext = new NoidaFMSEntities())
            {
                var _challan = dbcontext.ChallanMasters.FirstOrDefault(x => x.Challan_Id.Trim() == model.ChallanNo.Trim());
                if (_challan != null)
                {
                    DateTime _challanDate = _challan.Created_Date.Value;
                    DateTime _expireDate = _challanDate.AddDays(30);
                    if (DateTime.Now > _expireDate)
                    {
                        model.StatusCode = 406;
                        model.StatusMessage = "Challan validity days expired.";
                    }
                    else
                    {
                        model.StatusCode = 200;
                        model.StatusMessage = "Challan is valid to receive payment.";
                    }
                }
                else
                {
                    model.StatusCode = 406;
                    model.StatusMessage = "Challan doesn't exist.";
                }
                return model;
            }
        }
    }
}
