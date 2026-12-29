using Microsoft.Reporting.WebForms;
using NST.Noida.ERP.FMS.Common;
using NST.Noida.ERP.FMS.Common.Enums;
using NST.Noida.ERP.FMS.Common.Helpers;
using NST.Noida.ERP.FMS.Service;
using NST.Noida.ERP.FMS.Service.DigitalSign;
using NST.Noida.ERP.FMS.ViewModel;
using NST.Noida.ERP.FMS.Web.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web.Mvc;

namespace NST.Noida.ERP.FMS.Web.Controllers
{
    public class DigitalSignController : BaseController
    {
        private readonly int FinancialYearIdSeed = Convert.ToInt16(ConfigurationManager.AppSettings["FinancialYearIdSeed"]);
        public string rdlcFolderPath = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["RDLCFolderPath"]) ? ConfigurationManager.AppSettings["RDLCFolderPath"] : string.Empty;
        private readonly IFMSBudgetService _fMSBudgetService;
        private readonly ISigner _signer;
        SignatureVM _SignatureVMApp1;
        SignatureVM _SignatureVMApp2;
        SignatureVM _SignatureVMApp3;
        SignatureVM _SignatureVMApp4;
        public DigitalSignController(IFMSBudgetService fMSBudgetService, ISessionProvider sessionProvider, ISigner signer) : base(sessionProvider)
        {
            this._fMSBudgetService = fMSBudgetService;      
            this._signer = signer;
            _SignatureVMApp1 = new SignatureVM();
            _SignatureVMApp2 = new SignatureVM();
            _SignatureVMApp3 = new SignatureVM();
            _SignatureVMApp4 = new SignatureVM();
        }
        // GET: DigitalSign
        public ActionResult Index()
        {
            return View();
        }

        #region Report Viewer Method Budget

        public ActionResult EstimatedBudget(int id, int YearId)
        {
            var Approver1 = FMSConstant.APPROVER_LEVEL_1; //(int)BudgetEstimateApproverIds.ApproverL1;
            var Approver2 = FMSConstant.APPROVER_LEVEL_2; //(int)BudgetEstimateApproverIds.ApproverL2;
            var Approver3 = FMSConstant.APPROVER_LEVEL_3; //(int)BudgetEstimateApproverIds.ApproverL3;
            var Approver4 = FMSConstant.APPROVER_LEVEL_4; //(int)BudgetEstimateApproverIds.ApproverL4;
            var Approver5 = FMSConstant.APPROVER_LEVEL_5;
            TempData["YearId"] = YearId.ToString();
            ViewBag.YearId = YearId.ToString();
            ViewBag.BudgetGridId = id;
            List<PrimaryBudgetEstimationDetailVM> Obj = new List<PrimaryBudgetEstimationDetailVM>();
            //Obj = _fMSBudgetService.GetBudgetEstimateDataListById(id);

            _SignatureVMApp1 = _signer.SignatureDetails(Approver1, id.ToString(), YearId.ToString()); 
            _SignatureVMApp2 = _signer.SignatureDetails(Approver2, id.ToString(), YearId.ToString()); 
            _SignatureVMApp3 = _signer.SignatureDetails(Approver3, id.ToString(), YearId.ToString()); 

            ReportParameter reportPara_StartDate = new ReportParameter("ReportParameter_StartDate", DateTime.Now.Date.ToString());
            ReportParameter reportPara_EndDate = new ReportParameter("ReportParameter_EndDate", DateTime.Now.Date.ToString());
            ReportParameter reportPara_Approver1_Name = new ReportParameter("ReportParameter_Approver1_Name", _SignatureVMApp1.Name);
            ReportParameter reportPara_Approver1_Details = new ReportParameter("ReportParameter_Approver1_Details", _SignatureVMApp1.Details);
            ReportParameter reportPara_Approver2_Name = new ReportParameter("ReportParameter_Approver2_Name", _SignatureVMApp2.Name);
            ReportParameter reportPara_Approver2_Details = new ReportParameter("ReportParameter_Approver2_Details", _SignatureVMApp2.Details);
            ReportParameter reportPara_Approver3_Name = new ReportParameter("ReportParameter_Approver3_Name", _SignatureVMApp3.Name);
            ReportParameter reportPara_Approver3_Details = new ReportParameter("ReportParameter_Approver3_Details", _SignatureVMApp3.Details);
            ReportDataSource datasource = new ReportDataSource("BudgetTemplateDataSet", Obj);
            ReportParameter[] reportParameters = new ReportParameter[] { reportPara_StartDate, reportPara_EndDate, reportPara_Approver1_Name, reportPara_Approver2_Name, reportPara_Approver3_Name, reportPara_Approver1_Details, reportPara_Approver2_Details, reportPara_Approver3_Details };
            return ReportViewerBudget(datasource, reportParameters);
        }

        private ActionResult ReportViewerBudget(ReportDataSource reportDataSource, ReportParameter[] reportParameters = null)
        {
            string reportPath = rdlcFolderPath + RDLCReportName.DigitalSignBudget;
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                SizeToReportContent = true,
                AsyncRendering = false,
                ZoomMode = ZoomMode.FullPage
            };
            //reportViewer.ServerReport
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + reportPath;
            reportViewer.LocalReport.DataSources.Clear();

            if (reportParameters != null)
                reportViewer.LocalReport.SetParameters(reportParameters);

            reportViewer.LocalReport.DataSources.Add(reportDataSource);

            ViewBag.ReportViewer = reportViewer;
            //return PartialView("BudgetTemplate");
            return View("Index");
        }

        #endregion
    }
}