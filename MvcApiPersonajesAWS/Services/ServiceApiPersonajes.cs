using MvcApiPersonajesAWS.Models;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace MvcApiPersonajesAWS.Services
{
    public class ServiceApiPersonajes
    {
        private string ApiUrl;
        private MediaTypeWithQualityHeaderValue header;
        public ServiceApiPersonajes(IConfiguration configuration)
        {
            this.header = new MediaTypeWithQualityHeaderValue
                ("application/json");
            this.ApiUrl = configuration.GetValue<string>
                ("ApiUrl:ApiPersonajes");
        }

        public async Task<List<Personaje>> GetPersonajesAsync()
        {
            using (HttpClient client = new HttpClient())
            {
                string request = "api/personajes";

                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(this.header);
                HttpResponseMessage response =
                    await client.GetAsync(this.ApiUrl + request);
                if (response.IsSuccessStatusCode)
                {
                    List<Personaje> data =
                        await response.Content.ReadAsAsync<List<Personaje>>();
                    return data;
                }
                else
                {
                    return null;
                }
            }
        }
        public async Task CreatePersonajeAsync
            (string nombre, string imagen)
        {
            using (HttpClient client = new HttpClient())
            {
                string request = "api/personajes";

                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(this.header);
                Personaje p = new Personaje
                {
                    IdPersonaje = 0,
                    Nombre = nombre,
                    Imagen = imagen
                };
                string json = JsonConvert.SerializeObject(p);
                StringContent content = new StringContent
                    (json, Encoding.UTF8, "application/json");
                HttpResponseMessage response =
                    await client.PostAsync(this.ApiUrl + request, content);

            }
        }
    }
}
