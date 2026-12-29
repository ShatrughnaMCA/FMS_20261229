//using com.fss.plugin.bob;

using NST.Noida.ERP.FMS.Common.Constants;
using NST.Noida.ERP.FMS.ViewModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;


namespace NST.Noida.ERP.FMS.Common.Helpers
{
    public class PaymentGateway
    {
        static string PAY_BASE_URL = ConfigurationManager.AppSettings["PAYU_BASE_URL"];
        static string PAYU_URL = ConfigurationManager.AppSettings["PAYU_URL"];
        static string KEY = ConfigurationManager.AppSettings["MERCHANT_KEY"];
        static string SALT = ConfigurationManager.AppSettings["SALT"];
        static string surl = ConfigurationManager.AppSettings["surl"];
        static string furl = ConfigurationManager.AppSettings["furl"];
        static string success_url = ConfigurationManager.AppSettings["SUCCESS_URL"];
        static string failed_url = ConfigurationManager.AppSettings["FAILED_URL"];
        static string HashSequence = ConfigurationManager.AppSettings["hashSequence"];
        static string HDFC_URL = ConfigurationManager.AppSettings["HDFC_URL"];
        static string HDFC_SALT = ConfigurationManager.AppSettings["HDFC_SALT"];
        static string HDFC_MERCHANT_KEY = ConfigurationManager.AppSettings["HDFC_MERCHANT_KEY"];
        static string HDFC_RETURN_URL = ConfigurationManager.AppSettings["HDFC_RETURN_URL"];
        //<add key="hashSequence" value="key|txnid|amount|productinfo|firstname|email|udf1|udf2|udf3|udf4|udf5|udf6|udf7|udf8|udf9|udf10"/>

        static string CB_URL = ConfigurationManager.AppSettings["CanaraBankUrl"];
        static string CB_UNAME = ConfigurationManager.AppSettings["CBUserName"];
        static string CB_PASS = ConfigurationManager.AppSettings["CBPassword"];
        static string CB_RETURN_URL = ConfigurationManager.AppSettings["CBReturnUrl"];
        static string CB_AUTH_KEY = ConfigurationManager.AppSettings["CBAuthenticationKey"];
        static string CB_AUTH_IV = ConfigurationManager.AppSettings["CBAuthenticationIV"];
        static string CB_CLIENT_CODE = ConfigurationManager.AppSettings["CBClientCode"];

        private System.Collections.Specialized.NameValueCollection Inputs = new System.Collections.Specialized.NameValueCollection();

        public string Url = "";
        public string Method = "post";
        public string FormName = "form1";

        public static string GenerateSHA512HashCode(string text)
        {
            byte[] message = Encoding.UTF8.GetBytes(text);

            UnicodeEncoding UE = new UnicodeEncoding();
            byte[] hashValue;
            SHA512Managed hashString = new SHA512Managed();
            string hex = "";
            hashValue = hashString.ComputeHash(message);
            foreach (byte x in hashValue)
            {
                hex += String.Format("{0:x2}", x);
            }
            return hex;
        }

        public static string GenerateTransactionId()
        {
            Random rnd = new Random();
            string strHash = GenerateSHA512HashCode(rnd.ToString() + DateTime.Now);
            string txnid1 = strHash.ToString().Substring(0, 20);
            return txnid1;
        }

        public void Add(string name, string value)
        {
            Inputs.Add(name, value);
        }

        public void Post()
        {
            System.Web.HttpContext.Current.Response.Clear();
            System.Web.HttpContext.Current.Response.Write("<html><head>");
            System.Web.HttpContext.Current.Response.Write(string.Format("</head><body onload=\"document.{0}.submit()\">", FormName));
            System.Web.HttpContext.Current.Response.Write(string.Format("<form name=\"{0}\" method=\"{1}\" action=\"{2}\" >", FormName, Method, Url));
            for (int i = 0; i < Inputs.Keys.Count; i++)
            {
                System.Web.HttpContext.Current.Response.Write(string.Format("<input name=\"{0}\" type=\"hidden\" value=\"{1}\">", Inputs.Keys[i], Inputs[Inputs.Keys[i]]));
            }
            System.Web.HttpContext.Current.Response.Write("</form>");
            System.Web.HttpContext.Current.Response.Write("</body></html>");
            System.Web.HttpContext.Current.Response.End();
        }

        // use for multiple banks
        public void Post(string formName, string method, string url)
        {
            System.Web.HttpContext.Current.Response.Clear();
            System.Web.HttpContext.Current.Response.Write("<html><head>");
            System.Web.HttpContext.Current.Response.Write(string.Format("</head><body onload=\"document.{0}.submit()\">", formName));
            System.Web.HttpContext.Current.Response.Write(string.Format("<form name=\"{0}\" method=\"{1}\" action=\"{2}\" >", formName, method, url));
            for (int i = 0; i < Inputs.Keys.Count; i++)
            {
                System.Web.HttpContext.Current.Response.Write(string.Format("<input name=\"{0}\" type=\"hidden\" value=\"{1}\">", Inputs.Keys[i], Inputs[Inputs.Keys[i]]));
            }
            System.Web.HttpContext.Current.Response.Write("</form>");
            System.Web.HttpContext.Current.Response.Write("</body></html>");
            System.Web.HttpContext.Current.Response.End();
        }

        private string GetPostForm()
        {
            StringBuilder strForm = new StringBuilder();
            strForm.Append(string.Format("<html><head></head><body onload=\"document.{0}.submit()\">", FormName));
            strForm.Append(string.Format("<form name=\"{0}\" method=\"{1}\" action=\"{2}\" >", FormName, Method, Url));

            for (int i = 0; i < Inputs.Keys.Count; i++)
            {
                strForm.Append(string.Format("<input name=\"{0}\" type=\"hidden\" value=\"{1}\">", Inputs.Keys[i], Inputs[Inputs.Keys[i]]));
            }
            strForm.Append("</form></body></html>");
            return strForm.ToString();
        }

        private string PreparePOSTForm(string url, System.Collections.Hashtable data)      // post form
        {
            //Set a name for the form
            string formID = "PostForm";
            //Build the form using the specified data to be posted.
            StringBuilder strForm = new StringBuilder();
            strForm.Append("<form id=\"" + formID + "\" name=\"" + formID + "\" action=\"" + url + "\" method=\"POST\">");

            foreach (System.Collections.DictionaryEntry key in data)
            {
                strForm.Append("<input type=\"hidden\" name=\"" + key.Key + "\" value=\"" + key.Value + "\">");
            }


            strForm.Append("</form>");
            //Build the JavaScript which will do the Posting operation.
            StringBuilder strScript = new StringBuilder();
            strScript.Append("<script language='javascript'>");
            strScript.Append("var v" + formID + " = document." + formID + ";");
            strScript.Append("v" + formID + ".submit();");
            strScript.Append("</script>");
            //Return the form and the script concatenated.
            //(The order is important, Form then JavaScript)
            return strForm.ToString() + strScript.ToString();
        }

        public void PayOnline(string transactionId, string firstName, string amount, string productInfo, string email, string mobile)
        {
            Url = PAYU_URL;
            string txnid = GenerateTransactionId();
            Add("key", KEY);
            Add("txnid", txnid);
            Add("amount", amount);
            Add("productinfo", productInfo);
            Add("firstname", firstName);
            Add("phone", mobile);
            Add("email", email);
            Add("surl", success_url);
            Add("furl", failed_url);
            Add("udf1", transactionId);
            string hashString = KEY + "|" + txnid + "|" + amount + "|" + productInfo + "|" + firstName + "|" + email + "|" + transactionId + "||||||||||" + SALT;
            string hash = GenerateSHA512HashCode(hashString);
            Add("hash", hash);
            Post();
        }

        //public void PayOnline(SWPPaymentViewModel model)
        //{
        //    Url = PAYU_URL;
        //    string txnid = GenerateTransactionId();

        //    Add("key", KEY);
        //    Add("txnid", txnid);
        //    Add("surl", success_url);
        //    Add("furl", failed_url);
        //    Add("udf1", model.TransactionId);
        //    Add("amount", model.Amount.ToString());
        //    Add("productinfo", model.ProductInfo);
        //    Add("firstname", model.FirstName);
        //    Add("phone", model.Mobile);
        //    Add("email", model.Email);
        //    string hashString = KEY + "|" + txnid + "|" + model.Amount + "|" + model.ProductInfo + "|" + model.FirstName + "|" + model.Email + "|" + model.TransactionId + "||||||||||" + SALT;
        //    string hash = GenerateSHA512HashCode(hashString);
        //    Add("hash", hash);
        //    Post();
        //}

        //public void HDFCOnlinePaymentForSchemeForm(SWPPaymentViewModel model)
        //{
        //    Url = HDFC_URL;
        //    string txnid = string.IsNullOrEmpty(model.TransactionKey) ? GenerateTransactionId() : model.TransactionKey;

        //    Add("key", HDFC_MERCHANT_KEY);
        //    Add("txnid", txnid);
        //    Add("surl", success_url);
        //    Add("furl", failed_url);
        //    Add("udf1", model.TransactionId);
        //    Add("amount", model.Amount.ToString());
        //    Add("productinfo", model.ProductInfo);
        //    Add("firstname", model.Applicant);
        //    Add("phone", model.Mobile);
        //    Add("email", model.Email);
        //    string hashString = HDFC_MERCHANT_KEY + "|" + txnid + "|" + model.Amount + "|" + model.ProductInfo + "|" + model.FirstName + "|" + model.Email + "|" + model.TransactionId + "||||||||||" + HDFC_SALT;
        //    string hash = GenerateSHA512HashCode(hashString);
        //    Add("hash", hash);
        //    Post();
        //}

        //public void PayOnlineHDFC(SWPPaymentViewModel model)
        //{
        //    Url = HDFC_URL;
        //    string txnid = string.IsNullOrEmpty(model.TransactionKey) ? GenerateTransactionId() : model.TransactionKey;

        //    Add("key", HDFC_MERCHANT_KEY);
        //    Add("txnid", txnid);
        //    //Add("surl", success_url);
        //    //Add("furl", failed_url);
        //    Add("surl", HDFC_RETURN_URL);
        //    Add("furl", HDFC_RETURN_URL);
        //    Add("udf1", model.TransactionId);
        //    Add("udf2", model.RegistrationId.ToString());
        //    Add("udf3", model.OnlineRequestId.ToString());
        //    Add("udf4", model.ChallanId.ToString());
        //    Add("amount", model.Amount.ToString());
        //    Add("productinfo", model.ProductInfo);
        //    Add("firstname", model.Applicant);
        //    Add("phone", model.MobileNo);
        //    Add("email", model.Email);
        //    Add("address1", model.AddressI);
        //    Add("address2", model.AddressII);
        //    Add("city", model.City);
        //    Add("state", model.State);
        //    Add("country", model.Country);
        //    Add("zipcode", model.Zipcode);
        //    string hashString = HDFC_MERCHANT_KEY + "|" + txnid + "|" + model.Amount + "|" + model.ProductInfo + "|" + model.Applicant + "|" + model.Email + "|" + model.TransactionId + "|" + model.RegistrationId.ToString() + "|" + model.OnlineRequestId.ToString() + "|" + model.ChallanId.ToString() + "|||||||" + HDFC_SALT;
        //    string hash = GenerateSHA512HashCode(hashString);
        //    Add("hash", hash);
        //    //HttpContext.Current.Session["hash_sequence"] = hash;
        //    Post();
        //}

        //public void PayBankOfBaroda(SWPPaymentViewModel model)
        //{
        //    iPayPipe pipe = new iPayPipe();
        //    //Initialization
        //    string resourcePath = ConfigurationManager.AppSettings["BOB_RESOURCE_PATH"];
        //    string recieptURL = ConfigurationManager.AppSettings["BOB_RETURN_URL"];
        //    string errorURL = ConfigurationManager.AppSettings["BOB_RETURN_URL"];
        //    string aliasName = ConfigurationManager.AppSettings["BOB_ALIAS_NAME"];
        //    string paymentURL = ConfigurationManager.AppSettings["CHLN_PAYMENT_URL"];

        //    String action = "1";
        //    String currency = "356"; //(ex: “356”)
        //    String language = "USA"; //(ex: “USA”)
        //    String transId = model.TransactionId;
        //    string trackId = model.TransactionKey;

        //    pipe.setResourcePath(resourcePath);
        //    pipe.setKeystorePath(resourcePath);
        //    pipe.setAlias(aliasName);
        //    pipe.setAction(action);
        //    pipe.setCurrency(currency);
        //    pipe.setLanguage(language);
        //    pipe.setResponseURL(recieptURL);
        //    pipe.setErrorURL(errorURL);
        //    pipe.setTransId(transId);
        //    pipe.setTrackId(trackId);
        //    //pipe.setAmt("1");
        //    pipe.setAmt(model.Amount.ToString());
        //    //pipe.setUdf1() - pipe.setUdf5() reserved for bob gateway;

        //    pipe.setUdf6("Noida Authority");
        //    pipe.setUdf7(model.Applicant);
        //    pipe.setUdf8(model.Email);
        //    pipe.setUdf9(model.MobileNo);
        //    pipe.setUdf10(model.AddressI);
        //    pipe.setUdf11(model.Amount.ToString());
        //    pipe.setUdf12(model.TransactionId);

        //    pipe.setUdf13(model.City);
        //    pipe.setUdf14(model.State);
        //    pipe.setUdf15(model.Country);
        //    pipe.setUdf16(model.Zipcode);
        //    pipe.setUdf17(model.BankId.ToString());
        //    pipe.setUdf18(model.BankName);
        //    pipe.setUdf19(model.ChallanId.ToString());
        //    pipe.setUdf20(model.RegistrationId.ToString());
        //    pipe.setUdf21(model.TransactionId);

        //    pipe.performPaymentInitializationHTTP();
        //    var address = pipe.getWebAddress();
        //    if (address != null)
        //    {
        //        HttpContext.Current.Response.Redirect(pipe.getWebAddress());
        //    }
        //    else
        //    {
        //        //HttpContext.Current.Response.Redirect("http://localhost:53000/Online/Payment/Index?rid=" + model.RegistrationId + "&id=" + model.OnlineRequestId + "&actionflag=Challan");
        //        HttpContext.Current.Response.Redirect(paymentURL + "?rid=" + model.RegistrationId + "&id=" + model.OnlineRequestId + "&actionflag=Challan");
        //    }
        //    //pipe.performTransaction();
        //}

        //#region swp payment
        //public void SWPPayOnlineINDUSIND(SWPPaymentViewModel model)
        //{
        //    Url = PAYU_URL;
        //    string txnid = GenerateTransactionId();

        //    Add("key", KEY);
        //    Add("txnid", txnid);
        //    Add("surl", success_url);
        //    Add("furl", failed_url);
        //    Add("udf1", model.TransactionId);
        //    Add("amount", model.Amount.ToString());
        //    Add("productinfo", model.ProductInfo);
        //    Add("firstname", model.FirstName);
        //    Add("phone", model.Mobile);
        //    Add("email", model.Email);
        //    string hashString = KEY + "|" + txnid + "|" + model.Amount + "|" + model.ProductInfo + "|" + model.FirstName + "|" + model.Email + "|" + model.TransactionId + "||||||||||" + SALT;
        //    string hash = GenerateSHA512HashCode(hashString);
        //    Add("hash", hash);
        //    Post();
        //}

        //public void SWPPayOnlineHDFC(SWPPaymentViewModel model)
        //{
        //    Url = HDFC_URL;
        //    string txnid = string.IsNullOrEmpty(model.TransactionKey) ? GenerateTransactionId() : model.TransactionKey;

        //    Add("key", HDFC_MERCHANT_KEY);
        //    Add("txnid", txnid);
        //    Add("surl", success_url);
        //    Add("furl", failed_url);
        //    Add("udf1", model.TransactionId);
        //    Add("amount", model.Amount.ToString());
        //    Add("productinfo", model.ProductInfo);
        //    Add("firstname", model.Applicant);
        //    Add("phone", model.Mobile);
        //    Add("email", model.Email);
        //    string hashString = HDFC_MERCHANT_KEY + "|" + txnid + "|" + model.Amount + "|" + model.ProductInfo + "|" + model.FirstName + "|" + model.Email + "|" + model.TransactionId + "||||||||||" + HDFC_SALT;
        //    string hash = GenerateSHA512HashCode(hashString);
        //    Add("hash", hash);
        //    Post();
        //}
        //#endregion


        public string ChallanPayFormToHDFC(ChallanViewModel model)
        {
            Url = HDFC_URL;
            string txnid = string.IsNullOrEmpty(model.TransactionKey) ? GenerateTransactionId() : model.TransactionKey;
            model.TransactionId = string.IsNullOrEmpty(model.TransactionId) ? txnid : model.TransactionId;
            model.ProductInfo = "Challan";
            model.Rid = model.Rid != null ? model.Rid : 0;
            Add("key", HDFC_MERCHANT_KEY);
            Add("txnid", txnid);
            Add("surl", HDFC_RETURN_URL);
            Add("furl", HDFC_RETURN_URL);
            
            Add("amount", model.Amount.ToString());
            Add("productinfo", model.ProductInfo);
            Add("firstname", model.Allottee);
            Add("phone", model.Mobile_No);
            Add("email", model.Email);
            Add("udf1", model.TransactionId);
            Add("udf2", model.Bank_Id.ToString());
            Add("udf3", model.Challan_Id.ToString());
            //string hashString = HDFC_MERCHANT_KEY + "|" + txnid + "|" + model.Amount + "|" + model.ProductInfo + "|" + model.Allottee + "|" + model.Email + "|" + model.TransactionId + "|"+model.Rid.ToString()+"|"+model.Bank_Id.ToString()+"|"+model.Challan_Id.ToString()+"|||||||" + HDFC_SALT;
            string hashString = HDFC_MERCHANT_KEY + "|" + txnid + "|" + model.Amount + "|" + model.ProductInfo + "|" + model.Allottee + "|" + model.Email + "|" + model.TransactionId + "|" + model.Bank_Id.ToString() +"|"+ model.Challan_Id.ToString() + "||||||||" + HDFC_SALT;
            string hash = GenerateSHA512HashCode(hashString);
            Add("hash", hash);
            //Post();
            string payform = GetPostForm();
            //System.Web.HttpContext.Current.Response.Clear();
            //System.Web.HttpContext.Current.Response.Write(payform);
            return payform;
        }

        public void PayChallanToHDFC(ChallanViewModel model)
        {
            Url = HDFC_URL;
            string txnid = string.IsNullOrEmpty(model.TransactionKey) ? GenerateTransactionId() : model.TransactionKey;
            model.TransactionId = string.IsNullOrEmpty(model.TransactionId) ? txnid : model.TransactionId;
            model.ProductInfo = "Challan";
            Add("key", HDFC_MERCHANT_KEY);
            Add("txnid", txnid);
            Add("surl", HDFC_RETURN_URL);
            Add("furl", HDFC_RETURN_URL);
            Add("udf1", model.TransactionId);
            Add("amount", model.Amount.ToString());
            Add("productinfo", model.ProductInfo);
            Add("firstname", model.Allottee);
            Add("phone", model.Mobile_No);
            Add("email", model.Email);
            
            string hashString = HDFC_MERCHANT_KEY + "|" + txnid + "|" + model.Amount + "|" + model.ProductInfo + "|" + model.Allottee + "|" + model.Email + "|" + model.TransactionId + "||||||||||" + HDFC_SALT;
            string hash = GenerateSHA512HashCode(hashString);
            Add("hash", hash);
            //Post();
            string rsform = GetPostForm();
            //HttpContext.Current.Response.Write(rsform);
            HttpContext.Current.Response.Clear();
            System.Web.HttpContext.Current.Response.Write(rsform);
        }

        public ChallanViewModel ValidateHDFCPayment(System.Web.Mvc.FormCollection form)
        {
            var _Challan = new ChallanViewModel();
            if(form != null)
            {
                //string hash_seq = "key|txnid|amount|productinfo|firstname|email|udf1|udf2|udf3|udf4|udf5|udf6|udf7|udf8|udf9|udf10";
                string HashSequence = ConfigurationManager.AppSettings["HDFC_hashSequence"];

                var transaction = new OnlineTransactionViewModel();

                var id = form["udf1"]; // TransactionId
                var bankid = form["udf2"]; // RegistrationId
                var challanId = form["udf3"]; // ChallanId
                //var serviceRequestId = !string.IsNullOrEmpty(requestId) ? Convert.ToInt32(requestId) : 0;//requestId
                var paidAmount = Convert.ToDecimal(form["amount"]);

                transaction.TransactionStatus = form["status"].ToString();
                transaction.Status = form["status"].ToString();// "success";
                transaction.Error = form["error"];
                transaction.ErrorMessage = form["error_Message"];
                transaction.TransactionKey = form["txnid"].ToString();
                transaction.Mode = form["mode"].ToString();
                transaction.MihPayId = form["mihpayid"];
                transaction.ProductInfo = form["productinfo"];
                transaction.EntryDate = DateTime.Now.ToString();
                transaction.PaymentSource = form["payment_source"];
                transaction.PGType = form["PG_Type"];
                transaction.BankRefNo = form["bank_ref_num"];
                transaction.BankCode = form["bankcode"];
                transaction.NameOnCard = form["name_on_card"];
                transaction.CardNo = form["cardnum"];
                //transaction.cardhash = form["cardhash"];
                transaction.IssuingBank = form["issuing_bank"];
                transaction.CardType = form["card_type"];
                transaction.UDF1 = form["udf1"];
                transaction.UDF2 = form["udf2"];
                transaction.UDF3 = form["udf3"];
                transaction.UDF4 = form["udf4"];
                transaction.ChallanId = form["udf3"];
                transaction.TransactionId = form["udf1"];
                
                _Challan.OnlineTransaction = transaction;

                if (form != null && form["status"].ToString() == "success")
                {
                    string[] paramArr = HashSequence.Split('|');
                    Array.Reverse(paramArr);
                    string paramSequence = ConfigurationManager.AppSettings["HDFC_SALT"] + "|" + form["status"].ToString();
                    foreach (string param in paramArr)
                    {
                        paramSequence += "|";
                        paramSequence = paramSequence + (form[param] != null ? form[param] : "");
                    }

                    string hashSequence = GenerateSHA512HashCode(paramSequence).ToLower();
                    if (hashSequence == form["hash"])
                    {
                        _Challan.IsOnlinePaid = true;
                        _Challan.ReturnTypeId = ReturnType.Success;
                    }
                    else
                    {
                        _Challan.ReturnTypeId = ReturnType.Mismatch;
                    }
                }
                else
                {
                    _Challan.IsOnlinePaid = false;
                    _Challan.ReturnTypeId = ReturnType.Failed;
                }
            }
            else
            {
                _Challan.IsOnlinePaid = false;
                _Challan.ReturnTypeId = ReturnType.None;
            }
            
            return _Challan;
        }
            


        public string forwardToCanaraBank(ChallanViewModel model)
        {
            string query = "";
            //Page page = new Page();
            string spurl = "https://uatsp.sabpaisa.in/SabPaisa/sabPaisaInit";
            //string spurl = "https://securepay.sabpaisa.in/SabPaisa/sabPaisaInit";
            //if (model.spUrl.Trim() != "")
            //{
            //    spurl = model.spUrl.Trim();
            //}
            string txnid = string.IsNullOrEmpty(model.TransactionKey) ? GenerateTransactionId() : model.TransactionKey;
            model.TransactionId = string.IsNullOrEmpty(model.TransactionId) ? txnid : model.TransactionId;

            query = query + spurl + "?";
            query = query + "clientName=" + CB_CLIENT_CODE + "";
            query = query + "&usern=" + CB_UNAME +"";
            query = query + "&pass=" + CB_PASS + "";
            query = query + "&txnId=" + model.TransactionId.Trim() + "";
            query = query + "&amt=" + model.Amount.ToString().Trim() + "";
            query = query + "&authKey=" + CB_AUTH_KEY + "";
            query = query + "&authIV=" + CB_AUTH_IV + "";
            //query = query + "&grNumber=" + model.grNumber.Trim() + "";
            query = query + "&ru=" + CB_RETURN_URL + "";
            query = query + "&failureURL=" + CB_RETURN_URL + "";
            query = query + "&firstName=" + model.Allottee.Trim() + "";
            query = query + "&lstName=" + model.Allottee.Trim() + "";
            query = query + "&Email=" + model.Email.Trim() + "";
            query = query + "&Add=" + model.Address.Trim() + "";
            query = query + "&contactNo=" + model.Mobile_No.Trim() + "";
            query = query + "&programId=" + model.Challan_Id.Trim() + "";
            query = CanaraBankStringEncryption(query, CB_AUTH_IV, CB_AUTH_KEY);

            query = query.Replace("+", "%2B");
            //query = query.Replace(" ", "%20");

            query = spurl + "?query=" + query + "&clientName=" + CB_CLIENT_CODE + "";
            //string SMSScript = "<script>window.open('" + query + "'</script>)";
            //ScriptManager.RegisterStartupScript(page, this.GetType(), "MyScript", SMSScript, true);

            //http://192.168.43.115:8081/SabPaisaOld/sabPaisaInit?query=LUtoyFGxO3SsXx3dyqyaxB9CRvsWlWKh8FuCV6Q9zYGsf0hQJYqX1EuPMOA9n1YNQs08mmyQvOS9F15jOtMCysxR69cjQHUS6smf9aFQuUug9k+X+TfZQsLNEeXwRmApCxrAz2vmZLmSCBVY+dAHlTX6nNgVx7yXbCOQuWu518VLJNPCRZK4Hm+B7bOJLDACXt0xS0ZrPxKTAm25SUPwHyECpNdhPzzX4y77datWLwpDI/uq5LZWgvt4l/9z74G+pAFge94sJWYsCCxSIaDd/JcnEHoRomKVAJhfB1Tt7uU3D37Y6ZtzgCYb5jKmeV6/E7AuatqN7l8zK8h7j32iNMTulCS8fw1kaR7dFrm2OkTYH5oQ/hOeBu+z3LI0z5tXLiBBD9m96HK6UBLNoVVgHhcwuNIhBFQPURzvy+yBhI2IBd+6VQKyDN4AuDxx1hhp8ous7SpBjOndHY2wUaZC85Sts5Xd4JtQd+JFkstQ8xyHhymmM8YtproFx6iIfHA6InAm549jPDKAKMtVyTs16W6bZKjtPPwOnLJV7dYXwjqCyW19+TXYh+YbwLI9t71X&clientName=SSNC2&prodCode=LINKP
            //HttpContext.Current.Response.Redirect(query);
            return query;
        }// sabPaisaIntregration end

        public void PayChallanToCanaraBank(ChallanViewModel model)
        {
            string query = "";
            //Page page = new Page();
            string spurl = "https://uatsp.sabpaisa.in/SabPaisa/sabPaisaInit";
            //string spurl = "https://securepay.sabpaisa.in/SabPaisa/sabPaisaInit";
            //if (model.spUrl.Trim() != "")
            //{
            //    spurl = model.spUrl.Trim();
            //}
            query = query + spurl + "?";
            query = query + "clientName=" + CB_CLIENT_CODE + "";
            query = query + "&usern=" + CB_UNAME + "";
            query = query + "&pass=" + CB_PASS + "";
            query = query + "&txnId=" + model.Challan_Id.Trim() + "";
            query = query + "&amt=" + model.Amount.ToString().Trim() + "";
            query = query + "&authKey=" + CB_AUTH_KEY + "";
            query = query + "&authIV=" + CB_AUTH_IV + "";
            //query = query + "&grNumber=" + model.grNumber.Trim() + "";
            query = query + "&ru=" + CB_RETURN_URL + "";
            query = query + "&failureURL=" + CB_RETURN_URL + "";
            query = query + "&firstName=" + model.Allottee.Trim() + "";
            query = query + "&lstName=" + model.Allottee.Trim() + "";
            query = query + "&Email=" + model.Email.Trim() + "";
            query = query + "&Add=" + model.Address.Trim() + "";
            query = query + "&contactNo=" + model.Mobile_No.Trim() + "";
            query = query + "&programId=" + model.Challan_Id.Trim() + "";
            query = CanaraBankStringEncryption(query, CB_AUTH_IV, CB_AUTH_KEY);

            query = query.Replace("+", "%2B");
            //query = query.Replace(" ", "%20");

            query = spurl + "?query=" + query + "&clientName=" + CB_CLIENT_CODE + "";
            //string SMSScript = "<script>window.open('" + query + "'</script>)";
            //ScriptManager.RegisterStartupScript(page, this.GetType(), "MyScript", SMSScript, true);

            //http://192.168.43.115:8081/SabPaisaOld/sabPaisaInit?query=LUtoyFGxO3SsXx3dyqyaxB9CRvsWlWKh8FuCV6Q9zYGsf0hQJYqX1EuPMOA9n1YNQs08mmyQvOS9F15jOtMCysxR69cjQHUS6smf9aFQuUug9k+X+TfZQsLNEeXwRmApCxrAz2vmZLmSCBVY+dAHlTX6nNgVx7yXbCOQuWu518VLJNPCRZK4Hm+B7bOJLDACXt0xS0ZrPxKTAm25SUPwHyECpNdhPzzX4y77datWLwpDI/uq5LZWgvt4l/9z74G+pAFge94sJWYsCCxSIaDd/JcnEHoRomKVAJhfB1Tt7uU3D37Y6ZtzgCYb5jKmeV6/E7AuatqN7l8zK8h7j32iNMTulCS8fw1kaR7dFrm2OkTYH5oQ/hOeBu+z3LI0z5tXLiBBD9m96HK6UBLNoVVgHhcwuNIhBFQPURzvy+yBhI2IBd+6VQKyDN4AuDxx1hhp8ous7SpBjOndHY2wUaZC85Sts5Xd4JtQd+JFkstQ8xyHhymmM8YtproFx6iIfHA6InAm549jPDKAKMtVyTs16W6bZKjtPPwOnLJV7dYXwjqCyW19+TXYh+YbwLI9t71X&clientName=SSNC2&prodCode=LINKP
            HttpContext.Current.Response.Redirect(query);
            //return query;
        }// sabPaisaIntregration end
        public void PayToCanaraBank(ChallanViewModel model)
        {
            string query = "";
            //Page page = new Page();
            string spurl = "https://uatsp.sabpaisa.in/SabPaisa/sabPaisaInit";
            //string spurl = "https://securepay.sabpaisa.in/SabPaisa/sabPaisaInit";
            //if (model.spUrl.Trim() != "")
            //{
            //    spurl = model.spUrl.Trim();
            //}
            query = query + spurl + "?";
            query = query + "clientName=" + CB_CLIENT_CODE + "";
            query = query + "&usern=" + CB_UNAME + "";
            query = query + "&pass=" + CB_PASS + "";
            query = query + "&txnId=" + model.Challan_Id.Trim() + "";
            query = query + "&amt=" + model.Amount.ToString().Trim() + "";
            query = query + "&authKey=" + CB_AUTH_KEY + "";
            query = query + "&authIV=" + CB_AUTH_IV + "";
            //query = query + "&grNumber=" + model.grNumber.Trim() + "";
            query = query + "&ru=" + CB_RETURN_URL + "";
            query = query + "&failureURL=" + CB_RETURN_URL + "";
            query = query + "&firstName=" + model.Allottee.Trim() + "";
            query = query + "&lstName=" + model.Allottee.Trim() + "";
            query = query + "&Email=" + model.Email.Trim() + "";
            query = query + "&Add=" + model.Address.Trim() + "";
            query = query + "&contactNo=" + model.Mobile_No.Trim() + "";
            query = query + "&programId=" + model.Challan_Id.Trim() + "";
            query = CanaraBankStringEncryption(query, CB_AUTH_IV, CB_AUTH_KEY);

            query = query.Replace("+", "%2B");
            //query = query.Replace(" ", "%20");

            query = spurl + "?query=" + query + "&clientName=" + CB_CLIENT_CODE + "";
            //string SMSScript = "<script>window.open('" + query + "'</script>)";
            //ScriptManager.RegisterStartupScript(page, this.GetType(), "MyScript", SMSScript, true);

            //http://192.168.43.115:8081/SabPaisaOld/sabPaisaInit?query=LUtoyFGxO3SsXx3dyqyaxB9CRvsWlWKh8FuCV6Q9zYGsf0hQJYqX1EuPMOA9n1YNQs08mmyQvOS9F15jOtMCysxR69cjQHUS6smf9aFQuUug9k+X+TfZQsLNEeXwRmApCxrAz2vmZLmSCBVY+dAHlTX6nNgVx7yXbCOQuWu518VLJNPCRZK4Hm+B7bOJLDACXt0xS0ZrPxKTAm25SUPwHyECpNdhPzzX4y77datWLwpDI/uq5LZWgvt4l/9z74G+pAFge94sJWYsCCxSIaDd/JcnEHoRomKVAJhfB1Tt7uU3D37Y6ZtzgCYb5jKmeV6/E7AuatqN7l8zK8h7j32iNMTulCS8fw1kaR7dFrm2OkTYH5oQ/hOeBu+z3LI0z5tXLiBBD9m96HK6UBLNoVVgHhcwuNIhBFQPURzvy+yBhI2IBd+6VQKyDN4AuDxx1hhp8ous7SpBjOndHY2wUaZC85Sts5Xd4JtQd+JFkstQ8xyHhymmM8YtproFx6iIfHA6InAm549jPDKAKMtVyTs16W6bZKjtPPwOnLJV7dYXwjqCyW19+TXYh+YbwLI9t71X&clientName=SSNC2&prodCode=LINKP
            HttpContext.Current.Response.Redirect(query);
            //return query;
        }// sabPaisaIntregration end

        public ChallanViewModel ValidateCanaraBankPayment(System.Web.Mvc.FormCollection form)
        {
            String query = HttpContext.Current.Request["query"]; query = query.Replace("%2B", "+");
            String authKey = ConfigurationManager.AppSettings["CBAuthenticationKey"]; //<< retrieve from your configurations>>;
            String authIV = ConfigurationManager.AppSettings["CBAuthenticationIV"]; //<< retrieve from your configurations>>; 
            String decText = null;
            //decText = SabPaisa1.decrypt1(query, authIV, authKey);
            decText = CanaraBankStringDecryption(query, authIV, authKey);
            Dictionary<string, string> queryDictonary = new Dictionary<string, string>(); queryDictonary = CanaraBankQuearyParser(decText);


            foreach (KeyValuePair<string, string> pair in queryDictonary)
            {
                Console.WriteLine(pair.Key.ToString() + " - " + pair.Value.ToString());
            }

            var challan = new ChallanViewModel();
            challan.ReturnTypeId = ReturnType.None;
            return challan;
        }

        public static string CanaraBankStringEncryption(string spURL, string AuthIV, string AuthKey)
        {
            using (var csp = new AesCryptoServiceProvider())
            {
                ICryptoTransform e = GetCryptoTransform(csp, true, AuthIV, AuthKey);
                byte[] inputBuffer = Encoding.UTF8.GetBytes(spURL);
                byte[] output = e.TransformFinalBlock(inputBuffer, 0, inputBuffer.Length);

                string encrypted = Convert.ToBase64String(output);

                return encrypted;
            }
        }//for canara bank

        public static string CanaraBankStringDecryption(string encrypted, string AuthIV, string AuthKey)
        {
            using (var csp = new AesCryptoServiceProvider())
            {
                // encrypted = encrypted.Substring(0, encrypted.IndexOf("&"));
                var d = GetCryptoTransform(csp, false, AuthIV, AuthKey);
                byte[] output = Convert.FromBase64String(encrypted);

                byte[] decryptedOutput = d.TransformFinalBlock(output, 0, output.Length);
                string decypted = Encoding.UTF8.GetString(decryptedOutput);
                return decypted;
            }
        }//for canara bank

        private static Dictionary<string, string> CanaraBankQuearyParser(String values)
        {
            Dictionary<string, string> dict = new Dictionary<string, string>();
            //String values = "pgRespCode=F&PGTxnNo=37811436&SabPaisaTxId=7399702091711511122664015&issuerRefNo=NA&authIdCode=0&amount=57.0&clientTxnId=TESTING020917115040588&firstName=TPK&lastName=Test&payMode=CreditCards&email=test@gmail.com&mobileNo=9908944111&spRespCode=0000&cid=null&bid=null&clientCode=CXY10&payeeProfile=Student&transDate=Sat Sep 02 11:55:00 IST 2017&spRespStatus=success¶m3=BE&challanNo=&reMsg=null&orgTxnAmount=55.0&programId=mtech";

            string[] sites = values.Split('&');
            String[] token;

            foreach (string s in sites)
            {
                token = s.Split('=');
                dict.Add(token.GetValue(0).ToString(), token.GetValue(1).ToString());
            }
            return dict;
        }
        private static ICryptoTransform GetCryptoTransform(AesCryptoServiceProvider csp, bool encrypting, String AuthIV, String AuthKey)
        {
            csp.Mode = CipherMode.CBC;
            csp.Padding = PaddingMode.PKCS7;
            String iv = AuthIV;
            String AESKey1 = AuthKey;
            csp.IV = Encoding.UTF8.GetBytes(iv);
            byte[] inputBuffer = Encoding.UTF8.GetBytes(AESKey1);
            csp.Key = Encoding.UTF8.GetBytes(AESKey1);
            if (encrypting)
            {
                return csp.CreateEncryptor();
            }
            return csp.CreateDecryptor();
        }
    }

    #region  // Canara Bank integration online payment
    public class CBPayViewModel
    {
        public string prodCode { get; set; }
        public string clientCode { get; set; }
        public string userName { get; set; }
        public string pass { get; set; }
        public string clientTxnId { get; set; }
        public string amt { get; set; }
        public string authKey { get; set; }
        public string authIV { get; set; }
        public string successUrl { get; set; }
        public string failureUrl { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string email { get; set; }
        public string add { get; set; }
        public string contactNo { get; set; }
        public string programId { get; set; }
        public string spUrl { get; set; }

        public Hashtable QueryValue()
        {
            Hashtable hst = new Hashtable();

            hst.Add(pass, "arvimd");
            return hst;
        }
    }

    //Canara Bank Payment Gateway
    public class CanaraBankIntegration
    {
        public string forwardToSabPaisa(CBPayViewModel sabPaisaMember)
        {
            string query = "";
            //Page page = new Page();
            string spurl = "https://uatsp.sabpaisa.in/SabPaisa/sabPaisaInit";
            //string spurl = "https://securepay.sabpaisa.in/SabPaisa/sabPaisaInit";
            if (sabPaisaMember.spUrl.Trim() != "")
            {
                spurl = sabPaisaMember.spUrl.Trim();
            }
            query = query + spurl + "?";
            query = query + "clientName=" + sabPaisaMember.clientCode.Trim() + "";
            query = query + "&usern=" + sabPaisaMember.userName.Trim() + "";
            query = query + "&pass=" + sabPaisaMember.pass.Trim() + "";
            query = query + "&txnId=" + sabPaisaMember.clientTxnId.Trim() + "";
            query = query + "&amt=" + sabPaisaMember.amt.Trim() + "";
            query = query + "&authKey=" + sabPaisaMember.authKey.Trim() + "";
            query = query + "&authIV=" + sabPaisaMember.authIV.Trim() + "";
            //query = query + "&grNumber=" + sabPaisaMember.grNumber.Trim() + "";
            query = query + "&ru=" + sabPaisaMember.successUrl.Trim() + "";
            query = query + "&failureURL=" + sabPaisaMember.failureUrl.Trim() + "";
            query = query + "&firstName=" + sabPaisaMember.firstName.Trim() + "";
            query = query + "&lstName=" + sabPaisaMember.lastName.Trim() + "";
            query = query + "&Email=" + sabPaisaMember.email.Trim() + "";
            query = query + "&Add=" + sabPaisaMember.add.Trim() + "";
            query = query + "&contactNo=" + sabPaisaMember.contactNo.Trim() + "";
            query = query + "&programId=" + sabPaisaMember.programId.Trim() + "";
            query = CanaraBankStringEncryption(query, sabPaisaMember.authIV, sabPaisaMember.authKey);



            query = query.Replace("+", "%2B");
            //query = query.Replace(" ", "%20");

            query = spurl + "?query=" + query + "&clientName=" + sabPaisaMember.clientCode.Trim() + "";
            //string SMSScript = "<script>window.open('" + query + "'</script>)";
            //ScriptManager.RegisterStartupScript(page, this.GetType(), "MyScript", SMSScript, true);

            //http://192.168.43.115:8081/SabPaisaOld/sabPaisaInit?query=LUtoyFGxO3SsXx3dyqyaxB9CRvsWlWKh8FuCV6Q9zYGsf0hQJYqX1EuPMOA9n1YNQs08mmyQvOS9F15jOtMCysxR69cjQHUS6smf9aFQuUug9k+X+TfZQsLNEeXwRmApCxrAz2vmZLmSCBVY+dAHlTX6nNgVx7yXbCOQuWu518VLJNPCRZK4Hm+B7bOJLDACXt0xS0ZrPxKTAm25SUPwHyECpNdhPzzX4y77datWLwpDI/uq5LZWgvt4l/9z74G+pAFge94sJWYsCCxSIaDd/JcnEHoRomKVAJhfB1Tt7uU3D37Y6ZtzgCYb5jKmeV6/E7AuatqN7l8zK8h7j32iNMTulCS8fw1kaR7dFrm2OkTYH5oQ/hOeBu+z3LI0z5tXLiBBD9m96HK6UBLNoVVgHhcwuNIhBFQPURzvy+yBhI2IBd+6VQKyDN4AuDxx1hhp8ous7SpBjOndHY2wUaZC85Sts5Xd4JtQd+JFkstQ8xyHhymmM8YtproFx6iIfHA6InAm549jPDKAKMtVyTs16W6bZKjtPPwOnLJV7dYXwjqCyW19+TXYh+YbwLI9t71X&clientName=SSNC2&prodCode=LINKP

            return query;
        }// sabPaisaIntregration end

      

        public Dictionary<string, string> subPaisaResponse(string query, string authIV, string authKey)
        {
            string decQuery = "";
            query.Replace("%2B", "+");
            //query.Replace(" ", "+");

            decQuery = DecryptString(query, authIV, authKey);
            Dictionary<string, string> dictParams = new Dictionary<string, string>();

            dictParams = quearyParser(decQuery);

            /*foreach (KeyValuePair<string, string> pair in dictParams)
		    {
			    Console.WriteLine(pair.Key.ToString ()+ "  -  "  + pair.Value.ToString () );
		    }*/
            return dictParams;
        }

        public static string CanaraBankStringEncryption(string spURL, string AuthIV, string AuthKey)
        {
            using (var csp = new AesCryptoServiceProvider())
            {
                ICryptoTransform e = GetCryptoTransform(csp, true, AuthIV, AuthKey);
                byte[] inputBuffer = Encoding.UTF8.GetBytes(spURL);
                byte[] output = e.TransformFinalBlock(inputBuffer, 0, inputBuffer.Length);

                string encrypted = Convert.ToBase64String(output);

                return encrypted;
            }
        }

        private static ICryptoTransform GetCryptoTransform(AesCryptoServiceProvider csp, bool encrypting, String AuthIV, String AuthKey)
        {
            csp.Mode = CipherMode.CBC;
            csp.Padding = PaddingMode.PKCS7;
            String iv = AuthIV;
            String AESKey1 = AuthKey;
            csp.IV = Encoding.UTF8.GetBytes(iv);
            byte[] inputBuffer = Encoding.UTF8.GetBytes(AESKey1);
            csp.Key = Encoding.UTF8.GetBytes(AESKey1);
            if (encrypting)
            {
                return csp.CreateEncryptor();
            }
            return csp.CreateDecryptor();
        }

        public static string DecryptString(string encrypted, string AuthIV, string AuthKey)
        {
            using (var csp = new AesCryptoServiceProvider())
            {
                // encrypted = encrypted.Substring(0, encrypted.IndexOf("&"));
                var d = GetCryptoTransform(csp, false, AuthIV, AuthKey);
                byte[] output = Convert.FromBase64String(encrypted);

                byte[] decryptedOutput = d.TransformFinalBlock(output, 0, output.Length);
                string decypted = Encoding.UTF8.GetString(decryptedOutput);
                return decypted;
            }
        }

        private static Dictionary<string, string> quearyParser(String values)
        {
            Dictionary<string, string> dict = new Dictionary<string, string>();
            //String values = "pgRespCode=F&PGTxnNo=37811436&SabPaisaTxId=7399702091711511122664015&issuerRefNo=NA&authIdCode=0&amount=57.0&clientTxnId=TESTING020917115040588&firstName=TPK&lastName=Test&payMode=CreditCards&email=test@gmail.com&mobileNo=9908944111&spRespCode=0000&cid=null&bid=null&clientCode=CXY10&payeeProfile=Student&transDate=Sat Sep 02 11:55:00 IST 2017&spRespStatus=success¶m3=BE&challanNo=&reMsg=null&orgTxnAmount=55.0&programId=mtech";

            string[] sites = values.Split('&');
            String[] token;

            foreach (string s in sites)
            {
                token = s.Split('=');
                dict.Add(token.GetValue(0).ToString(), token.GetValue(1).ToString());
            }
            return dict;
        }

        public int randomTxnId()
        {
            Random random = new Random();
            int num = random.Next();
            Console.WriteLine("No >> " + num);
            return num;
        }
    }
    #endregion

    public static class PGStatusCode
    {
        public static class CanaraBank
        {
            public static string INITIATED = "0100";
            public static string SUCCESS = "0000";
            public static string FAILURE = "0300";
            public static string ABORTED = "0200";
            public static string CHALLAN_GENERATED = "0400";
            public static string REFUND_INITIATED = "0600";
            public static string REFUNDED = "0700";
            public static string SETTELED = "0800";
        }
    }
}
