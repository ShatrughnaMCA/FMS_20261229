using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.Reporting.WebForms;
using Newtonsoft.Json;
using NST.Noida.ERP.FMS.Common;
using NST.Noida.ERP.FMS.Common.Constants;
using NST.Noida.ERP.FMS.Common.Enums;
using NST.Noida.ERP.FMS.Common.Helpers;
using NST.Noida.ERP.FMS.Model.DbContextEntities.FMSEntityDataModel;
using NST.Noida.ERP.FMS.Service;
using NST.Noida.ERP.FMS.ViewModel;
using NST.Noida.ERP.FMS.Web.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace NST.Noida.ERP.FMS.Web.Controllers
{
    public class ReportController : BaseController
    {
        IFMSReportService _fmsReportService;
        private readonly IFMSExpenseVoucherService _fMSExpenseVoucherService;
        private readonly IFMSJournalVoucherService _fMSJournalVoucherService;
        private readonly IFMSPaymentVoucherVendorService _fMSPaymentVoucherService;
        private readonly IFMSCashVoucherService _fMSCashVoucherService;
        public string rdlcFolderPath = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["RDLCFolderPath"]) ? ConfigurationManager.AppSettings["RDLCFolderPath"] : string.Empty;
        public string tdsLedgerId = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["TDS"]) ? ConfigurationManager.AppSettings["TDS"] : string.Empty;
        public ReportController(ISessionProvider sessionProvider, IFMSReportService fMSReportService, IFMSExpenseVoucherService fMSExpenseVoucherService, IFMSPaymentVoucherVendorService fMSPaymentVoucherService, IFMSJournalVoucherService fMSJournalVoucherService, IFMSCashVoucherService fMSCashVoucherService) : base(sessionProvider)
        {
            _fmsReportService = fMSReportService;
            this._fMSExpenseVoucherService = fMSExpenseVoucherService;
            this._fMSJournalVoucherService = fMSJournalVoucherService;
            this._fMSPaymentVoucherService = fMSPaymentVoucherService;
            this._fMSCashVoucherService = fMSCashVoucherService;
        }

        // GET: Report
        public ActionResult Index()
        {
            return View();
        }

        #region Report Viewer Method

        private ActionResult ReportViewer(string reportPath, ReportDataSource reportDataSource, ReportParameter[] reportParameters = null)
        {
            Report(reportPath, reportDataSource, reportParameters);
            return View("ReportViewer");
        }

        private ActionResult ReportViewerPartial(string reportPath, ReportDataSource reportDataSource, ReportParameter[] reportParameters = null)
        {
            Report(reportPath, reportDataSource, reportParameters);
            return PartialView(@"~/Views/DigitalSign/BudgetTemplate.cshtml");
        }

        private void Report(string reportPath, ReportDataSource reportDataSource, ReportParameter[] reportParameters = null)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                SizeToReportContent = true,
                AsyncRendering = false,
                ZoomMode = ZoomMode.FullPage
            };

            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + reportPath;
            reportViewer.LocalReport.DataSources.Clear();

            if (reportParameters != null)
                reportViewer.LocalReport.SetParameters(reportParameters);

            reportViewer.LocalReport.DataSources.Add(reportDataSource);

            ViewBag.ReportViewer = reportViewer;
        }

        private ActionResult PaymentViewer(string reportPath, ReportDataSource[] reportDataSource, ReportParameter[] reportParameters = null)
        {
            PaymentViewerLocal(reportPath, reportDataSource, reportParameters);
            return View("PaymentViewer");
        }
        private void PaymentViewerLocal(string reportPath, ReportDataSource[] reportDataSource, ReportParameter[] reportParameters = null)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                SizeToReportContent = true,
                AsyncRendering = false,
                ZoomMode = ZoomMode.FullPage
            };

            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + reportPath;
            reportViewer.LocalReport.DataSources.Clear();

            if (reportParameters != null)
                reportViewer.LocalReport.SetParameters(reportParameters);

            reportViewer.LocalReport.DataSources.AddRange(reportDataSource);
            //reportViewer.LocalReport.DataSources.Add(reportDataSource);

            ViewBag.ReportViewer = reportViewer;
        }

        #endregion

        #region RDLC Download PDF

        public void DownloadPdf(string fileName, ReportDataSource rdpReportModel)
        {
            try
            {
                Warning[] warnings;
                string[] streamIds;
                string mimeType = string.Empty;
                string encoding = string.Empty;
                string extension = string.Empty;
                ReportViewer viewer = new ReportViewer();
                
                viewer.LocalReport.Refresh();
                var ReportPath = Server.MapPath(@"\Reports\") + fileName;
                viewer.LocalReport.ReportPath = ReportPath;
                viewer.LocalReport.DataSources.Add(rdpReportModel);
                viewer.LocalReport.EnableHyperlinks = true;

                //System.Drawing.Printing.PageSettings ps = new System.Drawing.Printing.PageSettings();
                //ps.Landscape = true;
                //ps.PaperSize = new System.Drawing.Printing.PaperSize("A4", 827, 1170);
                //ps.PaperSize.RawKind = (int)System.Drawing.Printing.PaperKind.A4;
                //viewer.SetPageSettings(ps);

                //viewer.LocalReport.SubreportProcessing += new SubreportProcessingEventHandler(SetSubDataSource);

                byte[] bytes = viewer.LocalReport.Render("PDF", null, out mimeType, out encoding, out extension, out streamIds, out warnings);

                ////Download File
                HttpContext.Response.Buffer = true;
                HttpContext.Response.Clear();
                HttpContext.Response.ContentType = mimeType;
                HttpContext.Response.AddHeader("content-disposition", "attachment; filename= " + fileName + ".pdf");
                HttpContext.Response.OutputStream.Write(bytes, 0, bytes.Length); // create the file  
                HttpContext.Response.Flush(); // send it to the client to download 
                HttpContext.Response.End();
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }

        public void SetSubDataSource(object sender, SubreportProcessingEventArgs e)
        {
            var mainSource = ((LocalReport)sender).DataSources["DataSet1"];
            var subSource = ((List<PaymentVoucherViewModel>)mainSource.Value).First().PaymentVoucherVendorDetailsVM;//.subclassitems;
            e.DataSources.Add(new ReportDataSource("SubDataSet1", subSource));
        }

        public void DownloadReportPdf(string fileName, ReportDataSource rdpReportModel, ReportParameter[] reportParameters)
        {
            try
            {
                Warning[] warnings;
                string[] streamIds;
                string mimeType = string.Empty;
                string encoding = string.Empty;
                string extension = string.Empty;
                ReportViewer viewer = new ReportViewer();
                viewer.LocalReport.Refresh();
                var ReportPath = Server.MapPath(@"\Reports\") + fileName;
                viewer.LocalReport.ReportPath = ReportPath;

                if (reportParameters != null)
                    viewer.LocalReport.SetParameters(reportParameters);

                //ViewBag.ReportViewer = viewer;
                viewer.LocalReport.DataSources.Add(rdpReportModel);
                viewer.LocalReport.EnableHyperlinks = true;
                
                byte[] bytes = viewer.LocalReport.Render("PDF", null, out mimeType, out encoding, out extension, out streamIds, out warnings);

                ////Download File
                HttpContext.Response.Buffer = true;
                HttpContext.Response.Clear();
                HttpContext.Response.ContentType = mimeType;
                HttpContext.Response.AddHeader("content-disposition", "attachment; filename= " + fileName + ".pdf");
                HttpContext.Response.OutputStream.Write(bytes, 0, bytes.Length); // create the file  
                HttpContext.Response.Flush(); // send it to the client to download 
                HttpContext.Response.End();
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }

        public void DownloadRdlcReportPdf(string fileName,string rdlcFile, ReportDataSource rdpReportModel, ReportParameter[] reportParameters)
        {
            try
            {
                Warning[] warnings;
                string[] streamIds;
                string mimeType = string.Empty;
                string encoding = string.Empty;
                string extension = string.Empty;
                ReportViewer viewer = new ReportViewer();
                viewer.LocalReport.Refresh();
                var ReportPath = Server.MapPath(@"\Reports\") + rdlcFile;
                viewer.LocalReport.ReportPath = ReportPath;

                if (reportParameters != null)
                    viewer.LocalReport.SetParameters(reportParameters);

                //ViewBag.ReportViewer = viewer;
                viewer.LocalReport.DataSources.Add(rdpReportModel);
                viewer.LocalReport.EnableHyperlinks = true;

                byte[] bytes = viewer.LocalReport.Render("PDF", null, out mimeType, out encoding, out extension, out streamIds, out warnings);

                ////Download File
                HttpContext.Response.Buffer = true;
                HttpContext.Response.Clear();
                HttpContext.Response.ContentType = mimeType;
                HttpContext.Response.AddHeader("content-disposition", "attachment; filename= " + fileName + ".pdf");
                HttpContext.Response.OutputStream.Write(bytes, 0, bytes.Length); // create the file  
                HttpContext.Response.Flush(); // send it to the client to download 
                HttpContext.Response.End();
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }

        //public File DownloadRdlcReportPdf2(string fileName, string rdlcFile, ReportDataSource rdpReportModel, ReportParameter[] reportParameters)
        //{
        //    try
        //    {
        //        Warning[] warnings;
        //        string[] streamIds;
        //        string mimeType = string.Empty;
        //        string encoding = string.Empty;
        //        string extension = string.Empty;
        //        ReportViewer viewer = new ReportViewer();
        //        viewer.LocalReport.Refresh();
        //        var ReportPath = Server.MapPath(@"\Reports\") + rdlcFile;
        //        viewer.LocalReport.ReportPath = ReportPath;

        //        if (reportParameters != null)
        //            viewer.LocalReport.SetParameters(reportParameters);

        //        //ViewBag.ReportViewer = viewer;
        //        viewer.LocalReport.DataSources.Add(rdpReportModel);
        //        viewer.LocalReport.EnableHyperlinks = true;

        //        byte[] bytes = viewer.LocalReport.Render("PDF", null, out mimeType, out encoding, out extension, out streamIds, out warnings);

        //        return File(bytes, mimeType, "report.pdf");
        //        //////Download File
        //        //HttpContext.Response.Buffer = true;
        //        //HttpContext.Response.Clear();
        //        //HttpContext.Response.ContentType = mimeType;
        //        //HttpContext.Response.AddHeader("content-disposition", "attachment; filename= " + fileName + ".pdf");
        //        //HttpContext.Response.OutputStream.Write(bytes, 0, bytes.Length); // create the file  
        //        //HttpContext.Response.Flush(); // send it to the client to download 
        //        //HttpContext.Response.End();
        //    }
        //    catch (Exception ex)
        //    {
        //        throw (ex);
        //    }
        //}
        public void DownloadRdlcReportExcel(string fileName, string rdlcFile, ReportDataSource rdpReportModel, ReportParameter[] reportParameters)
        {
            try
            {
                Warning[] warnings;
                string[] streamIds;
                string mimeType = string.Empty;
                string encoding = string.Empty;
                string extension = string.Empty;
                ReportViewer viewer = new ReportViewer();
                viewer.LocalReport.Refresh();
                var ReportPath = Server.MapPath(@"\Reports\") + rdlcFile;
                viewer.LocalReport.ReportPath = ReportPath;

                if (reportParameters != null)
                    viewer.LocalReport.SetParameters(reportParameters);

                //ViewBag.ReportViewer = viewer;
                viewer.LocalReport.DataSources.Add(rdpReportModel);
                viewer.LocalReport.EnableHyperlinks = true;

                byte[] bytes = viewer.LocalReport.Render("Excel", null, out mimeType, out encoding, out extension, out streamIds, out warnings);

                ////Download File
                //HttpContext.Response.Buffer = true;
                //HttpContext.Response.Clear();
                //HttpContext.Response.ContentType = mimeType;
                HttpContext.Response.AddHeader("content-disposition", "attachment; filename= " + fileName + ".xlsx");
                //File(bytes, "xlsx");
                //HttpContext.Response.OutputStream.Write(bytes, 0, bytes.Length); // create the file 
                HttpContext.Response.BinaryWrite(bytes);
                HttpContext.Response.Flush(); // send it to the client to download 
                HttpContext.Response.End();
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }

        #endregion

        #region Trial Balance Ledger Wise Report

        public ActionResult TrialBalanceReport()
        {
            var _reportSearchParameter = new ReportSearchParameter
            {
                LedgerDate = DateTime.Now
            };
            return View(_reportSearchParameter);
        }

        public ActionResult TrialBalanceReportSearch(ReportSearchParameter trialBalanceLedgerSearchParameter)
        {
            if (ModelState.IsValid)
            {
                ViewBag.PageName = ReportName.TrialBalanceReport; // Page Url
                ViewBag.PageUrl = ReportName.TrialBalanceReport.Replace(" ", "");// Page Url

                // in case of if report is not peroidic
                if (trialBalanceLedgerSearchParameter.ReportDataTypeId != (int)ReportDataType.Periodic)
                {
                    trialBalanceLedgerSearchParameter.EndDate = null;
                    if (trialBalanceLedgerSearchParameter.ReportDataTypeId == (int)ReportDataType.FinancialYear) { trialBalanceLedgerSearchParameter.LedgerDate = null; }
                }

                if (trialBalanceLedgerSearchParameter.ReportDataTypeId != (int)ReportDataType.FinancialYear) { trialBalanceLedgerSearchParameter.FinancialYearId = 0; }

                return GetTrialBalanceLedgerWiseReport(trialBalanceLedgerSearchParameter);

            }
            else
                return View("TrialBalanceReport", trialBalanceLedgerSearchParameter);
        }

        private ActionResult GetTrialBalanceLedgerWiseReport(ReportSearchParameter trialBalanceLedgerSearchParameter)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                string reportPath = rdlcFolderPath + RDLCReportName.TrialBalanceLedgerWiseReport;
                object[] parameters = { trialBalanceLedgerSearchParameter.LedgerDate, trialBalanceLedgerSearchParameter.FinancialYearId, 0, 0, trialBalanceLedgerSearchParameter.EndDate, trialBalanceLedgerSearchParameter.DepartmentId };
                var _objTrialBalanceLedgerWiseAsOnDateList = _fmsReportService.CallSPTrialBalanceLedgerWiseAsOnDate(parameters);

                string endDate = trialBalanceLedgerSearchParameter.EndDate != null ? trialBalanceLedgerSearchParameter.EndDate.ToString() : string.Empty;
                ReportParameter reportPara_StartDate = new ReportParameter("ReportParameter_StartDate", trialBalanceLedgerSearchParameter.LedgerDate.Value.ToString("dd-MM-yyyy"));
                ReportParameter reportPara_EndDate = new ReportParameter("ReportParameter_EndDate", trialBalanceLedgerSearchParameter.EndDate.Value.ToString("dd-MM-yyyy"));
                ReportParameter reportPara_FinancialYearCode = new ReportParameter("ReportParameter_FinancialYearCode", trialBalanceLedgerSearchParameter.FinancialYearCode);
                ReportParameter reportPara_DepartmentName = new ReportParameter("ReportParameter_DepartmentName", trialBalanceLedgerSearchParameter.DepartmentName);

                ReportDataSource datasource = new ReportDataSource("TrialBalanceLedgerWiseDataSet", _objTrialBalanceLedgerWiseAsOnDateList);
                ReportParameter[] reportParameters = new ReportParameter[] { reportPara_StartDate, reportPara_EndDate, reportPara_FinancialYearCode, reportPara_DepartmentName };

                return ReportViewer(reportPath, datasource, reportParameters);
            }
            return null;
        }

        #endregion

        #region Bank Details Report

        public ActionResult BankDetailReport()
        {
            return View();
        }

        public ActionResult BankDetailsReportSearch(ReportSearchParameter reportSearchParameter)
        {
            if (ModelState.IsValid)
            {
                ViewBag.PageName = ReportName.BankReport; // Page Url
                ViewBag.PageUrl = ReportName.BankReport.Replace(" ", "");// Page Url
                //ViewBag.PageUrl = "BankAccountReport";
                //return GetBankReport(reportSearchParameter);
                return GetBankAccountReport(reportSearchParameter);
            }
            else
                return View("BankDetailReport", reportSearchParameter);
        }
        private ActionResult GetBankAccountReport(ReportSearchParameter _SearchParameter)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                //string reportPath = rdlcFolderPath + RDLCReportName.BankReport;
                string reportPath = rdlcFolderPath + "BankAccountReport.rdlc";
                object[] parameters = { _SearchParameter.BankID, _SearchParameter.StartDate,_SearchParameter.EndDate };
                //ReportParameter reportPara_BankName = new ReportParameter("ReportParameter_BankName", !string.IsNullOrEmpty(_SearchParameter.BankName) ? _SearchParameter.BankName : "--");
                //ReportParameter reportPara_BranchName = new ReportParameter("ReportParameter_BranchName", !string.IsNullOrEmpty(_SearchParameter.BranchName) ? _SearchParameter.BranchName : "--");
                //var _objList = _fmsReportService.CallSPBankReport(parameters);
                List<USPBankAccountReportVM> _objList = _fmsReportService.CallUSPBankAccountReport(parameters);

                ReportDataSource datasource = new ReportDataSource("DSBankAccountReport", _objList);
                //ReportParameter[] reportParameters = new ReportParameter[] { reportPara_BankName, reportPara_BranchName };
                return ReportViewer(reportPath, datasource, null);
            }
            return null;
        }
        private ActionResult GetBankReport(ReportSearchParameter BankSearchParameter)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                string reportPath = rdlcFolderPath + RDLCReportName.BankReport;

                object[] parameters = { BankSearchParameter.BankID, BankSearchParameter.BranchID };
                ReportParameter reportPara_BankName = new ReportParameter("ReportParameter_BankName", !string.IsNullOrEmpty(BankSearchParameter.BankName) ? BankSearchParameter.BankName : "--");
                ReportParameter reportPara_BranchName = new ReportParameter("ReportParameter_BranchName", !string.IsNullOrEmpty(BankSearchParameter.BranchName) ? BankSearchParameter.BranchName : "--");

                var _objList = _fmsReportService.CallSPBankReport(parameters);

                ReportDataSource datasource = new ReportDataSource("dsBankReport", _objList);
                ReportParameter[] reportParameters = new ReportParameter[] { reportPara_BankName, reportPara_BranchName };
                return ReportViewer(reportPath, datasource, reportParameters);
            }
            return null;
        }
        #endregion             

        #region Cash/Bank Book Report

        public ActionResult CashBankBookReport()
        {
            var _reportSearchParameter = new ReportSearchParameter
            {
                EndDate = DateTime.Now,
                LedgerDate = DateTime.Now.AddDays(-15)
            };
            return View(_reportSearchParameter);
        }

        public ActionResult CashBankBookReportSearch(ReportSearchParameter reportSearchParameter)
        {
            if (ModelState.IsValid)
            {
                ViewBag.PageName = ReportName.CashBankBookReport; // Page Url
                ViewBag.PageUrl = ReportName.CashBankBookReport.Replace(" ", "");// Page Url

                if (reportSearchParameter.ReportTypeId == FMSConstant.REPORT_TYPE_GROUP) // group by 'Code'
                {
                    return GetCashBankBookSummaryReport(reportSearchParameter);
                }
                else
                {
                    return GetCashBankBookReport(reportSearchParameter);
                }
            }
            else
                return View("CashBankBookReport", reportSearchParameter);
        }

        private ActionResult GetCashBankBookReport(ReportSearchParameter reportSearchParameter)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                string reportPath = rdlcFolderPath + RDLCReportName.CashBankBookReport;

                object[] parameters = { reportSearchParameter.LedgerDate, reportSearchParameter.EndDate, 1, reportSearchParameter.BankID, reportSearchParameter.BranchID, 0 };
                var _objCashBankBookReportList = _fmsReportService.CallUSPGetCashBook(parameters);

                string endDate = reportSearchParameter.EndDate != null ? reportSearchParameter.EndDate.ToString() : string.Empty;
                ReportParameter reportPara_StartDate = new ReportParameter("ReportParameter_StartDate", reportSearchParameter.LedgerDate.ToString());
                ReportParameter reportPara_EndDate = new ReportParameter("ReportParameter_EndDate", reportSearchParameter.EndDate.ToString());
                ReportParameter reportPara_BankName = new ReportParameter("ReportParameter_BankName", reportSearchParameter.BankName);
                ReportParameter reportPara_BranchName = new ReportParameter("ReportParameter_BranchName", reportSearchParameter.BranchName);

                ReportDataSource datasource = new ReportDataSource("CashBankBookReportDataSet", _objCashBankBookReportList);
                ReportParameter[] reportParameters = new ReportParameter[] { reportPara_StartDate, reportPara_EndDate, reportPara_BankName, reportPara_BranchName };

                return ReportViewer(reportPath, datasource, reportParameters);
            }
            return null;
        }

        private ActionResult GetCashBankBookSummaryReport(ReportSearchParameter reportSearchParameter)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                string reportPath = rdlcFolderPath + RDLCReportName.CashBankBookSummaryReport;
                object[] parameters = { reportSearchParameter.LedgerDate, reportSearchParameter.EndDate, 1, reportSearchParameter.BankID, reportSearchParameter.BranchID, 1 };
                var _objCashBankBookReportList = _fmsReportService.CallUSPGetCashBook(parameters);

                string endDate = reportSearchParameter.EndDate != null ? reportSearchParameter.EndDate.ToString() : string.Empty;
                ReportParameter reportPara_StartDate = new ReportParameter("ReportParameter_StartDate", reportSearchParameter.LedgerDate.ToString());
                ReportParameter reportPara_EndDate = new ReportParameter("ReportParameter_EndDate", reportSearchParameter.EndDate.ToString());
                ReportParameter reportPara_BankName = new ReportParameter("ReportParameter_BankName", reportSearchParameter.BankName);
                ReportParameter reportPara_BranchName = new ReportParameter("ReportParameter_BranchName", reportSearchParameter.BranchName);

                ReportDataSource datasource = new ReportDataSource("CashBankBookSummaryDataSet", _objCashBankBookReportList);
                ReportParameter[] reportParameters = new ReportParameter[] { reportPara_StartDate, reportPara_EndDate, reportPara_BankName, reportPara_BranchName };

                return ReportViewer(reportPath, datasource, reportParameters);
            }
            return null;
        }

        #endregion

        #region Chart Of Account Report
        public ActionResult ChartOfAccountReport()
        {
            return View();
        }

        public ActionResult ChartOfAccountReportSearch(ReportSearchParameter reportSearchParameter)
        {
            if (ModelState.IsValid)
            {
                ViewBag.PageName = ReportName.ChartOfAccountReport;
                ViewBag.PageUrl = ReportName.ChartOfAccountReport.Replace(" ", "");// Page Url

                return ChartOfAccountSearchReport(reportSearchParameter);
            }
            else
                return View("ChartOfAccountReport", reportSearchParameter);
        }

        private ActionResult ChartOfAccountSearchReport(ReportSearchParameter reportSearchParameter)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                string reportPath = rdlcFolderPath + RDLCReportName.ChartOfAccountReport;
                object[] parameters = { reportSearchParameter.AccountCategoryId, reportSearchParameter.AccountHeadId, reportSearchParameter.PrimaryAccountId, reportSearchParameter.IntermediateAccountId, reportSearchParameter.DivisionalAccountId };

                ReportParameter reportPara_AccountCategory = new ReportParameter("ReportParameter_AccountCategoryName", reportSearchParameter.AccountCategoryName);
                ReportParameter reportPara_AccountHead = new ReportParameter("ReportParameter_AccountHeadName", reportSearchParameter.AccountHeadName);
                ReportParameter reportPara_PrimaryHead = new ReportParameter("ReportParameter_PrimaryHeadName", reportSearchParameter.PrimaryAccountName);
                ReportParameter reportPara_IntermidiateHead = new ReportParameter("ReportParameter_IntermidiateHeadName", reportSearchParameter.IntermediateAccountName);
                ReportParameter reportPara_DivisionalHead = new ReportParameter("ReportParameter_DivisionalHeadName", reportSearchParameter.DivisionalAccountName);

                var _objChartOfAccountReportList = _fmsReportService.GetChartOfAccountData(parameters);

                ReportDataSource datasource = new ReportDataSource("ChartOfAccountDataSet", _objChartOfAccountReportList);
                ReportParameter[] reportParameters = new ReportParameter[] { reportPara_AccountCategory, reportPara_AccountHead, reportPara_PrimaryHead, reportPara_IntermidiateHead, reportPara_DivisionalHead };

                return ReportViewer(reportPath, datasource, reportParameters);
            }
            return null;
        }
        #endregion

        #region Receipt Report

        public ActionResult ReceiptReport()
        {
            var _reportSearchParameter = new ReportSearchParameter
            {
                EndDate = DateTime.Now,
                LedgerDate = DateTime.Now.AddDays(-15),
                StartDate = DateTime.Now.AddDays(-7)
            };
            return View(_reportSearchParameter);
        }

        public ActionResult ReceiptReportSearch(ReportSearchParameter reportSearchParameter)
        {
            if (ModelState.IsValid)
            {
                ViewBag.PageName = ReportName.ReceiptReport;
                ViewBag.PageUrl = ReportName.ReceiptReport.Replace(" ", "");// Page Url

                if (reportSearchParameter.ReportTypeId == FMSConstant.REPORT_TYPE_GROUP) // group by 'Code'
                {
                    return GetReceiptSummaryReport(reportSearchParameter);
                }
                else if (reportSearchParameter.ReportTypeId == FMSConstant.REPORT_TYPE_ALL) // all receipts
                {
                    return GetAllReceiptReport(reportSearchParameter);
                }
                else
                {
                    return GetReceiptReport(reportSearchParameter);
                }
            }
            else
                return View("ReceiptReport", reportSearchParameter);
        }

        private ActionResult GetReceiptReport(ReportSearchParameter reportSearchParameter)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                string reportPath = rdlcFolderPath + RDLCReportName.ReceiptReport;

                //object[] parameters = { reportSearchParameter.StartDate, reportSearchParameter.EndDate, reportSearchParameter.ReceiptHeadId, reportSearchParameter.BankID, reportSearchParameter.BranchID, reportSearchParameter.ReportTypeId, reportSearchParameter.DepartmentId };
                //var _objReceiptReportList = _fmsReportService.CallUSPGetReceipt(parameters);

                DataSourceRequest request = new DataSourceRequest();
                //DataSourceResult result = _fmsReportService.USPReceiptReportAsDataSource(request, reportSearchParameter);
                DataSourceResult _receiptData = _fmsReportService.USPReceiptDetailReportAsDataSource(request, reportSearchParameter);

                string endDate = reportSearchParameter.EndDate != null ? reportSearchParameter.EndDate.ToString() : string.Empty;
                ReportParameter reportPara_StartDate = new ReportParameter("ReportParameter_StartDate", reportSearchParameter.StartDate.Value.ToString("dd-MM-yyyy"));
                ReportParameter reportPara_EndDate = new ReportParameter("ReportParameter_EndDate", reportSearchParameter.EndDate.Value.ToString("dd-MM-yyyy"));
                ReportParameter reportPara_BankName = new ReportParameter("ReportParameter_BankName", reportSearchParameter.BankName);
                ReportParameter reportPara_BranchName = new ReportParameter("ReportParameter_BranchName", reportSearchParameter.BranchName);
                ReportParameter reportPara_ReceiptHeadName = new ReportParameter("ReportParameter_ReceiptHeadName", reportSearchParameter.ReceiptHeadName);
                ReportParameter reportPara_DepartmentName = new ReportParameter("ReportParameter_DepartmentName", reportSearchParameter.DepartmentName);

                //ReportDataSource datasource = new ReportDataSource("ReceiptDataSet", _objReceiptReportList);
                ReportDataSource datasource = new ReportDataSource("ReceiptDataSet", _receiptData.Data);
                ReportParameter[] reportParameters = new ReportParameter[] { reportPara_StartDate, reportPara_EndDate, reportPara_BankName, reportPara_BranchName, reportPara_ReceiptHeadName, reportPara_DepartmentName };

                return ReportViewer(reportPath, datasource, reportParameters);
            }
            return null;
        }

        private ActionResult GetReceiptSummaryReport(ReportSearchParameter reportSearchParameter)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                string reportPath = rdlcFolderPath + RDLCReportName.ReceiptSummaryReport;
                object[] parameters = { reportSearchParameter.StartDate, reportSearchParameter.EndDate, reportSearchParameter.ReceiptHeadId, reportSearchParameter.BankID, reportSearchParameter.BranchID, reportSearchParameter.ReportTypeId, reportSearchParameter.DepartmentId };
                //var _objReceiptReportList = _fmsReportService.CallUSPGetReceipt(parameters);
                DataSourceRequest _request = new DataSourceRequest();
                DataSourceResult _receiptData = _fmsReportService.GetUSPReceiptSummaryReportAsDataSource(_request,reportSearchParameter);

                string endDate = reportSearchParameter.EndDate != null ? reportSearchParameter.EndDate.ToString() : string.Empty;
                ReportParameter reportPara_StartDate = new ReportParameter("ReportParameter_StartDate", reportSearchParameter.StartDate.Value.ToString("dd-MM-yyyy"));
                ReportParameter reportPara_EndDate = new ReportParameter("ReportParameter_EndDate", reportSearchParameter.EndDate.Value.ToString("dd-MM-yyyy"));
                ReportParameter reportPara_BankName = new ReportParameter("ReportParameter_BankName", reportSearchParameter.BankName);
                ReportParameter reportPara_BranchName = new ReportParameter("ReportParameter_BranchName", reportSearchParameter.BranchName);
                ReportParameter reportPara_ReceiptHeadName = new ReportParameter("ReportParameter_ReceiptHeadName", reportSearchParameter.ReceiptHeadName);
                ReportParameter reportPara_DepartmentName = new ReportParameter("ReportParameter_DepartmentName", reportSearchParameter.DepartmentName);

                //ReportDataSource datasource = new ReportDataSource("ReceiptSummaryDataSet", _objReceiptReportList);
                ReportDataSource datasource = new ReportDataSource("ReceiptSummaryDataSet", _receiptData.Data);
                ReportParameter[] reportParameters = new ReportParameter[] { reportPara_StartDate, reportPara_EndDate, reportPara_BankName, reportPara_BranchName, reportPara_ReceiptHeadName, reportPara_DepartmentName };

                return ReportViewer(reportPath, datasource, reportParameters);
            }
            return null;
        }

        private ActionResult GetAllReceiptReport(ReportSearchParameter reportSearchParameter)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                string reportPath = rdlcFolderPath + RDLCReportName.AllReceiptReport;
                object[] parameters = { reportSearchParameter.LedgerDate, reportSearchParameter.EndDate, reportSearchParameter.ReceiptHeadId, reportSearchParameter.BankID, reportSearchParameter.BranchID, reportSearchParameter.ReportTypeId, reportSearchParameter.DepartmentId };
                //var _objReceiptReportList = _fmsReportService.CallUSPGetReceipt(parameters);
                DataSourceRequest _request = new DataSourceRequest();
                //reportSearchParameter.StartDate = reportSearchParameter.LedgerDate;
                DataSourceResult _receiptData = _fmsReportService.USPReceiptDetailReportAsDataSource(_request, reportSearchParameter);

                string endDate = reportSearchParameter.EndDate != null ? reportSearchParameter.EndDate.ToString() : string.Empty;
                ReportParameter reportPara_StartDate = new ReportParameter("ReportParameter_StartDate", reportSearchParameter.StartDate.Value.ToString("dd-MM-yyyy"));
                ReportParameter reportPara_EndDate = new ReportParameter("ReportParameter_EndDate", reportSearchParameter.EndDate.Value.ToString("dd-MM-yyyy"));
                ReportParameter reportPara_BankName = new ReportParameter("ReportParameter_BankName", reportSearchParameter.BankName);
                ReportParameter reportPara_BranchName = new ReportParameter("ReportParameter_BranchName", reportSearchParameter.BranchName);
                ReportParameter reportPara_ReceiptHeadName = new ReportParameter("ReportParameter_ReceiptHeadName", reportSearchParameter.ReceiptHeadName);
                ReportParameter reportPara_DepartmentName = new ReportParameter("ReportParameter_DepartmentName", reportSearchParameter.DepartmentName);

                //ReportDataSource datasource = new ReportDataSource("AllReceiptDataSet", _objReceiptReportList);
                ReportDataSource datasource = new ReportDataSource("AllReceiptDataSet", _receiptData.Data);
                ReportParameter[] reportParameters = new ReportParameter[] { reportPara_StartDate, reportPara_EndDate, reportPara_BankName, reportPara_BranchName, reportPara_ReceiptHeadName, reportPara_DepartmentName };

                return ReportViewer(reportPath, datasource, reportParameters);
            }
            return null;
        }

        #endregion

        #region Property Ledger Report
        public ActionResult PropertyLedger()
        {
            return View();
        }
        public ActionResult PropertyLedgerReport()
        {
            var _reportSearchParameter = new ReportSearchParameter
            {
                EndDate = DateTime.Now,
                LedgerDate = DateTime.Now.AddDays(-15)
            };
            return View(_reportSearchParameter);
        }

        public ActionResult PropertyLedgerReportSearch(ReportSearchParameter reportSearchParameter)
        {
            if (ModelState.IsValid)
            {
                //ViewBag.PageName = ReportName.PropertyLedgerReport; // Page Url
                //ViewBag.PageUrl = ReportName.PropertyLedgerReport.Replace(" ", "");// Page Url
                ViewBag.PageName = "Property Ledger"; // Page Url
                ViewBag.PageUrl = "PropertyLedger";// Page Url

                if (reportSearchParameter.ReportTypeId == FMSConstant.REPORT_TYPE_NORMAL)
                {
                    if (reportSearchParameter.LedgerTypeId == 2)
                    {
                        return GetGeneralPropertyLedgerReport(reportSearchParameter);
                    }
                    else
                    {
                        return GetPropertyLedgerHeadReport(reportSearchParameter);
                    }
                }
                else
                {
                    return GetPropertyLedgerChallanBankReport(reportSearchParameter);
                }
            }
            else
                return View("PropertyLedgerReport", reportSearchParameter);
        }

        private ActionResult GetGeneralPropertyLedgerReport(ReportSearchParameter reportSearchParameter)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                string reportPath = rdlcFolderPath + "GeneralPropertyLedgerReport.rdlc";

                string _RegistrationId = string.Empty;
                string _AllotteeName = string.Empty;
                string _PropertyType = string.Empty;
                string _PropertyNo = string.Empty;
                
                DataSourceRequest request = new DataSourceRequest();
                DataSourceResult result = _fmsReportService.USPPropertyLedgerDetailsAsDataSource(request, reportSearchParameter);

                VUGeneralPropertySummaryVM _Property = _fmsReportService.VUGeneralPropertyAllotmentSummary(reportSearchParameter);
                if (_Property != null)
                {
                    string _SECTOR = string.IsNullOrEmpty(_Property.Sector) ? "NA" : _Property.Sector;
                    string _BLOCK = string.IsNullOrEmpty(_Property.Block) ? "NA" : _Property.Block;
                    string _PLOTNO = string.IsNullOrEmpty(_Property.PlotNo) ? "NA" : _Property.PlotNo;
                    string _VZONE = string.IsNullOrEmpty(_Property.VendingZone) ? "NA" : _Property.VendingZone;
                    _RegistrationId = _Property.RegistrationId.ToString();
                    //_PropertyNo = _Property.Sector + "/" + _Property.Block + "-" + _Property.PlotNo;
                    _AllotteeName = _Property.PartyName;
                    _PropertyType = _Property.PropertyType;
                    if (_Property.PropertyTypeId == 39)
                    {
                        _PropertyNo = _SECTOR + "/" + _BLOCK + "; " + _VZONE.ToUpperInvariant() + "; [CONTROL NO: " + _Property.ControlNo + "]";
                    }
                    else
                    {
                        _PropertyNo = _SECTOR + "/" + _BLOCK + "-" + _PLOTNO;
                    }
                }
                else
                {
                    var data = (List<USP_GeneralPropertyLedgerVM>)result.Data;
                    var d1 = data.OrderByDescending(o => o.DepositDate).FirstOrDefault();
                    if (d1 != null)
                    {
                        _RegistrationId = d1.RegistrationId.ToString();
                        _PropertyNo = d1.PropertyNo;
                        _AllotteeName = d1.Applicant;
                        _PropertyType = "";
                    }
                }

                ReportParameter _ReportParameter_RegistrationId = new ReportParameter("ReportParameter_RegistrationId", _RegistrationId);
                ReportParameter _ReportParameter_PropertyNo = new ReportParameter("ReportParameter_PropertyLocation", _PropertyNo);
                ReportParameter _ReportParameter_Allottee = new ReportParameter("ReportParameter_Allottee", _AllotteeName);
                ReportParameter _ReportParameter_PropertyType = new ReportParameter("ReportParameter_PropertyType", _PropertyType);

                ReportDataSource datasource = new ReportDataSource("GeneralPropertyDataSet", result.Data);
                
                ReportParameter[] reportParameters = new ReportParameter[] { _ReportParameter_RegistrationId, _ReportParameter_PropertyNo, _ReportParameter_Allottee, _ReportParameter_PropertyType };
                return ReportViewer(reportPath, datasource, reportParameters);
            }
            return null;
        }

        private ActionResult GetPropertyLedgerHeadReport(ReportSearchParameter reportSearchParameter)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                //string reportPath = rdlcFolderPath + RDLCReportName.PropertyLedgerHeadWiseReport;
                string reportPath = rdlcFolderPath + "PropertyLedgerReport.rdlc";

                string _RegistrationId = string.Empty;
                string _AllotteeName = string.Empty;
                string _PropertyNo = string.Empty;
                string _Department = string.Empty;

                //object[] parameters = { rid, sector, block, plotNo, allotteeName, gstno, reportSearchParameter.ReportTypeId, reportSearchParameter.VoucherDate == null ? 0 : reportSearchParameter.VoucherDate.Value.Month, reportSearchParameter.VoucherDate == null ? 0 : reportSearchParameter.VoucherDate.Value.Year };
                //var _objPropertyLedgerReportList = _fmsReportService.CallUSPGetPropertyLedger(parameters);

                DataSourceRequest request = new DataSourceRequest();
                DataSourceResult result = _fmsReportService.USPPropertyLedgerDetailsAsDataSource(request, reportSearchParameter);

                VUPropertyAllotmentSummaryVM _Property = _fmsReportService.VUPropertyAllotmentSummary(reportSearchParameter);
                if(_Property != null)
                {
                    _RegistrationId = _Property.RegistrationId.ToString();
                    _PropertyNo = _Property.PropertyNo;
                    _AllotteeName = _Property.AllotteeName;
                    _Department = _Property.Department;
                }
                else
                {
                    var data = (List<USP_PropertyLedgerDetailVM>)result.Data;
                    var d1 = data.OrderByDescending(o => o.DepositDate).FirstOrDefault();
                    if(d1 != null)
                    {
                        _RegistrationId = d1.RID.ToString();
                        _PropertyNo = d1.PropertyNo;
                        _AllotteeName = d1.Allottee;
                        _Department = d1.Department;
                    }
                }

                ReportParameter _ReportParameter_RegistrationId = new ReportParameter("ReportParameter_RegistrationId", _RegistrationId);
                ReportParameter _ReportParameter_PropertyNo = new ReportParameter("ReportParameter_PropertyNo", _PropertyNo);
                ReportParameter _ReportParameter_Allottee = new ReportParameter("ReportParameter_Allottee", _AllotteeName);
                ReportParameter _ReportParameter_Department = new ReportParameter("ReportParameter_Department", _Department);

                ReportDataSource datasource = new ReportDataSource("USPPropertyLedgerDetailDataSet", result.Data);

                ReportParameter[] reportParameters = new ReportParameter[] { _ReportParameter_RegistrationId, _ReportParameter_PropertyNo, _ReportParameter_Allottee, _ReportParameter_Department };
                return ReportViewer(reportPath, datasource, reportParameters);
            }
            return null;
        }

        private ActionResult GetPropertyLedgerChallanBankReport(ReportSearchParameter reportSearchParameter)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                string reportPath = rdlcFolderPath + RDLCReportName.PropertyLedgerChallanBankWiseReport;
                string _RegistrationId = string.Empty;
                string _AllotteeName = string.Empty;
                string _PropertyNo = string.Empty;

                //object[] parameters = { reportSearchParameter.Regid, reportSearchParameter.Sector, reportSearchParameter.Block, reportSearchParameter.PlotNo, reportSearchParameter.AllotteeName, reportSearchParameter.GSTNo, reportSearchParameter.ReportTypeId, reportSearchParameter.VoucherDate == null ? 0 : reportSearchParameter.VoucherDate.Value.Month, reportSearchParameter.VoucherDate == null ? 0 : reportSearchParameter.VoucherDate.Value.Year };
                //var _objPropertyLedgerReportList = _fmsReportService.CallUSPGetPropertyLedger(parameters);
                //ReportDataSource datasource = new ReportDataSource("PropertyLedgerChallanBankDataSet", _objPropertyLedgerReportList);

                DataSourceRequest request = new DataSourceRequest();
                DataSourceResult result = _fmsReportService.USPPropertyLedgerDetailsAsDataSource(request, reportSearchParameter);
                ReportDataSource datasource = new ReportDataSource("PropertyLedgerChallanBankDataSet", result.Data);

                VUPropertyAllotmentSummaryVM _Property = _fmsReportService.VUPropertyAllotmentSummary(reportSearchParameter);
                if (_Property != null)
                {
                    _RegistrationId = _Property.RegistrationId.ToString();
                    _PropertyNo = _Property.PropertyNo;
                    _AllotteeName = _Property.AllotteeName;
                }
                else
                {
                    var data = (List<USP_PropertyLedgerDetailVM>)result.Data;
                    var d1 = data.OrderByDescending(o => o.DepositDate).FirstOrDefault();
                    if (d1 != null)
                    {
                        _RegistrationId = d1.RID.ToString();
                        _PropertyNo = d1.PropertyNo;
                        _AllotteeName = d1.Allottee;
                    }
                }

                ReportParameter _ReportParameter_RegistrationId = new ReportParameter("ReportParameter_RegistrationId", _RegistrationId);
                ReportParameter _ReportParameter_PropertyNo = new ReportParameter("ReportParameter_PropertyNo", _PropertyNo);
                ReportParameter _ReportParameter_Allottee = new ReportParameter("ReportParameter_Allottee", _AllotteeName);

                ReportParameter[] reportParameters = new ReportParameter[] { _ReportParameter_RegistrationId, _ReportParameter_PropertyNo, _ReportParameter_Allottee };
                return ReportViewer(reportPath, datasource, reportParameters);
            }
            return null;
        }

        #endregion        

        #region Payment Report

        public ActionResult PaymentReport()
        {
            var _reportSearchParameter = new ReportSearchParameter
            {
                EndDate = DateTime.Now,
                LedgerDate = DateTime.Now.AddDays(-15)
            };
            return View(_reportSearchParameter);
        }

        public ActionResult PaymentReportSearch(ReportSearchParameter reportSearchParameter)
        {
            if (ModelState.IsValid)
            {
                ViewBag.PageName = ReportName.PaymentReport; // Page Url
                ViewBag.PageUrl = ReportName.PaymentReport.Replace(" ", "");// Page Url

                if (reportSearchParameter.ReportTypeId == 1 || reportSearchParameter.ReportTypeId == 5) // checklist & deduction
                {
                    return GetAllPaymentReport(reportSearchParameter);
                }
                else if (reportSearchParameter.ReportTypeId == 2 || reportSearchParameter.ReportTypeId == 3 || reportSearchParameter.ReportTypeId == 4) //cheque & rtgs
                {
                    return GetAllChequeRTGSPayment(reportSearchParameter);
                }
                else
                {
                    //return PIRReportReport(reportSearchParameter);
                    return View("PaymentReport", reportSearchParameter);
                }
            }
            else
                return View("PaymentReport", reportSearchParameter);
        }

        private ActionResult GetAllPaymentReport(ReportSearchParameter reportSearchParameter)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                string _ReportFilePath = string.Empty;
                DataSourceRequest request = new DataSourceRequest();
                ReportDataSource _ReportDatasource = new ReportDataSource();
                ReportParameter reportPara_StartDate = new ReportParameter("ReportParameter_StartDate", reportSearchParameter.LedgerDate.Value.ToString("dd-MM-yyyy"));
                ReportParameter reportPara_EndDate = new ReportParameter("ReportParameter_EndDate", reportSearchParameter.EndDate.Value.ToString("dd-MM-yyyy"));
                ReportParameter[] reportParameters = new ReportParameter[] { reportPara_StartDate, reportPara_EndDate };

                if (reportSearchParameter.ReportTypeId == 1)
                {
                    //object[] parameters = { reportSearchParameter.LedgerDate, reportSearchParameter.EndDate, reportSearchParameter.ReceiptHeadId, reportSearchParameter.BankID, reportSearchParameter.ReportTypeId };
                    //var _objReceiptReportList = _fmsReportService.CallUSPGetAllPayment(parameters);
                    //ReportDataSource datasource = new ReportDataSource("AllPaymentDataSet", _objReceiptReportList);

                    _ReportFilePath = rdlcFolderPath + RDLCReportName.AllPaymentReport;
                    var model = new TaxReportVM { DivisionId = reportSearchParameter.DivisionId, StartDate = reportSearchParameter.LedgerDate, EndDate = reportSearchParameter.EndDate };
                    var _ReportList = _fmsReportService.GetUSPPaymentChecklistReportAsDataSource(request, model);
                    var _objReceiptReportList = (List<TaxReportVM>)_ReportList.Data;
                    _ReportDatasource = new ReportDataSource("USPPaymentChecklistReportDataSet", _objReceiptReportList);
                }
                else if(reportSearchParameter.ReportTypeId == 5)
                {
                    DataSourceResult _DeductionReport = _fmsReportService.GetUSPPaymentDeductionReportAsDataSource(request, reportSearchParameter);
                    var _DeductionReportList = (List<USPPaymentDeductionReportVM>)_DeductionReport.Data;
                    _ReportFilePath = rdlcFolderPath + "PaymentDeductionReport.rdlc";
                    _ReportDatasource = new ReportDataSource("USPPaymentDeductionReportDataSet", _DeductionReportList);
                }
                return ReportViewer(_ReportFilePath, _ReportDatasource, reportParameters);
            }
            return null;
        }

        private ActionResult GetAllChequeRTGSPayment(ReportSearchParameter reportSearchParameter)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                string _ReportFilePath = string.Empty;
                ReportDataSource _ReportDatasource = new ReportDataSource();
                
                string endDate = reportSearchParameter.EndDate != null ? reportSearchParameter.EndDate.Value.ToString("dd-MM-yyyy") : string.Empty;
                ReportParameter reportPara_StartDate = new ReportParameter("ReportParameter_StartDate", reportSearchParameter.LedgerDate.Value.ToString("dd-MM-yyyy"));
                ReportParameter reportPara_EndDate = new ReportParameter("ReportParameter_EndDate", reportSearchParameter.EndDate.Value.ToString("dd-MM-yyyy"));
                ReportParameter[] reportParameters = new ReportParameter[] { reportPara_StartDate, reportPara_EndDate };

                DataSourceRequest request = new DataSourceRequest();
                DataSourceResult _chequeReport = _fmsReportService.GetUSPCentralAccountPaymentReportAsDataSource(request, reportSearchParameter);
                var _CheqeuReportList = (List<USPCentralAccountPaymentReportVM>)_chequeReport.Data;

                if (reportSearchParameter.ReportTypeId == 2)
                {
                    _ReportFilePath = rdlcFolderPath + "ChequePaymentReport.rdlc";
                    _ReportDatasource = new ReportDataSource("USPChequeAndRTGSPaymentReportDataSet", _CheqeuReportList.Where(x=>x.PaymentModeId==29));                   
                }
                else if (reportSearchParameter.ReportTypeId == 3)
                {
                    _ReportFilePath = rdlcFolderPath + "RTGSPaymentReport.rdlc";
                    _ReportDatasource = new ReportDataSource("RTGSPaymentReportDataSet", _CheqeuReportList.Where(x => x.PaymentModeId == 31));
                }
                else
                {
                    _ReportFilePath = rdlcFolderPath + RDLCReportName.ChequeAndRTGSPaymentReport;
                    _ReportDatasource = new ReportDataSource("USPChequeAndRTGSPaymentReportDataSet", _CheqeuReportList);
                }
                return ReportViewer(_ReportFilePath, _ReportDatasource, reportParameters);
            }
            return null;
        }

        #endregion

        #region GST Report

        public ActionResult GSTReport()
        {
            var _reportSearchParameter = new ReportSearchParameter
            {
                EndDate = DateTime.Now,
                LedgerDate = DateTime.Now.AddDays(-15)
            };
            return View(_reportSearchParameter);
        }

        public ActionResult GSTReportSearch(ReportSearchParameter reportSearchParameter)
        {
            if (ModelState.IsValid)
            {
                ViewBag.PageName = ReportName.GSTReport; // Page Url         
                ViewBag.PageUrl = ReportName.GSTReport.Replace(" ", "");// Page Url

                if (reportSearchParameter.ReportDataTypeId == FMSConstant.REPORT_TYPE_NORMAL)
                {
                    return GSTPayableReport(reportSearchParameter);
                }
                else
                {
                    return GSTHeadReport(reportSearchParameter);
                }
            }
            else
                return View("GSTReport", reportSearchParameter);
        }

        private ActionResult GSTHeadReport(ReportSearchParameter rsp)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                //string reportPath = rdlcFolderPath + RDLCReportName.GSTHeadWiseReport;
                string reportPath = rdlcFolderPath + "GSTReceiptReport.rdlc";

                object[] parameters = { rsp.LedgerDate, rsp.EndDate };
                ReportParameter reportPara_StartDate = new ReportParameter("ReportParameter_StartDate", rsp.LedgerDate.Value.ToString("dd-MM-yyyy"));
                ReportParameter reportPara_EndDate = new ReportParameter("ReportParameter_EndDate", rsp.EndDate.Value.ToString("dd-MM-yyyy"));

                //var _objPropertyLedgerReportList = _fmsReportService.CallUSPGetGSTReport(parameters);
                List<USP_GSTChallanReceiptVM> _ReportList = _fmsReportService.USPGSTChallanReceiptReport(rsp);
                //USPGSTChallanReceiptReport

                //ReportDataSource datasource = new ReportDataSource("GSTHeadDataSet", _ReportList);
                ReportDataSource datasource = new ReportDataSource("GSTReceiptReportDataSet", _ReportList);
                ReportParameter[] reportParameters = new ReportParameter[] { reportPara_StartDate, reportPara_EndDate };
                return ReportViewer(reportPath, datasource, reportParameters);
            }
            return null;
        }

        private ActionResult GSTPayableReport(ReportSearchParameter rsp)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                string reportPath = rdlcFolderPath + RDLCReportName.GSTPayableReport;

                object[] parameters = { rsp.FinancialYearId, rsp.PartyId, rsp.LedgerDate, rsp.EndDate };

                ReportParameter reportPara_PartyName = new ReportParameter("ReportParameter_PartyName", rsp.PartyName);
                ReportParameter reportPara_FinancialYearCode = new ReportParameter("ReportParameter_FinancialYearCode", rsp.FinancialYearCode);
                ReportParameter reportPara_StartDate = new ReportParameter("ReportParameter_StartDate", rsp.LedgerDate.Value.ToString("dd-MM-yyyy"));
                ReportParameter reportPara_EndDate = new ReportParameter("ReportParameter_EndDate", rsp.EndDate.Value.ToString("dd-MM-yyyy"));

                //var _objPropertyLedgerReportList = _fmsReportService.CallUSPGetGSTPayable(parameters);
                List<USP_GSTPaymentReportVM> _ReportList = _fmsReportService.USPGSTPaymentReport(rsp);

                ReportDataSource datasource = new ReportDataSource("GSTPaymentReportDataSet", _ReportList);
                ReportParameter[] reportParameters = new ReportParameter[] { reportPara_StartDate, reportPara_EndDate };
                return ReportViewer(reportPath, datasource, reportParameters);
            }
            return null;
        }
        #endregion

        #region  Party Ledger Report

        public ActionResult PartyLedgerReport()
        {
            var _reportSearchParameter = new ReportSearchParameter
            {
                EndDate = DateTime.Now,
                LedgerDate = DateTime.Now.AddDays(-15)
            };
            return View(_reportSearchParameter);
        }

        public ActionResult PartyLedgerReportSearch(ReportSearchParameter reportSearchParameter)
        {
            ViewBag.PageName = ReportName.PartyLedgerReport; // Page Url      
            ViewBag.PageUrl = ReportName.PartyLedgerReport.Replace(" ", "");// Page Url

            if (reportSearchParameter.ReportDataTypeId == 1)
            {
                if (reportSearchParameter.ReportTypeId == FMSConstant.REPORT_TYPE_GROUP) // group by 'Code'
                {
                    return GetCustomerLedgerHeadSummaryReport(reportSearchParameter);
                }
                else { return GetCustomerLedgerHeadReport(reportSearchParameter); }
            }
            else
            {
                //if (reportSearchParameter.ReportTypeId == (int)ReportFilterType.Group) // summary - vendor
                //{
                //    return GetVendorLedgerHeadSummaryReport(reportSearchParameter);
                //}
                //else {
                //    return GetVendorLedgerHeadReport(reportSearchParameter); // detail - vendor
                //}

                return GetPartyPaymentLedgerReport(reportSearchParameter);
            }
        }

        #region Customer Ledger

        private ActionResult GetCustomerLedgerHeadReport(ReportSearchParameter reportSearchParameter)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                string reportPath = rdlcFolderPath + RDLCReportName.PartyLedgerReport;

                object[] parameters = { reportSearchParameter.AllotteePartyId, reportSearchParameter.LedgerDate, reportSearchParameter.EndDate };
                ReportParameter reportPara_StartDate = new ReportParameter("ReportParameter_StartDate", reportSearchParameter.LedgerDate.ToString());
                ReportParameter reportPara_EndDate = new ReportParameter("ReportParameter_EndDate", reportSearchParameter.EndDate.ToString());
                ReportParameter reportPara_PartyName = new ReportParameter("ReportParameter_PartyName", reportSearchParameter.PartyName);
                var _objPropertyLedgerReportList = _fmsReportService.CallUSPGetCustomerLedger(parameters);

                ReportDataSource datasource = new ReportDataSource("CustomerLedgerHeadDataSet", _objPropertyLedgerReportList);
                ReportParameter[] reportParameters = new ReportParameter[] { reportPara_StartDate, reportPara_EndDate, reportPara_PartyName };
                return ReportViewer(reportPath, datasource, reportParameters);
            }
            return null;
        }

        private ActionResult GetCustomerLedgerHeadSummaryReport(ReportSearchParameter reportSearchParameter)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                string reportPath = rdlcFolderPath + RDLCReportName.PartyLedgerSummaryReport;

                object[] parameters = { reportSearchParameter.AllotteePartyId, reportSearchParameter.LedgerDate, reportSearchParameter.EndDate };
                ReportParameter reportPara_StartDate = new ReportParameter("ReportParameter_StartDate", reportSearchParameter.LedgerDate.ToString());
                ReportParameter reportPara_EndDate = new ReportParameter("ReportParameter_EndDate", reportSearchParameter.EndDate.ToString());
                ReportParameter reportPara_PartyName = new ReportParameter("ReportParameter_PartyName", reportSearchParameter.PartyName);

                var _objPropertyLedgerReportList = _fmsReportService.CallUSPGetCustomerLedger(parameters);

                ReportDataSource datasource = new ReportDataSource("CustomerLedgerHeadSummaryDataSet", _objPropertyLedgerReportList);
                ReportParameter[] reportParameters = new ReportParameter[] { reportPara_StartDate, reportPara_EndDate, reportPara_PartyName };
                return ReportViewer(reportPath, datasource, reportParameters);
            }
            return null;
        }

        #endregion

        #region Vendor Ledger

        private ActionResult GetPartyPaymentLedgerReport(ReportSearchParameter _Parameter)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                //object[] parameters = { _Parameter.VendorPartyId, _Parameter.LedgerDate, _Parameter.EndDate };
                ReportParameter RP_StartDate = new ReportParameter("ReportParameter_StartDate", _Parameter.LedgerDate.Value.ToString("dd-MM-yyyy"));
                ReportParameter RP_EndDate = new ReportParameter("ReportParameter_EndDate", _Parameter.EndDate.Value.ToString("dd-MM-yyyy"));
                ReportParameter RP_PartyName = new ReportParameter("ReportParameter_PartyName", _Parameter.PartyName);
                if(_Parameter.ReportTypeId == 1)
                {
                    string reportPath = rdlcFolderPath + RDLCReportName.PartyLedgerReport;
                    List<USPPartyLedgerReportVM> _ReportList = _fmsReportService.USPPartyPaymentLedgerReport(_Parameter);
                    ReportDataSource datasource = new ReportDataSource("PartyLedgerReportDataSet", _ReportList);
                    ReportParameter[] reportParameters = new ReportParameter[] { RP_StartDate, RP_EndDate, RP_PartyName };
                    return ReportViewer(reportPath, datasource, reportParameters);
                }
                else
                {
                    string reportPath2 = rdlcFolderPath + RDLCReportName.PartyLedgerSummaryReport;
                    List<USPPartyLedgerSummaryReportVM> _ReportList = _fmsReportService.USPPartyPaymentLedgerSummaryReport(_Parameter);
                    ReportDataSource datasource = new ReportDataSource("PartyLedgerSummaryReportDataSet", _ReportList);
                    ReportParameter[] reportParameters = new ReportParameter[] { RP_StartDate, RP_EndDate, RP_PartyName };
                    return ReportViewer(reportPath2, datasource, reportParameters);
                } 
            }
            return null;
        }
        private ActionResult GetVendorLedgerHeadReport(ReportSearchParameter reportSearchParameter)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                string reportPath = rdlcFolderPath + RDLCReportName.PartyLedgerReport;

                object[] parameters = { reportSearchParameter.VendorPartyId, reportSearchParameter.LedgerDate, reportSearchParameter.EndDate };
                ReportParameter reportPara_StartDate = new ReportParameter("ReportParameter_StartDate", reportSearchParameter.LedgerDate.ToString());
                ReportParameter reportPara_EndDate = new ReportParameter("ReportParameter_EndDate", reportSearchParameter.EndDate.ToString());
                ReportParameter reportPara_PartyName = new ReportParameter("ReportParameter_PartyName", reportSearchParameter.PartyName);
                var _objPropertyLedgerReportList = _fmsReportService.CallUSPGetVendorLedger(parameters);

                ReportDataSource datasource = new ReportDataSource("CustomerLedgerHeadDataSet", _objPropertyLedgerReportList);
                ReportParameter[] reportParameters = new ReportParameter[] { reportPara_StartDate, reportPara_EndDate, reportPara_PartyName };
                return ReportViewer(reportPath, datasource, reportParameters);
            }
            return null;
        }

        private ActionResult GetVendorLedgerHeadSummaryReport(ReportSearchParameter reportSearchParameter)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                string reportPath = rdlcFolderPath + RDLCReportName.PartyLedgerSummaryReport;

                object[] parameters = { reportSearchParameter.VendorPartyId, reportSearchParameter.LedgerDate, reportSearchParameter.EndDate };
                ReportParameter reportPara_StartDate = new ReportParameter("ReportParameter_StartDate", reportSearchParameter.LedgerDate.ToString());
                ReportParameter reportPara_EndDate = new ReportParameter("ReportParameter_EndDate", reportSearchParameter.EndDate.ToString());
                ReportParameter reportPara_PartyName = new ReportParameter("ReportParameter_PartyName", reportSearchParameter.PartyName);

                var _objPropertyLedgerReportList = _fmsReportService.CallUSPGetVendorLedger(parameters);

                ReportDataSource datasource = new ReportDataSource("CustomerLedgerHeadSummaryDataSet", _objPropertyLedgerReportList);
                ReportParameter[] reportParameters = new ReportParameter[] { reportPara_StartDate, reportPara_EndDate, reportPara_PartyName };
                return ReportViewer(reportPath, datasource, reportParameters);
            }
            return null;
        }


        #endregion

        #endregion        

        #region Payroll Grid Report

        public ActionResult PayrollSearchReport(int? EmployeeId, string EndDate)
        {
            var EndDateVal = Convert.ToDateTime(EndDate); //DateTime.Parse(EndDate); 
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                string reportPath = rdlcFolderPath + RDLCReportName.PayrollReport;
                var _objPayrollReportList = _fmsReportService.GetPayrollGridData((int)EmployeeId, EndDateVal);

                ReportDataSource datasource = new ReportDataSource("PayrollDataSet", _objPayrollReportList);
                ReportParameter[] reportParameters = new ReportParameter[] { };

                return ReportViewer(reportPath, datasource, reportParameters);
            }
            return null;
        }
        #endregion

        #region Ledger Report

        public ActionResult LedgerReport()
        {
            var _reportSearchParameter = new ReportSearchParameter
            {
                EndDate = DateTime.Now,
                LedgerDate = DateTime.Now.AddDays(-15)
            };
            return View(_reportSearchParameter);
        }

        public ActionResult LedgerReportSearch(ReportSearchParameter reportSearchParameter)
        {
            if (ModelState.IsValid)
            {
                ViewBag.PageName = ReportName.LedgerReport; // Page Url     
                ViewBag.PageUrl = ReportName.LedgerReport.Replace(" ", "");// Page Url

                return GetLedgerReport(reportSearchParameter);
            }
            else
                return View("LedgerReport", reportSearchParameter);
        }

        private ActionResult GetLedgerReport(ReportSearchParameter reportSearchParameter)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                string reportPath = rdlcFolderPath + RDLCReportName.LedgerReport;

                object[] parameters = { reportSearchParameter.AccountCategoryId, reportSearchParameter.AccountHeadId, reportSearchParameter.PrimaryAccountId, reportSearchParameter.IntermediateAccountId, reportSearchParameter.LedgerDate, reportSearchParameter.EndDate };
                var _objLedgerReportList = _fmsReportService.USPLedgersReport(parameters);

                string endDate = reportSearchParameter.EndDate != null ? reportSearchParameter.EndDate.ToString() : string.Empty;
                ReportParameter reportPara_StartDate = new ReportParameter("ReportParameter_StartDate", reportSearchParameter.LedgerDate.Value.ToString("dd-MM-yyyy"));
                ReportParameter reportPara_EndDate = new ReportParameter("ReportParameter_EndDate", reportSearchParameter.EndDate.Value.ToString("dd-MM-yyyy"));
                ReportParameter reportPara_AccountCategoryName = new ReportParameter("ReportParameter_AccountCategoryName", reportSearchParameter.AccountCategoryName);
                ReportParameter reportPara_AccountHeadName = new ReportParameter("ReportParameter_AccountHeadName", reportSearchParameter.AccountHeadName);
                ReportParameter reportPara_PrimaryAccountName = new ReportParameter("ReportParameter_PrimaryAccountName", reportSearchParameter.PrimaryAccountName);
                ReportParameter reportPara_IntermediateAccountName = new ReportParameter("ReportParameter_IntermediateAccountName", reportSearchParameter.IntermediateAccountName);

                ReportDataSource datasource = new ReportDataSource("LedgerDataSet", _objLedgerReportList);
                ReportParameter[] reportParameters = new ReportParameter[] { reportPara_StartDate, reportPara_EndDate, reportPara_AccountCategoryName, reportPara_AccountHeadName, reportPara_PrimaryAccountName, reportPara_IntermediateAccountName };

                return ReportViewer(reportPath, datasource, reportParameters);
            }
            return null;
        }


        #endregion

        #region Budget Reports [Department , Account Head & Work Code Wise Budget Reports]

        public ActionResult BudgetReport()
        {
            return View();
        }

        public ActionResult BudgetReportSearch(ReportSearchParameter reportSearchParameter)
        {
            if (ModelState.IsValid)
            {
                ViewBag.PageName = ReportName.BudgetReport; // Page Url
                ViewBag.PageUrl = ReportName.BudgetReport.Replace(" ", "");// Page Url

                if (reportSearchParameter.ReportDataTypeId == FMSConstant.REPORT_TYPE_NORMAL)
                    return GetDepartmentBudgetReport(reportSearchParameter);
                else if (reportSearchParameter.ReportDataTypeId == FMSConstant.REPORT_TYPE_GROUP)
                    return GetBudgetByTypeReport(reportSearchParameter);
                //return GetAccountHeadReport(reportSearchParameter);
                else if (reportSearchParameter.ReportDataTypeId == FMSConstant.REPORT_TYPE_ALL)
                    return GetWorkCodeBudgetReport(reportSearchParameter);
                else
                    return View("BudgetReport", reportSearchParameter);
            }
            else
                return View("BudgetReport", reportSearchParameter);
        }

        #region Account Head Details Report
        private ActionResult GetBudgetByTypeReport(ReportSearchParameter rpm)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                string reportPath = rdlcFolderPath + "BudgetByTypeReport.rdlc";
                rpm.BudgetTypeId = rpm.AccountHeadId;
                rpm.BudgetType = rpm.AccountHeadName;
                object[] parameters = { rpm.AccountHeadId, rpm.FinancialYearId };
                //var _objAccountHeadReportList = _fmsReportService.CallUSPGetAccountHeadDetail(parameters);
                DataSourceRequest _request = new DataSourceRequest();
                DataSourceResult _result = _fmsReportService.GetUSPBudgetSummaryReportAsDataSource(_request,rpm);
                ReportParameter reportPara_FinancialYear = new ReportParameter("ReportParameter_FinancialYear", rpm.FinancialYearCode);
                ReportParameter reportPara_AccountHeadName = new ReportParameter("ReportParameter_BudgetType", rpm.AccountHeadName);

                ReportDataSource datasource = new ReportDataSource("BudgetByTypeReportDataSet", _result.Data);
                ReportParameter[] reportParameters = new ReportParameter[] { reportPara_FinancialYear, reportPara_AccountHeadName };
                return ReportViewer(reportPath, datasource, reportParameters);
            }
            return null;
        }

        private ActionResult GetAccountHeadReport(ReportSearchParameter reportSearchParameter)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                string reportPath = rdlcFolderPath + RDLCReportName.AccountHeadDetailReport;
                object[] parameters = { reportSearchParameter.AccountHeadId, reportSearchParameter.FinancialYearId };
                var _objAccountHeadReportList = _fmsReportService.CallUSPGetAccountHeadDetail(parameters);

                ReportParameter reportPara_FinancialYear = new ReportParameter("ReportParameter_FinancialYear", reportSearchParameter.FinancialYearCode);
                ReportParameter reportPara_AccountHeadName = new ReportParameter("ReportParameter_AccountHeadName", reportSearchParameter.AccountHeadName);

                ReportDataSource datasource = new ReportDataSource("AccountHeadDetailDataSet", _objAccountHeadReportList);
                ReportParameter[] reportParameters = new ReportParameter[] { reportPara_FinancialYear, reportPara_AccountHeadName };
                return ReportViewer(reportPath, datasource, reportParameters);
            }
            return null;
        }

        #endregion

        #region Department Wise Budget Report      

        private ActionResult GetDepartmentBudgetReport(ReportSearchParameter searchModel)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                //string reportPath = rdlcFolderPath + RDLCReportName.DepartmentWiseBudgetReport;

                //object[] parameters = { null, null, searchModel.FinancialYearId };
                //var _objList = _fmsReportService.CallSPDepartmentBudgetReport(parameters);

                //List<USP_BudgetDivisionalReportVM> _result = _fmsReportService.USPBudgetDivisionalReport(searchModel);

                //ReportParameter reportPara_FinancialYear = new ReportParameter("ReportParameter_FinancialYear", searchModel.FinancialYearCode);
                //ReportParameter reportPara_DepartmentName = new ReportParameter("ReportParameter_DepartmentName", searchModel.DepartmentName);

                //ReportDataSource datasource = new ReportDataSource("DepartmentBudgetReportDataSet", _objList);
                //ReportParameter[] reportParameters = new ReportParameter[] { reportPara_FinancialYear, reportPara_DepartmentName };

                //return ReportViewer(reportPath, datasource, reportParameters);

                string reportPath = rdlcFolderPath + "BudgetSummaryReport.rdlc";

                //object[] parameters = { null, null, searchModel.FinancialYearId };
                //var _objList = _fmsReportService.CallSPDepartmentBudgetReport(parameters);

                List<USP_BudgetDivisionalReportVM> _result = _fmsReportService.USPBudgetDivisionalReport(searchModel);

                ReportParameter reportPara_FinancialYear = new ReportParameter("ReportParameter_FinancialYear", searchModel.FinancialYearCode);

                ReportDataSource datasource = new ReportDataSource("BudgetSummaryDataSet", _result);
                ReportParameter[] reportParameters = new ReportParameter[] { reportPara_FinancialYear };

                return ReportViewer(reportPath, datasource, reportParameters);
            }
            return null;
        }
        #endregion

        #region Work Code Budget Report

        private ActionResult GetWorkCodeBudgetReport(ReportSearchParameter reportSearchParameter)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                string reportPath = rdlcFolderPath + RDLCReportName.WorkCodeWiseReport;
                reportSearchParameter.DivisionId = reportSearchParameter.DepartmentId;
                object[] parameters = { null, null, reportSearchParameter.FinancialYearId, reportSearchParameter.DepartmentId };
                ReportParameter reportPara_Department = new ReportParameter("ReportParameter_Department", reportSearchParameter.DepartmentName.ToString());
                ReportParameter reportPara_FinancialYear = new ReportParameter("ReportParameter_FinancialYear", reportSearchParameter.FinancialYearCode.ToString());
                DataSourceRequest _request = new DataSourceRequest();
                DataSourceResult _result = _fmsReportService.GetUSPBudgetSummaryReportAsDataSource(_request, reportSearchParameter);
                //var _objPropertyLedgerReportList = _fmsReportService.CallSPWorkCodeBudgetReport(parameters);

                ReportDataSource datasource = new ReportDataSource("WorkCodeBudgetDataSet", _result.Data);
                ReportParameter[] reportParameters = new ReportParameter[] { reportPara_Department, reportPara_FinancialYear };
                return ReportViewer(reportPath, datasource, reportParameters);
            }
            return null;
        }

        #endregion

        #endregion

        #region TDS Payable Report

        public ActionResult TDSPayableReport()
        {
            var _reportSearchParameter = new ReportSearchParameter
            {
                EndDate = DateTime.Now,
                LedgerDate = DateTime.Now.AddDays(-15)
            };
            return View(_reportSearchParameter);
        }

        public ActionResult TDSPayableReportSearch(ReportSearchParameter reportSearchParameter)
        {
            if (ModelState.IsValid)
            {
                ViewBag.PageName = ReportName.TDSPayableReport; // Page Url            
                ViewBag.PageUrl = ReportName.TDSPayableReport.Replace(" ", "");// Page Url
                if(reportSearchParameter.ReportTypeId == 1)
                {
                    reportSearchParameter.SectionId = reportSearchParameter.ReportTypeId;
                    return GetTDSPayableReportReport(reportSearchParameter);
                }
                else if (reportSearchParameter.ReportTypeId == 2)
                {
                    reportSearchParameter.SectionId = reportSearchParameter.ReportTypeId;
                    return GetTaxSummaryRdlcReport(reportSearchParameter);
                }
                else if (reportSearchParameter.ReportTypeId == 3)
                {
                    return GetTaxSummaryRdlcReport(reportSearchParameter);
                }
                else
                {
                    return GetTaxSummaryRdlcReport(reportSearchParameter);
                }
            }
            else
                return View("TDSPayableReport", reportSearchParameter);
        }

        private ActionResult GetTDSPayableReportReport(ReportSearchParameter rsp)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                string reportPath = rdlcFolderPath + RDLCReportName.TDSPayableReport;
                int LedgerId = !string.IsNullOrEmpty(tdsLedgerId) ? Convert.ToInt32(tdsLedgerId) : 0;

                object[] parameters = { LedgerId, rsp.SectionId, rsp.LedgerDate, rsp.EndDate, rsp.FinancialYearId };
                //var _objTDSPayableReportList = _fmsReportService.USPTDSPayableReport(parameters);
                List<USP_TDSPayableReportVM> _TDSPayableList = _fmsReportService.USPTDSPayableReport(rsp);

                ReportParameter reportPara_FinancialYear = new ReportParameter("ReportParameter_FinancialYear", rsp.FinancialYearCode.ToString());
                ReportParameter reportPara_Section = new ReportParameter("ReportParameter_Section", rsp.SectionName.ToString());
                ReportParameter reportPara_StartDate = new ReportParameter("ReportParameter_StartDate", rsp.LedgerDate.Value.ToString("dd-MM-yyyy"));
                ReportParameter reportPara_EndDate = new ReportParameter("ReportParameter_EndDate", rsp.EndDate.Value.ToString("dd-MM-yyyy"));

                ReportDataSource datasource = new ReportDataSource("TDSPayableReportDataSet", _TDSPayableList);
                ReportParameter[] reportParameters = new ReportParameter[] { reportPara_StartDate, reportPara_EndDate, reportPara_FinancialYear, reportPara_Section };

                return ReportViewer(reportPath, datasource, reportParameters);
            }
            return null;
        }

        private ActionResult GetTaxSummaryRdlcReport(ReportSearchParameter reportSearchParameter)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                string reportPath = string.Empty;
                object[] parameters = { reportSearchParameter.LedgerDate, reportSearchParameter.EndDate, reportSearchParameter.FinancialYearCode };
                //List<USPTaxSummaryVM> _taxSummaryList = _fmsReportService.GetUSPTaxSummaryRdlcReport(parameters);
                List<USP_TDS_SummaryReportVM> _taxSummaryList = _fmsReportService.GetUSP_TDS_SummaryRdlcReport(parameters);
                if (reportSearchParameter.ReportTypeId == 2)
                {
                    reportPath = rdlcFolderPath + "TDSReport.rdlc";
                    var _sb = _taxSummaryList.Where(x => x.DivisionId == 1061).FirstOrDefault();
                    var _land = _taxSummaryList.Where(x => x.DivisionId == 1062).FirstOrDefault();
                    var _cash = _taxSummaryList.Where(x => x.DivisionId == 1068).FirstOrDefault();
                    _taxSummaryList.Remove(_sb);
                    _taxSummaryList.Remove(_land);
                    _taxSummaryList.Remove(_cash);
                }
                else
                {
                    reportPath = rdlcFolderPath + "TaxSummaryReport.rdlc";
                }

                ReportParameter RP_StartDate = new ReportParameter("ReportParameter_StartDate", reportSearchParameter.LedgerDate.Value.ToString("dd-MM-yyyy"));
                ReportParameter RP_EndDate = new ReportParameter("ReportParameter_EndDate", reportSearchParameter.EndDate.Value.ToString("dd-MM-yyyy"));
                ReportParameter[] reportParameters = new ReportParameter[] { RP_StartDate, RP_EndDate };

                if (reportSearchParameter.ReportTypeId == 2)
                {
                    ReportDataSource datasource = new ReportDataSource("TDSReportDataSet", _taxSummaryList);
                    return ReportViewer(reportPath, datasource, reportParameters);
                }
                else
                {
                    ReportDataSource datasource = new ReportDataSource("TaxSummaryDataSet", _taxSummaryList);
                    return ReportViewer(reportPath, datasource, reportParameters);
                }
                

                //ReportParameter[] reportParameters = new ReportParameter[] { reportPara_StartDate, reportPara_EndDate, reportPara_FinancialYear, reportPara_Section };
                //return ReportViewer(reportPath, datasource, reportParameters);
                //return ReportViewer(reportPath, datasource, null);
            }
            return null;
        }

        #endregion

        #region Work Code Budget Transfer/History Report

        public ActionResult WorkCodeBudgetTransferReport()
        {
            var _reportSearchParameter = new ReportSearchParameter
            {
                EndDate = DateTime.Now,
                LedgerDate = DateTime.Now.AddDays(-15)
            };
            return View(_reportSearchParameter);
        }

        public ActionResult WorkCodeBudgetTransferReportSearch(ReportSearchParameter reportSearchParameter)
        {
            if (ModelState.IsValid)
            {
                ViewBag.PageName = ReportName.WorkCodeBudgetTransferReport; // Page Url            
                ViewBag.PageUrl = ReportName.WorkCodeBudgetTransferReport.Replace(" ", "");// Page Url

                return GetWorkCodeBudgetTransferReport(reportSearchParameter);
            }
            else
                return View("WorkCodeBudgetTrasferReport", reportSearchParameter);
        }

        private ActionResult GetWorkCodeBudgetTransferReport(ReportSearchParameter reportSearchParameter)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                string reportPath = rdlcFolderPath + RDLCReportName.WorkCodeBudgetTransferReport;

                object[] parameters = { reportSearchParameter.FinancialYearId, reportSearchParameter.DepartmentId, reportSearchParameter.AccountHeadId, reportSearchParameter.WorkCircleId, reportSearchParameter.WorkCodeId, reportSearchParameter.LedgerDate, reportSearchParameter.EndDate };
                var _objWorkCodeBudgetTransferList = _fmsReportService.USPGetWorkCodeBudgetTransferReport(parameters);

                ReportDataSource datasource = new ReportDataSource("WorkCodeBudgetTransferDataSet", _objWorkCodeBudgetTransferList);
                ReportParameter[] reportParameters = new ReportParameter[]
                {
                    new ReportParameter("ReportParameter_FinancialYearCode", reportSearchParameter.FinancialYearCode),
                    new ReportParameter("ReportParameter_DepartmentName", reportSearchParameter.DepartmentName),
                    new ReportParameter("ReportParameter_AccountHeadName", reportSearchParameter.AccountHeadName),
                    new ReportParameter("ReportParameter_WorkCircleName", reportSearchParameter.WorkCircleName),
                    new ReportParameter("ReportParameter_WorkCodeName", reportSearchParameter.WorkCodeName),
                    new ReportParameter("ReportParameter_StartDate", reportSearchParameter.LedgerDate.Value.ToString("dd-MM-yyyy")),
                    new ReportParameter("ReportParameter_EndDate", reportSearchParameter.EndDate.Value.ToString("dd-MM-yyyy"))
                };

                return ReportViewer(reportPath, datasource, reportParameters);
            }
            return null;
        }

        #endregion

        #region Balance Sheet Report

        public ActionResult BalanceSheetReport()
        {
            var _reportSearchParameter = new ReportSearchParameter
            {
                EndDate = DateTime.Now,
                LedgerDate = DateTime.Now.AddDays(-15)
            };
            return View(_reportSearchParameter);
        }

        public ActionResult BalanceSheetReportSearch(ReportSearchParameter reportSearchParameter)
        {
            if (ModelState.IsValid)
            {
                ViewBag.PageName = ReportName.BalanceSheetReport; // Page Url            
                ViewBag.PageUrl = ReportName.BalanceSheetReport.Replace(" ", "");// Page Url

                if (reportSearchParameter.ReportTypeId == FMSConstant.REPORT_TYPE_NORMAL)
                {
                    return GetBalanceSheetReport(reportSearchParameter);
                }
                else if (reportSearchParameter.ReportTypeId == FMSConstant.REPORT_TYPE_ALL)
                {

                    return GetProfitLossReport(reportSearchParameter);
                }
                else
                {
                    return GetBalanceSheetScheduleReport(reportSearchParameter);
                }
            }
            else
                return View("BalanceSheetReport", reportSearchParameter);
        }

        private ActionResult GetBalanceSheetReport(ReportSearchParameter reportSearchParameter)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                object[] parameters = { reportSearchParameter.FinancialYearId, reportSearchParameter.LedgerDate, reportSearchParameter.EndDate, reportSearchParameter.AccountCategoryId, reportSearchParameter.AccountHeadId, reportSearchParameter.PrimaryAccountId, reportSearchParameter.IntermediateAccountId };
                var _objBalanceSheetList = _fmsReportService.USPGetBalanceSheetReport(parameters);
                return BalanceReport(reportSearchParameter.ViewType, reportSearchParameter, "BalanceSheetDataSet", _objBalanceSheetList, RDLCReportName.BalanceSheetReport);
            }
            return null;
        }

        private ActionResult GetBalanceSheetScheduleReport(ReportSearchParameter reportSearchParameter)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                object[] parameters = { reportSearchParameter.FinancialYearId, reportSearchParameter.AccountCategoryId, reportSearchParameter.AccountHeadId, reportSearchParameter.PrimaryAccountId, reportSearchParameter.IntermediateAccountId };
                var _objBalanceSheetList = _fmsReportService.USPGetBalanceSheetScheduleReport(parameters);
                return BalanceReport(reportSearchParameter.ViewType, reportSearchParameter, "BalanceSheetDataSet", _objBalanceSheetList, RDLCReportName.BalanceSheetScheduleReport);
            }
            return null;
        }

        private ActionResult GetProfitLossReport(ReportSearchParameter reportSearchParameter)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                object[] parameters = { reportSearchParameter.FinancialYearId, reportSearchParameter.LedgerDate, reportSearchParameter.EndDate, reportSearchParameter.AccountCategoryId, reportSearchParameter.AccountHeadId, reportSearchParameter.PrimaryAccountId, reportSearchParameter.IntermediateAccountId };
                var _objBalanceSheetList = _fmsReportService.USPGetProfitLossReport(parameters);
                return BalanceReport(reportSearchParameter.ViewType, reportSearchParameter, "BalanceSheetDataSet", _objBalanceSheetList, RDLCReportName.BalanceSheetReport);
            }
            return null;
        }

        private ActionResult BalanceReport(int viewType, ReportSearchParameter reportSearchParameter, string DataSetName, List<BalanceSheetReportVM> _objBalanceSheetList, string reportName)
        {
            string reportPath = rdlcFolderPath + reportName;
            ReportDataSource datasource = new ReportDataSource(DataSetName, _objBalanceSheetList);

            if (viewType == 1)
                return ReportViewerPartial(reportPath, datasource);
            else
                return ReportViewer(reportPath, datasource);
        }

        #endregion

        #region RTGS Report

        public ActionResult GetRTGSReport(int? Id)
        {
            ViewBag.PageName = "RTGS PAYMENT";
            //ViewBag.PageUrl = "ManageChequeIssueRTGSDispatch";// Page Url
            decimal? Total = 0;
            object[] parameters = { DateTime.Now, DateTime.Now, 1, 1, Id };
            var _ReportList = _fmsReportService.RTGSReport(parameters);
            var _Report = _ReportList.FirstOrDefault();
            var _amountInWord = Utility.ConvertNumberIntoWords((Int64)_ReportList.Sum(x=>x.Amount)) + " Only.";
            ReportParameter _Parameter_LockId = new ReportParameter("ReportParameter_LockId", _Report.LockID);
            ReportParameter _Parameter_BankName = new ReportParameter("ReportParameter_BankName", _Report.BankName);
            ReportParameter _Parameter_BranchAddress = new ReportParameter("ReportParameter_BranchAddress", _Report.BranchName);
            ReportParameter _Parameter_AccountNo = new ReportParameter("ReportParameter_AccountNo", _Report.AmountInWords);
            ReportParameter _Parameter_TotalAmountInWords = new ReportParameter("ReportParameter_TotalAmountInWords", _amountInWord);
            ReportParameter[] reportParameters = new ReportParameter[] { _Parameter_LockId, _Parameter_BankName, _Parameter_BranchAddress, _Parameter_AccountNo, _Parameter_TotalAmountInWords };

            //foreach (var item in _objRTGSReport)
            //{
            //    AmountInWords obj = new AmountInWords();
            //    item.AmountWithWords = obj.ConvertAmount(Convert.ToDouble(item.Amount));
            //    Total = Total + item.Amount;
            //    item.TotalAmountInWords = obj.ConvertAmount(Convert.ToDouble(Total));
            //}

            ReportDataSource datasource = new ReportDataSource("RTGSDataSet", _ReportList);
            //DownloadPdf(RDLCReportName.RTGSReport, datasource);
            return ReportViewer(rdlcFolderPath + RDLCReportName.RTGSReport, datasource, reportParameters);
            //return null;
        }

        public ActionResult DownloadRTGSList(int? Id, string approver)
        {
            ViewBag.PageName = "RTGS PAYMENT";
            //ViewBag.PageUrl = "ViewChequeIssueRTGSDispatch?Id=" + Id;// Page Url
            var _ApproverI = (approver == "CFAO") ? "FAO/SFAO" : "CFAO";
            var _ApproverII = (approver == "CFAO") ? "CFAO" : "FC";
            object[] parameters = { DateTime.Now, DateTime.Now, 1, 1, Id };
            var _ReportList = _fmsReportService.RTGSReport(parameters);
            var _Report = _ReportList.FirstOrDefault();
            var _amountInWord = Utility.ConvertNumberIntoWords((Int64)_ReportList.Sum(x => x.Amount)) + " Only.";
            ReportParameter _Parameter_LockId = new ReportParameter("ReportParameter_LockId", _Report.LockID);
            ReportParameter _Parameter_BankName = new ReportParameter("ReportParameter_BankName", _Report.BankName);
            ReportParameter _Parameter_BranchAddress = new ReportParameter("ReportParameter_BranchAddress", _Report.BranchName);
            ReportParameter _Parameter_AccountNo = new ReportParameter("ReportParameter_AccountNo", _Report.AmountInWords);
            ReportParameter _Parameter_TotalAmountInWords = new ReportParameter("ReportParameter_TotalAmountInWords", _amountInWord);
            ReportParameter _Parameter_ApproverI = new ReportParameter("ReportParameter_ApproverI", _ApproverI);
            ReportParameter _Parameter_ApproverII = new ReportParameter("ReportParameter_ApproverII", _ApproverII);
            ReportParameter[] reportParameters = new ReportParameter[] { _Parameter_LockId, _Parameter_BankName, _Parameter_BranchAddress, _Parameter_AccountNo, _Parameter_TotalAmountInWords, _Parameter_ApproverI, _Parameter_ApproverII };
            
            ReportDataSource datasource = new ReportDataSource("RTGSDataSet", _ReportList);
            //DownloadPdf(RDLCReportName.RTGSReport, datasource);
            return ReportViewer(rdlcFolderPath + RDLCReportName.RTGSReport, datasource, reportParameters);
            //return null;
        }

        public ActionResult DownloadRTGSReport(int? id)
        {
            return null;
        }

        #endregion RDLC Download PDF        

        #region PIR Report

        private ActionResult PIRReportReport(ReportSearchParameter reportSearchParameter)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                string reportPath = rdlcFolderPath + RDLCReportName.PIRReport;

                object[] parameters = { reportSearchParameter.DepartmentId, reportSearchParameter.AccountCategoryId, reportSearchParameter.AccountHeadId, reportSearchParameter.PrimaryAccountId, reportSearchParameter.PrimaryAccountId, reportSearchParameter.LedgerDate, reportSearchParameter.EndDate };

                ReportParameter reportPara_Department = new ReportParameter("ReportParameter_DepartmentName", reportSearchParameter.DepartmentName);
                ReportParameter reportPara_AccountCategory = new ReportParameter("ReportParameter_AccountCategoryName", reportSearchParameter.AccountCategoryName);
                ReportParameter reportPara_AccountHead = new ReportParameter("ReportParameter_AccountHeadName", reportSearchParameter.AccountHeadName);
                ReportParameter reportPara_PrimaryHead = new ReportParameter("ReportParameter_PrimaryHeadName", reportSearchParameter.PrimaryAccountName);
                ReportParameter reportPara_IntermidiateHead = new ReportParameter("ReportParameter_IntermidiateHeadName", reportSearchParameter.IntermediateAccountName);
                ReportParameter reportPara_DivisionalHead = new ReportParameter("ReportParameter_DivisionalHeadName", reportSearchParameter.DivisionalAccountName);
                ReportParameter reportPara_StartDate = new ReportParameter("ReportParameter_StartDate", parameters[5].ToString());
                ReportParameter reportPara_EndDate = new ReportParameter("ReportParameter_EndDate", parameters[6].ToString());

                var _objPropertyLedgerReportList = _fmsReportService.CallUSPGetPIRReport(parameters);

                ReportDataSource datasource = new ReportDataSource("PIRDataSet", _objPropertyLedgerReportList);
                ReportParameter[] reportParameters = new ReportParameter[] { reportPara_Department, reportPara_AccountCategory, reportPara_AccountHead, reportPara_PrimaryHead, reportPara_IntermidiateHead, reportPara_DivisionalHead, reportPara_StartDate, reportPara_EndDate };
                return ReportViewer(reportPath, datasource, reportParameters);
            }
            return null;
        }

        #endregion

        #region Common Methods [ Financial Year, Receipt Head, Department, Party, PrimaryAccountDD ] 
        //GetFinancialYearDD
        public JsonResult GetFinancialYearListAsDataSource([DataSourceRequest] DataSourceRequest request, FinancialYearVM model)
        {
            var data = _fmsReportService.GetKendoGrid<FinancialYearVM, FinancialYear>();
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetReceiptHead()
        {
            var data = _fmsReportService.GetAll<ReceiptHeadVM, RECIEPT_HEAD>(xc => xc.STATUS == 1);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDepartment([DataSourceRequest] DataSourceRequest request)
        {
            var data = _fmsReportService.GetAll<DepartmentMasterVM, DepartmentMaster>(x => x.IsActive == true);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllAllotteeParty([DataSourceRequest] DataSourceRequest request)
        {
            var data = _fmsReportService.GetKendoGrid<PartyMasterVM, PartyMaster>(xc => xc.IsActive == true && xc.PartyTypeId == FMSConstant.PARTY_TYPE_ALLOTTEE);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetTDSCategories([DataSourceRequest] DataSourceRequest request)
        {
            var data = _fmsReportService.GetAll<TDSCategoryAVM, TDSCategoryA>();
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllVendorParty([DataSourceRequest] DataSourceRequest request)
        {
            var data = _fmsReportService.GetKendoGrid<PartyMasterVM, PartyMaster>(xc => xc.IsActive == true && (xc.PartyTypeId == FMSConstant.PARTY_TYPE_VENDOR || xc.PartyTypeId == FMSConstant.PARTY_TYPE_CONTRACTOR));
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPrimaryAccountDropDown(int? PrimaryId)
        {
            if (PrimaryId > 0)
            {
                var AccountPrimary = _fmsReportService.GetAll<COALedgerDetailVM, COALedgerDetail>(x => x.AccountHeadId == PrimaryId && x.PrimaryAccountId == null);
                return Json(AccountPrimary, JsonRequestBehavior.AllowGet);
            }
            return Json(null, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetBranch(int? BankID)
        {
            var data = _fmsReportService.GetAll<BankBranchNameListVM, BranchMaster>(xc => (bool)xc.IsActive && xc.bankId == BankID);//_ReceiptService.GetBankBranchMasterDetail();
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetBank()
        {
            var data = _fmsReportService.GetAll<BankNameListVM, BankMaster>(xc => (bool)xc.IsActive);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetDepartments()
        {
            var data = _fmsReportService.GetAll<DepartmentMasterVM, DepartmentMaster>(x => x.IsActive == true);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        #endregion


        #region Expense Boucher Report
        public ActionResult ExpenseVoucherReport(int? Id)
        {

            ViewBag.PageName = ReportName.ExpenseVoucherReport; // Page Url
            ViewBag.PageUrl = ReportName.ExpenseVoucherReport.Replace(" ", "");// Page Url
            return GetExpenseVoucherWiseReport(Id);

        }

        private ActionResult GetExpenseVoucherWiseReport(int? Id)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                string reportPath = rdlcFolderPath + RDLCReportName.ExpenseVoucherReport;
                object[] parameters = { Id };
                //var _objTrialBalanceLedgerWiseAsOnDateList = _fmsReportService.CallSPTrialBalanceLedgerWiseAsOnDate(parameters);
                var data = _fMSExpenseVoucherService.GetExpenseVoucher(Id.Value, (int)_sessionProvider.SessionCurrentUserDetail.RoleId);

                ExpenseVoucherMasterVM ExpenseVoucherMasterVM = data.ExpenseVoucherMasterVM;
                //var data = _fMSExpenseVoucherService.GetExpenseVoucher(Id.Value, (int)_sessionProvider.SessionCurrentUserDetail.RoleId);
                //string endDate = trialBalanceLedgerSearchParameter.EndDate != null ? trialBalanceLedgerSearchParameter.EndDate.ToString() : string.Empty;
                //ReportParameter reportPara_StartDate = new ReportParameter("ReportParameter_StartDate", trialBalanceLedgerSearchParameter.StrLedgerDate);
                //ReportParameter reportPara_EndDate = new ReportParameter("ReportParameter_EndDate", trialBalanceLedgerSearchParameter.StrEndDate);
                //ReportParameter reportPara_FinancialYearCode = new ReportParameter("ReportParameter_FinancialYearCode", trialBalanceLedgerSearchParameter.FinancialYearCode);
                //ReportParameter reportPara_DepartmentName = new ReportParameter("ReportParameter_DepartmentName", trialBalanceLedgerSearchParameter.DepartmentName);

                //ReportDataSource datasource = new ReportDataSource("ExpenseVoucherDataSet", _objTrialBalanceLedgerWiseAsOnDateList);
                //ReportParameter[] reportParameters = new ReportParameter[] { reportPara_StartDate, reportPara_EndDate, reportPara_FinancialYearCode, reportPara_DepartmentName };

                //return ReportViewer(reportPath, datasource, reportParameters);
                return null;
            }
            return null;
        }

        #endregion

        public JsonResult PrintPartyCheque(int? Id)
        {
            decimal? Total = 0;
            object[] parameters = { DateTime.Now, DateTime.Now, 1, 1, Id };
            var _objRTGSReport = _fmsReportService.RTGSReport(parameters);
           
            if(_objRTGSReport != null)
            {
                for(int i = 0; i < _objRTGSReport.Count; i++)
                {
                    Total = Total + _objRTGSReport[i].Amount;
                }
                _objRTGSReport[_objRTGSReport.Count - 1].TotalAmount = Total;
                var amountinwords = Utility.ConvertNumberIntoWords((Int64)Total);
                _objRTGSReport[_objRTGSReport.Count - 1].TotalAmountInWords = amountinwords;
            }


            //decimal? Total = 0;
            //object[] parameters = { DateTime.Now, DateTime.Now, 1, 1, Id };
            //var _paymentdata = _fmsReportService.GetPaymentDetailForChequePrint(parameters);
            return Json(_objRTGSReport, JsonRequestBehavior.AllowGet);
        }

        public ActionResult PrintChequeInRDLCFormat(int? Id)
        {
            decimal? Total = 0;
            object[] parameters = { DateTime.Now, DateTime.Now, 1, 1, Id };
            var _objRTGSReport = _fmsReportService.RTGSReport(parameters);

            if (_objRTGSReport != null)
            {
                for (int i = 0; i < _objRTGSReport.Count; i++)
                {
                    Total = Total + _objRTGSReport[i].Amount;
                }
                _objRTGSReport[_objRTGSReport.Count - 1].TotalAmount = Total;
                var amountinwords = Utility.ConvertNumberIntoWords((Int64)Total);//amount in words
                _objRTGSReport[_objRTGSReport.Count - 1].TotalAmountInWords = amountinwords;
            }
            //var newchequelist = new List<RTGSReportVM>();
            //var cr = _objRTGSReport[_objRTGSReport.Count - 1];
            //newchequelist.Add(cr);
            ////ReportDataSource datasource = new ReportDataSource("RTGSDataSet", _objRTGSReport);
            //ReportDataSource datasource = new ReportDataSource("RTGSDataSet", newchequelist);
            //DownloadPdf(RDLCReportName.NoidaAuthorityCheque, datasource);

            var chequelist = new List<ChequePrintViewModel>();
            var cheque = new ChequePrintViewModel();
            cheque.ChequeNumber = _objRTGSReport[_objRTGSReport.Count - 1].ChequeNumber;
            cheque.LockID = _objRTGSReport[_objRTGSReport.Count - 1].LockID;
            cheque.UTRNumber = _objRTGSReport[_objRTGSReport.Count - 1].UTRNumber;
            cheque.VoucherNumber = _objRTGSReport[_objRTGSReport.Count - 1].VoucherNumber;
            cheque.TotalAmount = _objRTGSReport[_objRTGSReport.Count - 1].TotalAmount;
            cheque.TotalAmountInWords = _objRTGSReport[_objRTGSReport.Count - 1].TotalAmountInWords + " "+"Only";
            if(cheque.TotalAmount > 10000000)
            {
                cheque.ApproverI = "CFAO";
                cheque.ApproverII = "FC";
            }
            else
            {
                cheque.ApproverI = "AO";
                cheque.ApproverII = "CFAO";
            }
            chequelist.Add(cheque);
            ReportDataSource datasource = new ReportDataSource("AuthorityChequePrint", chequelist);
            DownloadPdf(RDLCReportName.NoidaAuthorityCheque, datasource);
            return null;
        }

        public ActionResult PrintPaymentVoucher(int? voucherCode)
        {
            VoucherReportViewModel _VoucherModel = _fmsReportService.GetPaymentReportDetailByVoucherCode(new VoucherReportViewModel { VoucherCode = voucherCode });

            string _ReportFile = string.Empty;
            if(_VoucherModel.PartyList.Count > 1)
            {
                if (_VoucherModel.PyVoucherTransactionList != null)
                {
                    if (_VoucherModel.PyVoucherTransactionList.Count > 1)
                    {
                        _ReportFile = "VoucherDocument_I.rdlc";
                    }
                    else
                    {
                        _ReportFile = "VoucherDocument_I.rdlc";
                    }
                }
                else
                {
                    _ReportFile = "VoucherDocument_I.rdlc";
                }
            }
            else
            {
                if (_VoucherModel.PyVoucherTransactionList != null)
                {
                    if (_VoucherModel.PyVoucherTransactionList.Count > 1)
                    {
                        _ReportFile = "VoucherDocument_II.rdlc";
                    }
                    else
                    {
                        _ReportFile = "VoucherDocument.rdlc";
                    }
                }
                else
                {
                    _ReportFile = "VoucherDocument.rdlc";
                }
            }
            //_ReportFile = _VoucherModel.ContractBondVM.DivisionId == 1062 ? "VoucherDocument_I.rdlc" : "VoucherDocument.rdlc";

            var _ContractBondVM = new List<ContractBondViewModel>();
            _ContractBondVM.Add(_VoucherModel.ContractBondVM);
            var _VoucherInvoiceList = new List<VoucherInvoiceReportVM>();
            _VoucherInvoiceList.Add(_VoucherModel.VoucherInvoiceVM);
            var _ReverseVoucherList = new List<ReVoucherReportVM>();
            _ReverseVoucherList.Add(_VoucherModel.ReverseVoucherVM);
            _ContractBondVM.Add(_VoucherModel.ContractBondVM);
            if (_VoucherModel.PyVoucherTransactionList == null)
            {
                var _paylist = new List<USP_PyVoucherTransactionVM>();
                _paylist.Add(new USP_PyVoucherTransactionVM());
                _VoucherModel.PyVoucherTransactionList = _paylist;
            }
            
            ReportDataSource datasource1 = new ReportDataSource("ContractBondDataset", _ContractBondVM);
            ReportDataSource datasource2 = new ReportDataSource("ProjectPartyDataSet", _VoucherModel.PartyList);
            ReportDataSource datasource3 = new ReportDataSource("ExVoucherTransactionDataSet", _VoucherModel.ExVoucherTransactionList);
            ReportDataSource datasource4 = new ReportDataSource("PyVoucherTransactionDataSet", _VoucherModel.PyVoucherTransactionList);
            ReportDataSource datasource5 = new ReportDataSource("VoucherInvoiceDataSet", _VoucherInvoiceList);
            ReportDataSource datasource6 = new ReportDataSource("ReverseVoucherDataSet", _ReverseVoucherList);
            try
            {
                Warning[] warnings;
                string[] streamIds;
                string mimeType = string.Empty;
                string encoding = string.Empty;
                string extension = string.Empty;
                ReportViewer viewer = new ReportViewer();

                var ReportPath = Server.MapPath(@"\Reports\") + _ReportFile; //"VoucherDocument.rdlc";
                viewer.LocalReport.ReportPath = ReportPath;

                ReportParameter[] reportParams = new ReportParameter[3];
                reportParams[0] = new ReportParameter("ReportParameter_Division", _VoucherModel.VoucherInvoiceVM.Division);
                reportParams[1] = new ReportParameter("ReportParameter_ExpenseVoucherNo", _VoucherModel.VoucherInvoiceVM.ExVoucherNo);
                reportParams[2] = new ReportParameter("ReportParameter_ExVoucherDate", _VoucherModel.VoucherInvoiceVM.ExVoucherDate.Value.ToString("dd-MMM-yyyy", new CultureInfo("en-GB")));

                // 3. Pass the parameters array to the LocalReport object
                viewer.LocalReport.SetParameters(reportParams);

                viewer.LocalReport.Refresh();
                
                viewer.LocalReport.DataSources.Add(datasource1);
                viewer.LocalReport.DataSources.Add(datasource2);
                viewer.LocalReport.DataSources.Add(datasource3);
                viewer.LocalReport.DataSources.Add(datasource4);
                viewer.LocalReport.DataSources.Add(datasource5);
                viewer.LocalReport.DataSources.Add(datasource6);
                viewer.LocalReport.EnableHyperlinks = true;

                byte[] bytes = viewer.LocalReport.Render("PDF", null, out mimeType, out encoding, out extension, out streamIds, out warnings);

                ////Download File
                HttpContext.Response.Buffer = true;
                HttpContext.Response.Clear();
                HttpContext.Response.ContentType = mimeType;
                HttpContext.Response.AddHeader("content-disposition", "attachment; filename= " + "PaymentVoucher.pdf");
                HttpContext.Response.OutputStream.Write(bytes, 0, bytes.Length); // create the file  
                HttpContext.Response.Flush(); // send it to the client to download 
                HttpContext.Response.End();
            }
            catch (Exception ex)
            {
                throw (ex);
            }

            //DownloadPdf(RDLCReportName.PaymentVoucher, datasource);
            return null;
        }
        
        #region HTML Report
        public ActionResult ERPReports(int? id)
        {
            ViewBag.ReportTypeId = id;
            return View();
        }
        public JsonResult GetERPReportAsHTML(ERPDashboardCommonParameterVM model)
        {
            object[] parameters = { model.StartDate,model.EndDate,model.ReportType,model.BankId,model.SubDepartmentId,model.FinancialYearId,model.PartyCode,model.PartyTypeId,
                                    model.PaymentMode,model.TaxReportType,model.TaxTypeId,model.WorkCircleCode};
            var list = _fmsReportService.GetERPReportAsHTML(parameters);
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        #endregion

        public ActionResult TaxReport(ReportSearchParameter reportSearchParameter)
        {
            return View();
        }

        public ActionResult TaxSummary(ReportSearchParameter reportSearchParameter)
        {
            return View();
        }

        public JsonResult GetDepartmentsDivisionAsDataSource([DataSourceRequest] DataSourceRequest request, DepartmentDivisionVM model)
        {
            DataSourceResult deductionlist = _fmsReportService.GetDepartmentsDivisionAsDataSource(request, model);
            return Json(deductionlist, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetTaxDeductionListAsDataSource([DataSourceRequest] DataSourceRequest request, TaxReportVM model)
        {
            DataSourceResult deductionlist = _fmsReportService.GetTaxDeductionListAsDataSource(request, model);
            return Json(deductionlist, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetTaxReportAsDataSource([DataSourceRequest] DataSourceRequest request, TaxReportVM model)
        {
            DataSourceResult deductionlist = _fmsReportService.GetTaxReportAsDataSource(request, model);
            return Json(deductionlist, JsonRequestBehavior.AllowGet);
        }

        public ActionResult TaxDeductionDetail(int? divisionId, int? taxTypeId, string fycode, string taxType, DateTime? startDate, DateTime? endDate, string taxheadname)
        {
            ViewBag.DivisionId = divisionId;
            ViewBag.TaxTypeId = taxTypeId;
            ViewBag.FYCode = fycode;
            ViewBag.TaxTypeName = taxType;
            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;
            ViewBag.TaxHeadName = taxheadname;
            ViewBag.StartDateInString = startDate.Value.Day + "-" + startDate.Value.Month + "-" + startDate.Value.Year;
            ViewBag.EndDateInString = endDate.Value.Day + "-" + endDate.Value.Month + "-" + endDate.Value.Year;
            return View();
        }
        public ActionResult LandPaymentDetail(int? divisionId, int? taxTypeId, string fycode, string taxType, DateTime? startDate, DateTime? endDate, string taxheadname)
        {
            ViewBag.DivisionId = divisionId;
            ViewBag.TaxTypeId = taxTypeId;
            ViewBag.FYCode = fycode;
            ViewBag.TaxTypeName = taxType;
            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;
            ViewBag.TaxHeadName = taxheadname;
            ViewBag.StartDateInString = startDate.Value.Day + "-" + startDate.Value.Month + "-" + startDate.Value.Year;
            ViewBag.EndDateInString = endDate.Value.Day + "-" + endDate.Value.Month + "-" + endDate.Value.Year;
            return View();
        }
        public ActionResult SalaryAndBillDetail(int? divisionId, int? taxTypeId, string fycode, string taxType, DateTime? startDate, DateTime? endDate,string taxheadname)
        {
            ViewBag.DivisionId = divisionId;
            ViewBag.TaxTypeId = taxTypeId;
            ViewBag.FYCode = fycode;
            ViewBag.TaxTypeName = taxType;
            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;
            ViewBag.TaxHeadName = taxheadname;
            ViewBag.StartDateInString = startDate.Value.Day + "-" + startDate.Value.Month + "-" + startDate.Value.Year;
            ViewBag.EndDateInString = endDate.Value.Day + "-" + endDate.Value.Month + "-" + endDate.Value.Year;
            return View();
        }

        public JsonResult GetTaxDeductionDetailByDivisionAsDataSource([DataSourceRequest] DataSourceRequest request, TaxReportVM model)
        {
            DataSourceResult deductionlist = _fmsReportService.GetTaxDeductionDetailByDivisionAsDataSource(request, model);
            //var fdata = deductionlist.Data.OfType<TaxReportVM>().ElementAt(0);
            //if (fdata != null) ViewBag.TaxHeadName = fdata.TaxTypeName;
            return Json(deductionlist, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetLandPaymentDetailAsDataSource([DataSourceRequest] DataSourceRequest request, TaxReportVM model)
        {
            DataSourceResult deductionlist = _fmsReportService.GetLandPaymentDetailAsDataSource(request, model);
            return Json(deductionlist, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetSalaryAndBillPaymentDetailAsDataSource([DataSourceRequest] DataSourceRequest request, TaxReportVM model)
        {
            DataSourceResult deductionlist = _fmsReportService.GetSalaryAndBillPaymentDetailAsDataSource(request, model);
            return Json(deductionlist, JsonRequestBehavior.AllowGet);
        }

        public ActionResult TaxReportResult(ReportSearchParameter reportSearchParameter)
        {
            if (ModelState.IsValid)
            {
                ViewBag.PageName = ReportName.TaxReport; // Page Url
                ViewBag.PageUrl = ReportName.TaxReport.Replace(" ", "");// Page Url

                //if (reportSearchParameter.ReportDataTypeId == (int)ReportFilterType.Normal)
                //    return GetDepartmentBudgetReport(reportSearchParameter);
                //else if (reportSearchParameter.ReportDataTypeId == (int)ReportFilterType.Group)
                //    return GetAccountHeadReport(reportSearchParameter);
                //else if (reportSearchParameter.ReportDataTypeId == (int)ReportFilterType.All)
                //    return GetWorkCodeBudgetReport(reportSearchParameter);
                //else
                //    return View("TaxReport", reportSearchParameter);

                return GetTaxReportByDivision(reportSearchParameter);
            }
            else
                return View("TaxReport", reportSearchParameter);
        }

        private ActionResult GetTaxReportByDivision(ReportSearchParameter BudgetSearchParameter)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                string reportPath = rdlcFolderPath + RDLCReportName.DepartmentWiseBudgetReport;
                //exec fms.usp_expandpayvoucherdetail 0,'1-Sep-2021','30-Sep-2021',17 --CGST REPORT
                object[] parameters1 = { 0, 1, "1-Sep-2021", "30-Sep-2021", 16 };
                var _objList1 = _fmsReportService.GetTaxReportByType(parameters1);

                object[] parameters = { null, null, BudgetSearchParameter.FinancialYearId };
                var _objList = _fmsReportService.CallSPDepartmentBudgetReport(parameters);

                List<TaxReportVM> _taxReport = _fmsReportService.GetTaxReportByType(parameters);

                ReportParameter reportPara_FinancialYear = new ReportParameter("ReportParameter_FinancialYear", BudgetSearchParameter.FinancialYearCode);
                ReportParameter reportPara_DepartmentName = new ReportParameter("ReportParameter_DepartmentName", BudgetSearchParameter.DepartmentName);

                ReportDataSource datasource = new ReportDataSource("DepartmentBudgetReportDataSet", _objList);
                ReportParameter[] reportParameters = new ReportParameter[] { reportPara_FinancialYear, reportPara_DepartmentName };

                return ReportViewer(reportPath, datasource, reportParameters);
            }
            return null;
        }

        public ActionResult BudgetBalance()
        {
            return View();
        }
        public ActionResult FinalBudgetBalance()
        {
            return View();
        }

        public ActionResult CancelledCheque()
        {
            return View();
        }

        public ActionResult ChangeRequest()
        {
            return View();
        }

        public JsonResult GetCancelledChequeListAsDataSource([DataSourceRequest] DataSourceRequest request, ChequeDispatchViewModel model)
        {
            DataSourceResult deductionlist = _fmsReportService.GetCancelledChequeListAsDataSource(request, model);
            return Json(deductionlist, JsonRequestBehavior.AllowGet);
        }

        public ActionResult DownloadCancelledChequeReport(DateTime? fromDate, DateTime? toDate)
        {
            ChequeDispatchViewModel model = new ChequeDispatchViewModel { FromDate = fromDate, ToDate = toDate };
            DataSourceRequest request = new DataSourceRequest();
            DataSourceResult deductionlist = _fmsReportService.GetCancelledChequeListAsDataSource(request, model);
            //return Json(deductionlist, JsonRequestBehavior.AllowGet);

            List<ChequeDispatchViewModel> _ReportList = (List<ChequeDispatchViewModel>)deductionlist.Data;
            ReportDataSource datasource = new ReportDataSource("CancelledChequeReportDataSet", _ReportList);

            DownloadReportPdf("CancelledChequeReport.rdlc", datasource, null);
            return null;
        }

        public JsonResult GetChangeRequestListAsDataSource([DataSourceRequest] DataSourceRequest request, ChangeRequestViewModel model)
        {
            DataSourceResult deductionlist = _fmsReportService.GetChangeRequestListAsDataSource(request, model);
            return Json(deductionlist, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetBudgetBalanceReportAsDataSource([DataSourceRequest] DataSourceRequest request,  BudgetMasterVM model)
        {
            DataSourceResult deductionlist = _fmsReportService.GetBudgetBalanceReportAsDataSource(request, model);
            return Json(deductionlist, JsonRequestBehavior.AllowGet);
        }


        public ActionResult Checklist()
        {
            return View();
        }
        public ActionResult PaymentChecklist()
        {
            return View();
        }
        public JsonResult GetChecklistReportAsDataSource([DataSourceRequest] DataSourceRequest request, TaxReportVM model)
        {
            DataSourceResult deductionlist = _fmsReportService.GetChecklistReportAsDataSource(request, model);
            return Json(deductionlist, JsonRequestBehavior.AllowGet);
        }
        public ActionResult Chequelist()
        {
            return View();
        }
        public JsonResult GetDispatchedChequeListAsDataSource([DataSourceRequest] DataSourceRequest request, ChequeDispatchViewModel model)
        {
            DataSourceResult deductionlist = _fmsReportService.GetDispatchedChequeListAsDataSource(request, model);
            return Json(deductionlist, JsonRequestBehavior.AllowGet);
        }

        public ActionResult WorkCodeExpenseDetail( int? workcodeid,string workcode)
        {
            ViewBag.WorkCodeId = workcodeid;
            ViewBag.WorkCode = workcode;
            return View();
        }

        public ActionResult ChecklistCA()
        {
            return View();
        }
        public JsonResult GetChecklistReportForCAAsDataSource([DataSourceRequest] DataSourceRequest request, TaxReportVM model)
        {
            DataSourceResult deductionlist = _fmsReportService.GetChecklistReportForCAAsDataSource(request, model);
            return Json(deductionlist, JsonRequestBehavior.AllowGet);
        }

        public ActionResult RevenueHeadWiseReport()
        {
            return View();
        }

        public JsonResult GetRevenueHeadWiseReportAsDataSource([DataSourceRequest] DataSourceRequest request, RevenueReportViewModel model)
        {
            DataSourceResult deductionlist = _fmsReportService.GetRevenueHeadWiseReportAsDataSource(request, model);
            return Json(deductionlist, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetUSPPaymentChecklistReportAsDataSource([DataSourceRequest] DataSourceRequest request, TaxReportVM model)
        {
            DataSourceResult deductionlist = _fmsReportService.GetUSPPaymentChecklistReportAsDataSource(request, model);
            return Json(deductionlist, JsonRequestBehavior.AllowGet);
        }

        public ActionResult PIR()
        {
            return View();
        }
        public ActionResult Receipt()
        {
            return View();
        }

        public JsonResult GetUSPSummaryReceiptReportAsDataSource([DataSourceRequest] DataSourceRequest request, SummaryReportVM model)
        {
            DataSourceResult deductionlist = _fmsReportService.GetUSPSummaryReceiptReportAsDataSource(request, model);
            return Json(deductionlist, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetUSPSummaryPIReportAsDataSource([DataSourceRequest] DataSourceRequest request, SummaryReportVM model)
        {
            DataSourceResult deductionlist = _fmsReportService.GetUSPSummaryPIReportAsDataSource(request, model);
            return Json(deductionlist, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetUSPBankAccountBalanceReportAsDataSource([DataSourceRequest] DataSourceRequest request, ReportSearchParameter model)
        {
            DataSourceResult deductionlist = _fmsReportService.GetUSPBankAccountBalanceReportAsDataSource(request, model);
            return Json(deductionlist, JsonRequestBehavior.AllowGet);
        }

        public ActionResult BankAccountReport()
        {
            return View();
        }

        // public ActionResult DivisionalPIReport(ReportSearchParameter searchModel)
        public ActionResult DivisionalPIReport(int dId,DateTime sdate,DateTime edate)
        {
            var searchModel = new ReportSearchParameter(); //{ DivisionId: dId, StartDate: sdate, EndDate: edate };
            searchModel.DivisionId = dId; searchModel.StartDate = sdate;searchModel.EndDate = edate;

            ReportParameter Report_StartDate = new ReportParameter("RP_StartDate", sdate.ToString("dd-MM-yyyy"));
            ReportParameter Report_EndDate = new ReportParameter("RP_EndDate", edate.ToString("dd-MM-yyyy"));

            List<USPDivisionalDetailPIReportVM> _ReportList = _fmsReportService.USPDivisionalDetailPIReport(searchModel);            
            ReportDataSource datasource = new ReportDataSource("DivisionalDetailPIRDataSet", _ReportList);

            ReportParameter[] reportParameters = new ReportParameter[] { Report_StartDate, Report_EndDate };
            //DownloadPdf("DivisionalPIReport.rdlc", datasource);
            DownloadReportPdf("DivisionalPIReport.rdlc", datasource, reportParameters);
            return null;
        }
        public ActionResult BudgetTypeDivisionalPIR(int? dId,int? typeId, DateTime sdate, DateTime edate)
        {
            var searchModel = new ReportSearchParameter(); //{ DivisionId: dId, StartDate: sdate, EndDate: edate };
            searchModel.DivisionId = dId; searchModel.StartDate = sdate; searchModel.EndDate = edate;searchModel.BudgetTypeId = typeId;

            ReportParameter Report_StartDate = new ReportParameter("RP_StartDate", sdate.ToString("dd-MM-yyyy"));
            ReportParameter Report_EndDate = new ReportParameter("RP_EndDate", edate.ToString("dd-MM-yyyy"));

            List<USPDivisionalDetailPIReportVM> _ReportList = _fmsReportService.USPDivisionalDetailPIReport(searchModel);
            ReportDataSource datasource = new ReportDataSource("BudgetTypeDivisionalDataSet", _ReportList);

            ReportParameter[] reportParameters = new ReportParameter[] { Report_StartDate, Report_EndDate };
            //DownloadReportPdf("BudgetTypeDivisionalPIReport.rdlc", datasource, reportParameters);
            DownloadRdlcReportPdf("DivisionalBudgetTypeReport","BudgetTypeDivisionalPIReport.rdlc", datasource, reportParameters);
            return null;
        }

        public ActionResult GetDepartmentPIRByHeadName(int dId, DateTime sdate, DateTime edate)
        {
            var searchModel = new ReportSearchParameter(); //{ DivisionId: dId, StartDate: sdate, EndDate: edate };
            searchModel.DepartmentId = dId; searchModel.StartDate = sdate; searchModel.EndDate = edate;

            var _dept = _fmsReportService.GetAll<DepartmentMasterVM, DepartmentMaster>(x =>x.DepartmentId==dId && x.IsActive == true).FirstOrDefault();

            ReportParameter Report_StartDate = new ReportParameter("RP_StartDate", sdate.ToString("dd-MM-yyyy"));
            ReportParameter Report_EndDate = new ReportParameter("RP_EndDate", edate.ToString("dd-MM-yyyy"));
            ReportParameter Report_Department = new ReportParameter("RP_Department", _dept.DepartmentName.ToUpper());

            List<USPDepartmentByHeadPIReportVM> _ReportList = _fmsReportService.GetUSPDepartmentPIRByHeadName(searchModel);
            ReportDataSource datasource = new ReportDataSource("USPDepartmentPIRByHeadDataSet", _ReportList);

            ReportParameter[] reportParameters = new ReportParameter[] { Report_StartDate, Report_EndDate, Report_Department };
            DownloadReportPdf("DepartmentPIReportByHead.rdlc", datasource, reportParameters);
            return null;
        }

        public ActionResult GetDepartmentMasterPIRByHeadName(DateTime sdate, DateTime edate)
        {
            var searchModel = new ReportSearchParameter(); //{ DivisionId: dId, StartDate: sdate, EndDate: edate };
            searchModel.StartDate = sdate; searchModel.EndDate = edate;

            //var _dept = _fmsReportService.GetAll<DepartmentMasterVM, DepartmentMaster>(x => x.DepartmentId == dId && x.IsActive == true).FirstOrDefault();

            ReportParameter Report_StartDate = new ReportParameter("RP_StartDate", sdate.ToString("dd-MM-yyyy"));
            ReportParameter Report_EndDate = new ReportParameter("RP_EndDate", edate.ToString("dd-MM-yyyy"));
            ReportParameter Report_Department = new ReportParameter("RP_Department", "AUTHORITY");

            List<USPDepartmentMasterPIReportVM> _ReportList = _fmsReportService.GetUSPDepartmentMasterPIRByHeadName(searchModel);
            ReportDataSource datasource = new ReportDataSource("USPDepartmentMasterPIRDataSet", _ReportList);

            ReportParameter[] reportParameters = new ReportParameter[] { Report_StartDate, Report_EndDate, Report_Department };
            DownloadReportPdf("DepartmentMasterPIReport.rdlc", datasource, reportParameters);
            return null;
        }

        public ActionResult ExportJournalVoucherAsPDF(int jvcode)
        {
            DataSourceRequest request = new DataSourceRequest();
            JournalVoucherMasterVM jvm = new JournalVoucherMasterVM {VoucherCode= jvcode };
            var data = _fMSJournalVoucherService.GetJournalVoucherEntriesAsDataSouce(request, jvm);
            var _ReportList = (List<JournalVoucherViewModel>)data.Data;
            ReportDataSource datasource = new ReportDataSource("JournalVoucherDataSet", _ReportList);
            DownloadReportPdf("JournalVoucherReport.rdlc", datasource, null);
            return null;
        }

        public ActionResult DownloadChequeListPDFReport(string fycode, int? bankId, int? divisionId, DateTime sdate, DateTime edate)
        {
            var searchModel = new ChequeDispatchViewModel { FinancialYearCode = fycode, BankId = bankId, DivisionId = divisionId, FromDate = sdate, ToDate = edate };
            DataSourceRequest request = new DataSourceRequest();
            //var _dept = _fmsReportService.GetAll<DepartmentMasterVM, DepartmentMaster>(x => x.DepartmentId == dId && x.IsActive == true).FirstOrDefault();

            ReportParameter Report_StartDate = new ReportParameter("ReportParameter_StartDate", sdate.ToString("dd-MM-yyyy"));
            ReportParameter Report_EndDate = new ReportParameter("ReportParameter_EndDate", edate.ToString("dd-MM-yyyy"));
            ReportParameter Report_Division = new ReportParameter("ReportParameter_Division", divisionId == null ? "NULL" : "NOTNULL");

            var _ReportList = _fmsReportService.GetDispatchedChequeListAsDataSource(request, searchModel);
            ReportDataSource datasource = new ReportDataSource("USPChequeListReportDataSet", _ReportList.Data);

            ReportParameter[] reportParameters = new ReportParameter[] { Report_StartDate, Report_EndDate, Report_Division };
            //DownloadReportPdf("ChequeListReport.rdlc", datasource, reportParameters);
            DownloadRdlcReportPdf("ChequelistReport", "ChequeListReport.rdlc", datasource, reportParameters);
            return null;
        }

        public ActionResult DownloadSelectedChequeListPDFReport(string fycode, int? bankId, int? divisionId, DateTime sdate, DateTime edate, string liststring)
        {
            //var lst = JsonConvert.DeserializeObject(liststring);
            List<string> listedItems = JsonConvert.DeserializeObject<List<string>>(liststring);
            
            var searchModel = new ChequeDispatchViewModel { FinancialYearCode = fycode, BankId = bankId, DivisionId = divisionId, FromDate = sdate, ToDate = edate };
            DataSourceRequest request = new DataSourceRequest();
            
            ReportParameter Report_StartDate = new ReportParameter("ReportParameter_StartDate", sdate.ToString("dd-MM-yyyy"));
            ReportParameter Report_EndDate = new ReportParameter("ReportParameter_EndDate", edate.ToString("dd-MM-yyyy"));
            ReportParameter Report_Division = new ReportParameter("ReportParameter_Division", divisionId == null ? "NULL" : "NOTNULL");

            var _ReportList = _fmsReportService.GetDispatchedChequeListAsDataSource(request, searchModel);
            List<ChequeDispatchViewModel> _dataList = (List<ChequeDispatchViewModel>)_ReportList.Data;
            var _selectedList = new List<ChequeDispatchViewModel>();
            if (!string.IsNullOrEmpty(liststring) && listedItems.Count > 0)
            {
                foreach (var item in listedItems)
                {
                    var d = (ChequeDispatchViewModel)_dataList.Where(x => x.ChequeNumber == item).FirstOrDefault();
                    if(d != null)
                    {
                        _selectedList.Add(d);
                    }
                }
            }

            ReportDataSource datasource = new ReportDataSource("USPChequeListReportDataSet", _selectedList);
            ReportParameter[] reportParameters = new ReportParameter[] { Report_StartDate, Report_EndDate, Report_Division };
            DownloadRdlcReportPdf("ChequelistReport", "ChequeListReport.rdlc", datasource, reportParameters);
            return null;
        }

        public ActionResult DownloadWorkCodeExpenseDetailsReport(int wcode, string fycode)
        {
            DataSourceRequest request = new DataSourceRequest();
            VoucherMasterViewModel pvm = new VoucherMasterViewModel { WorkCodeId = wcode, FinancialYearCode=fycode };
            //var data = _fMSJournalVoucherService.GetJournalVoucherEntriesAsDataSouce(request, jvm);
            var data = _fMSPaymentVoucherService.GetExpenseDetailByWorkCodeAsDataSource(request, pvm);
            var _ReportList = (List<VoucherMasterViewModel>)data.Data;
            ReportDataSource datasource = new ReportDataSource("WorkCodeExpenseDetailReportDataSet", _ReportList);
            DownloadReportPdf("WorkCodeExpenseDetailReport.rdlc", datasource, null);
            return null;
        }

        public ActionResult DownloadPayExpenseVoucherReport(int pvcode)
        {
            DataSourceRequest request = new DataSourceRequest();
            VoucherMasterViewModel pvm = new VoucherMasterViewModel { VoucherCode = pvcode };
            var data = _fMSPaymentVoucherService.GetPaidVoucherReportListByIdAsDataSource(request, pvm);
            var _ReportList = (List<VoucherMasterViewModel>)data.Data;
            decimal? _TotalAmount = 0;
            string _TotalInWords = string.Empty;
            string _VoucherNo = string.Empty;
            string _PartyName = string.Empty;
            if (_ReportList != null && _ReportList.Count > 0)
            {
                _VoucherNo = _ReportList.FirstOrDefault().VoucherNumber;
                _PartyName = _ReportList.FirstOrDefault().VendorName + " [" + _ReportList.FirstOrDefault().PartyCode + "]";
                _TotalAmount = _ReportList.Sum(x => x.PaidAmount);
                _TotalInWords = NST.Noida.ERP.FMS.Common.Helpers.Utility.ConvertNumberIntoWords((Int64)_TotalAmount);
            }
            ReportParameter _ReportParameter_VoucherNo = new ReportParameter("ReportParameter_VoucherNo", _VoucherNo);
            ReportParameter _ReportParameter_PartyName = new ReportParameter("ReportParameter_PartyName", _PartyName);
            ReportParameter _ReportParameter_TotalAmountInWords = new ReportParameter("ReportParameter_TotalAmountInWords", _TotalInWords);
            ReportParameter[] reportParameters = new ReportParameter[] { _ReportParameter_VoucherNo, _ReportParameter_PartyName, _ReportParameter_TotalAmountInWords };
            ReportDataSource datasource = new ReportDataSource("PayExpenseReportDataSet", _ReportList);
            DownloadReportPdf("PayExpenseReport.rdlc", datasource, reportParameters);
            return null;
        }

        public JsonResult GetUSPCentralAccountPaymentReportAsDataSource([DataSourceRequest] DataSourceRequest request, ReportSearchParameter model)
        {
            DataSourceResult deductionlist = _fmsReportService.GetUSPCentralAccountPaymentReportAsDataSource(request, model);
            return Json(deductionlist, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetUSPChallanReportAsDataSource([DataSourceRequest] DataSourceRequest request, ReportSearchParameter model)
        {
            DataSourceResult deductionlist = _fmsReportService.GetUSPChallanReportAsDataSource(request, model);
            return Json(deductionlist, JsonRequestBehavior.AllowGet);
        }

        public ActionResult DownloadChallanReceiptReport(string fycode, int departmentid, DateTime sdate, DateTime edate)
        {
            var searchModel = new ReportSearchParameter { FinancialYearCode = fycode, DepartmentId = departmentid, StartDate = sdate, EndDate = edate, ReportTypeId = departmentid>1000 ? 1 : 0 };
            DataSourceRequest request = new DataSourceRequest();
            //var _dept = _fmsReportService.GetAll<DepartmentMasterVM, DepartmentMaster>(x => x.DepartmentId == dId && x.IsActive == true).FirstOrDefault();

            ReportParameter Report_StartDate = new ReportParameter("ReportParameter_StartDate", sdate.ToString("dd-MM-yyyy"));
            ReportParameter Report_EndDate = new ReportParameter("ReportParameter_EndDate", edate.ToString("dd-MM-yyyy"));
            //ReportParameter Report_Department = new ReportParameter("RP_Department", "AUTHORITY");

            var _ReportList = _fmsReportService.GetUSPChallanReportAsDataSource(request, searchModel);
            ReportDataSource datasource = new ReportDataSource("ChallanReceiptDataSet", _ReportList.Data);

            ReportParameter[] reportParameters = new ReportParameter[] { Report_StartDate, Report_EndDate };
            DownloadReportPdf("ChallanReport.rdlc", datasource, reportParameters);
            return null;
        }

        public ActionResult Deduction()
        {
            return View();
        }

        public JsonResult GetUSPDeductionReportAsDataSource([DataSourceRequest] DataSourceRequest request, TaxReportVM model)
        {
            DataSourceResult deductionlist = _fmsReportService.GetUSPDeductionReportAsDataSource(request, model);
            return Json(deductionlist, JsonRequestBehavior.AllowGet);
        }

        public ActionResult DownloadPaymentDeduction(int? divisionId, DateTime sdate, DateTime edate, int? taxTypeId)
        {
            //DataSourceRequest request = new DataSourceRequest();
            //DataSourceResult _DeductionReport = _fmsReportService.GetUSPPaymentDeductionReportAsDataSource(request, reportSearchParameter);
            //var _DeductionReportList = (List<USPPaymentDeductionReportVM>)_DeductionReport.Data;
            ////_ReportFilePath = rdlcFolderPath + "PaymentDeductionReport.rdlc";
            ////_ReportDatasource = new ReportDataSource("USPPaymentDeductionReportDataSet", _DeductionReportList);

            var searchModel = new ReportSearchParameter { DivisionId = divisionId, LedgerDate = sdate, EndDate = edate, DeductionTypeId=taxTypeId };
            DataSourceRequest request = new DataSourceRequest();
            
            ReportParameter Report_StartDate = new ReportParameter("ReportParameter_StartDate", sdate.ToString("dd-MM-yyyy"));
            ReportParameter Report_EndDate = new ReportParameter("ReportParameter_EndDate", edate.ToString("dd-MM-yyyy"));

            var _ReportList = _fmsReportService.GetUSPPaymentDeductionReportAsDataSource(request, searchModel);
            ReportDataSource datasource = new ReportDataSource("USPDeductionReportDataSet", _ReportList.Data);

            ReportParameter[] reportParameters = new ReportParameter[] { Report_StartDate, Report_EndDate };
            DownloadReportPdf("DeductionReport.rdlc", datasource, reportParameters);
            return null;
        }

        public ActionResult DownloadCashVoucher(int? vouchercode)
        {
            var searchModel = new CashVoucherViewModel { VoucherCode = vouchercode.Value };
            DataSourceRequest request = new DataSourceRequest();

            var _ReportList = _fMSCashVoucherService.GetCashVoucherDetailAsDataSource(request, searchModel);
            ReportDataSource datasource = new ReportDataSource("CashReportDataSet", _ReportList.Data);

            DownloadReportPdf("CashVoucherReport.rdlc", datasource, null);
            return null;
        }

        public ActionResult DownloadReceiptChallan(int id)
        {
            var _challan = new ReceiptChallanViewModel { Id = id };
            DataSourceRequest request = new DataSourceRequest();

            DataSourceResult _ReceiptChallan = _fmsReportService.GetReceiptChallanDetailAsDataSource(request, _challan);
            ReportDataSource datasource = new ReportDataSource("CashReportDataSet", _ReceiptChallan.Data);
            //var _challanId = _ReceiptChallan.Data[0].Id;
            DownloadRdlcReportPdf("NoidaChallan","ChallanPrint.rdlc", datasource, null);
            return null;
        }

        public ActionResult DownloadJalDivisionalReceiptReport(int? divisionId,int? receiptId, DateTime startdate, DateTime enddate)
        {
            var _rspm = new ReportSearchParameter { DivisionId = divisionId, ReceiptHeadId = receiptId, StartDate=startdate, EndDate=enddate };
            DataSourceRequest request = new DataSourceRequest();
            ReportParameter Report_StartDate = new ReportParameter("ReportParameter_StartDate", startdate.ToString("dd-MM-yyyy"));
            ReportParameter Report_EndDate = new ReportParameter("ReportParameter_EndDate", enddate.ToString("dd-MM-yyyy"));

            DataSourceResult _ReceiptReport = _fmsReportService.GetJalDivisionalReceiptReportAsDataSource(request, _rspm);
            ReportDataSource datasource = new ReportDataSource("CashReportDataSet", _ReceiptReport.Data);

            ReportParameter[] reportParameters = new ReportParameter[] { Report_StartDate, Report_EndDate };
            DownloadRdlcReportPdf("JalReceiptReport","JalDivisionalReceiptReport.rdlc", datasource, reportParameters);
            return null;
        }

        public ActionResult DownloadJalReceiptDetailReport(int? divisionId, int? receiptId, DateTime startdate, DateTime enddate)
        {
            var _rspm = new ReportSearchParameter { DivisionId = divisionId, ReceiptHeadId = receiptId, StartDate = startdate, EndDate = enddate };
            DataSourceRequest request = new DataSourceRequest();
            ReportParameter Report_StartDate = new ReportParameter("ReportParameter_StartDate", startdate.ToString("dd-MM-yyyy"));
            ReportParameter Report_EndDate = new ReportParameter("ReportParameter_EndDate", enddate.ToString("dd-MM-yyyy"));

            DataSourceResult _ReceiptReport = _fmsReportService.GetJalReceiptDetailReportAsDataSource(request, _rspm);
            ReportDataSource datasource = new ReportDataSource("CashReportDataSet", _ReceiptReport.Data);

            ReportParameter[] reportParameters = new ReportParameter[] { Report_StartDate, Report_EndDate };
            DownloadRdlcReportPdf("JalReceiptDetails","JalReceiptDetailReport.rdlc", datasource, reportParameters);
            return null;
        }

        public ActionResult JalReceipt()
        {
            return View();
        }

        public ActionResult GetJalReceiptReport(ReportSearchParameter rspm)
        {
            if (ModelState.IsValid)
            {
                ViewBag.PageName = "Jal Receipt"; //ReportName.ReceiptReport;
                ViewBag.PageUrl = "JalReceipt"; //ReportName.ReceiptReport.Replace(" ", "");// Page Url
                if (rspm.ReportTypeId == FMSConstant.REPORT_TYPE_ALL) 
                {
                    //var searchModel = new ReportSearchParameter { FinancialYearCode = fycode, DepartmentId = departmentid, StartDate = sdate, EndDate = edate, ReportTypeId = departmentid > 1000 ? 1 : 0 };
                    //DataSourceRequest request = new DataSourceRequest();
                    ////var _dept = _fmsReportService.GetAll<DepartmentMasterVM, DepartmentMaster>(x => x.DepartmentId == dId && x.IsActive == true).FirstOrDefault();

                    //ReportParameter Report_StartDate = new ReportParameter("ReportParameter_StartDate", sdate.ToString("dd-MM-yyyy"));
                    //ReportParameter Report_EndDate = new ReportParameter("ReportParameter_EndDate", edate.ToString("dd-MM-yyyy"));
                    ////ReportParameter Report_Department = new ReportParameter("RP_Department", "AUTHORITY");

                    //var _ReportList = _fmsReportService.GetUSPChallanReportAsDataSource(request, searchModel);
                    //ReportDataSource datasource = new ReportDataSource("ChallanReceiptDataSet", _ReportList.Data);

                    //ReportParameter[] reportParameters = new ReportParameter[] { Report_StartDate, Report_EndDate };
                    //DownloadReportPdf("ChallanReport.rdlc", datasource, reportParameters);


                    //return GetReceiptSummaryReport(reportSearchParameter);
                    if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
                    {
                        string reportPath = rdlcFolderPath + "ChallanReport.rdlc";
                        //var searchModel = new ReportSearchParameter { FinancialYearCode = fycode, DepartmentId = departmentid, StartDate = sdate, EndDate = edate, ReportTypeId = departmentid > 1000 ? 1 : 0 };
                        rspm.ReportTypeId = rspm.DivisionId != null ? 1 : 0;
                        rspm.DepartmentId = rspm.DivisionId;
                        DataSourceRequest request = new DataSourceRequest();
                        ReportParameter Report_StartDate = new ReportParameter("ReportParameter_StartDate", rspm.StartDate.Value.ToString("dd-MM-yyyy"));
                        ReportParameter Report_EndDate = new ReportParameter("ReportParameter_EndDate", rspm.EndDate.Value.ToString("dd-MM-yyyy"));
                        var _ReportList = _fmsReportService.GetUSPChallanReportAsDataSource(request, rspm);
                        ReportDataSource datasource = new ReportDataSource("ChallanReceiptDataSet", _ReportList.Data);


                        //DataSourceResult _ReceiptReport = _fmsReportService.GetJalDivisionalReceiptReportAsDataSource(request, rspm);
                        //ReportDataSource datasource = new ReportDataSource("JalDivisionalReceiptReportDataSet", _ReceiptReport.Data);

                        ReportParameter[] reportParameters = new ReportParameter[] { Report_StartDate, Report_EndDate };
                        return ReportViewer(reportPath, datasource, reportParameters);
                    }
                    return null;
                }
                else if (rspm.ReportTypeId == FMSConstant.REPORT_TYPE_GROUP) // group by 'Code'
                {
                    //return GetReceiptSummaryReport(reportSearchParameter);
                    if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
                    {
                        string reportPath = rdlcFolderPath + "JalDivisionalReceiptReport.rdlc";
                        //var _rspm = new ReportSearchParameter { DivisionId = divisionId, ReceiptHeadId = receiptId, StartDate = startdate, EndDate = enddate };
                        DataSourceRequest request = new DataSourceRequest();
                        ReportParameter Report_StartDate = new ReportParameter("ReportParameter_StartDate", rspm.StartDate.Value.ToString("dd-MM-yyyy"));
                        ReportParameter Report_EndDate = new ReportParameter("ReportParameter_EndDate", rspm.EndDate.Value.ToString("dd-MM-yyyy"));

                        DataSourceResult _ReceiptReport = _fmsReportService.GetJalDivisionalReceiptReportAsDataSource(request, rspm);
                        ReportDataSource datasource = new ReportDataSource("JalDivisionalReceiptReportDataSet", _ReceiptReport.Data);

                        ReportParameter[] reportParameters = new ReportParameter[] { Report_StartDate, Report_EndDate };
                        return ReportViewer(reportPath, datasource, reportParameters);
                    }
                    return null;
                }
                else
                {
                    //return GetReceiptReport(rspm);
                    string reportPath = rdlcFolderPath + "JalReceiptDetailReport.rdlc";
                    DataSourceRequest request = new DataSourceRequest();
                    ReportParameter Report_StartDate = new ReportParameter("ReportParameter_StartDate", rspm.StartDate.Value.ToString("dd-MM-yyyy"));
                    ReportParameter Report_EndDate = new ReportParameter("ReportParameter_EndDate", rspm.EndDate.Value.ToString("dd-MM-yyyy"));

                    DataSourceResult _ReceiptReport = _fmsReportService.GetJalReceiptDetailReportAsDataSource(request, rspm);
                    ReportDataSource datasource = new ReportDataSource("JalReceiptDetailReportDataSet", _ReceiptReport.Data);

                    ReportParameter[] reportParameters = new ReportParameter[] { Report_StartDate, Report_EndDate };
                    return ReportViewer(reportPath, datasource, reportParameters);
                }
            }
            else
                return View("ReceiptReport", rspm);
        }

        public ActionResult LandAcquisition()
        {
            return View();
        }

        public ActionResult LandAcquisitionReportSearch(ReportSearchParameter searchParameter)
        {
            if (ModelState.IsValid)
            {
                ViewBag.PageName = "Land Acquisition";        
                ViewBag.PageUrl = "LandAcquisition";// Page Url
                //searchParameter.FinancialYearCode = "2023-24";
                ReportParameter ReportParameter_FinancialYearCode = new ReportParameter("ReportParameter_FinancialYearCode", searchParameter.FinancialYearCode.ToString());
                ReportParameter ReportParameter_StartDate = new ReportParameter("ReportParameter_StartDate", searchParameter.StartDate.Value.ToString("dd-MM-yyyy"));
                ReportParameter ReportParameter_EndDate = new ReportParameter("ReportParameter_EndDate", searchParameter.EndDate.Value.ToString("dd-MM-yyyy"));
                ReportParameter[] _ReportParameters = new ReportParameter[] { ReportParameter_StartDate, ReportParameter_EndDate, ReportParameter_FinancialYearCode };
                DataSourceRequest request = new DataSourceRequest();

                if (searchParameter.ReportTypeId == 1)
                {
                    string reportPath = rdlcFolderPath + "LandChecklistReport.rdlc";
                    DataSourceResult _checklist = _fmsReportService.USPLandChecklistReport(request, searchParameter);
                    ReportDataSource datasource = new ReportDataSource("LandChecklistReportDataSet", _checklist.Data);
                    return ReportViewer(reportPath, datasource, _ReportParameters);
                }
                else
                {
                    string reportPath = rdlcFolderPath + "LandChecklistSummaryReport.rdlc";
                    DataSourceResult _checklistSummary = _fmsReportService.USPLandChecklistSummaryReport(request, searchParameter);
                    ReportDataSource datasource = new ReportDataSource("LandChecklistSummaryDataSet", _checklistSummary.Data);
                    return ReportViewer(reportPath, datasource, _ReportParameters);
                }
            }
            else
                return View("LandAcquisition", searchParameter);
        }

        public ActionResult CAReceipt()
        {
            return View();
        }

        public ActionResult CAReceiptDetail(ReportSearchParameter rpm)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                DataSourceRequest request = new DataSourceRequest();
                string reportPath = rdlcFolderPath + "CAReceiptReport.rdlc";
               
                DataSourceResult _receipt = _fmsReportService.USPReceiptDetailReportAsDataSource(request, rpm);

                ReportParameter RP_FinancialYear = new ReportParameter("ReportParameter_FinancialYear", rpm.FinancialYearCode);
                ReportParameter RP_DepartmentName = new ReportParameter("ReportParameter_DepartmentName", rpm.DepartmentName);

                ReportDataSource datasource = new ReportDataSource("ReceiptDetailReportDataSet", _receipt.Data);
                ReportParameter[] reportParameters = new ReportParameter[] { RP_FinancialYear, RP_DepartmentName };

                return ReportViewer(reportPath, datasource, null);
            }
            return null;
        }

        public ActionResult DownloadReceiptDetailReportForCAAsExcel(DateTime? startdate, DateTime? edate)
        {
            var _rspm = new ReportSearchParameter { StartDate = startdate, EndDate = edate, ReportTypeId=1 };
            DataSourceRequest request = new DataSourceRequest();
            //ReportParameter Report_StartDate = new ReportParameter("ReportParameter_StartDate", startdate.ToString("dd-MM-yyyy"));
            //ReportParameter Report_EndDate = new ReportParameter("ReportParameter_EndDate", enddate.ToString("dd-MM-yyyy"));

            DataSourceResult _ReceiptReport = _fmsReportService.USPReceiptDetailReportAsDataSource(request, _rspm);
            ReportDataSource datasource = new ReportDataSource("ReceiptDetailReportDataSet", _ReceiptReport.Data);

            //ReportParameter[] reportParameters = new ReportParameter[] { Report_StartDate, Report_EndDate };
            DownloadRdlcReportPdf("JalReceiptDetails", "JalReceiptDetailReport.rdlc", datasource, null);
            return null;
        }

        public ActionResult MCLR()
        {
            return View();
        }

        public JsonResult GetMCLRReportAsDataSource([DataSourceRequest] DataSourceRequest request, ReportSearchParameter model)
        {
            DataSourceResult data = _fmsReportService.GetMCLRReportAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GSTMaster()
        {
            return View();
        }
        public JsonResult GetGSTMasterReportAsDataSource([DataSourceRequest] DataSourceRequest request, ReportSearchParameter model)
        {
            DataSourceResult data = _fmsReportService.GetGSTMasterReportAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult DownloadChallanReceiptByChallanId(int? id)
        {
            if(id != null && id > 0)
            {
                var _ReceiptVM = new ReceiptChallanReportVM
                {
                    ReceiptIncomeId = id
                };
                var _ReceiptList = new List<ReceiptChallanReportVM>();
                _ReceiptVM = _fmsReportService.GetChallanReceiptIncomeByChallanId(_ReceiptVM);
                _ReceiptList.Add(_ReceiptVM);
                var _ReceiptTransVM = new ReceiptChallanTransReportVM
                {
                    ReceiptIncomeId = id
                };

                List<ReceiptChallanTransReportVM> _ReceiptTransList = _fmsReportService.GetChallanReceiptIncomeDetailsByChallanId(_ReceiptTransVM);

                ReportDataSource _ReceiptIncome = new ReportDataSource("ReceiptIncomeReportDataSet", _ReceiptList);
                ReportDataSource _ReceiptIncomeDetail = new ReportDataSource("ReceiptIncomeDetailReportDataSet", _ReceiptTransList);

                try
                {
                    Warning[] warnings;
                    string[] streamIds;
                    string mimeType = string.Empty;
                    string encoding = string.Empty;
                    string extension = string.Empty;
                    ReportViewer viewer = new ReportViewer();
                    viewer.LocalReport.Refresh();
                    var ReportPath = Server.MapPath(@"\Reports\") + "ChallanReceipt.rdlc";
                    viewer.LocalReport.ReportPath = ReportPath;
                    viewer.LocalReport.DataSources.Add(_ReceiptIncome);
                    viewer.LocalReport.DataSources.Add(_ReceiptIncomeDetail);
                    viewer.LocalReport.EnableHyperlinks = true;

                    byte[] bytes = viewer.LocalReport.Render("PDF", null, out mimeType, out encoding, out extension, out streamIds, out warnings);

                    ////Download File
                    HttpContext.Response.Buffer = true;
                    HttpContext.Response.Clear();
                    HttpContext.Response.ContentType = mimeType;
                    HttpContext.Response.AddHeader("content-disposition", "attachment; filename= " + "Receipt-" + _ReceiptVM.ChallanId + ".pdf");
                    HttpContext.Response.OutputStream.Write(bytes, 0, bytes.Length); // create the file  
                    HttpContext.Response.Flush(); // send it to the client to download 
                    HttpContext.Response.End();
                }
                catch (Exception ex)
                {
                    throw (ex);
                }
                return null;
            }
            return null;
        }



        public System.Web.Mvc.ActionResult BankStatement()
        {
            return View();
        }

        public System.Web.Mvc.ActionResult BankChallanStatementReport(ReportSearchParameter rpm)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                ViewBag.PageName = "Bank Statement";
                ViewBag.PageUrl = "BankStatement";
                DataSourceRequest request = new DataSourceRequest();
                string _ReportPath = string.Empty;
                string _ReportDataSet = string.Empty;

                _ReportPath = rdlcFolderPath + (rpm.ReportTypeId == 1 ? "BankChallanStatementDetailReport.rdlc" : "BankChallanStatementSummaryReport.rdlc");
                _ReportDataSet = rpm.ReportTypeId == 1 ? "BankChallanStatementDetailReportDataSet" : "BankChallanStatementSummaryReportDataSet";

                ReportParameter RP_StartDate = new ReportParameter("ReportParameter_StartDate", rpm.StartDate.Value.ToString("dd-MM-yyyy"));
                ReportParameter RP_EndDate = new ReportParameter("ReportParameter_EndDate", rpm.EndDate.Value.ToString("dd-MM-yyyy"));
                ReportParameter RP_BankName = new ReportParameter("ReportParameter_BankName", rpm.BankName);
                ReportParameter RP_AccountNo = new ReportParameter("ReportParameter_AccountNo", rpm.AccountHeadName);

                DataSourceResult _receipt = _fmsReportService.USPBankChallanStatementReportAsDataSource(request, rpm);
                
                ReportDataSource datasource = new ReportDataSource(_ReportDataSet, _receipt.Data);
                ReportParameter[] reportParameters = new ReportParameter[] { RP_StartDate, RP_EndDate, RP_BankName, RP_AccountNo };

                return ReportViewer(_ReportPath, datasource, reportParameters);
            }
            return null;
        }

        public System.Web.Mvc.ActionResult ReceiptAmount()
        {
            return View();
        }

        public System.Web.Mvc.ActionResult ReceiptReportByAmount(NST.Noida.ERP.FMS.ViewModel.ReportSearchParameter rpm)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath))
            {
                ViewBag.PageName = "Receipt Amount";
                ViewBag.PageUrl = "ReceiptAmount";// Page Url
                DataSourceRequest request = new DataSourceRequest();
                string _ReportPath = rdlcFolderPath + "ReceiptByAmountReport.rdlc";
                string _ReportDataSet = "ReceiptAmountReportDataSet";

                DataSourceResult _result = _fmsReportService.USPReceiptByAmountReportAsDataSource(request, rpm);

                DataSourceResult _result1 = _fmsReportService.USPReceiptDetailReportByAmountAsDataSource(request, rpm);

                var _resultList = (List<USPReceiptAmountReportVM>)_result.Data;
                var _maxAmount = rpm.MaxAmount > 0 ? rpm.MaxAmount : _resultList.OrderByDescending(o => o.ReceiptAmount).FirstOrDefault().ReceiptAmount;

                ReportParameter RP_StartDate = new ReportParameter("ReportParameter_StartDate", rpm.StartDate.Value.ToString("dd-MM-yyyy"));
                ReportParameter RP_EndDate = new ReportParameter("ReportParameter_EndDate", rpm.EndDate.Value.ToString("dd-MM-yyyy"));
                ReportParameter RP_MinAmount = new ReportParameter("ReportParameter_MinAmount", rpm.MinAmount.Value.ToString());
                ReportParameter RP_MaxAmount = new ReportParameter("ReportParameter_MaxAmount", _maxAmount.ToString());

                ReportDataSource datasource = new ReportDataSource(_ReportDataSet, _result.Data);
                ReportParameter[] reportParameters = new ReportParameter[] { RP_StartDate, RP_EndDate, RP_MinAmount, RP_MaxAmount };

                return ReportViewer(_ReportPath, datasource, reportParameters);
            }
                
            return null;
        }
        public System.Web.Mvc.ActionResult CashPayment()
        {
            return View();
        }

        public ActionResult CashPaymentReportSearch(ReportSearchParameter rspmodel)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath) && rspmodel != null)
            {
                ViewBag.PageName = "Cash Payment Report";
                ViewBag.PageUrl = "CashPayment";
                DataSourceRequest request = new DataSourceRequest();
                if (rspmodel.ReportTypeId == 2)
                {
                    string reportPath = rdlcFolderPath + "OneDayCashPaymentReport.rdlc";
                    rspmodel.VoucherDate = rspmodel.StartDate;
                    List<USPOneDayCashPaymentReportVM> result = _fmsReportService.USPOneDayCashPaymentReport(rspmodel);

                    List<USPOneDayCashPaymentReportVM> resultdata = new List<USPOneDayCashPaymentReportVM>();

                    var _creditdata = result.Where(x => x.Credit > 0).ToList();
                    var _debitdata = result.Where(x => x.Debit > 0).ToList();
                    resultdata.AddRange(_creditdata);
                    resultdata.AddRange(_debitdata);
                    var _openingBalance = result.FirstOrDefault().OpeningBalance;
                    var _closingBalance = result.FirstOrDefault().ClosingBalance;
                    
                    for(int i=0; i<resultdata.Count; i++)
                    {
                        var credit = resultdata[i].Credit==null ? 0 : resultdata[i].Credit;
                        var debit = resultdata[i].Debit == null ? 0 : resultdata[i].Debit;
                       
                        if (i == 0)
                        {
                            resultdata[i].OpeningBalance = _openingBalance;
                            resultdata[i].ClosingBalance = _openingBalance + credit - debit;
                            resultdata[i].Balance = _openingBalance + credit - debit;

                            _closingBalance = _openingBalance + credit - debit;
                        }
                        else
                        {
                            resultdata[i].OpeningBalance = resultdata[i - 1].ClosingBalance;
                            resultdata[i].ClosingBalance = resultdata[i - 1].ClosingBalance + credit - debit;
                            resultdata[i].Balance = resultdata[i-1].Balance + credit - debit;

                            _closingBalance = resultdata[i - 1].Balance + credit - debit; // resultdata[i].ClosingBalance;
                        }
                    }

                    ReportParameter ReportParameter_VoucherDate = new ReportParameter("ReportParameter_VoucherDate", rspmodel.VoucherDate.Value.ToString("dd-MM-yyyy"));
                    ReportParameter ReportParameter_OpeningBalance = new ReportParameter("ReportParameter_OpeningBalance", _openingBalance.ToString());
                    ReportParameter ReportParameter_ClosingBalance = new ReportParameter("ReportParameter_ClosingBalance", _closingBalance.ToString());

                    ReportDataSource datasource = new ReportDataSource("OneDayCashPaymentReportDataSet", resultdata);
                    ReportParameter[] reportParameters = new ReportParameter[] { ReportParameter_VoucherDate, ReportParameter_OpeningBalance, ReportParameter_ClosingBalance };

                    return ReportViewer(reportPath, datasource, reportParameters);
                }
                else
                {
                    string reportPath = rdlcFolderPath + "CashPaymentStatement.rdlc";
                    DataSourceResult _receipt = _fmsReportService.CashPaymentStatementReport(request, rspmodel);

                    var _result = (List<CashPaymentReportVM>)_receipt.Data;
                    var _openingBalance = _result.FirstOrDefault().OpeningBalance;
                    var _closingBalance = _result.OrderByDescending(o => o.VoucherCode).FirstOrDefault().ClosingBalance;

                    ReportParameter ReportParameter_FinancialYear = new ReportParameter("ReportParameter_FinancialYearCode", rspmodel.FinancialYearCode);
                    ReportParameter ReportParameter_StartDate = new ReportParameter("ReportParameter_StartDate", rspmodel.StartDate.Value.ToString("dd-MM-yyyy"));
                    ReportParameter ReportParameter_EndDate = new ReportParameter("ReportParameter_EndDate", rspmodel.EndDate.Value.ToString("dd-MM-yyyy"));
                    ReportParameter ReportParameter_OpeningBalance = new ReportParameter("ReportParameter_OpeningBalance", _openingBalance.ToString());
                    ReportParameter ReportParameter_ClosingBalance = new ReportParameter("ReportParameter_ClosingBalance", _closingBalance.ToString());

                    ReportDataSource datasource = new ReportDataSource("CashPaymentReportDataSet", _receipt.Data);
                    ReportParameter[] reportParameters = new ReportParameter[] { ReportParameter_FinancialYear, ReportParameter_StartDate, ReportParameter_EndDate, ReportParameter_OpeningBalance, ReportParameter_ClosingBalance };

                    return ReportViewer(reportPath, datasource, reportParameters);
                }
            }
            
            return null;
        }

        public ActionResult PaymentSummary()
        {
            return View();
        }

        public ActionResult PaymentSummaryReportSearch(ReportSearchParameter rsp)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath))
            {
                ViewBag.PageName = "Payment Summary";
                ViewBag.PageUrl = "PaymentSummary";
                DataSourceRequest request = new DataSourceRequest();
                string _ReportPath = rdlcFolderPath + (rsp.ReportTypeId == 1 ? "PaymentSummary.rdlc" : "DivisionalPaymentReport.rdlc");
                string _ReportDataSet = rsp.ReportTypeId == 1 ? "PaymentSummaryDataSet" : "DivisionalPaymentReportDataSet";
                if(rsp.ReportTypeId == 1)
                {
                    _ReportPath = rdlcFolderPath + "PaymentSummary.rdlc";
                    _ReportDataSet = "PaymentSummaryDataSet";
                }
                else if (rsp.ReportTypeId == 2)
                {
                    _ReportPath = rdlcFolderPath + "DivisionalPaymentReport.rdlc";
                    _ReportDataSet = "DivisionalPaymentReportDataSet";
                }
                else if (rsp.ReportTypeId == 3)
                {
                    _ReportPath = rdlcFolderPath + "BudgetTypePaymentReport.rdlc";
                    _ReportDataSet = "BudgetTypePaymentReportDataSet";
                }
                else if (rsp.ReportTypeId == 4)
                {
                    _ReportPath = rdlcFolderPath + "DivisionalBudgetTypeWorkCodePaymentReport.rdlc";
                    _ReportDataSet = "DivisionalBudgetTypeWorkCodePaymentDataSet";
                }
                else if (rsp.ReportTypeId == 5)
                {
                    _ReportPath = rdlcFolderPath + "DivisionalBudgetTypePaymentReport.rdlc";
                    _ReportDataSet = "DivisionalBudgetTypePaymentDataSet";
                }
                else if (rsp.ReportTypeId == 6)
                {
                    _ReportPath = rdlcFolderPath + "BudgetTypeDivisionalPaymentReport.rdlc";
                    _ReportDataSet = "BudgetTypeDivisionalPaymentDataSet";
                }
                else if (rsp.ReportTypeId == 7) //rtgs summary
                {
                    _ReportPath = rdlcFolderPath + "RTGSSummaryReport.rdlc";
                    _ReportDataSet = "RTGSSummaryReportDataSet";
                }
                else if (rsp.ReportTypeId == 8) //cheque summary
                {
                    _ReportPath = rdlcFolderPath + "ChequeSummaryReport.rdlc";
                    _ReportDataSet = "ChequeSummaryReportDataSet";
                }

                DataSourceResult _result = new DataSourceResult();
                if(rsp.ReportTypeId == 1)
                {
                    _result = _fmsReportService.GST_TDSPaymentReportAsDataSource(request, rsp);
                }
                else if (rsp.ReportTypeId == 2)
                {
                    _result = _fmsReportService.USP_DivisionalPaymentReportAsDataSource(request, rsp);
                }
                else if (rsp.ReportTypeId == 3)
                {
                    _result = _fmsReportService.USP_BudgetTypePaymentReportAsDataSource(request, rsp);
                }
                else if (rsp.ReportTypeId == 4)
                {
                    _result = _fmsReportService.USP_DivisionalWorkCodeBudgetTypePaymentAsDataSource(request, rsp);
                }
                else if (rsp.ReportTypeId == 5)
                {
                    _result = _fmsReportService.USP_DivisionalBudgetTypePaymentAsDataSource(request, rsp);
                }
                else if (rsp.ReportTypeId == 6)
                {
                    _result = _fmsReportService.USP_DivisionalBudgetTypePaymentAsDataSource(request, rsp);
                }
                else if (rsp.ReportTypeId == 7)//rtgs summary
                {
                    _result = _fmsReportService.USP_RTGSSummaryReportAsDataSource(request, rsp);
                }
                else if (rsp.ReportTypeId == 8)//cheque summary
                {
                    _result = _fmsReportService.USP_ChequeSummaryReportAsDataSource(request, rsp);
                }

                //DataSourceResult _result1 = _fmsReportService.GST_TDSPaymentReportAsDataSource(request, rsp);
                //DataSourceResult _result2 = _fmsReportService.USP_DivisionalPaymentReportAsDataSource(request, rsp);

                ReportParameter RP_StartDate = new ReportParameter("ReportParameter_StartDate", rsp.StartDate.Value.ToString("dd-MM-yyyy"));
                ReportParameter RP_EndDate = new ReportParameter("ReportParameter_EndDate", rsp.EndDate.Value.ToString("dd-MM-yyyy"));
                ReportParameter RP_Division = new ReportParameter("ReportParameter_Division", rsp.Division);
                ReportParameter RP_FinancialYear = new ReportParameter("ReportParameter_FinancialYear", rsp.FinancialYearCode);

                ReportDataSource datasource = new ReportDataSource(_ReportDataSet, _result.Data);
                ReportParameter[] reportParameters = new ReportParameter[] { RP_StartDate, RP_EndDate, RP_Division, RP_FinancialYear };

                return ReportViewer(_ReportPath, datasource, reportParameters);
            }

            return null;
        }


        public ActionResult RTGSInformation()
        {
            return View();
        }

        public ActionResult PaymentPendency()
        {
            return View();
        }

        public JsonResult GetRTGSInformationReportAsDataSource([DataSourceRequest] DataSourceRequest request, ReportSearchParameter model)
        {
            DataSourceResult data = _fmsReportService.GetRTGSInformationReportAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPaymentPendencyReportAsDataSource([DataSourceRequest] DataSourceRequest request, ReportSearchParameter model)
        {
            DataSourceResult data = _fmsReportService.GetPaymentPendencyReportAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ProjectPayment()
        {
            return View();
        }
        public JsonResult GetProjectPaymentReportAsDataSource([DataSourceRequest] DataSourceRequest request, ReportSearchParameter model)
        {
            DataSourceResult data = _fmsReportService.GetProjectPaymentReportAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetWorkSupplyOrderPaymentReportAsDataSource([DataSourceRequest] DataSourceRequest request, ReportSearchParameter model)
        {
            DataSourceResult data = _fmsReportService.GetWorkSupplyOrderPaymentReportAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ProjectPaymentSummaryReport(ReportSearchParameter rsp)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath))
            {
                ViewBag.PageName = "Project Payment";
                ViewBag.PageUrl = "ProjectPayment";
                DataSourceRequest request = new DataSourceRequest();
                string _ReportPath = rdlcFolderPath +  "ProjectPaymentSummaryReport.rdlc";
                string _ProjectPaymentSummaryReportDataSet = "ProjectPaymentSummaryReportDataSet";

                DataSourceResult _result = _fmsReportService.GetProjectPaymentReportAsDataSource(request, rsp);
               
                ReportParameter ReportParameter_Division = new ReportParameter("ReportParameter_Division", rsp.Division);
                ReportParameter ReportParameter_WorkCode = new ReportParameter("ReportParameter_WorkCode", rsp.WorkCodeName);
                ReportParameter ReportParameter_PartyName = new ReportParameter("ReportParameter_PartyName", rsp.PartyName);
               
                ReportDataSource datasource = new ReportDataSource(_ProjectPaymentSummaryReportDataSet, _result.Data);
                ReportParameter[] reportParameters = new ReportParameter[] { ReportParameter_Division, ReportParameter_WorkCode, ReportParameter_PartyName };

                return ReportViewer(_ReportPath, datasource, reportParameters);
            }

            return null;
        }

        public ActionResult RTGS()
        {
            return View();
        }

        public JsonResult SaveRTGSDispatchedPayment(RTGSDispatchMasterVM model)
        {
            model = _fmsReportService.SaveRTGSDispatchedPayment(model);
            return Json(model,JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetRTGSDispatchPayment(RTGSDispatchMasterVM model)
        {
            model = _fmsReportService.GetRTGSDispatchPayment(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public ActionResult DownloadRTGSPayment(NST.Noida.ERP.FMS.ViewModel.ReportSearchParameter rpm)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath))
            {
                ViewBag.PageName = "RTGS PAYMENT";
                ViewBag.PageUrl = "RTGS";// Page Url
                DataSourceRequest request = new DataSourceRequest();
                string _ReportPath = rdlcFolderPath + "RTGSDispatchReport.rdlc";
                string _ApproverI = "CFAO";
                string _ApproverII = "FC";
                var _resultset1 = new List<RTGSDispatchMasterVM>();
                RTGSDispatchMasterVM _rtgsResult = _fmsReportService.GetRTGSDispatchPayment(new RTGSDispatchMasterVM { Id=rpm.Id });
                _resultset1.Add(_rtgsResult);
                _ApproverI = _rtgsResult.ChequeAmount > 10000000 ? "CFAO" : "FAO";
                _ApproverII = _rtgsResult.ChequeAmount > 10000000 ? "FC" : "CFAO";
                var _dispatchDate = _rtgsResult.DispatchDate == null ? DateTime.Now.ToString("dd-MM-yyyy") : _rtgsResult.DispatchDate.Value.ToString("dd-MM-yyyy");

                rpm.LockRefId = rpm.Id;
                DataSourceResult _PaymentList = _fmsReportService.GetRTGSInformationReportAsDataSource(request, rpm);
                var _resultset2 = (List<USP_RTGSPaymentDetailVM>)_PaymentList.Data;

                foreach(var res in _resultset2)
                {
                    res.AmountInWords = Utility.ConvertNumberIntoWords((long)res.PyAmount);
                }

                ReportParameter RP_ChequeNo = new ReportParameter("ReportParameter_ChequeNo", _rtgsResult.ChequeNumber);
                ReportParameter RP_ChequeDate = new ReportParameter("ReportParameter_ChequeDate", _rtgsResult.ChequeDate.Value.ToString("dd-MM-yyyy"));
                ReportParameter RP_ChequeAmount = new ReportParameter("ReportParameter_ChequeAmount", _rtgsResult.ChequeAmount.Value.ToString());
                ReportParameter RP_AmountInWords = new ReportParameter("ReportParameter_AmountInWords", _rtgsResult.AmountInWords);
                ReportParameter RP_DispatchDate = new ReportParameter("ReportParameter_DispatchDate", _dispatchDate);
                ReportParameter RP_DispatchNo = new ReportParameter("ReportParameter_DispatchNo", _rtgsResult.DispatchNo.ToString());
                ReportParameter RP_BankClearanceDate = new ReportParameter("ReportParameter_BankClearanceDate", _rtgsResult.BankClearanceDate.Value.ToString("dd-MM-yyyy"));
                ReportParameter RP_ApproverI = new ReportParameter("ReportParameter_ApproverI", _ApproverI);
                ReportParameter RP_ApproverII = new ReportParameter("ReportParameter_ApproverII", _ApproverII);

                ReportParameter[] reportParameters = new ReportParameter[] { RP_ChequeNo, RP_ChequeDate, RP_ChequeAmount, RP_AmountInWords, RP_DispatchDate, RP_DispatchNo, RP_BankClearanceDate, RP_ApproverI, RP_ApproverII };

                ReportDataSource datasource1 = new ReportDataSource("RTGSDispatchDataSet", _resultset1);
                ReportDataSource datasource2 = new ReportDataSource("RTGSPaymentListDataSet", _resultset2);
                ReportDataSource[] datasource = new ReportDataSource[] { datasource2 };

                return ReportViewer(_ReportPath, datasource2, reportParameters);
                //return PaymentViewer(_ReportPath, datasource, reportParameters);
            }

            return null;
        }

        public ActionResult Outsource()
        {
            return View();
        }

        public ActionResult DownloadOutsourcePayment(ReportSearchParameter rsp)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath))
            {
                ViewBag.PageName = "Outsource Payment";
                ViewBag.PageUrl = "Outsource";
                DataSourceRequest request = new DataSourceRequest();
                DataSourceResult _result = new DataSourceResult();
                string _ReportPath = rdlcFolderPath + "OutsourcePaymentSummaryReport.rdlc";
                string _ReportDataSet = "OutsourcePaymentSummaryDataSet";

                if(rsp.ReportTypeId == 1)
                {
                    _ReportPath = rdlcFolderPath + "OutsourcePaymentDetailReport.rdlc";
                    _ReportDataSet = "OutsourcePaymentReportDataSet";
                    _result = _fmsReportService.USP_OutsourcingPaymentReportAsDataSource(request, rsp);
                }
                else
                {
                    _ReportPath = rdlcFolderPath + "OutsourcePaymentSummaryReport.rdlc";
                    _ReportDataSet = "OutsourcePaymentSummaryDataSet";
                    _result = _fmsReportService.USP_OutsourcingPaymentSummaryReportAsDataSource(request, rsp);
                }

                ReportParameter ReportParameter_FinancialYear = new ReportParameter("ReportParameter_FinancialYear", rsp.FinancialYearCode);
                ReportParameter ReportParameter_Division = new ReportParameter("ReportParameter_Division", rsp.Division);
                ReportParameter ReportParameter_StartDate = new ReportParameter("ReportParameter_StartDate", rsp.StartDate.Value.ToString("dd-MM-yyyy"));
                ReportParameter ReportParameter_EndDate = new ReportParameter("ReportParameter_EndDate", rsp.EndDate.Value.ToString("dd-MM-yyyy"));

                ReportParameter[] reportParameters = new ReportParameter[] { ReportParameter_FinancialYear, ReportParameter_Division, ReportParameter_StartDate, ReportParameter_EndDate };

                ReportDataSource datasource = new ReportDataSource(_ReportDataSet, _result.Data);
                return ReportViewer(_ReportPath, datasource, reportParameters);
            }

            return null;
        }

        public ActionResult DownloadPartyInfoByPartyId(int? id)
        {
            if (id != null && id > 0)
            {
                try
                {
                    var _rdlcFile = "PartyInformation.rdlc";
                    var filename = string.Empty;
                    var _PartyVM = new PartyMasterVM { PartyId = id.Value };
                    var _PartyList = new List<PartyMasterVM>();
                    PartyMasterVM _party = _fmsReportService.GetPartyInformationDetailByPartyId(_PartyVM);
                    _PartyList.Add(_party);
                    filename = "Party_" + _party.PartyCode;
                    ReportDataSource _PartyDataSource = new ReportDataSource("PartyInfoDataSet", _PartyList);
                    ReportParameter _ReportParameter_PartyCode = new ReportParameter("ReportParameter_PartyCode", _party.PartyCode);
                    ReportParameter _ReportParameter_PartyName = new ReportParameter("ReportParameter_PartyName", _party.PartyName);
                    ReportParameter[] reportParameters = new ReportParameter[] { _ReportParameter_PartyCode, _ReportParameter_PartyName };

                    DownloadRdlcReportPdf(filename,_rdlcFile, _PartyDataSource,reportParameters);
                    return null;
                }
                catch (Exception ex)
                {
                    throw (ex);
                }
            }
            return null;
        }

        public ActionResult DownloadVoucherInvoiceDetailById(int? id)
        {
            if (id != null && id > 0)
            {
                try
                {
                    var _rdlcFile = "VoucherInvoiceDetail.rdlc";
                    var filename = string.Empty;
                    var _InvoiceVM = new VoucherInvoiceMasterVM { Id = id.Value };
                    var _InvoiceList = new List<VoucherInvoiceMasterVM>();
                    VoucherInvoiceMasterVM _invoice = _fmsReportService.GetVoucherInvoiceDetailById(_InvoiceVM);
                    _InvoiceList.Add(_invoice);
                    filename = "VoucherInvoice";// + _invoice.DivisionCode;
                    ReportDataSource _PartyDataSource = new ReportDataSource("VoucherInvoiceMasterDataSet", _InvoiceList);

                    ReportParameter _ReportParameter_InvoiceCode = new ReportParameter("ReportParameter_InvoiceCode", _invoice.InvoiceCode);
                    ReportParameter _ReportParameter_Division = new ReportParameter("ReportParameter_Division", _invoice.Division);
                    ReportParameter[] reportParameters = new ReportParameter[] { _ReportParameter_InvoiceCode, _ReportParameter_Division };

                    DownloadRdlcReportPdf(filename, _rdlcFile, _PartyDataSource, reportParameters);
                    return null;
                }
                catch (Exception ex)
                {
                    throw (ex);
                }
            }
            return null;
        }

        public ActionResult Security()
        {
            return View();
        }

        public ActionResult AdministrativeExpenseReport(ReportSearchParameter rsp)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath))
            {
                ViewBag.PageName = "Security Refund";
                ViewBag.PageUrl = "Security";
                DataSourceRequest request = new DataSourceRequest();
                string _ReportPath = rdlcFolderPath + (rsp.ReportTypeId == 1 ? "AdministrativeExpenseReport.rdlc" : "AdministrativeExpenseSummary.rdlc" );
                string _ReportDataSet = rsp.ReportTypeId == 1 ? "AdministrativeExpenseDataSet" : "AdministrativeExpenseSummaryDataSet";
                ReportDataSource datasource = null;
                if (rsp.ReportTypeId == 1)
                {
                    List<USP_AdministrativeExpenseReportVM> _result1 = _fmsReportService.GetUSPAdministrativeExpenseReport(rsp);
                    datasource = new ReportDataSource(_ReportDataSet, _result1);
                }
                else
                {
                    List<USP_AdministrativeExpenseSummaryReportVM> _result2 = _fmsReportService.GetUSPAdministrativeExpenseSummaryReport(rsp);
                    datasource = new ReportDataSource(_ReportDataSet, _result2);
                }
                
                ReportParameter ReportParameter_Division = new ReportParameter("ReportParameter_Division", rsp.Division);
                ReportParameter ReportParameter_Ledger = new ReportParameter("ReportParameter_LedgerName", rsp.LedgerName);
                ReportParameter ReportParameter_StartDate = new ReportParameter("ReportParameter_StartDate", rsp.StartDate.Value.ToString("dd-MM-yyyy"));
                ReportParameter ReportParameter_EndDate = new ReportParameter("ReportParameter_EndDate", rsp.EndDate.Value.ToString("dd-MM-yyyy"));

                //ReportDataSource datasource = new ReportDataSource(_ReportDataSet, _result2);
                ReportParameter[] reportParameters = new ReportParameter[] { ReportParameter_Division, ReportParameter_Ledger, ReportParameter_StartDate, ReportParameter_EndDate };

                return ReportViewer(_ReportPath, datasource, reportParameters);
            }

            return null;
        }

        public JsonResult GetAdministrativeExpenseReportAsDataSource([DataSourceRequest] DataSourceRequest request, ReportSearchParameter model)
        {
            DataSourceResult data = _fmsReportService.GetAdministrativeExpenseReportAsDataSource(request, model);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public ActionResult DownloadReversalPaymentDetail(int? voucherCode)
        {
            //VoucherReportViewModel _VoucherModel = _fmsReportService.GetPaymentReportDetailByVoucherCode(new VoucherReportViewModel { VoucherCode = voucherCode });
            VoucherReportViewModel _VoucherModel = _fmsReportService.GetReversePaymentReportDetailByVoucherCode(new VoucherReportViewModel { VoucherCode = voucherCode });

            string _ReportFile = string.Empty;
            
            _ReportFile = "PyReversalVoucherReport.rdlc";

            var _ContractBondVM = new List<ContractBondViewModel>();
            _ContractBondVM.Add(_VoucherModel.ContractBondVM);
            var _VoucherInvoiceList = new List<VoucherInvoiceReportVM>();
            _VoucherInvoiceList.Add(_VoucherModel.VoucherInvoiceVM);
            var _ReverseVoucherList = new List<ReVoucherReportVM>();
            _ReverseVoucherList.Add(_VoucherModel.ReverseVoucherVM);
            _ContractBondVM.Add(_VoucherModel.ContractBondVM);
            if (_VoucherModel.PyVoucherTransactionList == null)
            {
                var _paylist = new List<USP_PyVoucherTransactionVM>();
                _paylist.Add(new USP_PyVoucherTransactionVM());
                _VoucherModel.PyVoucherTransactionList = _paylist;
            }

            //ReportDataSource datasource1 = new ReportDataSource("ContractBondDataset", _ContractBondVM);
            ReportDataSource datasource2 = new ReportDataSource("VoucherPartyDataSet", _VoucherModel.PartyList);
            ReportDataSource datasource3 = new ReportDataSource("USP_ExTransactionDataSet", _VoucherModel.ExVoucherTransactionList);
            ReportDataSource datasource4 = new ReportDataSource("USP_PyTransactionDataSet", _VoucherModel.PyVoucherTransactionList);
            ReportDataSource datasource5 = new ReportDataSource("VoucherInvoiceDataSet", _VoucherInvoiceList);
            ReportDataSource datasource6 = new ReportDataSource("ReverseVoucherDataSet", _ReverseVoucherList);
            try
            {
                Warning[] warnings;
                string[] streamIds;
                string mimeType = string.Empty;
                string encoding = string.Empty;
                string extension = string.Empty;
                ReportViewer viewer = new ReportViewer();

                var ReportPath = Server.MapPath(@"\Reports\") + _ReportFile; //"VoucherDocument.rdlc";
                viewer.LocalReport.ReportPath = ReportPath;

                ReportParameter[] reportParams = new ReportParameter[3];
                reportParams[0] = new ReportParameter("ReportParameter_Division", _VoucherModel.VoucherInvoiceVM.Division);
                reportParams[1] = new ReportParameter("ReportParameter_VoucherNumber", _VoucherModel.VoucherInvoiceVM.ReVoucherNo);
                reportParams[2] = new ReportParameter("ReportParameter_VoucherDate", _VoucherModel.VoucherInvoiceVM.ExVoucherDate.Value.ToString("dd-MMM-yyyy", new CultureInfo("en-GB")));

                // 3. Pass the parameters array to the LocalReport object
                viewer.LocalReport.SetParameters(reportParams);

                viewer.LocalReport.Refresh();

                //viewer.LocalReport.DataSources.Add(datasource1);
                viewer.LocalReport.DataSources.Add(datasource2);
                viewer.LocalReport.DataSources.Add(datasource3);
                viewer.LocalReport.DataSources.Add(datasource4);
                viewer.LocalReport.DataSources.Add(datasource5);
                viewer.LocalReport.DataSources.Add(datasource6);
                viewer.LocalReport.EnableHyperlinks = true;

                byte[] bytes = viewer.LocalReport.Render("PDF", null, out mimeType, out encoding, out extension, out streamIds, out warnings);

                ////Download File
                HttpContext.Response.Buffer = true;
                HttpContext.Response.Clear();
                HttpContext.Response.ContentType = mimeType;
                HttpContext.Response.AddHeader("content-disposition", "attachment; filename= " + "PaymentVoucher.pdf");
                HttpContext.Response.OutputStream.Write(bytes, 0, bytes.Length); // create the file  
                HttpContext.Response.Flush(); // send it to the client to download 
                HttpContext.Response.End();
            }
            catch (Exception ex)
            {
                throw (ex);
            }

            //DownloadPdf(RDLCReportName.PaymentVoucher, datasource);
            return null;
        }

        public ActionResult Dashboard()
        {
            return View();
        }

        [AllowAnonymous]
        public JsonResult GetProjectStatusReportAsDataSource([DataSourceRequest]DataSourceRequest request, ParameterViewModel model)
        {
            DataSourceResult list = _fmsReportService.GetProjectStatusReportAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetProjectStatusByDivisionAsDatasSource([DataSourceRequest]DataSourceRequest request, ParameterViewModel model)
        {
            DataSourceResult list = _fmsReportService.GetProjectStatusByDivisionAsDatasSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }
    }
    
}