using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WeatherDashboard
{
    public class UiForm : Form
    {
        private TextBox cityEntry;
        private Button fetchButton;
        private Label resultLabel;

        public UiForm()
        {
            // Form settings
            this.Text = "Weather Dashboard";
            this.Width = 400;
            this.Height = 250;

            // City input
            Label cityLabel = new Label();
            cityLabel.Text = "Enter City Name:";
            cityLabel.Top = 20;
            cityLabel.Left = 20;
            this.Controls.Add(cityLabel);

            cityEntry = new TextBox();
            cityEntry.Top = 40;
            cityEntry.Left = 20;
            cityEntry.Width = 200;
            this.Controls.Add(cityEntry);

            // Fetch button
            fetchButton = new Button();
            fetchButton.Text = "Get Weather";
            fetchButton.Top = 40;
            fetchButton.Left = 240;
            fetchButton.Click += async (sender, e) => await FetchWeather();
            this.Controls.Add(fetchButton);

            // Result label
            resultLabel = new Label();
            resultLabel.Top = 90;
            resultLabel.Left = 20;
            resultLabel.Width = 340;
            resultLabel.Height = 100;
            resultLabel.AutoSize = false;
            this.Controls.Add(resultLabel);
        }

        private async Task FetchWeather()
        {
            string city = cityEntry.Text.Trim();
            WeatherData weather = await WeatherApi.GetWeatherAsync(city);

            if (weather != null)
            {
                resultLabel.Text =
                    "🌡 Temp: " + weather.Temperature + "°C\n" +
                    "💧 Humidity: " + weather.Humidity + "%\n" +
                    "☁ Condition: " + weather.Description;
            }
            else
            {
                MessageBox.Show("City not found!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
