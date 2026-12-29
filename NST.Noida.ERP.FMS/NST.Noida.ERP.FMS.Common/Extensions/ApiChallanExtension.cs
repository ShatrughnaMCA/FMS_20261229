using NST.Noida.ERP.FMS.Common.Constants;
using NST.Noida.ERP.FMS.Common.Helpers;
using NST.Noida.ERP.FMS.ViewModel;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace NST.Noida.ERP.FMS.Common
{
    public class ApiChallanExtension
    {
        //PROPERTY
        public static string GetPropertyApplicantTemplate(ChallanViewModel model)
        {
            string content = string.Empty;
            content = "<table class='tbl-aplicant' style='width:100%;'>";
            content = content + "<tr><td class='td-apl' colspan='2'>Property:<b><span class='v-lbl'> Sector-" + model.Sector + ", Block-" + model.Block + ", Plot/Flat No-" + model.Plot_No + "</span> </b></td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>Applicant:<b><span class='v-lbl'>" + model.Allottee + "</span></b></td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>Mobile No: <b><span class='v-lbl'>" + model.Mobile_No + "</span></b></td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>E-mail: <b><span class='v-lbl'>" + model.Email + "</span></b></td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>PAN No:<b><span class='v-lbl'>" + model.PAN + "</span></b> </td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>GST No:<b><span class='v-lbl'>" + model.GST_No + "</span></b> </td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>Address: <b><span class='v-lbl'>" + model.Address + "</span></b></td></tr>";
            content = content + "</table>";
            return content;
        }
        public static string GetPropertyChargesTemplate(ChallanViewModel model)
        {
            List<ChallanTransViewModel> tempDataList = model.TransactionHeadList;
            string content = string.Empty;
            int count = 1;
            decimal? total = 0;
            content = "<table style='width:100%;'><tr style=''><td class='tr-no'>S.No</td><td class='td-head'>Account Head</td><td class='td-amount' style='text-align:right;'>Amount</td>";
            foreach (var data in tempDataList)
            {
                content = content + "<tr><td class='i-no'>" + count + "</td><td class='td-head v-lbl'>" + data.ReceiptSubHead.ToUpperInvariant() + "</td><td class='td-amount v-lbl' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)data.HeadAmount) + "</td></tr>";
                count++;
                total = total + data.HeadAmount;
            }
            content = content + "<tr  style=''><td class='i-no'></td><td class='td-head v-lbl' style='text-align:right;'><b>Total: </b></td><td class='td-amount v-lbl' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)total) + "</td></tr>";
            content = content + "<tr  style=''><td class='i-no v-lbl' colspan='3' style=''><b>" + Utility.ConvertNumberIntoWords((long)total).ToUpperInvariant() + "</b></td></tr>";
            content = content + "</table>";
            return content;
        }
        public static string GetPropertyHeaderTemplate(ChallanViewModel model, string HeaderName)
        {
            //string today = model.DisplayType.ToUpperInvariant() == "VIEW" ? ((DateTime)model.Created_Date).ToString("dd-MMM-yyyy") : DateTime.Now.ToString("dd-MMM-yyyy");
            string today = DateTime.Now.ToString("dd-MMM-yyyy");
            if (!string.IsNullOrEmpty(model.DisplayType))
            {
                today = model.DisplayType.ToUpperInvariant() == "VIEW" ? ((DateTime)model.Created_Date).ToString("dd-MMM-yyyy") : DateTime.Now.ToString("dd-MMM-yyyy");
            }
            string _dueDate = model.PayDueDate != null ? model.PayDueDate.Value.ToString("dd-MMM-yyyy") : (model.DueDate != null ? model.DueDate.Value.ToString("dd-MMM-yyyy") : "");
            string _formNo = string.IsNullOrEmpty(model.FormNumber) ? (model.ControlNo == null ? "" : model.ControlNo.ToString()) : model.FormNumber;
            var rid_lbl = "Registration Id";
            var rid_val = model.Rid.ToString();
            var bankwiseDDText = model.PaymentMode == FMSConstant.CHALLAN_DD_CASH_FT && model.OfflineChallanText != null ? " ( " + model.OfflineChallanText + " )" : (model.OnlineChallanText != null && (model.PaymentMode == FMSConstant.CHALLAN_RTGS_NEFT || model.PaymentMode == FMSConstant.CHALLAN_RTGS_NEFT_IMPS) ? " ( " + model.OnlineChallanText + " )" : string.Empty);
            string content = "<div id='authorityChallan' style='page-break-before:always;overflow:auto'>" +
                "<table style='width:100%;'>" +
                "<tr><td colspan='4'><center><h4 style='padding-top:0px;'><b>" + model.PaymentMode.ToUpperInvariant() + "</b></h4></center></td></tr>" +
                "<tr><td class='v-lbl' style='width:25%;'><b>" + model.BankName.ToUpperInvariant() + "</b></td><td colspan='2' class='v-lbl'><center><b>" + today.ToUpperInvariant() + "(VALIDITY 30 DAYS)</b></center></td><td class='v-lbl' style='text-align:right;width:25%;'><b>" + HeaderName.ToUpperInvariant() + "</b></td></tr>" +
                "<tr><td colspan='4'><center><h4 class='h4-noida'><b>NEW OKHLA INDUSTRIAL DEVELOPMENT AUTHORITY</b></h4></center></td></tr>" +
                "<tr><td colspan='4'><center><h6 class='h6-noida'><b>MAIN ADMINISTRATIVE BUILDING, SECTOR-6, NOIDA</b></h6></center></td></tr>" +
                "<tr><td colspan='4'><center><h6 class='h6-noida'><b>GAUTAMBUDHA NAGAR, UTTAR PRADESH, 201301</b></h6></center></td></tr>" +
                "<tr><td colspan='4'><center><h5 class='h5-noida'><b>GST No: " + FMSConstant.NOIDA_GST_NO + "</b></h5></center></td></tr>" +
                "<tr><td colspan='2'>" + rid_lbl + "<b><span class='v-lbl'>" + rid_val + "</span></b></td><td colspan='2' style='text-align:right;'>Challan No:<b><span class='v-lbl'>" + model.Challan_Id + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Department: <b><span class='v-lbl'>" + model.DepartmentName.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>Account No: <b><span class='v-lbl'>" + model.Account_Number + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Property Type: <b><span class='v-lbl'>" + model.PropertyType.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>IFSC Code: <b><span class='v-lbl'>" + model.IFSCCode + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Form/Control No: <b><span class='v-lbl'>" + _formNo.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>Pay Due Date: <b><span class='v-lbl'>" + _dueDate + "</span></b></td></tr>" +
                "</table>";
            return content;
        }

        //GENERAL ADMIN
        public static string GetGeneralAdminApplicantTemplate(ChallanViewModel model)
        {
            string content = string.Empty;

            content = "<table class='tbl-aplicant' style='width:100%;'>";
            content = content + "<tr><td class='td-apl' colspan='2'>Property : <b><span class='v-lbl'> Sector-" + model.Sector + ", Block-" + model.Block + ", Plot/Flat No-" + model.Plot_No + "</span></b></td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>Applicant: <b><span class='v-lbl'>" + model.Allottee + "</span></b></td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>Mobile No: <b><span class='v-lbl'>" + model.Mobile_No + "</span></b></td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>E-mail: <b><span class='v-lbl'>" + model.Email + "</span></b></td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>PAN No:<b><span class='v-lbl'>" + model.PAN + "</span></b> </td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>GST No:<b><span class='v-lbl'>" + model.GST_No + "</span></b> </td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>Vending Zone: <b><span class='v-lbl'>" + model.VendingZone + "</span></b></td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>Address: <b><span class='v-lbl'>" + model.Address + "</span></b></td></tr>";
            content = content + "</table>";
            return content;
        }
        public static string GetGeneralAdminChargesTemplate(ChallanViewModel model)
        {
            List<ChallanTransViewModel> tempDataList = model.TransactionHeadList;
            string content = string.Empty;
            int count = 1;
            decimal? total = 0;
            content = "<table style='width:100%;'><tr style=''><td class='tr-no'>S.No</td><td class='td-head'>Account Head</td><td class='td-amount' style='text-align:right;'>Amount</td>";
            foreach (var data in tempDataList)
            {
                content = content + "<tr><td class='i-no'>" + count + "</td><td class='td-head v-lbl'>" + data.ReceiptSubHead.ToUpperInvariant() + "</td><td class='td-amount v-lbl' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)data.HeadAmount) + "</td></tr>";
                count++;
                total = total + data.HeadAmount;
            }
            content = content + "<tr  style=''><td class='i-no'></td><td class='td-head v-lbl' style='text-align:right;'><b>Total: </b></td><td class='td-amount v-lbl' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)total) + "</td></tr>";
            content = content + "<tr  style=''><td class='i-no v-lbl' colspan='3' style=''><b>" + Utility.ConvertNumberIntoWords((long)total).ToUpperInvariant() + "</b></td></tr>";
            content = content + "</table>";
            return content;
        }
        public static string GetGeneralAdminHeaderTemplate(ChallanViewModel model, string HeaderName)
        {
            //string today = model.DisplayType == "View" ? ((DateTime)model.Created_Date).ToString("dd-MMM-yyyy") : DateTime.Now.ToString("dd-MMM-yyyy");
            string today = DateTime.Now.ToString("dd-MMM-yyyy");
            if (!string.IsNullOrEmpty(model.DisplayType))
            {
                today = model.DisplayType.ToUpperInvariant() == "VIEW" ? ((DateTime)model.Created_Date).ToString("dd-MMM-yyyy") : DateTime.Now.ToString("dd-MMM-yyyy");
            }
            string _dueDate = model.PayDueDate != null ? model.PayDueDate.Value.ToString("dd-MMM-yyyy") : (model.DueDate != null ? model.DueDate.Value.ToString("dd-MMM-yyyy") : "");
            string _formNo = string.IsNullOrEmpty(model.FormNumber) ? (model.ControlNo == null ? "" : model.ControlNo.ToString()) : model.FormNumber;
            var rid_lbl = "Registration Id:";
            var rid_val = model.Rid.ToString();
            var bankwiseDDText = model.PaymentMode == FMSConstant.CHALLAN_DD_CASH_FT && model.OfflineChallanText != null ? " ( " + model.OfflineChallanText + " )" : (model.OnlineChallanText != null && (model.PaymentMode == FMSConstant.CHALLAN_RTGS_NEFT || model.PaymentMode == FMSConstant.CHALLAN_RTGS_NEFT_IMPS) ? " ( " + model.OnlineChallanText + " )" : string.Empty);
            string content = "<div id='authorityChallan' style='page-break-before:always;overflow:auto'>" +
                "<table style='width:100%;'>" +
                "<tr><td colspan='4'><center><h4 style='padding-top:0px;'><b>" + model.PaymentMode.ToUpperInvariant() + "</b></h4></center></td></tr>" +
                "<tr><td class='v-lbl' style='width:25%;'><b>" + model.BankName.ToUpperInvariant() + "</b></td><td colspan='2' class='v-lbl'><center><b>" + today.ToUpperInvariant() + "(VALIDITY 30 DAYS)</b></center></td><td class='v-lbl' style='text-align:right;width:25%;'><b>" + HeaderName.ToUpperInvariant() + "</b></td></tr>" +
                "<tr><td colspan='4'><center><h4 class='h4-noida'><b>NEW OKHLA INDUSTRIAL DEVELOPMENT AUTHORITY</b></h4></center></td></tr>" +
                "<tr><td colspan='4'><center><h6 class='h6-noida'><b>MAIN ADMINISTRATIVE BUILDING, SECTOR-6, NOIDA</b></h6></center></td></tr>" +
                "<tr><td colspan='4'><center><h6 class='h6-noida'><b>GAUTAMBUDHA NAGAR, UTTAR PRADESH, 201301</b></h6></center></td></tr>" +
                "<tr><td colspan='4'><center><h5 class='h5-noida'><b>GST No: " + FMSConstant.NOIDA_GST_NO + "</b></h5></center></td></tr>" +
                "<tr><td colspan='2'>" + rid_lbl + "<b><span class='v-lbl'>" + rid_val + "</span></b></td><td colspan='2' style='text-align:right;'>Challan No:<b><span class='v-lbl'>" + model.Challan_Id + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Department: <b><span class='v-lbl'>" + model.DepartmentName.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>Account No: <b><span class='v-lbl'>" + model.Account_Number + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Property Type: <b><span class='v-lbl'>" + model.PropertyType.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>IFSC Code: <b><span class='v-lbl'>" + model.IFSCCode + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Form/Control No: <b><span class='v-lbl'>" + _formNo.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>Pay Due Date: <b><span class='v-lbl'>" + _dueDate.ToUpperInvariant() + "</span></b></td></tr>" +
                "</table>";
            return content;
        }

        //JAL PORTAL
        public static string GetJalApplicantTemplate(ChallanViewModel model)
        {
            string content = string.Empty;
            
            content = "<table class='tbl-aplicant' style='width:100%;'>";
            content = content + "<tr><td class='td-apl' colspan='2'>Location: <b><span class='v-lbl'> Sector-" + model.Sector + ", Block-" + model.Block + ", Plot/Flat No-" + model.Plot_No + " </span></b></td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>Applicant: <b><span class='v-lbl'>" + model.Allottee.ToUpperInvariant() + "</span></b></td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>Mobile No: <b><span class='v-lbl'>" + model.Mobile_No + "</span></b></td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>E-mail: <b><span class='v-lbl'>" + model.Email + "</span></b></td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>Address: <b><span class='v-lbl'>" + model.Address.ToUpperInvariant() + "</span></b></td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>GST No:<b><span class='v-lbl'>" + model.GST_No + "</span></b> </td></tr>";
            //content = content + "<tr><td class='td-apl' colspan='2'>PAN No:<b><span class='v-lbl'>" + model.PAN + "</span></b> </td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>Connection:<b><span class='v-lbl'>" + model.ConnectionType.ToUpperInvariant() + "</span></b> </td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>Pipe Size:<b><span class='v-lbl'>" + model.PipeSize.ToUpperInvariant() + "</span></b> </td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>Property Type:<b><span class='v-lbl'>" + model.PropertyType.ToUpperInvariant() + "</span></b> </td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>Bill Period:<b><span class='v-lbl'>" + model.BillPeriod.ToUpperInvariant() + "</span></b> </td></tr>";
            content = content + "</table>";
            return content;
        }
        public static string GetJalChargesTemplate(ChallanViewModel model)
        {
            string bill_date = model.PayDueDate != null ? model.PayDueDate.Value.ToString("dd-MMM-yyyy") : (model.DueDate != null ? model.DueDate.Value.ToString("dd-MMM-yyyy") : "");
            string content = string.Empty;
            int count = 1;
            decimal? total = 0;
            content = "<table style='width:100%;'><tr style=''><td class='tr-no'>S.No</td><td class='td-head'>Account Head</td><td class='td-amount' style='text-align:right;'>Amount</td>";
            foreach (var data in model.TransactionHeadList)
            {
                if (data.ReceiptSubHeadId == 621)
                {
                    //content = content + "<tr><td class='i-no'>" + count + "</td><td class='td-head v-lbl'>" + data.ReceiptSubHead.ToUpperInvariant() + " UPTO " + bill_date.ToUpperInvariant() + "</td><td class='td-amount' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)data.HeadAmount) + "</td></tr>";
                    content = content + "<tr><td class='i-no'>" + count + "</td><td class='td-head v-lbl'>" + data.ReceiptSubHead.ToUpperInvariant() + " UPTO " + bill_date.ToUpperInvariant() + "</td><td class='td-amount' style='text-align:right;'>" + data.HeadAmount.Value.ToString("#,##", CultureInfo.CurrentCulture) + "</td></tr>";
                }
                else
                {
                    //content = content + "<tr><td class='i-no'>" + count + "</td><td class='td-head v-lbl'>" + data.ReceiptSubHead.ToUpperInvariant() + "</td><td class='td-amount' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)data.HeadAmount) + "</td></tr>";
                    content = content + "<tr><td class='i-no'>" + count + "</td><td class='td-head v-lbl'>" + data.ReceiptSubHead.ToUpperInvariant() + "</td><td class='td-amount' style='text-align:right;'>" + data.HeadAmount.Value.ToString("#,##", CultureInfo.CurrentCulture) + "</td></tr>";
                }
                count++;
                total = total + data.HeadAmount;
            }
            content = content + "<tr><td class='i-no'></td><td class='td-head v-lbl' style='text-align:right;'><b>Total: </b></td><td class='td-amount v-lbl' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)total) + "</td></tr>";
            if (total <= 0)
            {
                content = content + "<tr><td class='i-no v-lbl' colspan='3'style=''><b>" + total.Value.ToString("#,##", CultureInfo.CurrentCulture) + "</b></td></tr>";
            }
            else
            {
                content = content + "<tr><td class='i-no v-lbl' colspan='3'style=''><b>" + Utility.ConvertNumberIntoWords((long)total).ToUpperInvariant() + "</b></td></tr>";
            }
            
            content = content + "</table>";
            return content;
        }
        public static string GetJalHeaderTemplate(ChallanViewModel model, string HeaderName)
        {
            //string today = model.DisplayType == "View" ? ((DateTime)model.Created_Date).ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture) : DateTime.Now.ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture);
            string today = DateTime.Now.ToString("dd-MMM-yyyy");
            if (!string.IsNullOrEmpty(model.DisplayType))
            {
                today = model.DisplayType.ToUpperInvariant() == "VIEW" ? ((DateTime)model.Created_Date).ToString("dd-MMM-yyyy") : DateTime.Now.ToString("dd-MMM-yyyy");
            }
            string bill_date = model.PayDueDate != null ? model.PayDueDate.Value.ToString("dd-MMM-yyyy") : (model.DueDate != null ? model.DueDate.Value.ToString("dd-MMM-yyyy") : "");

            string _formNo = string.IsNullOrEmpty(model.FormNumber) ? (model.ControlNo == null ? "" : model.ControlNo.ToString()) : model.FormNumber;
            var rid_val = model.Rid == null ? "" : model.Rid.ToString();
            var bankwiseDDText = model.PaymentMode == FMSConstant.CHALLAN_DD_CASH_FT && model.OfflineChallanText != null ? " ( " + model.OfflineChallanText + " )" : (model.OnlineChallanText != null && (model.PaymentMode == FMSConstant.CHALLAN_RTGS_NEFT || model.PaymentMode == FMSConstant.CHALLAN_RTGS_NEFT_IMPS) ? " ( " + model.OnlineChallanText + " )" : string.Empty);
            string content = "<div id='authorityChallan' style='page-break-before:always;overflow:auto'><table style='width:100%;'>" +
                "<tr><td colspan='4'><center><h4 class='h4-pmode' style='padding-top:0px;'><b>" + model.PaymentMode.ToUpperInvariant() + "</b></h4></center></td></tr>" +
                "<tr><td class='v-lbl' style='width:25%;'><b>" + model.BankName.ToUpperInvariant() + "</b></td><td colspan='2' class='v-lbl'><center><b>" + today.ToUpperInvariant() + "</b></center></td><td class='v-lbl' style='text-align:right;width:25%;'><b>" + HeaderName.ToUpperInvariant() + "</b></td></tr>" +
                "<tr><td colspan='4'><center><h4 class='h4-noida'><b>NEW OKHLA INDUSTRIAL DEVELOPMENT AUTHORITY</b></h4></center></td></tr>" +
                "<tr><td colspan='4'><center><h6 class='h6-noida'><b>MAIN ADMINISTRATIVE BUILDING, SECTOR-6, NOIDA</b></h6></center></td></tr>" +
                "<tr><td colspan='4'><center><h6 class='h6-noida'><b>GAUTAMBUDHA NAGAR, UTTAR PRADESH, 201301</b></h6></center></td></tr>" +
                "<tr><td colspan='4'><center><h5 class='h5-noida'><b>GST No: " + FMSConstant.NOIDA_GST_NO + "</b></h5></center></td></tr>" +
                "<tr><td colspan='2'>Registration Id: <b><span class='v-lbl'>" + rid_val + "</span></b></td><td colspan='2' style='text-align:right;'>Challan No:<b><span class='v-lbl'>" + model.Challan_Id + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Department: <b><span class='v-lbl'>" + model.DepartmentName.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>Account No: <b><span class='v-lbl'>" + model.Account_Number + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Division: <b><span class='v-lbl'>" + model.Division.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>IFSC Code: <b><span class='v-lbl'>" + model.IFSCCode + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Consumer No: <b><span class='v-lbl'>" + model.ConsumerNumber + "</span></b></td><td colspan='2' style='text-align:right;'>Pay Due Date: <b><span class='v-lbl'>" + bill_date + "</span></b></td></tr>" +
            "</table>";
            return content;
        }
        public static string GetJalChallanFooterTemplate(ChallanViewModel model)
        {
            string content = "<table><tr style='padding-top:15px;'><td colspan='3'><p>Please find enclosed herewith Draft/Pay order No./Cash_________________  Dated_________________ for Rs.________________Drawn On" +
                        "________________  against above mentioned account head the payment of property Allotted / Lease / Sublease /Rent or any charges to me by NOIDA Authority." +
                    "</p></td></tr>" +
                    "<tr><td colspan='3' style='padding-top:5px;'><p><b>Declaration: We hereby declare that all the above informations are correct to the best of our knowledge. In case of false or misleading information, we would be liable for it.</b></p></td></tr>" +
                    "<tr><td colspan='3' style='height:8px;'></td></tr>" +
                    "<tr><td><b>Authorised Signatory</b></td><td></td><td style='text-align:right;'><b>Depositor Signature</b></td></tr>" +
                    "<tr><td colspan='3'>" +
                        "<table style='width:100%;border:1px solid;'>" +
                            "<tr><td colspan=9 ><center style='border-bottom:1px solid black;'><b> Details of Notes </b></center></td></tr>" +
                            "<tr class='tr-notetype' style='border-bottom:1px solid black;padding-bottom:2px'>"+
                                "<td style='border-right:1px solid black;'><center>2000*</center></td>"+
                                "<td style='border-right:1px solid black;'><center>500*</center></td>"+
                                "<td style='border-right:1px solid black;'><center>200*</center></td>"+
                                "<td style='border-right:1px solid black;'><center>100*</center></td>"+
                                "<td style='border-right:1px solid black;'><center>50*</center></td>"+
                                "<td style='border-right:1px solid black;'><center>20*</center></td>"+
                                "<td style='border-right:1px solid black;'><center>10*</center></td>"+
                                "<td style='border-right:1px solid black;'><center>5*</center></td>"+
                                "<td>Total</td>"+
                             "</tr>" +
                            "<tr style='padding-top:2px;padding-bottom:2px'>"+
                                "<td style='border-right:1px solid black;'>&nbsp;</td>"+
                                "<td style='border-right:1px solid black;'>&nbsp;</td>"+
                                "<td style='border-right:1px solid black;'>&nbsp;</td>"+
                                "<td style='border-right:1px solid black;'>&nbsp;</td>"+
                                "<td style='border-right:1px solid black;'>&nbsp;</td>"+
                                "<td style='border-right:1px solid black;'>&nbsp;</td>"+
                                "<td style='border-right:1px solid black;'>&nbsp;</td>"+
                                "<td style='border-right:1px solid black;'>&nbsp;</td>"+
                                "<td>&nbsp;</td>"+
                             "</tr>" +
                        "</table>" +
                    "</td></tr>" +
                    "<tr><td colspan='3'>" +
                            "<p style='font-size:11px;'><b>Note: </b></p>" +
                            "<p style='font-size:11px;'>(1)<b>Payment alone will not accrue any right to allottee.</b></p>" +
                            "<p style='font-size:11px;'>(2)<b>Notwithstanding any request of the allotee the payment, made by the allotee shall be first adjusted towards the interest due, if any, and the balance shall be adjusted towards the annual leaserent and the installment respectively.</b></p>" +
                            "<p style='font-size:11px;'>(3)<b>Allottee will pay GST by Reverse Charge Mechanism against Property. Authority's GST No: 09AAALN0120A1ZV</b></p>" +
                            "<p style='font-size:11px;'>(4)<b>Applicant/Allottee will be liable for GST reversal charge mechanism in case of invalid GST No provided by them.</b></p>" +
                            "<p style='font-size:11px;'>(5)<b>Make the payment within validity days else the authority will not entertain later.</b></p>" +
                            "<p style='font-size:11px;'>(6)<b>IMPS/UPI payments are not legaly recognized by Authority.</b></p>" +
                            "<p style='font-size:11px;'>(7)<b>Errors and Omissions Expected(E&OE).</b></p>" +
                            "<p style='font-size:11px;'>(8)<b>Consumers will get special discount on interest as 40% in May, 30% in June and 20% in July as per One Time Settlement Scheme by Authority.</b></p>" +                            
                     "</td></tr>" +
                     "<hr style='display:block; margin-left:auto;margin-right:auto;margin-top:0;margin-bottom:0;border-style=inset;border-width;1px;'></table></div>";

            return content;
        }

        //SALARY AND BILL
        public static string GetEmployeeHeaderTemplate(ChallanViewModel model, string HeaderName)
        {
            //string today = model.DisplayType.ToUpperInvariant() == "VIEW" ? ((DateTime)model.Created_Date).ToString("dd-MMM-yyyy") : DateTime.Now.ToString("dd-MMM-yyyy");
            string today = DateTime.Now.ToString("dd-MMM-yyyy");
            if (!string.IsNullOrEmpty(model.DisplayType))
            {
                today = model.DisplayType.ToUpperInvariant() == "VIEW" ? ((DateTime)model.Created_Date).ToString("dd-MMM-yyyy") : DateTime.Now.ToString("dd-MMM-yyyy");
            }
            string _chequeDate = model.ChequeDate != null ? ((DateTime)model.ChequeDate).ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture) : "";
            string _dueDate = model.PayDueDate != null ? model.PayDueDate.Value.ToString("dd-MMM-yyyy") : (model.DueDate != null ? model.DueDate.Value.ToString("dd-MMM-yyyy") : "");

            string content = "<div id='authorityChallan' style='page-break-before:always;overflow:auto'>" +
             "<table style='width:100%;'>" +
                "<tr><td colspan='4'><center><h4 class='h4-pmode' style='padding-top:0px;'><b>" + model.PaymentMode.ToUpperInvariant() + "</b></h4></center></td></tr>" +
                "<tr><td class='v-lbl' style='width:25%;'><b>" + model.BankName.ToUpperInvariant() + "</b></td><td colspan='2' class='v-lbl'><center><b>" + today.ToUpperInvariant() + "</b></center></td><td class='v-lbl' style='text-align:right;width:25%;'><b>" + HeaderName.ToUpperInvariant() + "</b></td></tr>" +
                "<tr><td colspan='4'><center><h4 class='h4-noida'><b>NEW OKHLA INDUSTRIAL DEVELOPMENT AUTHORITY</b></h4></center></td></tr>" +
                "<tr><td colspan='4'><center><h6 class='h6-noida'><b>MAIN ADMINISTRATIVE BUILDING, SECTOR-6, NOIDA</b></h6></center></td></tr>" +
                "<tr><td colspan='4'><center><h6 class='h6-noida'><b>GAUTAMBUDHA NAGAR, UTTAR PRADESH, 201301</b></h6></center></td></tr>" +
                "<tr><td colspan='4'><center><h5 class='h5-noida'><b>GST No: " + FMSConstant.NOIDA_GST_NO + "</b></h5></center></td></tr>" +
                "<tr><td colspan='2'>Employee Code: <b><span class='v-lbl'>" + "" + "</span></b></td><td colspan='2' style='text-align:right;'>Challan No:<b><span class='v-lbl'>" + model.Challan_Id + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Department: <b><span class='v-lbl'>" + model.DepartmentName.ToUpperInvariant() + "</span></b></td><td colspan='2' style='text-align:right;'>Account No:<b><span class='v-lbl'>" + model.Account_Number + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Cheque No: <b><span class='v-lbl'>" + model.ChequeNumber + "</span></b></td><td colspan='2'  style='text-align:right;'>IFSC Code: <b><span class='v-lbl'>" + model.IFSCCode + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Cheque Date: <b><span class='v-lbl'>" + _chequeDate.ToUpperInvariant() + "</span></td><td colspan='2'  style='text-align:right;'>Pay Due Date: <b><span class='v-lbl'>" + _dueDate.ToUpperInvariant() + "</span></b></td></tr>" +
            "</table>";
            return content;
        }
        public static string GetEmployeeChargesTemplate(ChallanViewModel model)
        {
            List<ChallanTransViewModel> tempDataList = model.TransactionHeadList;
            string content = string.Empty;
            int count = 1;
            decimal? total = 0;
            var emplist = tempDataList.OrderBy(c => c.EmployeeName).ToList();
            //var tempEmpid = 0;
            var tempEmpName = string.Empty;
            content = "<table style='width:100%;'><tr><td style='width:100%;border-right-style:none;'><table style='width:100%;'><tr style='font-weight:800'><td class='td-Emp w-35'>Employee/Applicant</td><td class='w-5'>S.No</td><td class='td-head w-40'>Account Head</td><td class='td-amount w-20' style='text-align:right;'>Amount</td></tr>";
            foreach (var data in emplist)
            {
                if (string.IsNullOrEmpty(tempEmpName))
                {
                    content = content + "<tr><td class='i-no v-lbl w-35'>" + data.EmployeeName + "</td><td class='i-no v-lbl w-5'>" + count + "</td><td class='td-head v-lbl w-40'>" + data.ReceiptSubHead + "</td><td class='td-amount v-lbl w-20' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)data.HeadAmount) + "</td></tr>";
                }
                else
                {
                    if (tempEmpName == data.EmployeeName)
                    {
                        content = content + "<tr><td class='i-no v-lbl w-35'></td><td class='i-no w-5'>" + count + "</td><td class='td-head v-lbl w-40'>" + data.ReceiptSubHead + "</td><td class='td-amount v-lbl w-20' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)data.HeadAmount) + "</td></tr>";
                    }
                    else
                    {
                        count = 1;
                        content = content + "</table><table  style='width:100%;'><tr><td class='i-no v-lbl w-35'>" + data.EmployeeName + "</td><td class='i-no w-5'>" + count + "</td><td class='td-head v-lbl w-40'>" + data.ReceiptSubHead + "</td><td class='td-amount v-lbl w-20' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)data.HeadAmount) + "</td></tr>";
                    }
                }
                count++;
                total = total + data.HeadAmount;

                tempEmpName = data.EmployeeName;
            }
            content = content + "<tr><td class='i-no'></td><td class='i-no'></td><td class='td-head v-lbl' style='text-align:right;'>Total: </td><td class='td-amount v-lbl' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)total) + "</td></tr>";
            content = content + "<tr><td colspan='4' class='lbl-amount'><b>" + Utility.ConvertNumberIntoWords((long)total).ToUpperInvariant() + " ONLY" + "</b></td></tr></table>";
            content = content + "</table></td></tr></table>";
            return content;
        }
        public static string GetEmployeeFooterTemplate(ChallanViewModel model)
        {
            string content = "<table style='width:100%;'><tr style='padding-top:15px;margin-top:2px;'><td colspan='3'>" +
                            "<p>Please find enclosed herewith Draft/Pay order No./Cash " +
                                "<span style='font-weight:800'>" + model.ChequeNumber + "</span> Dated " +
                                "<span style='font-weight:800'>" + model.ChequeDate.Value.ToShortDateString() + "</span> for Rs. " +
                                "<span style='font-weight:800'>" + model.DepositedAmount + "</span> Drawn On " +
                                "<span style='font-weight:800'>" + model.ReceivedBank + "</span> " +
                                " against above mentioned account head the payment of property Allotted / Lease / Sublease /Rent or any charges to me by NOIDA Authority. This Cheque is received from " +
                                "<span style='font-weight:800'>" + model.ReceivedOrg + "</span>.</p>" +
                      "</td></tr>" +
                      "<tr><td colspan='3' style='padding-top:5px;'><p><b>Declaration: We hereby declare that all the above informations are correct to the best of our knowledge. In case of false or misleading information, we would be liable for it.</b></p></td></tr>" +
                      "<tr><td colspan='3' style='height:8px;'></td></tr>" +
                      "<tr><td><b>Authorised Signatory</b></td><td></td><td style='text-align:right;'><b>Depositor Signature</b></td></tr>" +
                      "<tr><td colspan='3'>" +
                        "<table style='width:100%;border:1px solid;'>" +
                            "<tr><td colspan=9 ><center style='border-bottom:1px solid black;'><b> Details of Notes </b></center></td></tr>" +
                            "<tr class='tr-notetype' style='border-bottom:1px solid black;padding-bottom:2px'><td style='border-right:1px solid black;'><center>2000*</center></td><td style='border-right:1px solid black;'><center>500*</center></td><td style='border-right:1px solid black;'><center>200*</center></td><td style='border-right:1px solid black;'><center>100*</center></td><td style='border-right:1px solid black;'><center>50*</center></td><td  style='border-right:1px solid black;'><center>20*</center></td><td style='border-right:1px solid black;'><center>10*</center></td><td style='border-right:1px solid black;'><center>5*</center></td><td>Total</td></tr>" +
                            "<tr style='padding-top:2px;padding-bottom:2px'><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td>&nbsp;</td></tr>" +
                        "</table>" +
                      "</td></tr>" +
                      "<tr><td colspan='3' style='font-weight: bold;'>" +
                        "<p style='font-size:11px;'>Note: </p>" +
                        "<p style='font-size:11px;'>(1)<b>Payment alone will not accrue any right to allottee.</b></p>" +
                        "<p style='font-size:11px;'>(2)<b>Notwithstanding any request of the allotee the payment, made by the allotee shall be first adjusted towards the interest due, if any, and the balance shall be adjusted towards the annual leaserent and the installment respectively.</b></p>" +
                        "<p style='font-size:11px;'>(3)<b>Allottee will pay GST by Reverse Charge Mechanism against Property. Authority's GST No: 09AAALN0120A1ZV</b></p>" +
                        "<p style='font-size:11px;'>(4)<b>Applicant/Allottee will be liable for GST reversal charge mechanism in case of invalid GST No provided by them.</b></p>" +
                        "<p style='font-size:11px;'>(5)<b>Make the payment within validity days else the authority will not entertain later.</b></p>" +
                        "<p style='font-size:11px;'>(6)<b>IMPS/UPI payments are not legaly recognized by Authority.</b></p>" +
                     "</td></tr>";
            if (model.ChallanType == "Finance")
            {
                content += "<hr style='display:block; margin-left:auto;margin-right:auto;margin-top:0;margin-bottom:0;border-style=inset;border-width;1px;'></table></div><br/>";
            }
            else
            {
                content += "<hr style='display:block; margin-left:auto;margin-right:auto;margin-top:0;margin-bottom:0;border-style=inset;border-width;1px;'></table></div><br/>";
            }
            return content;
        }
        
        //OTHER
        public static string GetOtherHeaderTemplate(ChallanViewModel model, string HeaderName)
        {
            //string today = model.DisplayType.ToUpperInvariant() == "VIEW" ? ((DateTime)model.Created_Date).ToString("dd/MMM/yyyy") : DateTime.Now.ToString("dd/MMM/yyyy");
            string today = DateTime.Now.ToString("dd-MMM-yyyy");
            if (!string.IsNullOrEmpty(model.DisplayType))
            {
                today = model.DisplayType.ToUpperInvariant() == "VIEW" ? ((DateTime)model.Created_Date).ToString("dd-MMM-yyyy") : DateTime.Now.ToString("dd-MMM-yyyy");
            }
            string _dueDate = model.PayDueDate != null ? model.PayDueDate.Value.ToString("dd-MMM-yyyy") : (model.DueDate != null ? model.DueDate.Value.ToString("dd-MMM-yyyy") : "");
            string _formNo = string.IsNullOrEmpty(model.FormNumber) ? (model.ControlNo == null ? "" : model.ControlNo.ToString()) : model.FormNumber;
            string content = "<div id='authorityChallan' style='page-break-before:always;overflow:auto'>" +
                "<table style='width:100%;'>" +
                    "<tr><td colspan='4'><center><h4 class='h4-pmode' style='padding-top:0px;'><b>" + model.PaymentMode.ToUpperInvariant() + "</b></h4></center></td></tr>" +
                    "<tr><td class='v-lbl' style='width:25%;'><b>" + model.BankName.ToUpperInvariant() + "</b></td><td colspan='2' class='v-lbl'><center><b>" + today.ToUpperInvariant() + "(VALIDITY 30 DAYS)</b></center></td><td class='v-lbl' style='text-align:right;width:25%;'><b>" + HeaderName.ToUpperInvariant() + "</b></td></tr>" +
                    "<tr><td colspan='4'><center><h4 class='h4-noida'><b>NEW OKHLA INDUSTRIAL DEVELOPMENT AUTHORITY</b></h4></center></td></tr>" +
                    "<tr><td colspan='4'><center><h6 class='h6-noida'><b>MAIN ADMINISTRATIVE BUILDING, SECTOR-6, NOIDA</b></h6></center></td></tr>" +
                    "<tr><td colspan='4'><center><h6 class='h6-noida'><b>GAUTAMBUDHA NAGAR, UTTAR PRADESH, 201301</b></h6></center></td></tr>" +
                    "<tr><td colspan='4'><center><h5 class='h5-noida'><b>GST No: " + FMSConstant.NOIDA_GST_NO + "</b></h5></center></td></tr>" +
                    "<tr><td colspan='2'>Department: <b><span class='v-lbl'>" + model.DepartmentName.ToUpperInvariant() + "</span></b></td><td colspan='2' style='text-align:right;'>Challan No:<b><span class='v-lbl'>" + model.Challan_Id + "</span></b></td></tr>" +
                    "<tr><td colspan='2'>Division: <b><span class='v-lbl'>" + model.Division.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>Account No: <b><span class='v-lbl'>" + model.Account_Number + "</span></b></td></tr>" +
                    "<tr><td colspan='2'>Property Type: <b><span class='v-lbl'>" + model.PropertyType.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>IFSC Code: <b><span class='v-lbl'>" + model.IFSCCode + "</span></b></td></tr>" +
                    "<tr><td colspan='2'>Form/Control No: <b><span class='v-lbl'>" + _formNo.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>Pay Due Date: <b><span class='v-lbl'>" + _dueDate + "</span></b></td></tr>" +
                "</table>";
            return content;
        }
        public static string GetOtherApplicantTemplate(ChallanViewModel model)
        {
            string content = string.Empty;

            content = "<table class='tbl-aplicant' style='width:100%;'>";
            content = content + "<tr><td class='td-apl' colspan='2'>Property:<b><span class='v-lbl'> Sector-" + model.Sector + ", Block-" + model.Block + ", Plot/Flat No-" + model.Plot_No + "</span> </b></td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>Applicant:<b><span class='v-lbl'>" + model.Allottee + "</span></b></td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>Mobile No: <b><span class='v-lbl'>" + model.Mobile_No + "</span></b></td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>E-mail: <b><span class='v-lbl'>" + model.Email + "</span></b></td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>PAN No:<b><span class='v-lbl'>" + model.PAN + "</span></b> </td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>GST No:<b><span class='v-lbl'>" + model.GST_No + "</span></b> </td></tr>";
            content = content + "<tr><td class='td-apl' colspan='2'>Address: <b><span class='v-lbl'>" + model.Address + "</span></b></td></tr>";
            content = content + "</table>";
            return content;
        }
        public static string GetOtherChargesTemplate(ChallanViewModel model)
        {
            List<ChallanTransViewModel> tempDataList = model.TransactionHeadList;
            string content = string.Empty;
            int count = 1;
            decimal? total = 0;
            content = "<table style='width:100%;'><tr style=''><td class='tr-no'>S.No</td><td class='td-head'>Account Head</td><td class='td-amount' style='text-align:right;'>Amount</td>";
            foreach (var data in tempDataList)
            {
                content = content + "<tr><td class='i-no'>" + count + "</td><td class='td-head v-lbl'>" + data.ReceiptSubHead.ToUpperInvariant() + "</td><td class='td-amount v-lbl' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)data.HeadAmount) + "</td></tr>";
                count++;
                total = total + data.HeadAmount;
            }
            content = content + "<tr  style=''><td class='i-no'></td><td class='td-head v-lbl' style='text-align:right;'><b>Total: </b></td><td class='td-amount v-lbl' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)total) + "</td></tr>";
            content = content + "<tr  style=''><td class='i-no v-lbl' colspan='3' style=''><b>" + Utility.ConvertNumberIntoWords((long)total).ToUpperInvariant() + "</b></td></tr>";
            content = content + "</table>";
            return content;
        }

        //ONLINE
        public static string GetOnlineChallanHeaderTemplate(ChallanViewModel model, string HeaderName)
        {
            //string today = model.DisplayType.ToUpperInvariant() == "VIEW" ? ((DateTime)model.Created_Date).ToString("dd/MMM/yyyy", CultureInfo.InvariantCulture) : DateTime.Now.ToString("dd/MMM/yyyy", CultureInfo.InvariantCulture);
            string today = DateTime.Now.ToString("dd-MMM-yyyy");
            if (!string.IsNullOrEmpty(model.DisplayType))
            {
                today = model.DisplayType.ToUpperInvariant() == "VIEW" ? ((DateTime)model.Created_Date).ToString("dd-MMM-yyyy") : DateTime.Now.ToString("dd-MMM-yyyy");
            }
            string bill_date = model.PayDueDate != null ? model.PayDueDate.Value.ToString("dd-MMM-yyyy") : (model.DueDate != null ? model.DueDate.Value.ToString("dd-MMM-yyyy") : "");
            var rid_val = model.Rid != null ? model.Rid.ToString() : "";
            string content = "<div id='authorityChallan' style='page-break-before:always;overflow:auto'>" +
                "<table style='width:100%;'>" +
                    "<tr><td style='width:25%;'><b><span class='v-lbl'>" + model.BankName.ToUpperInvariant() + "</span></b></td><td colspan='2' class='v-lbl'><center><b>" + today.ToUpperInvariant() + "</b></center></td><td style='text-align:right;width:25%;'><b><span class='v-lbl'>" + "ONLINE" + "</span></b></td></tr>" +
                    "<tr><td colspan='4'><center><h4 class='h4-noida'><b>NEW OKHLA INDUSTRIAL DEVELOPMENT AUTHORITY</b></h4></center></td></tr>" +
                    "<tr><td colspan='4'><center><h6 class='h6-noida'><b>MAIN ADMINISTRATIVE BUILDING, SECTOR-6,NOIDA</b></h6></center></td></tr>" +
                    "<tr><td colspan='4'><center><h6 class='h6-noida'><b>GAUTAMBUDHA NAGAR, UTTAR PRADESH, 201301</b></h6></center></td></tr>" +
                    "<tr><td colspan='4'><center><h5 class='h5-noida'><b>GST No: " + FMSConstant.NOIDA_GST_NO + "</b></h5></center></td></tr>" +
                    "<tr><td colspan='2'>Registration Id: <b><span class='v-lbl'>" + rid_val + "</span></b></td><td colspan='2' style='text-align:right;'>Challan No:<b><span class='v-lbl'>" + model.Challan_Id + "</span></b></td></tr>" +
                    "<tr><td colspan='2'>Department: <b><span class='v-lbl'>" + model.DepartmentName.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>Account No: <b><span class='v-lbl'>" + "ONLINE" + "</span></b></td></tr>" +
                    "<tr><td colspan='2'>Division: <b><span class='v-lbl'>" + model.Division.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>IFSC Code: <b><span class='v-lbl'>" + model.IFSCCode + "</span></b></td></tr>" +
                    "<tr><td colspan='2'>Form/Control No: <b><span class='v-lbl'>" + model.ConsumerNumber + "</span></b></td><td colspan='2' style='text-align:right;'>Pay Due Date: <b><span class='v-lbl'>" + bill_date + "</span></b></td></tr>" +
                    //"<tr><td colspan='4'>Applicant: <b><span class='v-lbl'>" + model.Allottee.ToUpperInvariant() + "</span></b></td></tr>" +
                "</table>";
            return content;
        }
        public static string GetOnlineChallanFooterTemplate(ChallanViewModel model)
        {
            //string _today = model.DisplayType.ToUpperInvariant() == "VIEW" ? ((DateTime)model.Created_Date).ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture) : DateTime.Now.ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture);
            string _today = DateTime.Now.ToString("dd-MMM-yyyy");
            if (!string.IsNullOrEmpty(model.DisplayType))
            {
                _today = model.DisplayType.ToUpperInvariant() == "VIEW" ? ((DateTime)model.Created_Date).ToString("dd-MMM-yyyy") : DateTime.Now.ToString("dd-MMM-yyyy");
            }
            string content = "<table style='width:100%;'>" +
                    "<tr style='padding-top:15px;margin-top:2px;'><td colspan='3'>" +
                            "<p>Please find enclosed herewith Online payment Dated " +
                                "<span style='font-weight:800'>" + _today + "</span> for Rs. " +
                                "<span style='font-weight:800'>" + model.TotalAmount + "</span> Drawn On " +
                                "<span style='font-weight:800'>" + model.DebitAccountNo + "</span> " +
                                " against above mentioned account/receipt head the payment of property/service charges to me by NOIDA Authority." +
                             "</p>" +
                     "</td></tr>" +
                     "<tr><td colspan='3' style='padding-top:5px;'><p><b>Declaration: We hereby declare that all the above informations are correct to the best of our knowledge. In case of false or misleading information, we would be liable for it.</b></p></td></tr>" +
                     "<tr><td colspan='3' style='height:8px;'></td></tr>" +
                    "<tr><td colspan='3' style='padding-top:5px;'>" +
                        "<p class='p-note' style='font-size:11px;font-weight:bold;'>Note: </p>" +
                        "<p class='p-note' style='font-size:11px;'>(1) Payment alone will not accrue any right to allottee.</p>" +
                        "<p class='p-note' style='font-size:11px;'>(2) Notwithstanding any request of the allotee the payment, made by the allotee shall be first adjusted towards the interest due, if any, and the balance shall be adjusted towards the annual leaserent and the installment respectively.</p>" +
                        "<p class='p-note' style='font-size:11px;'>(3)<b>Allottee will pay GST by Reverse Charge Mechanism against Property. Authority's GST No: 09AAALN0120A1ZV</b></p>" +
                        "<p class='p-note' style='font-size:11px;'>(4)<b>Make the payment within validity days else the authority will not entertain later.</b></p>" +
                        "<p class='p-note' style='font-size:11px;'>(5)<b>Currently Authority is not accepting Payment through IMPS/UPI.</b></p>" +
                     "</td></tr></table>" +
                     "<hr style='display:block; margin-left:auto;margin-right:auto;margin-top:0;margin-bottom:0;border-style=inset;border-width;1px;'></div><br/>";

            return content;
        }

        public static string GetChallanFooterTemplate(ChallanViewModel model)
        {
            string content = "<table><tr style='padding-top:15px;'><td colspan='3'><p>Please find enclosed herewith Draft/Pay order No./Cash_________________  Dated_________________ for Rs.________________Drawn On" +
                        "________________  against above mentioned account head the payment of property Allotted / Lease / Sublease /Rent or any charges to me by NOIDA Authority." +
                    "</p></td></tr>" +
                    "<tr><td colspan='3' style='padding-top:5px;'><p><b>Declaration: We hereby declare that all the above informations are correct to the best of our knowledge. In case of false or misleading information, we would be liable for it.</b></p></td></tr>" +
                    "<tr><td colspan='3' style='height:8px;'></td></tr>" +
                    "<tr><td><b>Authorised Signatory</b></td><td></td><td style='text-align:right;'><b>Depositor Signature</b></td></tr>" +
                    "<tr><td colspan='3'>" +
                        "<table style='width:100%;border:1px solid;'>" +
                            "<tr><td colspan=9 ><center style='border-bottom:1px solid black;'><b> Details of Notes </b></center></td></tr>" +
                            "<tr class='tr-notetype' style='border-bottom:1px solid black;padding-bottom:2px'><td style='border-right:1px solid black;'><center>2000*</center></td><td style='border-right:1px solid black;'><center>500*</center></td><td style='border-right:1px solid black;'><center>200*</center></td><td style='border-right:1px solid black;'><center>100*</center></td><td style='border-right:1px solid black;'><center>50*</center></td><td  style='border-right:1px solid black;'><center>20*</center></td><td style='border-right:1px solid black;'><center>10*</center></td><td style='border-right:1px solid black;'><center>5*</center></td><td>Total</td></tr>" +
                            "<tr style='padding-top:2px;padding-bottom:2px'><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td>&nbsp;</td></tr>" +
                        "</table>" +
                    "</td></tr>" +
                    "<tr><td colspan='3'>" +
                            "<p style='font-size:11px;'><b>Note: </b></p>" +
                            "<p style='font-size:11px;'>(1)<b>Payment alone will not accrue any right to allottee.</b></p>" +
                            "<p style='font-size:11px;'>(2)<b>Notwithstanding any request of the allotee the payment, made by the allotee shall be first adjusted towards the interest due, if any, and the balance shall be adjusted towards the annual leaserent and the installment respectively.</b></p>" +
                            "<p style='font-size:11px;'>(3)<b>Allottee will pay GST by Reverse Charge Mechanism against Property. Authority's GST No: 09AAALN0120A1ZV</b></p>" +
                            "<p style='font-size:11px;'>(4)<b>Applicant/Allottee will be liable for GST reversal charge mechanism in case of invalid GST No provided by them.</b></p>" +
                            "<p style='font-size:11px;'>(5)<b>Make the payment within validity days else the authority will not entertain later.</b></p>" +
                            "<p style='font-size:11px;'>(6)<b>IMPS/UPI payments are not legaly recognized by Authority.</b></p>" +
                     "</td></tr>" +
                     "<hr style='display:block; margin-left:auto;margin-right:auto;margin-top:0;margin-bottom:0;border-style=inset;border-width;1px;'></table></div>";

            return content;
        }
    }
}
