using MvcCoreN8NSample.Models;
using Newtonsoft.Json;

namespace MvcCoreN8NSample.Services
{
    public class N8NService
    {
        public async Task<Response> Execute(string web)
        {
            string urlHost = "http://localhost:5678/";
            string request = "webhook/probando";
            using (HttpClient client = new HttpClient())
            {
                Data data = new Data { PaginaWeb = web };
                client.BaseAddress = new Uri(urlHost);
                var response = await client.PostAsJsonAsync(request, data);
                // Extraemos los datos de la respuesta mapeando
                // con la clase response con los tags JsonProperty
                Response datos = await response.Content.ReadAsAsync<Response>();
                return datos;
            }
        }
    }
}
