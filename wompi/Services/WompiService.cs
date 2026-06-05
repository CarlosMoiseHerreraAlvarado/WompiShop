using System;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace wompi.Services
{
    public class WompiService
    {
        // estaos valores vienen de Web.config <appSettings>
        private readonly string _clientId = ConfigurationManager.AppSettings["Wompi:ClientId"];
        private readonly string _clientSecret = ConfigurationManager.AppSettings["Wompi:ClientSecret"];
        private readonly string _audience = ConfigurationManager.AppSettings["Wompi:Audience"];
        private const string _tokenUrl = "https://id.wompi.sv/connect/token";
        private const string _apiBase = "https://api.wompi.sv";

        private async Task<string> GetTokenAsync()
        {
            using (var http = new HttpClient())
            {
                var body = new StringContent(
                    $"grant_type=client_credentials" +
                    $"&client_id={Uri.EscapeDataString(_clientId)}" +
                    $"&client_secret={Uri.EscapeDataString(_clientSecret)}" +
                    $"&audience={Uri.EscapeDataString(_audience)}",
                    Encoding.UTF8,
                    "application/x-www-form-urlencoded");

                var resp = await http.PostAsync(_tokenUrl, body);
                if (!resp.IsSuccessStatusCode)
                {
                    var errorBody = await resp.Content.ReadAsStringAsync();
                    throw new Exception($"Wompi Token Error ({resp.StatusCode}): {errorBody}");
                }
                dynamic obj = JsonConvert.DeserializeObject(await resp.Content.ReadAsStringAsync());
                return (string)obj.access_token;
            }
        }

        public async Task<WompiEnlaceResponse> CrearEnlacePagoAsync(
            string identificadorComercio,
            decimal monto,
            string nombreProducto,
            string urlRedirect = null)
        {
            var token = await GetTokenAsync();

            using (var http = new HttpClient())
            {
                http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);

                var payload = new
                {
                    identificadorEnlaceComercio = identificadorComercio,
                    monto = monto,
                    nombreProducto = nombreProducto,
                    urlRedirect = urlRedirect,
                    formasPago = new
                    {
                        pagoConTarjeta = true,
                        pagoEnCuotas = false,
                        pagoConPuntos = false
                    }
                };

                var json = JsonConvert.SerializeObject(payload,
                    new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var resp = await http.PostAsync($"{_apiBase}/EnlacePago", content);
                if (!resp.IsSuccessStatusCode)
                {
                    var errorBody = await resp.Content.ReadAsStringAsync();
                    throw new Exception($"Wompi Enlace Error ({resp.StatusCode}): {errorBody}");
                }

                return JsonConvert.DeserializeObject<WompiEnlaceResponse>(
                    await resp.Content.ReadAsStringAsync());
            }
        }
    }

    public class WompiEnlaceResponse
    {
        [JsonProperty("idEnlace")]
        public int IdEnlace { get; set; }

        [JsonProperty("urlEnlace")]
        public string UrlEnlace { get; set; }

        [JsonProperty("urlQrCodeEnlace")]
        public string UrlQrCodeEnlace { get; set; }

        [JsonProperty("esProductivo")]
        public bool esProductivo { get; set; }
    }
}


