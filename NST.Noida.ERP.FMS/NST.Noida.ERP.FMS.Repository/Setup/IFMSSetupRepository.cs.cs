using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Model.DbContextEntities.PIMSEntityDataModel;
using NST.Noida.ERP.FMS.Repository.Contracts.NoidaFMSContracts;
using System.Collections.Generic;

namespace NST.Noida.ERP.FMS.Repository.Setup
{
    public interface IFMSSetupRepository: IFMSRepository<PartyMaster>
    {
        void SaveDocumentNumberingScheme(DocumentNumberingScheme documentNumberingScheme, int userId);

        void SaveParty(PartyMaster PartyMaster, int userId);

        //void SaveContractor(Contractor contractor, int userId);

        void SaveBank(BankMaster bankMasterData, int userId);

        void SaveBranch(BranchMaster branchMasterData, int userId);

        void SaveDARateData(DARateMaster DARateValData, int userId);

        //void SaveWorkCircleMaster(WorkCircleMaster_PMS workCircleMaster, int userId);

        //void SaveWorkCircleDetails(WorkCircleDetails_PMS workCircleDetails, int userId);

        void SaveFinancialYear(FinancialYear financialYear, int userId);

        void SaveWorkCode(WorkCode workCode, int userId);

        void SaveDARateData66(DARateMaster66 DARateValData, int userId);

        void SaveGrossPayData66(GrossPayPayout66 GrosspayValData, int userId);

        void SaveSector(Sector SectorValData, int userId);

        void SaveBlock(Block BlockValData, int userId);

        //void SaveUserAmountMapping(ConfigureRole valData, int userId);

        List<Configuration> GetWorkCircleData();

        //List<dynamic> GetUserWorkCircleData();

        void SaveUserWorkCircleMapping(UserWorkCircleMaster userWorkCircleData, int UserId);

        List<dynamic> GetFixedAssetDepData();

        void SaveFixedAssetDepriciation(AssetReceivableMaster assetReceivedMaster, int UserId);
        PartyMaster GetPartyCodeByPartyId(int partyId);
    }
}
