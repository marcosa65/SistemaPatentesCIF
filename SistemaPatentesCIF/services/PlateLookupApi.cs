
using SistemaPatentesCIF.utils;
using System.Diagnostics;
using System.Net.Http;
using System.Net.NetworkInformation;



namespace SistemaPatentesCIF.services
{
   

    public static class PlateLookupApi
    {
        // Se recomienda reutilizar la instancia de HttpClient en aplicaciones reales
        // para evitar el agotamiento de sockets.
        private static readonly HttpClient client = new HttpClient();
        private static string? jsonResult;
        public static async Task<string?> LookupPlate(string plate)
        {
            // 1. Reemplazá con tu clave generada en el panel de Clasificar (Llaves API)
            string apiKey = "clk_xDLme7-6YGoZr5knHsvcXSAojDNrwc3uLU5cF98Nmyw";
            string patenteAConsultar = plate; // Formato de patente a buscar

            try
            {
                await ConsultarPatenteClasificarAsync(patenteAConsultar, apiKey);
                return jsonResult;
            }
            catch (Exception ex)
            {
                AlfredLogger.Info("PlateLookupApi.cs", $"Ocurrió un error: {ex.Message}");
                return null;
            }
        }

        public static async Task ConsultarPatenteClasificarAsync(string patente, string apiKey)
        {
            // Endpoint básico de identificación vehicular según la documentación de Clasificar
            string url = $"https://api.clasific.ar/v2/vehicles/{patente}?classification=true";

            // Crear el mensaje de la solicitud HTTP GET
            using (var request = new HttpRequestMessage(HttpMethod.Get, url))
            {
                // Inyectar el Header obligatorio de autenticación de Clasificar
                request.Headers.Add("x-api-key", apiKey);
                request.Headers.Add("Accept", "application/json");

                // Enviar la petición de forma asincrónica
                HttpResponseMessage response = await client.SendAsync(request);

                if (response.IsSuccessStatusCode)
                {
                    string jsonResponse = await response.Content.ReadAsStringAsync();
                    AlfredLogger.Info("PlateLookupApi.cs", "Respuesta exitosa de Clasificar:");
                    // Parsear los datos del JSON recibido
                    AlfredLogger.Info("PlateLookupApi.cs", $"Respuesta API: \n{jsonResponse}");
                    jsonResult = jsonResponse;
                }
                else
                {
                    AlfredLogger.Info("PlateLookupApi.cs", "Error al consultar la patente en Clasificar.");
                    jsonResult = null;
                }
            }
        }


        public static bool GetStatus()
        {
            try
            {
                Ping ping = new();

                PingReply reply =
                    ping.Send("api.clasific.ar", 1000);

                return reply.Status == IPStatus.Success;
            }
            catch
            {
                return false;
            }
        }

    }
}
