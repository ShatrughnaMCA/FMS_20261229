using NST.Noida.ERP.FMS.ViewModel;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.Common.Helpers
{
    public interface IHttpClientHelper
    {
        Task<T> GetRequest<T>(string baseUrl, string requestUri);
        Task<T> PostRequest<T>(string baseUrl, string requestUri, T data);
        Task<T> GetToken<T>(string baseUrl, string requestUri);
        Task<T> PostJalPaymentReceipt<T>(string baseUrl, string requestUri, JalApiModel data);
        BankApiToken GetJalApiToken();
        JalApiModel PostJalReceiptData(string accessToken, JalApiModel JalReceiptData);
    }
}