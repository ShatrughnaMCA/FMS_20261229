using NST.Noida.ERP.FMS.Common;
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

namespace NST.Noida.ERP.FMS.Service
{
    public static class ChallanTemplate
    {
        public static string GetApplicantTable(ReceiptChallanViewModel model)
        {
            string content = string.Empty;
           
            content = "<table class='tbl-aplicant' style='width:100%;'>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>Property: <b><span class='v-lbl'> Sector-" + model.Sector + ", Block-" + model.Block + ", Plot/Flat No-" + model.PlotNo + " </span></b></td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>Applicant: <b><span class='v-lbl'>" + model.Applicant + "</span></b></td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>Mobile No: <b><span class='v-lbl'>" + model.MobileNo + "</span></b></td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>E-mail: <b><span class='v-lbl'>" + model.Email + "</span></b></td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>PAN No.:<b><span class='v-lbl'>" + model.PAN + "</span></b> </td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>GST No.:<b><span class='v-lbl'>" + model.GSTNo + "</span></b> </td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>Address: <b><span class='v-lbl'>" + model.Address + "</span></b></td></tr>";
            content = content + "</table>";
            
            return content;
        }
        public static string GetChallanChargesTable(ReceiptChallanViewModel model)
        {
            string content = string.Empty;
            int count = 1;
            decimal? total = 0;
            content = "<table style='width:100%;'><tr style=''><td class='tr-no'>S.No</td><td class='td-head'>Account Head</td><td class='td-amount' style='text-align:right;'>Amount</td></tr>";
            foreach (var data in model.ReceiptTransactionList)
            {
                content = content + "<tr  style=''><td class='i-no'>" + count + "</td><td class='td-head'><b><span class='v-lbl'>" + data.ReceiptSubHead + "</span></b></td><td class='td-amount v-lbl' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)data.HeadAmount) + "</td></tr>";
                count++;
                total = total + data.HeadAmount;
            }
            content = content + "<tr><td class='i-no'></td><td class='td-head' style='text-align:right;'><b>Total: </b></td><td class='td-amount td-total-amount v-lbl' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)total) + "</td></tr>";
            content = content + "<tr><td class='i-no' colspan='3'style=''><b><span class='lbl-amount'>" + Utility.ConvertNumberIntoWords((long)total).ToUpperInvariant() + " ONLY</span></b></td></tr>";
            content = content + "</table>";
            return content;
        }
        public static string GetChallanHeaderTemplate(ReceiptChallanViewModel model, string HeaderName)
        {
            string today = model.CreatedDate != null ? model.CreatedDate.Value.ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture) : DateTime.Now.ToString("dd-MMM-yyyy",CultureInfo.CurrentCulture);
            string _dueDate = model.DueDate != null ? model.DueDate.Value.ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture) : "";
            string _formNo = string.IsNullOrEmpty(model.FormNumber) ? (model.ControlNo == null ? "" : model.ControlNo.ToString()) : model.FormNumber;
            var rid_lbl = "Registration Id: ";
            var rid_val = model.RegistrationId != null ? model.RegistrationId.ToString() : "";
            string content = "<div id='authorityChallan' style='page-break-before:always;overflow:auto'>"+
                "<table style='width:100%;'>" +
                    "<tr><td colspan='4'><center><h4 class='h4-pmode' style='padding-top:0px;'><b>" + model.PaymentMode.ToUpperInvariant() + "</b></h4></center></td></tr>" +
                    "<tr><td class='v-lbl' style='width:25%;'><b>" + model.BankName.ToUpperInvariant() + "</b></td><td colspan='2' class='v-lbl'><center><b>" + today.ToUpperInvariant() + "(VALIDITY 30 DAYS)</b></center></td><td class='v-lbl' style='text-align:right;width:25%;'><b>" + HeaderName.ToUpperInvariant() + "</b></td></tr>" +
                    "<tr><td colspan='4'><center><h4 class='h4-noida'><b>NEW OKHLA INDUSTRIAL DEVELOPMENT AUTHORITY</b></h4></center></td></tr>" +
                    "<tr><td colspan='4'><center><h6 class='h6-noida'><b>MAIN ADMINISTRATIVE BUILDING, SECTOR-6, NOIDA</b></h6></center></td></tr>" +
                    "<tr><td colspan='4'><center><h6 class='h6-noida'><b>GAUTAMBUDHA NAGAR, UTTAR PRADESH, 201301</b></h6></center></td></tr>" +
                    "<tr><td colspan='4'><center><h5 class='h5-noida'><b>GST No: " + FMSConstant.NOIDA_GST_NO + "</b></h5></center></td></tr>" +
                    "<tr><td colspan='2'>" + rid_lbl + "<b><span class='v-lbl'>" + rid_val + "</span></b></td><td colspan='2' style='text-align:right;'>Challan No:<b><span class='v-lbl'>" + model.ChallanId + "</span></b></td></tr>" +
                    "<tr><td colspan='2'>Department: <b><span class='v-lbl'>" + model.Department.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>Account No: <b><span class='v-lbl'>" + model.AccountNo + "</span></b></td></tr>" +
                    "<tr><td colspan='2'>Property Type: <b><span class='v-lbl'>" + model.PropertyType.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>IFSC Code: <b><span class='v-lbl'>" + model.IFSCCode + "</span></b></td></tr>" +
                    "<tr><td colspan='2'>Form/Control No: <b><span class='v-lbl'>" + _formNo.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>Pay Due Date: <b><span class='v-lbl'>" + _dueDate + "</span></b></td></tr>" +
                "</table>";
            return content;
        }
        public static string GetChallanFooterTemplate(ReceiptChallanViewModel model)
        {
            string content = "<table><tr style='padding-top:15px;'><td colspan='3'><p>Please find enclosed herewith Draft/Pay order No./Cash_________________  Dated_________________ for Rs.________________Drawn On" +
                        "________________  against above mentioned account head the payment of property Allotted / Lease / Sublease /Rent or any charges to me by NOIDA Authority." +
                    "</p></td></tr>" +
                    "<tr><td colspan='3' style='padding-top:5px;'><p><b>Declaration: We hereby declare that all the above informations are correct to the best of our knowledge. In case of false or misleading information, we would be liable for it.</b></p></td></tr>" +
                    "<tr><td colspan='3' style='height:8px;'></td></tr>" +
                    "<tr><td><b>Authorised Signatory</b></td><td></td><td style='text-align:right;'><b>Depositor Signature</b></td></tr>" +
                    "<tr><td colspan='3'>"+
                        "<table style='width:100%;border:1px solid;'>"+
                            "<tr><td colspan=9 ><center style='border-bottom:1px solid black;'><b> Details of Notes </b></center></td></tr>" +
                            "<tr class='tr-notetype' style='border-bottom:1px solid black;padding-bottom:2px'><td style='border-right:1px solid black;'><center>2000*</center></td><td style='border-right:1px solid black;'><center>500*</center></td><td style='border-right:1px solid black;'><center>200*</center></td><td style='border-right:1px solid black;'><center>100*</center></td><td style='border-right:1px solid black;'><center>50*</center></td><td  style='border-right:1px solid black;'><center>20*</center></td><td style='border-right:1px solid black;'><center>10*</center></td><td style='border-right:1px solid black;'><center>5*</center></td><td>Total</td></tr>" +
                            "<tr style='padding-top:2px;padding-bottom:2px'><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td>&nbsp;</td></tr>"+
                        "</table>"+
                    "</td></tr>" +
                    "<tr><td colspan='3'>"+
                            "<p style='font-size:11px;'><b>Note: </b></p>" +
                            "<p style='font-size:11px;'>(1)<b>Payment alone will not accrue any right to allottee.</b></p>" +
                            "<p style='font-size:11px;'>(2)<b>Notwithstanding any request of the allotee the payment, made by the allotee shall be first adjusted towards the interest due, if any, and the balance shall be adjusted towards the annual leaserent and the installment respectively.</b></p>" +
                            "<p style='font-size:11px;'>(3)<b>Allottee will pay GST by Reverse Charge Mechanism against Property. Authority's GST No: 09AAALN0120A1ZV</b></p>"+
                            "<p style='font-size:11px;'>(4)<b>Make the payment within validity days else the authority will not entertain later.</b></p>" +
                            "<p style='font-size:11px;'>(5)<b>Currently Authority is not accepting Payment through IMPS/UPI. Allottee are requested to use the same payment methods printed in their challan</b></p>" +
                     "</td></tr>" +
                     "<hr style='display:block; margin-left:auto;margin-right:auto;margin-top:0;margin-bottom:0;border-style=inset;border-width;1px;'></table></div>";

            return content;
        }

        //ONLINE CHALLAN
        public static string GetOnlineChallanHeaderTemplate(ReceiptChallanViewModel model, string HeaderName)
        {
            string today = model.CreatedDate != null ? ((DateTime)model.CreatedDate).ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture) : DateTime.Now.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture);

            var rid_lbl = "Registration Id: ";
            var rid_val = model.RegistrationId != null ? model.RegistrationId.ToString() : "";
            string content = "<div id='authorityChallan' style='page-break-before:always;overflow:auto'>"+
                "<table style='width:100%;'>"+
                    "<tr><td style='width:25%;'><b><span class='v-lbl'>" + "NET BANKING" + "</span></b></td><td colspan='2' class='v-lbl'><center><b>" + today.ToUpperInvariant() + "</b></center></td><td style='text-align:right;width:25%;'><b><span class='v-lbl'>" + "ONLINE" + "</span></b></td></tr>" +
                    "<tr><td colspan='4'><center><h4 class='h4-noida'><b>NEW OKHLA INDUSTRIAL DEVELOPMENT AUTHORITY</b></h4></center></td></tr>" +
                    "<tr><td colspan='4'><center><h6 class='h6-noida'><b>MAIN ADMINISTRATIVE BUILDING, SECTOR-6,NOIDA</b></h6></center></td></tr>" +
                    "<tr><td colspan='4'><center><h6 class='h6-noida'><b>GAUTAMBUDHA NAGAR, UTTAR PRADESH, 201301</b></h6></center></td></tr>" +
                    "<tr><td colspan='4'><center><h5 class='h5-noida'><b>GST No: " + FMSConstant.NOIDA_GST_NO + "</b></h5></center></td></tr>" +
                    "<tr><td colspan='2'>" + rid_lbl + "<b><span class='v-lbl'>" + rid_val + "</span></b></td><td colspan='2' style='text-align:right;'>Challan No:<b><span class='v-lbl'>" + model.ChallanId + "</span></b></td></tr>" +
                    "<tr><td colspan='2'>Department: <b><span class='v-lbl'>" + model.Department.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>Account No: <b><span class='v-lbl'>" + "ONLINE" + "</span></b></td></tr>"+
                "</table>";
            return content;
        }
        public static string GetOnlineChallanFooterTemplate(ReceiptChallanViewModel model)
        {
            string content = "<table style='width:100%;'>" +
                    "<tr style='padding-top:15px;margin-top:2px;'><td colspan='3'>" +
                            "<p>Please find enclosed herewith Online payment Dated " +
                                "<span style='font-weight:800'>" + model.DepositDate.Value.ToShortDateString() + "</span> for Rs. " +
                                "<span style='font-weight:800'>" + model.TotalAmount + "</span> Drawn On " +
                                "<span style='font-weight:800'>" + model.DebitAccountNo + "</span> " +
                                " against above mentioned account/receipt head the payment of property/service charges to me by NOIDA Authority." +
                             "</p>" +
                     "</td></tr>" +
                     "<tr><td colspan='3' style='padding-top:5px;'><p><b>Declaration: We hereby declare that all the above informations are correct to the best of our knowledge. In case of false or misleading information, we would be liable for it.</b></p></td></tr>" +
                     "<tr><td colspan='3' style='height:8px;'></td></tr>" +
                    "<tr><td colspan='3'><p class='p-note' style='font-size:11px;font-weight:bold;'>Note: </p>" +
                        "<p class='p-note' style='font-size:11px;'>(1)Payment alone will not accrue any right to allottee.</p>" +
                        "<p class='p-note' style='font-size:11px;'>(2)Notwithstanding any request of the allotee the payment, made by the allotee shall be first adjusted towards the interest due, if any, and the balance shall be adjusted towards the annual leaserent and the installment respectively.</p>" +
                        "<p class='p-note' style='font-size:11px;'>(3)<b>Allottee will pay GST by Reverse Charge Mechanism against Property. Authority's GST No: 09AAALN0120A1ZV</b></p>"+
                        "<p class='p-note' style='font-size:11px;'>(4)<b>Make the payment within validity days else the authority will not entertain later.</b></p>" +
                        "<p class='p-note' style='font-size:11px;'>(5)<b>Currently Authority is not accepting Payment through IMPS/UPI.</b></p>" +
                     "</td></tr></table>" +
                     "<hr style='display:block; margin-left:auto;margin-right:auto;margin-top:0;margin-bottom:0;border-style=inset;border-width;1px;'></div><br/>";

            return content;
        }


        //EMPLOYEE CHALLAN
        public static string GetChallanHeaderTemplateForEmployee(ReceiptChallanViewModel model, string HeaderName)
        {
            string today = model.CreatedDate != null ? ((DateTime)model.CreatedDate).ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture) : DateTime.Now.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture);
            string _chequeDate = model.ChequeDate != null ? ((DateTime)model.ChequeDate).ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture) : "";
            string _dueDate = model.DueDate != null ? ((DateTime)model.DueDate).ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture) : "";

            string content = "<div id='authorityChallan' style='page-break-before:always;overflow:auto'><table style='width:100%;'>" +
                "<tr><td colspan='4'><center><h4 class='h4-pmode' style='padding-top:0px;'><b>" + model.PaymentMode.ToUpperInvariant() + "</b></h4></center></td></tr>" +
                "<tr><td class='v-lbl' style='width:25%;'><b>" + model.BankName.ToUpperInvariant() + "</b></td><td colspan='2' class='v-lbl'><center><b>" + today.ToUpperInvariant()  + "(VALIDITY 30 DAYS)</b></center></td><td class='v-lbl' style='text-align:right;width:25%;'><b>" + HeaderName.ToUpperInvariant() + "</b></td></tr>" +
                "<tr><td colspan='4'><center><h4 class='h4-noida'><b>NEW OKHLA INDUSTRIAL DEVELOPMENT AUTHORITY</b></h4></center></td></tr>" +
                "<tr><td colspan='4'><center><h6 class='h6-noida'><b>MAIN ADMINISTRATIVE BUILDING, SECTOR-6, NOIDA</b></h6></center></td></tr>" +
                "<tr><td colspan='4'><center><h6 class='h6-noida'><b>GAUTAMBUDHA NAGAR, UTTAR PRADESH, 201301</b></h6></center></td></tr>" +
                "<tr><td colspan='4'><center><h5 class='h5-noida'><b>GST No: " + FMSConstant.NOIDA_GST_NO + "</b></h5></center></td></tr>" +
                "<tr><td colspan='2'>Employee Code: <b><span class='v-lbl'>" + "" + "</span></b></td><td colspan='2' style='text-align:right;'>Challan No:<b><span class='v-lbl'>" + model.ChallanId + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Department: <b><span class='v-lbl'>" + model.Department + "</span></b></td><td colspan='2' style='text-align:right;'>Account No:<b><span class='v-lbl'>" + model.AccountNo + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Cheque No: <b><span class='v-lbl'>" + model.ChequeNumber + "</span></b></td><td colspan='2'  style='text-align:right;'>IFSC Code: <b><span class='v-lbl'>" + model.IFSCCode + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Cheque Date: <b><span class='v-lbl'>" + _chequeDate.ToUpperInvariant() + "</span></td><td colspan='2'  style='text-align:right;'>Pay Due Date: <b><span class='v-lbl'>" + _dueDate.ToUpperInvariant() + "</span></b></td></tr>" +
                "</table>";
            return content;
        }
        public static string GetChallanChargesTableForEmployee(ReceiptChallanViewModel model)
        {
            string content = string.Empty;
            int count = 1;
            int step = 0;
            decimal? total = 0;

            var emplist = model.ReceiptTransactionList.OrderBy(c => c.EmployeeName).ToList();
            var tempEmpName = string.Empty;
            //content = "<table style='width:100%;'><tr><td style='width:100%;border-right:0px;'>";
            content = "<table style='width:100%;min-height:150px;'><tr><td class='td-Emp w-35'>Employee/Applicant</td><td class='w-5'>S.No</td><td class='td-head w-40'>Account Head</td><td class='td-amount w-20' style='text-align:right;'>Amount</td></tr>";
            foreach (var data in emplist)
            {
                if (string.IsNullOrEmpty(tempEmpName))
                {
                    content = content + "<tr><td class='i-no v-lbl w-35'>" + data.EmployeeName + "</td>" +
                        "<td colspan='3' class='w-80'><table style='width:100%;'><tr>" + "<td class='i-no v-lbl w-10'>" + count + "</td><td class='td-head v-lbl w-60'>" + data.ReceiptSubHead + "</td><td class='td-amount v-lbl w-30' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)data.HeadAmount) + "</td></tr>";

                    step = 1;
                }
                else
                {
                    if (tempEmpName == data.EmployeeName)
                    {
                        content = content + "<tr><td class='i-no w-10'>" + count + "</td><td class='td-head v-lbl w-60'>" + data.ReceiptSubHead + "</td><td class='td-amount v-lbl w-30' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)data.HeadAmount) + "</td></tr>";
                        step = 2;
                    }
                    else
                    {
                        count = 1;
                        content = content + "</table></td></tr>"+
                            "<tr><td class='i-no v-lbl w-35'>" + data.EmployeeName + "</td>" +
                            "<td colspan='3' class='w-80'><table style='width:100%;'><tr>" + "<td class='i-no v-lbl w-10'>" + count + "</td><td class='td-head v-lbl w-60'>" + data.ReceiptSubHead + "</td><td class='td-amount v-lbl w-30' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)data.HeadAmount) + "</td></tr>";
                        step = 3;
                    }
                }
                
                count++;
                total = total + data.HeadAmount;

                tempEmpName = data.EmployeeName;
            }
            content = content + "</table></td></tr>";
            //content = content + "<tr><td class='i-no'></td><td class='i-no'></td><td class='td-head v-lbl' style='text-align:right;'>Total: </td><td class='td-amount v-lbl' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)total) + "</td></tr>";
            //content = content + "<tr><td colspan='4' class='lbl-amount'><b>" + Utility.ConvertNumberIntoWords((long)total).ToUpperInvariant() + " ONLY" + "</b></td></tr>";
            content = content + "<tr class='tr-top-border' style='border-top:1px solid black;'><td class='i-no'></td><td class='i-no'></td><td class='td-head v-lbl' style='text-align:right;'>Total: </td><td class='td-amount v-lbl' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)total) + "</td></tr>";
            content = content + "<tr><td colspan='4' class='lbl-amount'><b>" + Utility.ConvertNumberIntoWords((long)total).ToUpperInvariant() + " ONLY" + "</b></td></tr></table>";
            content = content + "</table>";
            return content;
        }
        public static string GetChallanFooterTemplateForEmployee(ReceiptChallanViewModel model)
        {
            string content = "<table style='width:100%;'><tr style='padding-top:15px;margin-top:2px;'><td colspan='3'>" +
                            "<p>Please find enclosed herewith Draft/Pay order No./Cash "+
                                "<span style='font-weight:800'>" + model.ChequeNumber + "</span> Dated "+
                                "<span style='font-weight:800'>" + model.ChequeDate.Value.ToShortDateString() + "</span> for Rs. "+
                                "<span style='font-weight:800'>" + model.DepositedAmount + "</span> Drawn On "+
                                "<span style='font-weight:800'>" + model.ReceivedBank + "</span> "+
                                " against above mentioned account head the payment of property Allotted / Lease / Sublease /Rent or any charges to me by NOIDA Authority. This Cheque is received from "+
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
                        "<p style='font-size:11px;'>(1)Payment alone will not accrue any right to allottee.</p>" +
                        "<p style='font-size:11px;'>(2)Notwithstanding any request of the allotee the payment, made by the allotee shall be first adjusted towards the interest due, if any, and the balance shall be adjusted towards the annual leaserent and the installment respectively.</p>" +
                        "<p style='font-size:11px;'>(3)<b>Allottee will pay GST by Reverse Charge Mechanism against Property. Authority's GST No: 09AAALN0120A1ZV</b></p>"+
                        "<p style='font-size:11px;'>(4)<b>Make the payment within validity days else the authority will not entertain later.</b></p>" +
                        "<p style='font-size:11px;'>(5)<b>Currently Authority is not accepting Payment through IMPS/UPI. Allottee are requested to use the same payment methods printed in their challan</b></p>" +
                     "</td></tr>";
            if(model.ChallanType == "Finance")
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
        public static string GetChallanHeaderTemplateForOther(ReceiptChallanViewModel model, string HeaderName)
        {
            string today = model.CreatedDate != null ? ((DateTime)model.CreatedDate).ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture) : DateTime.Now.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture);
            string _dueDate = model.DueDate != null ? ((DateTime)model.DueDate).ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture) : "";
            string _formNo = string.IsNullOrEmpty(model.FormNumber) ? (model.ControlNo == null ? "" : model.ControlNo.ToString()) : model.FormNumber;
            string content = "<div id='authorityChallan' style='page-break-before:always;overflow:auto'><Table style='width:100%;'>" +
                "<tr><td colspan='4'><center><h4 class='h4-pmode' style='padding-top:0px;'><b>" + model.PaymentMode.ToUpperInvariant() + "</b></h4></center></td></tr>" +
                "<tr><td class='v-lbl' style='width:25%;'><b>" + model.BankName.ToUpperInvariant() + "</b></td><td colspan='2' class='v-lbl'><center><b>" + today + "(VALIDITY 30 DAYS)</b></center></td><td class='v-lbl' style='text-align:right;width:25%;'><b>" + HeaderName.ToUpperInvariant() + "</b></td></tr>" +
                "<tr><td colspan='4'><center><h4 class='h4-noida'><b>NEW OKHLA INDUSTRIAL DEVELOPMENT AUTHORITY</b></h4></center></td></tr>" +
                "<tr><td colspan='4'><center><h6 class='h6-noida'><b>MAIN ADMINISTRATIVE BUILDING, SECTOR-6, NOIDA</b></h6></center></td></tr>" +
                "<tr><td colspan='4'><center><h6 class='h6-noida'><b>GAUTAMBUDHA NAGAR, UTTAR PRADESH, 201301</b></h6></center></td></tr>" +
                "<tr><td colspan='4'><center><h5 class='h5-noida'><b>GST No: " + FMSConstant.NOIDA_GST_NO + "</b></h5></center></td></tr>" +
                "<tr><td colspan='2'>Department: <b><span class='v-lbl'>" + model.Department.ToUpperInvariant() + "</span></b></td><td colspan='2' style='text-align:right;'>Challan No:<b><span class='v-lbl'>" + model.ChallanId + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Division: <b><span class='v-lbl'>" + model.Division.ToUpperInvariant() + "</span></b></td><td colspan='2' style='text-align:right;'>Account No:<b><span class='v-lbl'>" + model.AccountNo + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Property Type: <b><span class='v-lbl'>" + model.PropertyType.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>IFSC Code: <b><span class='v-lbl'>" + model.IFSCCode + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Form/Control No: <b><span class='v-lbl'>" + _formNo.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>Pay Due Date: <b><span class='v-lbl'>" + _dueDate + "</span></b></td></tr>" +
                "</Table>";
            return content;
        }

        //FOR JAL CHALLAN to do
        public static string GetJalChallanChargesTable(JalPaymentMasterVM model)
        {
            string content = string.Empty;
            int count = 1;
            decimal? total = 0;
            content = "<Table style='width:100%;'><tr style=''><td class='tr-no'>S.No</td><td class='td-head'>Account Head</td><td class='td-amount' style='text-align:right;'>Amount</td>";
            foreach (var data in model.JalPayemntMasterTransList)
            {
                content = content + "<tr  style=''><td class='i-no'>" + count + "</td><td class='td-head'>" + data.ReceiptSubHead + "</td><td class='td-amount' style='text-align:right;'>" + data.Amount.Value.ToString("#,##",CultureInfo.CurrentCulture) + "</td></tr>";
                count++;
                total = total + data.Amount;
            }
            content = content + "<tr  style=''><td class='i-no'></td><td class='td-head' style='text-align:right;'><b>Total: </b></td><td class='td-amount td-total-amount' style='text-align:right;'>" + total.Value.ToString("#,##", CultureInfo.InvariantCulture) + "</td></tr>";
            content = content + "<tr  style=''><td class='i-no' colspan='3'style=''><b>In Words:" + Utility.ConvertNumberIntoWords((long)total) + "</b></td></tr>";
            content = content + "</Table>";
            return content;
        }
        public static string GetJalChallanApplicantTable(JalPaymentMasterVM model)
        {
            string content = string.Empty;
            content = "<Table class='tbl-aplicant' style='width:100%;'>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>Property: <b> Sector-" + model.SectorName + ", Block-" + model.BlockName + ", Plot/Flat No-" + model.PlotFlatNo + " </b></td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>Applicant: <b>" + model.Applicant + "</b></td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>GST No:<b>" + model.GSTNo + "</b> </td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>PAN No:<b></b> </td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>E-mail: <b></b></td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>Mobile No: <b>" + model.MobileNo + "</b></td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>Address: <b>" + model.Address + "</b></td></tr>";
            content = content + "</Table>";
            return content;
        }

        public static string GetJalChallanFooterTemplate(JalPaymentMasterVM model)
        {
            string content = "<Table><tr style='padding-top:15px;'><td colspan='3'><p>Please find enclosed herewith Draft/Pay order No./Cash________________  Dated________________ for Rs.____________Drawn On" +
                        "________________  against above mentioned account head the payment of property Allotted / Lease / Sublease /Rent or any charges to me by NOIDA Authority." +
                    "</p></td></tr>" +
                    "<tr><td colspan='3' style='height:8px;'></td></tr>" +
                    "<tr><td><b>Authorised Signatory</b></td><td></td><td style='text-align:right;'><b>Depositor Signature</b></td></tr>" +
                    "<tr><td colspan='3'>"+
                        "<table style='width:100%;border:1px solid;'>"+
                                "<tr><td colspan=9 ><center style='border-bottom:1px solid black;'><b> Details of Notes </b></center></td></tr>" +
                                "<tr class='tr-notetype' style='border-bottom:1px solid black;padding-bottom:2px'><td style='border-right:1px solid black;'><center>2000*</center></td><td style='border-right:1px solid black;'><center>500*</center></td><td style='border-right:1px solid black;'><center>200*</center></td><td style='border-right:1px solid black;'><center>100*</center></td><td style='border-right:1px solid black;'><center>50*</center></td><td  style='border-right:1px solid black;'><center>20*</center></td><td style='border-right:1px solid black;'><center>10*</center></td><td style='border-right:1px solid black;'><center>5*</center></td><td>Total</td></tr>" +
                                "<tr style='padding-top:2px;padding-bottom:2px'><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td style='border-right:1px solid black;'>&nbsp;</td><td>&nbsp;</td></tr></table></td></tr>"+
                        "</Table></td></tr>" +
                    "<tr><p style='font-size:11px;'>Note: </p>" +
                        "<p style='font-size:11px;'>(1)Payment alone will not accrue any right to allottee.</p>" +
                        "<p style='font-size:11px;'>(2)Notwithstanding any request of the allotee the payment, made by the allotee shall be first adjusted towards the interest due, if any, and the balance shall be adjusted towards the annual leaserent and the installment respectively.</p></tr>" +
                        "<p style='font-size:11px;'>(3)<b>Allottee will pay GST by Reverse Charge Mechanism against Property. Authority's GST No: 09AAALN0120A1ZV</b></p>"+
                        "<p style='font-size:11px;'>(4)<b>Make the payment within validity days else the authority will not entertain later.</b></p>" +
                        "<p style='font-size:11px;'>(5)<b>Currently Authority is not accepting Payment through IMPS/UPI. Allottee are requested to use the same payment methods printed in their challan</b></p>" +
                     "</tr>" +
                     "<hr style='display:block; margin-left:auto;margin-right:auto;margin-top:0;margin-bottom:0;border-style=inset;border-width;1px;'></Table></div>";

            return content;
        }

        public static string GetOnlineJalChallanHeaderTemplate(JalPaymentMasterVM model, string HeaderName)
        {
            string today = model.CreatedOn != null ? ((DateTime)model.CreatedOn).ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture) : DateTime.Now.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture);

            string content = "<div id='authorityChallan' style='page-break-before:auto;overflow:auto'>"+
                "<Table style='width:100%;'>"+
                    "<tr><td style='width:25%;'><b><span class='lbl-bankname'>" + "NET BANKING" + "</span></b></td><td colspan='2'><center><b>" + today + "</b></center></td><td style='text-align:right;width:25%;'><b><span class='lbl-paymentmode'>" + "ONLINE" + "</span></b></td></tr>" +
                    "<tr><td colspan='4'><center><h4 class='h4-noida'><b>NEW OKHLA INDUSTRIAL DEVELOPMENT AUTHORITY</b></h4></center></td></tr>" +
                    "<tr><td colspan='4'><center><h4 style='padding-top:0px;'><b>GST No.: " + FMSConstant.NOIDA_GST_NO + "</b></h4></center></td></tr>" +
                    "<tr><td colspan='2'>Consumer No: <b>" + model.ConsumerNo + "</b></td><td colspan='2' style='text-align:right;'>Challan No.:<b>" + model.ERPChallanId + "</b></td></tr>" +
                    "<tr><td colspan='2'>Account No.: <b>" + "Online" + "</b></td><td colspan='2'  style='text-align:right;'>Property Type: <b>" + model.Division.ToUpperInvariant() + "</b></td></tr>"+
                 "</table>";
            return content;
        }

        public static string GetJalChallanHeaderTemplate(JalPaymentMasterVM model, string HeaderName)
        {
            string today = model.CreatedOn != null ? ((DateTime)model.CreatedOn).ToString("dd-MMM-yyyy",CultureInfo.CurrentCulture) : DateTime.Now.ToString("dd-MMM-yyyy",CultureInfo.CurrentCulture);
            string content = "<div id='authorityChallan' style='page-break-before:auto;overflow:auto'>"+
                "<Table style='width:100%;'>" +
                    "<tr><td colspan='4'><center><h4 style='padding-top:0px;'><b>" + model.PaymentMode.ToUpperInvariant() + "</b></h4></center></td></tr>" +
                    "<tr><td class='lbl-bankname' style='width:25%;'><b>" + model.BankName.ToUpperInvariant() + "</b></td><td colspan='2'><center><b>" + today.ToUpperInvariant() + "(VALIDITY 30 DAYS)</b></center></td><td class='lbl-headername' style='text-align:right;width:25%;'><b>" + HeaderName.ToUpper() + "</b></td></tr>" +
                    "<tr><td colspan='4'><center><h4 class='h4-noida'><b>NEW OKHLA INDUSTRIAL DEVELOPMENT AUTHORITY</b></h4></center></td></tr>" +
                    "<tr><td colspan='4'><center><h4 style='padding-top:0px;'><b>GST No: " + FMSConstant.NOIDA_GST_NO + "</b></h4></center></td></tr>" +
                    "<tr><td colspan='2'>Consumer No: <b>" + model.ConsumerNo + "</b></td><td colspan='2' style='text-align:right;'>Challan No.:<b>" + model.ERPChallanId + "</b></td></tr>" +
                    "<tr><td colspan='2'>Account No.: <b>" + model.AccountNo + "</b></td><td colspan='2'  style='text-align:right;'>Property Type: <b>" + model.Division.ToUpperInvariant() + "</b></td></tr>" +
                    "<tr><td colspan='2'>IFSC Code: <b>" + model.IFSCCode + "</b></td></tr>"+
                 "</Table>";
            return content;
        }

        // Jal challan new
        public static string GetNoidaJalChallanHeaderTemplate(ReceiptChallanViewModel model, string HeaderName)
        {
            string today = model.CreatedDate != null ? ((DateTime)model.CreatedDate).ToString("dd-MMM-yyyy",CultureInfo.CurrentCulture) : DateTime.Now.ToString("dd-MMM-yyyy",CultureInfo.CurrentCulture);
            string _dueDate = model.DueDate != null ? ((DateTime)model.DueDate).ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture) : "";
            string _bill_dueDate = model.PaymentDueDate != null ? ((DateTime)model.PaymentDueDate).ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture) : (model.DueDate != null ? ((DateTime)model.DueDate).ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture) : "");
            string _formNo = string.IsNullOrEmpty(model.FormNumber) ? (model.ControlNo == null ? "" : model.ControlNo.ToString()) : model.FormNumber;
            string _accountNo = model.PaymentMode.ToUpperInvariant() == "ONLINE" ? "ONLINE" : model.AccountNo;

            var rid_val = model.RegistrationId == null ? "" : model.RegistrationId.ToString();
            string content = "<div id='authorityChallan' style='page-break-before:always;overflow:auto'>"+
                "<table style='width:100%;'>" +
                    "<tr><td colspan='4'><center><h4 class='h4-pmode' style='padding-top:0px;'><b>" + model.PaymentMode.ToUpperInvariant() + "</b></h4></center></td></tr>" +
                    "<tr><td class='v-lbl' style='width:25%;'><b>" + model.BankName.ToUpperInvariant() + "</b></td><td colspan='2' class='v-lbl'><center><b>" + today.ToUpperInvariant() + "(VALIDITY 30 DAYS)</b></center></td><td class='v-lbl' style='text-align:right;width:25%;'><b>" + HeaderName.ToUpperInvariant() + "</b></td></tr>" +
                    "<tr><td colspan='4'><center><h4 class='h4-noida'><b>NEW OKHLA INDUSTRIAL DEVELOPMENT AUTHORITY</b></h4></center></td></tr>" +
                    "<tr><td colspan='4'><center><h6 class='h6-noida'><b>MAIN ADMINISTRATIVE BUILDING, SECTOR-6, NOIDA</b></h6></center></td></tr>" +
                    "<tr><td colspan='4'><center><h6 class='h6-noida'><b>GAUTAMBUDHA NAGAR, UTTAR PRADESH, 201301</b></h6></center></td></tr>" +
                    "<tr><td colspan='4'><center><h5 class='h5-noida'><b>GST No: " + FMSConstant.NOIDA_GST_NO + "</b></h5></center></td></tr>" +
                    "<tr><td colspan='2'>Registration Id:<b><span class='v-lbl'>" + rid_val + "</span></b></td><td colspan='2' style='text-align:right;'>Challan No:<b><span class='v-lbl'>" + model.ChallanId + "</span></b></td></tr>" +
                    "<tr><td colspan='2'>Department: <b><span class='v-lbl'>" + model.Department.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>Account No: <b><span class='v-lbl'>" + _accountNo + "</span></b></td></tr>" +
                    "<tr><td colspan='2'>Division: <b><span class='v-lbl'>" + model.Division.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>IFSC Code: <b><span class='v-lbl'>" + model.IFSCCode + "</span></b></td></tr>" +
                    "<tr><td colspan='2'>Consumer No: <b><span class='v-lbl'>" + model.ConsumerNumber + "</span></b></td><td colspan='2' style='text-align:right;'>Pay Due Date: <b><span class='v-lbl'>" + _bill_dueDate + "</span></b></td></tr>"+
                 "</table>";
            return content;
        }

        public static string GetNoidaJalChallanChargesTemplate(ReceiptChallanViewModel model)
        {
            string content = string.Empty;
            int count = 1;
            decimal? total = 0;
            content = "<table style='width:100%;'><tr style=''><td class='tr-no'>S.No</td><td class='td-head'>Account Head</td><td class='td-amount' style='text-align:right;'>Amount</td>";
            foreach (var data in model.ReceiptTransactionList)
            {
                //if (data != null && (data.ReceiptSubHeadId == 622 || data.ReceiptSubHeadId == 633 || data.ReceiptSubHeadId == 635))
                //{
                //    data.Amount = decimal.Negate(data.Amount.Value);
                //}
                //content = content + "<tr  style=''><td class='i-no'>" + count + "</td><td class='td-head'>" + data.ReceiptSubHead + "</td><td class='td-amount' style='text-align:right;'>" + data.Amount.Value.ToString("#,##",CultureInfo.CurrentCulture) + "</td></tr>";
                content = content + "<tr  style=''><td class='i-no'>" + count + "</td><td class='td-head v-lbl'>" + data.ReceiptSubHead.ToUpperInvariant() + "</td><td class='td-amount v-lbl' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)data.HeadAmount) + "</td></tr>";
                count++;
                total = total + data.HeadAmount;
            }
            //content = content + "<tr><td class='i-no'></td><td class='td-head' style='text-align:right;'><b>Total: </b></td><td class='td-amount td-total-amount' style='text-align:right;'>" + total.Value.ToString("#,##", CultureInfo.InvariantCulture) + "</td></tr>";
            content = content + "<tr><td></td><td class='v-lbl' style='text-align:right;'><b>Total: </b></td><td class='td-amount td-total-amount v-lbl' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)total) + "</td></tr>";
            content = content + "<tr><td colspan='3' class='lbl-amount'><b>" + Utility.ConvertNumberIntoWords((long)total).ToUpperInvariant() + " ONLY</b></td></tr>";
            content = content + "</table>";
            return content;
        }

        public static string GetNoidaJalApplicantTemplate(ReceiptChallanViewModel model)
        {
            string content = string.Empty;
            string bill_date = model.DueDate != null ? model.DueDate.Value.ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture) : "";
            string _bill_due_date = model.PaymentDueDate != null ? model.PaymentDueDate.Value.ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture) : "";
            content = "<table class='tbl-aplicant' style='width:100%;'>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>Location: <b><span class='v-lbl'> Sector-" + model.Sector + ", Block-" + model.Block + ", Plot/Flat No-" + model.PlotNo + " </span></b></td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>Applicant: <b><span class='v-lbl'>" + model.Applicant.ToUpperInvariant() + "</span></b></td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>Mobile No: <b><span class='v-lbl'>" + model.MobileNo + "</span></b></td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>E-mail: <b><span class='v-lbl'>" + model.Email + "</span></b></td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>Address: <b><span class='v-lbl'>" + model.Address.ToUpperInvariant() + "</span></b></td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>GST No:<b><span class='v-lbl'>" + model.GSTNo + "</span></b> </td></tr>";
            //content = content + "<tr style=''><td class='td-apl'  colspan='2'>PAN No:<b><span class='v-lbl'>" + model.PAN + "</span></b> </td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>Connection:<b><span class='v-lbl'>" + model.ConnectionType + "</span></b> </td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>Pipe Size:<b><span class='v-lbl'>" + model.PipeSize + "</span></b> </td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>Consumer Type:<b><span class='v-lbl'>" + model.ConsumerType + "</span></b> </td></tr>";
            //content = content + "<tr style=''><td class='td-apl'  colspan='2'>Bill Due Date:<b><span class='v-lbl'> " + _bill_due_date + "</span></b> </td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>Bill Period:<b><span class='v-lbl'>" + model.BillPeriod + "</span></b> </td></tr>";

            content = content + "</table>";
            return content;
        }
    }

    public static class ReceiptChallanExtension
    {
        public static string GetApplicantTable(ReceiptChallanViewModel model)
        {
            string content = string.Empty;

            content = "<table class='tbl-aplicant' style='width:100%;'>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>Property: <b><span class='v-lbl'> Sector-" + model.Sector + ", Block-" + model.Block + ", Plot/Flat No-" + model.PlotNo + " </span></b></td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>Applicant: <b><span class='v-lbl'>" + model.Applicant + "</span></b></td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>Mobile No: <b><span class='v-lbl'>" + model.MobileNo + "</span></b></td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>E-mail: <b><span class='v-lbl'>" + model.Email + "</span></b></td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>PAN No.:<b><span class='v-lbl'>" + model.PAN + "</span></b> </td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>GST No.:<b><span class='v-lbl'>" + model.GSTNo + "</span></b> </td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>Address: <b><span class='v-lbl'>" + model.Address + "</span></b></td></tr>";
            content = content + "</table>";

            return content;
        }
        public static string GetChallanChargesTable(ReceiptChallanViewModel model)
        {
            string content = string.Empty;
            int count = 1;
            decimal? total = 0;
            content = "<table style='width:100%;'><tr style=''><td class='tr-no'>S.No</td><td class='td-head'>Account Head</td><td class='td-amount' style='text-align:right;'>Amount</td></tr>";
            foreach (var data in model.ReceiptTransactionList)
            {
                content = content + "<tr  style=''><td class='i-no'>" + count + "</td><td class='td-head'><b><span class='v-lbl'>" + data.ReceiptSubHead + "</span></b></td><td class='td-amount v-lbl' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)data.HeadAmount) + "</td></tr>";
                count++;
                total = total + data.HeadAmount;
            }
            content = content + "<tr><td class='i-no'></td><td class='td-head' style='text-align:right;'><b>Total: </b></td><td class='td-amount td-total-amount v-lbl' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)total) + "</td></tr>";
            content = content + "<tr><td class='i-no' colspan='3'style=''><b><span class='lbl-amount'>" + Utility.ConvertNumberIntoWords((long)total).ToUpperInvariant() + " ONLY</span></b></td></tr>";
            content = content + "</table>";
            return content;
        }
        public static string GetChallanHeaderTemplate(ReceiptChallanViewModel model, string HeaderName)
        {
            string today = model.CreatedDate != null ? model.CreatedDate.Value.ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture) : DateTime.Now.ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture);
            string _dueDate = model.DueDate != null ? model.DueDate.Value.ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture) : "";
            string _formNo = string.IsNullOrEmpty(model.FormNumber) ? (model.ControlNo == null ? "" : model.ControlNo.ToString()) : model.FormNumber;
            var rid_lbl = "Registration Id: ";
            var rid_val = model.RegistrationId != null ? model.RegistrationId.ToString() : "";
            string content = "<div id='authorityChallan' style='page-break-before:always;overflow:auto'>" +
                "<table style='width:100%;'>" +
                    "<tr><td colspan='4'><center><h4 class='h4-pmode' style='padding-top:0px;'><b>" + model.PaymentMode.ToUpperInvariant() + "</b></h4></center></td></tr>" +
                    "<tr><td class='v-lbl' style='width:25%;'><b>" + model.BankName.ToUpperInvariant() + "</b></td><td colspan='2' class='v-lbl'><center><b>" + today.ToUpperInvariant() + "(VALIDITY 30 DAYS)</b></center></td><td class='v-lbl' style='text-align:right;width:25%;'><b>" + HeaderName.ToUpperInvariant() + "</b></td></tr>" +
                    "<tr><td colspan='4'><center><h4 class='h4-noida'><b>NEW OKHLA INDUSTRIAL DEVELOPMENT AUTHORITY</b></h4></center></td></tr>" +
                    "<tr><td colspan='4'><center><h6 class='h6-noida'><b>MAIN ADMINISTRATIVE BUILDING, SECTOR-6, NOIDA</b></h6></center></td></tr>" +
                    "<tr><td colspan='4'><center><h6 class='h6-noida'><b>GAUTAMBUDHA NAGAR, UTTAR PRADESH, 201301</b></h6></center></td></tr>" +
                    "<tr><td colspan='4'><center><h5 class='h5-noida'><b>GST No: " + FMSConstant.NOIDA_GST_NO + "</b></h5></center></td></tr>" +
                    "<tr><td colspan='2'>" + rid_lbl + "<b><span class='v-lbl'>" + rid_val + "</span></b></td><td colspan='2' style='text-align:right;'>Challan No:<b><span class='v-lbl'>" + model.ChallanId + "</span></b></td></tr>" +
                    "<tr><td colspan='2'>Department: <b><span class='v-lbl'>" + model.Department.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>Account No: <b><span class='v-lbl'>" + model.AccountNo + "</span></b></td></tr>" +
                    "<tr><td colspan='2'>Property Type: <b><span class='v-lbl'>" + model.PropertyType.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>IFSC Code: <b><span class='v-lbl'>" + model.IFSCCode + "</span></b></td></tr>" +
                    "<tr><td colspan='2'>Form/Control No: <b><span class='v-lbl'>" + _formNo.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>Pay Due Date: <b><span class='v-lbl'>" + _dueDate + "</span></b></td></tr>" +
                "</table>";
            return content;
        }
        public static string GetChallanFooterTemplate(ReceiptChallanViewModel model)
        {
            string _jal_EOE = string.Empty;
            if (model.ChallanTypeId == 2)
            {
                _jal_EOE = "<p style='font-size:11px;'>(7)<b>Errors and Omissions Expected(E&OE).</b></p>";
            }
            string content = "<table>"+
                    "<tr style='padding-top:15px;'><td colspan='3'>"+
                        "<p>Please find enclosed herewith Draft/Pay order No./Cash_________________  Dated_________________ for Rs.________________Drawn On" +
                        "________________  against above mentioned account head the payment of property Allotted / Lease / Sublease /Rent or any charges to me by "+
                        "NOIDA Authority.</p>" +
                    "</td></tr>" +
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
                            "<p style='font-size:11px;'>(4)<b>Make the payment within validity days else the authority will not entertain later.</b></p>" +
                            "<p style='font-size:11px;'>(5)<b>IMPS/UPI payments are not legaly recognized by Authority.</b></p>" +
                            "<p style='font-size:11px;'>(6)<b>Applicant/Allottee will be liable for GST reversal charge mechanism in case of invalid GST No provided by them.</b></p>" +
                            _jal_EOE +
                     "</td></tr>" +
                     "<hr style='display:block; margin-left:auto;margin-right:auto;margin-top:0;margin-bottom:0;border-style=inset;border-width;1px;'></table></div>";

            return content;
        }

        //ONLINE CHALLAN
        public static string GetOnlineChallanHeaderTemplate(ReceiptChallanViewModel model, string HeaderName)
        {
            string today = model.CreatedDate != null ? ((DateTime)model.CreatedDate).ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture) : DateTime.Now.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture);

            var rid_lbl = "Registration Id: ";
            var rid_val = model.RegistrationId != null ? model.RegistrationId.ToString() : "";
            string content = "<div id='authorityChallan' style='page-break-before:always;overflow:auto'>" +
                "<table style='width:100%;'>" +
                    "<tr><td style='width:25%;'><b><span class='v-lbl'>" + "NET BANKING" + "</span></b></td><td colspan='2' class='v-lbl'><center><b>" + today.ToUpperInvariant() + "</b></center></td><td style='text-align:right;width:25%;'><b><span class='v-lbl'>" + "ONLINE" + "</span></b></td></tr>" +
                    "<tr><td colspan='4'><center><h4 class='h4-noida'><b>NEW OKHLA INDUSTRIAL DEVELOPMENT AUTHORITY</b></h4></center></td></tr>" +
                    "<tr><td colspan='4'><center><h6 class='h6-noida'><b>MAIN ADMINISTRATIVE BUILDING, SECTOR-6,NOIDA</b></h6></center></td></tr>" +
                    "<tr><td colspan='4'><center><h6 class='h6-noida'><b>GAUTAMBUDHA NAGAR, UTTAR PRADESH, 201301</b></h6></center></td></tr>" +
                    "<tr><td colspan='4'><center><h5 class='h5-noida'><b>GST No: " + FMSConstant.NOIDA_GST_NO + "</b></h5></center></td></tr>" +
                    "<tr><td colspan='2'>" + rid_lbl + "<b><span class='v-lbl'>" + rid_val + "</span></b></td><td colspan='2' style='text-align:right;'>Challan No:<b><span class='v-lbl'>" + model.ChallanId + "</span></b></td></tr>" +
                    "<tr><td colspan='2'>Department: <b><span class='v-lbl'>" + model.Department.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>Account No: <b><span class='v-lbl'>" + "ONLINE" + "</span></b></td></tr>" +
                "</table>";
            return content;
        }
        public static string GetOnlineChallanFooterTemplate(ReceiptChallanViewModel model)
        {
            string content = "<table style='width:100%;'>" +
                    "<tr style='padding-top:15px;margin-top:2px;'><td colspan='3'>" +
                            "<p>Please find enclosed herewith Online payment Dated " +
                                "<span style='font-weight:800'>" + model.DepositDate.Value.ToShortDateString() + "</span> for Rs. " +
                                "<span style='font-weight:800'>" + model.TotalAmount + "</span> Drawn On " +
                                "<span style='font-weight:800'>" + model.DebitAccountNo + "</span> " +
                                " against above mentioned account/receipt head the payment of property/service charges to me by NOIDA Authority." +
                             "</p>" +
                     "</td></tr>" +
                     "<tr><td colspan='3' style='padding-top:5px;'><p><b>Declaration: We hereby declare that all the above informations are correct to the best of our knowledge. In case of false or misleading information, we would be liable for it.</b></p></td></tr>" +
                     "<tr><td colspan='3' style='height:8px;'></td></tr>" +
                    "<tr><td colspan='3'><p class='p-note' style='font-size:11px;font-weight:bold;'>Note: </p>" +
                        "<p style='font-size:11px;'>(1)<b>Payment alone will not accrue any right to allottee.</b></p>" +
                        "<p style='font-size:11px;'>(2)<b>Notwithstanding any request of the allotee the payment, made by the allotee shall be first adjusted towards the interest due, if any, and the balance shall be adjusted towards the annual leaserent and the installment respectively.</b></p>" +
                        "<p style='font-size:11px;'>(3)<b>Allottee will pay GST by Reverse Charge Mechanism against Property. Authority's GST No: 09AAALN0120A1ZV</b></p>" +
                        "<p style='font-size:11px;'>(4)<b>Make the payment within validity days else the authority will not entertain later.</b></p>" +
                        "<p style='font-size:11px;'>(5)<b>IMPS/UPI payments are not legaly recognized by Authority.</b></p>" +
                     "</td></tr></table>" +
                     "<hr style='display:block; margin-left:auto;margin-right:auto;margin-top:0;margin-bottom:0;border-style=inset;border-width;1px;'></div><br/>";

            return content;
        }


        //EMPLOYEE CHALLAN
        public static string GetChallanHeaderTemplateForEmployee(ReceiptChallanViewModel model, string HeaderName)
        {
            string today = model.CreatedDate != null ? ((DateTime)model.CreatedDate).ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture) : DateTime.Now.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture);
            string _chequeDate = model.ChequeDate != null ? ((DateTime)model.ChequeDate).ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture) : "";
            string _dueDate = model.DueDate != null ? ((DateTime)model.DueDate).ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture) : "";

            string content = "<div id='authorityChallan' style='page-break-before:always;overflow:auto'><table style='width:100%;'>" +
                "<tr><td colspan='4'><center><h4 class='h4-pmode' style='padding-top:0px;'><b>" + model.PaymentMode.ToUpperInvariant() + "</b></h4></center></td></tr>" +
                "<tr><td class='v-lbl' style='width:25%;'><b>" + model.BankName.ToUpperInvariant() + "</b></td><td colspan='2' class='v-lbl'><center><b>" + today.ToUpperInvariant() + "(VALIDITY 30 DAYS)</b></center></td><td class='v-lbl' style='text-align:right;width:25%;'><b>" + HeaderName.ToUpperInvariant() + "</b></td></tr>" +
                "<tr><td colspan='4'><center><h4 class='h4-noida'><b>NEW OKHLA INDUSTRIAL DEVELOPMENT AUTHORITY</b></h4></center></td></tr>" +
                "<tr><td colspan='4'><center><h6 class='h6-noida'><b>MAIN ADMINISTRATIVE BUILDING, SECTOR-6, NOIDA</b></h6></center></td></tr>" +
                "<tr><td colspan='4'><center><h6 class='h6-noida'><b>GAUTAMBUDHA NAGAR, UTTAR PRADESH, 201301</b></h6></center></td></tr>" +
                "<tr><td colspan='4'><center><h5 class='h5-noida'><b>GST No: " + FMSConstant.NOIDA_GST_NO + "</b></h5></center></td></tr>" +
                "<tr><td colspan='2'>Employee Code: <b><span class='v-lbl'>" + "" + "</span></b></td><td colspan='2' style='text-align:right;'>Challan No:<b><span class='v-lbl'>" + model.ChallanId + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Department: <b><span class='v-lbl'>" + model.Department + "</span></b></td><td colspan='2' style='text-align:right;'>Account No:<b><span class='v-lbl'>" + model.AccountNo + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Cheque No: <b><span class='v-lbl'>" + model.ChequeNumber + "</span></b></td><td colspan='2'  style='text-align:right;'>IFSC Code: <b><span class='v-lbl'>" + model.IFSCCode + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Cheque Date: <b><span class='v-lbl'>" + _chequeDate.ToUpperInvariant() + "</span></td><td colspan='2'  style='text-align:right;'>Pay Due Date: <b><span class='v-lbl'>" + _dueDate.ToUpperInvariant() + "</span></b></td></tr>" +
                "</table>";
            return content;
        }
        public static string GetChallanChargesTableForEmployee(ReceiptChallanViewModel model)
        {
            string content = string.Empty;
            int count = 1;
            int step = 0;
            decimal? total = 0;

            var emplist = model.ReceiptTransactionList.OrderBy(c => c.EmployeeName).ToList();
            var tempEmpName = string.Empty;
            //content = "<table style='width:100%;'><tr><td style='width:100%;border-right:0px;'>";
            content = "<table style='width:100%;min-height:150px;'><tr><td class='td-Emp w-35'>Employee/Applicant</td><td class='w-5'>S.No</td><td class='td-head w-40'>Account Head</td><td class='td-amount w-20' style='text-align:right;'>Amount</td></tr>";
            foreach (var data in emplist)
            {
                if (string.IsNullOrEmpty(tempEmpName))
                {
                    content = content + "<tr><td class='i-no v-lbl w-35'>" + data.EmployeeName + "</td>" +
                        "<td colspan='3' class='w-80'><table style='width:100%;'><tr>" + "<td class='i-no v-lbl w-10'>" + count + "</td><td class='td-head v-lbl w-60'>" + data.ReceiptSubHead + "</td><td class='td-amount v-lbl w-30' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)data.HeadAmount) + "</td></tr>";

                    step = 1;
                }
                else
                {
                    if (tempEmpName == data.EmployeeName)
                    {
                        content = content + "<tr><td class='i-no w-10'>" + count + "</td><td class='td-head v-lbl w-60'>" + data.ReceiptSubHead + "</td><td class='td-amount v-lbl w-30' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)data.HeadAmount) + "</td></tr>";
                        step = 2;
                    }
                    else
                    {
                        count = 1;
                        content = content + "</table></td></tr>" +
                            "<tr><td class='i-no v-lbl w-35'>" + data.EmployeeName + "</td>" +
                            "<td colspan='3' class='w-80'><table style='width:100%;'><tr>" + "<td class='i-no v-lbl w-10'>" + count + "</td><td class='td-head v-lbl w-60'>" + data.ReceiptSubHead + "</td><td class='td-amount v-lbl w-30' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)data.HeadAmount) + "</td></tr>";
                        step = 3;
                    }
                }

                count++;
                total = total + data.HeadAmount;

                tempEmpName = data.EmployeeName;
            }
            content = content + "</table></td></tr>";
            //content = content + "<tr><td class='i-no'></td><td class='i-no'></td><td class='td-head v-lbl' style='text-align:right;'>Total: </td><td class='td-amount v-lbl' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)total) + "</td></tr>";
            //content = content + "<tr><td colspan='4' class='lbl-amount'><b>" + Utility.ConvertNumberIntoWords((long)total).ToUpperInvariant() + " ONLY" + "</b></td></tr>";
            content = content + "<tr class='tr-top-border' style='border-top:1px solid black;'><td class='i-no'></td><td class='i-no'></td><td class='td-head v-lbl' style='text-align:right;'>Total: </td><td class='td-amount v-lbl' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)total) + "</td></tr>";
            content = content + "<tr><td colspan='4' class='lbl-amount'><b>" + Utility.ConvertNumberIntoWords((long)total).ToUpperInvariant() + " ONLY" + "</b></td></tr></table>";
            content = content + "</table>";
            return content;
        }
        public static string GetChallanFooterTemplateForEmployee(ReceiptChallanViewModel model)
        {
            string content = "<table style='width:100%;'>"+
                    "<tr style='padding-top:15px;margin-top:2px;'><td colspan='3'>" +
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
                            "<tr class='tr-notetype' style='border-bottom:1px solid black;padding-bottom:2px'>"+
                                "<td style='border-right:1px solid black;'><center>2000*</center></td>"+
                                "<td style='border-right:1px solid black;'><center>500*</center></td>"+
                                "<td style='border-right:1px solid black;'><center>200*</center></td>"+
                                "<td style='border-right:1px solid black;'><center>100*</center></td>"+
                                "<td style='border-right:1px solid black;'><center>50*</center></td>"+
                                "<td  style='border-right:1px solid black;'><center>20*</center></td>"+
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
                      "<tr><td colspan='3' style='font-weight: bold;'>" +
                        "<p style='font-size:11px;'>Note: </p>" +
                        "<p style='font-size:11px;'>(1)<b>Payment alone will not accrue any right to allottee.</b></p>" +
                        "<p style='font-size:11px;'>(2)<b>Notwithstanding any request of the allotee the payment, made by the allotee shall be first adjusted towards the interest due, if any, and the balance shall be adjusted towards the annual leaserent and the installment respectively.</b></p>" +
                        "<p style='font-size:11px;'>(3)<b>Allottee will pay GST by Reverse Charge Mechanism against Property. Authority's GST No: 09AAALN0120A1ZV</b></p>" +
                        "<p style='font-size:11px;'>(4)<b>Make the payment within validity days else the authority will not entertain later.</b></p>" +
                        "<p style='font-size:11px;'>(5)<b>IMPS/UPI payments are not legaly recognized by Authority.</b></p>" +
                        "<p style='font-size:11px;'>(6)<b>Applicant/Allottee will be liable for GST reversal charge mechanism in case of invalid GST No provided by them.</b></p>" +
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
        public static string GetChallanHeaderTemplateForOther(ReceiptChallanViewModel model, string HeaderName)
        {
            string today = model.CreatedDate != null ? ((DateTime)model.CreatedDate).ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture) : DateTime.Now.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture);
            string _dueDate = model.DueDate != null ? ((DateTime)model.DueDate).ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture) : "";
            string _formNo = string.IsNullOrEmpty(model.FormNumber) ? (model.ControlNo == null ? "" : model.ControlNo.ToString()) : model.FormNumber;
            string content = "<div id='authorityChallan' style='page-break-before:always;overflow:auto'><Table style='width:100%;'>" +
                "<tr><td colspan='4'><center><h4 class='h4-pmode' style='padding-top:0px;'><b>" + model.PaymentMode.ToUpperInvariant() + "</b></h4></center></td></tr>" +
                "<tr><td class='v-lbl' style='width:25%;'><b>" + model.BankName.ToUpperInvariant() + "</b></td><td colspan='2' class='v-lbl'><center><b>" + today + "(VALIDITY 30 DAYS)</b></center></td><td class='v-lbl' style='text-align:right;width:25%;'><b>" + HeaderName.ToUpperInvariant() + "</b></td></tr>" +
                "<tr><td colspan='4'><center><h4 class='h4-noida'><b>NEW OKHLA INDUSTRIAL DEVELOPMENT AUTHORITY</b></h4></center></td></tr>" +
                "<tr><td colspan='4'><center><h6 class='h6-noida'><b>MAIN ADMINISTRATIVE BUILDING, SECTOR-6, NOIDA</b></h6></center></td></tr>" +
                "<tr><td colspan='4'><center><h6 class='h6-noida'><b>GAUTAMBUDHA NAGAR, UTTAR PRADESH, 201301</b></h6></center></td></tr>" +
                "<tr><td colspan='4'><center><h5 class='h5-noida'><b>GST No: " + FMSConstant.NOIDA_GST_NO + "</b></h5></center></td></tr>" +
                "<tr><td colspan='2'>Department: <b><span class='v-lbl'>" + model.Department.ToUpperInvariant() + "</span></b></td><td colspan='2' style='text-align:right;'>Challan No:<b><span class='v-lbl'>" + model.ChallanId + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Division: <b><span class='v-lbl'>" + model.Division.ToUpperInvariant() + "</span></b></td><td colspan='2' style='text-align:right;'>Account No:<b><span class='v-lbl'>" + model.AccountNo + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Property Type: <b><span class='v-lbl'>" + model.PropertyType.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>IFSC Code: <b><span class='v-lbl'>" + model.IFSCCode + "</span></b></td></tr>" +
                "<tr><td colspan='2'>Form/Control No: <b><span class='v-lbl'>" + _formNo.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>Pay Due Date: <b><span class='v-lbl'>" + _dueDate + "</span></b></td></tr>" +
                "</Table>";
            return content;
        }

        //FOR JAL CHALLAN to do deletion
        public static string GetJalChallanChargesTable(JalPaymentMasterVM model)
        {
            string content = string.Empty;
            int count = 1;
            decimal? total = 0;
            content = "<Table style='width:100%;'><tr style=''><td class='tr-no'>S.No</td><td class='td-head'>Account Head</td><td class='td-amount' style='text-align:right;'>Amount</td>";
            foreach (var data in model.JalPayemntMasterTransList)
            {
                content = content + "<tr  style=''><td class='i-no'>" + count + "</td><td class='td-head'>" + data.ReceiptSubHead + "</td><td class='td-amount' style='text-align:right;'>" + data.Amount.Value.ToString("#,##", CultureInfo.CurrentCulture) + "</td></tr>";
                count++;
                total = total + data.Amount;
            }
            content = content + "<tr  style=''><td class='i-no'></td><td class='td-head' style='text-align:right;'><b>Total: </b></td><td class='td-amount td-total-amount' style='text-align:right;'>" + total.Value.ToString("#,##", CultureInfo.InvariantCulture) + "</td></tr>";
            content = content + "<tr  style=''><td class='i-no' colspan='3'style=''><b>In Words:" + Utility.ConvertNumberIntoWords((long)total) + "</b></td></tr>";
            content = content + "</Table>";
            return content;
        }
        public static string GetJalChallanApplicantTable(JalPaymentMasterVM model)
        {
            string content = string.Empty;
            content = "<Table class='tbl-aplicant' style='width:100%;'>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>Property: <b> Sector-" + model.SectorName + ", Block-" + model.BlockName + ", Plot/Flat No-" + model.PlotFlatNo + " </b></td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>Applicant: <b>" + model.Applicant + "</b></td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>GST No:<b>" + model.GSTNo + "</b> </td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>PAN No:<b></b> </td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>E-mail: <b></b></td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>Mobile No: <b>" + model.MobileNo + "</b></td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>Address: <b>" + model.Address + "</b></td></tr>";
            content = content + "</Table>";
            return content;
        }

        public static string GetJalChallanFooterTemplate(JalPaymentMasterVM model)
        {
            string content = "<Table><tr style='padding-top:15px;'><td colspan='3'><p>Please find enclosed herewith Draft/Pay order No./Cash________________  Dated________________ for Rs.____________Drawn On" +
                        "________________  against above mentioned account head the payment of property Allotted / Lease / Sublease /Rent or any charges to me by NOIDA Authority." +
                    "</p></td></tr>" +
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
                        "</table></td></tr>" +
                    "<tr><p style='font-size:11px;'>Note: </p>" +
                        "<p style='font-size:11px;'>(1)<b>Payment alone will not accrue any right to allottee.</b></p>" +
                        "<p style='font-size:11px;'>(2)<b>Notwithstanding any request of the allotee the payment, made by the allotee shall be first adjusted towards the interest due, if any, and the balance shall be adjusted towards the annual leaserent and the installment respectively.</b></p></tr>" +
                        "<p style='font-size:11px;'>(3)<b>Allottee will pay GST by Reverse Charge Mechanism against Property. Authority's GST No: 09AAALN0120A1ZV</b></p>" +
                        "<p style='font-size:11px;'>(4)<b>Make the payment within validity days else the authority will not entertain later.</b></p>" +
                        "<p style='font-size:11px;'>(5)<b>Currently Authority is not accepting Payment through IMPS/UPI. Allottee are requested to use the same payment methods printed in their challan</b></p>" +
                        "<p style='font-size:11px;'>(6)<b>Applicant/Allottee will be liable for GST reversal charge mechanism in case of invalid GST No provided by them.</b></p>" +
                        "<p style='font-size:11px;'>(7)<b>Errors and Omissions Expected(E&OE).</b></p>" +
                     "</tr>" +
                     "<hr style='display:block; margin-left:auto;margin-right:auto;margin-top:0;margin-bottom:0;border-style=inset;border-width;1px;'></Table></div>";

            return content;
        }

        public static string GetOnlineJalChallanHeaderTemplate(JalPaymentMasterVM model, string HeaderName)
        {
            string today = model.CreatedOn != null ? ((DateTime)model.CreatedOn).ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture) : DateTime.Now.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture);

            string content = "<div id='authorityChallan' style='page-break-before:auto;overflow:auto'>" +
                "<Table style='width:100%;'>" +
                    "<tr><td style='width:25%;'><b><span class='lbl-bankname'>" + "NET BANKING" + "</span></b></td><td colspan='2'><center><b>" + today + "</b></center></td><td style='text-align:right;width:25%;'><b><span class='lbl-paymentmode'>" + "ONLINE" + "</span></b></td></tr>" +
                    "<tr><td colspan='4'><center><h4 class='h4-noida'><b>NEW OKHLA INDUSTRIAL DEVELOPMENT AUTHORITY</b></h4></center></td></tr>" +
                    "<tr><td colspan='4'><center><h4 style='padding-top:0px;'><b>GST No.: " + FMSConstant.NOIDA_GST_NO + "</b></h4></center></td></tr>" +
                    "<tr><td colspan='2'>Consumer No: <b>" + model.ConsumerNo + "</b></td><td colspan='2' style='text-align:right;'>Challan No.:<b>" + model.ERPChallanId + "</b></td></tr>" +
                    "<tr><td colspan='2'>Account No.: <b>" + "Online" + "</b></td><td colspan='2'  style='text-align:right;'>Property Type: <b>" + model.Division.ToUpperInvariant() + "</b></td></tr>" +
                 "</table>";
            return content;
        }

        public static string GetJalChallanHeaderTemplate(JalPaymentMasterVM model, string HeaderName)
        {
            string today = model.CreatedOn != null ? ((DateTime)model.CreatedOn).ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture) : DateTime.Now.ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture);
            string content = "<div id='authorityChallan' style='page-break-before:auto;overflow:auto'>" +
                "<Table style='width:100%;'>" +
                    "<tr><td colspan='4'><center><h4 style='padding-top:0px;'><b>" + model.PaymentMode.ToUpperInvariant() + "</b></h4></center></td></tr>" +
                    "<tr><td class='lbl-bankname' style='width:25%;'><b>" + model.BankName.ToUpperInvariant() + "</b></td><td colspan='2'><center><b>" + today.ToUpperInvariant() + "(VALIDITY 30 DAYS)</b></center></td><td class='lbl-headername' style='text-align:right;width:25%;'><b>" + HeaderName.ToUpper() + "</b></td></tr>" +
                    "<tr><td colspan='4'><center><h4 class='h4-noida'><b>NEW OKHLA INDUSTRIAL DEVELOPMENT AUTHORITY</b></h4></center></td></tr>" +
                    "<tr><td colspan='4'><center><h4 style='padding-top:0px;'><b>GST No: " + FMSConstant.NOIDA_GST_NO + "</b></h4></center></td></tr>" +
                    "<tr><td colspan='2'>Consumer No: <b>" + model.ConsumerNo + "</b></td><td colspan='2' style='text-align:right;'>Challan No.:<b>" + model.ERPChallanId + "</b></td></tr>" +
                    "<tr><td colspan='2'>Account No.: <b>" + model.AccountNo + "</b></td><td colspan='2'  style='text-align:right;'>Property Type: <b>" + model.Division.ToUpperInvariant() + "</b></td></tr>" +
                    "<tr><td colspan='2'>IFSC Code: <b>" + model.IFSCCode + "</b></td></tr>" +
                 "</Table>";
            return content;
        }

        // Jal challan new
        public static string GetNoidaJalChallanHeaderTemplate(ReceiptChallanViewModel model, string HeaderName)
        {
            string today = model.CreatedDate != null ? ((DateTime)model.CreatedDate).ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture) : DateTime.Now.ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture);
            string _dueDate = model.DueDate != null ? ((DateTime)model.DueDate).ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture) : "";
            string _bill_dueDate = model.PaymentDueDate != null ? ((DateTime)model.PaymentDueDate).ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture) : (model.DueDate != null ? ((DateTime)model.DueDate).ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture) : "");
            string _formNo = string.IsNullOrEmpty(model.FormNumber) ? (model.ControlNo == null ? "" : model.ControlNo.ToString()) : model.FormNumber;
            string _accountNo = model.PaymentMode.ToUpperInvariant() == "ONLINE" ? "ONLINE" : model.AccountNo;

            var rid_val = model.RegistrationId == null ? "" : model.RegistrationId.ToString();
            string content = "<div id='authorityChallan' style='page-break-before:always;overflow:auto'>" +
                "<table style='width:100%;'>" +
                    "<tr><td colspan='4'><center><h4 class='h4-pmode' style='padding-top:0px;'><b>" + model.PaymentMode.ToUpperInvariant() + "</b></h4></center></td></tr>" +
                    "<tr><td class='v-lbl' style='width:25%;'><b>" + model.BankName.ToUpperInvariant() + "</b></td><td colspan='2' class='v-lbl'><center><b>" + today.ToUpperInvariant() + "(VALIDITY 30 DAYS)</b></center></td><td class='v-lbl' style='text-align:right;width:25%;'><b>" + HeaderName.ToUpperInvariant() + "</b></td></tr>" +
                    "<tr><td colspan='4'><center><h4 class='h4-noida'><b>NEW OKHLA INDUSTRIAL DEVELOPMENT AUTHORITY</b></h4></center></td></tr>" +
                    "<tr><td colspan='4'><center><h6 class='h6-noida'><b>MAIN ADMINISTRATIVE BUILDING, SECTOR-6, NOIDA</b></h6></center></td></tr>" +
                    "<tr><td colspan='4'><center><h6 class='h6-noida'><b>GAUTAMBUDHA NAGAR, UTTAR PRADESH, 201301</b></h6></center></td></tr>" +
                    "<tr><td colspan='4'><center><h5 class='h5-noida'><b>GST No: " + FMSConstant.NOIDA_GST_NO + "</b></h5></center></td></tr>" +
                    "<tr><td colspan='2'>Registration Id:<b><span class='v-lbl'>" + rid_val + "</span></b></td><td colspan='2' style='text-align:right;'>Challan No:<b><span class='v-lbl'>" + model.ChallanId + "</span></b></td></tr>" +
                    "<tr><td colspan='2'>Department: <b><span class='v-lbl'>" + model.Department.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>Account No: <b><span class='v-lbl'>" + _accountNo + "</span></b></td></tr>" +
                    "<tr><td colspan='2'>Division: <b><span class='v-lbl'>" + model.Division.ToUpperInvariant() + "</span></b></td><td colspan='2'  style='text-align:right;'>IFSC Code: <b><span class='v-lbl'>" + model.IFSCCode + "</span></b></td></tr>" +
                    "<tr><td colspan='2'>Consumer No: <b><span class='v-lbl'>" + model.ConsumerNumber + "</span></b></td><td colspan='2' style='text-align:right;'>Pay Due Date: <b><span class='v-lbl'>" + _bill_dueDate + "</span></b></td></tr>" +
                 "</table>";
            return content;
        }

        public static string GetNoidaJalChallanChargesTemplate(ReceiptChallanViewModel model)
        {
            string content = string.Empty;
            int count = 1;
            decimal? total = 0;
            content = "<table style='width:100%;'><tr style=''><td class='tr-no'>S.No</td><td class='td-head'>Account Head</td><td class='td-amount' style='text-align:right;'>Amount</td>";
            foreach (var data in model.ReceiptTransactionList)
            {
                //if (data != null && (data.ReceiptSubHeadId == 622 || data.ReceiptSubHeadId == 633 || data.ReceiptSubHeadId == 635))
                //{
                //    data.Amount = decimal.Negate(data.Amount.Value);
                //}
                //content = content + "<tr  style=''><td class='i-no'>" + count + "</td><td class='td-head'>" + data.ReceiptSubHead + "</td><td class='td-amount' style='text-align:right;'>" + data.Amount.Value.ToString("#,##",CultureInfo.CurrentCulture) + "</td></tr>";
                //content = content + "<tr  style=''><td class='i-no'>" + count + "</td><td class='td-head v-lbl'>" + data.ReceiptSubHead.ToUpperInvariant() + "</td><td class='td-amount v-lbl' style='text-align:right;'>" + Utility.IndianNumericFormat(Math.Abs((Int64)data.HeadAmount)) + "</td></tr>";
                content = content + "<tr  style=''><td class='i-no'>" + count + "</td><td class='td-head v-lbl'>" + data.ReceiptSubHead.ToUpperInvariant() + "</td><td class='td-amount v-lbl' style='text-align:right;'>" + data.HeadAmount.Value.ToString("#,##", CultureInfo.CurrentCulture) + "</td></tr>";
                count++;
                total = total + data.HeadAmount;
            }
            //content = content + "<tr><td class='i-no'></td><td class='td-head' style='text-align:right;'><b>Total: </b></td><td class='td-amount td-total-amount' style='text-align:right;'>" + total.Value.ToString("#,##", CultureInfo.InvariantCulture) + "</td></tr>";
            content = content + "<tr><td></td><td class='v-lbl' style='text-align:right;'><b>Total: </b></td><td class='td-amount td-total-amount v-lbl' style='text-align:right;'>" + Utility.IndianNumericFormat((Int64)total) + "</td></tr>";
            content = content + "<tr><td colspan='3' class='lbl-amount'><b>" + Utility.ConvertNumberIntoWords((long)total).ToUpperInvariant() + " ONLY</b></td></tr>";
            content = content + "</table>";
            return content;
        }

        public static string GetNoidaJalApplicantTemplate(ReceiptChallanViewModel model)
        {
            string content = string.Empty;
            string bill_date = model.DueDate != null ? model.DueDate.Value.ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture) : "";
            string _bill_due_date = model.PaymentDueDate != null ? model.PaymentDueDate.Value.ToString("dd-MMM-yyyy", CultureInfo.CurrentCulture) : "";
            content = "<table class='tbl-aplicant' style='width:100%;'>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>Location: <b><span class='v-lbl'> Sector-" + model.Sector + ", Block-" + model.Block + ", Plot/Flat No-" + model.PlotNo + " </span></b></td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>Applicant: <b><span class='v-lbl'>" + model.Applicant.ToUpperInvariant() + "</span></b></td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>Mobile No: <b><span class='v-lbl'>" + model.MobileNo + "</span></b></td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>E-mail: <b><span class='v-lbl'>" + model.Email + "</span></b></td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>Address: <b><span class='v-lbl'>" + model.Address.ToUpperInvariant() + "</span></b></td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>GST No:<b><span class='v-lbl'>" + model.GSTNo + "</span></b> </td></tr>";
            //content = content + "<tr style=''><td class='td-apl'  colspan='2'>PAN No:<b><span class='v-lbl'>" + model.PAN + "</span></b> </td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>Connection:<b><span class='v-lbl'>" + model.ConnectionType + "</span></b> </td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>Pipe Size:<b><span class='v-lbl'>" + model.PipeSize + "</span></b> </td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>Property Type:<b><span class='v-lbl'>" + model.ConsumerType + "</span></b> </td></tr>";
            //content = content + "<tr style=''><td class='td-apl'  colspan='2'>Bill Due Date:<b><span class='v-lbl'> " + _bill_due_date + "</span></b> </td></tr>";
            content = content + "<tr style=''><td class='td-apl'  colspan='2'>Bill Period:<b><span class='v-lbl'>" + model.BillPeriod + "</span></b> </td></tr>";

            content = content + "</table>";
            return content;
        }

        public static string GetNoidaJalChallanFooterTemplate(ReceiptChallanViewModel model)
        {
            string content = "<Table><tr style='padding-top:15px;'><td colspan='3'><p>Please find enclosed herewith Draft/Pay order No./Cash________________  Dated________________ for Rs.____________Drawn On" +
                        "________________  against above mentioned account head the payment of property Allotted / Lease / Sublease /Rent or any charges to me by NOIDA Authority." +
                    "</p></td></tr>" +
                    "<tr><td colspan='3' style='height:8px;'></td></tr>" +
                    "<tr><td><b>Authorised Signatory</b></td><td></td><td style='text-align:right;'><b>Depositor Signature</b></td></tr>" +
                    "<tr><td colspan='3'>" +
                        "<table style='width:100%;border:1px solid;'>" +
                                "<tr><td colspan=9 ><center style='border-bottom:1px solid black;'><b> Details of Notes </b></center></td></tr>" +
                                "<tr class='tr-notetype' style='border-bottom:1px solid black;padding-bottom:2px'>" +
                                    "<td style='border-right:1px solid black;'><center>2000*</center></td>" +
                                    "<td style='border-right:1px solid black;'><center>500*</center></td>" +
                                    "<td style='border-right:1px solid black;'><center>200*</center></td>" +
                                    "<td style='border-right:1px solid black;'><center>100*</center></td>" +
                                    "<td style='border-right:1px solid black;'><center>50*</center></td>" +
                                    "<td style='border-right:1px solid black;'><center>20*</center></td>" +
                                    "<td style='border-right:1px solid black;'><center>10*</center></td>" +
                                    "<td style='border-right:1px solid black;'><center>5*</center></td>" +
                                    "<td>Total</td>" +
                                "</tr>" +
                                "<tr style='padding-top:2px;padding-bottom:2px'>" +
                                    "<td style='border-right:1px solid black;'>&nbsp;</td>" +
                                    "<td style='border-right:1px solid black;'>&nbsp;</td>" +
                                    "<td style='border-right:1px solid black;'>&nbsp;</td>" +
                                    "<td style='border-right:1px solid black;'>&nbsp;</td>" +
                                    "<td style='border-right:1px solid black;'>&nbsp;</td>" +
                                    "<td style='border-right:1px solid black;'>&nbsp;</td>" +
                                    "<td style='border-right:1px solid black;'>&nbsp;</td>" +
                                    "<td style='border-right:1px solid black;'>&nbsp;</td>" +
                                    "<td>&nbsp;</td>" +
                                "</tr>" +
                        "</table></td></tr>" +
                    "<tr><p style='font-size:11px;'>Note: </p>" +
                        "<p style='font-size:11px;'>(1)<b>Payment alone will not accrue any right to allottee.</b></p>" +
                        "<p style='font-size:11px;'>(2)<b>Notwithstanding any request of the allotee the payment, made by the allotee shall be first adjusted towards the interest due, if any, and the balance shall be adjusted towards the annual leaserent and the installment respectively.</b></p></tr>" +
                        "<p style='font-size:11px;'>(3)<b>Allottee will pay GST by Reverse Charge Mechanism against Property. Authority's GST No: 09AAALN0120A1ZV</b></p>" +
                        "<p style='font-size:11px;'>(4)<b>Make the payment within validity days else the authority will not entertain later.</b></p>" +
                        "<p style='font-size:11px;'>(5)<b>IMPS/UPI payments are not legaly recognized by Authority.</b></p>" +
                        "<p style='font-size:11px;'>(6)<b>Applicant/Allottee will be liable for GST reversal charge mechanism in case of invalid GST No provided by them.</b></p>" +
                        "<p style='font-size:11px;'>(7)<b>Errors and Omissions Expected(E&OE).</b></p>" +
                     "</tr>" +
                     "<hr style='display:block; margin-left:auto;margin-right:auto;margin-top:0;margin-bottom:0;border-style=inset;border-width;1px;'></Table></div>";

            return content;
        }
    }
}
