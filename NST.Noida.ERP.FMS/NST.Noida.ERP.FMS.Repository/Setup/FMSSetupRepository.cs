using NST.Noida.ERP.FMS.Common.Enums;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Model.DbContextEntities.PIMSEntityDataModel;
using NST.Noida.ERP.FMS.Repository.Implementations.NoidaFMSImplementations;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace NST.Noida.ERP.FMS.Repository.Setup
{
    public class FMSSetupRepository : FMSRepository<PartyMaster>, IFMSSetupRepository
    {
        public FMSSetupRepository(DbContext context) : base(context)
        {

        }

        public void SaveDocumentNumberingScheme(DocumentNumberingScheme documentNumberingScheme, int userId)
        {
            documentNumberingScheme.FinancialYear1 = null;

            if (documentNumberingScheme.Id != 0)
            {
                _addOrUpdateHelper.Modified(_context, documentNumberingScheme, userId);
            }
            else
            {
                _addOrUpdateHelper.Added(_context, documentNumberingScheme, userId);
            }
        }

        public void SaveParty(PartyMaster partyMaster, int userId)
        {
            //partyMaster.BranchMaster = null;
            //partyMaster.BankMaster = null;
            //partyMaster.COALedgerDetail = null;
            //partyMaster.Configuration = null;
            if (partyMaster.PartyId != 0)
            {
                _addOrUpdateHelper.Modified(_context, partyMaster, userId);
            }
            else
            {
                _addOrUpdateHelper.Added(_context, partyMaster, userId);
            }
        }
        public PartyMaster GetPartyCodeByPartyId(int partyId)
        {
            using(var dbcontext=new NoidaFMSEntities())
            {
                var party = dbcontext.PartyMasters.Where(p => p.PartyId == partyId).FirstOrDefault();
                return party;
            }
        }

        //public void SaveContractor(Contractor contractor, int userId)
        //{
        //    if (contractor.con_ContractorId != 0)
        //    {
        //        _addOrUpdateHelper.Modified(_context, contractor, userId);
        //    }
        //    else
        //    {
        //        _addOrUpdateHelper.Added(_context, contractor, userId);
        //    }
        //}

        public void SaveBank(BankMaster bankMasterData, int userId)
        {
            if (bankMasterData.bankId != 0)
            {
                _addOrUpdateHelper.Modified(_context, bankMasterData, userId);
            }
            else
            {
                _addOrUpdateHelper.Added(_context, bankMasterData, userId);
            }
        }

        public void SaveBranch(BranchMaster branchMasterData, int userId)
        {
            if (branchMasterData.branchId != 0)
            {
                _addOrUpdateHelper.Modified(_context, branchMasterData, userId);
            }
            else
            {
                _addOrUpdateHelper.Added(_context, branchMasterData, userId);
            }
        }

        public void SaveDARateData(DARateMaster DARateValData, int userId)
        {
            if (DARateValData.DARateId != 0)
            {
                _addOrUpdateHelper.Modified(_context, DARateValData, userId);
            }
            else
            {
                _addOrUpdateHelper.Added(_context, DARateValData, userId);
            }
        }

        //public void SaveWorkCircleMaster(WorkCircleMaster_PMS workCircleMaster, int userId)
        //{
        //    if (workCircleMaster.WorkCircleCode != 0)
        //    {
        //        _addOrUpdateHelper.Modified(_context, workCircleMaster, userId);
        //    }
        //    else
        //    {
        //        _addOrUpdateHelper.Added(_context, workCircleMaster, userId);
        //    }
        //}

        //public void SaveWorkCircleDetails(WorkCircleDetails_PMS workCircleDetails, int userId)
        //{
        //    if (workCircleDetails.CircleCodeUID != 0)
        //    {
        //        _addOrUpdateHelper.Modified(_context, workCircleDetails, userId);
        //    }
        //    else
        //    {
        //        _addOrUpdateHelper.Added(_context, workCircleDetails, userId);
        //    }
        //}

        public void SaveFinancialYear(FinancialYear financialYear, int userId)
        {
            if (financialYear.Id != 0)
            {
                _addOrUpdateHelper.Modified(_context, financialYear, userId);
            }
            else
            {
                _addOrUpdateHelper.Added(_context, financialYear, userId);
            }
        }

        public void SaveWorkCode(WorkCode workCode, int userId)
        {
            if (workCode.WorkId != 0)
            {
                _addOrUpdateHelper.Modified(_context, workCode, userId);
            }
            else
            {
                _addOrUpdateHelper.Added(_context, workCode, userId);
            }
        }

        public void SaveDARateData66(DARateMaster66 DARateValData, int userId)
        {
            if (DARateValData.DARateId != 0)
            {
                _addOrUpdateHelper.Modified(_context, DARateValData, userId);
            }
            else
            {
                _addOrUpdateHelper.Added(_context, DARateValData, userId);
            }
        }

        public void SaveGrossPayData66(GrossPayPayout66 GrosspayValData, int userId)
        {
            if (GrosspayValData.PayoutId != 0)
            {
                _addOrUpdateHelper.Modified(_context, GrosspayValData, userId);
            }
            else
            {
                _addOrUpdateHelper.Added(_context, GrosspayValData, userId);
            }
        }

        public void SaveSector(Sector SectorValData, int userId)
        {
            if (SectorValData.SectorId != 0)
            {
                Type type = SectorValData.GetType();

                System.Reflection.PropertyInfo propertyInfo = type.GetProperty(EnumAddOrUpdate.ModifiedBy.ToString());
                propertyInfo.SetValue(SectorValData, userId, null);

                propertyInfo = type.GetProperty(EnumAddOrUpdate.ModifiedDate.ToString());
                propertyInfo.SetValue(SectorValData, DateTime.Now, null);

                _context.Entry(SectorValData).State = EntityState.Modified;
                _context.Entry(SectorValData).Property(EnumAddOrUpdate.CreatedBy.ToString()).IsModified = false;
                _context.Entry(SectorValData).Property(EnumAddOrUpdate.CreatedDate.ToString()).IsModified = false;
            }
            else
            {
                Type type = SectorValData.GetType();

                System.Reflection.PropertyInfo propertyInfo = type.GetProperty(EnumAddOrUpdate.CreatedBy.ToString());
                propertyInfo.SetValue(SectorValData, userId, null);

                propertyInfo = type.GetProperty(EnumAddOrUpdate.CreatedDate.ToString());
                propertyInfo.SetValue(SectorValData, DateTime.Now, null);

                _context.Entry(SectorValData).State = EntityState.Added;
                _context.Entry(SectorValData).Property(EnumAddOrUpdate.ModifiedBy.ToString()).IsModified = false;
                _context.Entry(SectorValData).Property(EnumAddOrUpdate.ModifiedDate.ToString()).IsModified = false;
            }
        }

        public void SaveBlock(Block BlockValData, int userId)
        {
            if (BlockValData.BlockId != 0)
            {
                Type type = BlockValData.GetType();

                System.Reflection.PropertyInfo propertyInfo = type.GetProperty(EnumAddOrUpdate.ModifiedBy.ToString());
                propertyInfo.SetValue(BlockValData, userId, null);

                propertyInfo = type.GetProperty(EnumAddOrUpdate.ModifiedDate.ToString());
                propertyInfo.SetValue(BlockValData, DateTime.Now, null);

                _context.Entry(BlockValData).State = EntityState.Modified;
                _context.Entry(BlockValData).Property(EnumAddOrUpdate.CreatedBy.ToString()).IsModified = false;
                _context.Entry(BlockValData).Property(EnumAddOrUpdate.CreatedDate.ToString()).IsModified = false;
            }
            else
            {
                Type type = BlockValData.GetType();

                System.Reflection.PropertyInfo propertyInfo = type.GetProperty(EnumAddOrUpdate.CreatedBy.ToString());
                propertyInfo.SetValue(BlockValData, userId, null);

                propertyInfo = type.GetProperty(EnumAddOrUpdate.CreatedDate.ToString());
                propertyInfo.SetValue(BlockValData, DateTime.Now, null);

                _context.Entry(BlockValData).State = EntityState.Added;
                _context.Entry(BlockValData).Property(EnumAddOrUpdate.ModifiedBy.ToString()).IsModified = false;
                _context.Entry(BlockValData).Property(EnumAddOrUpdate.ModifiedDate.ToString()).IsModified = false;
            }
        }
        //public void SaveUserAmountMapping(ConfigureRole valData, int userId)
        //{
        //    if (valData.Id != 0)
        //    {
        //        //

        //        _addOrUpdateHelper.Modified(_context, valData, userId);


        //    }
        //    else
        //    {
        //        _addOrUpdateHelper.Added(_context, valData, userId);
        //    }
        //}

        public List<Configuration> GetWorkCircleData()
        {
            var workCircle = _context.Set<DivisionMaster>();

            var data = (from work in workCircle
                        where work.IsActive == true
                        select new
                        {
                            ConfigurationId = work.DivisionId,
                            ConfigText = work.DivisionName
                        }).Distinct().ToList()
                        .Select(x => new Configuration()
                        {
                            ConfigurationId = x.ConfigurationId,
                            ConfigText = x.ConfigText
                        });

            return data.ToList();
        }

        //public List<dynamic> GetUserWorkCircleData()
        //{
        //    var userWorkCircleData = _context.Set<UserWorkCircleMaster>();

        //    var data = (from uwc in userWorkCircleData
        //                select new
        //                {
        //                    uwc.Id,
        //                    uwc.UserId,
        //                    uwc.WorkCircleId,
        //                    uwc.CreatedBy,
        //                    uwc.CreatedOn,
        //                    uwc.ModifiedBy,
        //                    uwc.ModifiedOn,
        //                    UserName = "",
        //                    WorkCircleName = uwc.WorkCircleMaster_PMS.WorkCircle
        //                }).ToList<dynamic>();

        //    return data;
        //}

        public void SaveUserWorkCircleMapping(UserWorkCircleMaster userWorkCircleData, int UserId)
        {
            if (userWorkCircleData.Id != 0)
            {
                _addOrUpdateHelper.Modified(_context, userWorkCircleData, UserId);
            }
            else
            {
                _addOrUpdateHelper.Added(_context, userWorkCircleData, UserId);
            }
        }

        public List<dynamic> GetFixedAssetDepData()
        {
            var assetReceivableData = _context.Set<AssetReceivableMaster>();
            try
            {
                var data = (from asset in assetReceivableData
                            select new
                            {
                                asset.Id,
                                asset.AssetId,
                                asset.FinancialYearId,
                                asset.DepriciationRate,
                                AssetName = asset.AssetReceivableDetail != null ? asset.AssetReceivableDetail.AssentName : "",
                                FinancialYearCode = asset.FinancialYear != null ? asset.FinancialYear.FYYearCode : "",
                                asset.CreatedBy,
                                asset.CreatedOn,
                                asset.ModifiedBy,
                                asset.ModifiedOn
                            }).ToList<dynamic>();

                return data;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void SaveFixedAssetDepriciation(AssetReceivableMaster assetReceivedMaster, int UserId)
        {
            if (assetReceivedMaster.Id != 0)
            {
                _addOrUpdateHelper.Modified(_context, assetReceivedMaster, UserId);
            }
            else
            {
                _addOrUpdateHelper.Added(_context, assetReceivedMaster, UserId);
            }
        }
    }
}
