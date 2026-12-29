using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NST.Noida.ERP.FMS.ViewModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.Common.Helpers
{
    public class HttpClientHelper : IHttpClientHelper
    {
        private readonly string _bankApiBaseUrl = ConfigurationManager.AppSettings["BANK_API_BASE_URL"].ToString(CultureInfo.CurrentCulture);

        private readonly string _jalApiBaseUrl = ConfigurationManager.AppSettings["JAL_API_BASE_URL"].ToString(CultureInfo.CurrentCulture);
        private readonly string _jalApiUserName = ConfigurationManager.AppSettings["JAL_API_USERNAME"].ToString(CultureInfo.CurrentCulture);
        private readonly string _jalApiPassword = ConfigurationManager.AppSettings["JAL_API_PASSWORD"].ToString(CultureInfo.CurrentCulture);
        private readonly string _jalApiGrantType = ConfigurationManager.AppSettings["JAL_API_GRANTTYPE"].ToString(CultureInfo.CurrentCulture);

        /// <summary>
        /// Convert Json to Object
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public static object ConvertJsonToObject(string json)
        {
            return JsonConvert.DeserializeObject<object>(json);
        }
        /// <summary>
        /// Convert Object to Json
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static string ConvertObjectToJson(object obj)
        {
            return JsonConvert.SerializeObject(obj);
        }
        /// <summary>
        /// Convert string to Json
        /// </summary>
        /// <param name="InputObj"></param>
        /// <returns></returns>
        public static JObject ConvertStringToJson(string InputObj)
        {
            JObject result = null;
            if (InputObj != null)
            {
                result = JObject.Parse(InputObj);
            }

            return result;
        }
        /// <summary>
        /// This method can be call for GET type API
        /// </summary>
        /// <param name="baseUrl"></param>
        /// <returns></returns>
        public async Task<T> GetRequest<T>(string baseUrl, string requestUri)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                HttpResponseMessage Res = await client.GetAsync(requestUri);
                if (Res.IsSuccessStatusCode)
                {
                    var GetResponse = Res.Content.ReadAsStringAsync().Result;
                    return JsonConvert.DeserializeObject<T>(GetResponse);
                }
                return default(T);

            }
        }

        public async Task<T> PostRequest<T>(string baseUrl, string requestUri, T data)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var json = JsonConvert.SerializeObject(data);
                var sdata = new StringContent(json, Encoding.UTF8, "application/json");

                //HttpResponseMessage Res = await client.GetAsync(requestUri);

                //var response = await client.PostAsync(url, data);
                var response = await client.PostAsync(requestUri, sdata);
                var result = await response.Content.ReadAsStringAsync();

                //if (Res.IsSuccessStatusCode)
                //{
                //    var GetResponse = Res.Content.ReadAsStringAsync().Result;
                //    return JsonConvert.DeserializeObject<T>(GetResponse);
                //}
                return default(T);

            }
        }

        public async Task<T> GetToken<T>(string baseUrl, string requestUri)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl);
                client.DefaultRequestHeaders.Clear();              
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/x-www-form-urlencoded"));

                //HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, requestUri);
                //////request.Content = new StringContent("{\"username\":\"admin\",\"password\":Admin\",\"grant_type\":password}", Encoding.UTF8, "application/json");//CONTENT-TYPE header
                //request.Content = new StringContent("{\"username\":\"admin\",\"password\":Admin\",\"grant_type\":password}", Encoding.UTF8, "application/x-www-form-urlencoded");//CONTENT-TYPE header
                //var Re2s = client.SendAsync(request);
                //HttpResponseMessage Res = await client.GetAsync(requestUri);
                
                //if (Res.IsSuccessStatusCode)
                //{
                //    var GetResponse = Res.Content.ReadAsStringAsync().Result;
                //    return JsonConvert.DeserializeObject<T>(GetResponse);
                //}

                string body = "grant_type=password&username=admin&password=Admin";

                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, client.BaseAddress)
                {
                    Content = new StringContent(body, Encoding.UTF8, "application/x-www-form-urlencoded")//CONTENT-TYPE header  
                };

                List<KeyValuePair<string, string>> postData = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("grant_type", _jalApiGrantType),
                    new KeyValuePair<string, string>("username", _jalApiUserName),
                    new KeyValuePair<string, string>("password", _jalApiPassword)
                };

                request.Content = new FormUrlEncodedContent(postData);
                HttpResponseMessage tokenResponse = await client.PostAsync(requestUri, new FormUrlEncodedContent(postData));//.Result
  
                var _JalApiToken = tokenResponse.Content.ReadAsAsync<T>(new[] { new JsonMediaTypeFormatter() }).Result;

                return default(T);
            }
        }

        public async Task<T> PostJalPaymentReceipt<T>(string baseUrl, string requestUri, JalApiModel data)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("Authorization", "shatrughna");

                var json = JsonConvert.SerializeObject(data);
                var sdata = new StringContent(json, Encoding.UTF8, "application/json");

                //HttpResponseMessage Res = await client.GetAsync(requestUri);

                //var response = await client.PostAsync(url, data);
                var response = await client.PostAsync(requestUri, sdata);
                var result = await response.Content.ReadAsStringAsync();

                //if (Res.IsSuccessStatusCode)
                //{
                //    var GetResponse = Res.Content.ReadAsStringAsync().Result;
                //    return JsonConvert.DeserializeObject<T>(GetResponse);
                //}
                return default(T);

            }
        }   


        public BankApiToken GetJalApiToken()
        {
            BankApiToken _JalApiToken = null;
            string _actionUrl = "token";
            HttpClientHandler handler = new HttpClientHandler() { UseDefaultCredentials = false };
            HttpClient client = new HttpClient(handler);
            try
            {
                client.BaseAddress = new Uri(_jalApiBaseUrl);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/x-www-form-urlencoded"));

                string body = "grant_type=password&username=admin&password=Admin";

                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, client.BaseAddress)
                {
                    Content = new StringContent(body, Encoding.UTF8, "application/x-www-form-urlencoded")//CONTENT-TYPE header  
                };

                List<KeyValuePair<string, string>> postData = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("grant_type", _jalApiGrantType),
                    new KeyValuePair<string, string>("username", _jalApiUserName),
                    new KeyValuePair<string, string>("password", _jalApiPassword)
                };

                request.Content = new FormUrlEncodedContent(postData);
                HttpResponseMessage tokenResponse = client.PostAsync(_actionUrl, new FormUrlEncodedContent(postData)).Result;

                //var token = tokenResponse.Content.ReadAsStringAsync().Result;    
                _JalApiToken = tokenResponse.Content.ReadAsAsync<BankApiToken>(new[] { new JsonMediaTypeFormatter() }).Result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _JalApiToken;
        }
        public JalApiModel PostJalReceiptData(string accessToken, JalApiModel JalReceiptData)
        {
            try
            {
                //string baseUrl = "http://103.145.36.151:89/api/Challan/InsertChallan";
                string baseUrl = _jalApiBaseUrl + "api/Challan/InsertChallan";

                HttpClientHandler handler = new HttpClientHandler() { UseDefaultCredentials = false };
                HttpClient client = new HttpClient(handler)
                {
                    BaseAddress = new Uri(baseUrl)
                };
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("Authorization", "bearer " + accessToken);

                var _jsonApiModel = JsonConvert.SerializeObject(JalReceiptData);

                //string requestjson = JsonConvert.SerializeObject(new { Challan_Details = new { Erp_Receipt_Id = JalReceiptData.Erp_Receipt_Id, Rid = JalReceiptData.Rid, Consumer_No = JalReceiptData.Consumer_No, Paid_Amt = JalReceiptData.Paid_Amt, Challan_NO = JalReceiptData.Challan_NO, Clearance_Date = JalReceiptData.Clearance_Date, Status = JalReceiptData.Status, Bank_Code = JalReceiptData.Bank_Code } });

                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, Uri.EscapeUriString(client.BaseAddress.ToString()))
                {
                    Content = new StringContent(_jsonApiModel, Encoding.UTF8, "application/json")
                };
                request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                HttpResponseMessage tokenResponse = client.PostAsync(Uri.EscapeUriString(client.BaseAddress.ToString()), request.Content).Result;
                if (tokenResponse.IsSuccessStatusCode)
                {
                    //JalReceiptData = await tokenResponse.Content.ReadAsAsync<JalApiModel>(new[] { new JsonMediaTypeFormatter() });
                    JalReceiptData.Status = "OK";
                }
                else
                {
                    JalReceiptData.Status = "FAILED";
                }
            }
            catch (HttpRequestException ex)
            {

            }
            return JalReceiptData;
        }
    }
}
