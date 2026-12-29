using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using NST.Noida.ERP.FMS.Common;
using NST.Noida.ERP.FMS.Common.Constants;
using NST.Noida.ERP.FMS.Common.Enums;
using NST.Noida.ERP.FMS.Common.Helpers;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Service.Implementations;
using NST.Noida.ERP.FMS.ViewModel;
using NST.Noida.ERP.FMS.ViewModel.Payroll;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using static NST.Noida.ERP.FMS.ViewModel.DNSModuleNames;
//using ERPMODEL = NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
namespace NST.Noida.ERP.FMS.Service
{
    public class FMSSetupService : FMSService, IFMSSetupService
    {
        private ViewModel.User.CurrentUserDetail _LoginUser;
        private IFMSChartOfAccountService _fMSChartOfAccountService;
        public FMSSetupService(IFMSChartOfAccountService fMSChartOfAccountService)
        {
            _fMSChartOfAccountService = fMSChartOfAccountService;
            var _sessionProvider = new SessionProvider();
            _LoginUser = _sessionProvider.SessionCurrentUserDetail;
        }

        #region Document Numbering Scheme

        public DocumentNumberingSchemeVM GetDocumentNumberingSchemeDropDown()
        {
            var documentNumberingSchemeVM = new DocumentNumberingSchemeVM
            {
                ModuleList = mapper.Map<List<ConfigurationVM>>(_fMSUnitOfWork.ConfigurationRepository.GetAll(x => x.ConfigType == DropDownItems.DocumentNumberingModule.ToString())),
                StyleList = mapper.Map<List<ConfigurationVM>>(_fMSUnitOfWork.ConfigurationRepository.GetAll(x => x.ConfigType == DropDownItems.DocumentNumberingStyle.ToString())),
                DocModeList = mapper.Map<List<ConfigurationVM>>(_fMSUnitOfWork.ConfigurationRepository.GetAll(x => x.ConfigType == DropDownItems.DocumentNumberingType.ToString())),
                FinancialYearList = mapper.Map<List<FinancialYearVM>>(_fMSUnitOfWork.FinancialYearRepository.GetAll())
            };

            documentNumberingSchemeVM.ModuleList.ForEach(m => m.ConfigType = GetModuleNameCode(m.ConfigText));
            return documentNumberingSchemeVM;
        }

        public DocumentNumberingSchemeVM SaveDocumentNumberingScheme(DocumentNumberingSchemeVM documentNumberingSchemeVM, int userId)
        {
            var _documentNumberingSchemeVM = new DocumentNumberingSchemeVM();

            if (documentNumberingSchemeVM.Id > 0)
            {
                var data = GetByOptions<DocumentNumberingSchemeVM, DocumentNumberingScheme>(x => x.ModuleName == documentNumberingSchemeVM.ModuleName && x.FinancialYear == documentNumberingSchemeVM.FinancialYear && x.Id != documentNumberingSchemeVM.Id);
                if (data == null)
                {
                    UpdateDocumentNumberingScheme(documentNumberingSchemeVM, userId);
                }
                else { _documentNumberingSchemeVM.status = ReturnType.Exist; } // module already exists
            }
            else
            {
                //check module name is already exists or not
                var data = GetByOptions<DocumentNumberingSchemeVM, DocumentNumberingScheme>(x => x.ModuleName == documentNumberingSchemeVM.ModuleName && x.FinancialYear == documentNumberingSchemeVM.FinancialYear);
                if (data == null)
                {
                    documentNumberingSchemeVM.DocStartDate = System.DateTime.Now;
                    documentNumberingSchemeVM.DocEndDate = System.DateTime.Now.AddMonths(2);
                    AddDocumentNumberingScheme(documentNumberingSchemeVM, userId);
                }
                else { _documentNumberingSchemeVM.status = ReturnType.Exist; } // module already exists
            }

            Save();
            return _documentNumberingSchemeVM;
        }

        public DocumentNumberingSchemeVM GetDocumentNumberByModuleName(string ModuleName)
        {
            var documentNumbering = new DocumentNumberingSchemeVM();
            if (!string.IsNullOrEmpty(ModuleName))
            {
                //documentNumbering = GetByOptions<DocumentNumberingSchemeVM, DocumentNumberingScheme>(x => x.ModuleName == ModuleName && x.FinancialYear1.IsActive == true);
                documentNumbering = GetByOptions<DocumentNumberingSchemeVM, DocumentNumberingScheme>(x => x.ModuleName == ModuleName && x.FinancialYear1.IsCurrentFinancialYear == true);
                if (documentNumbering != null)
                {
                    if ((documentNumbering.DocCurrNo) == documentNumbering.DocEndNo)
                    {
                        documentNumbering.status = ReturnType.NotAvailable; // current number is equal to end number
                        return documentNumbering;
                    }

                    if (documentNumbering != null)
                        documentNumbering.DocumentNumber = GetDocumentNumber(documentNumbering);
                    else
                        documentNumbering.status = ReturnType.NotExist; // no data found
                }
            }
            return documentNumbering;
        }

        public DocumentNumberingSchemeVM GetVoucherNumberByModuleName(string moduleName, string vouchercode)
        {
            var documentNumbering = new DocumentNumberingSchemeVM();
            if (!string.IsNullOrEmpty(moduleName))
            {
                documentNumbering = GetByOptions<DocumentNumberingSchemeVM, DocumentNumberingScheme>(x => x.ModuleName == moduleName && x.FinancialYear1.IsActive == true);
                if (documentNumbering != null)
                {
                    var prefix = !string.IsNullOrEmpty(documentNumbering.DocPrefix) ? documentNumbering.DocPrefix : "VCR-";
                    var suffix = !string.IsNullOrEmpty(documentNumbering.DocSuffix) ? documentNumbering.DocSuffix : ("/" + DateTime.Now.Year.ToString(CultureInfo.CurrentCulture));
                    var leadingchar = !string.IsNullOrEmpty(documentNumbering.DocCharFill) ? documentNumbering.DocCharFill : "0";

                    if (!string.IsNullOrEmpty(vouchercode))
                    {
                        var voucherNumber = prefix + vouchercode.PadLeft(documentNumbering.DocBodyLen, Convert.ToChar(leadingchar, CultureInfo.CurrentCulture)) + suffix;
                        documentNumbering.DocumentNumber = voucherNumber;
                    }
                    else
                    {
                        if ((documentNumbering.DocCurrNo) == documentNumbering.DocEndNo)
                        {
                            documentNumbering.status = ReturnType.NotAvailable; // current number is equal to end number
                            return documentNumbering;
                        }
                        else
                        {
                            var currentNo = documentNumbering.DocCurrNo.ToString(CultureInfo.CurrentCulture);
                            var vouchernumber = prefix + currentNo.PadLeft(documentNumbering.DocBodyLen, Convert.ToChar(documentNumbering.DocCharFill, CultureInfo.CurrentCulture)) + suffix;
                            documentNumbering.DocumentNumber = vouchernumber;
                        }
                    }
                }
                else
                {
                    documentNumbering.status = ReturnType.NotExist; // no data found
                }
            }

            return documentNumbering;
        }

        public NomenclatureViewModel GetDocumentCodeByModuleName(string moduleName)
        {
            var _NomenclatureInfo = new NomenclatureViewModel();
            if (!string.IsNullOrEmpty(moduleName))
            {
                //string _order_type = moduleName == "ORDER_INVOICE" ? "WORKORDER_INVOICE" : moduleName;
                var _FY = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(x => x.IsCurrentFinancialYear == true);
                var _model = new NomenclatureViewModel();
                var _ExNomenclature = _fMSUnitOfWork.DbEntityContext.Set<NomenclatureInfo>().FirstOrDefault(d => d.ModuleName.ToUpper().Trim() == moduleName.ToUpper().Trim() && d.FinancialYear.Trim() == _FY.FYYearCode.Trim());
                //var _ExDocument = _fMSUnitOfWork.DbEntityContext.Set<DocumentNomenclature>().FirstOrDefault(d => d.ModuleName.Trim() == _order_type && d.FinancialYear.Trim() == _FY.FYYearCode.Trim());
                _NomenclatureInfo = mapper.Map<NomenclatureViewModel>(_ExNomenclature);
                if(_NomenclatureInfo != null)
                {
                    if ((_NomenclatureInfo.CurrentNo) == _NomenclatureInfo.EndingNo)
                    {
                        _NomenclatureInfo.Message = "Not Available";
                        return _NomenclatureInfo;
                    }
                    else
                    {
                        var _documentNo = string.Empty;
                        if (!string.IsNullOrEmpty(_NomenclatureInfo.Prefix))
                        {
                            _documentNo = _NomenclatureInfo.Prefix;
                        }
                        var currentNo = _NomenclatureInfo.CurrentNo.ToString();
                        //var currentNo = _ExDocument.CurrentNo.ToString();
                        if (!_NomenclatureInfo.IsNumeric)
                        {
                            if (_NomenclatureInfo.CharacterFill != null)
                            {
                                currentNo = currentNo.PadLeft(_NomenclatureInfo.BodyLength, Convert.ToChar(_NomenclatureInfo.CharacterFill));
                            }
                        }
                        _documentNo += currentNo;
                        if (!string.IsNullOrEmpty(_NomenclatureInfo.Suffix))
                        {
                            _documentNo += _NomenclatureInfo.Suffix;
                        }
                        _NomenclatureInfo.DocumentNo = _documentNo;
                        _NomenclatureInfo.Message = "SUCCESS";

                        //_ExDocument.CurrentNo++;
                        _ExNomenclature.CurrentNo++;
                        //_ExNomenclature.CurrentNo = _ExDocument.CurrentNo++;
                        _ExNomenclature.UDF01 = _documentNo;
                        _fMSUnitOfWork.DbEntityContext.SaveChanges();
                    }
                }
                else
                {
                    _NomenclatureInfo.Message = "Not Exist"; // no data found
                }
            }
            else
            {
                _NomenclatureInfo.Message = "Invalid Module Name";
            }

            return _NomenclatureInfo;
        }

        public NomenclatureViewModel GetNamingConventionCodeByModuleName(string moduleName)
        {
            var _NomenclatureInfo = new NomenclatureViewModel();
            if (!string.IsNullOrEmpty(moduleName))
            {
                var _FY = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(x => x.IsCurrentFinancialYear == true);
                var _ExNomenclature = _fMSUnitOfWork.DbEntityContext.Set<NomenclatureInfo>().FirstOrDefault(d => d.ModuleName.ToUpper().Trim() == moduleName.ToUpper().Trim() && d.FinancialYear.Trim() == _FY.FYYearCode.Trim());
                _NomenclatureInfo = mapper.Map<NomenclatureViewModel>(_ExNomenclature);
                if (_NomenclatureInfo != null)
                {
                    if ((_NomenclatureInfo.CurrentNo) == _NomenclatureInfo.EndingNo)
                    {
                        _NomenclatureInfo.Message = "Not Available";
                        return _NomenclatureInfo;
                    }
                    else
                    {
                        var _documentNo = string.Empty;
                        if (!string.IsNullOrEmpty(_NomenclatureInfo.Prefix))
                        {
                            _documentNo = _NomenclatureInfo.Prefix;
                        }
                        var currentNo = _NomenclatureInfo.CurrentNo.ToString();
                        if (!_NomenclatureInfo.IsNumeric)
                        {
                            if (_NomenclatureInfo.CharacterFill != null)
                            {
                                currentNo = currentNo.PadLeft(_NomenclatureInfo.BodyLength, Convert.ToChar(_NomenclatureInfo.CharacterFill));
                            }
                        }
                        _documentNo += currentNo;
                        if (!string.IsNullOrEmpty(_NomenclatureInfo.Suffix))
                        {
                            _documentNo += _NomenclatureInfo.Suffix;
                        }
                        _NomenclatureInfo.DocumentNo = _documentNo;
                        _NomenclatureInfo.Message = "SUCCESS";

                        _ExNomenclature.CurrentNo++;
                        _ExNomenclature.UDF01 = _documentNo;
                        _fMSUnitOfWork.DbEntityContext.SaveChanges();
                    }
                }
                else
                {
                    _NomenclatureInfo.Message = "Not Exist"; // no data found
                }
            }
            else
            {
                _NomenclatureInfo.Message = "Invalid Module Name";
            }

            return _NomenclatureInfo;
        }

        #region Autofunction
        public DocumentNumberingSchemeVM GetDocumentNumberByModuleNameAutofunction(string ModuleName, ref int CurrentNumbers)
        {
            var documentNumbering = new DocumentNumberingSchemeVM();

            if (!string.IsNullOrEmpty(ModuleName))
            {
                documentNumbering = GetByOptions<DocumentNumberingSchemeVM, DocumentNumberingScheme>(x => x.ModuleName == ModuleName && x.FinancialYear1.FYStartDate.Year == DateTime.Now.Year);


                if (documentNumbering != null)
                {
                    if (CurrentNumbers == 0) CurrentNumbers = documentNumbering.DocCurrNo;
                    int currentNumber = (int)CurrentNumbers;
                    documentNumbering.DocCurrNo = currentNumber;
                    if ((documentNumbering.DocCurrNo) == documentNumbering.DocEndNo)
                    {
                        documentNumbering.status = ReturnType.NotAvailable; // current number is equal to end number
                        return documentNumbering;
                    }

                    if (documentNumbering != null)
                    {
                        documentNumbering.DocumentNumber = GetDocumentNumberAutofunction(documentNumbering);
                        CurrentNumbers = currentNumber + 1;
                    }
                    else
                    {
                        documentNumbering.status = ReturnType.NotExist; // no data found
                    }
                }
            }
            return documentNumbering;
        }
        private string GetDocumentNumberAutofunction(DocumentNumberingSchemeVM documentNumberingSchemeVM)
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

        #endregion Autofunction


        public void UpdateDocumentNumberingScheme(DocumentNumberingSchemeVM documentNumberingSchemeVM, int userId)
        {
            documentNumberingSchemeVM.DocStartDate = System.DateTime.Now;
            documentNumberingSchemeVM.DocEndDate = System.DateTime.Now.AddMonths(2);
            var documentNumberingScheme = mapper.Map<DocumentNumberingScheme>(documentNumberingSchemeVM);
            _fMSUnitOfWork.SetupRepository.SaveDocumentNumberingScheme(documentNumberingScheme, userId);
        }

        #region Private Methods

        private void AddDocumentNumberingScheme(DocumentNumberingSchemeVM documentNumberingSchemeVM, int userId)
        {
            var documentNumberingScheme = mapper.Map<DocumentNumberingScheme>(documentNumberingSchemeVM);
            _fMSUnitOfWork.SetupRepository.SaveDocumentNumberingScheme(documentNumberingScheme, userId);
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
                    currentNo = currentNo.PadLeft(documentNumbering.DocBodyLen, Convert.ToChar(documentNumbering.DocCharFill));
                }
            }
            number += currentNo;
            if (!string.IsNullOrEmpty(documentNumbering.DocSuffix))
                number += documentNumbering.DocSuffix;

            return number;
        }

        private string GetModuleNameCode(string ModuleName)
        {
            var moduleNameCode = string.Empty;
            switch (ModuleName)
            {
                case DocumentModules.sReceiptIncome:
                    moduleNameCode = DocumentModules.ReceiptIncomeCode;
                    break;
                case DocumentModules.sExpenseVoucher:
                    moduleNameCode = DocumentModules.ExpenseVoucherCode;
                    break;
                case DocumentModules.sJournalVoucher:
                    moduleNameCode = DocumentModules.JournalVoucherCode;
                    break;
                case DocumentModules.sReceiptDue:
                    moduleNameCode = DocumentModules.ReceiptDueCode;
                    break;
                case DocumentModules.sPayment:
                    moduleNameCode = DocumentModules.PaymentCode;
                    break;
                case DocumentModules.sChequeIssueRTGS:
                    moduleNameCode = DocumentModules.ChequeIssueRTGSCode;
                    break;
                case DocumentModules.sWorkCodeBudgetTransfer:
                    moduleNameCode = DocumentModules.WorkCodeBudgetTransferCode;
                    break;
            }
            return moduleNameCode;
        }
        #endregion

        #endregion

        #region Party Master

        public PartyViewModel GetPartyInfoDetailById(PartyViewModel model)
        {
            var list = (from pat in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>()
                        let ptype = _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>().FirstOrDefault(c => c.ConfigId == pat.PartyTypeId && c.ConfigType.ToUpper() == "PARTY_TYPE")
                        let entity = _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>().FirstOrDefault(c => c.ConfigId == pat.EntityTypeId && c.ConfigType.ToUpper() == "ENTITY_TYPE")
                        where pat.PartyId == model.PartyId
                        select new PartyViewModel
                        {
                            PartyId = pat.PartyId,
                            PartyName = pat.PartyName,
                            PartyTypeId = pat.PartyTypeId,
                            PartyCode = pat.PartyCode,
                            LedgerName = pat.LedgerName,
                            IsActive = pat.IsActive,
                            BankName = pat.BankName,
                            BranchAddress = pat.BranchName,
                            IFSCode = pat.IFSCode,
                            AccountNo = pat.PartyAcno,
                            PAN = pat.PanNo,
                            GSTNo = pat.GSTNo,
                            PhoneNo = pat.PhoneNo,
                            MobileNo = pat.MobileNo,
                            Email = pat.EmailId,
                            PartyAddress = pat.PartyAddress,
                            CorrespondAddress = pat.CorrespondenceAddress,
                            TinTanNo = pat.TinTanNo,
                            ServiceTaxNo = pat.ServiceTaxNo,
                            EntityTypeId = pat.EntityTypeId,
                            EntityType = entity != null ? entity.ConfigValue : "",
                            AuthorizedSignatory = pat.AuthorizedSignatory,
                            //EmployeeId = pat.EmployeeId,
                            EmployeeCode = pat.EmployeeId,
                            GenderId = pat.Gender,
                            FatherName = pat.FatherName,
                            MotherName = pat.MotherName,
                            MaritalStatusId = pat.MaritalStatus,
                            AadhaarNo = pat.AadhaarNumber,
                            CreatedBy = pat.CreatedBy,
                            CreatedOn = pat.CreatedOn,
                            ModifiedBy = pat.ModifiedBy,
                            ModifiedOn = pat.ModifiedOn,
                            OrganizationId = pat.OrganizationId,
                            CategoryId = pat.CategoryID,
                            OccupationId = pat.OccupationID,
                            Religion = pat.Religion,
                            FaxNumber = pat.FaxNumber,
                            YearlyTurnover = pat.YearlyTurnover,
                            AnnualIncome = pat.AnnualIncome,
                            PartyType = ptype != null ? ptype.ConfigValue : "",
                            PartyNameAndCode = pat.PartyName + " [" + pat.PartyCode + "]",
                            IsBeneficiary = pat.IsBeneficiary,
                            BeneficiaryName = pat.BeneficiaryName,
                            BeneficiaryAddress = pat.BeneficiaryAddress,
                            BeneficiaryMobileNo = pat.BeneficiaryMobileNo,
                            BeneficiaryEmail = pat.BeneficiaryEmail,
                            BeneficiaryAccountNo = pat.BeneficiaryAccountNo,
                            BeneficiaryBank = pat.BeneficiaryBank,
                            BeneficiaryBankBranch = pat.BeneficiaryBankBranch,
                            BeneficiaryIFSC = pat.BeneficiaryIFSC,
                            BeneficiaryPAN = pat.BeneficiaryPAN,
                            BeneficiaryGSTNo = pat.BeneficiaryGSTNo
                        }).FirstOrDefault();
            return null;
        }

        public PartyMasterVM SaveParty_Old(PartyMasterVM PartyMasterVM, int userId)
        {
            var _PartyMasterVM = new PartyMasterVM();
            PartyMasterVM.IsActive = true;
            if (PartyMasterVM.PartyId > 0)
            {
                //var data = _fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.PartyName == PartyMasterVM.PartyName && x.PartyTypeId == PartyMasterVM.PartyTypeId && x.PartyId != PartyMasterVM.PartyId && x.IsActive == true);
                var data = _fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.PartyCode == PartyMasterVM.PartyCode && x.PartyTypeId == PartyMasterVM.PartyTypeId && x.PartyId != PartyMasterVM.PartyId && x.IsActive == true);
                //var data = _fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.PartyId == PartyMasterVM.PartyId && x.IsActive == true);
                if (data == null)
                {
                    if (!string.IsNullOrEmpty(PartyMasterVM.PartyAcno))
                    {
                        data = _fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.PartyAcno == PartyMasterVM.PartyAcno && x.PartyId != PartyMasterVM.PartyId);
                        if (data != null)
                        {
                            _PartyMasterVM.Status = ReturnType.Exist;
                            _PartyMasterVM.ErrorMsg = ValidationMessages.AccountNoExists;//ValidationMessages.GSTAlreadyExists
                            return _PartyMasterVM;
                        }
                    }
                    //if (!string.IsNullOrEmpty(PartyMasterVM.MobileNo))
                    //{
                    //    data = _fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.MobileNo == PartyMasterVM.MobileNo && x.PartyId != PartyMasterVM.PartyId);
                    //    if (data != null)
                    //    {
                    //        _PartyMasterVM.Status = ReturnType.Exist;
                    //        _PartyMasterVM.ErrorMsg = ValidationMessages.MobileAlreadyExists;
                    //        return _PartyMasterVM;
                    //    }
                    //}

                    var partyMasterDetails = mapper.Map<PartyMaster>(PartyMasterVM);
                    _fMSUnitOfWork.SetupRepository.SaveParty(partyMasterDetails, userId);


                }
                else // party code already exists
                {
                    _PartyMasterVM.Status = ReturnType.Exist;
                    _PartyMasterVM.ErrorMsg = ValidationMessages.PartyCodeExists;
                    return _PartyMasterVM;
                }
            }
            else
            {
                //check party name against party type is already exists or not
                var data = _fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.PartyTypeId == PartyMasterVM.PartyTypeId && x.IsActive == true && x.PartyCode == PartyMasterVM.PartyCode);
                if (data == null)
                {
                    //if (!string.IsNullOrEmpty(PartyMasterVM.PhoneNo))
                    //{
                    //    data = _fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.PhoneNo == PartyMasterVM.PhoneNo);
                    //    if (data != null)
                    //    {
                    //        _PartyMasterVM.Status = ReturnType.Exist;
                    //        _PartyMasterVM.ErrorMsg = ValidationMessages.MobileAlreadyExists;
                    //        return _PartyMasterVM;
                    //    }
                    //}
                    //if (!string.IsNullOrEmpty(PartyMasterVM.MobileNo))
                    //{
                    //    data = _fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.MobileNo == PartyMasterVM.MobileNo);
                    //    if (data != null)
                    //    {
                    //        _PartyMasterVM.Status = ReturnType.Exist;
                    //        _PartyMasterVM.ErrorMsg = ValidationMessages.MobileAlreadyExists;
                    //        return _PartyMasterVM;
                    //    }
                    //}
                    if (!string.IsNullOrEmpty(PartyMasterVM.PanNo))
                    {
                        data = _fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.PanNo == PartyMasterVM.PanNo);
                        if (data != null)
                        {
                            _PartyMasterVM.Status = ReturnType.Exist;
                            _PartyMasterVM.ErrorMsg = ValidationMessages.PanAlreadyExists;
                            return _PartyMasterVM;
                        }
                    }
                    if (!string.IsNullOrEmpty(PartyMasterVM.TinTanNo))
                    {
                        data = _fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.TinTanNo == PartyMasterVM.TinTanNo);
                        if (data != null)
                        {
                            _PartyMasterVM.Status = ReturnType.Exist;
                            _PartyMasterVM.ErrorMsg = ValidationMessages.TinTanAlreadyExists;
                            return _PartyMasterVM;
                        }
                    }
                    if (!string.IsNullOrEmpty(PartyMasterVM.ServiceTaxNo))
                    {
                        data = _fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.ServiceTaxNo == PartyMasterVM.ServiceTaxNo);
                        if (data != null)
                        {
                            _PartyMasterVM.Status = ReturnType.Exist;
                            _PartyMasterVM.ErrorMsg = ValidationMessages.ServiceTaxAlreadyExists;
                            return _PartyMasterVM;
                        }
                    }
                    if (!string.IsNullOrEmpty(PartyMasterVM.GSTNo))
                    {
                        data = _fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.GSTNo == PartyMasterVM.GSTNo);
                        if (data != null)
                        {
                            _PartyMasterVM.Status = ReturnType.Exist;
                            _PartyMasterVM.ErrorMsg = ValidationMessages.GSTAlreadyExists;
                            return _PartyMasterVM;
                        }
                    }

                    if (!string.IsNullOrEmpty(PartyMasterVM.PartyAcno))
                    {
                        data = _fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.PartyAcno == PartyMasterVM.PartyAcno);
                        if (data != null)
                        {
                            _PartyMasterVM.Status = ReturnType.Exist;
                            _PartyMasterVM.ErrorMsg = ValidationMessages.AccountNoExists;//ValidationMessages.GSTAlreadyExists
                            return _PartyMasterVM;
                        }
                    }

                    if (data == null)
                    {
                        if (PartyMasterVM.IsLedgerId)
                        {
                            int accountCategoryId = PartyMasterVM.AccountCategoryId != null ? (int)PartyMasterVM.AccountCategoryId : 0,
                          AccountHeadId = PartyMasterVM.AccountHeadId != null ? (int)PartyMasterVM.AccountHeadId : 0,
                          primaryAccountId = PartyMasterVM.PrimaryAccountId != null ? (int)PartyMasterVM.PrimaryAccountId : 0,
                          intermediateId = 0,
                          divisionalAccountId = 0,
                          OpeningBalance = 0;
                            string intermediate = PartyMasterVM.LedgerName, description = string.Empty, primaryAccount = string.Empty, divisionalAccount = string.Empty, AccountHead = string.Empty;

                            object[] parameters = { accountCategoryId, AccountHead, AccountHeadId, primaryAccount, primaryAccountId, intermediate, intermediateId, divisionalAccount, divisionalAccountId, OpeningBalance, description };

                            var _coaDetails = _fMSUnitOfWork.COALedgerDetailGetDataRepository.GetByOptions(m => m.AccountTypeId == FMSConstant.ACCOUNT_TYPE_INTERMEDIATE && m.LedgerName.ToLower() == PartyMasterVM.LedgerName.ToLower());
                            if (_coaDetails == null)
                            {
                                var sp_result = _fMSChartOfAccountService.Callusp_mapLedger(parameters);
                                if (sp_result != null)
                                {
                                    if (sp_result.IsSuccess == 1)
                                    {
                                        var details = _fMSUnitOfWork.COALedgerDetailGetDataRepository.GetByOptions(m => m.AccountTypeId == FMSConstant.ACCOUNT_TYPE_INTERMEDIATE && m.LedgerName.ToLower() == PartyMasterVM.LedgerName.ToLower());
                                        if (details != null)
                                        {
                                            PartyMasterVM.LedgerId = details.LedgerId;
                                        }
                                    }
                                }
                                else  // party name  already exists
                                {
                                    _PartyMasterVM.Status = ReturnType.Exist;
                                    return _PartyMasterVM;
                                }
                            }
                        }

                        var partyMasterDetails = mapper.Map<PartyMaster>(PartyMasterVM);
                        //PartyMasterVM.COALedgerDetail = null;
                        _fMSUnitOfWork.SetupRepository.SaveParty(partyMasterDetails, userId);

                    }
                }
                else
                {
                    _PartyMasterVM.Status = ReturnType.Exist;
                    _PartyMasterVM.ErrorMsg = ValidationMessages.PartyCodeExists;
                    return _PartyMasterVM;
                }
            }
            _fMSUnitOfWork.Save();
            return _PartyMasterVM;
        }

        //public PartyMasterVM SaveParty(PartyMasterVM PartyMasterVM, int userId)
        //{
        //    var _PartyMasterVM = new PartyMasterVM();
        //    PartyMasterVM.IsActive = true;
        //    if (PartyMasterVM.PartyId > 0)
        //    {
        //        //var data = _fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.PartyName == PartyMasterVM.PartyName && x.PartyTypeId == PartyMasterVM.PartyTypeId && x.PartyId != PartyMasterVM.PartyId && x.IsActive == true);
        //        var data = _fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.PartyCode == PartyMasterVM.PartyCode && x.PartyTypeId == PartyMasterVM.PartyTypeId && x.PartyId != PartyMasterVM.PartyId && x.IsActive == true);
        //        //var data = _fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.PartyId == PartyMasterVM.PartyId && x.IsActive == true);
        //        if (data == null)
        //        {
        //            if (!string.IsNullOrEmpty(PartyMasterVM.PartyAcno))
        //            {
        //                data = _fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.PartyAcno == PartyMasterVM.PartyAcno && x.PartyId != PartyMasterVM.PartyId);
        //                if (data != null)
        //                {
        //                    _PartyMasterVM.Status = ReturnType.Exist;
        //                    _PartyMasterVM.ErrorMsg = ValidationMessages.AccountNoExists;//ValidationMessages.GSTAlreadyExists
        //                    return _PartyMasterVM;
        //                }
        //            }

        //            var partyMasterDetails = mapper.Map<PartyMaster>(PartyMasterVM);
        //            _fMSUnitOfWork.SetupRepository.SaveParty(partyMasterDetails, userId);
        //            _fMSUnitOfWork.Save();

        //        }
        //        else // party code already exists
        //        {
        //            _PartyMasterVM.Status = ReturnType.Exist;
        //            _PartyMasterVM.ErrorMsg = ValidationMessages.PartyCodeExists;
        //            return _PartyMasterVM;
        //        }
        //    }
        //    else
        //    {
        //        if (PartyMasterVM.PartyTypeId == 28)
        //        {
        //            var partyDetails = _fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.IsActive == true && x.PartyCode == PartyMasterVM.PartyCode);
        //            if (partyDetails != null)
        //            {
        //                _PartyMasterVM.Status = ReturnType.Exist;
        //                return _PartyMasterVM;
        //            }
        //        }
        //        //else
        //        //{

        //        //}
        //        var data = new PartyMaster();
        //        if (!string.IsNullOrEmpty(PartyMasterVM.PanNo))
        //        {
        //            data = _fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.PanNo == PartyMasterVM.PanNo);
        //            if (data != null)
        //            {
        //                _PartyMasterVM.Status = ReturnType.Exist;
        //                _PartyMasterVM.ErrorMsg = ValidationMessages.PanAlreadyExists;
        //                return _PartyMasterVM;
        //            }
        //        }
        //        if (!string.IsNullOrEmpty(PartyMasterVM.TinTanNo))
        //        {
        //            data = _fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.TinTanNo == PartyMasterVM.TinTanNo);
        //            if (data != null)
        //            {
        //                _PartyMasterVM.Status = ReturnType.Exist;
        //                _PartyMasterVM.ErrorMsg = ValidationMessages.TinTanAlreadyExists;
        //                return _PartyMasterVM;
        //            }
        //        }
        //        if (!string.IsNullOrEmpty(PartyMasterVM.ServiceTaxNo))
        //        {
        //            data = _fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.ServiceTaxNo == PartyMasterVM.ServiceTaxNo);
        //            if (data != null)
        //            {
        //                _PartyMasterVM.Status = ReturnType.Exist;
        //                _PartyMasterVM.ErrorMsg = ValidationMessages.ServiceTaxAlreadyExists;
        //                return _PartyMasterVM;
        //            }
        //        }
        //        if (!string.IsNullOrEmpty(PartyMasterVM.GSTNo))
        //        {
        //            data = _fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.GSTNo == PartyMasterVM.GSTNo);
        //            if (data != null)
        //            {
        //                _PartyMasterVM.Status = ReturnType.Exist;
        //                _PartyMasterVM.ErrorMsg = ValidationMessages.GSTAlreadyExists;
        //                return _PartyMasterVM;
        //            }
        //        }

        //        if (!string.IsNullOrEmpty(PartyMasterVM.PartyAcno))
        //        {
        //            data = _fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.PartyAcno == PartyMasterVM.PartyAcno);
        //            if (data != null)
        //            {
        //                _PartyMasterVM.Status = ReturnType.Exist;
        //                _PartyMasterVM.ErrorMsg = ValidationMessages.AccountNoExists;//ValidationMessages.GSTAlreadyExists
        //                return _PartyMasterVM;
        //            }
        //        }

        //        if (PartyMasterVM.IsLedgerId)
        //        {
        //            int accountCategoryId = PartyMasterVM.AccountCategoryId != null ? (int)PartyMasterVM.AccountCategoryId : 0,
        //          AccountHeadId = PartyMasterVM.AccountHeadId != null ? (int)PartyMasterVM.AccountHeadId : 0,
        //          primaryAccountId = PartyMasterVM.PrimaryAccountId != null ? (int)PartyMasterVM.PrimaryAccountId : 0,
        //          intermediateId = PartyLegerMapIds.intermediateId,
        //          divisionalAccountId = 0,
        //          OpeningBalance = 0;
        //            string intermediate = PartyMasterVM.LedgerName, description = string.Empty, primaryAccount = string.Empty, divisionalAccount = string.Empty, AccountHead = string.Empty;

        //            object[] parameters = { accountCategoryId, AccountHead, AccountHeadId, primaryAccount, primaryAccountId, intermediate, intermediateId, divisionalAccount, divisionalAccountId, OpeningBalance, description };

        //            var _coaDetails = _fMSUnitOfWork.COALedgerDetailGetDataRepository.GetByOptions(m => m.AccountTypeId == (int)Common.Enums.COAAccountType.IntermediateAccount && m.LedgerName.ToLower() == PartyMasterVM.LedgerName.ToLower());
        //            if (_coaDetails == null)
        //            {
        //                var sp_result = _fMSChartOfAccountService.Callusp_mapLedger(parameters);
        //                if (sp_result != null)
        //                {
        //                    if (sp_result.IsSuccess == 1)
        //                    {
        //                        var details = _fMSUnitOfWork.COALedgerDetailGetDataRepository.GetByOptions(m => m.AccountTypeId == (int)Common.Enums.COAAccountType.IntermediateAccount && m.LedgerName.ToLower() == PartyMasterVM.LedgerName.ToLower());
        //                        if (details != null)
        //                        {
        //                            PartyMasterVM.LedgerId = details.LedgerId;
        //                        }
        //                    }
        //                }
        //                else  // party name  already exists
        //                {
        //                    _PartyMasterVM.Status = ReturnType.Exist;
        //                    return _PartyMasterVM;
        //                }
        //            }
        //        }

        //        var partyMasterDetails = mapper.Map<PartyMaster>(PartyMasterVM);
        //        PartyMasterVM.COALedgerDetail = null;
        //        _fMSUnitOfWork.SetupRepository.SaveParty(partyMasterDetails, userId);

        //        _fMSUnitOfWork.Save();
        //        var party = _fMSUnitOfWork.SetupRepository.GetPartyCodeByPartyId(partyMasterDetails.PartyId);
        //        _PartyMasterVM.PartyCode = party.PartyCode;
        //    }

        //    return _PartyMasterVM;
        //}

        public PartyMasterVM SaveParty(PartyMasterVM model, int userId)
        {
            model.IsActive = true;
            if (model.PartyId > 0)
            {
                var data = _fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.PartyCode == model.PartyCode && x.PartyTypeId == model.PartyTypeId && x.PartyId != model.PartyId);

                if (data == null)
                {
                    if (!string.IsNullOrEmpty(model.PartyAcno))
                    {
                        data = _fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.PartyAcno == model.PartyAcno && x.PartyId != model.PartyId);
                        if (data != null)
                        {
                            model.Status = FMSConstant.RESPONSE_EXIST; //ReturnType.Exist;
                            model.ErrorMsg = ValidationMessages.AccountNoExists;//ValidationMessages.GSTAlreadyExists
                            model.Message = "FAILED";
                            return model;
                        }
                    }

                    var partyMasterDetails = mapper.Map<PartyMaster>(model);
                    _fMSUnitOfWork.SetupRepository.SaveParty(partyMasterDetails, userId);
                    _fMSUnitOfWork.Save();

                    model.Status = FMSConstant.RESPONSE_SAVED; //ReturnType.Saved;
                    model.ErrorMsg = ValidationMessages.Saved;
                    model.Message = "SUCCESS";
                    return model;
                }
                else // party code already exists
                {
                    model.Status = FMSConstant.RESPONSE_EXIST; //ReturnType.Exist;
                    model.ErrorMsg = ValidationMessages.PartyCodeExists;
                    model.Message = "FAILED";
                    return model;
                }
            }
            else
            {
                var data = new PartyMaster();
                if (!string.IsNullOrEmpty(model.PanNo))
                {
                    data = _fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.PanNo == model.PanNo);
                    if (data != null)
                    {
                        model.Status = FMSConstant.RESPONSE_EXIST; //ReturnType.Exist;
                        model.ErrorMsg = ValidationMessages.PanAlreadyExists;
                        model.Message = "FAILED";
                        return model;
                    }
                }
                if (!string.IsNullOrEmpty(model.GSTNo))
                {
                    data = _fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.GSTNo == model.GSTNo);
                    if (data != null)
                    {
                        model.Status = FMSConstant.RESPONSE_EXIST; //ReturnType.Exist;
                        model.ErrorMsg = ValidationMessages.GSTAlreadyExists;
                        model.Message = "FAILED";
                        return model;
                    }
                }
                if (!string.IsNullOrEmpty(model.PartyAcno))
                {
                    data = _fMSUnitOfWork.PartyMasterRepository.GetByOptions(x => x.PartyAcno == model.PartyAcno);
                    if (data != null)
                    {
                        model.Status = FMSConstant.RESPONSE_EXIST; //ReturnType.Exist;
                        model.ErrorMsg = ValidationMessages.AccountNoExists;
                        model.Message = "FAILED";
                        return model;
                    }
                }


                var partyMasterDetails = mapper.Map<PartyMaster>(model);
                
                _fMSUnitOfWork.SetupRepository.SaveParty(partyMasterDetails, userId);

                _fMSUnitOfWork.Save();
                var party = _fMSUnitOfWork.SetupRepository.GetPartyCodeByPartyId(partyMasterDetails.PartyId);
                model.PartyCode = party.PartyCode;
                model.Status = FMSConstant.RESPONSE_SAVED; //ReturnType.Saved;
                model.Message = "SUCCESS";
                model.ErrorMsg = ValidationMessages.Saved;
            }

            return model;
        }

        public PartyMasterVM GetPartyById(int id)
        {
            //return mapper.Map<PartyMasterVM>(_fMSUnitOfWork.PartyMasterRepository.GetByOptions(xc => xc.PartyId == id, "COALedgerDetail"));
            var _Party = mapper.Map<PartyMasterVM>(_fMSUnitOfWork.PartyMasterRepository.GetByOptions(xc => xc.PartyId == id));
            if(_Party != null)
            {
                _Party.PartyTypeName = _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>().FirstOrDefault(x => x.ConfigType == "PARTY_TYPE" && x.ConfigId == _Party.PartyTypeId).ConfigValue;
                _Party.EntityType = _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>().FirstOrDefault(x => x.ConfigType == "ENTITY_TYPE" && x.ConfigId == _Party.EntityTypeId).ConfigValue;
            }
            return _Party;
        }

        #region Private Methods

        private PartyMasterVM AddParty(PartyMasterVM partyMasterVM, int userId)
        {
            return Add<PartyMasterVM, PartyMaster>(partyMasterVM, userId);
        }

        private PartyMasterVM UpdateParty(PartyMasterVM partyMasterVM, int userId)
        {
            return Update<PartyMasterVM, PartyMaster>(partyMasterVM, userId);
        }

        #endregion

        #endregion

        #region Bank and Branch
        public DataSourceResult GetBankListAsDataSource(DataSourceRequest request, BankAccountViewModel model)
        {
            if(_LoginUser.UserID == 1613)
            {
                var list = (from bk in _fMSUnitOfWork.DbEntityContext.Set<BankMaster>()
                            where model.BankId == null || bk.bankId == model.BankId
                            select new BankAccountViewModel
                            {
                                BankId = bk.bankId,
                                BankName = bk.bankName,
                                IsBankActive = bk.IsActive,
                                IsAccountOnline = bk.Is_Online,
                                IsAccountOffline = bk.Is_Offline,
                                IsNGTAccount = bk.Is_NGT
                            });
                return list?.ToDataSourceResult(request);
            }
            else
            {
                var list = (from bk in _fMSUnitOfWork.DbEntityContext.Set<BankMaster>()
                            where bk.IsActive == true && (model.BankId == null || bk.bankId == model.BankId)
                            select new BankAccountViewModel
                            {
                                BankId = bk.bankId,
                                BankName = bk.bankName,
                                IsBankActive = bk.IsActive,
                                IsAccountOnline = bk.Is_Online,
                                IsAccountOffline = bk.Is_Offline,
                                IsNGTAccount = bk.Is_NGT
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetBranchAccountListAsDataSource(DataSourceRequest request, BankAccountViewModel model)
        {
            var list = (from br in _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>()
                        join bk in _fMSUnitOfWork.DbEntityContext.Set<BankMaster>() on br.bankId equals bk.bankId
                        where br.bankId == model.BankId
                        && (model.BranchId == null || br.branchId == model.BranchId)
                        select new BankAccountViewModel
                        {
                            BankId = br.bankId,
                            BankName = bk.bankName,
                            BankType = bk.BankType,
                            IsBankActive = bk.IsActive,
                            BranchId = br.branchId,
                            BranchAddress = br.branchName,
                            BranchType = br.BranchType,
                            IsBranchActive = br.IsActive,
                            BranchLedgerId = br.BranchLedgerId,
                            BankAccountCode = br.Bank_BranchCode,
                            AccountNo = br.accountNumber,
                            IFSC = br.IFSCcode,
                            FixedAccountNo = br.FixedAccountNumber,
                            IsNGTAccount = br.Is_NGT,
                            IsAccountOffline = br.IsAccountOffline,
                            IsAccountOnline = br.IsAccountOnline,
                            IsChallanAccount = br.IsChallanAccount,
                            IsCreditAccount = br.IsCreditAccount,
                            IsDebitAccount = br.IsDebitAccount,
                            OfflineChallanText = br.OfflineChallanText,
                            OnlineChallanText = br.OnlineChallanText,
                            UserRefId = _LoginUser.UserID
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetBankAccountListAsDataSource(DataSourceRequest request, BankAccountViewModel model)
        {
            if(_LoginUser.UserID == 1613)
            {
                var list = (from br in _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>()
                            join bk in _fMSUnitOfWork.DbEntityContext.Set<BankMaster>() on br.bankId equals bk.bankId
                            where (model.BankId == null || br.bankId == model.BankId)
                            && (model.BranchId == null || br.branchId == model.BranchId)
                            select new BankAccountViewModel
                            {
                                BankId = br.bankId,
                                BankName = bk.bankName,
                                BankType = bk.BankType,
                                IsBankActive = bk.IsActive,
                                BranchId = br.branchId,
                                BranchAddress = br.branchName,
                                BranchType = br.BranchType,
                                IsBranchActive = br.IsActive,
                                BranchLedgerId = br.BranchLedgerId,
                                BankAccountCode = br.Bank_BranchCode,
                                AccountNo = br.accountNumber,
                                IFSC = br.IFSCcode,
                                FixedAccountNo = br.FixedAccountNumber,
                                IsNGTAccount = br.Is_NGT,
                                IsAccountOffline = br.IsAccountOffline,
                                IsAccountOnline = br.IsAccountOnline,
                                IsChallanAccount = br.IsChallanAccount,
                                IsCreditAccount = br.IsCreditAccount,
                                IsDebitAccount = br.IsDebitAccount,
                                OfflineChallanText = br.OfflineChallanText,
                                OnlineChallanText = br.OnlineChallanText,
                                UserRefId = _LoginUser.UserID
                            });
                return list?.ToDataSourceResult(request);
            }
            else
            {
                var list = (from br in _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>()
                            join bk in _fMSUnitOfWork.DbEntityContext.Set<BankMaster>() on br.bankId equals bk.bankId
                            where br.IsActive==true && bk.IsActive == true 
                            && (model.BankId == null || br.bankId == model.BankId)
                            && (model.BranchId == null || br.branchId == model.BranchId)
                            select new BankAccountViewModel
                            {
                                BankId = br.bankId,
                                BankName = bk.bankName,
                                BankType = bk.BankType,
                                IsBankActive = bk.IsActive,
                                BranchId = br.branchId,
                                BranchAddress = br.branchName,
                                BranchType = br.BranchType,
                                IsBranchActive = br.IsActive,
                                BranchLedgerId = br.BranchLedgerId,
                                BankAccountCode = br.Bank_BranchCode,
                                AccountNo = br.accountNumber,
                                IFSC = br.IFSCcode,
                                FixedAccountNo = br.FixedAccountNumber,
                                IsNGTAccount = br.Is_NGT,
                                IsAccountOffline = br.IsAccountOffline,
                                IsAccountOnline = br.IsAccountOnline,
                                IsChallanAccount = br.IsChallanAccount,
                                IsCreditAccount = br.IsCreditAccount,
                                IsDebitAccount = br.IsDebitAccount,
                                OfflineChallanText = br.OfflineChallanText,
                                OnlineChallanText = br.OnlineChallanText,
                                UserRefId = _LoginUser.UserID
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public ActionResponseVM SaveBankAccountData(BankAccountVM bankAccountDataVM, BankLedgerIds bankLedgerIds, int UserId)
        {
            var IsSaved = true;
            var _error = new ActionResponseVM();
            var bankMasterDataVM = new BankMasterVM();
            var branchMasterDataVM = new BranchMasterVM();
            var branchMasterData_Ledger = new BranchMaster();
            int n;

            // Bank save from here
            bool isNumeric_bank = int.TryParse(bankAccountDataVM.Bank_NameId, out n);
            if (isNumeric_bank)
            {
                var _bank = _fMSUnitOfWork.BankMasterRepository.GetByOptions(m => m.bankName.ToLower() == bankAccountDataVM.BankName.ToLower() && m.bankId != n);
                if (_bank == null)
                {
                    bankMasterDataVM.bankId = n;
                    branchMasterDataVM.bankId = n;
                    bankMasterDataVM.bankName = bankAccountDataVM.BankName;
                    bankMasterDataVM.IsActive = true;
                }
                else
                {
                    _error.Status = ReturnType.Exist.ToString();
                    _error.Message = ValidationMessages.DuplicateBank;
                    return _error;
                }
            }
            else
            {
                var _bank = _fMSUnitOfWork.BankMasterRepository.GetByOptions(m => m.bankName.ToLower() == bankAccountDataVM.Bank_NameId.ToLower());
                if (_bank == null)
                {
                    bankMasterDataVM.IsActive = true;
                    bankMasterDataVM.bankName = bankAccountDataVM.Bank_NameId;
                    var bankMasterData = mapper.Map<BankMaster>(bankMasterDataVM);
                    _fMSUnitOfWork.SetupRepository.SaveBank(bankMasterData, UserId);

                    _fMSUnitOfWork.Save();
                    bankMasterDataVM.bankId = bankMasterData.bankId;
                }
                else
                {
                    _error.Status = ReturnType.Exist.ToString();
                    _error.Message = ValidationMessages.DuplicateBank;
                    return _error;
                }
            }

            // Branch Save from here
            if (!string.IsNullOrEmpty(bankAccountDataVM.Branch_NameId))
            {
                bool isNumeric_branch = int.TryParse(bankAccountDataVM.Branch_NameId, out n);
                if (isNumeric_branch)
                {
                    var _branch = _fMSUnitOfWork.BranchMasterRepository.GetByOptions(m => m.Bank_BranchCode.ToLower() == bankAccountDataVM.Bank_BranchCode.ToLower() && m.branchId != n);
                    if (_branch == null)
                    {
                        branchMasterDataVM.branchId = n;
                        branchMasterDataVM.branchName = bankAccountDataVM.BranchName;
                        branchMasterDataVM.IsActive = bankAccountDataVM.IsActive;
                    }
                    else
                    {
                        _error.Status = ReturnType.Exist.ToString();
                        _error.Message = ValidationMessages.DuplicateBranch;
                        return _error;
                    }
                }
                else
                {
                    var _branch = _fMSUnitOfWork.BranchMasterRepository.GetByOptions(m => m.Bank_BranchCode.ToLower() == bankAccountDataVM.Bank_BranchCode.ToLower());
                    if (_branch == null)
                    {
                        branchMasterDataVM.branchName = bankAccountDataVM.Branch_NameId;
                        branchMasterDataVM.IsActive = bankAccountDataVM.IsActive;
                    }
                    else
                    {
                        _error.Status = ReturnType.Exist.ToString();
                        _error.Message = ValidationMessages.DuplicateBranch;
                        return _error;
                    }
                }

                branchMasterDataVM.accountNumber = bankAccountDataVM.AccountNum;
                branchMasterDataVM.IFSCcode = bankAccountDataVM.IFSCCode;
                branchMasterDataVM.Bank_BranchCode = bankAccountDataVM.Bank_BranchCode;
                branchMasterDataVM.bankId = bankMasterDataVM.bankId;

                var branchMasterData = mapper.Map<BranchMaster>(branchMasterDataVM);
                _fMSUnitOfWork.SetupRepository.SaveBranch(branchMasterData, UserId);
                _fMSUnitOfWork.Save();

                branchMasterData_Ledger = branchMasterData;
            }

            if (!string.IsNullOrEmpty(bankAccountDataVM.Bank_BranchCode) && !string.IsNullOrEmpty(branchMasterDataVM.branchName))
            {
                var bankLedgerName = "Bank -" + (!string.IsNullOrEmpty(bankAccountDataVM.Bank_BranchCode) ? bankAccountDataVM.Bank_BranchCode.Trim() : string.Empty) + "-" + (!string.IsNullOrEmpty(branchMasterDataVM.branchName) ? branchMasterDataVM.branchName.Trim() : string.Empty);

                object[] parameters = { bankLedgerIds.AccountCategoryId, string.Empty, bankLedgerIds.AccountHeadId, string.Empty, bankLedgerIds.PrimaryAccountId, bankLedgerName, bankLedgerIds.IntermediateId, string.Empty, 0, 0, null };
                var dataResult = _fMSChartOfAccountService.Callusp_mapLedger(parameters);
                if (dataResult.IsSuccess == 1)
                    SaveBranchLedgerId(bankLedgerName, branchMasterData_Ledger, UserId);
            }

            _error.Status = ReturnType.Saved.ToString();
            _error.Message = ValidationMessages.Saved;
            return _error;
        }

        public BankAccountViewModel SaveBankAccountInformation(BankAccountViewModel model)
        {
            if(model.ActionType.ToUpper() == "BANK")
            {
                var _ExBank = _fMSUnitOfWork.DbEntityContext.Set<BankMaster>().FirstOrDefault(x => x.bankId == model.BankId);
                if(_ExBank != null)
                {
                    _ExBank.bankName = model.BankName;
                    _ExBank.IsActive = model.IsBankActive;
                    _ExBank.ModifiedBy = _LoginUser.UserID;
                    _ExBank.ModifiedOn = DateTime.Now;
                    model.Status = "SUCCESS";
                }
                else
                {
                    var _BankN = _fMSUnitOfWork.DbEntityContext.Set<BankMaster>().FirstOrDefault(x => x.bankName.Trim().ToUpper() == model.BankName.Trim().ToUpper());
                    if(_BankN == null)
                    {
                        var _bank = new BankMaster
                        {
                            bankName = model.BankName,
                            IsActive = model.IsBankActive,
                            CreatedBy = _LoginUser.UserID,
                            CreatedOn = DateTime.Now
                        };
                        _fMSUnitOfWork.DbEntityContext.Set<BankMaster>().Add(_bank);
                        model.Status = "SUCCESS";
                    }
                    else
                    {
                        model.Status = "FAILED";
                        model.Message = "Bank already exist";
                    }
                   
                }
                _fMSUnitOfWork.DbEntityContext.SaveChanges();
            }
            if (model.ActionType.ToUpper() == "ACCOUNT")
            {
                var _ExBank = _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>().FirstOrDefault(x => x.branchId == model.BranchId);
                if (_ExBank != null)
                {
                    _ExBank.branchName = model.BranchAddress;
                    _ExBank.IFSCcode = model.IFSC;
                    _ExBank.accountNumber = model.AccountNo;
                    _ExBank.Bank_BranchCode = model.BankAccountCode;
                    _ExBank.IsActive = model.IsBranchActive;
                    _ExBank.ModifiedBy = _LoginUser.UserID;
                    _ExBank.ModifiedOn = DateTime.Now;

                    model.Status = "SUCCESS";
                }
                else
                {
                    var _BankN = _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>().FirstOrDefault(x => x.accountNumber.Trim().ToUpper() == model.AccountNo.Trim().ToUpper());
                    if (_BankN == null)
                    {
                        var _bank = new BranchMaster
                        {
                            branchName = model.BranchAddress,
                            IFSCcode = model.IFSC,
                            accountNumber = model.AccountNo,
                            Bank_BranchCode = model.BankAccountCode,
                            IsActive = model.IsBranchActive,
                            CreatedBy = _LoginUser.UserID,
                            CreatedOn = DateTime.Now
                        };
                        _fMSUnitOfWork.DbEntityContext.Set<BranchMaster>().Add(_bank);
                        model.Status = "SUCCESS";
                    }
                    else
                    {
                        model.Status = "FAILED";
                        model.Message = "Bank Account already exist";
                    }

                }
                _fMSUnitOfWork.DbEntityContext.SaveChanges();
            }
            return model;
        }

        private void SaveBranchLedgerId(string bankLedgerName, BranchMaster branchMasterData, int UserId)
        {
            var _ledgerdata = _fMSUnitOfWork.COALedgerDetailGetDataRepository.GetByOptions(x => x.LedgerName == bankLedgerName);
            if (_ledgerdata != null)
            {
                var branchLedgerId = _ledgerdata.LedgerId;
                branchMasterData.BranchLedgerId = branchLedgerId;
                _fMSUnitOfWork.SetupRepository.SaveBranch(branchMasterData, UserId);
                _fMSUnitOfWork.Save();
            }
        }
        #endregion        

        #region  Work Circle

        public WorkCircleVM GetWorkCircleDropDown()
        {
            //var SectorDD = Enum.GetNames(typeof(SectorEnum)).Cast<string>().ToList();
            var _workcircleDD = new WorkCircleVM
            {
                DepartmentList = DepartmentDD().Where(m => m.IsWorkCircle == true).ToList(),
                Sector = mapper.Map<List<SectorVM>>(_fMSUnitOfWork.SectorRepository.GetAll(x => x.IsActive == true)),
                Village = mapper.Map<List<VillageVM>>(_fMSUnitOfWork.ViialgeRepository.GetAll(x => x.IsActive == true))
            };
            return _workcircleDD;
        }

        //public ErrorVM AddWorkCircle(WorkCircleVM workCircleVM, int UserId)
        //{
        //    var error = new ErrorVM();
        //    var WorkCircle = _fMSUnitOfWork.WorkCircleRepository.GetByOptions(m => m.WorkCircle == workCircleVM.WorkCircleMasterVM.WorkCircle && m.WorkCircleCode != workCircleVM.WorkCircleMasterVM.WorkCircleCode);
        //    if (WorkCircle == null)
        //    {
        //        var workcirclemaster = new List<WorkCircleMasterVM>
        //    {
        //        workCircleVM.WorkCircleMasterVM
        //    };
        //        SaveWorkCircleDetails(workcirclemaster, UserId);

        //        error.Status = ReturnType.Saved.ToString();
        //        error.Message = ValidationMessages.WorkCircleSaved;
        //    }
        //    else
        //    {
        //        error.Status = ReturnType.Exist.ToString();
        //        error.Message = ValidationMessages.WorkCircleExists;
        //    }
        //    return error;
        //}

        public WorkCircleVM SaveWorkCircleDetails(List<WorkCircleMasterVM> workCircleMasterList, int UserId)
        {
            var workcircle = new WorkCircleVM();
            foreach (var item in workCircleMasterList)
            {
                //int workCodeId = item.WorkCircleCode > 0 && item.WorkCircleCode != null ? item.WorkCircleCode : 0;
                //foreach (var item_details in item.WorkCircleDetails_PMS)
                //{
                //    item_details.WorkCircleCode = workCodeId;
                //    item_details.Sector = null;
                //    item_details.Village = null;

                //    if (item_details.IsVillage != null && (bool)item_details.IsVillage) { item_details.SectorID = null; } else { item_details.VillageID = null; }

                //    var workCircleDetailPMS = mapper.Map<WorkCircleDetails_PMS>(item_details);
                //    _fMSUnitOfWork.SetupRepository.SaveWorkCircleDetails(workCircleDetailPMS, UserId);
                //}

                //item.WorkCircleDetails_PMS = null;
                //item.DepartmentMaster = null;

                //var workCircleMasterPMSLst = mapper.Map<WorkCircleMaster_PMS>(item);
                //_fMSUnitOfWork.SetupRepository.SaveWorkCircleMaster(workCircleMasterPMSLst, UserId);
            }
            _fMSUnitOfWork.Save();
            return workcircle;
        }

        public DataSourceResult GetAllWorkCodeData(DataSourceRequest request)
        {
            //var workmaster = new List<WorkCircleMasterVM>();
            //workmaster = mapper.Map<List<WorkCircleMasterVM>>(_fMSUnitOfWork.WorkCircleRepository.GetAll());
            //var test = GetKendoGrid<WorkCircleMasterVM, WorkCircleMaster_PMS>();
            //return test.ToDataSourceResult(request);
            return null;
                 
        }

        //public WorkCircleVM GetWorkCircleSectorVillage(int? ProjectCategory, int? WorkCircleId)
        //{
        //    var SectorDD = Enum.GetNames(typeof(SectorEnum)).Cast<string>().ToList();
        //    var _workcircleDD = new WorkCircleVM();
        //    var projectCategoryLst = WorkCircleId > 0 ? (_fMSUnitOfWork.WorkCircleRepository.GetAll(m => m.ProjectCategory == ProjectCategory && m.WorkCircleCode != WorkCircleId && m.IsActive == true)) : (_fMSUnitOfWork.WorkCircleRepository.GetAll(m => m.ProjectCategory == ProjectCategory && m.IsActive == true));
        //    if (projectCategoryLst != null)
        //    {
        //        List<int?> projectCategory_Sector = new List<int?>();
        //        List<int?> projectCategory_Village = new List<int?>();
        //        foreach (var projectCategory in projectCategoryLst)
        //        {
        //            projectCategory_Sector.AddRange(projectCategory.WorkCircleDetails_PMS.Where(m => m.IsActive == true && m.IsVillage == false).Select(x => x.SectorID));
        //            projectCategory_Village.AddRange(projectCategory.WorkCircleDetails_PMS.Where(m => m.IsActive == true && m.IsVillage == true).Select(x => x.VillageID));
        //        }

        //        _workcircleDD.Sector = mapper.Map<List<SectorVM>>(_fMSUnitOfWork.SectorRepository.GetAll(x => !projectCategory_Sector.Contains(x.SectorId) && x.IsActive == true));
        //        _workcircleDD.Village = mapper.Map<List<VillageVM>>(_fMSUnitOfWork.ViialgeRepository.GetAll(x => !projectCategory_Village.Contains(x.VillageId) && x.IsActive == true));
        //    }
        //    else
        //    {
        //        _workcircleDD.Sector = mapper.Map<List<SectorVM>>(_fMSUnitOfWork.SectorRepository.GetAll(x => x.IsActive == true));
        //        _workcircleDD.Village = mapper.Map<List<VillageVM>>(_fMSUnitOfWork.ViialgeRepository.GetAll(x => x.IsActive == true));
        //    }
        //    return _workcircleDD;
        //}

        //public WorkCircleVM GetWorkCircleByWorkCircleId(int? WorkCircleId)
        //{
        //    var _workcircle = new WorkCircleVM
        //    {
        //        WorkCircleMasterVM = mapper.Map<WorkCircleMasterVM>(_fMSUnitOfWork.WorkCircleRepository.GetByOptions(x => x.WorkCircleCode == WorkCircleId, "WorkCircleDetails_PMS"))
        //    };
        //    return _workcircle;
        //}

        //public WorkCircleDetailsVM GetWorkCircleDetailListByWorkCircleCodeId(int? WorkCircleId)
        //{
        //    return mapper.Map<WorkCircleDetailsVM>(_fMSUnitOfWork.WorkCircleDetailRepository.GetByOptions(x => x.WorkCircleCode == WorkCircleId && x.IsActive == true));
        //}

        #endregion

        #region Financial Year

        public FinancialYearVM SaveFinancialYear(FinancialYearVM financialYear, FinancialYearVM curFinancialYear, int userId)
        {
            var _financialYearVM = new FinancialYearVM();

            if (financialYear.Id > 0)
            {
                //var data = GetByOptions<FinancialYearVM, FinancialYear>(x => x.Id != financialYear.Id && x.FYYearCode == financialYear.FYYearCode);
                //if (data == null)
                //{
                //    UpdateFinancialYear(financialYear, userId);
                //}
                //else { _financialYearVM.status = ReturnType.Exist; } // module already exists

                var _fyear = _fMSUnitOfWork.DbEntityContext.Set<FinancialYear>().FirstOrDefault(f => f.Id == financialYear.Id);
                if (_fyear != null)
                {
                    _fyear.FYYearCode = financialYear.FYYearCode;
                    _fyear.FYStartDate = financialYear.FYStartDate;
                    _fyear.FYEndDate = financialYear.FYEndDate;
                }
                else
                {
                    UpdateFinancialYear(financialYear, userId);
                }
            }
            else
            {
                //check module name is already exists or not
                var data = GetByOptions<FinancialYearVM, FinancialYear>(x => x.FYYearCode == financialYear.FYYearCode);
                if (data == null)
                {
                    AddFinancialYear(financialYear, userId);
                }
                else { _financialYearVM.status = ReturnType.Exist; } // module already exists
            }

            Save();
            return _financialYearVM;
        }

        private void UpdateFinancialYear(FinancialYearVM FinancialYearVM, int userId)
        {
            var financialYearVMs = mapper.Map<FinancialYear>(FinancialYearVM);
            _fMSUnitOfWork.SetupRepository.SaveFinancialYear(financialYearVMs, userId);
        }

        private void AddFinancialYear(FinancialYearVM FinancialYearVM, int userId)
        {
            var saveFinancialYear = mapper.Map<FinancialYear>(FinancialYearVM);
            _fMSUnitOfWork.SetupRepository.SaveFinancialYear(saveFinancialYear, userId);
        }

        #endregion

        #region Work Code

        public WorkCodeVM GetWorkCodeByWorkCodeId(int? workCodeId)
        {
            var workCode = new WorkCodeVM();
            if (workCodeId > 0)
            {
                workCode = mapper.Map<WorkCodeVM>(_fMSUnitOfWork.WorkCodeRepository.GetById((int)workCodeId));
            } 
            return workCode;
        }

        public ActionResponseVM SaveWorkCode(WorkCodeVM workCodeVM, int userId)
        {
            var _response = new ActionResponseVM();
            if (workCodeVM != null)
            {
                if (workCodeVM.WorkId != 0)
                {
                    var _ExWorckCode = _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(x => x.WorkId == workCodeVM.WorkId);
                    if (_ExWorckCode != null)
                    {
                        var _ExWorkCodeId1 = _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(x => x.WorkId == workCodeVM.WorkId && x.WorkCodeId == workCodeVM.WorkCodeId);
                        if (_ExWorkCodeId1 != null)
                        {
                            _ExWorckCode.WorkDepartmentId = workCodeVM.WorkDepartmentId;
                            _ExWorckCode.DepartmentId = workCodeVM.DepartmentId;
                            _ExWorckCode.WorkCodeTypeId = workCodeVM.WorkCodeTypeId;
                            _ExWorckCode.WorkCodeDescription = workCodeVM.WorkCodeDescription;
                            _ExWorckCode.LedgerId = workCodeVM.LedgerId;
                            _ExWorckCode.ModifiedBy = _LoginUser.UserID;
                            _ExWorckCode.ModifiedOn = DateTime.Now;
                            _ExWorckCode.IsActive = workCodeVM.IsActive;
                            _fMSUnitOfWork.DbEntityContext.SaveChanges();

                            _response.Status = "SUCCESS";
                            _response.Message = "SUCCESS";
                        }
                        else
                        {
                            var _ExWorkCodeId = _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(x => x.WorkCodeId == workCodeVM.WorkCodeId);
                            if (_ExWorkCodeId != null)
                            {
                                _response.Status = "EXIST";
                                _response.Message = ValidationMessages.WorkCodeExists;
                            }
                            else
                            {
                                _response.Status = "FAILED";
                                _response.Message = "Please Add New Work Code!"; 
                            }
                        }

                    }
                }
                else
                {
                    var _ExWorkCodeId = _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(x => x.WorkCodeId.Trim() == workCodeVM.WorkCodeId.Trim());
                    if (_ExWorkCodeId == null)
                    {
                        var workCode = mapper.Map<WorkCode>(workCodeVM);
                        _fMSUnitOfWork.SetupRepository.SaveWorkCode(workCode, userId);
                        _fMSUnitOfWork.Save();
                        _response.Status = "SUCCESS";
                        _response.Message = "SUCCESS";
                    }
                    else
                    {
                        _response.Status = "EXIST";
                        _response.Message = ValidationMessages.WorkCodeExists;
                    }
                }
                //var WorkCircle = _fMSUnitOfWork.WorkCodeRepository.GetByOptions(m => m.WorkCodeId == workCodeVM.WorkCodeId && m.WorkId != workCodeVM.WorkId && m.IsActive == true);
                //if (WorkCircle == null)
                //{
                //    var workCode = mapper.Map<WorkCode>(workCodeVM);
                //    _fMSUnitOfWork.SetupRepository.SaveWorkCode(workCode, userId);
                //    _fMSUnitOfWork.Save();

                //    _response.Status = ReturnType.Saved.ToString();
                //    _response.Message = ValidationMessages.WorkCodeSaved;
                //}
                //else
                //{
                //    _response.Status = ReturnType.Exist.ToString();
                //    _response.Message = ValidationMessages.WorkCodeExists;
                //}
            }
            return _response;
        }

        public List<DepartmentMasterVM> DepartmentList()
        {
            return DepartmentDD();
        }

        //public List<WorkCircleMasterVM> GetWorkCirclebyDepartmentId(int departmentId)
        //{
        //    return mapper.Map<List<WorkCircleMasterVM>>(_fMSUnitOfWork.WorkCircleRepository.GetAll(x => x.ProjectCategory == departmentId && x.IsActive == true));
        //}

        public DataSourceResult GetWorkCodeData(DataSourceRequest request)
        {
            var data = GetKendoGrid<WorkCodeVM, WorkCode>();
            return data.ToDataSourceResult(request);
        }

        #endregion

        #region Private Methods

        private List<DepartmentMasterVM> DepartmentDD()
        {
            return mapper.Map<List<DepartmentMasterVM>>(_fMSUnitOfWork.DepartmentMasterRepository.GetAll());
        }

        //public List<WorkCircleMasterVM> GetAllWorkCircle()
        //{
        //    return mapper.Map<List<WorkCircleMasterVM>>(_fMSUnitOfWork.WorkCircleRepository.GetAll(x => x.IsActive == true));
        //}

        public List<COACategoryMasterVM> GetAccountCategoryDropDown()
        {
            return _fMSChartOfAccountService.GetAll<COACategoryMasterVM, COACategoryMaster>(xc => xc.AccountCategoryId == FMSConstant.ACCOUNT_CATEGORY_ASSETS || xc.AccountCategoryId == FMSConstant.ACCOUNT_CATEGORY_LIABILITY);
        }

        public List<COALedgerDetailVM> GetAllHeadDropDown(int? accountCategoryId)
        {
            return _fMSChartOfAccountService.GetAll<COALedgerDetailVM, COALedgerDetail>(x => x.AccountCategoryId == accountCategoryId && x.AccountHeadId == null);
        }

        public List<COALedgerDetailVM> GetPrimaryDropDown(int? accountHeadId)
        {
            return _fMSChartOfAccountService.GetAll<COALedgerDetailVM, COALedgerDetail>(x => x.AccountHeadId == accountHeadId && x.PrimaryAccountId == null);
        }

        public List<FinancialYearVM> GetFinancialYearDropDown()
        {
            return GetAll<FinancialYearVM, FinancialYear>(x => x.IsActive == true);
        }

        public List<PaymentAccountHeadVM> GetWorkAccountCode(int? accountHeadId)
        {
            object[] parameters = { accountHeadId };
            string spQuery = "[FMS].[usp_GetPaymentAccountHead] {0}";
            return mapper.Map<List<PaymentAccountHeadVM>>(_fMSUnitOfWork.usp_GetPaymentAccountHead_ResultRepository.ExecuteQuery(spQuery, parameters));
        }

        #endregion

        #region Dashboard

        public List<DashboardVM> GetDashboardCharts(object[] parameters)
        {
            string spQuery = "[FMS].[USP_FMS_DashBoardCharts] {0}, {1}, {2}"; // Financial Year
            var data = _fMSUnitOfWork.USPFMSDashBoardChartsResultRepository.ExecuteQuery(spQuery, parameters);
            return mapper.Map<List<DashboardVM>>(data);
        }

        #endregion

        #region Payroll

        #region D.A. Rate
        public bool SaveDARateData(DARateMasterVM DARateValDataVM, int UserId)
        {
            bool IsSaved = false;
            var DARateValData = mapper.Map<DARateMaster>(DARateValDataVM);
            _fMSUnitOfWork.SetupRepository.SaveDARateData(DARateValData, UserId);
            _fMSUnitOfWork.Save();
            IsSaved = true;
            return IsSaved;
        }
        #endregion

        #region D.A. Rate 66
        public bool SaveDARateData66(DARateMaster66VM DARateValDataVM, int UserId)
        {
            bool IsSaved = false;
            var DARateValData = mapper.Map<DARateMaster66>(DARateValDataVM);
            _fMSUnitOfWork.SetupRepository.SaveDARateData66(DARateValData, UserId);
            _fMSUnitOfWork.Save();
            IsSaved = true;
            return IsSaved;
        }
        #endregion

        #region Gross Pay Payout 66
        public bool SaveGrossPayData66(GrossPayMaster66VM GrosspayDataValVM, int UserId)
        {
            bool IsSaved = false;
            var GrosspayValData = mapper.Map<GrossPayPayout66>(GrosspayDataValVM);
            _fMSUnitOfWork.SetupRepository.SaveGrossPayData66(GrosspayValData, UserId);
            _fMSUnitOfWork.Save();
            IsSaved = true;
            return IsSaved;
        }
        #endregion

        #endregion

        #region Sector & Block

        public bool SaveSectorData(SectorVM model, int UserId)
        {
            bool IsSaved = false;
            var sectorList = new List<Sector>();
            if (model.SectorId != 0)
            {
                var _exSector = _fMSUnitOfWork.DbEntityContext.Set<SectorMaster>().FirstOrDefault(x => x.SectorId == model.SectorId);
                _exSector.SectorName = model.SectorName;
                _exSector.IsActive = model.IsActive;
                _exSector.ModifiedBy = _LoginUser.UserID;
                _exSector.ModifiedDate = DateTime.Now;
                _fMSUnitOfWork.DbEntityContext.SaveChanges();
                IsSaved = true;
            }
            else
            {
                var _Sector = _fMSUnitOfWork.DbEntityContext.Set<SectorMaster>().FirstOrDefault(x=>x.SectorName.Trim()==model.SectorName.Trim());
                if (_Sector == null && !string.IsNullOrEmpty(model.SectorName))
                {
                    var sector = new SectorMaster
                    {
                        SectorName = model.SectorName,
                        CreatedDate = DateTime.Now,
                        CreatedBy = _LoginUser.UserID,
                        IsActive = true
                    };
                    _fMSUnitOfWork.DbEntityContext.Set<SectorMaster>().Add(sector);
                    _fMSUnitOfWork.DbEntityContext.SaveChanges();
                    IsSaved = true;
                }
                else
                {
                    IsSaved = false;
                }
            }
            //sectorList = _fMSUnitOfWork.SectorRepository.GetAll(x => x.SectorId != sectorDataVM.SectorId && x.SectorName == sectorDataVM.NewSectorName).ToList();
            //else
            //    sectorList = _fMSUnitOfWork.SectorRepository.GetAll(x => x.SectorName == sectorDataVM.NewSectorName).ToList();
            //if (sectorList.Count() == 0)
            //{
            //    var SectorValData = mapper.Map<Sector>(sectorDataVM);
            //    _fMSUnitOfWork.SetupRepository.SaveSector(SectorValData, UserId);
            //    _fMSUnitOfWork.Save();
            //    IsSaved = true;
            //}

            return IsSaved;
        }

        public bool SaveBlockData(BlockVM model, int UserId)
        {
            bool IsSaved = false;
            if (model.BlockId != 0)
            {
                var _exBlock = _fMSUnitOfWork.DbEntityContext.Set<BlockMaster>().FirstOrDefault(b => b.BlockId == model.BlockId);
                _exBlock.BlockName = model.BlockName;
                _exBlock.ModifiedBy = _LoginUser.UserID;
                _exBlock.ModifiedDate = DateTime.Now;
                _exBlock.IsActive = model.IsActive;
                _fMSUnitOfWork.DbEntityContext.SaveChanges();
                IsSaved = true;
            }
            else
            {
                var _Block = _fMSUnitOfWork.DbEntityContext.Set<BlockMaster>().FirstOrDefault(b => b.BlockName.Trim() == model.BlockName.Trim());
                if(!string.IsNullOrEmpty(model.BlockName) && _Block == null)
                {
                    var block = new Block
                    {
                        BlockName = model.BlockName,
                        CreatedBy = _LoginUser.UserID,
                        CreatedDate = DateTime.Now,
                        IsActive = true
                    };
                    _fMSUnitOfWork.DbEntityContext.Set<Block>().Add(block);
                    _fMSUnitOfWork.DbEntityContext.SaveChanges();
                    IsSaved = true;
                }
                else
                {
                    IsSaved = false;
                }
            }

            //var BlockList = new List<Block>();
            //if (BlockDataVM.BlockId != 0)
            //    BlockList = _fMSUnitOfWork.BlockRepository.GetAll(x => x.BlockId != BlockDataVM.BlockId && x.BlockName == BlockDataVM.NewBlockName).ToList();
            //else
            //    BlockList = _fMSUnitOfWork.BlockRepository.GetAll(x => x.BlockName == BlockDataVM.NewBlockName).ToList();
            //if (BlockList.Count() == 0)
            //{
            //    var BlockValData = mapper.Map<Block>(BlockDataVM);
            //    _fMSUnitOfWork.SetupRepository.SaveBlock(BlockValData, UserId);
            //    _fMSUnitOfWork.Save();
            //    IsSaved = true;
            //}
            return IsSaved;
        }

        #endregion

        #region User Data By ID 

        public DataSourceResult GetAllData(DataSourceRequest request)
        {
            //var roleRepositoryData = (_fMSUnitOfWork.ConfigureRoleRepository.GetAll()).ToList();
            //var userAmountMasterData = GetKendoGridPIMS<UserAmountMasterVM, UmRoleMaster>();
            //var join = (from role in roleRepositoryData
            //            join userAmount in userAmountMasterData on role.RoleID equals userAmount.RoleId
            //            select new ConfigureRoleVM
            //            {
            //                Id = role.Id,
            //                RoleID = userAmount.RoleId,
            //                RoleName = userAmount.RoleName,
            //                FromAmount = role.FromAmount,
            //                ToAmount = role.ToAmount
            //            });
            //return join.ToDataSourceResult(request);
            return null;
        }

        //public ConfigureRoleVM GetConfigureRoleById(ConfigureRoleVM configureRoleVM)
        //{
        //    return mapper.Map<ConfigureRoleVM>(_fMSUnitOfWork.ConfigureRoleRepository.GetById(configureRoleVM.Id));
        //}

        //public List<ConfigureRoleVM> GetAllData()
        //{
        //    return mapper.Map<List<ConfigureRoleVM>>(_fMSUnitOfWork.ConfigureRoleRepository.GetAll());
        //}


        //public bool SaveUserAmountMapping(ConfigureRoleVM UserDataVM, int UserId)
        //{
        //    bool IsSaved = false;
        //    if (UserDataVM != null && UserDataVM.RoleID > 0 && UserDataVM.FromAmount > 0 && UserDataVM.ToAmount > 0)
        //    {
        //        var userData = _fMSUnitOfWork.ConfigureRoleRepository.GetByOptions(x => x.RoleID == UserDataVM.RoleID);
        //        if (userData != null)
        //        {
        //            if (userData.Id == UserDataVM.Id)
        //            {
        //                userData.FromAmount = UserDataVM.FromAmount;
        //                userData.ToAmount = UserDataVM.ToAmount;
        //                IsSaved = SaveRoleMapping(userData, UserId);
        //            }

        //        }
        //        else
        //        {
        //            var valData = mapper.Map<ConfigureRole>(UserDataVM);
        //            IsSaved = SaveRoleMapping(valData, UserId);
        //        }
        //    }
        //    return IsSaved;

        //}

        //private bool SaveRoleMapping(ConfigureRole configureRole, int UserId)
        //{
        //    bool IsSaved = false;
        //    _fMSUnitOfWork.SetupRepository.SaveUserAmountMapping(configureRole, UserId);
        //    try
        //    {
        //        _fMSUnitOfWork.Save();
        //        IsSaved = true;
        //    }
        //    catch (Exception ex)
        //    {
        //        IsSaved = false;
        //    }
        //    return IsSaved;
        //}

        #region Role Name by ID

        //public List<UserAmountMasterVM> GetAllRoleID()
        //{
        //    return mapper.Map<List<UserAmountMasterVM>>(_fMSUnitOfWork.ConfigureRoleRepository.GetAll());
        //}

        #endregion

        #endregion

        #region User WorkCircle Mapping
        public List<UmUserMasterVM> GetUserData(int ApplicationId)
        {
            var RoleIdsForFMS = _pIMSUnitOfWork.PIMSRoleAppTranRepository.GetAll(x => x.ApplicationId == ApplicationId).Select(y => y.RoleId);
            var UserMasterData = _pIMSUnitOfWork.PIMSUserMasterRoleTranRepository.GetAll(item => RoleIdsForFMS.Any(item1 => item1 == item.RoleId)).Select(x => x.UmUserMaster);

            return mapper.Map<List<UmUserMasterVM>>(UserMasterData);
        }

        public List<UserAmountMasterVM> GetRoleData(int ApplicationId)
        {
            var roleIdsForFMS = _pIMSUnitOfWork.PIMSRoleAppTranRepository.GetAll(x => x.ApplicationId == ApplicationId).Select(y => y.RoleId);
            var roleMasterData = _pIMSUnitOfWork.PIMSUmRoleMasterTranTranRepository.GetAll(item => roleIdsForFMS.Any(item1 => item1 == item.RoleId)).Select(x => x.UmRoleMaster);

            return mapper.Map<List<UserAmountMasterVM>>(roleMasterData.Distinct());
        }

        public List<ConfigurationVM> GetWorkCircleData()
        {
            try
            {
                var WorkCircleMasterVMs = _fMSUnitOfWork.SetupRepository.GetWorkCircleData();
                return mapper.Map<List<ConfigurationVM>>(WorkCircleMasterVMs);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        //public List<UserWorkCircleMasterVM> GetUserWorkCircleData(int ApplicationId)
        //{
        //    //var userData = mapper.Map<List<UmUserMaster>>(GetUserData(ApplicationId));
        //    //var userWorkCircleData = mapper.Map<List<UserWorkCircleMasterVM>>(_fMSUnitOfWork.SetupRepository.GetUserWorkCircleData());
        //    //foreach (var item in userWorkCircleData)
        //    //{
        //    //    item.UserName = userData.Where(x => x.UserRefId == item.UserId).Select(x => x.UserName).FirstOrDefault();
        //    //}
        //    //return userWorkCircleData;
        //    return null;
        //}

        public bool SaveUserWorkCircleData(UserWorkCircleMasterVM userWorkCirlceData, int UserId)
        {
            var IsSaved = false;
            var IsUserWorkCircleExist = false;
            var UserWorkCircle = new UserWorkCircleMaster();
            if (userWorkCirlceData.Id != 0)
                IsUserWorkCircleExist = _fMSUnitOfWork.UserWorkCircleMasterRepository.GetAll(x => x.UserId == userWorkCirlceData.UserId && x.WorkCircleId == userWorkCirlceData.WorkCircleId && x.Id != userWorkCirlceData.Id).Count() > 0;
            else
                IsUserWorkCircleExist = _fMSUnitOfWork.UserWorkCircleMasterRepository.GetAll(x => x.UserId == userWorkCirlceData.UserId && x.WorkCircleId == userWorkCirlceData.WorkCircleId).Count() > 0;

            if (!IsUserWorkCircleExist)
            {
                if (userWorkCirlceData.Id != 0)
                {
                    UserWorkCircle = _fMSUnitOfWork.UserWorkCircleMasterRepository.GetByOptions(x => x.Id == userWorkCirlceData.Id);
                    UserWorkCircle.UserId = userWorkCirlceData.UserId;
                    UserWorkCircle.WorkCircleId = userWorkCirlceData.WorkCircleId;
                }
                else
                {
                    UserWorkCircle.UserId = userWorkCirlceData.UserId;
                    UserWorkCircle.WorkCircleId = userWorkCirlceData.WorkCircleId;

                }
                _fMSUnitOfWork.SetupRepository.SaveUserWorkCircleMapping(UserWorkCircle, UserId);
                _fMSUnitOfWork.Save();
                IsSaved = true;
            }

            return IsSaved;
        }
        #endregion

        #region Fixed Asset Depriciation
        public List<AssetReceivableMasterVM> GetFixedAssetDepData()
        {
            var FADepriciationData = mapper.Map<List<AssetReceivableMasterVM>>(_fMSUnitOfWork.SetupRepository.GetFixedAssetDepData());
            return FADepriciationData;
        }

        public bool SaveFADepriciationData(AssetReceivableMasterVM assetReceivableMasterVM, int UserId)
        {
            bool IsSaved = false;
            var currentDate = DateTime.Today.Date;
            var IsFinancialYearExist = false;
            var assetReceivedMaster = new AssetReceivableMaster();
            try
            {
                var FinancialYearId = _fMSUnitOfWork.FinancialYearRepository.GetByOptions(x => x.FYStartDate <= currentDate && currentDate <= x.FYEndDate).Id;
                assetReceivableMasterVM.FinancialYearId = FinancialYearId;

                if (assetReceivableMasterVM.Id > 0)
                    IsFinancialYearExist = _fMSUnitOfWork.AssetReceivableMasterRepository.GetAll(x => x.Id != assetReceivableMasterVM.Id && x.AssetId == assetReceivableMasterVM.AssetId && x.FinancialYearId == FinancialYearId).Count() > 0;
                else
                    IsFinancialYearExist = _fMSUnitOfWork.AssetReceivableMasterRepository.GetAll(x => x.AssetId == assetReceivableMasterVM.AssetId && x.FinancialYearId == FinancialYearId).Count() > 0;

                if (!IsFinancialYearExist)
                {
                    if (assetReceivableMasterVM.Id != 0)
                    {
                        assetReceivedMaster = _fMSUnitOfWork.AssetReceivableMasterRepository.GetByOptions(x => x.Id == assetReceivableMasterVM.Id);
                        assetReceivedMaster.AssetId = assetReceivableMasterVM.AssetId;
                        assetReceivedMaster.DepriciationRate = assetReceivableMasterVM.DepriciationRate;
                        assetReceivedMaster.FinancialYearId = assetReceivableMasterVM.FinancialYearId;
                    }
                    else
                    {
                        assetReceivedMaster.AssetId = assetReceivableMasterVM.AssetId;
                        assetReceivedMaster.DepriciationRate = assetReceivableMasterVM.DepriciationRate;
                        assetReceivedMaster.FinancialYearId = assetReceivableMasterVM.FinancialYearId;
                    }
                    _fMSUnitOfWork.SetupRepository.SaveFixedAssetDepriciation(assetReceivedMaster, UserId);
                    _fMSUnitOfWork.Save();
                    IsSaved = true;
                }
                return IsSaved;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        #region Head/Subhead

        public DataSourceResult GetAllReceiptHead(DataSourceRequest request)
        {
            var data = GetKendoGrid<ReceiptHeadVM, RECIEPT_HEAD>();
            return data.ToDataSourceResult(request);
        }

        public DataSourceResult GetReceiptSubHeadByHeadId(DataSourceRequest request, int? id)
        {
            var data = GetKendoGrid<ReceiptSubHeadVM, RECEIPT_SUB_HEAD>().Where(m => m.RECEIPT_CODE == id);
            return data.ToDataSourceResult(request);
        }

        #endregion


        public ClientServiceViewModel SaveClientRequestData(ClientServiceViewModel model, HttpPostedFileBase idfile, HttpPostedFileBase propertyfile)
        {
            var clientRequest = _fMSUnitOfWork.DbSetRepository<ClientRequest>();
            var prop = clientRequest.FirstOrDefault(f => f.DepartmentId == model.DepartmentId && f.SectorName == model.SectorName && f.BlockName == model.BlockName && f.PlotNo == model.PlotNo);
            if (prop == null)
            {
                var data = mapper.Map<ClientRequest>(model);
                data.CreatedDate = DateTime.Now;
                data.StatusId = 5;
                data.IsActive = true;
                clientRequest.Add(data);
                _fMSUnitOfWork.Save();

                string IdFilePath = string.Empty;
                string IdFileName = string.Empty;
                string PropertyFilePath = string.Empty;
                string PropertyFileName = string.Empty;

                if (!Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + "ClientRequest" + "/" + data.Id)))
                {
                    Directory.CreateDirectory(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + "ClientRequest" + "/" + data.Id));
                }

                if (idfile != null)
                {
                    string extension = Path.GetExtension(idfile.FileName);
                    IdFileName = "IdentityDocument" + extension;
                    IdFilePath = System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + "ClientRequest" + "/" + data.Id + "/" + IdFileName);
                    idfile.SaveAs(IdFilePath);
                }

                if (propertyfile != null)
                {
                    string extension = Path.GetExtension(propertyfile.FileName);
                    PropertyFileName = "PropertyDocument" + extension;
                    PropertyFilePath = System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + "ClientRequest" + "/" + data.Id + "/" + PropertyFileName);
                    propertyfile.SaveAs(PropertyFilePath);
                }

                data.IdentityDocPath = ConfigurationManager.AppSettings["ClientRequestDocpath"] + "ClientRequest" + "/" + data.Id + "/" + IdFileName;
                data.PropertyDocPath = ConfigurationManager.AppSettings["ClientRequestDocpath"] + "ClientRequest" + "/" + data.Id + "/" + PropertyFileName;
                _fMSUnitOfWork.Save();


                //string msg = string.Format("Dear User, Your online service request has been submitted successfully with request no is {0}. Regards, http:http://mynoida.in", data.Id );
                string msg = "Dear User, Your online service request has been submitted successfully with request no is " + data.Id + ". Regards, http:http://mynoida.in";
                if (!string.IsNullOrEmpty(model.MobileNo)) Utility.SendSMS(model.MobileNo, msg);
                model.ReturnTypeId = ReturnType.Saved;
            }
            else
            {
                model.ReturnTypeId = ReturnType.Exist;
            }
            return model;
        }

        public DataSourceResult GetClientRequestListAsDataSource(DataSourceRequest request, ClientServiceViewModel model)
        {
            var list = (from client in _fMSUnitOfWork._context.Set<ClientRequest>()
                        from dept in _fMSUnitOfWork._context.Set<DepartmentMaster>().Where(d => d.DepartmentId == client.DepartmentId).DefaultIfEmpty()
                        from status in _fMSUnitOfWork._context.Set<ServiceStatusMaster>().Where(s => s.Id == client.StatusId).DefaultIfEmpty()
                        select new ClientServiceViewModel
                        {
                            Id = client.Id,
                            RegistrationNo = client.RegistrationId,
                            DepartmentId = client.DepartmentId,
                            Department = dept.DepartmentName,
                            ServiceId = client.ServiceId,
                            ServiceName = client.ServiceName,
                            Applicant = client.Applicant,
                            SectorName = client.SectorName,
                            BlockName = client.BlockName,
                            PlotNo = client.PlotNo,
                            MobileNo = client.MobileNo,
                            Email = client.Email,
                            Description = client.Description,
                            Comment = client.Comment,
                            CreatedDate = client.CreatedDate,
                            ReturnTypeId = client.RequestTypeId,
                            StatusId = client.StatusId,
                            Status = status != null ? status.Status : "---",
                            CategoryId = client.CategoryId,
                            Category = (client.CategoryId != null && client.CategoryId != 0) ? _fMSUnitOfWork._context.Set<CategoryMaster>().FirstOrDefault(t => t.Category_UID == client.CategoryId).CategoryName : string.Empty,
                            PropertyTypeId = client.PropertyTypeId,
                            PropertyType = (client.PropertyTypeId != null && client.PropertyTypeId != 0) ? _fMSUnitOfWork._context.Set<PropertyType>().FirstOrDefault(p => p.PropertyTypeID == client.PropertyTypeId).PropertyTypeName : string.Empty,
                            IdentityDocPath = client.IdentityDocPath,
                            PropertyDocPath = client.PropertyDocPath
                        });
            return list != null ? list.ToDataSourceResult(request) : null;
        }

        public List<CategoryMasterVM> GetPropertyCategory()
        {
            //propertyCategory = mapper.Map<List<CategoryMasterVM>>(_fMSUnitOfWork.SetupRepository.GetAll());
            var categoryMst = GetDataFMS<CategoryMaster>();
            var propertyCategory = (from cat in categoryMst
                                    select new CategoryMasterVM
                                    {
                                        Category_UID = cat.Category_UID,
                                        CategoryName = cat.CategoryName,
                                        CategoryDesc = cat.CategoryDesc
                                    }).ToList();
            return propertyCategory;
        }

        public List<PropertyTypeVM> GetPropertyType(int category_UID)
        {
            var propertyTypeMst = GetDataFMS<PropertyType>();
            var propertyTypelist = (from type in propertyTypeMst
                                    where type.Category_UID == category_UID
                                    select new PropertyTypeVM
                                    {
                                        PropertyTypeID = type.PropertyTypeID,
                                        PropertyTypeName = type.PropertyTypeName
                                    }).OrderBy(a => a.PropertyTypeName).ToList();
            return propertyTypelist;
        }

        public List<ConfigurationVM> GetPaymentType()
        {
            var list = mapper.Map<List<ConfigurationVM>>(_fMSUnitOfWork.ConfigurationRepository.GetAll(x => x.ConfigType == "ModeOfPayment" && x.ConfigurationId != 30));
            return list;
        }

        public List<DropDownVM> GetTempChallanType()
        {
            List<DropDownVM> list = new List<DropDownVM>();
            list.Add(new DropDownVM() { Text = "ERP Challan", Value = "ERP Challan" });
            list.Add(new DropDownVM() { Text = "PIMS Challan", Value = "PIMS Challan" });
            return list;
        }

        public List<ConfigurationVM> GetOtherDeductionTypeList()
        {
            var list = mapper.Map<List<ConfigurationVM>>(_fMSUnitOfWork.ConfigurationRepository.GetAll(x => x.ConfigType == "OtherDeduction"));
            return list;
        }

        public DataSourceResult GetERPCommonReport(DataSourceRequest request, ERPDashboardCommonParameterVM model)
        {
            try
            {
                object[] parameters = { model.StartDate, model.EndDate, model.ReportType };
                string spQuery = "[FMS].[usp_ERPCommonDashboard] {0},{1},{2}";
                var result = mapper.Map<List<ERPCommonDashboardVM>>(_fMSUnitOfWork.usp_ERPCommonDashboard_ResultRepository.ExecuteQuery(spQuery, parameters));
                return result.ToDataSourceResult(request);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSourceResult GetERPCommonDetailReportByCount(DataSourceRequest request, ERPDashboardCommonParameterVM model)
        {
            try
            {
                object[] parameters = { model.StartDate, model.EndDate, model.ReportType, model.DepartmentId, model.SubDepartmentId, model.BankId };
                string spQuery = "[FMS].[usp_ERPCommonDashboardDetail] {0},{1},{2},{3},{4},{5}";
                var result = mapper.Map<List<ERPCommonDashboardDetailVM>>(_fMSUnitOfWork.usp_ERPCommonDashboardDetail_ResultRepository.ExecuteQuery(spQuery, parameters));
                return result.ToDataSourceResult(request);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSourceResult GetAllProjectsReportTotalCount(DataSourceRequest request, ERPDashboardCommonParameterVM model)
        {
            try
            {
                object[] parameters = { model.ReportType };
                string spQuery = "[Epms].[usp_ProjectAllReports_s] {0}";
                var result = mapper.Map<List<ProjectReportVM>>(_fMSUnitOfWork.usp_ProjectAllReports_s_ResultRepository.ExecuteQuery(spQuery, parameters));
                return result.ToDataSourceResult(request);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSourceResult GetProjectReportByWorkCircle(DataSourceRequest request, ERPDashboardCommonParameterVM model)
        {
            try
            {
                object[] parameters = { model.WorkCircleId, model.ReportType };
                string spQuery = "[Epms].[usp_ProjectReportsByWorkCircle_new] {0}, {1}";
                var result = mapper.Map<List<ProjectReportsWorkCircleWiseVM>>(_fMSUnitOfWork.usp_ProjectReportsByWorkCircle_new_ResultRepository.ExecuteQuery(spQuery, parameters));
                return result.ToDataSourceResult(request);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSourceResult GetWorkCodeListAsDataSource(DataSourceRequest request, WorkCodeViewModel wcvm)
        {
            var list = (from wc in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>()
                        let dv = _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(x => x.DivisionId == wc.WorkDepartmentId)
                        let lzr = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(l => l.LedgerId == wc.LedgerId)
                        let dpt = _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>().FirstOrDefault(d => d.DepartmentId == wc.DepartmentId)
                        let btm = _fMSUnitOfWork.DbEntityContext.Set<BudgetTypeMaster>().FirstOrDefault(d => d.BudgetTypeId == wc.WorkCodeTypeId)
                        let pbt = _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudgetType>().FirstOrDefault(d => d.BudgetId == btm.RefId)
                        where (wcvm.DepartmentId == null || wc.DepartmentId == wcvm.DepartmentId)
                        && (wcvm.WorkDepartmentId == null || wc.WorkDepartmentId == wcvm.WorkDepartmentId)
                        && (wcvm.WorkId == 0 || wc.WorkId == wcvm.WorkId)
                        && (wcvm.LedgerId == null || wc.LedgerId == wcvm.LedgerId)
                        && (wcvm.WorkCodeTypeId == null || wc.WorkCodeTypeId == wcvm.WorkCodeTypeId)
                        && (wcvm.BudgetTypeRefId == null || btm.RefId == wcvm.BudgetTypeRefId)
                        && (wcvm.IsActive == null || wc.IsActive == wcvm.IsActive)
                        select new WorkCodeViewModel
                        {
                            WorkId = wc.WorkId,
                            WorkCodeId = wc.WorkCodeId,
                            WorkCodeDescription = wc.WorkCodeDescription,
                            WorkAccountCode = wc.WorkAccountCode,
                            DepartmentId = wc.DepartmentId,
                            Department = dpt != null ? dpt.DepartmentName : "Administration",
                            WorkDepartmentId = wc.WorkDepartmentId,
                            WorkDepartment = dv.DivisionName,
                            DivisionId = wc.WorkDepartmentId,
                            Division = dv != null ? dv.DivisionName : "",
                            LedgerId = wc.LedgerId,
                            BudgetTypeId = btm.BudgetTypeId,
                            BudgetType = pbt != null ? pbt.BudgetType : "",
                            BudgetTypeRefId = btm.RefId,
                            WorkCodeTypeId = wc.WorkCodeTypeId,
                            WorkCodeType = btm.BudgetTypeName,
                            LegacyAccountCode = wc.LegacyAccountCode,
                            LedgerName = lzr != null ? lzr.LedgerName : wc.COALedgerDetail.LedgerName,
                            LedgerTypeId = lzr != null ? lzr.AccountCategoryId : wc.COALedgerDetail.AccountCategoryId,
                            LedgerType = lzr != null ? lzr.COACategoryMaster.AccountCategoryDescription : wc.COALedgerDetail.COACategoryMaster.AccountCategoryDescription,
                            IsActive = wc.IsActive,
                            WorkType = wc.WorkType != null ? wc.WorkType : "EXPENSES",
                            DivisionCode = dv.DivisionCode,
                            PrefixCode = dv.PrefixCode,
                            PrimaryCode = pbt.BudgetCode,
                            DerivedCode = btm.BudgetCode,
                            SuffixCode = wc.WorkCodeId.Substring(wc.WorkCodeId.Length - 3),
                            //SuffixCode = new string(wc.WorkCodeId.Reverse().Take(3).Reverse().ToArray()),
                            ConfigCode = btm.ConfigCode,
                            UserRefId = _LoginUser.UserID
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetAccountLedgerListAsDataSource(DataSourceRequest request, LedgerDetailViewModel ldvm)
        {
            var list = (from ledger in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>()
                        where (ldvm.AccountCategoryId == null || ledger.AccountCategoryId == ldvm.AccountCategoryId)
                        && (ldvm.AccountHeadId == null || ledger.AccountHeadId == ldvm.AccountHeadId)
                        && (ldvm.PrimaryAccountId == null || ledger.PrimaryAccountId == ldvm.PrimaryAccountId)
                        && (ldvm.IntemediateAccountId == null || ledger.IntemediateAccountId == ldvm.IntemediateAccountId)
                        && (ldvm.DivisionalAccountId == null || ledger.DivisionalAccountId == ldvm.DivisionalAccountId)
                        && (ldvm.LedgerId == 0 || ledger.LedgerId == ldvm.LedgerId)
                        select new LedgerDetailViewModel
                        {
                            LedgerId = ledger.LedgerId,
                            LedgerName = ledger.LedgerName,
                            AccountTypeId = ledger.AccountTypeId,
                            AccountType = ledger.COAAccountType.AccountCategoryDescription,
                            AccountLedegerCode = ledger.AccountLedegerCode,
                            AccountCategoryId = ledger.AccountCategoryId,
                            AccountCategory = ledger.COACategoryMaster.AccountCategoryDescription,
                            AccountHeadId = ledger.AccountHeadId,
                            AccountHead = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == ledger.AccountHeadId).LedgerName,
                            PrimaryAccountId = ledger.PrimaryAccountId,
                            PrimaryAccount = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == ledger.PrimaryAccountId).LedgerName,
                            IntemediateAccountId = ledger.IntemediateAccountId,
                            IntermediateAccount = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == ledger.IntemediateAccountId).LedgerName,
                            DivisionalAccountId = ledger.DivisionalAccountId,
                            DivisionalAccount = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == ledger.DivisionalAccountId).LedgerName,
                            LogicalDigit = ledger.LogicalDigit,
                            OpeningBalance = ledger.OpeningBalance,
                            Description = ledger.Description
                        });
            return list?.ToDataSourceResult(request);
        }

        public WorkCodeViewModel SaveWorkcodeLedgerMapping(WorkCodeViewModel model)
        {
            var workcode = _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(w => w.WorkId == model.WorkId);
            workcode.LedgerId = model.LedgerId;
            _fMSUnitOfWork.Save();
            model.ReturnTypeId = 1;
            return model;
        }

        public DataSourceResult GetAccountLedgerByTypeAsDataSource(DataSourceRequest request, LedgerDetailViewModel ldvm)
        {
            if (ldvm.AccountType == "AccountHead")
            {
                var list = (from ledger in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>()
                            where ledger.AccountHeadId == null && (ldvm.AccountCategoryId == null || ledger.AccountCategoryId == ldvm.AccountCategoryId)
                            select new LedgerDetailViewModel
                            {
                                LedgerId = ledger.LedgerId,
                                LedgerName = ledger.LedgerName,
                                AccountTypeId = ledger.AccountTypeId,
                                AccountType = ledger.COAAccountType.AccountCategoryDescription,
                                AccountLedegerCode = ledger.AccountLedegerCode,
                                AccountCategoryId = ledger.AccountCategoryId,
                                AccountCategory = ledger.COACategoryMaster.AccountCategoryDescription,
                                AccountHeadId = ledger.AccountHeadId,
                                AccountHead = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == ledger.AccountHeadId).LedgerName,
                                PrimaryAccountId = ledger.PrimaryAccountId,
                                PrimaryAccount = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == ledger.PrimaryAccountId).LedgerName,
                                IntemediateAccountId = ledger.IntemediateAccountId,
                                IntermediateAccount = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == ledger.IntemediateAccountId).LedgerName,
                                DivisionalAccountId = ledger.DivisionalAccountId,
                                DivisionalAccount = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == ledger.DivisionalAccountId).LedgerName,
                                LogicalDigit = ledger.LogicalDigit,
                                OpeningBalance = ledger.OpeningBalance,
                                Description = ledger.Description
                            });
                return list?.ToDataSourceResult(request);
            }
            else if (ldvm.AccountType == "PrimaryAccount")
            {
                var list = (from ledger in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>()
                            where ledger.PrimaryAccountId == null
                            && (ledger.AccountHeadId != null || ledger.AccountHeadId == ldvm.AccountHeadId)
                            && (ldvm.AccountCategoryId == null || ledger.AccountCategoryId == ldvm.AccountCategoryId)
                            select new LedgerDetailViewModel
                            {
                                LedgerId = ledger.LedgerId,
                                LedgerName = ledger.LedgerName,
                                AccountTypeId = ledger.AccountTypeId,
                                AccountType = ledger.COAAccountType.AccountCategoryDescription,
                                AccountLedegerCode = ledger.AccountLedegerCode,
                                AccountCategoryId = ledger.AccountCategoryId,
                                AccountCategory = ledger.COACategoryMaster.AccountCategoryDescription,
                                AccountHeadId = ledger.AccountHeadId,
                                AccountHead = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == ledger.AccountHeadId).LedgerName,
                                PrimaryAccountId = ledger.PrimaryAccountId,
                                PrimaryAccount = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == ledger.PrimaryAccountId).LedgerName,
                                IntemediateAccountId = ledger.IntemediateAccountId,
                                IntermediateAccount = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == ledger.IntemediateAccountId).LedgerName,
                                DivisionalAccountId = ledger.DivisionalAccountId,
                                DivisionalAccount = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == ledger.DivisionalAccountId).LedgerName,
                                LogicalDigit = ledger.LogicalDigit,
                                OpeningBalance = ledger.OpeningBalance,
                                Description = ledger.Description
                            });
                return list?.ToDataSourceResult(request);
            }
            else if (ldvm.AccountType == "IntermediateAccount")
            {
                var list = (from ledger in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>()
                            where ledger.IntemediateAccountId == null
                            && (ledger.AccountHeadId != null || ledger.AccountHeadId == ldvm.AccountHeadId)
                            && (ledger.PrimaryAccountId != null || ledger.PrimaryAccountId == ldvm.PrimaryAccountId)
                            && (ldvm.AccountCategoryId == null || ledger.AccountCategoryId == ldvm.AccountCategoryId)
                            select new LedgerDetailViewModel
                            {
                                LedgerId = ledger.LedgerId,
                                LedgerName = ledger.LedgerName,
                                AccountTypeId = ledger.AccountTypeId,
                                AccountType = ledger.COAAccountType.AccountCategoryDescription,
                                AccountLedegerCode = ledger.AccountLedegerCode,
                                AccountCategoryId = ledger.AccountCategoryId,
                                AccountCategory = ledger.COACategoryMaster.AccountCategoryDescription,
                                AccountHeadId = ledger.AccountHeadId,
                                AccountHead = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == ledger.AccountHeadId).LedgerName,
                                PrimaryAccountId = ledger.PrimaryAccountId,
                                PrimaryAccount = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == ledger.PrimaryAccountId).LedgerName,
                                IntemediateAccountId = ledger.IntemediateAccountId,
                                IntermediateAccount = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == ledger.IntemediateAccountId).LedgerName,
                                DivisionalAccountId = ledger.DivisionalAccountId,
                                DivisionalAccount = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == ledger.DivisionalAccountId).LedgerName,
                                LogicalDigit = ledger.LogicalDigit,
                                OpeningBalance = ledger.OpeningBalance,
                                Description = ledger.Description
                            });
                return list?.ToDataSourceResult(request);
            }
            else if (ldvm.AccountType == "DivisionalAccount")
            {
                var list = (from ledger in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>()
                            where ledger.DivisionalAccountId == null
                            && (ledger.AccountHeadId != null || ledger.AccountHeadId == ldvm.AccountHeadId)
                            && (ledger.PrimaryAccountId != null || ledger.PrimaryAccountId == ldvm.PrimaryAccountId)
                            && (ledger.IntemediateAccountId != null || ledger.IntemediateAccountId == ldvm.IntemediateAccountId)
                            && (ldvm.AccountCategoryId == null || ledger.AccountCategoryId == ldvm.AccountCategoryId)
                            select new LedgerDetailViewModel
                            {
                                LedgerId = ledger.LedgerId,
                                LedgerName = ledger.LedgerName,
                                AccountTypeId = ledger.AccountTypeId,
                                AccountType = ledger.COAAccountType.AccountCategoryDescription,
                                AccountLedegerCode = ledger.AccountLedegerCode,
                                AccountCategoryId = ledger.AccountCategoryId,
                                AccountCategory = ledger.COACategoryMaster.AccountCategoryDescription,
                                AccountHeadId = ledger.AccountHeadId,
                                AccountHead = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == ledger.AccountHeadId).LedgerName,
                                PrimaryAccountId = ledger.PrimaryAccountId,
                                PrimaryAccount = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == ledger.PrimaryAccountId).LedgerName,
                                IntemediateAccountId = ledger.IntemediateAccountId,
                                IntermediateAccount = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == ledger.IntemediateAccountId).LedgerName,
                                DivisionalAccountId = ledger.DivisionalAccountId,
                                DivisionalAccount = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == ledger.DivisionalAccountId).LedgerName,
                                LogicalDigit = ledger.LogicalDigit,
                                OpeningBalance = ledger.OpeningBalance,
                                Description = ledger.Description
                            });
                return list?.ToDataSourceResult(request);
            }
            else
            {
                return null;
            }
        }
        //OBSELETE
        public DataSourceResult GetReportType(DataSourceRequest request)
        {
            //var config = GetDataFMS<Model.DbContextEntities.FMSEntityDataModel.Configuration>();
            var reportList = (from type in _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>()
                              where type.ConfigType == "ReportType"
                              select new ConfigurationVM
                              {
                                  ConfigurationId = type.ConfigId.Value,
                                  ConfigText = type.ConfigValue
                              });
            return reportList.ToDataSourceResult(request);
        }

        public DataSourceResult GetTaxType(DataSourceRequest request)
        {
            //var config = GetDataFMS<Model.DbContextEntities.FMSEntityDataModel.Configuration>();
            var reportList = (from type in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>()
                              where type.WorkType.ToUpper() == "DEDUCTION"
                              select new ConfigurationVM
                              {
                                  ConfigurationId = type.WorkId,
                                  ConfigText = type.WorkCodeDescription
                              });
            return reportList.ToDataSourceResult(request);
        }

        public DataSourceResult GetPartyType(DataSourceRequest request)
        {
            //var config = GetDataFMS<Model.DbContextEntities.FMSEntityDataModel.Configuration>();
            var reportList = (from type in _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>()
                              where type.ConfigType == "PARTY_TYPE"
                              select new ConfigurationVM
                              {
                                  ConfigurationId = type.ConfigId.Value,
                                  ConfigId = type.ConfigId,
                                  ConfigText = type.ConfigValue,
                                  ConfigValue = type.ConfigValue,
                                  ConfigType = type.ConfigType
                              });
            return reportList.ToDataSourceResult(request);
        }

        public DataSourceResult GetRequestTypeAsDataSource(DataSourceRequest request, ChangeRequestViewModel crvm)
        {
            var list = (from rqt in _fMSUnitOfWork.DbEntityContext.Set<ChangeRequestType>()
                        where rqt.IsActive == true && (crvm.RequestType == null || rqt.RequestType == crvm.RequestType)
                        select new ChangeRequestViewModel
                        {
                            Id = rqt.Id,
                            RequestId = rqt.RequestId,
                            RequestType = rqt.RequestType,
                            Description = rqt.Description,
                            Priority = rqt.Priority,
                            IsActive = rqt.IsActive
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetConfigurationTypeAsDataSource(DataSourceRequest request, ConfigurationViewModel cvm)
        {
            //var list = (from config in _fMSUnitOfWork.DbEntityContext.Set<Model.DbContextEntities.FMSEntityDataModel.Configuration>()
            //            select new
            //            {
            //                Id = config.ConfigurationId,
            //                ConfigurationId = config.ConfigurationId,
            //                ConfigType = config.ConfigType,
            //                ConfigText = config.ConfigText,
            //                Range = config.Range,
            //                RefId = config.RefId,
            //                Category = config.Category
            //            }).GroupBy(g => new { g.ConfigType }).Select(b => new ConfigurationViewModel
            //            {
            //                ConfigType = b.Key.ConfigType
            //            });
            //return list?.ToDataSourceResult(request);

            var list = (from config in _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>()
                        select new
                        {
                            Id = config.ConfigId,
                            ConfigId = config.ConfigId,
                            ConfigType = config.ConfigType,
                            ConfigValue = config.ConfigValue,
                            ConfigCode = config.ConfigCode,
                            RefId = config.ConfigRefId
                        }).GroupBy(g => new { g.ConfigType }).Select(b => new ConfigurationViewModel
                        {
                            ConfigType = b.Key.ConfigType
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetConfigurationsListAsDataSource(DataSourceRequest request, ConfigurationViewModel cvm)
        {
            var list = (from config in _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>()
                        where (cvm.ConfigType == null || config.ConfigType.ToUpper() == cvm.ConfigType.ToUpper())
                        select new ConfigurationViewModel
                        {
                            Id = config.ConfigId,
                            ConfigurationId = config.ConfigId,
                            ConfigId = config.ConfigId,
                            ConfigType = config.ConfigType,
                            ConfigValue = config.ConfigValue,
                            ConfigText = config.ConfigValue,
                            ConfigCode = config.ConfigCode,
                            ConfigRefType = config.ConfigRefType,
                            ConfigRefId = config.ConfigRefId,
                            RefId = config.ConfigRefId
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetRequestModuleTypeAsDataSource(DataSourceRequest request, ChangeRequestViewModel crvm)
        {
            var list = (from rqt in _fMSUnitOfWork.DbEntityContext.Set<ChangeRequestType>()
                        where rqt.IsActive == true
                        select new
                        {
                            Id = rqt.Id,
                            RequestId = rqt.RequestId,
                            RequestType = rqt.RequestType,
                            Description = rqt.Description,
                            Priority = rqt.Priority,
                            IsActive = rqt.IsActive
                        }).GroupBy(g => new { g.RequestType }).Select(b => new ChangeRequestViewModel
                        {
                            RequestType = b.Key.RequestType
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetAccountCategoryAsDataSource(DataSourceRequest request, AccountViewModel avm)
        {
            var list = (from ctgr in _fMSUnitOfWork.DbEntityContext.Set<COACategoryMaster>()
                        select new AccountViewModel
                        {
                            Id = ctgr.AccountCategoryId,
                            AccountCategoryId = ctgr.AccountCategoryId,
                            AccountCategory = ctgr.AccountCategoryDescription,
                            LedgerCode = ctgr.LedgerCode,
                            CategoryCode = ctgr.CategoryCode,
                            LedgerName = string.Empty
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetLedgerAccountDetailAsDataSource(DataSourceRequest request, AccountViewModel ldvm)
        {
            var list = (from ledger in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>()
                        where (ldvm.AccountCategoryId == null || ledger.AccountCategoryId == ldvm.AccountCategoryId)
                        && (ldvm.AccountTypeId == null || ledger.AccountTypeId == ldvm.AccountTypeId)
                        && (ldvm.AccountHeadId == null || ledger.AccountHeadId == ldvm.AccountHeadId)
                        && (ldvm.PrimaryAccountId == null || ledger.PrimaryAccountId == ldvm.PrimaryAccountId)
                        && (ldvm.IntermediateAccountId == null || ledger.IntemediateAccountId == ldvm.IntermediateAccountId)
                        && (ldvm.DivisionalAccountId == null || ledger.DivisionalAccountId == ldvm.DivisionalAccountId)
                        && (ldvm.LedgerId == null || ledger.LedgerId == ldvm.LedgerId)
                        select new AccountViewModel
                        {
                            Id = ledger.LedgerId,
                            LedgerId = ledger.LedgerId,
                            LedgerName = ledger.LedgerName,
                            AccountTypeId = ledger.AccountTypeId,
                            AccountType = ledger.COAAccountType.AccountCategoryDescription,
                            AccountCode = ledger.COAAccountType.AccountCode,
                            AccountTypeCode = ledger.COAAccountType.AccountCode,
                            AccountLedgerCode = ledger.AccountLedegerCode,
                            AccountCategoryId = ledger.AccountCategoryId,
                            AccountCategory = ledger.COACategoryMaster.AccountCategoryDescription,
                            CategoryCode = ledger.COACategoryMaster.CategoryCode,
                            AccountHeadId = ledger.AccountHeadId,
                            AccountHead = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == ledger.AccountHeadId).LedgerName,
                            AccountHeadCode = "200",
                            PrimaryAccountId = ledger.PrimaryAccountId,
                            PrimaryAccount = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == ledger.PrimaryAccountId).LedgerName,
                            PrimaryCode = "300",
                            IntermediateAccountId = ledger.IntemediateAccountId,
                            IntermediateAccount = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == ledger.IntemediateAccountId).LedgerName,
                            IntermediateCode = "400",
                            DivisionalAccountId = ledger.DivisionalAccountId,
                            DivisionalAccount = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == ledger.DivisionalAccountId).LedgerName,
                            DivisionalCode = "500",
                            LogicalDigit = ledger.LogicalDigit,
                            OpeningBalance = ledger.OpeningBalance,
                            Description = ledger.Description,
                            ReferenceType = ledger.ReferenceType,
                            LedgerAccountNo = ledger.LedgerAccountNo,
                            LedgerCode = ledger.LedgerCode,
                            UserRefId = _LoginUser.UserID
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetNomenclatureInfoListAsDataSource(DataSourceRequest request, NomenclatureViewModel dnvm)
        {
            var list = (from dns in _fMSUnitOfWork.DbEntityContext.Set<NomenclatureInfo>()
                        where (dnvm.FinancialYear == null || dns.FinancialYear.Trim() == dnvm.FinancialYear.Trim())
                        select new NomenclatureViewModel
                        {
                            Id = dns.Id,
                            FinancialYear = dns.FinancialYear,
                            ModuleName = dns.ModuleName,
                            Description = dns.Description,
                            ModuleType = dns.ModuleType,
                            StartDate = dns.StartDate,
                            EndDate = dns.EndDate,
                            Prefix = dns.Prefix,
                            Suffix = dns.Suffix,
                            BodyLength = dns.BodyLength,
                            TotalLength = dns.TotalLength,
                            IsNumeric = dns.IsNumeric,
                            CharacterFill = dns.CharacterFill,
                            StartingNo = dns.StartingNo,
                            EndingNo = dns.EndingNo,
                            CurrentNo = dns.CurrentNo,
                            UDF01 = dns.UDF01,
                            UDF02 = dns.UDF02,
                            UDF03 = dns.UDF03,
                            UDF04 = dns.UDF04,
                            UDF05 = dns.UDF05,
                            CreatedBy = dns.CreatedBy,
                            CreatedOn = dns.CreatedOn,
                            ModifiedBy = dns.ModifiedBy,
                            ModifiedOn = dns.ModifiedOn
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetReceiptHeadAsDataSource(DataSourceRequest request, ReceiptHeadViewModel model)
        {
            var list = (from rh in _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMst>()
                        select new ReceiptHeadViewModel
                        {
                            Id = rh.Id,
                            ReceiptId = rh.ReceiptId.Value,
                            ReceiptHead = rh.ReceiptHead,
                            ReceiptTypeId = rh.ReceiptId,
                            ReceiptType = rh.ReceiptHead,
                            AccountHeadRefId = rh.AccountHeadRefId,
                            Description = rh.Description,
                            IsActive = rh.IsActive,
                            IsInstitutional = rh.IsInstitutional,
                            IsCommercial = rh.IsCommercial,
                            IsResidential = rh.IsResidential,
                            IsIndustrial = rh.IsIndustrial,
                            IsHousing = rh.IsHousing,
                            IsGroupHousing = rh.IsGroupHousing,
                            IsGeneralAdmin = rh.IsGeneralAdmin,
                            IsOther = rh.IsOther,
                            IsSalaryAndBill = rh.IsSalaryAndBill,
                            IsJal = rh.IsJal
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetReceiptSubHeadAsDataSource(DataSourceRequest request, ReceiptHeadViewModel model)
        {
            var list = (from rsh in _fMSUnitOfWork.DbEntityContext.Set<ReceiptSubHeadMst>()
                        join rh in _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMst>() on rsh.ReceiptRefId equals rh.ReceiptId
                        from lzr in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().Where(l => l.LedgerId == rsh.LedgerId).DefaultIfEmpty()
                        where (model.ReceiptRefId == null || rsh.ReceiptRefId == model.ReceiptRefId)
                        select new ReceiptHeadViewModel
                        {
                            Id = rsh.Id,
                            ReceiptSubHeadId = rsh.ReceiptSubHeadId,
                            ReceiptSubHead = rsh.ReceiptSubHead,
                            ReceiptRefId = rsh.ReceiptRefId,
                            IsActive = rsh.IsActive,
                            IsGSTApplied = rsh.IsGSTApplied,
                            LedgerId = rsh.LedgerId,
                            LedgerName = lzr.LedgerName,
                            ReceiptHead = rh.ReceiptHead
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetMappedPropertySectorAsDataSource(DataSourceRequest request, VUPropertySectorVM model)
        {
            var list = (from rsh in _fMSUnitOfWork.DbEntityContext.Set<VUPropertySector>()
                        where (model.ERP_SectorId == 0 || rsh.ERP_SectorId == model.ERP_SectorId)
                        select new VUPropertySectorVM
                        {
                            ERP_SectorId = rsh.ERP_SectorId,
                            ERP_SectorName = rsh.ERP_SectorName,
                            PIMS_SectorId = rsh.PIMS_SectorId,
                            PIMS_SectorName = rsh.PIMS_SectorName
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetMappedPropertyBlockAsDataSource(DataSourceRequest request, VUPropertyBlockVM model)
        {
            var list = (from rsh in _fMSUnitOfWork.DbEntityContext.Set<VUPropertyBlock>()
                        where (model.ERP_BlockId == 0 || rsh.ERP_BlockId == model.ERP_BlockId)
                        select new VUPropertyBlockVM
                        {
                            ERP_BlockId = rsh.ERP_BlockId,
                            ERP_BlockName = rsh.ERP_BlockName,
                            PIMS_BlockId = rsh.PIMS_BlockId,
                            PIMS_BlockName = rsh.PIMS_BlockName
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetBudgetTypeMasterAsDataSource(DataSourceRequest request, BudgetTypeViewModel model)
        {
            var list = (from rsh in _fMSUnitOfWork.DbEntityContext.Set<BudgetTypeMaster>()
                        join pbt in _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudgetType>() on rsh.RefId equals pbt.BudgetId
                        //let pbt = _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudgetType>().FirstOrDefault(x=>x.BudgetId==rsh.RefId)
                        select new BudgetTypeViewModel
                        {
                            Id = rsh.Id,
                            BudgetTypeId = rsh.BudgetTypeId,
                            BudgetTypeName = rsh.BudgetTypeName,
                            RefId = rsh.RefId,
                            ConfigId = rsh.ConfigId,
                            IsActive = rsh.IsActive,
                            Description = rsh.Description,
                            BudgetCode = rsh.BudgetCode,
                            ConfigCode = rsh.ConfigCode,
                            PrimaryBudgetRefId = rsh.RefId,
                            PrimaryBudgetType = pbt != null ? pbt.BudgetType : null,
                            PrimaryCode = pbt != null ? pbt.BudgetCode : null
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetDivisionListAsDataSource(DataSourceRequest request, DivisionMasterVM model)
        {
            var list = (from rsh in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>()
                        let dpt = _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>().FirstOrDefault(d => d.DepartmentId == rsh.DepartmentId)
                        where (model.DepartmentId == null || rsh.DepartmentId == model.DepartmentId)
                        && (model.DivisionId == 0 || rsh.DivisionId == model.DivisionId)
                        && (model.IsActive == null || rsh.IsActive == model.IsActive)
                        select new DepartmentDivisionVM
                        {
                            Id = rsh.Id,
                            DivisionId = rsh.DivisionId,
                            Division = rsh.DivisionName,
                            DepartmentId = rsh.DepartmentId,
                            Department = dpt != null ? dpt.DepartmentName : "",
                            DivisionCode = rsh.DivisionCode,
                            PrefixCode = rsh.PrefixCode,
                            PIMS_DepartmentId = rsh.PIMSDeptId,
                            IsActive = rsh.IsActive,
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetDivisionAreaListAsDataSource(DataSourceRequest request, DivisionAreaMasterVM model)
        {
            var list = (from rsh in _fMSUnitOfWork.DbEntityContext.Set<DivisionAreaMaster>()
                        join dvz in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>() on rsh.DivisionId equals dvz.DivisionId
                        let sect = _fMSUnitOfWork.DbEntityContext.Set<Sector>().FirstOrDefault(s => s.SectorId == rsh.SectorId)
                        let vilg = _fMSUnitOfWork.DbEntityContext.Set<Village>().FirstOrDefault(s => s.VillageId == rsh.VillageId)
                        where (model.DivisionId == null || rsh.DivisionId == model.DivisionId)
                        && (model.IsActive == null || rsh.IsActive == model.IsActive)
                        select new DivisionAreaMasterVM
                        {
                            Id = rsh.Id,
                            DivisionId = rsh.DivisionId,
                            Division = dvz.DivisionName,
                            AreaType = rsh.AreaType,
                            SectorId = rsh.SectorId,
                            Sector = sect.SectorName,
                            VillageId = rsh.VillageId,
                            Village = vilg.VillageName,
                            IsActive = rsh.IsActive,
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetDepartmentListAsDataSource(DataSourceRequest request, DepartmentMasterVM model)
        {
            var _DepartmentList = _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>().ToList();
            var result = mapper.Map<List<DepartmentMasterVM>>(_DepartmentList);
            return result.ToDataSourceResult(request);
        }

        public DivisionMasterVM SaveDivisionDetail(DivisionMasterVM model)
        {
            if (model != null)
            {
                if (model.Id > 0)
                {
                    var _division = _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(d => d.Id == model.Id);
                    if (_division != null)
                    {
                        var _dvzn1 = _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(d => d.Id == model.Id && d.DivisionName == model.DivisionName);
                        var _dvzn2 = _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(d => d.DivisionName == model.DivisionName);
                        if (_dvzn1 != null)
                        {
                            _division.DivisionName = model.DivisionName;
                            _division.IsActive = model.IsActive;
                            _division.ModifiedBy = _LoginUser.UserID;
                            _division.ModifiedOn = DateTime.Now;
                        }
                        else
                        {
                            if (_dvzn2 == null)
                            {
                                _division.DivisionName = model.DivisionName;
                                _division.IsActive = model.IsActive;
                                _division.ModifiedBy = _LoginUser.UserID;
                                _division.ModifiedOn = DateTime.Now;
                            }
                        }

                        _fMSUnitOfWork.DbEntityContext.SaveChanges();
                    }
                }
                else
                {
                    var _divisionId = _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().OrderByDescending(x => x.DivisionId).FirstOrDefault().DivisionId;
                    var _DIVISION = new DivisionMaster
                    {
                        DivisionId = _divisionId + 1,
                        DivisionName = model.DivisionName,
                        DepartmentId = model.DepartmentId,
                        IsActive = model.IsActive,
                        CreatedBy = _LoginUser.UserID,
                        CreatedOn = DateTime.Now
                    };
                    _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().Add(_DIVISION);
                    _fMSUnitOfWork.DbEntityContext.SaveChanges();
                    model.Id = _DIVISION.Id;
                }
            }
            return model;
        }

        public string SaveDivisionAreaList(List<DivisionAreaMasterVM> listvm)
        {
            var message = string.Empty;
            if (listvm != null && listvm.Count > 0)
            {
                foreach (var item in listvm)
                {
                    if (item.DivisionId != null && item.DivisionId > 0)
                    {
                        if (item.AreaType == "SECTOR")
                        {
                            var _divarea1 = _fMSUnitOfWork.DbEntityContext.Set<DivisionAreaMaster>().FirstOrDefault(x => x.DivisionId == item.DivisionId && x.SectorId == item.SectorId);
                            if (_divarea1 != null)
                            {
                                _fMSUnitOfWork.DbEntityContext.Set<DivisionAreaMaster>().Remove(_divarea1);
                            }
                        }
                        if (item.AreaType == "VILLAGE")
                        {
                            var _divarea2 = _fMSUnitOfWork.DbEntityContext.Set<DivisionAreaMaster>().FirstOrDefault(x => x.DivisionId == item.DivisionId && x.VillageId == item.VillageId);
                            if (_divarea2 != null)
                            {
                                _fMSUnitOfWork.DbEntityContext.Set<DivisionAreaMaster>().Remove(_divarea2);
                            }
                        }

                        var _dvarea = new DivisionAreaMaster
                        {
                            DivisionId = item.DivisionId,
                            AreaType = item.AreaType,
                            SectorId = item.SectorId,
                            VillageId = item.VillageId,
                            IsActive = item.IsActive,
                            CreatedBy = _LoginUser.UserID,
                            CreatedOn = DateTime.Now
                        };
                        _fMSUnitOfWork.DbEntityContext.Set<DivisionAreaMaster>().Add(_dvarea);
                        _fMSUnitOfWork.DbEntityContext.SaveChanges();
                        message = "SUCCESS";
                    }
                }
            }
            return message;
        }

        public DataSourceResult GetSectorListAsDataSource(DataSourceRequest request, SectorVM model)
        {
            var _SectorList = _fMSUnitOfWork.DbEntityContext.Set<SectorMaster>().ToList();
            var result = mapper.Map<List<SectorVM>>(_SectorList);
            return result.ToDataSourceResult(request);
        }

        public DataSourceResult GetVillageListAsDataSource(DataSourceRequest request, VillageVM model)
        {
            var _VillageList = _fMSUnitOfWork.DbEntityContext.Set<Village>().ToList();
            var result = mapper.Map<List<VillageVM>>(_VillageList);
            return result.ToDataSourceResult(request);
        }

        public DataSourceResult GetDivisionUserAsDataSource(DataSourceRequest request, UserWorkCircleMasterVM model)
        {
            //var LoginUserList = _pIMSUnitOfWork.DbEntityContext.Set<UmUserMaster>().ToList();

            var users = (from dusr in _fMSUnitOfWork.DbEntityContext.Set<UserWorkCircleMaster>()
                         join dvzn in _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>() on dusr.WorkCircleId equals dvzn.DivisionId
                         //join lusr in LoginUserList on dusr.UserId equals lusr.UserRefId
                         let lusr = _fMSUnitOfWork.DbEntityContext.Set<VUApplicationUser>().FirstOrDefault(x => x.UserRefId == dusr.UserId)
                         select new UserWorkCircleMasterVM
                         {
                             Id = dusr.Id,
                             UserId = dusr.UserId,
                             UserCode = lusr != null ? lusr.UserName : "",
                             UserName = lusr != null ? (lusr.FirstName + (lusr.MiddleName != null ? (" " + lusr.MiddleName + " ") : " ") + lusr.LastName) : "",
                             WorkCircleId = dusr.WorkCircleId,
                             WorkCircleName = dvzn.DivisionName,
                             IsActive = lusr != null ? lusr.IsActive : false
                         });

            return users.ToDataSourceResult(request);
        }

        public DataSourceResult GetPartyListAsDataSource(DataSourceRequest request, PartyMasterVM model)
        {
            var list = (from pat in _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>()
                        let ptype = _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>().FirstOrDefault(c => c.ConfigId == pat.PartyTypeId && c.ConfigType.ToUpper()=="PARTY_TYPE")
                        let entity = _fMSUnitOfWork.DbEntityContext.Set<FMSConfiguration>().FirstOrDefault(c => c.ConfigId == pat.EntityTypeId && c.ConfigType.ToUpper() == "ENTITY_TYPE")
                        where (model.PartyTypeId == null || pat.PartyTypeId == model.PartyTypeId)
                        && (model.PartyCode == null || pat.PartyCode == model.PartyCode)
                        && (model.PanNo == null || pat.PanNo == model.PanNo)
                        && (model.GSTNo == null || pat.GSTNo == model.GSTNo)
                        && (model.PartyAcno == null || pat.PartyAcno == model.PartyAcno)
                        && (model.PartyId == 0 || pat.PartyId == model.PartyId)
                        select new PartyMasterVM
                        {
                            PartyId = pat.PartyId,
                            PartyName = pat.PartyName,
                            PartyTypeId = pat.PartyTypeId,
                            PartyCode = pat.PartyCode,
                            LedgerName = pat.LedgerName,
                            IsActive = pat.IsActive,
                            BankName = pat.BankName,
                            BranchName = pat.BranchName,
                            IFSCode = pat.IFSCode,
                            PartyAcno = pat.PartyAcno,
                            PanNo = pat.PanNo,
                            GSTNo = pat.GSTNo,
                            PhoneNo = pat.PhoneNo,
                            MobileNo = pat.MobileNo,
                            EmailId = pat.EmailId,
                            PartyAddress = pat.PartyAddress,
                            CorrespondenceAddress = pat.CorrespondenceAddress,
                            TinTanNo = pat.TinTanNo,
                            ServiceTaxNo = pat.ServiceTaxNo,
                            EntityTypeId = pat.EntityTypeId,
                            EntityType = entity != null ? entity.ConfigValue : "",
                            AuthorizedSignatory = pat.AuthorizedSignatory,
                            EmployeeId = pat.EmployeeId,
                            Gender = pat.Gender,
                            FatherName = pat.FatherName,
                            MotherName = pat.MotherName,
                            MaritalStatus = pat.MaritalStatus,
                            AadhaarNumber = pat.AadhaarNumber,
                            CreatedBy = pat.CreatedBy,
                            CreatedOn = pat.CreatedOn,
                            ModifiedBy = pat.ModifiedBy,
                            ModifiedOn = pat.ModifiedOn,
                            OrganizationId = pat.OrganizationId,
                            CategoryID = pat.CategoryID,
                            OccupationID = pat.OccupationID,
                            Religion = pat.Religion,
                            FaxNumber = pat.FaxNumber,
                            YearlyTurnover = pat.YearlyTurnover,
                            AnnualIncome = pat.AnnualIncome,
                            PartyTypeName = ptype != null ? ptype.ConfigValue : "",
                            PartyWithCode = pat.PartyName + " [" + pat.PartyCode + "]",
                            IsBeneficiary = pat.IsBeneficiary == true ? true : false,
                            BeneficiaryName = pat.BeneficiaryName,
                            BeneficiaryAddress = pat.BeneficiaryAddress,
                            BeneficiaryMobileNo = pat.BeneficiaryMobileNo,
                            BeneficiaryEmail = pat.BeneficiaryEmail,
                            BeneficiaryAccountNo = pat.BeneficiaryAccountNo,
                            BeneficiaryBank = pat.BeneficiaryBank,
                            BeneficiaryBankBranch = pat.BeneficiaryBankBranch,
                            BeneficiaryIFSC = pat.BeneficiaryIFSC,
                            BeneficiaryPAN = pat.BeneficiaryPAN,
                            BeneficiaryGSTNo = pat.BeneficiaryGSTNo
                        });
            return list?.ToDataSourceResult(request);
        }

        public PartyMasterVM SavePartyMaster(PartyMasterVM partyVM)
        {
            if (!string.IsNullOrEmpty(partyVM.ActionType) && partyVM.ActionType.ToUpper() == "STATUSCHANGE")
            {
                var _ExParty = _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>().FirstOrDefault(p => p.PartyId == partyVM.PartyId);
                var flag = _ExParty.IsActive == true ? false : true;
                _ExParty.IsActive = flag;
                _fMSUnitOfWork.DbEntityContext.SaveChanges();
                partyVM.Message = "SUCCESS";
            }
            else
            {
                if (partyVM.PartyId > 0)
                {
                    var _ExParty = _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>().FirstOrDefault(p => p.PartyId == partyVM.PartyId);
                    if (_ExParty != null)
                    {
                        _ExParty.PartyName = partyVM.PartyName;
                        _ExParty.PartyTypeId = partyVM.PartyTypeId;
                        _ExParty.PartyCode = partyVM.PartyCode;
                        _ExParty.LedgerName = partyVM.PartyName;
                        _ExParty.IsActive = partyVM.IsActive;
                        _ExParty.BankName = partyVM.BankName;
                        _ExParty.BranchName = partyVM.BranchName;
                        _ExParty.IFSCode = partyVM.IFSCode;
                        _ExParty.PartyAcno = partyVM.PartyAcno;
                        _ExParty.PanNo = partyVM.PanNo;
                        _ExParty.GSTNo = partyVM.GSTNo;
                        _ExParty.PhoneNo = partyVM.PhoneNo;
                        _ExParty.MobileNo = partyVM.MobileNo;
                        _ExParty.EmailId = partyVM.EmailId;
                        _ExParty.PartyAddress = partyVM.PartyAddress;
                        _ExParty.CorrespondenceAddress = partyVM.CorrespondenceAddress;
                        _ExParty.TinTanNo = partyVM.TinTanNo;
                        _ExParty.ServiceTaxNo = partyVM.ServiceTaxNo;
                        _ExParty.EntityTypeId = partyVM.EntityTypeId;
                        _ExParty.AuthorizedSignatory = partyVM.AuthorizedSignatory;
                        _ExParty.EmployeeId = partyVM.EmployeeId;
                        _ExParty.Gender = partyVM.Gender;
                        _ExParty.FatherName = partyVM.FatherName;
                        _ExParty.MotherName = partyVM.MotherName;
                        _ExParty.MaritalStatus = partyVM.MaritalStatus;
                        _ExParty.AadhaarNumber = partyVM.AadhaarNumber;
                        _ExParty.ModifiedBy = _LoginUser.UserID;
                        _ExParty.ModifiedOn = DateTime.Now;
                        _ExParty.OrganizationId = partyVM.OrganizationId;
                        _ExParty.CategoryID = partyVM.CategoryID;
                        _ExParty.OccupationID = partyVM.OccupationID;
                        _ExParty.Religion = partyVM.Religion;
                        _ExParty.FaxNumber = partyVM.FaxNumber;
                        _ExParty.YearlyTurnover = partyVM.YearlyTurnover;
                        _ExParty.AnnualIncome = partyVM.AnnualIncome;

                        //new update
                        _ExParty.IsBeneficiary = partyVM.IsBeneficiary;
                        _ExParty.BeneficiaryName = partyVM.BeneficiaryName;
                        _ExParty.BeneficiaryAddress = partyVM.BeneficiaryAddress;
                        _ExParty.BeneficiaryAccountNo = partyVM.BeneficiaryAccountNo;
                        _ExParty.BeneficiaryBank = partyVM.BeneficiaryBank;
                        _ExParty.BeneficiaryBankBranch = partyVM.BeneficiaryBankBranch;
                        _ExParty.BeneficiaryIFSC = partyVM.BeneficiaryIFSC;
                        _ExParty.BeneficiaryEmail = partyVM.BeneficiaryEmail;
                        _ExParty.BeneficiaryMobileNo = partyVM.BeneficiaryMobileNo;
                        _ExParty.BeneficiaryPAN = partyVM.BeneficiaryPAN;
                        _ExParty.BeneficiaryGSTNo = partyVM.BeneficiaryGSTNo;

                        _fMSUnitOfWork.DbEntityContext.SaveChanges();
                        partyVM.Message = "SUCCESS";
                    }
                    else
                    {
                        partyVM.Message = "FAILED";
                    }
                }
                else
                {
                    var party = new PartyMaster
                    {
                        PartyName = partyVM.PartyName,
                        PartyTypeId = partyVM.PartyTypeId,
                        //PartyCode = partyVM.PartyCode,
                        LedgerName = partyVM.PartyName,
                        IsActive = true,
                        BankName = partyVM.BankName,
                        BranchName = partyVM.BranchName,
                        IFSCode = partyVM.IFSCode,
                        PartyAcno = partyVM.PartyAcno,
                        PanNo = partyVM.PanNo,
                        GSTNo = partyVM.GSTNo,
                        PhoneNo = partyVM.PhoneNo,
                        MobileNo = partyVM.MobileNo,
                        EmailId = partyVM.EmailId,
                        PartyAddress = partyVM.PartyAddress,
                        CorrespondenceAddress = partyVM.CorrespondenceAddress,
                        TinTanNo = partyVM.TinTanNo,
                        ServiceTaxNo = partyVM.ServiceTaxNo,
                        EntityTypeId = partyVM.EntityTypeId,
                        AuthorizedSignatory = partyVM.AuthorizedSignatory,
                        EmployeeId = partyVM.EmployeeId,
                        Gender = partyVM.Gender,
                        FatherName = partyVM.FatherName,
                        MotherName = partyVM.MotherName,
                        MaritalStatus = partyVM.MaritalStatus,
                        AadhaarNumber = partyVM.AadhaarNumber,
                        CreatedBy = _LoginUser.UserID,
                        CreatedOn = DateTime.Now,
                        OrganizationId = partyVM.OrganizationId,
                        CategoryID = partyVM.CategoryID,
                        OccupationID = partyVM.OccupationID,
                        Religion = partyVM.Religion,
                        FaxNumber = partyVM.FaxNumber,
                        YearlyTurnover = partyVM.YearlyTurnover,
                        AnnualIncome = partyVM.AnnualIncome,
                        //new update
                        IsBeneficiary = partyVM.IsBeneficiary,
                        BeneficiaryName = partyVM.BeneficiaryName,
                        BeneficiaryAddress = partyVM.BeneficiaryAddress,
                        BeneficiaryAccountNo = partyVM.BeneficiaryAccountNo,
                        BeneficiaryBank = partyVM.BeneficiaryBank,
                        BeneficiaryBankBranch = partyVM.BeneficiaryBankBranch,
                        BeneficiaryIFSC = partyVM.BeneficiaryIFSC,
                        BeneficiaryEmail = partyVM.BeneficiaryEmail,
                        BeneficiaryMobileNo = partyVM.BeneficiaryMobileNo,
                        BeneficiaryPAN = partyVM.BeneficiaryPAN,
                        BeneficiaryGSTNo = partyVM.BeneficiaryGSTNo
                    };

                    _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>().Add(party);
                    _fMSUnitOfWork.DbEntityContext.SaveChanges();
                    partyVM.Message = "SUCCESS";

                    var _partyCode = _fMSUnitOfWork.DbEntityContext.Set<PartyMaster>().FirstOrDefault(c => c.PartyId == party.PartyId).PartyCode;
                    partyVM.PartyCode = _partyCode;

                    //to do
                    var _partyInfo = new PartyInfoMaster
                    {
                        PartyName = partyVM.PartyName,
                        PartyTypeId = partyVM.PartyTypeId,
                        PartyCode = partyVM.PartyCode,
                        IsActive = true,
                        BankName = partyVM.BankName,
                        BranchAddress = partyVM.BranchName,
                        IFSC = partyVM.IFSCode,
                        AccountNo = partyVM.PartyAcno,
                        PAN = partyVM.PanNo,
                        GSTNo = partyVM.GSTNo,
                        PhoneNo = partyVM.PhoneNo,
                        MobileNo = partyVM.MobileNo,
                        Email = partyVM.EmailId,
                        PermanentAddress = partyVM.PartyAddress,
                        CorrespondAddress = partyVM.CorrespondenceAddress,
                        TinTanNo = partyVM.TinTanNo,
                        ServiceTaxNo = partyVM.ServiceTaxNo,
                        PartyEntityId = partyVM.EntityTypeId,
                        AuthorizedSignatory = partyVM.AuthorizedSignatory,
                        //EmployeeId = partyVM.EmployeeId,
                        EmployeeCode = partyVM.EmployeeId,
                        GenderTypeId = partyVM.Gender,
                        FatherName = partyVM.FatherName,
                        MotherName = partyVM.MotherName,
                        MaritalStatusId = partyVM.MaritalStatus,
                        AadharNo = partyVM.AadhaarNumber,
                        CreatedBy = _LoginUser.UserID,
                        CreatedOn = DateTime.Now,
                        OrganizationId = partyVM.OrganizationId,
                        CategoryId = partyVM.CategoryID,
                        OccupationId = partyVM.OccupationID,
                        Religion = partyVM.Religion,
                        FaxNumber = partyVM.FaxNumber,
                        YearlyTurnover = partyVM.YearlyTurnover,
                        AnnualIncome = partyVM.AnnualIncome,
                        IsBeneficiary = partyVM.IsBeneficiary,
                        BeneficiaryName = partyVM.BeneficiaryName,
                        BeneficiaryAddress = partyVM.BeneficiaryAddress,
                        BeneficiaryAccountNo = partyVM.BeneficiaryAccountNo,
                        BeneficiaryBank = partyVM.BeneficiaryBank,
                        BeneficiaryBankBranch = partyVM.BeneficiaryBankBranch,
                        BeneficiaryIFSC = partyVM.BeneficiaryIFSC,
                        BeneficiaryEmail = partyVM.BeneficiaryEmail,
                        BeneficiaryMobileNo = partyVM.BeneficiaryMobileNo,
                        BeneficiaryPAN = partyVM.BeneficiaryPAN,
                        BeneficiaryGSTNo = partyVM.BeneficiaryGSTNo
                    };

                    _fMSUnitOfWork.DbEntityContext.Set<PartyInfoMaster>().Add(_partyInfo);
                    _fMSUnitOfWork.DbEntityContext.SaveChanges();
                }
            }


            return partyVM;
        }

        public ReceiptHeadViewModel SaveReceiptHead(ReceiptHeadViewModel model)
        {
            //var _ExReceipt = _fMSUnitOfWork.DbEntityContext.Set<ReceiptSubHeadMst>().FirstOrDefault(x => x.ReceiptSubHeadId == model.ReceiptSubHeadId);
            //if (_ExReceipt != null)
            //{
            //    _ExReceipt.ReceiptSubHead = model.ReceiptSubHead;
            //    _ExReceipt.ReceiptRefId = model.ReceiptRefId;
            //    _ExReceipt.LedgerId = model.LedgerId;
            //    _ExReceipt.IsActive = model.IsActive;
            //    _ExReceipt.IsGSTApplied = model.IsGSTApplied;
            //    _ExReceipt.ModifiedBy = _LoginUser.UserID.ToString();
            //    _ExReceipt.ModifiedDate = DateTime.Now;
            //    _fMSUnitOfWork.DbEntityContext.SaveChanges();
            //    model.Message = "SUCCESS";
            //}
            //else
            //{
            //    var _receipt = new ReceiptSubHeadMst
            //    {
            //        ReceiptSubHeadId = 0,
            //        ReceiptSubHead = model.ReceiptSubHead,
            //        ReceiptRefId = model.ReceiptRefId,
            //        LedgerId = model.LedgerId,
            //        IsActive = model.IsActive,
            //        IsGSTApplied = model.IsGSTApplied,
            //        CreatedBy = _LoginUser.UserID.ToString(),
            //        CreatedDate = DateTime.Now
            //    };
            //    _fMSUnitOfWork.DbEntityContext.Set<ReceiptSubHeadMst>().Add(_receipt);
            //    _fMSUnitOfWork.DbEntityContext.SaveChanges();
            //    model.Message = "SUCCESS";
            //}
            if(model.ReceiptId > 0)
            {
                var _ExReceipt = _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMaster>().FirstOrDefault(x => x.ReceiptId == model.ReceiptId);
                if (_ExReceipt != null)
                {
                    _ExReceipt.ReceiptHead = model.ReceiptHead;
                    _ExReceipt.ReceiptRefId = model.ReceiptRefId;
                    _ExReceipt.AccountRefId = model.AccountRefId;
                    _ExReceipt.AccountTypeId = model.AccountTypeId;
                    _ExReceipt.LedgerId = model.LedgerId;
                    _ExReceipt.IsInstitutional = model.IsInstitutional;
                    _ExReceipt.IsCommercial = model.IsCommercial;
                    _ExReceipt.IsResidential = model.IsResidential;
                    _ExReceipt.IsIndustrial = model.IsIndustrial;
                    _ExReceipt.IsHousing = model.IsHousing;
                    _ExReceipt.IsGroupHousing = model.IsGroupHousing;
                    _ExReceipt.IsGeneralAdmin = model.IsGeneralAdmin;
                    _ExReceipt.IsSalaryAndBill = model.IsSalaryAndBill;
                    _ExReceipt.IsJal = model.IsJal;
                    _ExReceipt.IsOther = model.IsOther;
                    _ExReceipt.IsActive = model.IsActive;
                    _ExReceipt.IsGSTApplied = model.IsGSTApplied;
                    _ExReceipt.ModifiedBy = _LoginUser.UserID;
                    _ExReceipt.ModifiedDate = DateTime.Now;
                    _fMSUnitOfWork.DbEntityContext.SaveChanges();
                    model.Message = "Receipt Saved Successfully.";
                }
                else
                {
                    model.Message = "Receipt Head doesn't exist.";
                }
            }
            else
            {
                var _ExReceipt = _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMaster>().FirstOrDefault(x => x.ReceiptHead.Trim() == model.ReceiptHead.Trim());
                if(_ExReceipt == null)
                {
                    var _receiptId = _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMaster>().OrderByDescending(x => x.ReceiptId).FirstOrDefault().ReceiptId;
                    var _receipt = new ReceiptHeadMaster
                    {
                        ReceiptId = _receiptId + 1,
                        ReceiptHead = model.ReceiptHead,
                        ReceiptRefId = model.ReceiptRefId,
                        AccountRefId = model.AccountRefId,
                        AccountTypeId = model.AccountTypeId,
                        OtherRefId = model.OtherRefId,
                        LedgerId = model.LedgerId,
                        IsInstitutional = model.IsInstitutional,
                        IsCommercial = model.IsCommercial,
                        IsResidential = model.IsResidential,
                        IsIndustrial = model.IsIndustrial,
                        IsHousing = model.IsHousing,
                        IsGroupHousing = model.IsGroupHousing,
                        IsGeneralAdmin = model.IsGeneralAdmin,
                        IsJal = model.IsJal,
                        IsSalaryAndBill = model.IsSalaryAndBill,
                        IsOther = model.IsOther,
                        IsActive = model.IsActive,
                        IsGSTApplied = model.IsGSTApplied,
                        CreatedBy = _LoginUser.UserID,
                        CreatedDate = DateTime.Now
                    };
                    _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMaster>().Add(_receipt);
                    _fMSUnitOfWork.DbEntityContext.SaveChanges();
                    model.Message = "New Receipt Created Successfully.";
                }
                else
                {
                    model.Message = "Duplicate Receipt can't be generated.";
                }
            }

            return model;
        }

        public DataSourceResult GetEmployeeDetailsAsDataSource(DataSourceRequest request, EmployeeMasterVM model)
        {
            var list = (from emp in _fMSUnitOfWork.DbEntityContext.Set<EmployeeBasicInfo>()
                        where (model.Id == 0 || emp.Id == model.Id)
                        && (model.EmployeeCode == null || emp.EmployeeCode == model.EmployeeCode)
                        && (model.EmployeeType == null || emp.EmployeeType == model.EmployeeType)
                        && (model.MobileNo == null || emp.MobileNo == model.MobileNo)
                        && (model.PAN == null || emp.PAN == model.PAN)
                        && (model.AccountNo == null || emp.AccountNo == model.AccountNo)
                        select new EmployeeBasicInfoVM
                        {
                            Id = emp.Id,
                            EmployeeId = emp.EmployeeId,
                            EmployeeName = emp.EmployeeName,
                            EmployeeCode = emp.EmployeeCode,
                            EmployeeType = emp.EmployeeType,
                            EmployeeTypeId = emp.EmployeeTypeId,
                            EmployeeClassId = emp.EmployeeClassId,
                            Gender = emp.Gender,
                            CategoryId = emp.CategoryId,
                            Category = emp.Category,
                            DateOfBirth = emp.DateOfBirth,
                            JoiningDate = emp.JoiningDate,
                            RetiermentDate = emp.RetiermentDate,
                            PermanentAddress = emp.PermanentAddress,
                            CorrespondAddress = emp.CorrespondAddress,
                            PhoneNo = emp.PhoneNo,
                            MobileNo = emp.MobileNo,
                            PAN = emp.PAN,
                            AadharNo = emp.AadharNo,
                            Email = emp.Email,
                            BankName = emp.BankName,
                            BranchAddress = emp.BranchAddress,
                            IFSCCode = emp.IFSCCode,
                            AccountNo = emp.AccountNo,
                            PaymentModeId = emp.PaymentModeId,
                            PaymentMode = emp.PaymentMode,
                            StatusId = emp.StatusId,
                            IsActive = emp.IsActive,
                            ServiceStatus = emp.ServiceStatus,
                            ServiceStatusId = emp.ServiceStatusId,
                            Description = emp.Description,
                            EDF1 = emp.EDF1,
                            EDF2 = emp.EDF2,
                            EDF3 = emp.EDF3,
                            EDF4 = emp.EDF4,
                            EDF5 = emp.EDF5
                        });
            return list?.ToDataSourceResult(request);
        }

        public EmployeeBasicInfoVM SaveEmployeeBasicInfo(EmployeeBasicInfoVM model)
        {
            var _ExEmp = _fMSUnitOfWork.DbEntityContext.Set<EmployeeBasicInfo>().FirstOrDefault(x => x.EmployeeId == model.EmployeeId);
            if (_ExEmp != null)
            {
                _ExEmp.EmployeeName = model.EmployeeName;
                //_ExEmp.EmployeeCode = "NDA" + model.EmployeeId;
                _ExEmp.EmployeeTypeId = model.EmployeeTypeId;
                _ExEmp.EmployeeType = model.EmployeeType;
                _ExEmp.EmployeeClassId = model.EmployeeClassId;
                _ExEmp.Gender = model.Gender;
                _ExEmp.CategoryId = model.CategoryId;
                _ExEmp.Category = model.Category;
                _ExEmp.DateOfBirth = model.DateOfBirth;
                _ExEmp.JoiningDate = model.JoiningDate;
                _ExEmp.RetiermentDate = model.RetiermentDate != null ? model.RetiermentDate : _ExEmp.DateOfBirth.Value.AddYears(60);
                _ExEmp.PhoneNo = model.PhoneNo;
                _ExEmp.MobileNo = model.MobileNo;
                _ExEmp.Email = model.Email;
                _ExEmp.PermanentAddress = model.PermanentAddress;
                _ExEmp.CorrespondAddress = model.CorrespondAddress;
                _ExEmp.PAN = model.PAN;
                _ExEmp.AadharNo = model.AadharNo;
                _ExEmp.BankName = model.BankName;
                _ExEmp.BranchAddress = model.BranchAddress;
                _ExEmp.IFSCCode = model.IFSCCode;
                _ExEmp.AccountNo = model.AccountNo;
                _ExEmp.StatusId = 1;
                _ExEmp.IsActive = true;
                _ExEmp.ServiceStatus = model.ServiceStatus;
                _ExEmp.ServiceStatusId = model.ServiceStatusId;
                _ExEmp.Description = model.Description;
                _ExEmp.EDF1 = model.EDF1;
                _ExEmp.EDF2 = model.EDF2;
                _ExEmp.EDF3 = model.EDF3;
                _ExEmp.EDF4 = model.EDF4;
                _ExEmp.EDF5 = model.EDF5;
                _ExEmp.ModifiedBy = _LoginUser.UserID;
                _ExEmp.ModifiedDate = DateTime.Now;

                _fMSUnitOfWork.DbEntityContext.SaveChanges();
                return model;
            }
            else
            {
                var _employee = new EmployeeBasicInfo
                {
                    EmployeeId = model.EmployeeId,
                    EmployeeName = model.EmployeeName,
                    EmployeeCode = "NDA" + model.EmployeeId,
                    EmployeeTypeId = model.EmployeeTypeId,
                    EmployeeType = model.EmployeeType,
                    EmployeeClassId = model.EmployeeClassId,
                    Gender = model.Gender,
                    CategoryId = model.CategoryId,
                    Category = model.Category,
                    DateOfBirth = model.DateOfBirth,
                    JoiningDate = model.JoiningDate,
                    RetiermentDate = model.DateOfBirth == null ? model.RetiermentDate : model.DateOfBirth.Value.AddYears(60),
                    PhoneNo = model.PhoneNo,
                    MobileNo = model.MobileNo,
                    Email = model.Email,
                    PermanentAddress = model.PermanentAddress,
                    CorrespondAddress = model.CorrespondAddress,
                    PAN = model.PAN,
                    AadharNo = model.AadharNo,
                    BankName = model.BankName,
                    BranchAddress = model.BranchAddress,
                    IFSCCode = model.IFSCCode,
                    AccountNo = model.AccountNo,
                    StatusId = 1,
                    IsActive = true,
                    ServiceStatus = model.ServiceStatus,
                    ServiceStatusId = model.ServiceStatusId,
                    Description = model.Description,
                    EDF1 = model.EDF1,
                    EDF2 = model.EDF2,
                    EDF3 = model.EDF3,
                    EDF4 = model.EDF4,
                    EDF5 = model.EDF5,
                    CreatedBy = _LoginUser.UserID,
                    CreatedDate = DateTime.Now
                };

                _fMSUnitOfWork.DbEntityContext.Set<EmployeeBasicInfo>().Add(_employee);
                _fMSUnitOfWork.DbEntityContext.SaveChanges();
                model.Id = _employee.Id;
                return model;
            }
        }

        public ActionResponseVM SaveEmployeeWorkProfile(List<EmployeeWorkProfileVM> list)
        {
            var model = new ActionResponseVM();
            if (list != null && list.Count > 0)
            {
                var IsNew = false;
                var _ProfileList = new List<EmployeeWorkProfile>();
                foreach (var emp in list)
                {
                    var _ExProfile = _fMSUnitOfWork.DbEntityContext.Set<EmployeeWorkProfile>().FirstOrDefault(x => x.Id == emp.Id);
                    if (_ExProfile != null)
                    {
                        //_ExProfile.EmployeeId = emp.EmployeeId;
                        _ExProfile.EmployeeClassId = emp.EmployeeClassId;
                        _ExProfile.DepartmentId = emp.DepartmentId;
                        _ExProfile.DivisionId = emp.DivisionId;
                        _ExProfile.DesignationId = emp.DesignationId;
                        _ExProfile.Designation = emp.Designation;
                        _ExProfile.StartDate = emp.StartDate;
                        _ExProfile.EndDate = emp.EndDate;
                        _ExProfile.Description = emp.Description;
                        _ExProfile.StatusId = 1;
                        _ExProfile.IsActive = true;
                        _ExProfile.ModifiedId = _LoginUser.UserID;
                        _ExProfile.ModifiedDate = DateTime.Now;

                    }
                    else
                    {
                        var _profile = new EmployeeWorkProfile
                        {
                            EmployeeId = emp.EmployeeId,
                            EmployeeClassId = emp.EmployeeClassId,
                            DepartmentId = emp.DepartmentId,
                            DivisionId = emp.DivisionId,
                            DesignationId = emp.DesignationId,
                            Designation = emp.Designation,
                            StartDate = emp.StartDate,
                            EndDate = emp.EndDate,
                            Description = emp.Description,
                            StatusId = 1,
                            IsActive = true,
                            CreatedBy = _LoginUser.UserID,
                            CreatedDate = DateTime.Now
                        };
                        _ProfileList.Add(_profile);
                        IsNew = true;
                    }
                }
                if (IsNew)
                {
                    _fMSUnitOfWork.DbEntityContext.Set<EmployeeWorkProfile>().AddRange(_ProfileList);
                }
                _fMSUnitOfWork.DbEntityContext.SaveChanges();
                model.Status = "SUCCESS";
            }
            return model;
        }

        public ActionResponseVM SaveEmployeePayscale(List<EmployeePayscaleVM> list)
        {
            var model = new ActionResponseVM();
            if (list != null && list.Count > 0)
            {
                var IsNew = false;
                var _PayscaleList = new List<EmployeePayscale>();
                foreach (var emp in list)
                {
                    var _ExScale = _fMSUnitOfWork.DbEntityContext.Set<EmployeePayscale>().FirstOrDefault(x => x.Id == emp.Id);
                    if (_ExScale != null)
                    {
                        //_ExScale.EmployeeId = emp.EmployeeId;
                        _ExScale.EmployeeClassId = emp.EmployeeClassId;
                        _ExScale.Designation = emp.Designation;
                        _ExScale.DesignationId = emp.DesignationId;
                        _ExScale.PayScale = emp.PayScale;
                        _ExScale.PayScaleId = emp.PayScaleId;
                        _ExScale.GradePay = emp.GradePay;
                        _ExScale.GLIS = emp.GLIS;
                        _ExScale.GLIS_FeeDate = emp.GLIS_FeeDate;
                        
                    }
                    else
                    {
                        var _scale = new EmployeePayscale
                        {
                            EmployeeId = emp.EmployeeId,
                            EmployeeClassId = emp.EmployeeClassId,
                            Designation = emp.Designation,
                            DesignationId = emp.DesignationId,
                            PayScale = emp.PayScale,
                            PayScaleId = emp.PayScaleId,
                            GradePay = emp.GradePay,
                            GLIS = emp.GLIS,
                            GLIS_FeeDate = emp.GLIS_FeeDate
                        };
                        _PayscaleList.Add(_scale);
                        IsNew = true;
                    }
                }
                if (IsNew)
                {
                    _fMSUnitOfWork.DbEntityContext.Set<EmployeePayscale>().AddRange(_PayscaleList);
                }
                _fMSUnitOfWork.DbEntityContext.SaveChanges();
                model.Status = "SUCCESS";
            }
            return model;
        }

        public DataSourceResult GetEmployeeDesignationListAsDataSource(DataSourceRequest request, EmployeeDesignationVM model)
        {
            var list = (from dsg in _fMSUnitOfWork.DbEntityContext.Set<EmployeeDesignation>()
                        select new EmployeeDesignationVM
                        {
                            Id = dsg.Id,
                            DesignationId = dsg.DesignationId,
                            Designation = dsg.Designation,
                            Description = dsg.Description,
                            RefId = dsg.RefId,
                            IsActive = dsg.IsActive
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetEmployeeWorkProfileAsDataSource(DataSourceRequest request, EmployeeWorkProfileVM model)
        {
            var list = (from profile in _fMSUnitOfWork.DbEntityContext.Set<EmployeeWorkProfile>()
                        join emp in _fMSUnitOfWork.DbEntityContext.Set<EmployeeBasicInfo>() on profile.EmployeeId equals emp.EmployeeId
                        let dept = _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>().FirstOrDefault(x=>x.DepartmentId==profile.DepartmentId)
                        let dvzn = _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(y=>y.DivisionId==profile.DivisionId)
                        where (model.EmployeeId == 0 || profile.EmployeeId == model.EmployeeId)
                        select new EmployeeWorkProfileVM
                        {
                            Id = profile.Id,
                            EmployeeId = profile.EmployeeId,
                            EmployeeName = emp.EmployeeName,
                            EmployeeCode = emp.EmployeeCode,
                            DepartmentId = profile.DepartmentId,
                            Department = dept != null ? dept.DepartmentName : "",
                            DivisionId = profile.DivisionId,
                            Division = dvzn != null ? dvzn.DivisionName : "",
                            EmployeeClassId = profile.EmployeeClassId,
                            EmployeeClass = profile.EmployeeClassId == 1 ? "GROUP-A" : (profile.EmployeeClassId == 2 ? "GROUP-B" : (profile.EmployeeClassId == 3 ? "GROUP-C" : "GROUP-D")),
                            DesignationId = profile.DesignationId,
                            Designation = profile.Designation,
                            Description = profile.Description,
                            StartDate = profile.StartDate,
                            EndDate = profile.EndDate,
                            StatusId = profile.StatusId,
                            IsActive = profile.IsActive,
                            CreatedBy = profile.CreatedBy,
                            CreatedDate = profile.CreatedDate,
                            ModifiedDate = profile.ModifiedDate,
                            ModifiedId = profile.ModifiedId
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetEmployeePayscaleInfoAsDataSource(DataSourceRequest request, EmployeePayscaleVM model)
        {
            var list = (from pay in _fMSUnitOfWork.DbEntityContext.Set<EmployeePayscale>()
                        join emp in _fMSUnitOfWork.DbEntityContext.Set<EmployeeBasicInfo>() on pay.EmployeeId equals emp.EmployeeId
                        where (model.EmployeeId == 0 || pay.EmployeeId == model.EmployeeId)
                        select new EmployeePayscaleVM
                        {
                            Id = pay.Id,
                            EmployeeId = pay.EmployeeId,
                            EmployeeName = emp.EmployeeName,
                            EmployeeCode = emp.EmployeeCode,
                            DesignationId = pay.DesignationId,
                            Designation = pay.Designation,
                            EmployeeClassId = emp.EmployeeClassId,
                            EmployeeClass = "",
                            ScaleStartDate = pay.ScaleStartDate,
                            ScaleEndDate = pay.ScaleEndDate,
                            PayScale = pay.PayScale,
                            GradePay = pay.GradePay,
                            PayRevisionId = pay.PayRevisionId,
                            GLIS = pay.GLIS,
                            GLIS_FeeDate = pay.GLIS_FeeDate
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetReceiptHeadMasterAsDataSource(DataSourceRequest request, ReceiptHeadMasterVM model)
        {
            var list = (from head in _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMaster>()
                        let rtyp = _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMst>().FirstOrDefault(r=>r.ReceiptId==head.ReceiptRefId)
                        let rlzr = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(r => r.LedgerId == head.LedgerId)
                        where (model.ReceiptId == null || head.ReceiptId == model.ReceiptId)
                        && (model.ReceiptRefId == null || head.ReceiptRefId == model.ReceiptRefId)
                        select new ReceiptHeadMasterVM
                        {
                            Id = head.Id,
                            ReceiptId = head.ReceiptId,
                            ReceiptHead = head.ReceiptHead,
                            ReceiptCode = head.ReceiptCode,
                            ReceiptRefId = head.ReceiptRefId,
                            ReceiptTypeId = head.ReceiptRefId,
                            AccountRefId = head.AccountRefId,
                            AccountTypeId = head.AccountTypeId,
                            OtherRefId = head.OtherRefId,
                            LedgerId = head.LedgerId,
                            IsInstitutional = head.IsInstitutional,
                            IsCommercial = head.IsCommercial,
                            IsResidential = head.IsResidential,
                            IsIndustrial = head.IsIndustrial,
                            IsHousing = head.IsHousing,
                            IsGroupHousing = head.IsGroupHousing,
                            IsGeneralAdmin = head.IsGeneralAdmin,
                            IsJal = head.IsJal,
                            IsSalaryAndBill = head.IsSalaryAndBill,
                            IsOther = head.IsOther,
                            IsGSTApplied = head.IsGSTApplied,
                            IsActive = head.IsActive,
                            OrderId = head.OrderId,
                            Description = head.Description,
                            RDF01 = head.RDF01,
                            RDF02 = head.RDF02,
                            RDF03 = head.RDF03,
                            ReceiptType = rtyp.ReceiptHead,
                            LedgerName = rlzr.LedgerName
                        });

            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetReceiptGSTEnablementAsDataSource(DataSourceRequest request, ReceiptGSTEnablementVM model)
        {
            var list = (from head in _fMSUnitOfWork.DbEntityContext.Set<ReceiptGSTEnablement>()
                        let rcpt = _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMaster>().FirstOrDefault(r=>r.ReceiptId==head.ReceiptRefId)
                        where (model.Id == 0 || head.Id == model.Id)
                        && (model.ReceiptRefId == null || head.ReceiptRefId == model.ReceiptRefId)
                        select new ReceiptGSTEnablementVM
                        {
                            Id = head.Id,
                            ReceiptRefId = head.ReceiptRefId,
                            ReceiptHead = rcpt.ReceiptHead,
                            InInstitutional = head.InInstitutional,
                            InCommercial = head.InCommercial,
                            InResidential = head.InResidential,
                            InIndustrial = head.InIndustrial,
                            InHousing = head.InHousing,
                            InGroupHousing = head.InGroupHousing,
                            InGeneralAdmin = head.InGeneralAdmin,
                            InJal = head.InJal,
                            InSalaryAndBill = head.InSalaryAndBill,
                            InOther = head.InOther,
                            IsActive = head.IsActive,
                            Description = head.Description,
                            MinTurnOver = head.MinTurnOver
                        });

            return list?.ToDataSourceResult(request);
        }

        public ActionResponseVM EnableReceiptHeadByDepartment(List<ReceiptHeadMasterVM> list)
        {
            var model = new ActionResponseVM();
            if (list != null && list.Count > 0)
            {
                foreach(var rcpt in list)
                {
                    var _ExReceipt = _fMSUnitOfWork.DbEntityContext.Set<ReceiptHeadMaster>().FirstOrDefault(x => x.ReceiptId == rcpt.ReceiptId);
                    _ExReceipt.IsInstitutional = rcpt.IsInstitutional;
                    _ExReceipt.IsCommercial = rcpt.IsCommercial;
                    _ExReceipt.IsResidential = rcpt.IsResidential;
                    _ExReceipt.IsIndustrial = rcpt.IsIndustrial;
                    _ExReceipt.IsHousing = rcpt.IsHousing;
                    _ExReceipt.IsGroupHousing = rcpt.IsGroupHousing;
                    _ExReceipt.IsJal = rcpt.IsJal;
                    _ExReceipt.IsSalaryAndBill = rcpt.IsSalaryAndBill;
                    _ExReceipt.IsGeneralAdmin = rcpt.IsGeneralAdmin;
                    _ExReceipt.IsOther = rcpt.IsOther;
                }
                _fMSUnitOfWork.DbEntityContext.SaveChanges();
            }
            model.Message = "SUCCESS";
            return model;
        }

        public ActionResponseVM EnableGSTonReceiptHeadByDepartment(List<ReceiptGSTEnablementVM> list)
        {
            var model = new ActionResponseVM();
            if (list != null && list.Count > 0)
            {
                foreach (var rcpt in list)
                {
                    var _ExReceipt = _fMSUnitOfWork.DbEntityContext.Set<ReceiptGSTEnablement>().FirstOrDefault(x => x.ReceiptRefId == rcpt.ReceiptRefId);
                    _ExReceipt.InInstitutional = rcpt.InInstitutional;
                    _ExReceipt.InCommercial = rcpt.InCommercial;
                    _ExReceipt.InResidential = rcpt.InResidential;
                    _ExReceipt.InIndustrial = rcpt.InIndustrial;
                    _ExReceipt.InHousing = rcpt.InHousing;
                    _ExReceipt.InGroupHousing = rcpt.InGroupHousing;
                    _ExReceipt.InJal = rcpt.InJal;
                    _ExReceipt.InSalaryAndBill = rcpt.InSalaryAndBill;
                    _ExReceipt.InGeneralAdmin = rcpt.InGeneralAdmin;
                    _ExReceipt.InOther = rcpt.InOther;
                }
                _fMSUnitOfWork.DbEntityContext.SaveChanges();
            }
            model.Message = "SUCCESS";
            return model;
        }

        public ResponseViewModel SaveNomenclatureInfoDetail(List<NomenclatureViewModel> list)
        {
            var _response = new ResponseViewModel();
            if (list != null && list.Count > 0)
            {
                var InfoList = new List<NomenclatureInfo>();
                foreach(var model in list)
                {
                    var _ExDNS = _fMSUnitOfWork.DbEntityContext.Set<NomenclatureInfo>().FirstOrDefault(x => x.ModuleName.Trim() == model.ModuleName.Trim() && x.FinancialYear.Trim() == model.FinancialYear.Trim());
                    if(_ExDNS != null)
                    {
                        _ExDNS.Description = model.Description;
                        _ExDNS.ModuleType = model.ModuleType;
                        _ExDNS.StartDate = model.StartDate;
                        _ExDNS.EndDate = model.EndDate;
                        _ExDNS.Prefix = model.Prefix;
                        _ExDNS.Suffix = model.Suffix;
                        _ExDNS.BodyLength = model.BodyLength;
                        _ExDNS.TotalLength = model.TotalLength;
                        _ExDNS.CharacterFill = model.CharacterFill;
                        _ExDNS.StartingNo = model.StartingNo;
                        _ExDNS.EndingNo = model.EndingNo;
                        _ExDNS.CurrentNo = model.CurrentNo;
                        _ExDNS.ModifiedBy = _LoginUser.UserID;
                        _ExDNS.ModifiedOn = DateTime.Now;
                    }
                    else
                    {
                        var info = new NomenclatureInfo
                        {
                            FinancialYear = model.FinancialYear,
                            ModuleName = model.ModuleName,
                            Description = model.Description,
                            ModuleType = model.ModuleType,
                            StartDate = model.StartDate,
                            EndDate = model.EndDate,
                            Prefix = model.Prefix,
                            Suffix = model.Suffix,
                            BodyLength = model.BodyLength,
                            TotalLength = model.TotalLength,
                            CharacterFill = model.CharacterFill,
                            StartingNo = model.StartingNo,
                            EndingNo = model.EndingNo,
                            CurrentNo = model.CurrentNo,
                            CreatedBy = _LoginUser.UserID,
                            CreatedOn = DateTime.Now
                        };
                        InfoList.Add(info);
                    }
                }
                if(InfoList.Count > 0)
                {
                    _fMSUnitOfWork.DbEntityContext.Set<NomenclatureInfo>().AddRange(InfoList);
                }
                _fMSUnitOfWork.DbEntityContext.SaveChanges();
                _response.Message = "SUCCESS";
            }
            return _response;
        }

        public NomenclatureViewModel GetNomenclatureInfoDetailById(NomenclatureViewModel model)
        {
            var list = (from dns in _fMSUnitOfWork.DbEntityContext.Set<NomenclatureInfo>()
                        where dns.Id == model.Id
                        select new NomenclatureViewModel
                        {
                            Id = dns.Id,
                            FinancialYear = dns.FinancialYear,
                            ModuleName = dns.ModuleName,
                            Description = dns.Description,
                            ModuleType = dns.ModuleType,
                            StartDate = dns.StartDate,
                            EndDate = dns.EndDate,
                            Prefix = dns.Prefix,
                            Suffix = dns.Suffix,
                            BodyLength = dns.BodyLength,
                            TotalLength = dns.TotalLength,
                            IsNumeric = dns.IsNumeric,
                            CharacterFill = dns.CharacterFill,
                            StartingNo = dns.StartingNo,
                            EndingNo = dns.EndingNo,
                            CurrentNo = dns.CurrentNo,
                            UDF01 = dns.UDF01,
                            UDF02 = dns.UDF02,
                            UDF03 = dns.UDF03,
                            UDF04 = dns.UDF04,
                            UDF05 = dns.UDF05,
                            CreatedBy = dns.CreatedBy,
                            CreatedOn = dns.CreatedOn,
                            ModifiedBy = dns.ModifiedBy,
                            ModifiedOn = dns.ModifiedOn
                        }).FirstOrDefault();
            return list;
        }

        public ResponseViewModel SaveNomenclatureInfo(NomenclatureViewModel model)
        {
            var _response = new ResponseViewModel();
            if (string.IsNullOrEmpty(model.ModuleName))
            {
                var _ExDNS = _fMSUnitOfWork.DbEntityContext.Set<NomenclatureInfo>().FirstOrDefault(x => x.ModuleName.Trim() == model.ModuleName.Trim() && x.FinancialYear.Trim() == model.FinancialYear.Trim());
                if (_ExDNS != null)
                {
                    _ExDNS.Description = model.Description;
                    _ExDNS.ModuleType = model.ModuleType;
                    _ExDNS.StartDate = model.StartDate;
                    _ExDNS.EndDate = model.EndDate;
                    _ExDNS.Prefix = model.Prefix;
                    _ExDNS.Suffix = model.Suffix;
                    _ExDNS.BodyLength = model.BodyLength;
                    _ExDNS.TotalLength = model.TotalLength;
                    _ExDNS.CharacterFill = model.CharacterFill;
                    _ExDNS.StartingNo = model.StartingNo;
                    _ExDNS.EndingNo = model.EndingNo;
                    _ExDNS.CurrentNo = model.CurrentNo;
                    _ExDNS.ModifiedBy = _LoginUser.UserID;
                    _ExDNS.ModifiedOn = DateTime.Now;
                }
                else
                {
                    var info = new NomenclatureInfo
                    {
                        FinancialYear = model.FinancialYear,
                        ModuleName = model.ModuleName,
                        Description = model.Description,
                        ModuleType = model.ModuleType,
                        StartDate = model.StartDate,
                        EndDate = model.EndDate,
                        Prefix = model.Prefix,
                        Suffix = model.Suffix,
                        BodyLength = model.BodyLength,
                        TotalLength = model.TotalLength,
                        CharacterFill = model.CharacterFill,
                        StartingNo = model.StartingNo,
                        EndingNo = model.EndingNo,
                        CurrentNo = model.CurrentNo,
                        CreatedBy = _LoginUser.UserID,
                        CreatedOn = DateTime.Now
                    };
                    _fMSUnitOfWork.DbEntityContext.Set<NomenclatureInfo>().Add(info);
                }
                
                _fMSUnitOfWork.DbEntityContext.SaveChanges();
                _response.Message = "SUCCESS";
            }
            return _response;
        }

        public DataSourceResult GetPrimaryBudgetTypeAsDataSource(DataSourceRequest request, BudgetTypeViewModel model)
        {
            var list = (from rsh in _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudgetType>()
                        select new BudgetTypeViewModel
                        {
                            Id = rsh.Id,
                            BudgetTypeId = rsh.BudgetId,
                            BudgetTypeName = rsh.BudgetType,
                            AccountRefId = rsh.AccountRefId,
                            CategoryRefId = rsh.CategoryRefId,
                            IsActive = rsh.IsActive,
                            Description = rsh.Description,
                            BudgetCode = rsh.BudgetCode
                        });
            return list?.ToDataSourceResult(request);
        }

        public ActionResponseVM SaveWorkCodeInfo(WorkCodeViewModel model)
        {
            var _response = new ActionResponseVM();
            if (model != null)
            {
                if (model.WorkId != 0)
                {
                    var _ExWorkCode = _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(x => x.WorkId == model.WorkId);
                    var _ExWorkCodeId = _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(x => x.WorkCodeId.Trim() == model.WorkCodeId.Trim());
                    if (_ExWorkCode != null)
                    {
                        _ExWorkCode.DepartmentId = model.DepartmentId;
                        _ExWorkCode.WorkDepartmentId = model.WorkDepartmentId;
                        _ExWorkCode.WorkCodeId = model.WorkCodeId;
                        _ExWorkCode.WorkAccountCode = model.WorkAccountCode;
                        _ExWorkCode.LegacyAccountCode = model.LegacyAccountCode;
                        _ExWorkCode.WorkCodeTypeId = model.WorkCodeTypeId;
                        _ExWorkCode.WorkCodeDescription = model.WorkCodeDescription;
                        _ExWorkCode.LedgerId = model.LedgerId;
                        _ExWorkCode.WorkType = model.WorkType;
                        _ExWorkCode.ModifiedBy = _LoginUser.UserID;
                        _ExWorkCode.ModifiedOn = DateTime.Now;
                        _ExWorkCode.IsActive = model.IsActive;
                        _ExWorkCode.CodeOwner = model.CodeOwner;
                        _fMSUnitOfWork.DbEntityContext.SaveChanges();

                        _response.Message = "SUCCESS";
                        _response.Status = "SUCCESS";
                    }
                    else
                    {
                        _response.Status = "EXIST";
                        _response.Message = "FAILED";
                    }
                }
                else
                {
                    var _ExWorkCodeId = _fMSUnitOfWork.DbEntityContext.Set<WorkCode>().FirstOrDefault(x => x.WorkCodeId.Trim() == model.WorkCodeId.Trim());
                    if (_ExWorkCodeId == null)
                    {
                        var workCode = mapper.Map<WorkCode>(model);
                        _fMSUnitOfWork.SetupRepository.SaveWorkCode(workCode, _LoginUser.UserID);
                        _fMSUnitOfWork.Save();
                        _response.Status = "SUCCESS";
                        _response.Message = "SUCCESS";
                    }
                    else
                    {
                        _response.Status = "EXIST";
                        _response.Message = ValidationMessages.WorkCodeExists;
                    }
                }
            }
            return _response;
        }

        public WorkCodeViewModel GetWorkCodeInfoDetailById(int? id)
        {
            var info = (from wc in _fMSUnitOfWork.DbEntityContext.Set<WorkCode>()
                        let dv = _fMSUnitOfWork.DbEntityContext.Set<DivisionMaster>().FirstOrDefault(x => x.DivisionId == wc.WorkDepartmentId)
                        let lzr = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(l => l.LedgerId == wc.LedgerId)
                        let dpt = _fMSUnitOfWork.DbEntityContext.Set<DepartmentMaster>().FirstOrDefault(d => d.DepartmentId == wc.DepartmentId)
                        let btm = _fMSUnitOfWork.DbEntityContext.Set<BudgetTypeMaster>().FirstOrDefault(d => d.BudgetTypeId == wc.WorkCodeTypeId)
                        let pbt = _fMSUnitOfWork.DbEntityContext.Set<PrimaryBudgetType>().FirstOrDefault(d => d.BudgetId == btm.RefId)
                        where wc.WorkId == id
                        select new WorkCodeViewModel
                        {
                            WorkId = wc.WorkId,
                            WorkCodeId = wc.WorkCodeId,
                            WorkCodeDescription = wc.WorkCodeDescription,
                            WorkAccountCode = wc.WorkAccountCode,
                            DepartmentId = wc.DepartmentId,
                            Department = dpt != null ? dpt.DepartmentName : "Administration",
                            WorkDepartmentId = wc.WorkDepartmentId,
                            WorkDepartment = dv.DivisionName,
                            DivisionId = wc.WorkDepartmentId,
                            Division = dv != null ? dv.DivisionName : "",
                            LedgerId = wc.LedgerId,
                            BudgetTypeId = btm.BudgetTypeId,
                            BudgetType = pbt != null ? pbt.BudgetType : "",
                            BudgetTypeRefId = btm.RefId,
                            WorkCodeTypeId = wc.WorkCodeTypeId,
                            WorkCodeType = btm.BudgetTypeName,
                            LegacyAccountCode = wc.LegacyAccountCode,
                            LedgerName = lzr != null ? lzr.LedgerName : wc.COALedgerDetail.LedgerName,
                            LedgerTypeId = lzr != null ? lzr.AccountCategoryId : wc.COALedgerDetail.AccountCategoryId,
                            LedgerType = lzr != null ? lzr.COACategoryMaster.AccountCategoryDescription : wc.COALedgerDetail.COACategoryMaster.AccountCategoryDescription,
                            IsActive = wc.IsActive,
                            WorkType = wc.WorkType,
                            DivisionCode = dv.DivisionCode,
                            PrefixCode = dv.PrefixCode,
                            PrimaryCode = pbt.BudgetCode,
                            DerivedCode = btm.BudgetCode,
                            SuffixCode = wc.WorkCodeId.Substring(wc.WorkCodeId.Length - 3),
                            ConfigCode = btm.ConfigCode,
                            UserRefId = _LoginUser.UserID
                        }).FirstOrDefault();
            return info;
        }

        public DataSourceResult GetLedgerAccountTypeAsDataSource(DataSourceRequest request, AccountViewModel avm)
        {
            var list = (from act in _fMSUnitOfWork.DbEntityContext.Set<COAAccountType>()
                        where act.IsActive == true
                        select new AccountViewModel
                        {
                            Id = act.AccountTypeId,
                            AccountTypeId = act.AccountTypeId,
                            AccountType = act.AccountCategoryDescription,
                            AccountCode = act.AccountCode,
                            LedgerName = string.Empty
                        });
            return list?.ToDataSourceResult(request);
        }

        public AccountViewModel SaveLedgerAccountInformation(AccountViewModel model)
        {
            if (!string.IsNullOrEmpty(model.ActionType) && model.ActionType.ToUpper() == "UPDATE_ACCOUNT_NO")
            {
                //leger account code/no
                UpdateLedgerAccountNo();
                model.Status = "SUCCESS";
            }
            else
            {
                if (model.LedgerId != null && model.LedgerId > 0)
                {
                    var _ExLedger = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(f => f.LedgerId == model.LedgerId);
                    if (_ExLedger != null)
                    {
                        _ExLedger.AccountCategoryId = model.AccountCategoryId;
                        _ExLedger.AccountTypeId = model.AccountTypeId.Value;
                        _ExLedger.AccountHeadId = model.AccountHeadId;
                        _ExLedger.PrimaryAccountId = model.PrimaryAccountId;
                        _ExLedger.IntemediateAccountId = model.IntermediateAccountId;
                        _ExLedger.LedgerName = model.LedgerName;
                        _ExLedger.AccountLedegerCode = model.AccountLedgerCode;
                        //_ExLedger.LedgerCode = model.LedgerCode;
                        //_ExLedger.LedgerAccountNo = model.LedgerAccountNo;
                        if (string.IsNullOrEmpty(model.LedgerCode))
                        {
                            model = GetLedgerAccountNo(model);
                            _ExLedger.LedgerCode = model.LedgerCode;
                            _ExLedger.LedgerAccountNo = model.LedgerAccountNo;
                        }
                        else
                        {
                            _ExLedger.LedgerCode = model.LedgerCode;
                            _ExLedger.LedgerAccountNo = model.LedgerAccountNo;
                        }
                        model.Status = "SUCCESS";
                    }
                    else
                    {
                        model.Status = "FAILED";
                        model.Message = "Ledger doesn't exist";
                    }
                }
                else
                {
                    model = GetLedgerAccountNo(model);
                    var _ledger = new COALedgerDetail
                    {
                        AccountCategoryId = model.AccountCategoryId,
                        AccountTypeId = model.AccountTypeId.Value
                    };
                    if (model.AccountTypeId == FMSConstant.ACCOUNT_TYPE_HEAD)
                    {
                        _ledger.LedgerName = model.LedgerName;
                        _ledger.AccountLedegerCode = model.AccountLedgerCode;
                    }
                    if (model.AccountTypeId == FMSConstant.ACCOUNT_TYPE_PRIMARY)
                    {
                        _ledger.AccountHeadId = model.AccountHeadId;
                        _ledger.LedgerName = model.LedgerName;
                        _ledger.AccountLedegerCode = model.AccountLedgerCode;
                    }
                    if (model.AccountTypeId == FMSConstant.ACCOUNT_TYPE_INTERMEDIATE)
                    {
                        _ledger.AccountHeadId = model.AccountHeadId;
                        _ledger.PrimaryAccountId = model.PrimaryAccountId;
                        _ledger.LedgerName = model.LedgerName;
                        _ledger.AccountLedegerCode = model.AccountLedgerCode;
                    }
                    if (model.AccountTypeId == FMSConstant.ACCOUNT_TYPE_DIVISIONAL)
                    {
                        _ledger.AccountHeadId = model.AccountHeadId;
                        _ledger.PrimaryAccountId = model.PrimaryAccountId;
                        _ledger.IntemediateAccountId = model.IntermediateAccountId;
                        _ledger.LedgerName = model.LedgerName;
                        _ledger.AccountLedegerCode = model.AccountLedgerCode;
                    }
                    _ledger.LedgerCode = model.LedgerCode;
                    _ledger.LedgerAccountNo = model.LedgerAccountNo;
                    _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().Add(_ledger);
                    model.Status = "SUCCESS";
                }

                _fMSUnitOfWork.DbEntityContext.SaveChanges();
            }
           
            return model;
        }

        private AccountViewModel GetLedgerAccountNo(AccountViewModel model)
        {
            var _ctCode = "";
            var _hdCode = "";
            //var 
            var _Category = _fMSUnitOfWork.DbEntityContext.Set<COACategoryMaster>().FirstOrDefault(x=>x.AccountCategoryId==model.AccountCategoryId);
            var _AcType = _fMSUnitOfWork.DbEntityContext.Set<COAAccountType>().FirstOrDefault(x => x.AccountTypeId == model.AccountTypeId);
            var _ctypeNo = Int32.Parse(_Category.CategoryCode) + model.AccountTypeId;
            _ctCode = _ctypeNo.ToString();

            if(model.AccountHeadId != null)
            {
                var _HeadLedger = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(x => x.LedgerId == model.AccountHeadId);
                var _hc = string.IsNullOrEmpty(_HeadLedger.LedgerCode) ? "201" : Int32.Parse(_HeadLedger.LedgerCode).ToString();
                if (model.PrimaryAccountId != null)
                {
                    var _PrimLedger = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(x => x.LedgerId == model.PrimaryAccountId);
                    var _pc = string.IsNullOrEmpty(_PrimLedger.LedgerCode) ? "301" : Int32.Parse(_PrimLedger.LedgerCode).ToString();
                    if (model.IntermediateAccountId != null)
                    {
                        var _InterLedger = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(x => x.LedgerId == model.IntermediateAccountId);
                        var _ic = string.IsNullOrEmpty(_InterLedger.LedgerCode) ? "401" : Int32.Parse(_InterLedger.LedgerCode).ToString();
                        var _divLedgerList = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().Where(x => x.AccountHeadId == model.AccountHeadId && x.PrimaryAccountId == model.PrimaryAccountId && x.IntemediateAccountId == model.IntermediateAccountId).ToList();
                        if(_divLedgerList != null && _divLedgerList.Count > 0)
                        {
                            var _dvnumber = Int32.Parse(_AcType.AccountCode) + _divLedgerList.Count + 1;
                            var _dvCode = _dvnumber.ToString();
                            model.LedgerCode = _dvCode.PadLeft(4, '0');
                            model.LedgerAccountNo = _ctCode + _hc + _pc + _dvnumber.ToString() + _dvCode.PadLeft(4, '0');
                        }
                        else
                        {
                            var _dledgerNo = _ctCode + _hc + _pc + _ic + "5001";
                            model.LedgerCode = "5001";
                            model.LedgerAccountNo = _dledgerNo;
                        }
                    }
                    else
                    {
                        var _InterLedgerList = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().Where(x => x.AccountHeadId == model.AccountHeadId && x.PrimaryAccountId == model.PrimaryAccountId && x.IntemediateAccountId == null).ToList();
                        if(_InterLedgerList != null && _InterLedgerList.Count > 0)
                        {
                            var _imnumber = Int32.Parse(_AcType.AccountCode) + _InterLedgerList.Count + 1;
                            var _imCode = _imnumber.ToString();
                            model.LedgerCode = _imCode.PadLeft(4, '0');
                            model.LedgerAccountNo = _ctCode + _hc + _pc + _imnumber.ToString() + _imCode.PadLeft(4, '0');
                        }
                        else
                        {
                            var _pledgerNo = _ctCode + _hc + _pc + "401" + "0401";
                            model.LedgerCode = "0201";
                            model.LedgerAccountNo = _pledgerNo;
                        }
                    }
                }
                else
                {
                    var _PrimeLedgerList = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().Where(x => x.AccountHeadId == model.AccountHeadId && x.PrimaryAccountId == null).ToList();
                    if(_PrimeLedgerList != null && _PrimeLedgerList.Count > 0)
                    {
                        var _prnumber = Int32.Parse(_AcType.AccountCode) + _PrimeLedgerList.Count + 1;
                        _hdCode = _prnumber.ToString();
                        model.LedgerCode = _hdCode.PadLeft(4,'0');
                        model.LedgerAccountNo = _ctCode + _hc + _prnumber.ToString() + "000" + _hdCode.PadLeft(4, '0');
                    }
                    else
                    {
                        var _hledgerNo = _ctCode + _hc + "301" + "000" + "0201";
                        model.LedgerCode = "0201";
                        model.LedgerAccountNo = _hledgerNo;
                    }
                }
            }
            else
            {
                var _hdNo = 0;
                var _HeadList = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().Where(x => x.AccountCategoryId == model.AccountCategoryId && x.AccountTypeId == model.AccountTypeId).ToList();
                if(_HeadList != null && _HeadList.Count > 0)
                {
                    _hdNo = (model.AccountTypeId.Value * 100) + _HeadList.Count + 1;
                }
                else
                {
                    _hdNo = (model.AccountTypeId.Value * 100) + 1;
                }
                _hdCode = _hdNo.ToString();
                var _LedgerAcNo = _ctCode + _hdCode + "000" + "000" + _hdCode.PadLeft(4,'0');
                model.LedgerCode = _hdCode.PadLeft(4, '0');
                model.LedgerAccountNo = _LedgerAcNo;
            }

            return model;
        }

        private void UpdateLedgerAccountNo()
        {
            string _ctype = "";
            string _headCode = "";
            string _primCode = "";
            string _IntrCode = "";
            string _divnCode = "";
            string _LedgerAccountNo = "";
            var _CategoryList = _fMSUnitOfWork.DbEntityContext.Set<COACategoryMaster>().Where(x => x.IsActive == true).ToList();
            foreach (var _cat in _CategoryList)
            {
                _ctype = _cat.CategoryCode;
               
                var _headCount = 0;
                var _AccountHeadList = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().Where(x => x.AccountCategoryId == _cat.AccountCategoryId && x.AccountTypeId == 2 && x.AccountHeadId == null).ToList();
                if (_AccountHeadList != null && _AccountHeadList.Count > 0)
                {
                    var _hdctype = Int32.Parse(_ctype) + 2;
                    //_ctype = _hdctype.ToString();
                    foreach (var _head in _AccountHeadList)
                    {
                        _headCount = _headCount + 1;
                        var _headNo = 200 + _headCount;
                        _headCode = _headNo.ToString();
                        var _primCount = 0;
                        var _PrimaryAcList = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().Where(x => x.AccountCategoryId == _cat.AccountCategoryId && x.AccountTypeId == 3 && x.AccountHeadId == _head.LedgerId && x.PrimaryAccountId == null).ToList();
                        if (_PrimaryAcList != null && _PrimaryAcList.Count > 0)
                        {
                            var _prctype = Int32.Parse(_ctype) + 3;
                            //_ctype = _prctype.ToString();
                            foreach (var _prim in _PrimaryAcList)
                            {
                                _primCount = _primCount + 1;
                                var _primNo = 300 + _primCount;
                                _primCode = _primNo.ToString();
                                var _interCount = 0;
                                var _IntermediateAcList = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().Where(x => x.AccountCategoryId == _cat.AccountCategoryId && x.AccountTypeId == 4 && x.AccountHeadId == _head.LedgerId && x.PrimaryAccountId == _prim.LedgerId && x.IntemediateAccountId == null).ToList();
                                if (_IntermediateAcList != null && _IntermediateAcList.Count > 0)
                                {
                                    var _intctype = Int32.Parse(_ctype) + 4;
                                    //_ctype = _intctype.ToString();
                                    foreach (var _inter in _IntermediateAcList)
                                    {
                                        _interCount = _interCount + 1;
                                        var _interNo = 400 + _interCount;
                                        _IntrCode = _interNo.ToString();
                                        var _divCount = 0;
                                        var _DivisionalAcList = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().Where(x => x.AccountCategoryId == _cat.AccountCategoryId && x.AccountTypeId == 5 && x.AccountHeadId == _head.LedgerId && x.PrimaryAccountId == _prim.LedgerId && x.IntemediateAccountId == _inter.LedgerId).ToList();
                                        if (_DivisionalAcList != null && _DivisionalAcList.Count > 0)
                                        {
                                            var _divctype = Int32.Parse(_ctype) + 5;
                                            //_ctype = _divctype.ToString();
                                            foreach (var _div in _DivisionalAcList)
                                            {
                                                _divCount = _divCount + 1;
                                                var _divNo = 5000 + _divCount;
                                                _divnCode = _divNo.ToString();
                                                _LedgerAccountNo = _divctype.ToString() + _headCode + _primCode + _IntrCode + _divnCode;
                                                var _dledger = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(x => x.LedgerId == _div.LedgerId);
                                                _dledger.LedgerCode = _divnCode;
                                                _dledger.LedgerAccountNo = _LedgerAccountNo;
                                            }
                                        }
                                        else
                                        {
                                            _LedgerAccountNo = _intctype.ToString() + _headCode + _primCode + _IntrCode + _IntrCode.PadLeft(4, '0');
                                            var _iledger = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(x => x.LedgerId == _inter.LedgerId);
                                            _iledger.LedgerCode = _IntrCode.PadLeft(4, '0');
                                            _iledger.LedgerAccountNo = _LedgerAccountNo;
                                        }
                                    }
                                }
                                else
                                {
                                    _LedgerAccountNo = _prctype.ToString() + _headCode + _primCode + "000" + _primCode.PadLeft(4, '0');
                                    var _pledger = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(x => x.LedgerId == _prim.LedgerId);
                                    _pledger.LedgerCode = _primCode.PadLeft(4, '0');
                                    _pledger.LedgerAccountNo = _LedgerAccountNo;
                                }
                            }
                        }
                        else
                        {
                            _LedgerAccountNo = _hdctype.ToString() + _headCode + "000" + "000" + _headCode.PadLeft(4, '0');
                            var _pledger = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(x => x.LedgerId == _head.LedgerId);
                            _pledger.LedgerCode = _headCode.PadLeft(4, '0');
                            _pledger.LedgerAccountNo = _LedgerAccountNo;
                        }
                    }
                }
                else
                {
                    //_LedgerAccountNo = _ctype + _headCode + "000" + "000" + _headCode.PadLeft(4, '0');
                    //var _pledger = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(x => x.LedgerId == _head.LedgerId);
                    //_pledger.LedgerCode = _headCode.PadLeft(4, '0');
                    //_pledger.LedgerAccountNo = _LedgerAccountNo;
                }
            }
            _fMSUnitOfWork.DbEntityContext.SaveChanges();
        }

        public AccountViewModel GetLedgerAccountDetailByLedgerId(AccountViewModel model)
        {
            var _info = (from ledger in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>()
                        where ledger.LedgerId == model.LedgerId
                        select new AccountViewModel
                        {
                            Id = ledger.LedgerId,
                            LedgerId = ledger.LedgerId,
                            LedgerName = ledger.LedgerName,
                            AccountTypeId = ledger.AccountTypeId,
                            AccountType = ledger.COAAccountType.AccountCategoryDescription,
                            AccountTypeCode = ledger.COAAccountType.AccountCode,
                            AccountCode = ledger.COAAccountType.AccountCode,
                            AccountLedgerCode = ledger.AccountLedegerCode,
                            AccountCategoryId = ledger.AccountCategoryId,
                            AccountCategory = ledger.COACategoryMaster.AccountCategoryDescription,
                            CategoryCode = ledger.COACategoryMaster.CategoryCode,
                            AccountHeadId = ledger.AccountHeadId,
                            AccountHead = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == ledger.AccountHeadId).LedgerName,
                            AccountHeadCode = "200",
                            PrimaryAccountId = ledger.PrimaryAccountId,
                            PrimaryAccount = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == ledger.PrimaryAccountId).LedgerName,
                            PrimaryCode = "300",
                            IntermediateAccountId = ledger.IntemediateAccountId,
                            IntermediateAccount = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == ledger.IntemediateAccountId).LedgerName,
                            IntermediateCode = "400",
                            DivisionalAccountId = ledger.DivisionalAccountId,
                            DivisionalAccount = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == ledger.DivisionalAccountId).LedgerName,
                            DivisionalCode = "500",
                            LogicalDigit = ledger.LogicalDigit,
                            OpeningBalance = ledger.OpeningBalance,
                            Description = ledger.Description,
                            ReferenceType = ledger.ReferenceType,
                            LedgerCode = ledger.LedgerCode,
                            LedgerAccountNo = ledger.LedgerAccountNo,
                            UserRefId = _LoginUser.UserID
                        }).FirstOrDefault();
            //if(_info != null)
            //{
            //    var _LedgerCode = "";
            //    var _LedgerAccountCode = "";
            //    var _Category = _fMSUnitOfWork.DbEntityContext.Set<COACategoryMaster>().FirstOrDefault(c => c.AccountCategoryId == _info.AccountCategoryId);
            //    var _AType = _fMSUnitOfWork.DbEntityContext.Set<COAAccountType>().FirstOrDefault(c => c.AccountTypeId == _info.AccountTypeId);
            //    var _AcCat = Int32.Parse(_Category.CategoryCode) + _AType.AccountTypeId;
            //    _LedgerAccountCode = _AcCat.ToString();
            //    if(_info.LedgerAccountNo == null)
            //    {
            //        if (_info.AccountTypeId == FMSConstant.ACCOUNT_TYPE_HEAD)
            //        {
            //            _LedgerCode = "201";
            //            _LedgerAccountCode = _LedgerAccountCode + "201" + "000" + "000" + "0201";
            //        }
            //        if (_info.AccountTypeId == FMSConstant.ACCOUNT_TYPE_PRIMARY)
            //        {
            //            _LedgerCode = "301";
            //            _LedgerAccountCode = _LedgerAccountCode + "200" + "301" + "000" + "0301";
            //        }
            //        if (_info.AccountTypeId == FMSConstant.ACCOUNT_TYPE_INTERMEDIATE)
            //        {
            //            _LedgerCode = "401";
            //            _LedgerAccountCode = _LedgerAccountCode + "200" + "300" + "401" + "0401";
            //        }
            //        if (_info.AccountTypeId == FMSConstant.ACCOUNT_TYPE_DIVISIONAL)
            //        {
            //            _LedgerCode = "501";
            //            _LedgerAccountCode = _LedgerAccountCode + "200" + "300" + "400" + "5001";
            //        }
            //        _info.LedgerCode = _LedgerCode;
            //        _info.LedgerAccountNo = _LedgerAccountCode;
            //    }
                
            //}
            return _info;
        }

        public DataSourceResult GetAccountHeadAsDataSource(DataSourceRequest request, AccountViewModel ldvm)
        {
            var list = (from ledger in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>()
                        where ledger.AccountHeadId == null 
                        && (ldvm.AccountCategoryId == null || ledger.AccountCategoryId == ldvm.AccountCategoryId)
                        && (ldvm.AccountTypeId == null || ledger.AccountTypeId == ldvm.AccountTypeId)
                        && (ldvm.LedgerId == null || ledger.LedgerId == ldvm.LedgerId)
                        select new AccountViewModel
                        {
                            Id = ledger.LedgerId,
                            LedgerId = ledger.LedgerId,
                            LedgerName = ledger.LedgerName,
                            AccountTypeId = ledger.AccountTypeId,
                            AccountType = ledger.COAAccountType.AccountCategoryDescription,
                            AccountCode = ledger.COAAccountType.AccountCode,
                            AccountTypeCode = ledger.COAAccountType.AccountCode,
                            AccountLedgerCode = ledger.AccountLedegerCode,
                            AccountCategoryId = ledger.AccountCategoryId,
                            AccountCategory = ledger.COACategoryMaster.AccountCategoryDescription,
                            CategoryCode = ledger.COACategoryMaster.CategoryCode,
                            LogicalDigit = ledger.LogicalDigit,
                            OpeningBalance = ledger.OpeningBalance,
                            Description = ledger.Description,
                            ReferenceType = ledger.ReferenceType,
                            LedgerAccountNo = ledger.LedgerAccountNo,
                            LedgerCode = ledger.LedgerCode,
                            UserRefId = _LoginUser.UserID
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetPrimaryAccountAsDataSource(DataSourceRequest request, AccountViewModel ldvm)
        {
            var list = (from ledger in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>()
                        where ledger.PrimaryAccountId == null && ledger.AccountHeadId != null
                        && (ldvm.AccountCategoryId == null || ledger.AccountCategoryId == ldvm.AccountCategoryId)
                        && (ldvm.AccountTypeId == null || ledger.AccountTypeId == ldvm.AccountTypeId)
                        && (ldvm.AccountHeadId == null || ledger.AccountHeadId == ldvm.AccountHeadId)
                        && (ldvm.LedgerId == null || ledger.LedgerId == ldvm.LedgerId)
                        select new AccountViewModel
                        {
                            Id = ledger.LedgerId,
                            LedgerId = ledger.LedgerId,
                            LedgerName = ledger.LedgerName,
                            AccountTypeId = ledger.AccountTypeId,
                            AccountType = ledger.COAAccountType.AccountCategoryDescription,
                            AccountCode = ledger.COAAccountType.AccountCode,
                            AccountTypeCode = ledger.COAAccountType.AccountCode,
                            AccountLedgerCode = ledger.AccountLedegerCode,
                            AccountCategoryId = ledger.AccountCategoryId,
                            AccountCategory = ledger.COACategoryMaster.AccountCategoryDescription,
                            CategoryCode = ledger.COACategoryMaster.CategoryCode,
                            AccountHeadId = ledger.AccountHeadId,
                            AccountHead = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == ledger.AccountHeadId).LedgerName,
                            AccountHeadCode = "200",
                            LogicalDigit = ledger.LogicalDigit,
                            OpeningBalance = ledger.OpeningBalance,
                            Description = ledger.Description,
                            ReferenceType = ledger.ReferenceType,
                            LedgerAccountNo = ledger.LedgerAccountNo,
                            LedgerCode = ledger.LedgerCode,
                            UserRefId = _LoginUser.UserID
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetIntermediateAccountAsDataSource(DataSourceRequest request, AccountViewModel ldvm)
        {
            var list = (from ledger in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>()
                        where ledger.IntemediateAccountId == null && ledger.AccountHeadId != null && ledger.PrimaryAccountId != null
                        && (ldvm.AccountCategoryId == null || ledger.AccountCategoryId == ldvm.AccountCategoryId)
                        && (ldvm.AccountTypeId == null || ledger.AccountTypeId == ldvm.AccountTypeId)
                        //&& (ldvm.AccountHeadId == null || ledger.AccountHeadId == ldvm.AccountHeadId)
                        && (ldvm.PrimaryAccountId == null || ledger.PrimaryAccountId == ldvm.PrimaryAccountId)
                        && (ldvm.LedgerId == null || ledger.LedgerId == ldvm.LedgerId)
                        select new AccountViewModel
                        {
                            Id = ledger.LedgerId,
                            LedgerId = ledger.LedgerId,
                            LedgerName = ledger.LedgerName,
                            AccountTypeId = ledger.AccountTypeId,
                            AccountType = ledger.COAAccountType.AccountCategoryDescription,
                            AccountCode = ledger.COAAccountType.AccountCode,
                            AccountTypeCode = ledger.COAAccountType.AccountCode,
                            AccountLedgerCode = ledger.AccountLedegerCode,
                            AccountCategoryId = ledger.AccountCategoryId,
                            AccountCategory = ledger.COACategoryMaster.AccountCategoryDescription,
                            CategoryCode = ledger.COACategoryMaster.CategoryCode,
                            AccountHeadId = ledger.AccountHeadId,
                            AccountHead = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == ledger.AccountHeadId).LedgerName,
                            AccountHeadCode = "200",
                            PrimaryAccountId = ledger.PrimaryAccountId,
                            PrimaryAccount = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == ledger.PrimaryAccountId).LedgerName,
                            PrimaryCode = "300",
                            LogicalDigit = ledger.LogicalDigit,
                            OpeningBalance = ledger.OpeningBalance,
                            Description = ledger.Description,
                            ReferenceType = ledger.ReferenceType,
                            LedgerAccountNo = ledger.LedgerAccountNo,
                            LedgerCode = ledger.LedgerCode,
                            UserRefId = _LoginUser.UserID
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetDivisionalAccountAsDataSource(DataSourceRequest request, AccountViewModel ldvm)
        {
            var list = (from ledger in _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>()
                        where ledger.DivisionalAccountId == null && ledger.IntemediateAccountId != null 
                        && ledger.AccountHeadId != null && ledger.PrimaryAccountId != null
                        && (ldvm.AccountCategoryId == null || ledger.AccountCategoryId == ldvm.AccountCategoryId)
                        && (ldvm.AccountTypeId == null || ledger.AccountTypeId == ldvm.AccountTypeId)
                        && (ldvm.IntermediateAccountId == null || ledger.IntemediateAccountId == ldvm.IntermediateAccountId)
                        && (ldvm.LedgerId == null || ledger.LedgerId == ldvm.LedgerId)
                        select new AccountViewModel
                        {
                            Id = ledger.LedgerId,
                            LedgerId = ledger.LedgerId,
                            LedgerName = ledger.LedgerName,
                            AccountTypeId = ledger.AccountTypeId,
                            AccountType = ledger.COAAccountType.AccountCategoryDescription,
                            AccountCode = ledger.COAAccountType.AccountCode,
                            AccountTypeCode = ledger.COAAccountType.AccountCode,
                            AccountLedgerCode = ledger.AccountLedegerCode,
                            AccountCategoryId = ledger.AccountCategoryId,
                            AccountCategory = ledger.COACategoryMaster.AccountCategoryDescription,
                            CategoryCode = ledger.COACategoryMaster.CategoryCode,
                            AccountHeadId = ledger.AccountHeadId,
                            AccountHead = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == ledger.AccountHeadId).LedgerName,
                            AccountHeadCode = "200",
                            PrimaryAccountId = ledger.PrimaryAccountId,
                            PrimaryAccount = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == ledger.PrimaryAccountId).LedgerName,
                            PrimaryCode = "300",
                            IntermediateAccountId = ledger.IntemediateAccountId,
                            IntermediateAccount = _fMSUnitOfWork.DbEntityContext.Set<COALedgerDetail>().FirstOrDefault(h => h.LedgerId == ledger.IntemediateAccountId).LedgerName,
                            IntermediateCode = "400",
                            LogicalDigit = ledger.LogicalDigit,
                            OpeningBalance = ledger.OpeningBalance,
                            Description = ledger.Description,
                            ReferenceType = ledger.ReferenceType,
                            LedgerAccountNo = ledger.LedgerAccountNo,
                            LedgerCode = ledger.LedgerCode,
                            UserRefId = _LoginUser.UserID
                        });
            return list?.ToDataSourceResult(request);
        }
    }
}
