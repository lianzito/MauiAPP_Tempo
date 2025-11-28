using System;
using System.Collections.Generic;
using System.Text;

using Newtonsoft.Json.Linq;

namespace MauiApp1.Services
{
    public class WeatherService
    {
        // SUBSTITUA PELA SUA CHAVE API REAL
        private const string API_KEY = "7d92fe6bec6dd8c315d6b5ac496a0103";
        private const string BASE_URL = "[https://api.openweathermap.org/data/2.5/weather](https://api.openweathermap.org/data/2.5/weather)";

        public async Task<(string Temp, string Descricao)> GetPrevisaoAsync(string cidade)
        {
            using (var client = new HttpClient())
            {
                var url = $"{BASE_URL}?q={cidade}&appid={API_KEY}&units=metric&lang=pt_br";
                var response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var data = JObject.Parse(json);

                    string temp = data["main"]["temp"].ToString() + "°C";
                    string desc = data["weather"][0]["description"].ToString();

                    return (temp, desc);
                }
                return (null, null);
            }
        }
    }
}
