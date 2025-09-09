using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace WeatherDashboard
{
    public static class WeatherApi
    {
        private static readonly HttpClient client = new HttpClient();

        public static async Task<WeatherData> GetWeatherAsync(string city)
        {
            string url = $"{Config.BaseUrl}?q={city}&appid={Config.ApiKey}&units=metric";

            try
            {
                HttpResponseMessage response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    JObject data = JObject.Parse(json);

                    WeatherData weather = new WeatherData
                    {
                        Temperature = (double)data["main"]["temp"],
                        Humidity = (int)data["main"]["humidity"],
                        Description = (string)data["weather"][0]["description"] ?? "N/A"
                    };

                    SaveWeatherToFile(city, weather);
                    return weather;
                }
                else
                {
                    return null; // City not found or API error
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching weather: {ex.Message}");
                return null;
            }
        }

        private static void SaveWeatherToFile(string city, WeatherData weather)
        {
            try
            {
                // Path to Data folder in project root
                string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\Data");
                folder = Path.GetFullPath(folder);

                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                string filePath = Path.Combine(folder, "weather_log.txt");

                using (StreamWriter writer = new StreamWriter(filePath, append: true))
                {
                    string log = $"{DateTime.Now}: City: {city}, " +
                                 $"Temperature: {weather.Temperature}°C, " +
                                 $"Humidity: {weather.Humidity}%, " +
                                 $"Condition: {weather.Description}";

                    writer.WriteLine(log);
                    Console.WriteLine("[LOG WRITTEN] " + log); // Debug output
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error writing to file: {ex.Message}");
            }
        }
    }

    public class WeatherData
    {
        public double Temperature { get; set; }
        public int Humidity { get; set; }
        public string Description { get; set; } // No nullable ref types for C# 7.3
    }
}
